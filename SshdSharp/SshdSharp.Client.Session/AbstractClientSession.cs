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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using ChannelDirectTcpip = SshdSharp.Client.Channel.ChannelDirectTcpip;
using ChannelExec = SshdSharp.Client.Channel.ChannelExec;
using ChannelShell = SshdSharp.Client.Channel.ChannelShell;
using ChannelSubsystem = SshdSharp.Client.Channel.ChannelSubsystem;
using CipherNone = SshdSharp.Common.Cipher.CipherNone;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IAuthFuture = SshdSharp.Client.Future.IAuthFuture;
using IAuthenticationIdentitiesProvider = SshdSharp.Client.Auth.IAuthenticationIdentitiesProvider;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IClientChannel = SshdSharp.Client.Channel.IClientChannel;
using IClientFactoryManager = SshdSharp.Client.IClientFactoryManager;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IForwarder = SshdSharp.Common.Forward.IForwarder;
using IHostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.IHostBasedAuthenticationReporter;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IKeyExchangeFuture = SshdSharp.Common.Future.IKeyExchangeFuture;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using IPasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.IPasswordAuthenticationReporter;
using IPasswordIdentityProvider = SshdSharp.Client.Auth.Password.IPasswordIdentityProvider;
using IPtyChannelConfigurationHolder = SshdSharp.Common.Channel.IPtyChannelConfigurationHolder;
using IPublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.IPublicKeyAuthenticationReporter;
using IServerKeyVerifier = SshdSharp.Client.Keyverifier.IServerKeyVerifier;
using IService = SshdSharp.Common.IService;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISessionDisconnectHandler = SshdSharp.Common.Session.ISessionDisconnectHandler;
using ISignature = SshdSharp.Common.Signature.ISignature;
using IUserAuthFactory = SshdSharp.Client.Auth.IUserAuthFactory;
using IUserInteraction = SshdSharp.Client.Auth.Keyboard.IUserInteraction;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides default implementations of <see cref="IClientSession"/> related methods</summary>
public abstract class AbstractClientSession : AbstractSession, IClientSession {
	protected internal readonly bool sendImmediateClientIdentification;

	protected internal readonly bool sendImmediateKexInit;

	private readonly List<object> identities = new CopyOnWriteArrayList<object>();

	private readonly IAuthenticationIdentitiesProvider identitiesProvider;

	private readonly IAttributeRepository connectionContext;

	private PublicKey serverKey;

	private IServerKeyVerifier serverKeyVerifier;

	private IUserInteraction userInteraction;

	private IPasswordIdentityProvider passwordIdentityProvider;

	private IPasswordAuthenticationReporter passwordAuthenticationReporter;

	private IKeyIdentityProvider keyIdentityProvider;

	private IPublicKeyAuthenticationReporter publicKeyAuthenticationReporter;

	private IHostBasedAuthenticationReporter hostBasedAuthenticationReporter;

	private List<IUserAuthFactory> userAuthFactories;

	private SocketAddress connectAddress;

	private IClientProxyConnector proxyConnector;

	private volatile bool useNoneCipher;

	protected internal AbstractClientSession(IClientFactoryManager factoryManager, IIoSession ioSession) : base(false, factoryManager, ioSession) {
		sendImmediateClientIdentification = CoreModuleProperties.SendImmediateIdentification.GetRequired(this).Value;
		sendImmediateKexInit = CoreModuleProperties.SendImmediateKexinit.GetRequired(this).Value;
		identitiesProvider = IAuthenticationIdentitiesProvider.WrapIdentities(identities);
		connectionContext = (IAttributeRepository)ioSession.GetAttribute(typeof(IAttributeRepository));
	}

	public virtual IAttributeRepository ConnectionContext => connectionContext;

	public override IClientFactoryManager FactoryManager => (IClientFactoryManager)base.FactoryManager;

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

