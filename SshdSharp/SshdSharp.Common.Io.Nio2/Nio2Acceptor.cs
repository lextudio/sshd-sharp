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
namespace SshdSharp.Common.Io.Nio2;

using Sharpen;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoAcceptor = SshdSharp.Common.Io.IoAcceptor;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using IoServiceEventListener = SshdSharp.Common.Io.IoServiceEventListener;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Nio2Acceptor : Nio2Service, IoAcceptor {
	protected internal readonly Map<SocketAddress, AsynchronousServerSocketChannel> channels = new ConcurrentHashMap<SocketAddress, AsynchronousServerSocketChannel>();

	private readonly Nio2ServiceFactory nio2ServiceFactory;

	private int backlog;

	public Nio2Acceptor(Nio2ServiceFactory nio2ServiceFactory, PropertyResolver propertyResolver, IoHandler handler, AsynchronousChannelGroup group, ExecutorService resumeTasks) : base(propertyResolver, handler, group, resumeTasks) {
		this.nio2ServiceFactory = nio2ServiceFactory;
		backlog = CoreModuleProperties.SOCKET_BACKLOG.GetRequired(propertyResolver).Value;
	}

	public virtual void Bind<T0_>(Collection<T0_> addresses) where T0_ : SocketAddress {
		if (GenericUtils.IsEmpty(addresses)) {
			return;
		}
		AsynchronousChannelGroup group = GetChannelGroup();
		Collection<Closeable> bound = new ArrayList<Closeable>(addresses.Size());
		try {
			bool debugEnabled = log.IsDebugEnabled();
			foreach (SocketAddress address in addresses) {
				if (debugEnabled) {
					log.Debug("bind({}) binding to address", address);
				}
				try {
					AsynchronousServerSocketChannel asyncChannel = OpenAsynchronousServerSocketChannel(address, group);
					// In case it or the other bindings fail
					Closeable protector = ProtectInProgressBinding(address, asyncChannel);
					bound.Add(protector);
					AsynchronousServerSocketChannel socket = SetSocketOptions<AsynchronousServerSocketChannel>(asyncChannel);
					socket.Bind(address, backlog);
					SocketAddress local = socket.GetLocalAddress();
					if (debugEnabled) {
						log.Debug("bind({}) bound to {}", address, local);
					}
					AsynchronousServerSocketChannel prev = channels.Put(local, socket);
					if (prev != null) {
						if (debugEnabled) {
							log.Debug("bind({}) replaced previous channel ({}) for {}", address, prev.GetLocalAddress(), local);
						}
					}
					CompletionHandler<AsynchronousSocketChannel, SocketAddress> handler = ValidateUtils.CheckNotNull<CompletionHandler<AsynchronousSocketChannel, SocketAddress>>(CreateSocketCompletionHandler(channels, socket), "No completion handler created for address=%s[%s]", address, local);
					socket.Accept<SocketAddress>(local, handler);
				}
				catch (System.IO.IOException e) {
					Error("bind({}) - failed ({}) to bind: {}", address, e.GetType().GetSimpleName(), e.Message, e);
					throw e;
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					Error("bind({}) - failed ({}) to bind: {}", address, e.GetType().GetSimpleName(), e.Message, e);
					throw e;
				}
			}
			bound.Clear();
			// avoid auto-close at finally clause
		}
		finally {
			System.IO.IOException err = IoUtils.CloseQuietly(bound);
			if (err != null) {
				throw err;
			}
		}
	}

	internal sealed class Closeable_1 : Closeable {
		internal Closeable_1(Nio2Acceptor outer_, AsynchronousServerSocketChannel val_asyncChannel, bool val_debugEnabled, SocketAddress val_address) {
			this.outer_ = outer_;
			this.val_asyncChannel = val_asyncChannel;
			this.val_debugEnabled = val_debugEnabled;
			this.val_address = val_address;
		}

		public void Close() {
			try {
				try {
					SocketAddress local = val_asyncChannel.GetLocalAddress();
					// make sure bound channel
					if (local != null) {
						if (val_debugEnabled) {
							outer_.log.Debug("protectInProgressBinding({}) remove {} binding", val_address, local);
						}
						outer_.channels.Remove(local);
					}
				}
				finally {
					if (val_debugEnabled) {
						outer_.log.Debug("protectInProgressBinding({}) auto-close", val_address);
					}
					val_asyncChannel.Close();
				}
			}
			catch (ClosedChannelException e) {
				// ignore if already closed
				if (val_debugEnabled) {
					outer_.log.Debug("protectInProgressBinding(" + val_address + ") ignore close channel exception", e);
				}
			}
		}

		public override string ToString() {
			return "protectInProgressBinding(" + val_address + ")";
		}

		internal readonly AsynchronousServerSocketChannel val_asyncChannel;

		internal readonly bool val_debugEnabled;

		internal readonly SocketAddress val_address;

		internal readonly Nio2Acceptor outer_;
	}

	protected internal virtual Closeable ProtectInProgressBinding(SocketAddress address, AsynchronousServerSocketChannel asyncChannel) {
		bool debugEnabled = log.IsDebugEnabled();
		return new Closeable_1(this, asyncChannel, debugEnabled, address);
	}

	protected internal virtual AsynchronousServerSocketChannel OpenAsynchronousServerSocketChannel(SocketAddress address, AsynchronousChannelGroup group) {
		return AsynchronousServerSocketChannel.Open(group);
	}

	protected internal virtual CompletionHandler<AsynchronousSocketChannel, SocketAddress> CreateSocketCompletionHandler(Map<SocketAddress, AsynchronousServerSocketChannel> channelsMap, AsynchronousServerSocketChannel socket) {
		return new Nio2Acceptor.AcceptCompletionHandler(this, socket);
	}

	public virtual void Bind(SocketAddress address) {
		Bind(Collections.Singleton<SocketAddress>(address));
	}

	public virtual void Unbind() {
		Collection<SocketAddress> addresses = GetBoundAddresses();
		if (log.IsDebugEnabled()) {
			log.Debug("Unbinding {}", addresses);
		}
		Unbind(addresses);
	}

	public virtual void Unbind<T0_>(Collection<T0_> addresses) where T0_ : SocketAddress {
		bool traceEnabled = log.IsTraceEnabled();
		foreach (SocketAddress address in addresses) {
			AsynchronousServerSocketChannel channel = channels.Remove(address);
			if (channel != null) {
				try {
					if (traceEnabled) {
						log.Trace("unbind({})", address);
					}
					channel.Close();
				}
				catch (System.IO.IOException e) {
					Warn("unbind({}) {} while unbinding channel: {}", address, e.GetType().GetSimpleName(), e.Message, e);
				}
			}
			else {
				if (traceEnabled) {
					log.Trace("No active channel to unbind for {}", address);
				}
			}
		}
	}

	public virtual void Unbind(SocketAddress address) {
		Unbind(Collections.Singleton<SocketAddress>(address));
	}

	public virtual Set<SocketAddress> GetBoundAddresses() {
		return new HashSet<SocketAddress>(channels.KeySet());
	}

	protected internal override void PreClose() {
		Unbind();
		base.PreClose();
	}

	protected internal override global::SshdSharp.Common.Closeable GetInnerCloseable() {
		return Builder().Close(base.GetInnerCloseable()).Run(ToString(), new RunnableLambda(() => this.CloseImmediately0())).Build();
	}

	protected internal virtual void CloseImmediately0() {
		Collection<SocketAddress> boundAddresses = GetBoundAddresses();
		bool debugEnabled = log.IsDebugEnabled();
		foreach (SocketAddress address in boundAddresses) {
			AsynchronousServerSocketChannel asyncChannel = channels.Remove(address);
			if (asyncChannel == null) {
				continue;
				// debug breakpoint
			}
			try {
				asyncChannel.Close();
				if (debugEnabled) {
					log.Debug("doCloseImmediately({}) closed channel", address);
				}
			}
			catch (System.IO.IOException e) {
				if (debugEnabled) {
					log.Debug("Exception caught while closing channel of " + address, e);
				}
			}
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetBoundAddresses() + "]";
	}

	protected internal class AcceptCompletionHandler : Nio2CompletionHandler<AsynchronousSocketChannel, SocketAddress> {
		protected internal readonly AsynchronousServerSocketChannel socket;

		internal AcceptCompletionHandler(Nio2Acceptor outer_, AsynchronousServerSocketChannel socket) {
			this.outer_ = outer_;
			this.socket = socket;
		}

		protected internal override void OnCompleted(AsynchronousSocketChannel result, SocketAddress address) {
			// Verify that the address has not been unbound
			if (!outer_.channels.ContainsKey(address)) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("onCompleted({}) unbound address", address);
				}
				return;
			}
			Nio2Session session = null;
			long? sessionId = null;
			bool keepAccepting;
			IoServiceEventListener listener = outer_.GetIoServiceEventListener();
			try {
				if (listener != null) {
					SocketAddress localAddress = result.GetLocalAddress();
					SocketAddress remoteAddress = result.GetRemoteAddress();
					listener.ConnectionAccepted(this.outer_, localAddress, remoteAddress, address);
				}
				// Create a session
				IoHandler handler = outer_.GetIoHandler();
				outer_.SetSocketOptions<AsynchronousSocketChannel>(result);
				session = Objects.RequireNonNull<Nio2Session>(CreateSession(this.outer_, address, result, handler), "No NIO2 session created");
				sessionId = session.GetId();
				handler.SessionCreated(session);
				IoSession registered = outer_.MapSession(session);
				if ((object)registered != (object)session) {
					((global::SshdSharp.Common.Closeable)session).Close();
				}
				else if (session.IsClosing()) {
					try {
						handler.SessionClosed(session);
					}
					finally {
						outer_.UnmapSession(sessionId);
					}
				}
				else {
					session.StartReading();
				}
				keepAccepting = true;
			}
			catch (System.Exception exc) {
				if (listener != null) {
					try {
						SocketAddress localAddress = result.GetLocalAddress();
						SocketAddress remoteAddress = result.GetRemoteAddress();
						listener.AbortAcceptedConnection(this.outer_, localAddress, remoteAddress, address, exc);
					}
					catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
						if (outer_.log.IsDebugEnabled()) {
							outer_.log.Debug("onCompleted(" + address + ") listener=" + listener + " ignoring abort event exception", e);
						}
					}
				}
				keepAccepting = OkToReaccept(exc, address);
				// fail fast the accepted connection
				if (session != null) {
					try {
						((global::SshdSharp.Common.Closeable)session).Close();
					}
					catch (System.Exception t) {
						outer_.log.Warn("onCompleted(" + address + ") Failed (" + t.GetType().GetSimpleName() + ")" + " to close accepted connection from " + address + ": " + t.Message, t);
					}
				}
				outer_.UnmapSession(sessionId);
			}
			if (keepAccepting) {
				try {
					// Accept new connections
					socket.Accept<SocketAddress>(address, this);
				}
				catch (System.Exception exc) {
					Failed(exc, address);
				}
			}
			else {
				outer_.log.Error("=====> onCompleted({}) no longer accepting incoming connections <====", address);
			}
		}

		protected internal virtual Nio2Session CreateSession(Nio2Acceptor acceptor, SocketAddress address, AsynchronousSocketChannel channel, IoHandler handler) {
			if (outer_.log.IsTraceEnabled()) {
				outer_.log.Trace("createNio2Session({}) address={}", acceptor, address);
			}
			return outer_.nio2ServiceFactory.CreateSession(acceptor, handler, channel, address);
		}

		protected internal override void OnFailed(System.Exception exc, SocketAddress address) {
			if (OkToReaccept(exc, address)) {
				try {
					// Accept new connections
					socket.Accept<SocketAddress>(address, this);
				}
				catch (System.Exception t) {
					// Do not call failed(t, address) to avoid infinite recursion
					outer_.log.Error("Failed (" + t.GetType().GetSimpleName() + " to re-accept new connections on " + address + ": " + t.Message, t);
				}
			}
		}

		protected internal virtual bool OkToReaccept(System.Exception exc, SocketAddress address) {
			AsynchronousServerSocketChannel channel = outer_.channels.Get(address);
			bool debugEnabled = outer_.log.IsDebugEnabled();
			if (channel == null) {
				if (debugEnabled) {
					outer_.log.Debug("Caught {} for untracked channel of {}: {}", exc.GetType().GetSimpleName(), address, exc.Message);
				}
				return false;
			}
			if (outer_.disposing.Get()) {
				if (debugEnabled) {
					outer_.log.Debug("Caught {} for tracked channel of {} while disposing: {}", exc.GetType().GetSimpleName(), address, exc.Message);
				}
				return false;
			}
			if (!channel.IsOpen()) {
				if (debugEnabled) {
					outer_.log.Debug("Channel is not open ({}), stopping acceptor for {}; msg={}", exc.GetType().GetSimpleName(), address, exc.Message);
				}
				return false;
			}
			outer_.Debug("Caught {} while accepting incoming connection from {}: {}", exc.GetType().GetSimpleName(), address, exc.Message, exc);
			return true;
		}

		internal readonly Nio2Acceptor outer_;
	}
}
