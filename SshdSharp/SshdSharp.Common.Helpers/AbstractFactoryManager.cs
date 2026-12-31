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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelListener = SshdSharp.Common.Channel.ChannelListener;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using Closeable = SshdSharp.Common.Closeable;
using Compression = SshdSharp.Common.Compression.Compression;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultIoServiceFactoryFactory = SshdSharp.Common.Io.DefaultIoServiceFactoryFactory;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using FactoryManager = SshdSharp.Common.FactoryManager;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using Mac = SshdSharp.Common.Mac.Mac;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using Random = SshdSharp.Common.Random.Random;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using Session = SshdSharp.Common.Session.Session;
using SessionListener = SshdSharp.Common.Session.SessionListener;
using SessionTimeoutListener = SshdSharp.Common.Session.Helpers.SessionTimeoutListener;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SyspropsMapWrapper = SshdSharp.Common.SyspropsMapWrapper;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using VersionProperties = SshdSharp.Common.Config.VersionProperties;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractFactoryManager : AbstractKexFactoryManager, FactoryManager {
	protected internal global::SshdSharp.Common.Io.IoServiceFactoryFactory ioServiceFactoryFactory;

	protected internal global::SshdSharp.Common.Io.IoServiceFactory ioServiceFactory;

	protected internal global::SshdSharp.Common.Factory<Random> randomFactory;

	protected internal List<ChannelFactory> channelFactories;

	protected internal SshAgentFactory agentFactory;

	protected internal global::Sharpen.ScheduledExecutorService executor;

	protected internal bool shutdownExecutor;

	protected internal global::SshdSharp.Common.Forward.ForwarderFactory forwarderFactory;

	protected internal global::SshdSharp.Server.Forward.ForwardingFilter forwardingFilter;

	protected internal global::SshdSharp.Common.File.FileSystemFactory fileSystemFactory;

	protected internal List<ServiceFactory> serviceFactories;

	protected internal List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> globalRequestHandlers;

	protected internal readonly AtomicReference<SessionTimeoutListener> sessionTimeoutListener = new AtomicReference<SessionTimeoutListener>();

	protected internal readonly AtomicReference<ScheduledFuture<object>> timeoutListenerFuture = new AtomicReference<ScheduledFuture<object>>();

	protected internal readonly Collection<SessionListener> sessionListeners = new CopyOnWriteArraySet<SessionListener>();

	protected internal readonly SessionListener sessionListenerProxy;

	protected internal readonly Collection<ChannelListener> channelListeners = new CopyOnWriteArraySet<ChannelListener>();

	protected internal readonly ChannelListener channelListenerProxy;

	protected internal readonly Collection<PortForwardingEventListener> tunnelListeners = new CopyOnWriteArraySet<PortForwardingEventListener>();

	protected internal readonly PortForwardingEventListener tunnelListenerProxy;

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly Map<object, object> attributes = new ConcurrentHashMap<object, object>();

	private PropertyResolver parentResolver = SyspropsMapWrapper.SYSPROPS_RESOLVER;

	private global::SshdSharp.Common.Session.ReservedSessionMessagesHandler reservedSessionMessagesHandler;

	private global::SshdSharp.Common.Session.SessionDisconnectHandler sessionDisconnectHandler;

	private global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver channelStreamWriterResolver;

	private global::SshdSharp.Common.Session.UnknownChannelReferenceHandler unknownChannelReferenceHandler;

	private global::SshdSharp.Common.Io.IoServiceEventListener eventListener;

	protected internal AbstractFactoryManager() {
		sessionListenerProxy = EventListenerUtils.Sessions(sessionListeners);
		channelListenerProxy = EventListenerUtils.Channels(channelListeners);
		tunnelListenerProxy = EventListenerUtils.Tunnels(tunnelListeners);
	}

	public virtual global::SshdSharp.Common.Io.IoServiceFactory IoServiceFactory {
		get {
			lock (ioServiceFactoryFactory) {
				if (ioServiceFactory == null) {
					ioServiceFactory = ioServiceFactoryFactory.Create(this);
				}
			}
			return ioServiceFactory;
		}
	}

	public virtual global::SshdSharp.Common.Io.IoServiceFactoryFactory IoServiceFactoryFactory {
		get {
			return ioServiceFactoryFactory;
		}
		set {
			this.ioServiceFactoryFactory = value;
		}
	}

	public virtual global::SshdSharp.Common.Io.IoServiceEventListener IoServiceEventListener {
		get {
			return eventListener;
		}
		set {
			eventListener = value;
		}
	}

	public virtual global::SshdSharp.Common.Factory<Random> RandomFactory => randomFactory;

	public virtual void SetRandomFactory(global::SshdSharp.Common.Factory<Random> randomFactory) {
		this.randomFactory = randomFactory;
	}

	public virtual Map<string, object> Properties => properties;

	public virtual int AttributesCount => attributes.Size();

	public virtual T GetAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Get(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual Collection<object> AttributeKeys() {
		return attributes.IsEmpty() ? Collections.EmptySet<object>() : new HashSet<object>(attributes.KeySet());
	}

	public virtual T ComputeAttributeIfAbsent<T>(AttributeRepository.AttributeKey<T> key, Function<AttributeRepository.AttributeKey<T>, T> resolver) {
		return (T)(object)attributes.ComputeIfAbsent(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"), new FunctionLambda<object, object>((k) => resolver.Apply(key)));
	}

	public virtual T SetAttribute<T>(AttributeRepository.AttributeKey<T> key, T value) {
		return (T)(object)attributes.Put(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"), Objects.RequireNonNull<T>(value, "No value"));
	}

	public virtual T RemoveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Remove(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual void ClearAttributes() {
		attributes.Clear();
	}

	public virtual PropertyResolver ParentPropertyResolver => parentResolver;

	public virtual void SetParentPropertyResolver(PropertyResolver parent) {
		parentResolver = parent;
	}

	public virtual string Version {
		get {
			string version = VersionProperties.GetVersionProperties().GetOrDefault(VersionProperties.REPORTED_VERSION, FactoryManager.DEFAULT_VERSION);
			return version.ToUpperCase();
		}
	}

	public virtual List<ChannelFactory> ChannelFactories => channelFactories;

	public virtual void SetChannelFactories<T0_>(List<T0_> channelFactories) where T0_ : class, ChannelFactory {
		this.channelFactories = Collections.ListOf<ChannelFactory>(channelFactories);
	}

	public virtual int NioWorkers {
		get {
			return CoreModuleProperties.NIO_WORKERS.GetRequired(this).Value;
		}
		set {
			CoreModuleProperties.NIO_WORKERS.Set(this, value);
		}
	}

	public virtual SshAgentFactory AgentFactory => agentFactory;

	public virtual void SetAgentFactory(SshAgentFactory agentFactory) {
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

	public virtual global::SshdSharp.Common.Forward.ForwarderFactory ForwarderFactory => forwarderFactory;

	public virtual void SetForwarderFactory(global::SshdSharp.Common.Forward.ForwarderFactory forwarderFactory) {
		this.forwarderFactory = forwarderFactory;
	}

	public virtual global::SshdSharp.Server.Forward.ForwardingFilter ForwardingFilter => forwardingFilter;

	public virtual void SetForwardingFilter(global::SshdSharp.Server.Forward.ForwardingFilter forwardingFilter) {
		this.forwardingFilter = forwardingFilter;
	}

	public virtual global::SshdSharp.Common.File.FileSystemFactory FileSystemFactory => fileSystemFactory;

	public virtual void SetFileSystemFactory(global::SshdSharp.Common.File.FileSystemFactory fileSystemFactory) {
		this.fileSystemFactory = fileSystemFactory;
	}

	public virtual List<ServiceFactory> ServiceFactories => serviceFactories;

	public virtual void SetServiceFactories<T0_>(List<T0_> serviceFactories) where T0_ : class, ServiceFactory {
		this.serviceFactories = Collections.ListOf<ServiceFactory>(serviceFactories);
	}

	public virtual List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> GlobalRequestHandlers => globalRequestHandlers;

	public virtual void SetGlobalRequestHandlers(List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> globalRequestHandlers) {
		this.globalRequestHandlers = globalRequestHandlers;
	}

	public virtual global::SshdSharp.Common.Session.ReservedSessionMessagesHandler ReservedSessionMessagesHandler {
		get {
			return reservedSessionMessagesHandler;
		}
		set {
			reservedSessionMessagesHandler = value;
		}
	}

	public virtual global::SshdSharp.Common.Session.SessionDisconnectHandler SessionDisconnectHandler {
		get {
			return sessionDisconnectHandler;
		}
		set {
			this.sessionDisconnectHandler = value;
		}
	}

	public virtual global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver ChannelStreamWriterResolver {
		get {
			return channelStreamWriterResolver;
		}
		set {
			channelStreamWriterResolver = value;
		}
	}

	public virtual global::SshdSharp.Common.Session.UnknownChannelReferenceHandler UnknownChannelReferenceHandler {
		get {
			return unknownChannelReferenceHandler;
		}
		set {
			this.unknownChannelReferenceHandler = value;
		}
	}

	public virtual global::SshdSharp.Common.Session.UnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		return UnknownChannelReferenceHandler;
	}

	public virtual void AddSessionListener(SessionListener listener) {
		SessionListener.ValidateListener<SessionListener>(listener);
		// avoid race conditions on notifications while manager is being closed
		if (!((Closeable)this).IsOpen()) {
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

	public virtual void RemoveSessionListener(SessionListener listener) {
		if (listener == null) {
			return;
		}
		SessionListener.ValidateListener<SessionListener>(listener);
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

	public virtual SessionListener SessionListenerProxy => sessionListenerProxy;

	public virtual void AddChannelListener(ChannelListener listener) {
		ChannelListener.ValidateListener<ChannelListener>(listener);
		// avoid race conditions on notifications while manager is being closed
		if (!((Closeable)this).IsOpen()) {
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

	public virtual void RemoveChannelListener(ChannelListener listener) {
		if (listener == null) {
			return;
		}
		ChannelListener.ValidateListener<ChannelListener>(listener);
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

	public virtual ChannelListener ChannelListenerProxy => channelListenerProxy;

	public virtual PortForwardingEventListener PortForwardingEventListenerProxy => tunnelListenerProxy;

	public virtual void AddPortForwardingEventListener(PortForwardingEventListener listener) {
		PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener);
		// avoid race conditions on notifications while session is being closed
		if (!((Closeable)this).IsOpen()) {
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

	public virtual void RemovePortForwardingEventListener(PortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener);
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

	protected internal virtual void SetupSessionTimeout<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, FactoryManager where T1_ : AbstractSession {
		SessionTimeoutListener listener = CreateSessionTimeoutListener();
		sessionTimeoutListener.Set(listener);
		AddSessionListener(listener);
	}

	protected internal virtual void RemoveSessionTimeout<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, FactoryManager where T1_ : AbstractSession {
		StopSessionTimeoutListener(sessionFactory);
	}

	internal sealed class SessionTimeoutListener_1 : SessionTimeoutListener {
		internal SessionTimeoutListener_1(AbstractFactoryManager outer_) {
			this.outer_ = outer_;
		}

		public override void SessionCreated(Session session) {
			lock (this) {
				base.SessionCreated(session);
				if (!sessions.IsEmpty()) {
					outer_.EnsureTimeoutScheduled();
				}
			}
		}

		public override void SessionClosed(Session s) {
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
		if (((Closeable)this).IsOpen() && timeoutListenerFuture.Get() == null) {
			timeoutListenerFuture.Set(ScheduledExecutorService.ScheduleAtFixedRate(sessionTimeoutListener.Get(), 1, 1, TimeUnit.SECONDS));
		}
	}

	private void CancelSessionTimeout() {
		ScheduledFuture<object> future = timeoutListenerFuture.GetAndSet(null);
		if (future != null) {
			future.Cancel(true);
		}
	}

	protected internal virtual void StopSessionTimeoutListener<T0_, T1_>(global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<T0_, T1_> sessionFactory) where T0_ : class, FactoryManager where T1_ : AbstractSession {
		CancelSessionTimeout();
		// remove the sessionTimeoutListener completely; should the SSH server/client be restarted, a new one
		// will be created.
		SessionTimeoutListener listener = sessionTimeoutListener.GetAndSet(null);
		if (listener != null) {
			RemoveSessionListener(listener);
		}
	}

	protected internal virtual void CheckConfig() {
		ValidateUtils.CheckNotNullAndNotEmpty<KeyExchangeFactory, List<KeyExchangeFactory>>(KeyExchangeFactories, "KeyExchangeFactories not set");
		if (ScheduledExecutorService == null) {
			SetScheduledExecutorService(ThreadUtils.NewSingleThreadScheduledExecutor(this.ToString() + "-timer"), true);
		}
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(CipherFactories, "CipherFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Compression>, List<global::SshdSharp.Common.NamedFactory<Compression>>>(CompressionFactories, "CompressionFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(MacFactories, "MacFactories not set");
		Objects.RequireNonNull<global::SshdSharp.Common.Factory<Random>>(RandomFactory, "RandomFactory not set");
		if (IoServiceFactoryFactory == null) {
			global::SshdSharp.Common.Io.IoServiceFactoryFactory defaultFactory = DefaultIoServiceFactoryFactory.GetDefaultIoServiceFactoryFactoryInstance();
			IoServiceFactoryFactory = defaultFactory;
		}
	}
}
