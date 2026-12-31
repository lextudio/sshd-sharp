/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements. See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership. The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License. You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied. See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
namespace SshdSharp.Common.Forward;

using Sharpen;
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ClientChannelEvent = SshdSharp.Client.Channel.ClientChannelEvent;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoAcceptor = SshdSharp.Common.Io.IIoAcceptor;
using IIoHandler = SshdSharp.Common.Io.IIoHandler;
using IIoHandlerFactory = SshdSharp.Common.Io.IIoHandlerFactory;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IReadable = SshdSharp.Common.Util.IReadable;
using ISession = SshdSharp.Common.Session.ISession;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using ITcpForwardingFilter = SshdSharp.Server.Forward.ITcpForwardingFilter;
using IoHandlerFactoryLambda = SshdSharp.Common.Io.IoHandlerFactoryLambda;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Requests a &quot;tcpip-forward&quot; action</summary>
public class DefaultForwarder : AbstractInnerCloseable, IForwarder, global::SshdSharp.Common.Session.ISessionHolder<ISession> {
	[Sharpen.JavaName("STATIC_IO_MSG_RECEIVED_EVENTS")] public static readonly Set<ClientChannelEvent> StaticIoMsgReceivedEvents = Collections.UnmodifiableSet<ClientChannelEvent>(EnumSet.Of<ClientChannelEvent>(ClientChannelEvent.Opened, ClientChannelEvent.Closed));

	private readonly IConnectionService service;

	private IIoHandlerFactory socksProxyIoHandlerFactory;

	private readonly ISession sessionInstance;

	private readonly object localLock = new object();

	private readonly Map<SshdSocketAddress, SshdSocketAddress> localToRemote = new HashMap<SshdSocketAddress, SshdSocketAddress>();

	private readonly Map<SshdSocketAddress, InetSocketAddress> boundLocals = new HashMap<SshdSocketAddress, InetSocketAddress>();

	private readonly object dynamicLock = new object();

	private readonly Map<int?, SshdSocketAddress> remoteToLocal = new HashMap<int?, SshdSocketAddress>();

	private readonly Map<int?, SocksProxy> dynamicLocal = new HashMap<int?, SocksProxy>();

	private readonly Map<int?, InetSocketAddress> boundDynamic = new HashMap<int?, InetSocketAddress>();

	private readonly Set<LocalForwardingEntry> localForwards = new HashSet<LocalForwardingEntry>();

	private readonly Collection<IPortForwardingEventListener> listeners = new CopyOnWriteArraySet<IPortForwardingEventListener>();

	private readonly Collection<IPortForwardingEventListenerManager> managersHolder = new CopyOnWriteArraySet<IPortForwardingEventListenerManager>();

	private readonly IPortForwardingEventListener listenerProxy;

	private IIoAcceptor localAcceptor;

	private IIoAcceptor dynamicAcceptor;

	public DefaultForwarder(IConnectionService service) {
		Init_();
		this.service = Objects.RequireNonNull<IConnectionService>(service, "No connection service");
		this.sessionInstance = Objects.RequireNonNull<ISession>(service.Session, "No session");
		this.listenerProxy = EventListenerUtils.Tunnels(listeners);
	}

	public virtual IPortForwardingEventListener PortForwardingEventListenerProxy => listenerProxy;

