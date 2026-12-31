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
using ClientConnectionServiceFactory = SshdSharp.Client.Session.ClientConnectionServiceFactory;
using ClientIdentity = SshdSharp.Client.Config.Keys.ClientIdentity;
using ClientIdentityLoaderHolderLambda = SshdSharp.Client.Config.Keys.ClientIdentityLoaderHolderLambda;
using ClientUserAuthServiceFactory = SshdSharp.Client.Session.ClientUserAuthServiceFactory;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultClientIdentitiesWatcher = SshdSharp.Client.Config.Keys.DefaultClientIdentitiesWatcher;
using DefaultConnectFuture = SshdSharp.Client.Future.DefaultConnectFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ExplicitPortForwardingTracker = SshdSharp.Client.Session.Forward.ExplicitPortForwardingTracker;
using FilePasswordProviderHolderLambda = SshdSharp.Common.Config.Keys.FilePasswordProviderHolderLambda;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IAuthFuture = SshdSharp.Client.Future.IAuthFuture;
using IAuthenticationIdentitiesProvider = SshdSharp.Client.Auth.IAuthenticationIdentitiesProvider;
using ICancelFuture = SshdSharp.Common.Future.ICancelFuture;
using ICancellable = SshdSharp.Common.Future.ICancellable;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IClientIdentityLoader = SshdSharp.Client.Config.Keys.IClientIdentityLoader;
using IClientProxyConnector = SshdSharp.Client.Session.IClientProxyConnector;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IClientSessionCreator = SshdSharp.Client.Session.IClientSessionCreator;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectFuture = SshdSharp.Client.Future.IConnectFuture;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IFilePasswordProviderManager = SshdSharp.Common.Config.Keys.IFilePasswordProviderManager;
using IForwarderFactory = SshdSharp.Common.Forward.IForwarderFactory;
using IHostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.IHostBasedAuthenticationReporter;
using IHostConfigEntryResolver = SshdSharp.Client.Config.Hosts.IHostConfigEntryResolver;
using IIoConnectFuture = SshdSharp.Common.Io.IIoConnectFuture;
using IIoConnector = SshdSharp.Common.Io.IIoConnector;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using IPasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.IPasswordAuthenticationReporter;
using IPasswordIdentityProvider = SshdSharp.Client.Auth.Password.IPasswordIdentityProvider;
using IPublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.IPublicKeyAuthenticationReporter;
using IServerKeyVerifier = SshdSharp.Client.Keyverifier.IServerKeyVerifier;
using IServiceFactory = SshdSharp.Common.IServiceFactory;
using ISimpleClient = SshdSharp.Client.Simple.ISimpleClient;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using IUserAuthFactory = SshdSharp.Client.Auth.IUserAuthFactory;
using IUserInteraction = SshdSharp.Client.Auth.Keyboard.IUserInteraction;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MultiKeyIdentityProvider = SshdSharp.Common.Keyprovider.MultiKeyIdentityProvider;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Client.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Client.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKey = SshdSharp.Client.Auth.Pubkey.UserAuthPublicKey;
using UserAuthPublicKeyFactory = SshdSharp.Client.Auth.Pubkey.UserAuthPublicKeyFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Entry point for the client side of the SSH protocol.</summary>
/// <remarks>
/// <para>
/// The default configured client can be created using the <see cref="SshClient.SetUpDefaultClient"/>. The next step is to configure
/// and then start the client using the <see cref="SshClient.Start"/> method.
/// </para>
///
/// <para>
/// Sessions can then be created using on of the <see cref="IClientSessionCreator.Connect"/> or
/// <see cref="IClientSessionCreator.Connect"/> methods.
/// </para>
///
/// <para>
/// The client can be stopped any time using the <see cref="SshClient.Stop"/> method.
/// </para>
///
/// <para>
/// Following is an example of using the <c>SshClient</c>:
/// </para>
///
/// <code>
/// try (SshClient client = SshClient.setUpDefaultClient()) {
///      ...further configuration of the client...
///      client.start();
///
///      try (ClientSession session = client.connect(login, host, port)
///                  .verify(...timeout...)
///                  .getSession()) {
///          session.addPasswordIdentity(password);
///          session.auth().verify(...timeout...);
///
///          try (ClientChannel channel = session.createChannel(ClientChannel.CHANNEL_SHELL)) {
///              channel.setIn(new NoCloseInputStream(System.in));
///              channel.setOut(new NoCloseOutputStream(System.out));
///              channel.setErr(new NoCloseOutputStream(System.err));
///              channel.open();
///              channel.waitFor(ClientChannel.CLOSED, 0);
///          } finally {
///              session.close(false);
///          }
///    } finally {
///        client.stop();
///    }
/// }
/// </code>
///
/// Note: the idea is to have one <c>SshClient</c> instance for the entire application and re-use it
/// repeatedly in order to create as many sessions as necessary - possibly with different hosts, ports, users, passwords,
/// etc. - including concurrently. In other words, except for exceptional cases, it is recommended to initialize
/// one instance of <c>SshClient</c> for the application and then use throughout - including for multi-threading. As
/// long as the <c>SshClient</c> is not re-configured it should be multi-thread safe regardless of the target session
/// being created.
/// </remarks>
public class SshClient : AbstractFactoryManager, IClientFactoryManager {
	[Sharpen.JavaName("DEFAULT_SSH_CLIENT_FACTORY")] public static readonly global::SshdSharp.Common.IFactory<SshClient> DefaultSshClientFactory = new global::SshdSharp.Common.FactoryLambda<SshClient>(() => new SshClient());