	public virtual IServerKeyVerifier ServerKeyVerifier {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IServerKeyVerifier>(typeof(IServerKeyVerifier), serverKeyVerifier, manager.ServerKeyVerifier);
		}
		set {
			this.serverKeyVerifier = value;
			// OK if null - inherit from parent
		}
	}

	public virtual IUserInteraction UserInteraction {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IUserInteraction>(typeof(IUserInteraction), userInteraction, manager.UserInteraction);
		}
		set {
			this.userInteraction = value;
			// OK if null - inherit from parent
		}
	}

	public virtual IPasswordAuthenticationReporter PasswordAuthenticationReporter {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IPasswordAuthenticationReporter>(typeof(IPasswordAuthenticationReporter), passwordAuthenticationReporter, manager.PasswordAuthenticationReporter);
		}
		set {
			this.passwordAuthenticationReporter = value;
		}
	}

	public virtual List<IUserAuthFactory> UserAuthFactories {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveFactories<IUserAuthFactory, List<IUserAuthFactory>>(userAuthFactories, manager.UserAuthFactories);
		}
		set {
			this.userAuthFactories = value;
			// OK if null/empty - inherit from parent
		}
	}

	public virtual IAuthenticationIdentitiesProvider RegisteredIdentities => identitiesProvider;

	public virtual IPasswordIdentityProvider PasswordIdentityProvider {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IPasswordIdentityProvider>(typeof(IPasswordIdentityProvider), passwordIdentityProvider, manager.PasswordIdentityProvider);
		}
		set {
			passwordIdentityProvider = value;
		}
	}

	public virtual IKeyIdentityProvider KeyIdentityProvider {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IKeyIdentityProvider>(typeof(IKeyIdentityProvider), keyIdentityProvider, manager.KeyIdentityProvider);
		}
		set {
			this.keyIdentityProvider = value;
		}
	}

	public virtual IPublicKeyAuthenticationReporter PublicKeyAuthenticationReporter {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IPublicKeyAuthenticationReporter>(typeof(IPublicKeyAuthenticationReporter), publicKeyAuthenticationReporter, manager.PublicKeyAuthenticationReporter);
		}
		set {
			this.publicKeyAuthenticationReporter = value;
		}
	}

	public virtual IHostBasedAuthenticationReporter HostBasedAuthenticationReporter {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IHostBasedAuthenticationReporter>(typeof(IHostBasedAuthenticationReporter), hostBasedAuthenticationReporter, manager.HostBasedAuthenticationReporter);
		}
		set {
			this.hostBasedAuthenticationReporter = value;
		}
	}

	public virtual IClientProxyConnector ClientProxyConnector {
		get {
			IClientFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IClientProxyConnector>(typeof(IClientProxyConnector), proxyConnector, manager.ClientProxyConnector);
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
			PublicKey key = kp.GetPublic();
			log.Debug("addPublicKeyIdentity({}) {}-{}", this, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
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

	protected internal virtual void InitializeKeyExchangePhase() {
		IKexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler == null) || (!extHandler.IsKexExtensionsAvailable(this, IKexExtensionHandler.AvailabilityPhase.Prekex))) {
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
		IClientProxyConnector proxyConnector = ClientProxyConnector;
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

	protected internal virtual IIoWriteFuture SendClientIdentification() {
		clientVersion = ResolveIdentificationString(CoreModuleProperties.ClientIdentification.Name);
		// Note: we intentionally use an unmodifiable list in order to enforce the fact that client cannot send header lines
		SignalSendIdentification(clientVersion, Collections.EmptyList<string>());
		return SendIdentification(clientVersion, Collections.EmptyList<string>());
	}

	public virtual IClientChannel CreateChannel(string type) {
		return CreateChannel(type, null);
	}

	public virtual IClientChannel CreateChannel(string type, string subType) {
		if (IChannel.ChannelShell.Equals(type)) {
			return ((IClientSession)this).CreateShellChannel();
		}
		else if (IChannel.ChannelExec.Equals(type)) {
			return ((IClientSession)this).CreateExecChannel(subType);
		}
		else if (IChannel.ChannelSubsystem.Equals(type)) {
			return CreateSubsystemChannel(subType);
		}
		else {
			throw new System.ArgumentException("Unsupported channel type requested: " + type);
		}
	}

	public virtual ChannelExec CreateExecChannel(string command, Charset charset, IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		ChannelExec channel = new ChannelExec(command, charset, ptyConfig, env);
		IConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, command, id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelExec CreateExecChannel(byte[] command, IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		ChannelExec channel = new ChannelExec(command, ptyConfig, env);
		IConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createExecChannel({})[{}] created id={} - PTY={}", this, Strings.New(command, StandardCharsets.UTF_8), id, ptyConfig);
		}
		return channel;
	}

	public virtual ChannelSubsystem CreateSubsystemChannel(string subsystem) {
		ChannelSubsystem channel = new ChannelSubsystem(subsystem);
		IConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createSubsystemChannel({})[{}] created id={}", this, subsystem, id);
		}
		return channel;
	}

	public virtual ChannelDirectTcpip CreateDirectTcpipChannel(SshdSocketAddress local, SshdSocketAddress remote) {
		ChannelDirectTcpip channel = new ChannelDirectTcpip(local, remote);
		IConnectionService service = ConnectionService;
		long id = service.RegisterChannel(channel);
		if (log.IsDebugEnabled()) {
			log.Debug("createDirectTcpipChannel({})[{} => {}] created id={}", this, local, remote, id);
		}
		return channel;
	}

	protected internal virtual ClientUserAuthService UserAuthService => GetService<ClientUserAuthService>(typeof(ClientUserAuthService));

	protected internal override IConnectionService ConnectionService => GetService<IConnectionService>(typeof(IConnectionService));

	public virtual SshdSocketAddress StartLocalPortForwarding(SshdSocketAddress local, SshdSocketAddress remote) {
		IForwarder forwarder = Forwarder;
		return forwarder.StartLocalPortForwarding(local, remote);
	}

	public virtual void StopLocalPortForwarding(SshdSocketAddress local) {
		IForwarder forwarder = Forwarder;
		forwarder.StopLocalPortForwarding(local);
	}

	public virtual SshdSocketAddress StartRemotePortForwarding(SshdSocketAddress remote, SshdSocketAddress local) {
		IForwarder forwarder = Forwarder;
		return forwarder.StartRemotePortForwarding(remote, local);
	}

	public virtual void StopRemotePortForwarding(SshdSocketAddress remote) {
		IForwarder forwarder = Forwarder;
		forwarder.StopRemotePortForwarding(remote);
	}

	public virtual SshdSocketAddress StartDynamicPortForwarding(SshdSocketAddress local) {
		IForwarder forwarder = Forwarder;
		return forwarder.StartDynamicPortForwarding(local);
	}

	public virtual void StopDynamicPortForwarding(SshdSocketAddress local) {
		IForwarder forwarder = Forwarder;
		forwarder.StopDynamicPortForwarding(local);
	}

	protected internal override IForwarder Forwarder {
		get {
			IConnectionService service = Objects.RequireNonNull<IConnectionService>(ConnectionService, "No connection service");
			return Objects.RequireNonNull<IForwarder>(service.Forwarder, "No forwarder");
		}
	}

	protected internal override string ResolveAvailableSignaturesProposal(IFactoryManager manager) {
		// the client does not have to provide keys for the available signatures
		ValidateUtils.CheckTrue((object)manager == (object)FactoryManager, "Mismatched factory manager instances");
		return INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<ISignature>>(SignatureFactories);
	}

	public override void StartService(string name, Buffer buffer) {
		ISessionDisconnectHandler handler = SessionDisconnectHandler;
		if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SshMsgServiceRequest, name, buffer)) {
			if (log.IsDebugEnabled()) {
				log.Debug("startService({}) ignore unknown service={} by handler", this, name);
			}
			return;
		}
		throw new System.InvalidOperationException("Starting services is not supported on the client side: " + name);
	}

	public virtual ChannelShell CreateShellChannel(IPtyChannelConfigurationHolder ptyConfig, Map<string, object> env) {
		if ((inCipher is CipherNone) || (outCipher is CipherNone)) {
			throw new System.InvalidOperationException("Interactive channels are not supported with none cipher");
		}
		ChannelShell channel = new ChannelShell(ptyConfig, env);
		IConnectionService service = ConnectionService;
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
		if (!ISessionContext.IsValidVersionPrefix(serverVersion)) {
			throw new SshException(SshConstants.Ssh2DisconnectProtocolVersionNotSupported, "Unsupported protocol version: " + serverVersion);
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
		IUserInteraction ui = UserInteraction;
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
		if (kexState.CompareAndSet(global::SshdSharp.Common.Kex.KexState.Unknown, global::SshdSharp.Common.Kex.KexState.Run)) {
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
		IServerKeyVerifier serverKeyVerifier = Objects.RequireNonNull<IServerKeyVerifier>(ServerKeyVerifier, "No server key verifier");
		IIoSession networkSession = IoSession;
		SocketAddress remoteAddress = networkSession.RemoteAddress;
		PublicKey serverKey = Objects.RequireNonNull<PublicKey>(ServerKey, "No server key to verify");
		SshdSocketAddress targetServerAddress = GetAttribute<SshdSocketAddress>(IClientSessionCreator.TargetServer);
		if (targetServerAddress != null) {
			remoteAddress = targetServerAddress.ToInetSocketAddress();
		}
		bool verified = serverKeyVerifier.VerifyServerKey(this, remoteAddress, serverKey);
		if (log.IsDebugEnabled()) {
			log.Debug("checkKeys({}) key={}-{}, verified={}", this, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey), verified);
		}
		if (!verified) {
			throw new SshException(SshConstants.Ssh2DisconnectHostKeyNotVerifiable, "Server key did not validate");
		}
	}

	public virtual IKeyExchangeFuture SwitchToNoneCipher() {
		IService service = currentService.Service;
		if (!(service is AbstractConnectionService) || !GenericUtils.IsEmpty(((AbstractConnectionService)service).Channels)) {
			throw new System.InvalidOperationException("The switch to the none cipher must be done immediately after authentication");
		}
		Map<KexProposalOption, string> serverProposal = ServerKexProposals;
		Map<KexProposalOption, string> clientProposal = ClientKexProposals;
		// Figure out whether both do support the none cipher in both directions
		bool c2sEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(serverProposal.Get(KexProposalOption.C2senc));
		bool s2cEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(serverProposal.Get(KexProposalOption.S2cenc));
		if (!c2sEncNone || !s2cEncNone) {
			throw new SshException("Server does not support none cipher");
		}
		c2sEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(clientProposal.Get(KexProposalOption.C2senc));
		s2cEncNone = BuiltinCiphers.Constants.IsNoneCipherIncluded(clientProposal.Get(KexProposalOption.S2cenc));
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
				result.Put(KexProposalOption.C2senc, BuiltinCiphers.none.Name);
				result.Put(KexProposalOption.S2cenc, BuiltinCiphers.none.Name);
			}
			return result;
		}
	}

	public abstract IAuthFuture Auth();

	public abstract Map<object, object> MetadataMap { get; }

	public abstract Set<IClientSession.ClientSessionEvent> SessionState { get; }

	public abstract Set<IClientSession.ClientSessionEvent> WaitFor(Collection<IClientSession.ClientSessionEvent> a0, long a1);
}