	public virtual void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
		listeners.Add(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		listeners.Remove(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual Collection<IPortForwardingEventListenerManager> RegisteredManagers => managersHolder.IsEmpty() ? Collections.EmptyList<IPortForwardingEventListenerManager>() : new ArrayList<IPortForwardingEventListenerManager>(managersHolder);

	public virtual bool AddPortForwardingEventListenerManager(IPortForwardingEventListenerManager manager) {
		return managersHolder.Add(Objects.RequireNonNull<IPortForwardingEventListenerManager>(manager, "No manager"));
	}

	public virtual bool RemovePortForwardingEventListenerManager(IPortForwardingEventListenerManager manager) {
		if (manager == null) {
			return false;
		}
		return managersHolder.Remove(manager);
	}

	public virtual ISession Session => sessionInstance;

	public IConnectionService ConnectionService => service;

	protected internal virtual Collection<IPortForwardingEventListener> DefaultListeners {
		get {
			Collection<IPortForwardingEventListener> defaultListeners = new ArrayList<IPortForwardingEventListener>();
			defaultListeners.Add(PortForwardingEventListenerProxy);
			ISession session = Session;
			IPortForwardingEventListener l = session.PortForwardingEventListenerProxy;
			if (l != null) {
				defaultListeners.Add(l);
			}
			IFactoryManager manager = (session == null) ? null : session.FactoryManager;
			l = (manager == null) ? null : manager.PortForwardingEventListenerProxy;
			if (l != null) {
				defaultListeners.Add(l);
			}
			return defaultListeners;
		}
	}

	public virtual SshdSocketAddress StartLocalPortForwarding(SshdSocketAddress local, SshdSocketAddress remote) {
		lock (this) {
			Objects.RequireNonNull<SshdSocketAddress>(local, "Local address is null");
			ValidateUtils.CheckTrue(local.Port >= 0, "Invalid local port: %s", local);
			Objects.RequireNonNull<SshdSocketAddress>(remote, "Remote address is null");
			if (IsClosed || IsClosing) {
				throw new System.InvalidOperationException("TcpipForwarder is closed or closing: " + state);
			}
			SignalEstablishingExplicitTunnel(local, remote, true);
			InetSocketAddress bound = null;
			SshdSocketAddress result;
			try {
				bound = DoBind(local, LocalIoAcceptor);
				int port = bound.GetPort();
				result = new SshdSocketAddress(bound.GetHostString(), port);
				lock (localLock) {
					SshdSocketAddress prevRemote = SshdSocketAddress.FindByOptionalWildcardAddress<SshdSocketAddress>(localToRemote, result);
					if (prevRemote != null) {
						throw new System.IO.IOException("Multiple local port forwarding addressing on port=" + result + ": current=" + remote + ", previous=" + prevRemote);
					}
					InetSocketAddress prevBound = SshdSocketAddress.FindByOptionalWildcardAddress<InetSocketAddress>(boundLocals, result);
					if (prevBound != null) {
						throw new System.IO.IOException("Multiple local port forwarding bindings on port=" + result + ": current=" + bound + ", previous=" + prevBound);
					}
					localToRemote.Put(result, remote);
					boundLocals.Put(result, bound);
				}
			}
			catch (System.IO.IOException e) {
				try {
					UnbindLocalForwarding(local, remote, bound);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, remote, true, null, e);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				try {
					UnbindLocalForwarding(local, remote, bound);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, remote, true, null, e);
				throw e;
			}
			try {
				if (log.IsDebugEnabled()) {
					log.Debug("startLocalPortForwarding({} -> {}): {}", local, remote, result);
				}
				SignalEstablishedExplicitTunnel(local, remote, true, result, null);
				return result;
			}
			catch (System.IO.IOException e) {
				StopLocalPortForwarding(local);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				StopLocalPortForwarding(local);
				throw e;
			}
		}
	}

	public virtual void StopLocalPortForwarding(SshdSocketAddress local) {
		lock (this) {
			Objects.RequireNonNull<SshdSocketAddress>(local, "Local address is null");
			SshdSocketAddress remote;
			InetSocketAddress bound;
			lock (localLock) {
				remote = SshdSocketAddress.RemoveByOptionalWildcardAddress<SshdSocketAddress>(localToRemote, local);
				bound = SshdSocketAddress.RemoveByOptionalWildcardAddress<InetSocketAddress>(boundLocals, local);
			}
			UnbindLocalForwarding(local, remote, bound);
		}
	}

	protected internal virtual void UnbindLocalForwarding(SshdSocketAddress local, SshdSocketAddress remote, InetSocketAddress bound) {
		if ((bound != null) && (localAcceptor != null)) {
			if (log.IsDebugEnabled()) {
				log.Debug("unbindLocalForwarding({} => {}) unbind {}", local, remote, bound);
			}
			SshdSocketAddress boundAddress = new SshdSocketAddress(bound);
			try {
				SignalTearingDownExplicitTunnel(boundAddress, true, remote);
			}
			finally {
				try {
					localAcceptor.Unbind(bound);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					SignalTornDownExplicitTunnel(boundAddress, true, remote, e);
					throw e;
				}
			}
			SignalTornDownExplicitTunnel(boundAddress, true, remote, null);
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("unbindLocalForwarding({} => {}) no mapping({}) or acceptor({})", local, remote, bound, localAcceptor);
			}
		}
	}

	public virtual SshdSocketAddress StartRemotePortForwarding(SshdSocketAddress remote, SshdSocketAddress local) {
		lock (this) {
			Objects.RequireNonNull<SshdSocketAddress>(local, "Local address is null");
			Objects.RequireNonNull<SshdSocketAddress>(remote, "Remote address is null");
			string remoteHost = remote.HostName;
			int remotePort = remote.Port;
			ISession session = Session;
			Buffer buffer = session.CreateBuffer(SshConstants.SshMsgGlobalRequest, remoteHost.Length + Long.SIZE);
			buffer.PutString("tcpip-forward");
			buffer.PutBoolean(true);
			// want reply
			buffer.PutString(remoteHost);
			buffer.PutUInt(remotePort);
			Duration timeout = CoreModuleProperties.ForwardRequestTimeout.GetRequired(session);
			Buffer result;
			int port;
			SignalEstablishingExplicitTunnel(local, remote, false);
			try {
				result = session.Request("tcpip-forward", buffer, timeout);
				if (result == null) {
					throw new SshException("Tcpip forwarding request denied by server");
				}
				port = (remotePort == 0) ? result.GetInt() : remote.Port;
				// TODO: Is it really safe to only store the local address after the request ?
				lock (remoteToLocal) {
					SshdSocketAddress prev = remoteToLocal.Get(port);
					if (prev != null) {
						throw new System.IO.IOException("Multiple remote port forwarding bindings on port=" + port + ": current=" + remote + ", previous=" + prev);
					}
					remoteToLocal.Put(port, local);
				}
			}
			catch (System.IO.IOException e) {
				try {
					StopRemotePortForwarding(remote);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, remote, false, null, e);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				try {
					StopRemotePortForwarding(remote);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, remote, false, null, e);
				throw e;
			}
			try {
				SshdSocketAddress bound = new SshdSocketAddress(remoteHost, port);
				if (log.IsDebugEnabled()) {
					log.Debug("startRemotePortForwarding({} -> {}): {}", remote, local, bound);
				}
				SignalEstablishedExplicitTunnel(local, remote, false, bound, null);
				return bound;
			}
			catch (System.IO.IOException e) {
				StopRemotePortForwarding(remote);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				StopRemotePortForwarding(remote);
				throw e;
			}
		}
	}

	public virtual void StopRemotePortForwarding(SshdSocketAddress remote) {
		lock (this) {
			SshdSocketAddress bound;
			int port = remote.Port;
			lock (remoteToLocal) {
				bound = remoteToLocal.Remove(port);
			}
			if (bound != null) {
				if (log.IsDebugEnabled()) {
					log.Debug("stopRemotePortForwarding({}) cancel forwarding to {}", remote, bound);
				}
				string remoteHost = remote.HostName;
				ISession session = Session;
				Buffer buffer = session.CreateBuffer(SshConstants.SshMsgGlobalRequest, remoteHost.Length + Long.SIZE);
				buffer.PutString("cancel-tcpip-forward");
				buffer.PutBoolean(false);
				// want reply
				buffer.PutString(remoteHost);
				buffer.PutUInt(port);
				SignalTearingDownExplicitTunnel(bound, false, remote);
				try {
					session.WritePacket(buffer);
				}
				catch (System.IO.IOException e) {
					SignalTornDownExplicitTunnel(bound, false, remote, e);
					throw e;
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					SignalTornDownExplicitTunnel(bound, false, remote, e);
					throw e;
				}
				SignalTornDownExplicitTunnel(bound, false, remote, null);
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("stopRemotePortForwarding({}) no binding found", remote);
				}
			}
		}
	}

