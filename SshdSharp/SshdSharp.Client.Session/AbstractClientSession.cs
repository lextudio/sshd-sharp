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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using PtyChannelConfigurationHolder = SshdSharp.Common.Channel.PtyChannelConfigurationHolder;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Service = SshdSharp.Common.Service;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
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

	private global::SshdSharp.Client.Keyverifier.ServerKeyVerifier serverKeyVerifier;

	private global::SshdSharp.Client.Auth.Keyboard.UserInteraction userInteraction;

	private global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider passwordIdentityProvider;

	private global::SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter passwordAuthenticationReporter;

	private global::SshdSharp.Common.Keyprovider.KeyIdentityProvider keyIdentityProvider;

	private global::SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter publicKeyAuthenticationReporter;

	private global::SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter hostBasedAuthenticationReporter;

	private List<UserAuthFactory> userAuthFactories;

	private SocketAddress connectAddress;

	private global::SshdSharp.Client.Session.ClientProxyConnector proxyConnector;

	private volatile bool useNoneCipher;

	protected internal AbstractClientSession(ClientFactoryManager factoryManager, global::SshdSharp.Common.Io.IoSession ioSession) : base(false, factoryManager, ioSession) {
		sendImmediateClientIdentification = CoreModuleProperties.SEND_IMMEDIATE_IDENTIFICATION.GetRequired(this).Value;
		sendImmediateKexInit = CoreModuleProperties.SEND_IMMEDIATE_KEXINIT.GetRequired(this).Value;
		identitiesProvider = AuthenticationIdentitiesProvider.WrapIdentities(identities);
		connectionContext = (AttributeRepository)ioSession.GetAttribute(typeof(AttributeRepository));
	}

	public virtual AttributeRepository ConnectionContext => connectionContext;

	public override ClientFactoryManager FactoryManager => (ClientFactoryManager)base.FactoryManager;

	public virtual SocketAddress ConnectAddress => ResolvePeerAddress(connectAddress);

	public virtual void SetConnectAddress(SocketAddress connectAddress) {
		this.connectAddress = connectAddress;
	}

	public virtual PublicKey ServerKey => serverKey;

	public virtual void SetServerKey(PublicKey serverKey) {
		if (log.IsDebugEnabled()) {
			log.Debug("setServerKey({}) keyType={}, digest={}", this, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey));
		}
		this.serverKey = serverKey;
	}

	public virtual global::SshdSharp.Client.Keyverifier.ServerKeyVerifier ServerKeyVerifier {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Keyverifier.ServerKeyVerifier>(typeof(global::SshdSharp.Client.Keyverifier.ServerKeyVerifier), serverKeyVerifier, manager.ServerKeyVerifier);
		}
		set {
			this.serverKeyVerifier = value;
			// OK if null - inherit from parent
		}
	}

	public virtual global::SshdSharp.Client.Auth.Keyboard.UserInteraction UserInteraction {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Auth.Keyboard.UserInteraction>(typeof(global::SshdSharp.Client.Auth.Keyboard.UserInteraction), userInteraction, manager.UserInteraction);
		}
		set {
			this.userInteraction = value;
			// OK if null - inherit from parent
		}
	}

	public virtual global::SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter PasswordAuthenticationReporter {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter>(typeof(global::SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter), passwordAuthenticationReporter, manager.PasswordAuthenticationReporter);
		}
		set {
			this.passwordAuthenticationReporter = value;
		}
	}

	public virtual List<UserAuthFactory> UserAuthFactories {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveFactories<UserAuthFactory, List<UserAuthFactory>>(userAuthFactories, manager.UserAuthFactories);
		}
		set {
			this.userAuthFactories = value;
			// OK if null/empty - inherit from parent
		}
	}

	public virtual AuthenticationIdentitiesProvider RegisteredIdentities => identitiesProvider;

	public virtual global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider PasswordIdentityProvider {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider>(typeof(global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider), passwordIdentityProvider, manager.PasswordIdentityProvider);
		}
		set {
			passwordIdentityProvider = value;
		}
	}

	public virtual global::SshdSharp.Common.Keyprovider.KeyIdentityProvider KeyIdentityProvider {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Common.Keyprovider.KeyIdentityProvider>(typeof(global::SshdSharp.Common.Keyprovider.KeyIdentityProvider), keyIdentityProvider, manager.KeyIdentityProvider);
		}
		set {
			this.keyIdentityProvider = value;
		}
	}

	public virtual global::SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter PublicKeyAuthenticationReporter {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter>(typeof(global::SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter), publicKeyAuthenticationReporter, manager.PublicKeyAuthenticationReporter);
		}
		set {
			this.publicKeyAuthenticationReporter = value;
		}
	}

	public virtual global::SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter HostBasedAuthenticationReporter {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter>(typeof(global::SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter), hostBasedAuthenticationReporter, manager.HostBasedAuthenticationReporter);
		}
		set {
			this.hostBasedAuthenticationReporter = value;
		}
	}

	public virtual global::SshdSharp.Client.Session.ClientProxyConnector ClientProxyConnector {
		get {
			ClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Client.Session.ClientProxyConnector>(typeof(global::SshdSharp.Client.Session.ClientProxyConnector), proxyConnector, manager.ClientProxyConnector);
		}
		set {
			this.proxyConnector = value;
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
		global::SshdSharp.Common.Kex.Extension.KexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler == null) || (!extHandler.IsKexExtensionsAvailable(this, global::SshdSharp.Common.Kex.Extension.KexExtensionHandler.AvailabilityPhase.PREKEX))) {
			kexState.Set(global::SshdSharp.Common.Kex.KexState.INIT);
			SendKexInit();
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("initializeKexPhase({}) delay KEX-INIT until server-side one received", this);
			}
		}
	}

	protected internal virtual void InitializeProxyConnector() {
		global::SshdSharp.Client.Session.ClientProxyConnector proxyConnector = ClientProxyConnector;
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
		clientVersion = ResolveIdentificationString(CoreModuleProperties.CLIENT_IDENTIFICATION.Name);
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
		global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, command, id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelExec CreateExecChannel(byte[] command, PtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		ChannelExec channel = new ChannelExec(command, ptyConfig, env);
		global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, Strings.New(command, StandardCharsets.UTF_8), id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelSubsystem CreateSubsystemChannel(string subsystem) {
		ChannelSubsystem channel = new ChannelSubsystem(subsystem);
		global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createSubsystemChannel({})[{}] created id={}", this, subsystem, id);
		}
		return channel;
	}

	public virtual ChannelDirectTcpip CreateDirectTcpipChannel(SshdSocketAddress local, SshdSocketAddress remote) {
		ChannelDirectTcpip channel = new ChannelDirectTcpip(local, remote);
		global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createDirectTcpipChannel({})[{} => {}] created id={}", this, local, remote, id);
		}
		return channel;
	}

	protected internal virtual ClientUserAuthService UserAuthService => GetService<ClientUserAuthService>(typeof(ClientUserAuthService));

	protected internal override global::SshdSharp.Common.Session.ConnectionService ConnectionService => GetService<global::SshdSharp.Common.Session.ConnectionService>(typeof(global::SshdSharp.Common.Session.ConnectionService));

	public virtual SshdSocketAddress StartLocalPortForwarding(SshdSocketAddress local, SshdSocketAddress remote) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return forwarder.StartLocalPortForwarding(local, remote);
	}

	public virtual void StopLocalPortForwarding(SshdSocketAddress local) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		forwarder.StopLocalPortForwarding(local);
	}

	public virtual SshdSocketAddress StartRemotePortForwarding(SshdSocketAddress remote, SshdSocketAddress local) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return forwarder.StartRemotePortForwarding(remote, local);
	}

	public virtual void StopRemotePortForwarding(SshdSocketAddress remote) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		forwarder.StopRemotePortForwarding(remote);
	}

	public virtual SshdSocketAddress StartDynamicPortForwarding(SshdSocketAddress local) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return forwarder.StartDynamicPortForwarding(local);
	}

	public virtual void StopDynamicPortForwarding(SshdSocketAddress local) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		forwarder.StopDynamicPortForwarding(local);
	}

	protected internal override global::SshdSharp.Common.Forward.Forwarder Forwarder {
		get {
			global::SshdSharp.Common.Session.ConnectionService service = Objects.RequireNonNull<global::SshdSharp.Common.Session.ConnectionService>(ConnectionService, "No connection service");
			return Objects.RequireNonNull<global::SshdSharp.Common.Forward.Forwarder>(service.Forwarder, "No forwarder");
		}
	}

	protected internal override string ResolveAvailableSignaturesProposal(global::SshdSharp.Common.FactoryManager manager) {
		// the client does not have to provide keys for the available signatures
		ValidateUtils.CheckTrue((object)manager == (object)FactoryManager, "Mismatched factory manager instances");
		return NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Signature>>(SignatureFactories);
	}

	public override void StartService(string name, Buffer buffer) {
		global::SshdSharp.Common.Session.SessionDisconnectHandler handler = SessionDisconnectHandler;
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
		global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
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
		global::SshdSharp.Client.Auth.Keyboard.UserInteraction ui = UserInteraction;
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
		ClientKexData = seed;
	}

	protected internal override byte[] ReceiveKexInit(Buffer buffer) {
		byte[] seed = base.ReceiveKexInit(buffer);
		/*
		 * Check if the session has delayed its KEX-INIT until the server's one was received in order to support KEX
		 * extension negotiation (RFC 8308).
		 */
		if (kexState.CompareAndSet(global::SshdSharp.Common.Kex.KexState.UNKNOWN, global::SshdSharp.Common.Kex.KexState.RUN)) {
			if (log.IsDebugEnabled()) {
				log.Debug("receiveKexInit({}) sending client proposal", this);
			}
			kexState.Set(global::SshdSharp.Common.Kex.KexState.INIT);
			SendKexInit();
		}
		return seed;
	}

	protected internal override void ReceiveKexInit(Map<KexProposalOption, string> proposal, byte[] seed) {
		MergeProposals(serverProposal, proposal);
		ServerKexData = seed;
	}

	protected internal override void CheckKeys() {
		global::SshdSharp.Client.Keyverifier.ServerKeyVerifier serverKeyVerifier = Objects.RequireNonNull<global::SshdSharp.Client.Keyverifier.ServerKeyVerifier>(ServerKeyVerifier, "No server key verifier");
		global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
		SocketAddress remoteAddress = networkSession.RemoteAddress;
		PublicKey serverKey = Objects.RequireNonNull<PublicKey>(ServerKey, "No server key to verify");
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
		Service service = currentService.Service;
		if (!(service is AbstractConnectionService) || !GenericUtils.IsEmpty(((AbstractConnectionService)service).Channels)) {
			throw new System.InvalidOperationException("The switch to the none cipher must be done immediately after authentication");
		}
		Map<KexProposalOption, string> serverProposal = ServerKexProposals;
		Map<KexProposalOption, string> clientProposal = ClientKexProposals;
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

	protected internal override Map<KexProposalOption, string> KexProposal {
		get {
			Map<KexProposalOption, string> result = base.KexProposal;
			if (useNoneCipher) {
				result.Put(KexProposalOption.C2SENC, BuiltinCiphers.none.Name);
				result.Put(KexProposalOption.S2CENC, BuiltinCiphers.none.Name);
			}
			return result;
		}
	}

	public abstract AuthFuture Auth();

	public abstract Map<object, object> MetadataMap { get; }

	public abstract Set<ClientSession.ClientSessionEvent> SessionState { get; }

	public abstract Set<ClientSession.ClientSessionEvent> WaitFor(Collection<ClientSession.ClientSessionEvent> a0, long a1);
}