	/// <summary>Default user authentication preferences if not set</summary>
	[Sharpen.JavaName("DEFAULT_USER_AUTH_FACTORIES")] public static readonly List<IUserAuthFactory> DefaultUserAuthFactories = Collections.UnmodifiableList<IUserAuthFactory>(Collections.ListOf<IUserAuthFactory>(Arrays.AsList<AbstractUserAuthFactory>(UserAuthPublicKeyFactory.Instance, UserAuthKeyboardInteractiveFactory.Instance, UserAuthPasswordFactory.Instance)));

	[Sharpen.JavaName("DEFAULT_SERVICE_FACTORIES")] public static readonly List<IServiceFactory> DefaultServiceFactories = Collections.UnmodifiableList<IServiceFactory>(Arrays.AsList<IServiceFactory>(ClientUserAuthServiceFactory.Instance, ClientConnectionServiceFactory.Instance));

	protected internal IIoConnector connector;

	protected internal global::SshdSharp.Client.Session.SessionFactory sessionFactory;

	protected internal List<IUserAuthFactory> userAuthFactories;

	private IClientProxyConnector proxyConnector;

	private IServerKeyVerifier serverKeyVerifier;

	private IHostConfigEntryResolver hostConfigEntryResolver;

	private IClientIdentityLoader clientIdentityLoader;

	private IKeyIdentityProvider keyIdentityProvider;

	private IPublicKeyAuthenticationReporter publicKeyAuthenticationReporter;

	private IFilePasswordProvider filePasswordProvider;

	private IPasswordIdentityProvider passwordIdentityProvider;

	private IPasswordAuthenticationReporter passwordAuthenticationReporter;

	private IHostBasedAuthenticationReporter hostBasedAuthenticationReporter;

	private IUserInteraction userInteraction;

	private readonly List<object> identities = new CopyOnWriteArrayList<object>();

	private readonly IAuthenticationIdentitiesProvider identitiesProvider;

	private readonly AtomicBoolean started = new AtomicBoolean(false);

	public SshClient() {
		identitiesProvider = IAuthenticationIdentitiesProvider.WrapIdentities(identities);
	}

	public virtual global::SshdSharp.Client.Session.SessionFactory SessionFactory {
		get {
			return sessionFactory;
		}
		set {
			this.sessionFactory = value;
		}
	}

	public virtual IClientProxyConnector ClientProxyConnector {
		get {
			return proxyConnector;
		}
		set {
			this.proxyConnector = value;
		}
	}

	public virtual IServerKeyVerifier ServerKeyVerifier {
		get {
			return serverKeyVerifier;
		}
		set {
			this.serverKeyVerifier = Objects.RequireNonNull<IServerKeyVerifier>(value, "No server key verifier");
		}
	}

