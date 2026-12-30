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
namespace SshdSharp.Server;

using Sharpen;
using AbstractFactoryManager = SshdSharp.Common.Helpers.AbstractFactoryManager;
using AbstractSession = SshdSharp.Common.Session.Helpers.AbstractSession;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using Closeable = SshdSharp.Common.Closeable;
using CommandFactory = SshdSharp.Server.Command.CommandFactory;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using FileSystemFactory = SshdSharp.Common.File.FileSystemFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostBasedAuthenticator = SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator;
using HostKeyCertificateProvider = SshdSharp.Common.Keyprovider.HostKeyCertificateProvider;
using IoAcceptor = SshdSharp.Common.Io.IoAcceptor;
using IoServiceFactory = SshdSharp.Common.Io.IoServiceFactory;
using IoSession = SshdSharp.Common.Io.IoSession;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator;
using PasswordAuthenticator = SshdSharp.Server.Auth.Password.PasswordAuthenticator;
using PublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator;
using ServerConnectionServiceFactory = SshdSharp.Server.Session.ServerConnectionServiceFactory;
using ServerProxyAcceptor = SshdSharp.Server.Session.ServerProxyAcceptor;
using ServerUserAuthServiceFactory = SshdSharp.Server.Session.ServerUserAuthServiceFactory;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SessionFactory = SshdSharp.Server.Session.SessionFactory;
using ShellFactory = SshdSharp.Server.Shell.ShellFactory;
using SubsystemFactory = SshdSharp.Server.Subsystem.SubsystemFactory;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * <p>
 * The SshServer class is the main entry point for the server side of the SSH protocol.
 * </p>
 *
 * <p>
 * The SshServer has to be configured before being started. Such configuration can be done either using a dependency
 * injection mechanism (such as the Spring framework) or programmatically. Basic setup is usually done using the
 * {@link #setUpDefaultServer()} method, which will known ciphers, macs, channels, etc... Besides this basic setup, a
 * few things have to be manually configured such as the port number, {@link Factory}, the
 * {@link org.apache.sshd.common.keyprovider.KeyPairProvider} and the {@link PasswordAuthenticator}.
 * </p>
 *
 * <p>
 * Some properties can also be configured using the {@link PropertyResolverUtils} {@code updateProperty} methods.
 * </p>
 *
 * Once the SshServer instance has been configured, it can be started using the {@link #start()} method and stopped
 * using the {@link #stop()} method.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    ServerFactoryManager
 * @see    org.apache.sshd.common.FactoryManager
 */
public class SshServer : AbstractFactoryManager, ServerFactoryManager {
	public static readonly global::SshdSharp.Common.Factory<SshServer> DEFAULT_SSH_SERVER_FACTORY = new global::SshdSharp.Common.FactoryLambda<SshServer>(() => new SshServer());

	public static readonly List<ServiceFactory> DEFAULT_SERVICE_FACTORIES = Collections.UnmodifiableList<ServiceFactory>(Arrays.AsList<ServiceFactory>(ServerUserAuthServiceFactory.INSTANCE, ServerConnectionServiceFactory.INSTANCE));

	protected internal IoAcceptor acceptor;

	protected internal string host;

	protected internal int port;

	private ServerProxyAcceptor proxyAcceptor;

	private ShellFactory shellFactory;

	private SessionFactory sessionFactory;

	private CommandFactory commandFactory;

	private List<SubsystemFactory> subsystemFactories;

	private List<UserAuthFactory> userAuthFactories;

	private KeyPairProvider keyPairProvider;

	private HostKeyCertificateProvider hostKeyCertificateProvider;

	private PasswordAuthenticator passwordAuthenticator;

	private PublickeyAuthenticator publickeyAuthenticator;

	private KeyboardInteractiveAuthenticator interactiveAuthenticator;

	private HostBasedAuthenticator hostBasedAuthenticator;

	private readonly AtomicBoolean started = new AtomicBoolean(false);

	public SshServer() {
	}

	public virtual string GetHost() {
		return host;
	}

	public virtual void SetHost(string host) {
		this.host = host;
	}

	public virtual int GetPort() {
		return port;
	}

	/*
	 * Configure the port number to use for this SSH server.
	 *
	 * @param port the port number for this SSH server
	 */
	public virtual void SetPort(int port) {
		this.port = port;
	}

	/*
	 * @return The currently bound addresses - valid only after server {@link #start() started} and while not
	 *         {@link #stop() stopped}
	 */
	public virtual Set<SocketAddress> GetBoundAddresses() {
		return (acceptor == null) ? Collections.EmptySet<SocketAddress>() : acceptor.GetBoundAddresses();
	}

	public virtual List<UserAuthFactory> GetUserAuthFactories() {
		return userAuthFactories;
	}

	public virtual void SetUserAuthFactories(List<UserAuthFactory> userAuthFactories) {
		this.userAuthFactories = userAuthFactories;
	}

	public virtual ShellFactory GetShellFactory() {
		return shellFactory;
	}

	public virtual void SetShellFactory(ShellFactory shellFactory) {
		this.shellFactory = shellFactory;
	}

	public virtual SessionFactory GetSessionFactory() {
		return sessionFactory;
	}

	public virtual void SetSessionFactory(SessionFactory sessionFactory) {
		this.sessionFactory = sessionFactory;
	}

	public virtual ServerProxyAcceptor GetServerProxyAcceptor() {
		return proxyAcceptor;
	}

	public virtual void SetServerProxyAcceptor(ServerProxyAcceptor proxyAcceptor) {
		this.proxyAcceptor = proxyAcceptor;
	}

	public virtual CommandFactory GetCommandFactory() {
		return commandFactory;
	}

	public virtual void SetCommandFactory(CommandFactory commandFactory) {
		this.commandFactory = commandFactory;
	}

	public virtual List<SubsystemFactory> GetSubsystemFactories() {
		return subsystemFactories;
	}

	public virtual void SetSubsystemFactories<T0_>(List<T0_> subsystemFactories) where T0_ : class, SubsystemFactory {
		this.subsystemFactories = Collections.ListOf<SubsystemFactory>(subsystemFactories);
	}

	public virtual PasswordAuthenticator GetPasswordAuthenticator() {
		return passwordAuthenticator;
	}

	public virtual void SetPasswordAuthenticator(PasswordAuthenticator passwordAuthenticator) {
		this.passwordAuthenticator = passwordAuthenticator;
	}

	public virtual PublickeyAuthenticator GetPublickeyAuthenticator() {
		return publickeyAuthenticator;
	}

	public virtual void SetPublickeyAuthenticator(PublickeyAuthenticator publickeyAuthenticator) {
		this.publickeyAuthenticator = publickeyAuthenticator;
	}

	public virtual KeyboardInteractiveAuthenticator GetKeyboardInteractiveAuthenticator() {
		return interactiveAuthenticator;
	}

	public virtual void SetKeyboardInteractiveAuthenticator(KeyboardInteractiveAuthenticator interactiveAuthenticator) {
		this.interactiveAuthenticator = interactiveAuthenticator;
	}

	public virtual HostBasedAuthenticator GetHostBasedAuthenticator() {
		return hostBasedAuthenticator;
	}

	public virtual void SetHostBasedAuthenticator(HostBasedAuthenticator hostBasedAuthenticator) {
		this.hostBasedAuthenticator = hostBasedAuthenticator;
	}

	public virtual KeyPairProvider GetKeyPairProvider() {
		return keyPairProvider;
	}

	public virtual void SetKeyPairProvider(KeyPairProvider keyPairProvider) {
		this.keyPairProvider = keyPairProvider;
	}

	public virtual HostKeyCertificateProvider GetHostKeyCertificateProvider() {
		return hostKeyCertificateProvider;
	}

	public virtual void SetHostKeyCertificateProvider(HostKeyCertificateProvider hostKeyCertificateProvider) {
		this.hostKeyCertificateProvider = hostKeyCertificateProvider;
	}

	protected internal override void CheckConfig() {
		base.CheckConfig();
		ValidateUtils.CheckTrue(GetPort() >= 0, "Bad port number: %d", Integer.ValueOf(GetPort()));
		List<UserAuthFactory> authFactories = ServerAuthenticationManager.ResolveUserAuthFactories(this);
		SetUserAuthFactories(ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(authFactories, "UserAuthFactories not set"));
		ValidateUtils.CheckNotNullAndNotEmpty<ChannelFactory, List<ChannelFactory>>(GetChannelFactories(), "ChannelFactories not set");
		Objects.RequireNonNull<KeyPairProvider>(GetKeyPairProvider(), "HostKeyProvider not set");
		Objects.RequireNonNull<FileSystemFactory>(GetFileSystemFactory(), "FileSystemFactory not set");
		if (GenericUtils.IsEmpty(GetServiceFactories())) {
			SetServiceFactories(DEFAULT_SERVICE_FACTORIES);
		}
	}

	public virtual bool IsStarted() {
		return started.Get();
	}

	/*
	 * Start the SSH server and accept incoming exceptions on the configured port. Ignored if already
	 * {@link #isStarted() started}
	 *
	 * @throws IOException If failed to start
	 */
	public virtual void Start() {
		if (IsClosed()) {
			throw new System.InvalidOperationException("Can not start the server again");
		}
		if (IsStarted()) {
			return;
		}
		CheckConfig();
		if (sessionFactory == null) {
			sessionFactory = CreateSessionFactory();
		}
		acceptor = CreateAcceptor();
		SetupSessionTimeout(sessionFactory);
		string hostsList = GetHost();
		if (!GenericUtils.IsEmpty(Strings.Chars(hostsList))) {
			string[] hosts = GenericUtils.Split(hostsList, ',');
			foreach (string host in hosts) {
				if (log.IsDebugEnabled()) {
					log.Debug("start() - resolve bind host={}", host);
				}
				InetAddress[] inetAddresses = InetAddress.GetAllByName(host);
				foreach (InetAddress inetAddress in inetAddresses) {
					if (log.IsTraceEnabled()) {
						log.Trace("start() - bind host={} / {}", host, inetAddress);
					}
					acceptor.Bind(new InetSocketAddress(inetAddress, port));
					if (port == 0) {
						SocketAddress selectedAddress = GenericUtils.Head<SocketAddress>(acceptor.GetBoundAddresses());
						port = ((InetSocketAddress)selectedAddress).GetPort();
						log.Info("start() listen on auto-allocated port={}", port);
					}
				}
			}
		}
		else {
			acceptor.Bind(new InetSocketAddress(port));
			if (port == 0) {
				SocketAddress selectedAddress = GenericUtils.Head<SocketAddress>(acceptor.GetBoundAddresses());
				port = ((InetSocketAddress)selectedAddress).GetPort();
				log.Info("start() listen on auto-allocated port={}", port);
			}
		}
		started.Set(true);
	}

	/*
	 * Stop the SSH server. This method will block until all resources are actually disposed.
	 *
	 * @throws IOException if stopping failed somehow
	 */
	public virtual void Stop() {
		Stop(false);
	}

	public virtual void Stop(bool immediately) {
		if (!started.GetAndSet(false)) {
			return;
		}
		try {
			Duration maxWait = immediately ? CoreModuleProperties.STOP_WAIT_TIME.GetRequired(this) : Duration.OfMillis(Long.MAX_VALUE);
			bool successful = Close(immediately).Await(maxWait);
			if (!successful) {
				throw new SocketTimeoutException("Failed to receive closure confirmation within " + maxWait + " millis");
			}
		}
		finally {
			// clear the attributes since we close stop the server
			ClearAttributes();
		}
	}

	public virtual void Open() {
		Start();
	}

	protected internal override Closeable GetInnerCloseable() {
		object closeId = ToString();
		return Builder().Run(closeId, new RunnableLambda(() => RemoveSessionTimeout(sessionFactory))).Sequential(acceptor, ioServiceFactory).Run(closeId, new RunnableLambda(() => {
			acceptor = null;
			ioServiceFactory = null;
			if (shutdownExecutor && (executor != null) && (!executor.IsShutdown())) {
				try {
					executor.ShutdownNow();
				}
				finally {
					executor = null;
				}
			}
		})).Build();
	}

	/*
	 * Obtain the list of active sessions.
	 *
	 * @return A {@link List} of the currently active session
	 */
	public virtual List<AbstractSession> GetActiveSessions() {
		List<AbstractSession> sessions = new ArrayList<AbstractSession>();
		foreach (IoSession ioSession in acceptor.GetManagedSessions().Values()) {
			AbstractSession session = AbstractSession.GetSession(ioSession, true);
			if (session != null) {
				sessions.Add(session);
			}
		}
		return sessions;
	}

	protected internal virtual IoAcceptor CreateAcceptor() {
		IoServiceFactory ioFactory = GetIoServiceFactory();
		SessionFactory sessFactory = GetSessionFactory();
		return ioFactory.CreateAcceptor(sessFactory);
	}

	protected internal virtual SessionFactory CreateSessionFactory() {
		return new SessionFactory(this);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Integer.ToHexString(GetHashCode()) + "]" + "(port=" + GetPort() + ")";
	}

	/*
	 * Setup a default server
	 *
	 * @return a newly create {@link SshServer} with default configurations
	 */
	public static SshServer SetUpDefaultServer() {
		ServerBuilder builder = ServerBuilder.Builder();
		return builder.Build();
	}
}
