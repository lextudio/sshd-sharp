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
using ChannelStreamWriterResolver = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using Closeable = SshdSharp.Common.Closeable;
using Compression = SshdSharp.Common.Compression.Compression;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultIoServiceFactoryFactory = SshdSharp.Common.Io.DefaultIoServiceFactoryFactory;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using FactoryManager = SshdSharp.Common.FactoryManager;
using FileSystemFactory = SshdSharp.Common.File.FileSystemFactory;
using ForwarderFactory = SshdSharp.Common.Forward.ForwarderFactory;
using ForwardingFilter = SshdSharp.Server.Forward.ForwardingFilter;
using IoServiceEventListener = SshdSharp.Common.Io.IoServiceEventListener;
using IoServiceFactory = SshdSharp.Common.Io.IoServiceFactory;
using IoServiceFactoryFactory = SshdSharp.Common.Io.IoServiceFactoryFactory;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using Mac = SshdSharp.Common.Mac.Mac;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using Random = SshdSharp.Common.Random.Random;
using ReservedSessionMessagesHandler = SshdSharp.Common.Session.ReservedSessionMessagesHandler;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using Session = SshdSharp.Common.Session.Session;
using SessionDisconnectHandler = SshdSharp.Common.Session.SessionDisconnectHandler;
using SessionListener = SshdSharp.Common.Session.SessionListener;
using SessionTimeoutListener = SshdSharp.Common.Session.Helpers.SessionTimeoutListener;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SyspropsMapWrapper = SshdSharp.Common.SyspropsMapWrapper;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using UnknownChannelReferenceHandler = SshdSharp.Common.Session.UnknownChannelReferenceHandler;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using VersionProperties = SshdSharp.Common.Config.VersionProperties;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractFactoryManager : AbstractKexFactoryManager, FactoryManager {
	protected internal IoServiceFactoryFactory ioServiceFactoryFactory;

	protected internal IoServiceFactory ioServiceFactory;

	protected internal global::SshdSharp.Common.Factory<Random> randomFactory;

	protected internal List<ChannelFactory> channelFactories;

	protected internal SshAgentFactory agentFactory;

	protected internal ScheduledExecutorService executor;

	protected internal bool shutdownExecutor;

	protected internal ForwarderFactory forwarderFactory;

	protected internal ForwardingFilter forwardingFilter;

	protected internal FileSystemFactory fileSystemFactory;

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

	private ReservedSessionMessagesHandler reservedSessionMessagesHandler;

	private SessionDisconnectHandler sessionDisconnectHandler;

	private ChannelStreamWriterResolver channelStreamWriterResolver;

	private UnknownChannelReferenceHandler unknownChannelReferenceHandler;

	private IoServiceEventListener eventListener;

	protected internal AbstractFactoryManager() {
		sessionListenerProxy = EventListenerUtils.Sessions(sessionListeners);
		channelListenerProxy = EventListenerUtils.Channels(channelListeners);
		tunnelListenerProxy = EventListenerUtils.Tunnels(tunnelListeners);
	}

	public virtual IoServiceFactory GetIoServiceFactory() {
		lock (ioServiceFactoryFactory) {
			if (ioServiceFactory == null) {
				ioServiceFactory = ioServiceFactoryFactory.Create(this);
			}
		}
		return ioServiceFactory;
	}

	public virtual IoServiceFactoryFactory GetIoServiceFactoryFactory() {
		return ioServiceFactoryFactory;
	}

	public virtual void SetIoServiceFactoryFactory(IoServiceFactoryFactory ioServiceFactory) {
		this.ioServiceFactoryFactory = ioServiceFactory;
	}

	public virtual IoServiceEventListener GetIoServiceEventListener() {
		return eventListener;
	}

	public virtual void SetIoServiceEventListener(IoServiceEventListener listener) {
		eventListener = listener;
	}

	public virtual global::SshdSharp.Common.Factory<Random> GetRandomFactory() {
		return randomFactory;
	}

	public virtual void SetRandomFactory(global::SshdSharp.Common.Factory<Random> randomFactory) {
		this.randomFactory = randomFactory;
	}

	public virtual Map<string, object> GetProperties() {
		return properties;
	}

	public virtual int GetAttributesCount() {
		return attributes.Size();
	}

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

	public virtual PropertyResolver GetParentPropertyResolver() {
		return parentResolver;
	}

	public virtual void SetParentPropertyResolver(PropertyResolver parent) {
		parentResolver = parent;
	}

	public virtual string GetVersion() {
		string version = VersionProperties.GetVersionProperties().GetOrDefault(VersionProperties.REPORTED_VERSION, FactoryManager.DEFAULT_VERSION);
		return version.ToUpperCase();
	}

	public virtual List<ChannelFactory> GetChannelFactories() {
		return channelFactories;
	}

	public virtual void SetChannelFactories<T0_>(List<T0_> channelFactories) where T0_ : class, ChannelFactory {
		this.channelFactories = Collections.ListOf<ChannelFactory>(channelFactories);
	}

	public virtual int GetNioWorkers() {
		return CoreModuleProperties.NIO_WORKERS.GetRequired(this).Value;
	}

	public virtual void SetNioWorkers(int nioWorkers) {
		CoreModuleProperties.NIO_WORKERS.Set(this, nioWorkers);
	}

	public virtual SshAgentFactory GetAgentFactory() {
		return agentFactory;
	}

	public virtual void SetAgentFactory(SshAgentFactory agentFactory) {
		this.agentFactory = agentFactory;
	}

	public virtual ScheduledExecutorService GetScheduledExecutorService() {
		return executor;
	}

	public virtual void SetScheduledExecutorService(ScheduledExecutorService executor) {
		SetScheduledExecutorService(executor, false);
	}

	public virtual void SetScheduledExecutorService(ScheduledExecutorService executor, bool shutdownExecutor) {
		this.executor = executor;
		this.shutdownExecutor = shutdownExecutor;
	}

	public virtual ForwarderFactory GetForwarderFactory() {
		return forwarderFactory;
	}

	public virtual void SetForwarderFactory(ForwarderFactory forwarderFactory) {
		this.forwarderFactory = forwarderFactory;
	}

	public virtual ForwardingFilter GetForwardingFilter() {
		return forwardingFilter;
	}

	public virtual void SetForwardingFilter(ForwardingFilter forwardingFilter) {
		this.forwardingFilter = forwardingFilter;
	}

	public virtual FileSystemFactory GetFileSystemFactory() {
		return fileSystemFactory;
	}

	public virtual void SetFileSystemFactory(FileSystemFactory fileSystemFactory) {
		this.fileSystemFactory = fileSystemFactory;
	}

	public virtual List<ServiceFactory> GetServiceFactories() {
		return serviceFactories;
	}

	public virtual void SetServiceFactories<T0_>(List<T0_> serviceFactories) where T0_ : class, ServiceFactory {
		this.serviceFactories = Collections.ListOf<ServiceFactory>(serviceFactories);
	}

	public virtual List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> GetGlobalRequestHandlers() {
		return globalRequestHandlers;
	}

	public virtual void SetGlobalRequestHandlers(List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> globalRequestHandlers) {
		this.globalRequestHandlers = globalRequestHandlers;
	}

	public virtual ReservedSessionMessagesHandler GetReservedSessionMessagesHandler() {
		return reservedSessionMessagesHandler;
	}

	public virtual void SetReservedSessionMessagesHandler(ReservedSessionMessagesHandler handler) {
		reservedSessionMessagesHandler = handler;
	}

	public virtual SessionDisconnectHandler GetSessionDisconnectHandler() {
		return sessionDisconnectHandler;
	}

	public virtual void SetSessionDisconnectHandler(SessionDisconnectHandler sessionDisconnectHandler) {
		this.sessionDisconnectHandler = sessionDisconnectHandler;
	}

	public virtual ChannelStreamWriterResolver GetChannelStreamWriterResolver() {
		return channelStreamWriterResolver;
	}

	public virtual void SetChannelStreamWriterResolver(ChannelStreamWriterResolver resolver) {
		channelStreamWriterResolver = resolver;
	}

	public virtual UnknownChannelReferenceHandler GetUnknownChannelReferenceHandler() {
		return unknownChannelReferenceHandler;
	}

	public virtual void SetUnknownChannelReferenceHandler(UnknownChannelReferenceHandler unknownChannelReferenceHandler) {
		this.unknownChannelReferenceHandler = unknownChannelReferenceHandler;
	}

	public virtual UnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		return GetUnknownChannelReferenceHandler();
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

	public virtual SessionListener GetSessionListenerProxy() {
		return sessionListenerProxy;
	}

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

	public virtual ChannelListener GetChannelListenerProxy() {
		return channelListenerProxy;
	}

	public virtual PortForwardingEventListener GetPortForwardingEventListenerProxy() {
		return tunnelListenerProxy;
	}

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
			timeoutListenerFuture.Set(GetScheduledExecutorService().ScheduleAtFixedRate(sessionTimeoutListener.Get(), 1, 1, TimeUnit.SECONDS));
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
		ValidateUtils.CheckNotNullAndNotEmpty<KeyExchangeFactory, List<KeyExchangeFactory>>(GetKeyExchangeFactories(), "KeyExchangeFactories not set");
		if (GetScheduledExecutorService() == null) {
			SetScheduledExecutorService(ThreadUtils.NewSingleThreadScheduledExecutor(this.ToString() + "-timer"), true);
		}
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(GetCipherFactories(), "CipherFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Compression>, List<global::SshdSharp.Common.NamedFactory<Compression>>>(GetCompressionFactories(), "CompressionFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(GetMacFactories(), "MacFactories not set");
		Objects.RequireNonNull<global::SshdSharp.Common.Factory<Random>>(GetRandomFactory(), "RandomFactory not set");
		if (GetIoServiceFactoryFactory() == null) {
			IoServiceFactoryFactory defaultFactory = DefaultIoServiceFactoryFactory.GetDefaultIoServiceFactoryFactoryInstance();
			SetIoServiceFactoryFactory(defaultFactory);
		}
	}
}