	public virtual IHostConfigEntryResolver HostConfigEntryResolver {
		get {
			return hostConfigEntryResolver;
		}
		set {
			this.hostConfigEntryResolver = Objects.RequireNonNull<IHostConfigEntryResolver>(value, "No host configuration entry resolver");
		}
	}

	public virtual IFilePasswordProvider FilePasswordProvider => filePasswordProvider;

	public virtual void SetFilePasswordProvider(IFilePasswordProvider provider) {
		this.filePasswordProvider = Objects.RequireNonNull<IFilePasswordProvider>(provider, "No file password provider");
	}

	public virtual IClientIdentityLoader ClientIdentityLoader => clientIdentityLoader;

	public virtual void SetClientIdentityLoader(IClientIdentityLoader loader) {
		this.clientIdentityLoader = Objects.RequireNonNull<IClientIdentityLoader>(loader, "No client identity loader");
	}

	public virtual IUserInteraction UserInteraction {
		get {
			return userInteraction;
		}
		set {
			this.userInteraction = value;
		}
	}

	public virtual IPasswordAuthenticationReporter PasswordAuthenticationReporter {
		get {
			return passwordAuthenticationReporter;
		}
		set {
			this.passwordAuthenticationReporter = value;
		}
	}

	public virtual IHostBasedAuthenticationReporter HostBasedAuthenticationReporter {
		get {
			return hostBasedAuthenticationReporter;
		}
		set {
			this.hostBasedAuthenticationReporter = value;
		}
	}

	public virtual List<IUserAuthFactory> UserAuthFactories {
		get {
			return userAuthFactories;
		}
		set {
			this.userAuthFactories = ValidateUtils.CheckNotNullAndNotEmpty<IUserAuthFactory, List<IUserAuthFactory>>(value, "No user auth factories");
		}
	}

	public virtual IAuthenticationIdentitiesProvider RegisteredIdentities => identitiesProvider;

	public virtual IPasswordIdentityProvider PasswordIdentityProvider {
		get {
			return passwordIdentityProvider;
		}
		set {
			passwordIdentityProvider = value;
		}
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
		int index = IAuthenticationIdentitiesProvider.FindIdentityIndex(identities, IAuthenticationIdentitiesProvider.PasswordIdentityComparator, password);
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
		int index = IAuthenticationIdentitiesProvider.FindIdentityIndex(identities, IAuthenticationIdentitiesProvider.KeypairIdentityComparator, kp);
		if (index >= 0) {
			return (KeyPair)identities.Remove(index);
		}
		else {
			return null;
		}
	}

	public virtual IKeyIdentityProvider KeyIdentityProvider {
		get {
			return keyIdentityProvider;
		}
		set {
			this.keyIdentityProvider = value;
		}
	}

	public virtual IPublicKeyAuthenticationReporter PublicKeyAuthenticationReporter {
		get {
			return publicKeyAuthenticationReporter;
		}
		set {
			this.publicKeyAuthenticationReporter = value;
		}
	}

	protected internal override void CheckConfig() {
		base.CheckConfig();
		Objects.RequireNonNull<IForwarderFactory>(ForwarderFactory, "ForwarderFactory not set");
		Objects.RequireNonNull<IServerKeyVerifier>(ServerKeyVerifier, "ServerKeyVerifier not set");
		Objects.RequireNonNull<IHostConfigEntryResolver>(HostConfigEntryResolver, "HostConfigEntryResolver not set");
		Objects.RequireNonNull<IClientIdentityLoader>(ClientIdentityLoader, "ClientIdentityLoader not set");
		Objects.RequireNonNull<IFilePasswordProvider>(FilePasswordProvider, "FilePasswordProvider not set");
		// if no client identities override use the default
		IKeyIdentityProvider defaultIdentities = KeyIdentityProvider;
		if (defaultIdentities == null) {
			IKeyIdentityProvider idsWatcher = new DefaultClientIdentitiesWatcher(new ClientIdentityLoaderHolderLambda(() => this.ClientIdentityLoader), new FilePasswordProviderHolderLambda(() => this.FilePasswordProvider));
			KeyIdentityProvider = idsWatcher;
		}
		// Register the additional agent forwarding channel(s) if needed
		ISshAgentFactory agentFactory = AgentFactory;
		if (agentFactory != null) {
			List<IChannelFactory> forwarders = agentFactory.GetChannelForwardingFactories(this);
			if (!GenericUtils.IsEmpty(forwarders)) {
				List<IChannelFactory> factories = ChannelFactories;
				if (GenericUtils.IsEmpty(factories)) {
					factories = forwarders;
				}
				else {
					// create a copy in case un-modifiable original
					List<IChannelFactory> factories2 = new ArrayList<IChannelFactory>(factories.Size() + forwarders.Size());
					factories2.AddAll(factories);
					factories2.AddAll(forwarders);
					factories = factories2;
				}
				SetChannelFactories(factories);
			}
		}
		if (GenericUtils.IsEmpty(ServiceFactories)) {
			SetServiceFactories(DefaultServiceFactories);
		}
		if (GenericUtils.IsEmpty(UserAuthFactories)) {
			UserAuthFactories = DefaultUserAuthFactories;
		}
	}