	protected internal virtual void SignalTearingDownExplicitTunnel(SshdSocketAddress boundAddress, bool localForwarding, SshdSocketAddress remote) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalTearingDownExplicitTunnel(l, boundAddress, localForwarding, remote);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal tearing down explicit tunnel for local=" + Strings.Of(localForwarding) + " on bound=" + boundAddress, t);
		}
	}

	protected internal virtual void SignalTearingDownExplicitTunnel(IPortForwardingEventListener listener, SshdSocketAddress boundAddress, bool localForwarding, SshdSocketAddress remoteAddress) {
		if (listener == null) {
			return;
		}
		listener.TearingDownExplicitTunnel(Session, boundAddress, localForwarding, remoteAddress);
	}

	protected internal virtual void SignalTornDownExplicitTunnel(SshdSocketAddress boundAddress, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalTornDownExplicitTunnel(l, boundAddress, localForwarding, remoteAddress, reason);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal torn down explicit tunnel local=" + Strings.Of(localForwarding) + " on bound=" + boundAddress, t);
		}
	}

	protected internal virtual void SignalTornDownExplicitTunnel(IPortForwardingEventListener listener, SshdSocketAddress boundAddress, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.TornDownExplicitTunnel(Session, boundAddress, localForwarding, remoteAddress, reason);
	}

	public virtual SshdSocketAddress StartDynamicPortForwarding(SshdSocketAddress local) {
		lock (this) {
			Objects.RequireNonNull<SshdSocketAddress>(local, "Local address is null");
			ValidateUtils.CheckTrue(local.Port >= 0, "Invalid local port: %s", local);
			if (IsClosed || IsClosing) {
				throw new System.InvalidOperationException("DefaultForwarder is closed or closing: " + state);
			}
			SocksProxy proxy = null;
			InetSocketAddress bound = null;
			int port;
			SignalEstablishingDynamicTunnel(local);
			try {
				bound = DoBind(local, DynamicIoAcceptor);
				port = bound.GetPort();
				lock (dynamicLock) {
					SocksProxy prevProxy = dynamicLocal.Get(port);
					if (prevProxy != null) {
						throw new System.IO.IOException("Multiple dynamic port mappings found for port=" + port + ": current=" + proxy + ", previous=" + prevProxy);
					}
					InetSocketAddress prevBound = boundDynamic.Get(port);
					if (prevBound != null) {
						throw new System.IO.IOException("Multiple dynamic port bindings found for port=" + port + ": current=" + bound + ", previous=" + prevBound);
					}
					proxy = new SocksProxy(service);
					dynamicLocal.Put(port, proxy);
					boundDynamic.Put(port, bound);
				}
			}
			catch (System.IO.IOException e) {
				try {
					UnbindDynamicForwarding(local, proxy, bound);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedDynamicTunnel(local, null, e);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				try {
					UnbindDynamicForwarding(local, proxy, bound);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedDynamicTunnel(local, null, e);
				throw e;
			}
			try {
				SshdSocketAddress result = new SshdSocketAddress(bound.GetHostString(), port);
				if (log.IsDebugEnabled()) {
					log.Debug("startDynamicPortForwarding({}): {}", local, result);
				}
				SignalEstablishedDynamicTunnel(local, result, null);
				return result;
			}
			catch (System.IO.IOException e) {
				StopDynamicPortForwarding(local);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				StopDynamicPortForwarding(local);
				throw e;
			}
		}
	}

	protected internal virtual void SignalEstablishedDynamicTunnel(SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalEstablishedDynamicTunnel(l, local, boundAddress, reason);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal establishing dynamic tunnel for local=" + local + " on bound=" + boundAddress, t);
		}
	}

	protected internal virtual void SignalEstablishedDynamicTunnel(IPortForwardingEventListener listener, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.EstablishedDynamicTunnel(Session, local, boundAddress, reason);
	}

	protected internal virtual void SignalEstablishingDynamicTunnel(SshdSocketAddress local) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalEstablishingDynamicTunnel(l, local);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal establishing dynamic tunnel for local=" + local, t);
		}
	}

	protected internal virtual void SignalEstablishingDynamicTunnel(IPortForwardingEventListener listener, SshdSocketAddress local) {
		if (listener == null) {
			return;
		}
		listener.EstablishingDynamicTunnel(Session, local);
	}

	public virtual void StopDynamicPortForwarding(SshdSocketAddress local) {
		lock (this) {
			SocksProxy proxy;
			InetSocketAddress bound;
			int port = local.Port;
			lock (dynamicLock) {
				proxy = dynamicLocal.Remove(port);
				bound = boundDynamic.Remove(port);
			}
			UnbindDynamicForwarding(local, proxy, bound);
		}
	}

	protected internal virtual void UnbindDynamicForwarding(SshdSocketAddress local, SocksProxy proxy, InetSocketAddress bound) {
		bool debugEnabled = log.IsDebugEnabled();
		if ((bound != null) || (proxy != null)) {
			try {
				SignalTearingDownDynamicTunnel(local);
			}
			finally {
				try {
					try {
						if (proxy != null) {
							if (debugEnabled) {
								log.Debug("stopDynamicPortForwarding({}) close proxy={}", local, proxy);
							}
							proxy.Close(true);
						}
					}
					finally {
						if ((bound != null) && (dynamicAcceptor != null)) {
							if (debugEnabled) {
								log.Debug("stopDynamicPortForwarding({}) unbind address={}", local, bound);
							}
							dynamicAcceptor.Unbind(bound);
						}
						else {
							if (debugEnabled) {
								log.Debug("stopDynamicPortForwarding({}) no acceptor({}) or no binding({})", local, dynamicAcceptor, bound);
							}
						}
					}
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					SignalTornDownDynamicTunnel(local, e);
					throw e;
				}
			}
			SignalTornDownDynamicTunnel(local, null);
		}
		else {
			if (debugEnabled) {
				log.Debug("stopDynamicPortForwarding({}) no binding found", local);
			}
		}
	}

	protected internal virtual void SignalTearingDownDynamicTunnel(SshdSocketAddress address) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalTearingDownDynamicTunnel(l, address);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal tearing down dynamic tunnel for address=" + address, t);
		}
	}

	protected internal virtual void SignalTearingDownDynamicTunnel(IPortForwardingEventListener listener, SshdSocketAddress address) {
		if (listener == null) {
			return;
		}
		listener.TearingDownDynamicTunnel(Session, address);
	}

	protected internal virtual void SignalTornDownDynamicTunnel(SshdSocketAddress address, System.Exception reason) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalTornDownDynamicTunnel(l, address, reason);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal torn down dynamic tunnel for address=" + address, t);
		}
	}

	protected internal virtual void SignalTornDownDynamicTunnel(IPortForwardingEventListener listener, SshdSocketAddress address, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.TornDownDynamicTunnel(Session, address, reason);
	}

	public virtual SshdSocketAddress GetForwardedPort(int remotePort) {
		lock (this) {
			lock (remoteToLocal) {
				return remoteToLocal.Get(remotePort);
			}
		}
	}

	public virtual SshdSocketAddress LocalPortForwardingRequested(SshdSocketAddress local) {
		lock (this) {
			Objects.RequireNonNull<SshdSocketAddress>(local, "Local address is null");
			ValidateUtils.CheckTrue(local.Port >= 0, "Invalid local port: %s", local);
			ISession session = Session;
			IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
			ITcpForwardingFilter filter = manager.TcpForwardingFilter;
			try {
				if ((filter == null) || (!filter.CanListen(local, session))) {
					if (log.IsDebugEnabled()) {
						log.Debug("localPortForwardingRequested({})[{}][haveFilter={}] rejected", session, local, filter != null);
					}
					return null;
				}
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("localPortForwardingRequested({})[{}] failed ({}) to consult forwarding filter: {}", session, local, e.GetType().GetSimpleName(), e.Message, e);
				throw new RuntimeSshException(e);
			}
			SignalEstablishingExplicitTunnel(local, null, true);
			SshdSocketAddress result;
			try {
				InetSocketAddress bound = DoBind(local, LocalIoAcceptor);
				result = new SshdSocketAddress(bound);
				if (log.IsDebugEnabled()) {
					log.Debug("localPortForwardingRequested({}): {}", local, result);
				}
				bool added;
				LocalForwardingEntry localEntry = new LocalForwardingEntry(local, result);
				lock (localForwards) {
					added = localForwards.Add(localEntry);
				}
				if (!added) {
					throw new System.IO.IOException("Failed to add local port forwarding entry for " + local + " -> " + result);
				}
			}
			catch (System.IO.IOException e) {
				try {
					LocalPortForwardingCancelled(local);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsError(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, null, true, null, e);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				try {
					LocalPortForwardingCancelled(local);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsError(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, null, true, null, e);
				throw e;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				try {
					LocalPortForwardingCancelled(local);
				}
				catch (System.IO.IOException err) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
					e.AddSuppressed(err);
				}
				catch (System.Exception err) when (Sharpen.Throwables.IsError(err)) {
					e.AddSuppressed(err);
				}
				SignalEstablishedExplicitTunnel(local, null, true, null, e);
				throw e;
			}
			SignalEstablishedExplicitTunnel(local, null, true, result, null);
			return result;
		}
	}

	public virtual void LocalPortForwardingCancelled(SshdSocketAddress local) {
		lock (this) {
			LocalForwardingEntry entry;
			lock (localForwards) {
				entry = LocalForwardingEntry.FindMatchingEntry(local.HostName, local.Port, localForwards);
				if (entry != null) {
					localForwards.Remove(entry);
				}
			}
			if ((entry != null) && (localAcceptor != null)) {
				if (log.IsDebugEnabled()) {
					log.Debug("localPortForwardingCancelled({}) unbind {}", local, entry);
				}
				SshdSocketAddress reportedBoundAddress = entry.CombinedBoundAddress;
				SignalTearingDownExplicitTunnel(reportedBoundAddress, true, null);
				SshdSocketAddress boundAddress = entry.BoundAddress;
				try {
					localAcceptor.Unbind(boundAddress.ToInetSocketAddress());
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					SignalTornDownExplicitTunnel(reportedBoundAddress, true, null, e);
					throw e;
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
					SignalTornDownExplicitTunnel(reportedBoundAddress, true, null, e);
					throw e;
				}
				SignalTornDownExplicitTunnel(reportedBoundAddress, true, null, null);
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("localPortForwardingCancelled({}) no match/acceptor: {}", local, entry);
				}
			}
		}
	}

	protected internal virtual void SignalEstablishingExplicitTunnel(SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalEstablishingExplicitTunnel(l, local, remote, localForwarding);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal establishing explicit tunnel for local=" + local + ", remote=" + remote + ", localForwarding=" + Strings.Of(localForwarding), t);
		}
	}

	protected internal virtual void SignalEstablishingExplicitTunnel(IPortForwardingEventListener listener, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
		if (listener == null) {
			return;
		}
		listener.EstablishingExplicitTunnel(Session, local, remote, localForwarding);
	}

	protected internal virtual void SignalEstablishedExplicitTunnel(SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
		try {
			InvokePortEventListenerSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IPortForwardingEventListener, object>((l) => {
				SignalEstablishedExplicitTunnel(l, local, remote, localForwarding, boundAddress, reason);
				return null;
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw e;
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception t) {
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ")" + " to signal established explicit tunnel for local=" + local + ", remote=" + remote + ", localForwarding=" + Strings.Of(localForwarding) + ", bound=" + boundAddress, t);
		}
	}

	protected internal virtual void SignalEstablishedExplicitTunnel(IPortForwardingEventListener listener, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.EstablishedExplicitTunnel(Session, local, remote, localForwarding, boundAddress, reason);
	}

	protected internal virtual void InvokePortEventListenerSignaller(global::SshdSharp.Common.Util.Io.Functors.IInvoker<IPortForwardingEventListener, object> invoker) {
		System.Exception err = null;
		try {
			InvokePortEventListenerSignallerListeners(DefaultListeners, invoker);
		}
		catch (System.Exception t) {
			System.Exception e = ExceptionUtils.PeelException(t);
			err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
		}
		try {
			InvokePortEventListenerSignallerHolders(managersHolder, invoker);
		}
		catch (System.Exception t) {
			System.Exception e = ExceptionUtils.PeelException(t);
			err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
		}
		if (err != null) {
			throw err;
		}
	}

	protected internal virtual void InvokePortEventListenerSignallerListeners<T0_>(Collection<T0_> listeners, global::SshdSharp.Common.Util.Io.Functors.IInvoker<IPortForwardingEventListener, object> invoker) where T0_ : class, IPortForwardingEventListener {
		if (GenericUtils.IsEmpty(listeners)) {
			return;
		}
		System.Exception err = null;
		// Need to go over the hierarchy (session, factory managed, connection service, etc...)
		foreach (IPortForwardingEventListener l in listeners) {
			if (l == null) {
				continue;
			}
			try {
				invoker.Invoke(l);
			}
			catch (System.Exception t) {
				System.Exception e = ExceptionUtils.PeelException(t);
				err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
			}
		}
		if (err != null) {
			throw err;
		}
	}

	protected internal virtual void InvokePortEventListenerSignallerHolders<T0_>(Collection<T0_> holders, global::SshdSharp.Common.Util.Io.Functors.IInvoker<IPortForwardingEventListener, object> invoker) where T0_ : class, IPortForwardingEventListenerManager {
		if (GenericUtils.IsEmpty(holders)) {
			return;
		}
		System.Exception err = null;
		// Need to go over the hierarchy (session, factory managed, connection service, etc...)
		foreach (IPortForwardingEventListenerManager m in holders) {
			try {
				IPortForwardingEventListener listener = m.PortForwardingEventListenerProxy;
				if (listener != null) {
					invoker.Invoke(listener);
				}
			}
			catch (System.Exception t) {
				System.Exception e = ExceptionUtils.PeelException(t);
				err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
			}
			if (m is IPortForwardingEventListenerManagerHolder) {
				try {
					InvokePortEventListenerSignallerHolders(((IPortForwardingEventListenerManagerHolder)m).RegisteredManagers, invoker);
				}
				catch (System.Exception t) {
					System.Exception e = ExceptionUtils.PeelException(t);
					err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
				}
			}
		}
		if (err != null) {
			throw err;
		}
	}

	protected internal override ICloseable GetInnerCloseable() {
		lock (this) {
			return Builder().Parallel(ToString(), dynamicLocal.Values()).Close(localAcceptor).Close(dynamicAcceptor).Build();
		}
	}

	protected internal override void PreClose() {
		this.listeners.Clear();
		this.managersHolder.Clear();
		base.PreClose();
	}

	protected internal virtual IIoAcceptor CreateIoAcceptor(global::SshdSharp.Common.IFactory<IIoHandler> handlerFactory) {
		ISession session = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		IIoServiceFactory factory = Objects.RequireNonNull<IIoServiceFactory>(manager.IoServiceFactory, "No I/O service factory");
		IIoHandler handler = handlerFactory.Create();
		return factory.CreateAcceptor(handler);
	}

	protected internal virtual IIoAcceptor LocalIoAcceptor {
		get {
			if (localAcceptor == null) {
				localAcceptor = CreateIoAcceptor(new global::SshdSharp.Common.FactoryLambda<IIoHandler>(() => new DefaultForwarder.StaticIoHandler(this)));
			}
			return localAcceptor;
		}
	}

	protected internal virtual IIoAcceptor DynamicIoAcceptor {
		get {
			if (dynamicAcceptor == null) {
				dynamicAcceptor = CreateIoAcceptor(socksProxyIoHandlerFactory);
			}
			return dynamicAcceptor;
		}
	}

	/// <param name="address">The request bind address</param>
	/// <param name="acceptor">An <see cref="IIoAcceptor"/> to bind addresses</param>
	/// <returns>The <c>InetSocketAddress</c> to which the binding occurred</returns>
	/// <exception cref="System.IO.IOException">If failed to bind</exception>
	protected internal virtual InetSocketAddress DoBind(SshdSocketAddress address, IIoAcceptor acceptor) {
		// TODO find a better way to determine the resulting bind address - what if multi-threaded calls...
		Collection<SocketAddress> before = acceptor.BoundAddresses;
		InetSocketAddress bindAddress = address.ToInetSocketAddress();
		acceptor.Bind(bindAddress);
		Collection<SocketAddress> after = acceptor.BoundAddresses;
		if (GenericUtils.Size(after) > 0) {
			after.RemoveAll(before);
		}
		if (GenericUtils.IsEmpty(after)) {
			throw new System.IO.IOException("Error binding to " + address + "[" + bindAddress + "]: no local addresses bound");
		}
		if (after.Size() > 1) {
			throw new System.IO.IOException("Multiple local addresses have been bound for " + address + "[" + bindAddress + "]");
		}
		InetSocketAddress boundAddress = (InetSocketAddress)GenericUtils.Head<SocketAddress>(after);
		return boundAddress;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Session + "]";
	}

	internal class StaticIoHandler : IIoHandler {
		internal readonly AtomicLong messagesCounter = new AtomicLong(0L);

		internal StaticIoHandler(DefaultForwarder outer_) {
			this.outer_ = outer_;
		}

		public virtual void SessionCreated(IIoSession session) {
			InetSocketAddress localAddress = (InetSocketAddress)session.LocalAddress;
			SshdSocketAddress local = new SshdSocketAddress(localAddress);
			SshdSocketAddress remote;
			lock (outer_.localLock) {
				remote = SshdSocketAddress.FindByOptionalWildcardAddress<SshdSocketAddress>(outer_.localToRemote, local);
			}
			TcpipClientChannel.Type channelType = (remote == null) ? TcpipClientChannel.Type.Forwarded : TcpipClientChannel.Type.Direct;
			TcpipClientChannel channel = new TcpipClientChannel(channelType, session, remote);
			// Set "async" streaming: use getAsyncIn() to write data; this will respect the channel window.
			channel.SetStreaming(IStreamingChannel.Streaming.Async);
			session.SetAttribute(typeof(TcpipClientChannel), channel);
			// Suspend reading -- we'll resume (or rather, start reading) once the SSH channel is set up.
			session.SuspendRead();
			// Propagate original requested host name - see SSHD-792
			if (channelType == TcpipClientChannel.Type.Forwarded) {
				SocketAddress accepted = session.AcceptanceAddress;
				LocalForwardingEntry localEntry = null;
				if (accepted is InetSocketAddress) {
					InetSocketAddress inetSocketAddress = (InetSocketAddress)accepted;
					InetAddress inetAddress = inetSocketAddress.GetAddress();
					lock (outer_.localForwards) {
						localEntry = LocalForwardingEntry.FindMatchingEntry(inetSocketAddress.GetHostString(), inetAddress.IsAnyLocalAddress(), local.Port, outer_.localForwards);
					}
				}
				if (localEntry != null) {
					if (outer_.log.IsDebugEnabled()) {
						outer_.log.Debug("sessionCreated({})[local={}, remote={}, accepted={}] localEntry={}", session, local, remote, accepted, localEntry);
					}
					channel.UpdateLocalForwardingEntry(localEntry);
				}
				else {
					outer_.log.Warn("sessionCreated({})[local={}, remote={}] cannot locate original local entry for accepted={}", session, local, remote, accepted);
				}
			}
			else {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("sessionCreated({}) local={}, remote={}", session, local, remote);
				}
			}
			outer_.service.RegisterChannel(channel);
			channel.Open().AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IOpenFuture>((future) => {
				session.ResumeRead();
				System.Exception t = future.Exception;
				if (t != null) {
					outer_.Warn("Failed ({}) to open channel for session={}: {}", t.GetType().GetSimpleName(), session, t.Message, t);
					this.outer_.service.UnregisterChannel(channel);
					channel.Close(false);
				}
			}));
		}

		public virtual void SessionClosed(IIoSession session) {
			TcpipClientChannel channel = (TcpipClientChannel)session.RemoveAttribute(typeof(TcpipClientChannel));
			System.Exception cause = (System.Exception)session.RemoveAttribute(typeof(ITcpipForwardingExceptionMarker));
			if (outer_.log.IsDebugEnabled()) {
				outer_.log.Debug("sessionClosed({}) closing channel={} after {} messages - cause={}", session, channel, messagesCounter, (cause == null) ? null : cause.GetType().GetSimpleName());
			}
			if (channel != null) {
				channel.Close(false);
			}
		}

		public virtual void MessageReceived(IIoSession session, IReadable message) {
			TcpipClientChannel channel = (TcpipClientChannel)session.GetAttribute(typeof(TcpipClientChannel));
			long totalMessages = messagesCounter.IncrementAndGet();
			Buffer buffer = new ByteArrayBuffer(message.Available(), false);
			buffer.PutBuffer(message);
			if (outer_.log.IsTraceEnabled()) {
				outer_.log.Trace("messageReceived({}) channel={}, count={}, handle len={}", session, channel, totalMessages, message.Available());
			}
			session.SuspendRead();
			ThreadUtils.RunAsInternal<IIoWriteFuture>(new CallableLambda<IIoWriteFuture>(() => channel.AsyncIn.WriteBuffer(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => {
				session.ResumeRead();
				System.Exception e = f.Exception;
				if (e != null) {
					try {
						ExceptionCaught(session, e);
					}
					catch (System.Exception err) when (!Sharpen.Throwables.IsError(err)) {
						outer_.Warn("messageReceived({}) failed ({}) to signal {}[{}] on channel={}: {}", session, err.GetType().GetSimpleName(), e.GetType().GetSimpleName(), e.Message, channel, err.Message, err);
					}
				}
				else if (outer_.log.IsTraceEnabled()) {
					outer_.log.Trace("messageReceived({}) channel={} message={} forwarded", session, channel, totalMessages);
				}
			}))));
		}

		public virtual void ExceptionCaught(IIoSession session, System.Exception cause) {
			session.SetAttribute(typeof(ITcpipForwardingExceptionMarker), cause);
			outer_.log.Warn("exceptionCaught({}) {}: {}", session, cause.GetType().GetSimpleName(), cause.Message, cause);
			session.Close(true);
		}

		internal readonly DefaultForwarder outer_;
	}

	public virtual List<SshdSocketAddress> GetBoundLocalPortForwards(int port) {
		lock (localLock) {
			return localToRemote.IsEmpty() ? Collections.EmptyList<SshdSocketAddress>() : localToRemote.KeySet().Stream().Filter(new PredicateLambda<SshdSocketAddress>((k) => k.Port == port)).Collect<List<SshdSocketAddress>, object>(Collectors.ToList<SshdSocketAddress>());
		}
	}

	public virtual bool IsLocalPortForwardingStartedForPort(int port) {
		lock (localLock) {
			return localToRemote.KeySet().Stream().AnyMatch(new PredicateLambda<SshdSocketAddress>((e) => e.Port == port));
		}
	}

	public virtual List<Map.Entry<SshdSocketAddress, SshdSocketAddress>> LocalForwardsBindings {
		get {
			lock (localLock) {
				return localToRemote.IsEmpty() ? Collections.EmptyList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>() : localToRemote.EntrySet().Stream().Map<AbstractMap.SimpleImmutableEntry<SshdSocketAddress, SshdSocketAddress>>(new FunctionLambda<Map.Entry<SshdSocketAddress, SshdSocketAddress>, AbstractMap.SimpleImmutableEntry<SshdSocketAddress, SshdSocketAddress>>((e) => new AbstractMap.SimpleImmutableEntry<SshdSocketAddress, SshdSocketAddress>(e.GetKey(), e.GetValue()))).Collect<ArrayList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>, object>(Collectors.ToCollection<Map.Entry<SshdSocketAddress, SshdSocketAddress>, ArrayList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>>(new SupplierLambda<ArrayList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>>(() => new ArrayList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>(localToRemote.Size()))));
			}
		}
	}

	public virtual List<SshdSocketAddress> StartedLocalPortForwards {
		get {
			lock (localLock) {
				return localToRemote.IsEmpty() ? Collections.EmptyList<SshdSocketAddress>() : new ArrayList<SshdSocketAddress>(localToRemote.KeySet());
			}
		}
	}

	public virtual List<Map.Entry<int?, SshdSocketAddress>> RemoteForwardsBindings {
		get {
			lock (remoteToLocal) {
				return remoteToLocal.IsEmpty() ? Collections.EmptyList<Map.Entry<int?, SshdSocketAddress>>() : remoteToLocal.EntrySet().Stream().Map<AbstractMap.SimpleImmutableEntry<int?, SshdSocketAddress>>(new FunctionLambda<Map.Entry<int?, SshdSocketAddress>, AbstractMap.SimpleImmutableEntry<int?, SshdSocketAddress>>((e) => new AbstractMap.SimpleImmutableEntry<int?, SshdSocketAddress>(e.GetKey(), e.GetValue()))).Collect<ArrayList<Map.Entry<int?, SshdSocketAddress>>, object>(Collectors.ToCollection<Map.Entry<int?, SshdSocketAddress>, ArrayList<Map.Entry<int?, SshdSocketAddress>>>(new SupplierLambda<ArrayList<Map.Entry<int?, SshdSocketAddress>>>(() => new ArrayList<Map.Entry<int?, SshdSocketAddress>>(remoteToLocal.Size()))));
			}
		}
	}

	public virtual SshdSocketAddress GetBoundRemotePortForward(int port) {
		ValidateUtils.CheckTrue(port > 0, "Invalid remote port: %d", port);
		int? portKey = Integer.ValueOf(port);
		lock (remoteToLocal) {
			return remoteToLocal.Get(portKey);
		}
	}

	public virtual NavigableSet<int?> StartedRemotePortForwards {
		get {
			lock (remoteToLocal) {
				return remoteToLocal.IsEmpty() ? Collections.EmptyNavigableSet<int?>() : GenericUtils.AsSortedSet<int?>(remoteToLocal.KeySet());
			}
		}
	}

	private void Init_() {
		socksProxyIoHandlerFactory = new IoHandlerFactoryLambda(() => new SocksProxy(ConnectionService));
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> EstablishedDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishedDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> EstablishedExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishedExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> EstablishingDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishingDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> EstablishingExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishingExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> TearingDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TearingDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> TearingDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TearingDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, System.Exception> TornDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TornDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> TornDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TornDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownExplicitTunnel", value);
	}
}
