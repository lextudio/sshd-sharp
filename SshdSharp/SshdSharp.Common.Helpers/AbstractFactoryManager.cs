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
namespace SshdSharp.Common.Helpers;

using Sharpen;
using AbstractKexFactoryManager = SshdSharp.Common.Kex.AbstractKexFactoryManager;
using AbstractSession = SshdSharp.Common.Session.Helpers.AbstractSession;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultIoServiceFactoryFactory = SshdSharp.Common.Io.DefaultIoServiceFactoryFactory;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IChannelListener = SshdSharp.Common.Channel.IChannelListener;
using IChannelStreamWriterResolver = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolver;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICloseable = SshdSharp.Common.ICloseable;
using ICompression = SshdSharp.Common.Compression.ICompression;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFileSystemFactory = SshdSharp.Common.File.IFileSystemFactory;
using IForwarderFactory = SshdSharp.Common.Forward.IForwarderFactory;
using IForwardingFilter = SshdSharp.Server.Forward.IForwardingFilter;
using IIoServiceEventListener = SshdSharp.Common.Io.IIoServiceEventListener;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;
using IIoServiceFactoryFactory = SshdSharp.Common.Io.IIoServiceFactoryFactory;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IMac = SshdSharp.Common.Mac.IMac;
using IPortForwardingEventListener = SshdSharp.Common.Forward.IPortForwardingEventListener;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using IRandom = SshdSharp.Common.Random.IRandom;
using IReservedSessionMessagesHandler = SshdSharp.Common.Session.IReservedSessionMessagesHandler;
using IServiceFactory = SshdSharp.Common.IServiceFactory;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionDisconnectHandler = SshdSharp.Common.Session.ISessionDisconnectHandler;
using ISessionListener = SshdSharp.Common.Session.ISessionListener;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using IUnknownChannelReferenceHandler = SshdSharp.Common.Session.IUnknownChannelReferenceHandler;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using SessionTimeoutListener = SshdSharp.Common.Session.Helpers.SessionTimeoutListener;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using SyspropsMapWrapper = SshdSharp.Common.SyspropsMapWrapper;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using VersionProperties = SshdSharp.Common.Config.VersionProperties;

public abstract class AbstractFactoryManager : AbstractKexFactoryManager, IFactoryManager {
	protected internal IIoServiceFactoryFactory ioServiceFactoryFactory;

	protected internal IIoServiceFactory ioServiceFactory;

	protected internal global::SshdSharp.Common.IFactory<IRandom> randomFactory;

	protected internal List<IChannelFactory> channelFactories;

	protected internal ISshAgentFactory agentFactory;

	protected internal global::Sharpen.ScheduledExecutorService executor;

	protected internal bool shutdownExecutor;

	protected internal IForwarderFactory forwarderFactory;

	protected internal IForwardingFilter forwardingFilter;

	protected internal IFileSystemFactory fileSystemFactory;

	protected internal List<IServiceFactory> serviceFactories;

	protected internal List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> globalRequestHandlers;

	protected internal readonly AtomicReference<SessionTimeoutListener> sessionTimeoutListener = new AtomicReference<SessionTimeoutListener>();

	protected internal readonly AtomicReference<ScheduledFuture<object>> timeoutListenerFuture = new AtomicReference<ScheduledFuture<object>>();

	protected internal readonly Collection<ISessionListener> sessionListeners = new CopyOnWriteArraySet<ISessionListener>();

	protected internal readonly ISessionListener sessionListenerProxy;

	protected internal readonly Collection<IChannelListener> channelListeners = new CopyOnWriteArraySet<IChannelListener>();

	protected internal readonly IChannelListener channelListenerProxy;

	protected internal readonly Collection<IPortForwardingEventListener> tunnelListeners = new CopyOnWriteArraySet<IPortForwardingEventListener>();

	protected internal readonly IPortForwardingEventListener tunnelListenerProxy;

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly Map<object, object> attributes = new ConcurrentHashMap<object, object>();

	private IPropertyResolver parentResolver = SyspropsMapWrapper.SyspropsResolver;

	private IReservedSessionMessagesHandler reservedSessionMessagesHandler;

	private ISessionDisconnectHandler sessionDisconnectHandler;

	private IChannelStreamWriterResolver channelStreamWriterResolver;

	private IUnknownChannelReferenceHandler unknownChannelReferenceHandler;

	private IIoServiceEventListener eventListener;

	protected internal AbstractFactoryManager() {
		sessionListenerProxy = EventListenerUtils.Sessions(sessionListeners);
		channelListenerProxy = EventListenerUtils.Channels(channelListeners);
		tunnelListenerProxy = EventListenerUtils.Tunnels(tunnelListeners);
	}