	public virtual bool IsStarted => started.Get();

	/// <summary>
	/// Starts the SSH client and can start creating sessions using it. Ignored if already <see cref="SshClient.IsStarted">started</see>.
	/// </summary>
	public virtual void Start() {
		if (IsClosed) {
			throw new System.InvalidOperationException("Can not start the client again");
		}
		if (IsStarted) {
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
			Duration maxWait = CoreModuleProperties.StopWaitTime.GetRequired(this);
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

	protected internal override ICloseable GetInnerCloseable() {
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

	public virtual IConnectFuture Connect(string uriStr) {
		Objects.RequireNonNull<string>(uriStr, "No uri address");
		URI uri = URI.Create(uriStr.Contains("//") ? uriStr : "ssh://" + uriStr);
		if (GenericUtils.IsNotEmpty(Strings.Chars(uri.GetScheme())) && !"ssh".Equals(uri.GetScheme())) {
			throw new System.ArgumentException("Unsupported scheme for uri: " + uri);
		}
		string host = uri.GetHost();
		int port = uri.GetPort();
		string userInfo = uri.GetUserInfo();
		return ((IClientSessionCreator)this).Connect(userInfo, host, port);
	}

	public virtual IConnectFuture Connect(string username, SocketAddress targetAddress, IAttributeRepository context, SocketAddress localAddress) {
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

	public virtual IConnectFuture Connect(string username, string host, int port, IAttributeRepository context, SocketAddress localAddress) {
		HostConfigEntry entry = ResolveHost(username, host, port, context, localAddress);
		return Connect(entry, context, localAddress);
	}

	public virtual IConnectFuture Connect(HostConfigEntry hostConfig, IAttributeRepository context, SocketAddress localAddress) {
		List<HostConfigEntry> jumps = ParseProxyJumps(hostConfig, context);
		return DoConnect(hostConfig, jumps, context, localAddress);
	}

	protected internal virtual IConnectFuture DoConnect(HostConfigEntry hostConfig, List<HostConfigEntry> jumps, IAttributeRepository context, SocketAddress localAddress) {
		Objects.RequireNonNull<HostConfigEntry>(hostConfig, "No host configuration");
		string host = ValidateUtils.CheckNotNullAndNotEmpty(hostConfig.HostName, "No target host");
		int port = hostConfig.Port;
		ValidateUtils.CheckTrue(port > 0, "Invalid port: %d", port);
		Collection<string> hostIds = hostConfig.Identities;
		Collection<PathResource> idFiles = GenericUtils.Stream<string>(hostIds).Map<Path>(new FunctionLambda<string, Path>((a0_) => Paths.Get(a0_))).Map<PathResource>(new FunctionLambda<Path, PathResource>((a0_) => new PathResource(a0_))).Collect<ArrayList<PathResource>, object>(Collectors.ToCollection<PathResource, ArrayList<PathResource>>(new SupplierLambda<ArrayList<PathResource>>(() => new ArrayList<PathResource>(hostIds.Size()))));
		IKeyIdentityProvider keys = PreloadClientIdentities(idFiles);
		string username = hostConfig.Username;
		InetSocketAddress targetAddress = new InetSocketAddress(hostConfig.HostName, hostConfig.Port);
		if (GenericUtils.IsNotEmpty(jumps)) {
			IConnectFuture connectFuture = new DefaultConnectFuture(username + "@" + targetAddress, null);
			HostConfigEntry jump = jumps.Remove(0);
			IConnectFuture f1 = DoConnect(jump, jumps, context, null);
			AtomicReference<ICancellable> toCancel = new AtomicReference<ICancellable>(f1);
			connectFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IConnectFuture>((c) => {
				if (!c.IsCanceled) {
					return;
				}
				ICancellable inner = toCancel.Get();
				if (inner == null) {
					return;
				}
				ICancelFuture cancellation = inner.Cancel();
				if (cancellation == null) {
					return;
				}
				cancellation.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICancelFuture>((cf) => {
					if (cf.IsDone) {
						c.Cancellation.SetCanceled();
					}
				}));
			}));
			f1.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IConnectFuture>((f2) => {
				if (f2.IsConnected) {
					IClientSession proxySession = f2.ClientSession;
					try {
						if (connectFuture.IsCanceled) {
							proxySession.Close(true);
						}
						IAuthFuture auth = proxySession.Auth();
						toCancel.Set(auth);
						auth.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IAuthFuture>((f3) => {
							if (f3.IsSuccess) {
								try {
									SshdSocketAddress address = new SshdSocketAddress(hostConfig.HostName, hostConfig.Port);
									ExplicitPortForwardingTracker tracker = proxySession.CreateLocalPortForwardingTracker(SshdSocketAddress.LocalhostAddress, address);
									SshdSocketAddress bound = tracker.BoundAddress;
									IConnectFuture f4 = DoConnect(hostConfig.Username, bound.ToInetSocketAddress(), context, localAddress, keys, hostConfig);
									toCancel.Set(f4);
									if (connectFuture.IsCanceled) {
										f4.Cancel();
									}
									f4.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IConnectFuture>((f5) => {
										if (f5.IsConnected) {
											IClientSession clientSession = f5.ClientSession;
											clientSession.SetAttribute<SshdSocketAddress>(IClientSessionCreator.TargetServer, address);
											connectFuture.SetSession(clientSession);
											proxySession.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((f6) => clientSession.Close(true)));
											clientSession.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((f6) => proxySession.Close(true)));
										}
										else {
											proxySession.Close(true);
											connectFuture.SetException(f5.Exception);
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
								connectFuture.SetException(f3.Exception);
							}
						}));
					}
					catch (System.IO.IOException e) {
						proxySession.Close(true);
						connectFuture.SetException(e);
					}
				}
				else {
					connectFuture.SetException(f2.Exception);
				}
			}));
			return connectFuture;
		}
		else {
			return DoConnect(hostConfig.Username, new InetSocketAddress(host, port), context, localAddress, keys, hostConfig);
		}
	}

	protected internal virtual IConnectFuture DoConnect(string username, SocketAddress targetAddress, IAttributeRepository context, SocketAddress localAddress, IKeyIdentityProvider identities, HostConfigEntry hostConfig) {
		if (connector == null) {
			throw new System.InvalidOperationException("SshClient not started. Please call start() method before connecting to a server");
		}
		IConnectFuture connectFuture = new DefaultConnectFuture(username + "@" + targetAddress, null);
		global::SshdSharp.Common.Future.ISshFutureListener<IIoConnectFuture> listener = CreateConnectCompletionListener(connectFuture, username, targetAddress, identities, hostConfig);
		IIoConnectFuture connectingFuture = connector.Connect(targetAddress, context, localAddress);
		connectFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IConnectFuture>((c) => {
			if (c.IsCanceled) {
				connectingFuture.Cancel();
			}
		}));
		connectingFuture.AddListener(listener);
		return connectFuture;
	}

	protected internal virtual List<HostConfigEntry> ParseProxyJumps(HostConfigEntry entry, IAttributeRepository context) {
		List<HostConfigEntry> hops;
		try {
			hops = ParseProxyJumps(entry.ProxyJump, context);
			if (GenericUtils.IsEmpty(hops)) {
				return hops;
			}
			// If the last entry itself has proxy jumps, we need to append them. Guard against possible proxy jump
			// loops by imposing an upper limit on the total number of jumps.
			for (; ; ) {
				HostConfigEntry last = hops.Get(hops.Size() - 1);
				try {
					List<HostConfigEntry> additionalHops = ParseProxyJumps(last.ProxyJump, context);
					if (additionalHops.IsEmpty()) {
						break;
					}
					else {
						hops.AddAll(additionalHops);
						if (hops.Size() > CoreModuleProperties.MaxProxyJumps.GetRequired(this).Value) {
							throw new System.ArgumentException("Too many proxy jumps for host " + entry.Host);
						}
					}
				}
				catch (System.IO.IOException e) {
					throw new System.ArgumentException("Problem parsing proxyJump from host config " + last.Host, e);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					throw new System.ArgumentException("Problem parsing proxyJump from host config " + last.Host, e);
				}
			}
		}
		catch (System.IO.IOException e) {
			throw new System.ArgumentException("Problem parsing proxyJump from host config " + entry.Host, e);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new System.ArgumentException("Problem parsing proxyJump from host config " + entry.Host, e);
		}
		return hops;
	}

	protected internal virtual List<HostConfigEntry> ParseProxyJumps(string proxyJump, IAttributeRepository context) {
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

	protected internal virtual HostConfigEntry ResolveHost(string username, string host, int port, IAttributeRepository context, SocketAddress localAddress) {
		IHostConfigEntryResolver resolver = HostConfigEntryResolver;
		HostConfigEntry entry = resolver.ResolveEffectiveHost(host, port, localAddress, username, null, context);
		if (entry == null) {
			// generate a synthetic entry
			if (port <= 0) {
				port = SshConstants.DefaultPort;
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

	protected internal virtual IKeyIdentityProvider PreloadClientIdentities<T0_>(Collection<T0_> locations) where T0_ : class, INamedResource {
		return GenericUtils.IsEmpty(locations) ? IKeyIdentityProvider.EmptyKeysProvider : IClientIdentityLoader.AsKeyIdentityProvider(Objects.RequireNonNull<IClientIdentityLoader>(ClientIdentityLoader, "No ClientIdentityLoader"), locations, FilePasswordProvider, CoreModuleProperties.IgnoreInvalidIdentities.GetRequired(this).Value);
	}

	internal sealed class SshFutureListener_1 : global::SshdSharp.Common.Future.ISshFutureListener<IIoConnectFuture> {
		internal SshFutureListener_1(SshClient outer_, IConnectFuture val_connectFuture, string val_username, SocketAddress val_address, IKeyIdentityProvider val_identities, HostConfigEntry val_hostConfig) {
			this.outer_ = outer_;
			this.val_connectFuture = val_connectFuture;
			this.val_username = val_username;
			this.val_address = val_address;
			this.val_identities = val_identities;
			this.val_hostConfig = val_hostConfig;
		}

		public void OperationComplete(IIoConnectFuture future) {
			if (future.IsCanceled) {
				ICancelFuture cancellation = val_connectFuture.Cancel();
				if (cancellation != null) {
					future.Cancellation.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICancelFuture>((f) => cancellation.SetCanceled(f.BackTrace)));
				}
				return;
			}
			System.Exception t = future.Exception;
			if (t != null) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("operationComplete({}@{}) failed ({}): {}", val_username, val_address, t.GetType().GetSimpleName(), t.Message);
				}
				val_connectFuture.SetException(t);
			}
			else {
				IIoSession ioSession = future.Session;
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

		internal readonly IConnectFuture val_connectFuture;

		internal readonly string val_username;

		internal readonly SocketAddress val_address;

		internal readonly IKeyIdentityProvider val_identities;

		internal readonly HostConfigEntry val_hostConfig;

		internal readonly SshClient outer_;
	}

	protected internal virtual global::SshdSharp.Common.Future.ISshFutureListener<IIoConnectFuture> CreateConnectCompletionListener(IConnectFuture connectFuture, string username, SocketAddress address, IKeyIdentityProvider identities, HostConfigEntry hostConfig) {
		return new SshFutureListener_1(this, connectFuture, username, address, identities, hostConfig);
	}

	protected internal virtual void OnConnectOperationComplete(IIoSession ioSession, IConnectFuture connectFuture, string username, SocketAddress address, IKeyIdentityProvider identities, HostConfigEntry hostConfig) {
		AbstractClientSession session = (AbstractClientSession)AbstractSession.GetSession(ioSession);
		session.SetUsername(username);
		session.SetConnectAddress(address);
		bool useDefaultIdentities = !hostConfig.IsIdentitiesOnly;
		session.SetAttribute<bool?>(UserAuthPublicKey.UseDefaultIdentities, Boolean.ValueOf(useDefaultIdentities));
		string identityAgent = hostConfig.GetProperty(HostConfigEntry.IdentityAgent);
		session.SetAttribute<string>(UserAuthPublicKey.IdentityAgent, identityAgent == null ? "" : identityAgent);
		if (useDefaultIdentities) {
			SetupDefaultSessionIdentities(session, identities);
		}
		else if (identities == null) {
			session.KeyIdentityProvider = IKeyIdentityProvider.EmptyKeysProvider;
		}
		else {
			session.KeyIdentityProvider = EnsureFilePasswordProvider(identities);
		}
		connectFuture.SetSession(session);
		if ((object)session != (object)connectFuture.Session) {
			// Must have been canceled before
			try {
				session.Close(true);
			}
			finally {
				ICancelFuture cancellation = connectFuture.Cancel();
				if (cancellation != null) {
					cancellation.SetCanceled();
				}
			}
		}
	}

	/// <summary>
	/// Sets this client's <see cref="IFilePasswordProvider"/> on the <see cref="IKeyIdentityProvider"/> if it is an
	/// <c>AbstractResourceKeyPairProvider</c> or implements <see cref="IFilePasswordProviderManager"/> and doesn't have one
	/// yet. If the given <c>identities</c> is a <see cref="MultiKeyIdentityProvider"/>, the wrapped identity providers are
	/// set up.
	/// </summary>
	/// <param name="identities"><see cref="IKeyIdentityProvider"/> to set up</param>
	/// <returns>a <see cref="IKeyIdentityProvider"/> configured with a <see cref="IFilePasswordProvider"/></returns>
	/// <seealso cref="SshClient.FilePasswordProvider"/>
	protected internal virtual IKeyIdentityProvider EnsureFilePasswordProvider(IKeyIdentityProvider identities) {
		if (identities is IFilePasswordProviderManager) {
			IFilePasswordProviderManager keyProvider = (IFilePasswordProviderManager)identities;
			if (keyProvider.FilePasswordProvider == null) {
				IFilePasswordProvider passwordProvider = FilePasswordProvider;
				if (passwordProvider != null) {
					keyProvider.SetFilePasswordProvider(passwordProvider);
				}
			}
		}
		else if (identities is MultiKeyIdentityProvider) {
			MultiKeyIdentityProvider multiProvider = (MultiKeyIdentityProvider)identities;
			multiProvider.Providers.ForEach(new ConsumerLambda<IKeyIdentityProvider>((a0_) => this.EnsureFilePasswordProvider(a0_)));
		}
		return identities;
	}

	protected internal virtual void SetupDefaultSessionIdentities(IClientSession session, IKeyIdentityProvider extraIdentities) {
		bool debugEnabled = log.IsDebugEnabled();
		// check if session listener intervened
		IKeyIdentityProvider kpSession = session.KeyIdentityProvider;
		IKeyIdentityProvider kpClient = KeyIdentityProvider;
		if (global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<IKeyIdentityProvider>(kpSession, kpClient)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) key identity provider override in session listener", session);
			}
		}
		// Prefer the extra identities to come first since they were probably indicated by the host-config entry
		IKeyIdentityProvider kpEffective = IKeyIdentityProvider.ResolveKeyIdentityProvider(extraIdentities, kpSession);
		kpEffective = EnsureFilePasswordProvider(kpEffective);
		if (!global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<IKeyIdentityProvider>(kpSession, kpEffective)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) key identity provider enhanced", session);
			}
			session.KeyIdentityProvider = kpEffective;
		}
		IPasswordIdentityProvider passSession = session.PasswordIdentityProvider;
		IPasswordIdentityProvider passClient = PasswordIdentityProvider;
		if (!global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<IPasswordIdentityProvider>(passSession, passClient)) {
			if (debugEnabled) {
				log.Debug("setupDefaultSessionIdentities({}) password provider override", session);
			}
		}
		IAuthenticationIdentitiesProvider idsClient = RegisteredIdentities;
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

	protected internal virtual IIoConnector CreateConnector() {
		return IoServiceFactory.CreateConnector(SessionFactory);
	}

	protected internal virtual global::SshdSharp.Client.Session.SessionFactory CreateSessionFactory() {
		return new global::SshdSharp.Client.Session.SessionFactory(this);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Integer.ToHexString(GetHashCode()) + "]";
	}

	/// <summary>Setup a default client, starts it and then wraps it as a <see cref="ISimpleClient"/></summary>
	/// <returns>
	/// The <see cref="ISimpleClient"/> wrapper. Note: when the wrapper is closed the client is also stopped
	/// </returns>
	/// <seealso cref="SshClient.SetUpDefaultClient"/>
	/// <seealso cref="SshClient.WrapAsSimpleClient"/>
	public static ISimpleClient SetUpDefaultSimpleClient() {
		SshClient client = SetUpDefaultClient();
		client.Start();
		return WrapAsSimpleClient(client);
	}

	internal sealed class Channel_2 : global::Sharpen.Channel {
		internal Channel_2(SshClient val_client) {
			this.val_client = val_client;
		}

		public bool IsOpen() {
			return ((ICloseable)val_client).IsOpen();
		}

		public void Close() {
			System.Exception err = null;
			try {
				((ICloseable)val_client).Close();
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

	/// <summary>Wraps an <see cref="SshClient"/> instance as a <see cref="ISimpleClient"/></summary>
	/// <param name="client">
	/// The client instance - never <c>null</c>. Note: client must be started before the
	///                simple client wrapper is used.
	/// </param>
	/// <returns>
	/// The <see cref="ISimpleClient"/> wrapper. Note: when the wrapper is closed the client is also
	///                stopped
	/// </returns>
	public static ISimpleClient WrapAsSimpleClient(SshClient client) {
		Objects.RequireNonNull<SshClient>(client, "No client instance");
		// wrap the client so that close() is also stop()
		global::Sharpen.Channel channel = new Channel_2(client);
		return AbstractSimpleClientSessionCreator.Wrap(client, channel);
	}

	/// <summary>Setup a default client. The client does not require any additional setup.</summary>
	/// <returns>a newly create <see cref="SshClient"/> with default configurations</returns>
	public static SshClient SetUpDefaultClient() {
		ClientBuilder builder = ClientBuilder.Builder();
		return builder.Build();
	}

	/// <typeparam name="C">The generic client class</typeparam>
	/// <param name="client">The <see cref="SshClient"/> to updated</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// The updated <c>client</c> instance - provided a non-<c>null</c>
	///                                  <see cref="IKeyPairProvider"/> was generated
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static C SetKeyPairProvider<C>(C client, bool strict, bool supportedOnly, IFilePasswordProvider provider, params LinkOption[] options) where C : SshClient {
		return SetKeyPairProvider<C>(client, PublicKeyEntry.GetDefaultKeysFolderPath(), strict, supportedOnly, provider, options);
	}

	/// <typeparam name="C">The generic client class</typeparam>
	/// <param name="client">The <see cref="SshClient"/> to updated</param>
	/// <param name="dir">The folder to scan for the built-in identities</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// The updated <c>client</c> instance - provided a non-<c>null</c>
	///                                  <see cref="IKeyIdentityProvider"/> was generated
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static C SetKeyPairProvider<C>(C client, Path dir, bool strict, bool supportedOnly, IFilePasswordProvider provider, params LinkOption[] options) where C : SshClient {
		IKeyIdentityProvider kpp = ClientIdentity.LoadDefaultKeyPairProvider(dir, strict, supportedOnly, provider, options);
		if (kpp != null) {
			client.KeyIdentityProvider = kpp;
		}
		return client;
	}
}
