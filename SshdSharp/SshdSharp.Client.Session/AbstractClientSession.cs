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
namespace SshdSharp.Client.Session;

using Sharpen;
using AbstractConnectionService = SshdSharp.Common.Session.Helpers.AbstractConnectionService;
using AbstractSession = SshdSharp.Common.Session.Helpers.AbstractSession;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AuthFuture = SshdSharp.Client.Future.AuthFuture;
using AuthenticationIdentitiesProvider = SshdSharp.Client.Auth.AuthenticationIdentitiesProvider;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelDirectTcpip = SshdSharp.Client.Channel.ChannelDirectTcpip;
using ChannelExec = SshdSharp.Client.Channel.ChannelExec;
using ChannelShell = SshdSharp.Client.Channel.ChannelShell;
using ChannelSubsystem = SshdSharp.Client.Channel.ChannelSubsystem;
using CipherNone = SshdSharp.Common.Cipher.CipherNone;
using ClientChannel = SshdSharp.Client.Channel.ClientChannel;
using ClientFactoryManager = SshdSharp.Client.ClientFactoryManager;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using FactoryManager = SshdSharp.Common.FactoryManager;
using Forwarder = SshdSharp.Common.Forward.Forwarder;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexExtensionHandler = SshdSharp.Common.Kex.Extension.KexExtensionHandler;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KexState = SshdSharp.Common.Kex.KexState;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using PasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter;
using PasswordIdentityProvider = SshdSharp.Client.Auth.Password.PasswordIdentityProvider;
using PtyChannelConfigurationHolder = SshdSharp.Common.Channel.PtyChannelConfigurationHolder;
using PublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerKeyVerifier = SshdSharp.Client.Keyverifier.ServerKeyVerifier;
using Service = SshdSharp.Common.Service;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SessionDisconnectHandler = SshdSharp.Common.Session.SessionDisconnectHandler;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides default implementations of {@link ClientSession} related methods
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractClientSession : AbstractSession, ClientSession {
	protected internal readonly bool sendImmediateClientIdentification;

	protected internal readonly bool sendImmediateKexInit;

	private readonly List<object> identities = new CopyOnWriteArrayList<object>();

	private readonly AuthenticationIdentitiesProvider identitiesProvider;

	private readonly AttributeRepository connectionContext;

	private PublicKey serverKey;

	private ServerKeyVerifier serverKeyVerifier;

	private UserInteraction userInteraction;

	private PasswordIdentityProvider passwordIdentityProvider;

	private PasswordAuthenticationReporter passwordAuthenticationReporter;

	private KeyIdentityProvider keyIdentityProvider;

	private PublicKeyAuthenticationReporter publicKeyAuthenticationReporter;

	private HostBasedAuthenticationReporter hostBasedAuthenticationReporter;

	private List<UserAuthFactory> userAuthFactories;

	private SocketAddress connectAddress;

	private ClientProxyConnector proxyConnector;

	private volatile bool useNoneCipher;

	protected internal AbstractClientSession(ClientFactoryManager factoryManager, IoSession ioSession) : base(false, factoryManager, ioSession) {
		sendImmediateClientIdentification = CoreModuleProperties.SEND_IMMEDIATE_IDENTIFICATION.GetRequired(this).Value;
		sendImmediateKexInit = CoreModuleProperties.SEND_IMMEDIATE_KEXINIT.GetRequired(this).Value;
		identitiesProvider = AuthenticationIdentitiesProvider.WrapIdentities(identities);
		connectionContext = (AttributeRepository)ioSession.GetAttribute(typeof(AttributeRepository));
	}

	public virtual AttributeRepository GetConnectionContext() {
		return connectionContext;
	}

	public override ClientFactoryManager GetFactoryManager() {
		return (ClientFactoryManager)base.GetFactoryManager();
	}

	public virtual SocketAddress GetConnectAddress() {
		return ResolvePeerAddress(connectAddress);
	}

	public virtual void SetConnectAddress(SocketAddress connectAddress) {
		this.connectAddress = connectAddress;
	}

	public virtual PublicKey GetServerKey() {
		return serverKey;
	}

	public virtual void SetServerKey(PublicKey serverKey) {
		if (log.IsDebugEnabled()) {
			log.Debug("setServerKey({}) keyType={}, digest={}", this, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey));
		}
		this.serverKey = serverKey;
	}

	public virtual ServerKeyVerifier GetServerKeyVerifier() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<ServerKeyVerifier>(typeof(ServerKeyVerifier), serverKeyVerifier, manager.GetServerKeyVerifier());
	}

	public virtual void SetServerKeyVerifier(ServerKeyVerifier serverKeyVerifier) {
		this.serverKeyVerifier = serverKeyVerifier;
		// OK if null - inherit from parent
	}

	public virtual UserInteraction GetUserInteraction() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<UserInteraction>(typeof(UserInteraction), userInteraction, manager.GetUserInteraction());
	}

	public virtual void SetUserInteraction(UserInteraction userInteraction) {
		this.userInteraction = userInteraction;
		// OK if null - inherit from parent
	}

	public virtual PasswordAuthenticationReporter GetPasswordAuthenticationReporter() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<PasswordAuthenticationReporter>(typeof(PasswordAuthenticationReporter), passwordAuthenticationReporter, manager.GetPasswordAuthenticationReporter());
	}

	public virtual void SetPasswordAuthenticationReporter(PasswordAuthenticationReporter reporter) {
		this.passwordAuthenticationReporter = reporter;
	}

	public virtual List<UserAuthFactory> GetUserAuthFactories() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveFactories<UserAuthFactory, List<UserAuthFactory>>(userAuthFactories, manager.GetUserAuthFactories());
	}

	public virtual void SetUserAuthFactories(List<UserAuthFactory> userAuthFactories) {
		this.userAuthFactories = userAuthFactories;
		// OK if null/empty - inherit from parent
	}

	public virtual AuthenticationIdentitiesProvider GetRegisteredIdentities() {
		return identitiesProvider;
	}

	public virtual PasswordIdentityProvider GetPasswordIdentityProvider() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<PasswordIdentityProvider>(typeof(PasswordIdentityProvider), passwordIdentityProvider, manager.GetPasswordIdentityProvider());
	}

	public virtual void SetPasswordIdentityProvider(PasswordIdentityProvider provider) {
		passwordIdentityProvider = provider;
	}

	public virtual KeyIdentityProvider GetKeyIdentityProvider() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<KeyIdentityProvider>(typeof(KeyIdentityProvider), keyIdentityProvider, manager.GetKeyIdentityProvider());
	}

	public virtual void SetKeyIdentityProvider(KeyIdentityProvider keyIdentityProvider) {
		this.keyIdentityProvider = keyIdentityProvider;
	}

	public virtual PublicKeyAuthenticationReporter GetPublicKeyAuthenticationReporter() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<PublicKeyAuthenticationReporter>(typeof(PublicKeyAuthenticationReporter), publicKeyAuthenticationReporter, manager.GetPublicKeyAuthenticationReporter());
	}

	public virtual void SetPublicKeyAuthenticationReporter(PublicKeyAuthenticationReporter reporter) {
		this.publicKeyAuthenticationReporter = reporter;
	}

	public virtual HostBasedAuthenticationReporter GetHostBasedAuthenticationReporter() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<HostBasedAuthenticationReporter>(typeof(HostBasedAuthenticationReporter), hostBasedAuthenticationReporter, manager.GetHostBasedAuthenticationReporter());
	}

	public virtual void SetHostBasedAuthenticationReporter(HostBasedAuthenticationReporter reporter) {
		this.hostBasedAuthenticationReporter = reporter;
	}

	public virtual ClientProxyConnector GetClientProxyConnector() {
		ClientFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<ClientProxyConnector>(typeof(ClientProxyConnector), proxyConnector, manager.GetClientProxyConnector());
	}

	public virtual void SetClientProxyConnector(ClientProxyConnector proxyConnector) {
		this.proxyConnector = proxyConnector;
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
			PublicKey key = kp.GetPublic();
			log.Debug("addPublicKeyIdentity({}) {}-{}", this, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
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

	protected internal virtual void InitializeKeyExchangePhase() {
		KexExtensionHandler extHandler = GetKexExtensionHandler();
		if ((extHandler == null) || (!extHandler.IsKexExtensionsAvailable(this, KexExtensionHandler.AvailabilityPhase.PREKEX))) {
			kexState.Set(KexState.INIT);
			SendKexInit();
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("initializeKexPhase({}) delay KEX-INIT until server-side one received", this);
			}
		}
	}

	protected internal virtual void InitializeProxyConnector() {
		ClientProxyConnector proxyConnector = GetClientProxyConnector();
		bool debugEnabled = log.IsDebugEnabled();
		if (proxyConnector == null) {
			if (debugEnabled) {
				log.Debug("initializeProxyConnector({}) no proxy to initialize", this);
			}
			return;
		}
		try {
			if (debugEnabled) {
				log.Debug("initializeProxyConnector({}) initialize proxy={}", this, proxyConnector);
			}
			proxyConnector.SendClientProxyMetadata(this);
			if (debugEnabled) {
				log.Debug("initializeProxyConnector({}) proxy={} initialized", this, proxyConnector);
			}
		}
		catch (System.Exception t) {
			Warn("initializeProxyConnector({}) failed ({}) to send proxy metadata: {}", this, t.GetType().GetSimpleName(), t.Message, t);
			if (t is System.Exception) {
				throw (System.Exception)t;
			}
			else {
				throw new RuntimeSshException(t);
			}
		}
	}

	protected internal virtual IoWriteFuture SendClientIdentification() {
		clientVersion = ResolveIdentificationString(CoreModuleProperties.CLIENT_IDENTIFICATION.GetName());
		// Note: we intentionally use an unmodifiable list in order to enforce the fact that client cannot send header lines
		SignalSendIdentification(clientVersion, Collections.EmptyList<string>());
		return SendIdentification(clientVersion, Collections.EmptyList<string>());
	}

	public virtual ClientChannel CreateChannel(string type) {
		return CreateChannel(type, null);
	}

	public virtual ClientChannel CreateChannel(string type, string subType) {
		if (Channel.CHANNEL_SHELL.Equals(type)) {
			return ((ClientSession)this).CreateShellChannel();
		}
		else if (Channel.CHANNEL_EXEC.Equals(type)) {
			return ((ClientSession)this).CreateExecChannel(subType);
		}
		else if (Channel.CHANNEL_SUBSYSTEM.Equals(type)) {
			return CreateSubsystemChannel(subType);
		}
		else {
			throw new System.ArgumentException("Unsupported channel type requested: " + type);
		}
	}

	public virtual ChannelExec CreateExecChannel(string command, Charset charset, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		ChannelExec channel = new ChannelExec(command, charset, ptyConfig, env);
		ConnectionService service = GetConnectionService();
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, command, id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelExec CreateExecChannel(byte[] command, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		ChannelExec channel = new ChannelExec(command, ptyConfig, env);
		ConnectionService service = GetConnectionService();
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, Strings.New(command, StandardCharsets.UTF_8), id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelSubsystem CreateSubsystemChannel(string subsystem) {
		ChannelSubsystem channel = new ChannelSubsystem(subsystem);
		ConnectionService service = GetConnectionService();
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createSubsystemChannel({})[{}] created id={}", this, subsystem, id);
		}
		return channel;
	}

	public virtual ChannelDirectTcpip CreateDirectTcpipChannel(SshdSocketAddress local, SshdSocketAddress remote) {
		ChannelDirectTcpip channel = new ChannelDirectTcpip(local, remote);
		ConnectionService service = GetConnectionService();
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createDirectTcpipChannel({})[{} => {}] created id={}", this, local, remote, id);
		}
		return channel;
	}

	protected internal virtual ClientUserAuthService GetUserAuthService() {
		return GetService<ClientUserAuthService>(typeof(ClientUserAuthService));
	}

	protected internal override ConnectionService GetConnectionService() {
		return GetService<ConnectionService>(typeof(ConnectionService));
	}

	public virtual SshdSocketAddress StartLocalPortForwarding(SshdSocketAddress local, SshdSocketAddress remote) {
		Forwarder forwarder = GetForwarder();
		return forwarder.StartLocalPortForwarding(local, remote);
	}

	public virtual void StopLocalPortForwarding(SshdSocketAddress local) {
		Forwarder forwarder = GetForwarder();
		forwarder.StopLocalPortForwarding(local);
	}

	public virtual SshdSocketAddress StartRemotePortForwarding(SshdSocketAddress remote, SshdSocketAddress local) {
		Forwarder forwarder = GetForwarder();
		return forwarder.StartRemotePortForwarding(remote, local);
	}

	public virtual void StopRemotePortForwarding(SshdSocketAddress remote) {
		Forwarder forwarder = GetForwarder();
		forwarder.StopRemotePortForwarding(remote);
	}

	public virtual SshdSocketAddress StartDynamicPortForwarding(SshdSocketAddress local) {
		Forwarder forwarder = GetForwarder();
		return forwarder.StartDynamicPortForwarding(local);
	}

	public virtual void StopDynamicPortForwarding(SshdSocketAddress local) {
		Forwarder forwarder = GetForwarder();
		forwarder.StopDynamicPortForwarding(local);
	}

	protected internal override Forwarder GetForwarder() {
		ConnectionService service = Objects.RequireNonNull<ConnectionService>(GetConnectionService(), "No connection service");
		return Objects.RequireNonNull<Forwarder>(service.GetForwarder(), "No forwarder");
	}

	protected internal override string ResolveAvailableSignaturesProposal(FactoryManager manager) {
		// the client does not have to provide keys for the available signatures
		ValidateUtils.CheckTrue((object)manager == (object)GetFactoryManager(), "Mismatched factory manager instances");
		return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Signature>>(GetSignatureFactories());
	}

	public override void StartService(string name, Buffer buffer) {
		SessionDisconnectHandler handler = GetSessionDisconnectHandler();
		if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SSH_MSG_SERVICE_REQUEST, name, buffer)) {
			if (log.IsDebugEnabled()) {
				log.Debug("startService({}) ignore unknown service={} by handler", this, name);
			}
			return;
		}
		throw new System.InvalidOperationException("Starting services is not supported on the client side: " + name);
	}

	public virtual ChannelShell CreateShellChannel(PtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		if ((inCipher is CipherNone) || (outCipher is CipherNone)) {
			throw new System.InvalidOperationException("Interactive channels are not supported with none cipher");
		}
		ChannelShell channel = new ChannelShell(ptyConfig, env);
		ConnectionService service = GetConnectionService();
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createShellChannel({}) created id={} - PTY={}", this, id, ptyConfig);
		}
		return channel;
	}

	protected internal override bool ReadIdentification(Buffer buffer) {
		List<string> ident = DoReadIdentification(buffer, false);
		int numLines = GenericUtils.Size(ident);
		serverVersion = (numLines <= 0) ? null : ident.Remove(numLines - 1);
		if (serverVersion == null) {
			return false;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("readIdentification({}) Server version string: {}", this, serverVersion);
		}
		if (!SessionContext.IsValidVersionPrefix(serverVersion)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED, "Unsupported protocol version: " + serverVersion);
		}
		SignalExtraServerVersionInfo(serverVersion, ident);
		// Now that we have the server's identity reported see if have delayed any of our duties...
		if (!sendImmediateClientIdentification) {
			SendClientIdentification();
			// if client identification not sent then KEX-INIT was not sent either
			InitializeKeyExchangePhase();
		}
		else if (!sendImmediateKexInit) {
			// if client identification sent, perhaps we delayed KEX-INIT
			InitializeKeyExchangePhase();
		}
		return true;
	}

	protected internal virtual void SignalExtraServerVersionInfo(string version, List<string> lines) {
		SignalPeerIdentificationReceived(version, lines);
		if (GenericUtils.IsEmpty(lines)) {
			return;
		}
		UserInteraction ui = GetUserInteraction();
		try {
			if ((ui != null) && ui.IsInteractionAllowed(this)) {
				ui.ServerVersionInfo(this, lines);
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("signalExtraServerVersionInfo({})[{}] failed ({}) to consult interaction: {}", this, version, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
	}

	protected internal override byte[] SendKexInit(Map<KexProposalOption, string> proposal) {
		MergeProposals(clientProposal, proposal);
		return base.SendKexInit(proposal);
	}

	protected internal override void SetKexSeed(params byte[] seed) {
		SetClientKexData(seed);
	}

	protected internal override byte[] ReceiveKexInit(Buffer buffer) {
		byte[] seed = base.ReceiveKexInit(buffer);
		/*
		 * Check if the session has delayed its KEX-INIT until the server's one was received in order to support KEX
		 * extension negotiation (RFC 8308).
		 */
		if (kexState.CompareAndSet(KexState.UNKNOWN, KexState.RUN)) {
			if (log.IsDebugEnabled()) {
				log.Debug("receiveKexInit({}) sending client proposal", this);
			}
			kexState.Set(KexState.INIT);
			SendKexInit();
		}
		return seed;
	}

	protected internal override void ReceiveKexInit(Map<KexProposalOption, string> proposal, byte[] seed) {
		MergeProposals(serverProposal, proposal);
		SetServerKexData(seed);
	}

	protected internal override void CheckKeys() {
		ServerKeyVerifier serverKeyVerifier = Objects.RequireNonNull<ServerKeyVerifier>(GetServerKeyVerifier(), "No server key verifier");
		IoSession networkSession = GetIoSession();
		SocketAddress remoteAddress = networkSession.GetRemoteAddress();
		PublicKey serverKey = Objects.RequireNonNull<PublicKey>(GetServerKey(), "No server key to verify");
		SshdSocketAddress targetServerAddress = GetAttribute<SshdSocketAddress>(ClientSessionCreator.TARGET_SERVER);
		if (targetServerAddress != null) {
			remoteAddress = targetServerAddress.ToInetSocketAddress();
		}
		bool verified = serverKeyVerifier.VerifyServerKey(this, remoteAddress, serverKey);
		if (log.IsDebugEnabled()) {
			log.Debug("checkKeys({}) key={}-{}, verified={}", this, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey), verified);
		}
		if (!verified) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_HOST_KEY_NOT_VERIFIABLE, "Server key did not validate");
		}
	}

	public virtual KeyExchangeFuture SwitchToNoneCipher() {
		Service service = currentService.GetService();
		if (!(service is AbstractConnectionService) || !GenericUtils.IsEmpty(((AbstractConnectionService)service).GetChannels())) {
			throw new System.InvalidOperationException("The switch to the none cipher must be done immediately after authentication");
		}
		Map<KexProposalOption, string> serverProposal = GetServerKexProposals();
		Map<KexProposalOption, string> clientProposal = GetClientKexProposals();
		// Figure out whether both do support the none cipher in both directions
		bool c2sEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(serverProposal.Get(KexProposalOption.C2SENC));
		bool s2cEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(serverProposal.Get(KexProposalOption.S2CENC));
		if (!c2sEncNone || !s2cEncNone) {
			throw new SshException("Server does not support none cipher");
		}
		c2sEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(clientProposal.Get(KexProposalOption.C2SENC));
		s2cEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(clientProposal.Get(KexProposalOption.S2CENC));
		if (!c2sEncNone || !s2cEncNone) {
			throw new SshException("Client does not support none cipher");
		}
		useNoneCipher = true;
		return ReExchangeKeys();
	}

	protected internal override Map<KexProposalOption, string> GetKexProposal() {
		Map<KexProposalOption, string> result = base.GetKexProposal();
		if (useNoneCipher) {
			result.Put(KexProposalOption.C2SENC, BuiltinCiphers.none.GetName());
			result.Put(KexProposalOption.S2CENC, BuiltinCiphers.none.GetName());
		}
		return result;
	}

	public abstract AuthFuture Auth();

	public abstract Map<object, object> GetMetadataMap();

	public abstract Set<ClientSession.ClientSessionEvent> GetSessionState();

	public abstract Set<ClientSession.ClientSessionEvent> WaitFor(Collection<ClientSession.ClientSessionEvent> a0, long a1);
}