	public virtual IIoServiceFactory IoServiceFactory {
		get {
			lock (ioServiceFactoryFactory) {
				if (ioServiceFactory == null) {
					ioServiceFactory = ioServiceFactoryFactory.Create(this);
				}
			}
			return ioServiceFactory;
		}
	}

	public virtual IIoServiceFactoryFactory IoServiceFactoryFactory {
		get {
			return ioServiceFactoryFactory;
		}
		set {
			this.ioServiceFactoryFactory = value;
		}
	}

	public virtual IIoServiceEventListener IoServiceEventListener {
		get {
			return eventListener;
		}
		set {
			eventListener = value;
		}
	}

	public virtual global::SshdSharp.Common.IFactory<IRandom> RandomFactory => randomFactory;

	public virtual void SetRandomFactory(global::SshdSharp.Common.IFactory<IRandom> randomFactory) {
		this.randomFactory = randomFactory;
	}

	public virtual Map<string, object> Properties => properties;

	public virtual int AttributesCount => attributes.Size();

	public virtual T GetAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Get(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual Collection<object> AttributeKeys() {
		return attributes.IsEmpty() ? Collections.EmptySet<object>() : new HashSet<object>(attributes.KeySet());
	}

	public virtual T ComputeAttributeIfAbsent<T>(IAttributeRepository.AttributeKey<T> key, Function<IAttributeRepository.AttributeKey<T>, T> resolver) {
		return (T)(object)attributes.ComputeIfAbsent(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"), new FunctionLambda<object, object>((k) => resolver.Apply(key)));
	}

	public virtual T SetAttribute<T>(IAttributeRepository.AttributeKey<T> key, T value) {
		return (T)(object)attributes.Put(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"), Objects.RequireNonNull<T>(value, "No value"));
	}

	public virtual T RemoveAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Remove(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual void ClearAttributes() {
		attributes.Clear();
	}

	public virtual IPropertyResolver ParentPropertyResolver => parentResolver;

	public virtual void SetParentPropertyResolver(IPropertyResolver parent) {
		parentResolver = parent;
	}

	public virtual string Version {
		get {
			string version = VersionProperties.GetVersionProperties().GetOrDefault(VersionProperties.ReportedVersion, IFactoryManager.DefaultVersion);
			return version.ToUpperCase();
		}
	}

	public virtual List<IChannelFactory> ChannelFactories => channelFactories;

	public virtual void SetChannelFactories<T0_>(List<T0_> channelFactories) where T0_ : class, IChannelFactory {
		this.channelFactories = Collections.ListOf<IChannelFactory>(channelFactories);
	}

	public virtual int NioWorkers {
		get {
			return CoreModuleProperties.NioWorkers.GetRequired(this).Value;
		}
		set {
			CoreModuleProperties.NioWorkers.Set(this, value);
		}
	}

	public virtual ISshAgentFactory AgentFactory => agentFactory;

	public virtual void SetAgentFactory(ISshAgentFactory agentFactory) {
		this.agentFactory = agentFactory;
	}

	public virtual global::Sharpen.ScheduledExecutorService ScheduledExecutorService => executor;

	public virtual void SetScheduledExecutorService(global::Sharpen.ScheduledExecutorService executor) {
		SetScheduledExecutorService(executor, false);
	}

	public virtual void SetScheduledExecutorService(global::Sharpen.ScheduledExecutorService executor, bool shutdownExecutor) {
		this.executor = executor;
		this.shutdownExecutor = shutdownExecutor;
	}

	public virtual IForwarderFactory ForwarderFactory => forwarderFactory;

	public virtual void SetForwarderFactory(IForwarderFactory forwarderFactory) {
		this.forwarderFactory = forwarderFactory;
	}

	public virtual IForwardingFilter ForwardingFilter => forwardingFilter;

	public virtual void SetForwardingFilter(IForwardingFilter forwardingFilter) {
		this.forwardingFilter = forwardingFilter;
	}

	public virtual IFileSystemFactory FileSystemFactory => fileSystemFactory;

	public virtual void SetFileSystemFactory(IFileSystemFactory fileSystemFactory) {
		this.fileSystemFactory = fileSystemFactory;
	}

	public virtual List<IServiceFactory> ServiceFactories => serviceFactories;

	public virtual void SetServiceFactories<T0_>(List<T0_> serviceFactories) where T0_ : class, IServiceFactory {
		this.serviceFactories = Collections.ListOf<IServiceFactory>(serviceFactories);
	}

	public virtual List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> GlobalRequestHandlers => globalRequestHandlers;

	public virtual void SetGlobalRequestHandlers(List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> globalRequestHandlers) {
		this.globalRequestHandlers = globalRequestHandlers;
	}

	public virtual IReservedSessionMessagesHandler ReservedSessionMessagesHandler {
		get {
			return reservedSessionMessagesHandler;
		}
		set {
			reservedSessionMessagesHandler = value;
		}
	}

	public virtual ISessionDisconnectHandler SessionDisconnectHandler {
		get {
			return sessionDisconnectHandler;
		}
		set {
			this.sessionDisconnectHandler = value;
		}
	}

	public virtual IChannelStreamWriterResolver ChannelStreamWriterResolver {
		get {
			return channelStreamWriterResolver;
		}
		set {
			channelStreamWriterResolver = value;
		}
	}

	public virtual IUnknownChannelReferenceHandler UnknownChannelReferenceHandler {
		get {
			return unknownChannelReferenceHandler;
		}
		set {
			this.unknownChannelReferenceHandler = value;
		}
	}

	public virtual IUnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		return UnknownChannelReferenceHandler;
	}

	public virtual void AddSessionListener(ISessionListener listener) {
		ISessionListener.ValidateListener<ISessionListener>(listener);
		// avoid race conditions on notifications while manager is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addSessionListener({})[{}] ignore registration while manager is closing", this, listener);
			return;
		}
		if (this.sessionListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addSessionListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addSessionListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public virtual void RemoveSessionListener(ISessionListener listener) {
		if (listener == null) {
			return;
		}
		ISessionListener.ValidateListener<ISessionListener>(listener);
		if (this.sessionListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removeSessionListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removeSessionListener({})[{}] not registered", this, listener);
			}
		}
	}

	public virtual ISessionListener SessionListenerProxy => sessionListenerProxy;

	public virtual void AddChannelListener(IChannelListener listener) {
		IChannelListener.ValidateListener<IChannelListener>(listener);
		// avoid race conditions on notifications while manager is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addChannelListener({})[{}] ignore registration while session is closing", this, listener);
			return;
		}
		if (this.channelListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public virtual void RemoveChannelListener(IChannelListener listener) {
		if (listener == null) {
			return;
		}
		IChannelListener.ValidateListener<IChannelListener>(listener);
		if (this.channelListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] not registered", this, listener);
			}
		}
	}

	public virtual IChannelListener ChannelListenerProxy => channelListenerProxy;

	public virtual IPortForwardingEventListener PortForwardingEventListenerProxy => tunnelListenerProxy;

	public virtual void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
		IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener);
		// avoid race conditions on notifications while session is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addPortForwardingEventListener({})[{}] ignore registration while session is closing", this, listener);
			return;
		}
		if (this.tunnelListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addPortForwardingEventListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addPortForwardingEventListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public virtual void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener);
		if (this.tunnelListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removePortForwardingEventListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removePortForwardingEventListener({})[{}] not registered", this, listener);
			}
		}
	}

	protected internal virtual void SetupSessionTimeout<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, IFactoryManager where T1_ : AbstractSession {
		SessionTimeoutListener listener = CreateSessionTimeoutListener();
		sessionTimeoutListener.Set(listener);
		AddSessionListener(listener);
	}

	protected internal virtual void RemoveSessionTimeout<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, IFactoryManager where T1_ : AbstractSession {
		StopSessionTimeoutListener(sessionFactory);
	}

	internal sealed class SessionTimeoutListener_1 : SessionTimeoutListener {
		internal SessionTimeoutListener_1(AbstractFactoryManager outer_) {
			this.outer_ = outer_;
		}

		public override void SessionCreated(ISession session) {
			lock (this) {
				base.SessionCreated(session);
				if (!sessions.IsEmpty()) {
					outer_.EnsureTimeoutScheduled();
				}
			}
		}

		public override void SessionClosed(ISession s) {
			lock (this) {
				base.SessionClosed(s);
				if (sessions.IsEmpty()) {
					outer_.CancelSessionTimeout();
				}
			}
		}

		internal readonly AbstractFactoryManager outer_;
	}

	protected internal virtual SessionTimeoutListener CreateSessionTimeoutListener() {
		return new SessionTimeoutListener_1(this);
	}

	private void EnsureTimeoutScheduled() {
		if (((ICloseable)this).IsOpen() && timeoutListenerFuture.Get() == null) {
			timeoutListenerFuture.Set(ScheduledExecutorService.ScheduleAtFixedRate(sessionTimeoutListener.Get(), 1, 1, TimeUnit.SECONDS));
		}
	}

	private void CancelSessionTimeout() {
		ScheduledFuture<object> future = timeoutListenerFuture.GetAndSet(null);
		if (future != null) {
			future.Cancel(true);
		}
	}

	protected internal virtual void StopSessionTimeoutListener<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, IFactoryManager where T1_ : AbstractSession {
		CancelSessionTimeout();
		// remove the sessionTimeoutListener completely; should the SSH server/client be restarted, a new one
		// will be created.
		SessionTimeoutListener listener = sessionTimeoutListener.GetAndSet(null);
		if (listener != null) {
			RemoveSessionListener(listener);
		}
	}

	protected internal virtual void CheckConfig() {
		ValidateUtils.CheckNotNullAndNotEmpty<IKeyExchangeFactory, List<IKeyExchangeFactory>>(KeyExchangeFactories, "KeyExchangeFactories not set");
		if (ScheduledExecutorService == null) {
			SetScheduledExecutorService(ThreadUtils.NewSingleThreadScheduledExecutor(this.ToString() + "-timer"), true);
		}
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ICipher>, List<global::SshdSharp.Common.INamedFactory<ICipher>>>(CipherFactories, "CipherFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ICompression>, List<global::SshdSharp.Common.INamedFactory<ICompression>>>(CompressionFactories, "CompressionFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<IMac>, List<global::SshdSharp.Common.INamedFactory<IMac>>>(MacFactories, "MacFactories not set");
		Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IRandom>>(RandomFactory, "RandomFactory not set");
		if (IoServiceFactoryFactory == null) {
			IIoServiceFactoryFactory defaultFactory = DefaultIoServiceFactoryFactory.GetDefaultIoServiceFactoryFactoryInstance();
			IoServiceFactoryFactory = defaultFactory;
		}
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelClosed {
		add => Sharpen.Events.Add(this, "ChannelClosed", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelClosed = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelClosed", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelInitialized {
		add => Sharpen.Events.Add(this, "ChannelInitialized", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelInitialized = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelInitialized", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelOpenFailure {
		add => Sharpen.Events.Add(this, "ChannelOpenFailure", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenFailure = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenFailure", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelOpenSuccess {
		add => Sharpen.Events.Add(this, "ChannelOpenSuccess", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenSuccess = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenSuccess", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, string> ChannelStateChanged {
		add => Sharpen.Events.Add(this, "ChannelStateChanged", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelStateChanged = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelStateChanged", value);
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

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionClosed {
		add => Sharpen.Events.Add(this, "SessionClosed", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionClosed = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionClosed", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionCreated {
		add => Sharpen.Events.Add(this, "SessionCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, int, string, string, bool> SessionDisconnect {
		add => Sharpen.Events.Add(this, "SessionDisconnect", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionDisconnect = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionDisconnect", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession> SessionEstablished {
		add => Sharpen.Events.Add(this, "SessionEstablished", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEstablished = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEstablished", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, ISessionListener.Event> SessionEvent {
		add => Sharpen.Events.Add(this, "SessionEvent", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionEvent = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionEvent", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, System.Exception> SessionException {
		add => Sharpen.Events.Add(this, "SessionException", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionException = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionException", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>, Map<KexProposalOption, string>, System.Exception> SessionNegotiationEnd {
		add => Sharpen.Events.Add(this, "SessionNegotiationEnd", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationEnd = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationEnd", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>> SessionNegotiationOptionsCreated {
		add => Sharpen.Events.Add(this, "SessionNegotiationOptionsCreated", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationOptionsCreated = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationOptionsCreated", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, Map<KexProposalOption, string>, Map<KexProposalOption, string>> SessionNegotiationStart {
		add => Sharpen.Events.Add(this, "SessionNegotiationStart", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionNegotiationStart = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionNegotiationStart", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationLine {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationLine", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationLine = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationLine", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationReceived {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationReceived", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationReceived = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationReceived", value);
	}

	/// <summary>Raised where <see cref="AddSessionListener"/> would tell a listener.</summary>
	public event System.Action<ISession, string, List<string>> SessionPeerIdentificationSend {
		add => Sharpen.Events.Add(this, "SessionPeerIdentificationSend", value, () => {
			var listener = new ISessionListener.Handlers { WhenSessionPeerIdentificationSend = value };
			AddSessionListener(listener);
			return () => RemoveSessionListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "SessionPeerIdentificationSend", value);
	}
}
