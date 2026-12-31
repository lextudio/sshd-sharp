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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoAcceptor = SshdSharp.Common.Io.IoAcceptor;
using IoSession = SshdSharp.Common.Io.IoSession;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using PasswordAuthenticator = SshdSharp.Server.Auth.Password.PasswordAuthenticator;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using ServerConnectionServiceFactory = SshdSharp.Server.Session.ServerConnectionServiceFactory;
using ServerUserAuthServiceFactory = SshdSharp.Server.Session.ServerUserAuthServiceFactory;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SubsystemFactory = SshdSharp.Server.Subsystem.SubsystemFactory;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>The SshServer class is the main entry point for the server side of the SSH protocol.</summary>
/// <seealso cref="ServerFactoryManager"/>
/// <seealso cref="FactoryManager"/>
/// <remarks>
/// <para>
/// The SshServer has to be configured before being started. Such configuration can be done either using a dependency
/// injection mechanism (such as the Spring framework) or programmatically. Basic setup is usually done using the
/// <see cref="SshServer.SetUpDefaultServer"/> method, which will known ciphers, macs, channels, etc... Besides this basic setup, a
/// few things have to be manually configured such as the port number, <see cref="global::SshdSharp.Common.Factory{T}"/>, the
/// <see cref="KeyPairProvider"/> and the <see cref="PasswordAuthenticator"/>.
/// </para>
///
/// <para>
/// Some properties can also be configured using the <see cref="PropertyResolverUtils"/> <c>updateProperty</c> methods.
/// </para>
///
/// Once the SshServer instance has been configured, it can be started using the <see cref="SshServer.Start"/> method and stopped
/// using the <see cref="SshServer.Stop"/> method.
/// </remarks>
public class SshServer : AbstractFactoryManager, ServerFactoryManager {
	[Sharpen.JavaName("DEFAULT_SSH_SERVER_FACTORY")] public static readonly global::SshdSharp.Common.Factory<SshServer> DefaultSshServerFactory = new global::SshdSharp.Common.FactoryLambda<SshServer>(() => new SshServer());

	[Sharpen.JavaName("DEFAULT_SERVICE_FACTORIES")] public static readonly List<ServiceFactory> DefaultServiceFactories = Collections.UnmodifiableList<ServiceFactory>(Arrays.AsList<ServiceFactory>(ServerUserAuthServiceFactory.Instance, ServerConnectionServiceFactory.Instance));

	protected internal IoAcceptor acceptor;

	protected internal string host;

	protected internal int port;

	private global::SshdSharp.Server.Session.ServerProxyAcceptor proxyAcceptor;

	private global::SshdSharp.Server.Shell.ShellFactory shellFactory;

	private global::SshdSharp.Server.Session.SessionFactory sessionFactory;

	private global::SshdSharp.Server.Command.CommandFactory commandFactory;

	private List<SubsystemFactory> subsystemFactories;

	private List<UserAuthFactory> userAuthFactories;

	private global::SshdSharp.Common.Keyprovider.KeyPairProvider keyPairProvider;

	private global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider hostKeyCertificateProvider;

	private global::SshdSharp.Server.Auth.Password.PasswordAuthenticator passwordAuthenticator;

	private global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator publickeyAuthenticator;

	private global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator interactiveAuthenticator;

	private global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator hostBasedAuthenticator;

	private readonly AtomicBoolean started = new AtomicBoolean(false);

	public SshServer() {
	}

	public virtual string Host {
		get {
			return host;
		}
		set {
			this.host = value;
		}
	}

	/// <summary>Configure the port number to use for this SSH server.</summary>
	public virtual int Port {
		get {
			return port;
		}
		set {
			this.port = value;
		}
	}

	/// <summary>
	/// The currently bound addresses - valid only after server <see cref="SshServer.Start">started</see> and while not
	///         <see cref="SshServer.Stop">stopped</see>
	/// </summary>
	/// <value>
	/// The currently bound addresses - valid only after server <see cref="SshServer.Start">started</see> and while not
	///         <see cref="SshServer.Stop">stopped</see>
	/// </value>
	public virtual Set<SocketAddress> BoundAddresses => (acceptor == null) ? Collections.EmptySet<SocketAddress>() : acceptor.BoundAddresses;

	public virtual List<UserAuthFactory> UserAuthFactories {
		get {
			return userAuthFactories;
		}
		set {
			this.userAuthFactories = value;
		}
	}

	public virtual global::SshdSharp.Server.Shell.ShellFactory ShellFactory => shellFactory;

	public virtual void SetShellFactory(global::SshdSharp.Server.Shell.ShellFactory shellFactory) {
		this.shellFactory = shellFactory;
	}

	public virtual global::SshdSharp.Server.Session.SessionFactory SessionFactory {
		get {
			return sessionFactory;
		}
		set {
			this.sessionFactory = value;
		}
	}

	public virtual global::SshdSharp.Server.Session.ServerProxyAcceptor ServerProxyAcceptor {
		get {
			return proxyAcceptor;
		}
		set {
			this.proxyAcceptor = value;
		}
	}

	public virtual global::SshdSharp.Server.Command.CommandFactory CommandFactory => commandFactory;

	public virtual void SetCommandFactory(global::SshdSharp.Server.Command.CommandFactory commandFactory) {
		this.commandFactory = commandFactory;
	}

	public virtual List<SubsystemFactory> SubsystemFactories => subsystemFactories;

