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
namespace SshdSharp.Client;

using Sharpen;
using AbstractClientSession = SshdSharp.Client.Session.AbstractClientSession;
using AbstractFactoryManager = SshdSharp.Common.Helpers.AbstractFactoryManager;
using AbstractSession = SshdSharp.Common.Session.Helpers.AbstractSession;
using AbstractSimpleClientSessionCreator = SshdSharp.Client.Simple.AbstractSimpleClientSessionCreator;
using AbstractUserAuthFactory = SshdSharp.Client.Auth.AbstractUserAuthFactory;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AuthFuture = SshdSharp.Client.Future.AuthFuture;
using AuthenticationIdentitiesProvider = SshdSharp.Client.Auth.AuthenticationIdentitiesProvider;
using CancelFuture = SshdSharp.Common.Future.CancelFuture;
using Cancellable = SshdSharp.Common.Future.Cancellable;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ClientConnectionServiceFactory = SshdSharp.Client.Session.ClientConnectionServiceFactory;
using ClientIdentity = SshdSharp.Client.Config.Keys.ClientIdentity;
using ClientIdentityLoader = SshdSharp.Client.Config.Keys.ClientIdentityLoader;
using ClientIdentityLoaderHolderLambda = SshdSharp.Client.Config.Keys.ClientIdentityLoaderHolderLambda;
using ClientProxyConnector = SshdSharp.Client.Session.ClientProxyConnector;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ClientSessionCreator = SshdSharp.Client.Session.ClientSessionCreator;
using ClientUserAuthServiceFactory = SshdSharp.Client.Session.ClientUserAuthServiceFactory;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using ConnectFuture = SshdSharp.Client.Future.ConnectFuture;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultClientIdentitiesWatcher = SshdSharp.Client.Config.Keys.DefaultClientIdentitiesWatcher;
using DefaultConnectFuture = SshdSharp.Client.Future.DefaultConnectFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ExplicitPortForwardingTracker = SshdSharp.Client.Session.Forward.ExplicitPortForwardingTracker;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using FilePasswordProviderHolderLambda = SshdSharp.Common.Config.Keys.FilePasswordProviderHolderLambda;
using FilePasswordProviderManager = SshdSharp.Common.Config.Keys.FilePasswordProviderManager;
using ForwarderFactory = SshdSharp.Common.Forward.ForwarderFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using HostConfigEntryResolver = SshdSharp.Client.Config.Hosts.HostConfigEntryResolver;
using IoConnectFuture = SshdSharp.Common.Io.IoConnectFuture;
using IoConnector = SshdSharp.Common.Io.IoConnector;
using IoSession = SshdSharp.Common.Io.IoSession;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MultiKeyIdentityProvider = SshdSharp.Common.Keyprovider.MultiKeyIdentityProvider;
using NamedResource = SshdSharp.Common.NamedResource;
using PasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter;
using PasswordIdentityProvider = SshdSharp.Client.Auth.Password.PasswordIdentityProvider;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using PublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using ServerKeyVerifier = SshdSharp.Client.Keyverifier.ServerKeyVerifier;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SessionFactory = SshdSharp.Client.Session.SessionFactory;
using SimpleClient = SshdSharp.Client.Simple.SimpleClient;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Client.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Client.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKey = SshdSharp.Client.Auth.Pubkey.UserAuthPublicKey;
using UserAuthPublicKeyFactory = SshdSharp.Client.Auth.Pubkey.UserAuthPublicKeyFactory;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * <P>
 * Entry point for the client side of the SSH protocol.
 * </P>
 *
 * <P>
 * The default configured client can be created using the {@link #setUpDefaultClient()}. The next step is to configure
 * and then start the client using the {@link #start()} method.
 * </P>
 *
 * <P>
 * Sessions can then be created using on of the {@link #connect(String, String, int)} or
 * {@link #connect(String, java.net.SocketAddress)} methods.
 * </P>
 *
 * <P>
 * The client can be stopped any time using the {@link #stop()} method.
 * </P>
 *
 * <P>
 * Following is an example of using the {@code SshClient}:
 * </P>
 *
 * <pre>
 * <code>
 * try (SshClient client = SshClient.setUpDefaultClient()) {
 *      ...further configuration of the client...
 *      client.start();
 *
 *      try (ClientSession session = client.connect(login, host, port)
 *                  .verify(...timeout...)
 *                  .getSession()) {
 *          session.addPasswordIdentity(password);
 *          session.auth().verify(...timeout...);
 *
 *          try (ClientChannel channel = session.createChannel(ClientChannel.CHANNEL_SHELL)) {
 *              channel.setIn(new NoCloseInputStream(System.in));
 *              channel.setOut(new NoCloseOutputStream(System.out));
 *              channel.setErr(new NoCloseOutputStream(System.err));
 *              channel.open();
 *              channel.waitFor(ClientChannel.CLOSED, 0);
 *          } finally {
 *              session.close(false);
 *          }
 *    } finally {
 *        client.stop();
 *    }
 * }
 * </code>
 * </pre>
 *
 * <B>Note</B>: the idea is to have <U>one</U> {@code SshClient} instance for the entire application and re-use it
 * repeatedly in order to create as many sessions as necessary - possibly with different hosts, ports, users, passwords,
 * etc. - including <U>concurrently</U>. In other words, except for exceptional cases, it is recommended to initialize
 * one instance of {@code SshClient} for the application and then use throughout - including for multi-threading. As
 * long as the {@code SshClient} is not re-configured it should be multi-thread safe regardless of the target session
 * being created.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SshClient : AbstractFactoryManager, ClientFactoryManager {
	public static readonly global::SshdSharp.Common.Factory<SshClient> DEFAULT_SSH_CLIENT_FACTORY = new global::SshdSharp.Common.FactoryLambda<SshClient>(() => new SshClient());

	/*
	 * Default user authentication preferences if not set
	 *
	 * @see <A HREF="http://linux.die.net/man/5/ssh_config">ssh_config(5) - PreferredAuthentications</A>
	 */
	public static readonly List<UserAuthFactory> DEFAULT_USER_AUTH_FACTORIES = Collections.UnmodifiableList<UserAuthFactory>(Collections.ListOf<UserAuthFactory>(Arrays.AsList<AbstractUserAuthFactory>(UserAuthPublicKeyFactory.INSTANCE, UserAuthKeyboardInteractiveFactory.INSTANCE, UserAuthPasswordFactory.INSTANCE)));

	public static readonly List<ServiceFactory> DEFAULT_SERVICE_FACTORIES = Collections.UnmodifiableList<ServiceFactory>(Arrays.AsList<ServiceFactory>(ClientUserAuthServiceFactory.INSTANCE, ClientConnectionServiceFactory.INSTANCE));

	protected internal IoConnector connector;

	protected internal SessionFactory sessionFactory;

	protected internal List<UserAuthFactory> userAuthFactories;

	private ClientProxyConnector proxyConnector;

	private ServerKeyVerifier serverKeyVerifier;

	private HostConfigEntryResolver hostConfigEntryResolver;

	private ClientIdentityLoader clientIdentityLoader;

	private KeyIdentityProvider keyIdentityProvider;

	private PublicKeyAuthenticationReporter publicKeyAuthenticationReporter;

	private FilePasswordProvider filePasswordProvider;

	private PasswordIdentityProvider passwordIdentityProvider;

	private PasswordAuthenticationReporter passwordAuthenticationReporter;

	private HostBasedAuthenticationReporter hostBasedAuthenticationReporter;

	private UserInteraction userInteraction;

	private readonly List<object> identities = new CopyOnWriteArrayList<object>();

	private readonly AuthenticationIdentitiesProvider identitiesProvider;

	private readonly AtomicBoolean started = new AtomicBoolean(false);

	public SshClient() {
		identitiesProvider = AuthenticationIdentitiesProvider.WrapIdentities(identities);
	}

	public virtual SessionFactory GetSessionFactory() {
		return sessionFactory;
	}

	public virtual void SetSessionFactory(SessionFactory sessionFactory) {
		this.sessionFactory = sessionFactory;
	}

	public virtual ClientProxyConnector GetClientProxyConnector() {
		return proxyConnector;
	}

	public virtual void SetClientProxyConnector(ClientProxyConnector proxyConnector) {
		this.proxyConnector = proxyConnector;
	}

	public virtual ServerKeyVerifier GetServerKeyVerifier() {
		return serverKeyVerifier;
	}

	public virtual void SetServerKeyVerifier(ServerKeyVerifier serverKeyVerifier) {
		this.serverKeyVerifier = Objects.RequireNonNull<ServerKeyVerifier>(serverKeyVerifier, "No server key verifier");
	}

	public virtual HostConfigEntryResolver GetHostConfigEntryResolver() {
		return hostConfigEntryResolver;
	}

	public virtual void SetHostConfigEntryResolver(HostConfigEntryResolver resolver) {
		this.hostConfigEntryResolver = Objects.RequireNonNull<HostConfigEntryResolver>(resolver, "No host configuration entry resolver");
	}

	public virtual FilePasswordProvider GetFilePasswordProvider() {
		return filePasswordProvider;
	}

	public virtual void SetFilePasswordProvider(FilePasswordProvider provider) {
		this.filePasswordProvider = Objects.RequireNonNull<FilePasswordProvider>(provider, "No file password provider");
	}

	public virtual ClientIdentityLoader GetClientIdentityLoader() {
		return clientIdentityLoader;
	}

	public virtual void SetClientIdentityLoader(ClientIdentityLoader loader) {
		this.clientIdentityLoader = Objects.RequireNonNull<ClientIdentityLoader>(loader, "No client identity loader");
	}

	public virtual UserInteraction GetUserInteraction() {
		return userInteraction;
	}

	public virtual void SetUserInteraction(UserInteraction userInteraction) {
		this.userInteraction = userInteraction;
	}

	public virtual PasswordAuthenticationReporter GetPasswordAuthenticationReporter() {
		return passwordAuthenticationReporter;
	}

	public virtual void SetPasswordAuthenticationReporter(PasswordAuthenticationReporter reporter) {
		this.passwordAuthenticationReporter = reporter;
	}

	public virtual HostBasedAuthenticationReporter GetHostBasedAuthenticationReporter() {
		return hostBasedAuthenticationReporter;
	}

	public virtual void SetHostBasedAuthenticationReporter(HostBasedAuthenticationReporter reporter) {
		this.hostBasedAuthenticationReporter = reporter;
	}

	public virtual List<UserAuthFactory> GetUserAuthFactories() {
		return userAuthFactories;
	}

	public virtual void SetUserAuthFactories(List<UserAuthFactory> userAuthFactories) {
		this.userAuthFactories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(userAuthFactories, "No user auth factories");
	}

	public virtual AuthenticationIdentitiesProvider GetRegisteredIdentities() {
		return identitiesProvider;
	}

	public virtual PasswordIdentityProvider GetPasswordIdentityProvider() {
		return passwordIdentityProvider;
	}

	public virtual void SetPasswordIdentityProvider(PasswordIdentityProvider provider) {
		passwordIdentityProvider = provider;
	}

	public virtual void AddPasswordIdentity(string password) {
		// DO NOT USE checkNotNullOrNotEmpty SINCE IT TRIMS THE RESULT
		ValidateUtils.CheckTrue((password != null) && (!password.IsEmpty()), "No password provided");
		identities.Add(password);
		if (log.IsDebugEnabled()) {
			// don't show the password in the log
			log.Debug("addPasswordIdentity({}) {}", this, KeyUtils.GetFingerPrint(password));
		}
	}

	public virtual string RemovePasswordIdentity(string password) {
		if (GenericUtils.IsEmpty(Strings.Chars(password))) {
			return null;
		}
		int index = AuthenticationIdentitiesProvider.FindIdentityIndex(identities, AuthenticationIdentitiesProvider.PASSWORD_IDENTITY_COMPARATOR, password);
		if (index >= 0) {
			return (string)identities.Remove(index);
		}
		else {
			return null;
		}
	}

	public virtual void AddPublicKeyIdentity(KeyPair kp) {
		Objects.RequireNonNull<KeyPair>(kp, "No key-pair to add");
		Objects.RequireNonNull<PublicKey>(kp.GetPublic(), "No public key");
		Objects.RequireNonNull<PrivateKey>(kp.GetPrivate(), "No private key");
		identities.Add(kp);
		if (log.IsDebugEnabled()) {
			log.Debug("addPublicKeyIdentity({}) {}", this, KeyUtils.GetFingerPrint(kp.GetPublic()));
		}
	}

	public virtual KeyPair RemovePublicKeyIdentity(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		int index = AuthenticationIdentitiesProvider.FindIdentityIndex(identities, AuthenticationIdentitiesProvider.KEYPAIR_IDENTITY_COMPARATOR, kp);
		if (index >= 0) {
			return (KeyPair)identities.Remove(index);
		}
		else {
			return null;
		}
	}

	public virtual KeyIdentityProvider GetKeyIdentityProvider() {
		return keyIdentityProvider;
	}

	public virtual void SetKeyIdentityProvider(KeyIdentityProvider keyIdentityProvider) {
		this.keyIdentityProvider = keyIdentityProvider;
	}

	public virtual PublicKeyAuthenticationReporter GetPublicKeyAuthenticationReporter() {
		return publicKeyAuthenticationReporter;
	}

	public virtual void SetPublicKeyAuthenticationReporter(PublicKeyAuthenticationReporter reporter) {
		this.publicKeyAuthenticationReporter = reporter;
	}

	protected internal override void CheckConfig() {
		base.CheckConfig();
		Objects.RequireNonNull<ForwarderFactory>(GetForwarderFactory(), "ForwarderFactory not set");
		Objects.RequireNonNull<ServerKeyVerifier>(GetServerKeyVerifier(), "ServerKeyVerifier not set");
		Objects.RequireNonNull<HostConfigEntryResolver>(GetHostConfigEntryResolver(), "HostConfigEntryResolver not set");
		Objects.RequireNonNull<ClientIdentityLoader>(GetClientIdentityLoader(), "ClientIdentityLoader not set");
		Objects.RequireNonNull<FilePasswordProvider>(GetFilePasswordProvider(), "FilePasswordProvider not set");
		// if no client identities override use the default
		KeyIdentityProvider defaultIdentities = GetKeyIdentityProvider();
		if (defaultIdentities == null) {
			KeyIdentityProvider idsWatcher = new DefaultClientIdentitiesWatcher(new ClientIdentityLoaderHolderLambda(() => this.GetClientIdentityLoader()), new FilePasswordProviderHolderLambda(() => this.GetFilePasswordProvider()));
			SetKeyIdentityProvider(idsWatcher);
		}
		// Register the additional agent forwarding channel(s) if needed
		SshAgentFactory agentFactory = GetAgentFactory();
		if (agentFactory != null) {
			List<ChannelFactory> forwarders = agentFactory.GetChannelForwardingFactories(this);
			if (!GenericUtils.IsEmpty(forwarders)) {
				List<ChannelFactory> factories = GetChannelFactories();
				if (GenericUtils.IsEmpty(factories)) {
					factories = forwarders;
				}
				else {
					// create a copy in case un-modifiable original
					List<ChannelFactory> factories2 = new ArrayList<ChannelFactory>(factories.Size() + forwarders.Size());
					factories2.AddAll(factories);
					factories2.AddAll(forwarders);
					factories = factories2;
				}
				SetChannelFactories(factories);
			}
		}
		if (GenericUtils.IsEmpty(GetServiceFactories())) {
			SetServiceFactories(DEFAULT_SERVICE_FACTORIES);
		}
		if (GenericUtils.IsEmpty(GetUserAuthFactories())) {
			SetUserAuthFactories(DEFAULT_USER_AUTH_FACTORIES);
		}
	}

	public virtual bool IsStarted() {
		return started.Get();
	}

	/*
	 * Starts the SSH client and can start creating sessions using it. Ignored if already {@link #isStarted() started}.
	 */
	public virtual void Start() {
		if (IsClosed()) {
			throw new System.InvalidOperationException("Can not start the client again");
		}
		if (IsStarted()) {
			return;
		}
		CheckConfig();
		if (sessionFactory == null) {
			sessionFactory = CreateSessionFactory();
		}
		SetupSessionTimeout(sessionFactory);
		connector = CreateConnector();
		started.Set(true);
	}

	public virtual void Stop() {
		if (!started.GetAndSet(false)) {
			return;
		}
		try {
			Duration maxWait = CoreModuleProperties.STOP_WAIT_TIME.GetRequired(this);
			bool successful = Close(true).Await(maxWait);
			if (!successful) {
				throw new SocketTimeoutException("Failed to receive closure confirmation within " + maxWait + " millis");
			}
		}
		catch (System.IO.IOException e) {
			Warn("{} while stopping client: {}", e.GetType().GetSimpleName(), e.Message, e);
		}
		finally {
			// clear the attributes since we close stop the client
			ClearAttributes();
		}
	}

	public virtual void Open() {
		Start();
	}

	protected internal override Closeable GetInnerCloseable() {
		object closeId = ToString();
		return Builder().Run(closeId, new RunnableLambda(() => RemoveSessionTimeout(sessionFactory))).Sequential(connector, ioServiceFactory).Run(closeId, new RunnableLambda(() => {
			connector = null;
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

	public virtual ConnectFuture Connect(string uriStr) {
		Objects.RequireNonNull<string>(uriStr, "No uri address");
		URI uri = URI.Create(uriStr.Contains("//") ? uriStr : "ssh://" + uriStr);
		if (GenericUtils.IsNotEmpty(Strings.Chars(uri.GetScheme())) && !"ssh".Equals(uri.GetScheme())) {
			throw new System.ArgumentException("Unsupported scheme for uri: " + uri);
		}
		string host = uri.GetHost();
		int port = uri.GetPort();
		string userInfo = uri.GetUserInfo();
		return ((ClientSessionCreator)this).Connect(userInfo, host, port);
	}

	public virtual ConnectFuture Connect(string username, SocketAddress targetAddress, AttributeRepository context, SocketAddress localAddress) {
		Objects.RequireNonNull<SocketAddress>(targetAddress, "No target address");
		if (!(targetAddress is InetSocketAddress)) {
			throw new UnsupportedAddressTypeException();
		}
		InetSocketAddress inetAddress = (InetSocketAddress)targetAddress;
		string host = ValidateUtils.CheckNotNullAndNotEmpty(inetAddress.GetHostString(), "No host");
		int port = inetAddress.GetPort();
		ValidateUtils.CheckTrue(port > 0, "Invalid port: %d", port);
		return Connect(username, host, port, context, localAddress);
	}

	public virtual ConnectFuture Connect(string username, string host, int port, AttributeRepository context, SocketAddress localAddress) {
		HostConfigEntry entry = ResolveHost(username, host, port, context, localAddress);
		return Connect(entry, context, localAddress);
	}

	public virtual ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context, SocketAddress localAddress) {
		List<HostConfigEntry> jumps = ParseProxyJumps(hostConfig, context);
		return DoConnect(hostConfig, jumps, context, localAddress);
	}

	protected internal virtual ConnectFuture DoConnect(HostConfigEntry hostConfig, List<HostConfigEntry> jumps, AttributeRepository context, SocketAddress localAddress) {
		Objects.RequireNonNull<HostConfigEntry>(hostConfig, "No host configuration");
		string host = ValidateUtils.CheckNotNullAndNotEmpty(hostConfig.GetHostName(), "No target host");
		int port = hostConfig.GetPort();
		ValidateUtils.CheckTrue(port > 0, "Invalid port: %d", port);
		Collection<string> hostIds = hostConfig.GetIdentities();
		Collection<PathResource> idFiles = GenericUtils.Stream<string>(hostIds).Map<Path>(new FunctionLambda<string, Path>((a0_) => Paths.Get(a0_))).Map<PathResource>(new FunctionLambda<Path, PathResource>((a0_) => new PathResource(a0_))).Collect<ArrayList<PathResource>, object>(Collectors.ToCollection<PathResource, ArrayList<PathResource>>(new SupplierLambda<ArrayList<PathResource>>(() => new ArrayList<PathResource>(hostIds.Size()))));
		KeyIdentityProvider keys = PreloadClientIdentities(idFiles);
		string username = hostConfig.GetUsername();
		InetSocketAddress targetAddress = new InetSocketAddress(hostConfig.GetHostName(), hostConfig.GetPort());
		if (GenericUtils.IsNotEmpty(jumps)) {
			ConnectFuture connectFuture = new DefaultConnectFuture(username + "@" + targetAddress, null);
			HostConfigEntry jump = jumps.Remove(0);
			ConnectFuture f1 = DoConnect(jump, jumps, context, null);
			AtomicReference<Cancellable> toCancel = new AtomicReference<Cancellable>(f1);
			connectFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ConnectFuture>((c) => {
				if (!c.IsCanceled()) {
					return;
				}
				Cancellable inner = toCancel.Get();
				if (inner == null) {
					return;
				}
				CancelFuture cancellation = inner.Cancel();
				if (cancellation == null) {
					return;
				}
				cancellation.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CancelFuture>((cf) => {
					if (cf.IsDone()) {
						c.GetCancellation().SetCanceled();
					}
				}));
			}));
			f1.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ConnectFuture>((f2) => {
				if (f2.IsConnected()) {
					ClientSession proxySession = f2.GetClientSession();
					try {
						if (connectFuture.IsCanceled()) {
							proxySession.Close(true);
						}
						AuthFuture auth = proxySession.Auth();
						toCancel.Set(auth);
						auth.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<AuthFuture>((f3) => {
							if (f3.IsSuccess()) {
								try {
									SshdSocketAddress address = new SshdSocketAddress(hostConfig.GetHostName(), hostConfig.GetPort());
									ExplicitPortForwardingTracker tracker = proxySession.CreateLocalPortForwardingTracker(SshdSocketAddress.LOCALHOST_ADDRESS, address);
									SshdSocketAddress bound = tracker.GetBoundAddress();
									ConnectFuture f4 = DoConnect(hostConfig.GetUsername(), bound.ToInetSocketAddress(), context, localAddress, keys, hostConfig);
									toCancel.Set(f4);
									if (connectFuture.IsCanceled()) {
										f4.Cancel();
									}
									f4.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ConnectFuture>((f5) => {
										if (f5.IsConnected()) {
											ClientSession clientSession = f5.GetClientSession();
											clientSession.SetAttribute<SshdSocketAddress>(ClientSessionCreator.TARGET_SERVER, address);
											connectFuture.SetSession(clientSession);
											proxySession.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((f6) => clientSession.Close(true)));
											clientSession.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((f6) => proxySession.Close(true)));
										}
										else {
											proxySession.Close(true);
											connectFuture.SetException(f5.GetException());
										}
									}));
								}
								catch (System.IO.IOException e) {
									proxySession.Close(true);
									connectFuture.SetException(e);
								}
							}
							else {
								proxySession.Close(true);
								connectFuture.SetException(f3.GetException());
							}
						}));
					}
					catch (System.IO.IOException e) {
						proxySession.Close(true);
						connectFuture.SetException(e);
					}
				}
				else {
					connectFuture.SetException(f2.GetException());
				}
			}));
			return connectFuture;
		}
		else {
			return DoConnect(hostConfig.GetUsername(), new InetSocketAddress(host, port), context, localAddress, keys, hostConfig);
		}
	}

	protected internal virtual ConnectFuture DoConnect(string username, SocketAddress targetAddress, AttributeRepository context, SocketAddress localAddress, KeyIdentityProvider identities, HostConfigEntry hostConfig) {
		if (connector == null) {
			throw new System.InvalidOperationException("SshClient not started. Please call start() method before connecting to a server");
		}
		ConnectFuture connectFuture = new DefaultConnectFuture(username + "@" + targetAddress, null);
		global::SshdSharp.Common.Future.SshFutureListener<IoConnectFuture> listener = CreateConnectCompletionListener(connectFuture, username, targetAddress, identities, hostConfig);
		IoConnectFuture connectingFuture = connector.Connect(targetAddress, context, localAddress);
		connectFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ConnectFuture>((c) => {
			if (c.IsCanceled()) {
				connectingFuture.Cancel();
			}
		}));
		connectingFuture.AddListener(listener);
		return connectFuture;
	}

	protected internal virtual List<HostConfigEntry> ParseProxyJumps(HostConfigEntry entry, AttributeRepository context) {
		List<HostConfigEntry> hops;
		try {
			hops = ParseProxyJumps(entry.GetProxyJump(), context);
			if (GenericUtils.IsEmpty(hops)) {
				return hops;
			}
			// If the last entry itself has proxy jumps, we need to append them. Guard against possible proxy jump
			// loops by imposing an upper limit on the total number of jumps.
			for (; ; ) {
				HostConfigEntry last = hops.Get(hops.Size() - 1);
				try {
					List<HostConfigEntry> additionalHops = ParseProxyJumps(last.GetProxyJump(), context);
					if (additionalHops.IsEmpty()) {
						break;
					}
					else {
						hops.AddAll(additionalHops);
						if (hops.Size() > CoreModuleProperties.MAX_PROXY_JUMPS.GetRequired(this).Value) {
							throw new System.ArgumentException("Too many proxy jumps for host " + entry.GetHost());
						}
					}
				}
				catch (System.IO.IOException e) {
					throw new System.ArgumentException("Problem parsing proxyJump from host config " + last.GetHost(), e);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					throw new System.ArgumentException("Problem parsing proxyJump from host config " + last.GetHost(), e);
				}
			}
		}
		catch (System.IO.IOException e) {
			throw new System.ArgumentException("Problem parsing proxyJump from host config " + entry.GetHost(), e);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new System.ArgumentException("Problem parsing proxyJump from host config " + entry.GetHost(), e);
		}
		return hops;
	}

	protected internal virtual List<HostConfigEntry> ParseProxyJumps(string proxyJump, AttributeRepository context) {
		List<HostConfigEntry> jumps = new ArrayList<HostConfigEntry>();
		if (GenericUtils.IsEmpty(Strings.Chars(proxyJump))) {
			return jumps;
		}
		string[] hops = GenericUtils.Split(proxyJump, ',');
		foreach (string hop in hops) {
			string h = hop.TrimAscii();
			if (h.IsEmpty()) {
				throw new System.ArgumentException("Empty proxy jump in list: " + proxyJump);
			}
			URI uri = URI.Create(h.Contains("://") ? h : "ssh://" + h);
			if (GenericUtils.IsNotEmpty(Strings.Chars(uri.GetScheme())) && !"ssh".Equals(uri.GetScheme())) {
				throw new System.ArgumentException("Unsupported scheme for proxy jump: " + hop);
			}
			string host = uri.GetHost();
			int port = uri.GetPort();
			string userInfo = uri.GetUserInfo();
			HostConfigEntry entry = ResolveHost(userInfo, host, port, context, null);
			jumps.Add(entry);
		}
		return jumps;
	}

	protected internal virtual HostConfigEntry ResolveHost(string username, string host, int port, AttributeRepository context, SocketAddress localAddress) {
		HostConfigEntryResolver resolver = GetHostConfigEntryResolver();
		HostConfigEntry entry = resolver.ResolveEffectiveHost(host, port, localAddress, username, null, context);
		if (entry == null) {
			// generate a synthetic entry
			if (port <= 0) {
				port = SshConstants.DEFAULT_PORT;
			}
			if (log.IsDebugEnabled()) {
				log.Debug("connect({}@{}:{}) no overrides", username, host, port);
			}
			// IPv6 addresses have a format which means they need special treatment, separate from pattern validation
			if (SshdSocketAddress.IsIPv6Address(host)) {
				// Not using a pattern as the host name passed in was a valid IPv6 address
				entry = new HostConfigEntry("", host, port, username, null);
			}
			else {
				entry = new HostConfigEntry(host, host, port, username, null);
			}
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("connect({}@{}:{}) effective: {}", username, host, port, entry);
			}
		}
		return entry;
	}

	protected internal virtual KeyIdentityProvider PreloadClientIdentities<T0_>(Collection<T0_> locations) where T0_ : class, NamedResource {
		return GenericUtils.IsEmpty(locations) ? KeyIdentityProvider.EMPTY_KEYS_PROVIDER : ClientIdentityLoader.AsKeyIdentityProvider(Objects.RequireNonNull<ClientIdentityLoader>(GetClientIdentityLoader(), "No ClientIdentityLoader"), locations, GetFilePasswordProvider(), CoreModuleProperties.IGNORE_INVALID_IDENTITIES.GetRequired(this).Value);
	}

	internal sealed class SshFutureListener_1 : global::SshdSharp.Common.Future.SshFutureListener<IoConnectFuture> {
		internal SshFutureListener_1(SshClient outer_, ConnectFuture val_connectFuture, string val_username, SocketAddress val_address, KeyIdentityProvider val_identities, HostConfigEntry val_hostConfig) {
			this.outer_ = outer_;
			this.val_connectFuture = val_connectFuture;
			this.val_username = val_username;
			this.val_address = val_address;
			this.val_identities = val_identities;
			this.val_hostConfig = val_hostConfig;
		}

		public void OperationComplete(IoConnectFuture future) {
			if (future.IsCanceled()) {
				CancelFuture cancellation = val_connectFuture.Cancel();
				if (cancellation != null) {
					future.GetCancellation().AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CancelFuture>((f) => cancellation.SetCanceled(f.GetBackTrace())));
				}
				return;
			}
			System.Exception t = future.GetException();
			if (t != null) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("operationComplete({}@{}) failed ({}): {}", val_username, val_address, t.GetType().GetSimpleName(), t.Message);
				}
				val_connectFuture.SetException(t);
			}
			else {
				IoSession ioSession = future.GetSession();
				try {
					outer_.OnConnectOperationComplete(ioSession, val_connectFuture, val_username, val_address, val_identities, val_hostConfig);
				}
				catch (System.IO.IOException e) {
					outer_.Warn("operationComplete({}@{}) failed ({}) to signal completion of session={}: {}", val_username, val_address, e.GetType().GetSimpleName(), ioSession, e.Message, e);
					val_connectFuture.SetException(e);
					ioSession.Close(true);
				}
				catch (GeneralSecurityException e) {
					outer_.Warn("operationComplete({}@{}) failed ({}) to signal completion of session={}: {}", val_username, val_address, e.GetType().GetSimpleName(), ioSession, e.Message, e);
					val_connectFuture.SetException(e);
					ioSession.Close(true);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					outer_.Warn("operationComplete({}@{}) failed ({}) to signal completion of session={}: {}", val_username, val_address, e.GetType().GetSimpleName(), ioSession, e.Message, e);
					val_connectFuture.SetException(e);
					ioSession.Close(true);
				}
			}
		}

		public override string ToString() {
			return "ConnectCompletionListener[" + val_username + "@" + val_address + "]";
		}

		internal readonly ConnectFuture val_connectFuture;

		internal readonly string val_username;

		internal readonly SocketAddress val_address;

		internal readonly KeyIdentityProvider val_identities;

		internal readonly HostConfigEntry val_hostConfig;

		internal readonly SshClient outer_;
	}

	protected internal virtual global::SshdSharp.Common.Future.SshFutureListener<IoConnectFuture> CreateConnectCompletionListener(ConnectFuture connectFuture, string username, SocketAddress address, KeyIdentityProvider identities, HostConfigEntry hostConfig) {
		return new SshFutureListener_1(this, connectFuture, username, address, identities, hostConfig);
	}

	protected internal virtual void OnConnectOperationComplete(IoSession ioSession, ConnectFuture connectFuture, string username, SocketAddress address, KeyIdentityProvider identities, HostConfigEntry hostConfig) {
		AbstractClientSession session = (AbstractClientSession)AbstractSession.GetSession(ioSession);
		session.SetUsername(username);
		session.SetConnectAddress(address);
		bool useDefaultIdentities = !hostConfig.IsIdentitiesOnly();
		session.SetAttribute<bool?>(UserAuthPublicKey.USE_DEFAULT_IDENTITIES, Boolean.ValueOf(useDefaultIdentities));
		string identityAgent = hostConfig.GetProperty(HostConfigEntry.IDENTITY_AGENT);
		session.SetAttribute<string>(UserAuthPublicKey.IDENTITY_AGENT, identityAgent == null ? "" : identityAgent);
		if (useDefaultIdentities) {
			SetupDefaultSessionIdentities(session, identities);
		}
		else if (identities == null) {
			session.SetKeyIdentityProvider(KeyIdentityProvider.EMPTY_KEYS_PROVIDER);
		}
		else {
			session.SetKeyIdentityProvider(EnsureFilePasswordProvider(identities));
		}
		connectFuture.SetSession(session);
		if ((object)session != (object)connectFuture.GetSession()) {
			// Must have been canceled before
			try {
				session.Close(true);
			}
			finally {
				CancelFuture cancellation = connectFuture.Cancel();
				if (cancellation != null) {
					cancellation.SetCanceled();
				}
			}
		}
	}

	/*
	 * Sets this client's {@link FilePasswordProvider} on the {@link KeyIdentityProvider} if it is an
	 * {@link AbstractResourceKeyPairProvider} or implements {@link FilePasswordProviderManager} and doesn't have one
	 * yet. If the given {@code identities} is a {@link MultiKeyIdentityProvider}, the wrapped identity providers are
	 * set up.
	 *
	 * @param  identities {@link KeyIdentityProvider} to set up
	 * @return            a {@link KeyIdentityProvider} configured with a {@link FilePasswordProvider}
	 * @see               #getFilePasswordProvider()
	 */
	protected internal virtual KeyIdentityProvider EnsureFilePasswordProvider(KeyIdentityProvider identities) {
		if (identities is global::SshdSharp.Common.Keyprovider.AbstractResourceKeyPairProvider<object>) {
			global::SshdSharp.Common.Keyprovider.AbstractResourceKeyPairProvider<object> keyProvider = (global::SshdSharp.Common.Keyprovider.AbstractResourceKeyPairProvider<object>)(object)identities;
			if (keyProvider.GetPasswordFinder() == null) {
				FilePasswordProvider passwordProvider = GetFilePasswordProvider();
				if (passwordProvider != null) {
					keyProvider.SetPasswordFinder(passwordProvider);
				}
			}
		}
		else if (identities is FilePasswordProviderManager) {
			FilePasswordProviderManager keyProvider = (FilePasswordProviderManager)identities;
			if (keyProvider.GetFilePasswordProvider() == null) {
				FilePasswordProvider passwordProvider = GetFilePasswordProvider();
				if (passwordProvider != null) {
					keyProvider.SetFilePasswordProvider(passwordProvider);
				}
			}
		}
		else if (identities is MultiKeyIdentityProvider) {
			MultiKeyIdentityProvider multiProvider = (MultiKeyIdentityProvider)identities;
			multiProvider.GetProviders().ForEach(new ConsumerLambda<KeyIdentityProvider>((a0_) => this.EnsureFilePasswordProvider(a0_)));
		}
		return identities;
	}

	protected internal virtual void SetupDefaultSessionIdentities(ClientSession session, KeyIdentityProvider extraIdentities) {
		bool debugEnabled = log.IsDebugEnabled();
		// check if session listener intervened
		KeyIdentityProvider kpSession = session.GetKeyIdentityProvider();
		KeyIdentityProvider kpClient = GetKeyIdentityProvider();
		if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<KeyIdentityProvider>(kpSession, kpClient)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) key identity provider override in session listener", session);
			}
		}
		// Prefer the extra identities to come first since they were probably indicated by the host-config entry
		KeyIdentityProvider kpEffective = KeyIdentityProvider.ResolveKeyIdentityProvider(extraIdentities, kpSession);
		kpEffective = EnsureFilePasswordProvider(kpEffective);
		if (!global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<KeyIdentityProvider>(kpSession, kpEffective)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) key identity provider enhanced", session);
			}
			session.SetKeyIdentityProvider(kpEffective);
		}
		PasswordIdentityProvider passSession = session.GetPasswordIdentityProvider();
		PasswordIdentityProvider passClient = GetPasswordIdentityProvider();
		if (!global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<PasswordIdentityProvider>(passSession, passClient)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) password provider override", session);
			}
		}
		AuthenticationIdentitiesProvider idsClient = GetRegisteredIdentities();
		bool traceEnabled = log.IsTraceEnabled();
		for (Iterator<object> iter = GenericUtils.IteratorOf<object>((idsClient == null) ? null : idsClient.LoadIdentities(session)); iter.HasNext(); ) {
			object id = iter.Next();
			if (id is string) {
				if (traceEnabled) {
					log.Trace("setupDefaultSessionIdentities({}) add password fingerprint={}", session, KeyUtils.GetFingerPrint(id.ToString()));
				}
				session.AddPasswordIdentity((string)id);
			}
			else if (id is KeyPair) {
				KeyPair kp = (KeyPair)id;
				if (traceEnabled) {
					log.Trace("setupDefaultSessionIdentities({}) add identity type={}, fingerprint={}", session, KeyUtils.GetKeyType(kp), KeyUtils.GetFingerPrint(kp.GetPublic()));
				}
				session.AddPublicKeyIdentity(kp);
			}
			else {
				if (debugEnabled) {
					log.Debug("setupDefaultSessionIdentities({}) ignored identity={}", session, id);
				}
			}
		}
	}

	protected internal virtual IoConnector CreateConnector() {
		return GetIoServiceFactory().CreateConnector(GetSessionFactory());
	}

	protected internal virtual SessionFactory CreateSessionFactory() {
		return new SessionFactory(this);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Integer.ToHexString(GetHashCode()) + "]";
	}

	/*
	 * Setup a default client, starts it and then wraps it as a {@link SimpleClient}
	 *
	 * @return The {@link SimpleClient} wrapper. <B>Note:</B> when the wrapper is closed the client is also stopped
	 * @see    #setUpDefaultClient()
	 * @see    #wrapAsSimpleClient(SshClient)
	 */
	public static SimpleClient SetUpDefaultSimpleClient() {
		SshClient client = SetUpDefaultClient();
		client.Start();
		return WrapAsSimpleClient(client);
	}

	internal sealed class Channel_2 : global::Sharpen.Channel {
		internal Channel_2(SshClient val_client) {
			this.val_client = val_client;
		}

		public bool IsOpen() {
			return ((Closeable)val_client).IsOpen();
		}

		public void Close() {
			System.Exception err = null;
			try {
				((Closeable)val_client).Close();
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
			}
			try {
				val_client.Stop();
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
			}
			if (err != null) {
				if (err is System.IO.IOException) {
					throw (System.IO.IOException)err;
				}
				else {
					throw new System.IO.IOException(Throwables.TextOf(err), err);
				}
			}
		}

		internal readonly SshClient val_client;
	}

	/*
	 * Wraps an {@link SshClient} instance as a {@link SimpleClient}
	 *
	 * @param  client The client instance - never {@code null}. <B>Note:</B> client must be started <U>before</U> the
	 *                simple client wrapper is used.
	 * @return        The {@link SimpleClient} wrapper. <B>Note:</B> when the wrapper is closed the client is also
	 *                stopped
	 */
	public static SimpleClient WrapAsSimpleClient(SshClient client) {
		Objects.RequireNonNull<SshClient>(client, "No client instance");
		// wrap the client so that close() is also stop()
		global::Sharpen.Channel channel = new Channel_2(client);
		return AbstractSimpleClientSessionCreator.Wrap(client, channel);
	}

	/*
	 * Setup a default client. The client does not require any additional setup.
	 *
	 * @return a newly create {@link SshClient} with default configurations
	 */
	public static SshClient SetUpDefaultClient() {
		ClientBuilder builder = ClientBuilder.Builder();
		return builder.Build();
	}

	/*
	 * @param  <C>                      The generic client class
	 * @param  client                   The {@link SshClient} to updated
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          The updated <tt>client</tt> instance - provided a non-{@code null}
	 *                                  {@link KeyPairProvider} was generated
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             #setKeyPairProvider(SshClient, Path, boolean, boolean, FilePasswordProvider,
	 *                                  LinkOption...)
	 */
	public static C SetKeyPairProvider<C>(C client, bool strict, bool supportedOnly, FilePasswordProvider provider, params LinkOption[] options) where C : SshClient {
		return SetKeyPairProvider<C>(client, PublicKeyEntry.GetDefaultKeysFolderPath(), strict, supportedOnly, provider, options);
	}

	/*
	 * @param  <C>                      The generic client class
	 * @param  client                   The {@link SshClient} to updated
	 * @param  dir                      The folder to scan for the built-in identities
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          The updated <tt>client</tt> instance - provided a non-{@code null}
	 *                                  {@link KeyIdentityProvider} was generated
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             ClientIdentity#loadDefaultKeyPairProvider(Path, boolean, boolean,
	 *                                  FilePasswordProvider, LinkOption...)
	 */
	public static C SetKeyPairProvider<C>(C client, Path dir, bool strict, bool supportedOnly, FilePasswordProvider provider, params LinkOption[] options) where C : SshClient {
		KeyIdentityProvider kpp = ClientIdentity.LoadDefaultKeyPairProvider(dir, strict, supportedOnly, provider, options);
		if (kpp != null) {
			client.SetKeyIdentityProvider(kpp);
		}
		return client;
	}
}