	public virtual void SetSubsystemFactories<T0_>(List<T0_> subsystemFactories) where T0_ : class, SubsystemFactory {
		this.subsystemFactories = Collections.ListOf<SubsystemFactory>(subsystemFactories);
	}

	public virtual global::SshdSharp.Server.Auth.Password.PasswordAuthenticator PasswordAuthenticator {
		get {
			return passwordAuthenticator;
		}
		set {
			this.passwordAuthenticator = value;
		}
	}

	public virtual global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator PublickeyAuthenticator {
		get {
			return publickeyAuthenticator;
		}
		set {
			this.publickeyAuthenticator = value;
		}
	}

	public virtual global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator KeyboardInteractiveAuthenticator {
		get {
			return interactiveAuthenticator;
		}
		set {
			this.interactiveAuthenticator = value;
		}
	}

	public virtual global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator HostBasedAuthenticator {
		get {
			return hostBasedAuthenticator;
		}
		set {
			this.hostBasedAuthenticator = value;
		}
	}

	public virtual global::SshdSharp.Common.Keyprovider.KeyPairProvider KeyPairProvider {
		get {
			return keyPairProvider;
		}
		set {
			this.keyPairProvider = value;
		}
	}

	public virtual global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider HostKeyCertificateProvider {
		get {
			return hostKeyCertificateProvider;
		}
		set {
			this.hostKeyCertificateProvider = value;
		}
	}

	protected internal override void CheckConfig() {
		base.CheckConfig();
		ValidateUtils.CheckTrue(Port >= 0, "Bad port number: %d", Integer.ValueOf(Port));
		List<UserAuthFactory> authFactories = ServerAuthenticationManager.ResolveUserAuthFactories(this);
		UserAuthFactories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(authFactories, "UserAuthFactories not set");
		ValidateUtils.CheckNotNullAndNotEmpty<ChannelFactory, List<ChannelFactory>>(ChannelFactories, "ChannelFactories not set");
		Objects.RequireNonNull<global::SshdSharp.Common.Keyprovider.KeyPairProvider>(KeyPairProvider, "HostKeyProvider not set");
		Objects.RequireNonNull<global::SshdSharp.Common.File.FileSystemFactory>(FileSystemFactory, "FileSystemFactory not set");
		if (GenericUtils.IsEmpty(ServiceFactories)) {
			SetServiceFactories(DefaultServiceFactories);
		}
	}

	public virtual bool IsStarted => started.Get();

	/// <summary>
	/// Start the SSH server and accept incoming exceptions on the configured port. Ignored if already
	/// <see cref="SshServer.IsStarted">started</see>
	/// </summary>
	/// <exception cref="System.IO.IOException">If failed to start</exception>
	public virtual void Start() {
		if (IsClosed) {
			throw new System.InvalidOperationException("Can not start the server again");
		}
		if (IsStarted) {
			return;
		}
		CheckConfig();
		if (sessionFactory == null) {
			sessionFactory = CreateSessionFactory();
		}
		acceptor = CreateAcceptor();
		SetupSessionTimeout(sessionFactory);
		string hostsList = Host;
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
						SocketAddress selectedAddress = GenericUtils.Head<SocketAddress>(acceptor.BoundAddresses);
						port = ((InetSocketAddress)selectedAddress).GetPort();
						log.Info("start() listen on auto-allocated port={}", port);
					}
				}
			}
		}
		else {
			acceptor.Bind(new InetSocketAddress(port));
			if (port == 0) {
				SocketAddress selectedAddress = GenericUtils.Head<SocketAddress>(acceptor.BoundAddresses);
				port = ((InetSocketAddress)selectedAddress).GetPort();
				log.Info("start() listen on auto-allocated port={}", port);
			}
		}
		started.Set(true);
	}

	/// <summary>Stop the SSH server. This method will block until all resources are actually disposed.</summary>
	/// <exception cref="System.IO.IOException">if stopping failed somehow</exception>
	public virtual void Stop() {
		Stop(false);
	}

	public virtual void Stop(bool immediately) {
		if (!started.GetAndSet(false)) {
			return;
		}
		try {
			Duration maxWait = immediately ? CoreModuleProperties.StopWaitTime.GetRequired(this) : Duration.OfMillis(Long.MAX_VALUE);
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

	/// <summary>Obtain the list of active sessions.</summary>
	/// <value>A <c>List</c> of the currently active session</value>
	public virtual List<AbstractSession> ActiveSessions {
		get {
			List<AbstractSession> sessions = new ArrayList<AbstractSession>();
			foreach (IoSession ioSession in acceptor.ManagedSessions.Values()) {
				AbstractSession session = AbstractSession.GetSession(ioSession, true);
				if (session != null) {
					sessions.Add(session);
				}
			}
			return sessions;
		}
	}

	protected internal virtual IoAcceptor CreateAcceptor() {
		global::SshdSharp.Common.Io.IoServiceFactory ioFactory = IoServiceFactory;
		global::SshdSharp.Server.Session.SessionFactory sessFactory = SessionFactory;
		return ioFactory.CreateAcceptor(sessFactory);
	}

	protected internal virtual global::SshdSharp.Server.Session.SessionFactory CreateSessionFactory() {
		return new global::SshdSharp.Server.Session.SessionFactory(this);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Integer.ToHexString(GetHashCode()) + "]" + "(port=" + Port + ")";
	}

	/// <summary>Setup a default server</summary>
	/// <returns>a newly create <see cref="SshServer"/> with default configurations</returns>
	public static SshServer SetUpDefaultServer() {
		ServerBuilder builder = ServerBuilder.Builder();
		return builder.Build();
	}
}
