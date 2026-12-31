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
namespace SshdSharp.Server.Session;

using Sharpen;
using AbstractSession = SshdSharp.Common.Session.Helpers.AbstractSession;
using AbstractUserAuthServiceFactory = SshdSharp.Common.Auth.AbstractUserAuthServiceFactory;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IHostBasedAuthenticator = SshdSharp.Server.Auth.Hostbased.IHostBasedAuthenticator;
using IHostKeyCertificateProvider = SshdSharp.Common.Keyprovider.IHostKeyCertificateProvider;
using IIoService = SshdSharp.Common.Io.IIoService;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IKexFactoryManager = SshdSharp.Common.Kex.IKexFactoryManager;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.IKeyboardInteractiveAuthenticator;
using INamedResource = SshdSharp.Common.INamedResource;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using IPasswordAuthenticator = SshdSharp.Server.Auth.Password.IPasswordAuthenticator;
using IPublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.IPublickeyAuthenticator;
using IServerAuthenticationManager = SshdSharp.Server.IServerAuthenticationManager;
using IServerFactoryManager = SshdSharp.Server.IServerFactoryManager;
using IService = SshdSharp.Common.IService;
using IServiceFactory = SshdSharp.Common.IServiceFactory;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISessionDisconnectHandler = SshdSharp.Common.Session.ISessionDisconnectHandler;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactory = SshdSharp.Common.Signature.ISignatureFactory;
using IUserAuthFactory = SshdSharp.Server.Auth.IUserAuthFactory;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WelcomeBannerPhase = SshdSharp.Server.Auth.WelcomeBannerPhase;

/// <summary>Provides default implementations for <see cref="IServerSession"/> related methods</summary>
public abstract class AbstractServerSession : AbstractSession, IServerSession {
	private IServerProxyAcceptor proxyAcceptor;

	private SocketAddress clientAddress;

	private IPasswordAuthenticator passwordAuthenticator;

	private IPublickeyAuthenticator publickeyAuthenticator;

	private IKeyboardInteractiveAuthenticator interactiveAuthenticator;

	private IHostBasedAuthenticator hostBasedAuthenticator;

	private List<IUserAuthFactory> userAuthFactories;

	private IKeyPairProvider keyPairProvider;

	private IHostKeyCertificateProvider hostKeyCertificateProvider;

	protected internal AbstractServerSession(IServerFactoryManager factoryManager, IIoSession ioSession) : base(true, factoryManager, ioSession) {
	}

	public override IServerFactoryManager FactoryManager => (IServerFactoryManager)base.FactoryManager;

	public virtual IServerProxyAcceptor ServerProxyAcceptor {
		get {
			return ResolveEffectiveProvider<IServerProxyAcceptor>(typeof(IServerProxyAcceptor), proxyAcceptor, FactoryManager.ServerProxyAcceptor);
		}
		set {
			this.proxyAcceptor = value;
		}
	}

	public virtual SocketAddress ClientAddress => ResolvePeerAddress(clientAddress);

	public virtual void SetClientAddress(SocketAddress clientAddress) {
		this.clientAddress = clientAddress;
	}

	public virtual IPasswordAuthenticator PasswordAuthenticator {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IPasswordAuthenticator>(typeof(IPasswordAuthenticator), passwordAuthenticator, manager.PasswordAuthenticator);
		}
		set {
			this.passwordAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual IPublickeyAuthenticator PublickeyAuthenticator {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IPublickeyAuthenticator>(typeof(IPublickeyAuthenticator), publickeyAuthenticator, manager.PublickeyAuthenticator);
		}
		set {
			this.publickeyAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual IKeyboardInteractiveAuthenticator KeyboardInteractiveAuthenticator {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IKeyboardInteractiveAuthenticator>(typeof(IKeyboardInteractiveAuthenticator), interactiveAuthenticator, manager.KeyboardInteractiveAuthenticator);
		}
		set {
			this.interactiveAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual IHostBasedAuthenticator HostBasedAuthenticator {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IHostBasedAuthenticator>(typeof(IHostBasedAuthenticator), hostBasedAuthenticator, manager.HostBasedAuthenticator);
		}
		set {
			this.hostBasedAuthenticator = value;
		}
	}

	public virtual List<IUserAuthFactory> UserAuthFactories {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveFactories<IUserAuthFactory, List<IUserAuthFactory>>(userAuthFactories, manager.UserAuthFactories);
		}
		set {
			this.userAuthFactories = value;
			// OK if null/empty - inherit from parent
		}
	}

	public virtual IKeyPairProvider KeyPairProvider {
		get {
			IKexFactoryManager parent = Delegate;
			return ResolveEffectiveProvider<IKeyPairProvider>(typeof(IKeyPairProvider), keyPairProvider, (parent == null) ? null : ((IServerAuthenticationManager)parent).KeyPairProvider);
		}
		set {
			this.keyPairProvider = value;
		}
	}

	public virtual IHostKeyCertificateProvider HostKeyCertificateProvider {
		get {
			IServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<IHostKeyCertificateProvider>(typeof(IHostKeyCertificateProvider), hostKeyCertificateProvider, manager.HostKeyCertificateProvider);
		}
		set {
			this.hostKeyCertificateProvider = value;
		}
	}

	/// <summary>Sends the server identification + any extra header lines</summary>
	/// <param name="headerLines">
	/// Extra header lines to be prepended to the actual identification string - ignored if
	///                     <c>null</c>/empty
	/// </param>
	/// <returns>
	/// An <see cref="IIoWriteFuture"/> that can be used to be notified of identification data being written
	///                     successfully or failing
	/// </returns>
	/// <exception cref="System.Exception">If failed to send identification</exception>
	protected internal virtual IIoWriteFuture SendServerIdentification(List<string> headerLines) {
		serverVersion = ResolveIdentificationString(CoreModuleProperties.ServerIdentification.Name);
		SignalSendIdentification(serverVersion, headerLines);
		return SendIdentification(serverVersion, headerLines);
	}

	protected internal override void CheckKeys() {
		// nothing
	}

	protected internal override bool HandleServiceRequest(string serviceName, Buffer buffer) {
		bool started = base.HandleServiceRequest(serviceName, buffer);
		if (!started) {
			return false;
		}
		if (AbstractUserAuthServiceFactory.DefaultName.Equals(serviceName)) {
			IService service = currentService.Service;
			if (service is ServerUserAuthService) {
				ServerUserAuthService authService = (ServerUserAuthService)service;
				if (WelcomeBannerPhase.Immediate.Equals(authService.WelcomePhase)) {
					authService.SendWelcomeBanner(this);
				}
			}
		}
		return true;
	}

	public override void StartService(string name, Buffer buffer) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No service name specified");
		IService service = null;
		string factoryName = null;
		if (name != null && !name.Equals(currentService.Name)) {
			IFactoryManager factoryManager = FactoryManager;
			IServiceFactory factory = INamedResource.FindByName<IServiceFactory>(name, new ComparatorLambda<string>((a0_, a1_) => a0_.CompareToOrdinal(a1_)), factoryManager.ServiceFactories);
			if (factory != null) {
				service = factory.Create(this);
				factoryName = factory.Name;
			}
		}
		/*
		 * According to RFC4253:
		 *
		 * If the server rejects the service request, it SHOULD send an appropriate SSH_MSG_DISCONNECT message and MUST
		 * disconnect.
		 */
		if (service == null) {
			try {
				ISessionDisconnectHandler handler = SessionDisconnectHandler;
				if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SshMsgServiceRequest, name, buffer)) {
					if (log.IsDebugEnabled()) {
						log.Debug("startService({}) ignore unknown service={} by handler", this, name);
					}
					return;
				}
			}
			catch (System.IO.IOException e) {
				Warn("startService({})[{}] failed ({}) to invoke disconnect handler: {}", this, name, e.GetType().GetSimpleName(), e.Message, e);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				Warn("startService({})[{}] failed ({}) to invoke disconnect handler: {}", this, name, e.GetType().GetSimpleName(), e.Message, e);
			}
			throw new SshException(SshConstants.Ssh2DisconnectServiceNotAvailable, "Unknown service: " + name);
		}
		currentService.Set(service, factoryName, true);
	}

	public virtual IIoWriteFuture SignalAuthenticationSuccess(string username, string authService, Buffer buffer) {
		global::SshdSharp.Common.Kex.KexState curState = kexState.Get();
		if (!global::SshdSharp.Common.Kex.KexState.Done.Equals(curState)) {
			throw new SshException(SshConstants.Ssh2DisconnectProtocolError, "Authentication success signalled though KEX state=" + curState);
		}
		/*
		 * According to https://tools.ietf.org/html/rfc8308#section-2.4
		 *
		 * If a server sends SSH_MSG_EXT_INFO, it MAY send it at zero, one, or both of the following opportunities:
		 *
		 * ...
		 *
		 * + Immediately preceding the server's SSH_MSG_USERAUTH_SUCCESS
		 */
		IKexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler != null) && extHandler.IsKexExtensionsAvailable(this, IKexExtensionHandler.AvailabilityPhase.Authok)) {
			extHandler.SendKexExtensions(this, IKexExtensionHandler.KexPhase.Authok);
		}
		Buffer response = CreateBuffer(SshConstants.SshMsgUserauthSuccess, Byte.SIZE);
		IIoWriteFuture future;
		IIoSession networkSession = IoSession;
		encodeLock.Lock();
		try {
			Buffer packet = ResolveOutputPacket(response);
			SetUsername(username);
			// must be AFTER the USERAUTH-SUCCESS packet created in case delayed compression is used
			SetAuthenticated();
			StartService(authService, buffer);
			// Now we can inform the peer that authentication is successful
			future = networkSession.WriteBuffer(packet);
		}
		finally {
			encodeLock.Unlock();
		}
		ResetIdleTimeout();
		log.Info("Session {}@{} authenticated", username, networkSession.RemoteAddress);
		return future;
	}

	protected internal override void HandleServiceAccept(string serviceName, Buffer buffer) {
		base.HandleServiceAccept(serviceName, buffer);
		try {
			ISessionDisconnectHandler handler = SessionDisconnectHandler;
			if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SshMsgServiceAccept, serviceName, buffer)) {
				if (log.IsDebugEnabled()) {
					log.Debug("handleServiceAccept({}) ignore unknown service={} by handler", this, serviceName);
				}
				return;
			}
		}
		catch (System.IO.IOException e) {
			Warn("handleServiceAccept({}) failed ({}) to invoke disconnect handler of unknown service={}: {}", this, e.GetType().GetSimpleName(), serviceName, e.Message, e);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleServiceAccept({}) failed ({}) to invoke disconnect handler of unknown service={}: {}", this, e.GetType().GetSimpleName(), serviceName, e.Message, e);
		}
		// TODO: can services be initiated by the server-side ?
		Disconnect(SshConstants.Ssh2DisconnectServiceNotAvailable, "Unsupported packet: SSH_MSG_SERVICE_ACCEPT for " + serviceName);
	}

	protected internal override byte[] SendKexInit(Map<KexProposalOption, string> proposal) {
		MergeProposals(serverProposal, proposal);
		return base.SendKexInit(proposal);
	}

	protected internal override void SetKexSeed(params byte[] seed) {
		ServerKexData = seed;
	}

	public virtual string CurrentServiceName {
		get {
			if (currentService == null) {
				return null;
			}
			return currentService.Name;
		}
	}

	protected internal override string ResolveAvailableSignaturesProposal(IFactoryManager proposedManager) {
		/*
		 * Make sure we can provide key(s) for the available signatures
		 */
		ValidateUtils.CheckTrue((object)proposedManager == (object)FactoryManager, "Mismatched signatures proposed factory manager");
		IKeyPairProvider kpp = KeyPairProvider;
		Collection<string> provided = null;
		try {
			if (kpp != null) {
				provided = GenericUtils.Stream<string>(kpp.GetKeyTypes(this)).Collect<Set<string>, object>(Collectors.ToSet<string>());
				IHostKeyCertificateProvider hostKeyCertificateProvider = HostKeyCertificateProvider;
				if (hostKeyCertificateProvider != null) {
					Iterable<IOpenSshCertificate> certificates = hostKeyCertificateProvider.LoadCertificates(this);
					foreach (IOpenSshCertificate certificate in certificates) {
						// Actually the HostKeyCertificateProvider is supposed to check for
						// SSH_CERT_TYPE_HOST. We check again because a server may be configured to use
						// a third-party implementation.
						if (IOpenSshCertificate.Type.Host.Equals(certificate.GetType())) {
							// Add the certificate alg only if the corresponding keyPair type is available
							string rawKeyType = certificate.RawKeyType;
							if (provided.Contains(rawKeyType)) {
								provided.Add(certificate.KeyType);
							}
							else {
								log.Info("resolveAvailableSignaturesProposal({}) No private key of type={} available in provided certificate", this, rawKeyType);
							}
						}
						else {
							log.Error("resolveAvailableSignaturesProposal({}) certificate {} is not a host certificate", this, KeyUtils.GetFingerPrint(certificate));
						}
					}
				}
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("resolveAvailableSignaturesProposal({}) failed ({}) to get key types: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		Collection<string> available = INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<ISignature>>(SignatureFactories);
		if ((provided == null) || GenericUtils.IsEmpty(available)) {
			return ResolveEmptySignaturesProposal(available, provided);
		}
		Collection<string> supported = ISignatureFactory.ResolveSignatureFactoryNamesProposal(provided, available);
		if (GenericUtils.IsEmpty(supported)) {
			return ResolveEmptySignaturesProposal(available, provided);
		}
		else {
			return GenericUtils.Join<string>(supported, ',');
		}
	}

	/// <summary>
	/// Called by <see cref="AbstractServerSession.ResolveAvailableSignaturesProposal"/> if none of the provided keys is supported -
	/// last chance for the derived implementation to do something
	/// </summary>
	/// <param name="supported">The supported key types - may be <c>null</c>/empty</param>
	/// <param name="provided">The available signature types - may be <c>null</c>/empty</param>
	/// <returns>The resolved proposal - <c>null</c> by default</returns>
	protected internal virtual string ResolveEmptySignaturesProposal(Iterable<string> supported, Iterable<string> provided) {
		if (log.IsDebugEnabled()) {
			log.Debug("resolveEmptySignaturesProposal({})[{}] none of the keys appears in supported list: {}", this, provided, supported);
		}
		return null;
	}

	protected internal override bool ReadIdentification(Buffer buffer) {
		IServerProxyAcceptor acceptor = ServerProxyAcceptor;
		int rpos = buffer.Rpos();
		bool debugEnabled = log.IsDebugEnabled();
		if (acceptor != null) {
			try {
				bool completed = acceptor.AcceptServerProxyMetadata(this, buffer);
				if (!completed) {
					buffer.Rpos(rpos);
					// restore original buffer position
					return false;
					// more data required
				}
			}
			catch (System.Exception t) {
				Warn("readIdentification({}) failed ({}) to accept proxy metadata: {}", this, t.GetType().GetSimpleName(), t.Message, t);
				if (t is System.IO.IOException) {
					throw (System.IO.IOException)t;
				}
				else {
					throw new SshException(t);
				}
			}
		}
		List<string> ident = DoReadIdentification(buffer, true);
		int numLines = GenericUtils.Size(ident);
		clientVersion = (numLines <= 0) ? null : ident.Remove(numLines - 1);
		if (GenericUtils.IsEmpty(Strings.Chars(clientVersion))) {
			buffer.Rpos(rpos);
			// restore original buffer position
			return false;
			// more data required
		}
		if (debugEnabled) {
			log.Debug("readIdentification({}) client version string: {}", this, clientVersion);
		}
		System.IO.IOException err;
		if (ISessionContext.IsValidVersionPrefix(clientVersion)) {
			/*
			 * NOTE: because of the way that "doReadIdentification" works we are assured that there are no extra lines
			 * beyond the version one, but we check this nevertheless
			 */
			err = (numLines > 1) ? new SshException(SshConstants.Ssh2DisconnectProtocolError, "Unexpected extra " + (numLines - 1) + " lines from client=" + clientVersion) : null;
		}
		else {
			err = new SshException(SshConstants.Ssh2DisconnectProtocolVersionNotSupported, "Unsupported protocol version: " + clientVersion);
		}
		if (err != null) {
			IIoSession networkSession = IoSession;
			networkSession.WriteBuffer(new ByteArrayBuffer((err.Message + "\n").GetBytes(StandardCharsets.UTF_8))).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((future) => Close(true)));
			throw err;
		}
		SignalPeerIdentificationReceived(clientVersion, ident);
		kexState.Set(global::SshdSharp.Common.Kex.KexState.INIT);
		SendKexInit();
		return true;
	}

	protected internal override void ReceiveKexInit(Map<KexProposalOption, string> proposal, byte[] seed) {
		MergeProposals(clientProposal, proposal);
		ClientKexData = seed;
	}

	public virtual KeyPair HostKey {
		get {
			string proposedKey = GetNegotiatedKexParameter(KexProposalOption.Serverkeys);
			string keyType = KeyUtils.GetCanonicalKeyType(proposedKey);
			if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
				return null;
				// OK if not negotiated yet
			}
			IKeyPairProvider provider = Objects.RequireNonNull<IKeyPairProvider>(KeyPairProvider, "No host keys provider");
			try {
				IHostKeyCertificateProvider hostKeyCertificateProvider = HostKeyCertificateProvider;
				if (hostKeyCertificateProvider != null) {
					IOpenSshCertificate publicKey = hostKeyCertificateProvider.LoadCertificate(this, keyType);
					if (publicKey != null) {
						string rawKeyType = publicKey.RawKeyType;
						if (log.IsDebugEnabled()) {
							log.Debug("getHostKey({}) using certified key {}/{} with ID={}", this, keyType, rawKeyType, publicKey.Id);
						}
						KeyPair keyPair = provider.LoadKey(this, rawKeyType);
						ValidateUtils.CheckNotNull<KeyPair>(keyPair, "No certified private key of type=%s available", rawKeyType);
						return new KeyPair(publicKey, keyPair.GetPrivate());
					}
				}
				return provider.LoadKey(this, keyType);
			}
			catch (System.IO.IOException e) {
				Warn("getHostKey({}) failed ({}) to load key of type={}[{}]: {}", this, e.GetType().GetSimpleName(), proposedKey, keyType, e.Message, e);
				throw new RuntimeSshException(e);
			}
			catch (GeneralSecurityException e) {
				Warn("getHostKey({}) failed ({}) to load key of type={}[{}]: {}", this, e.GetType().GetSimpleName(), proposedKey, keyType, e.Message, e);
				throw new RuntimeSshException(e);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("getHostKey({}) failed ({}) to load key of type={}[{}]: {}", this, e.GetType().GetSimpleName(), proposedKey, keyType, e.Message, e);
				throw new RuntimeSshException(e);
			}
		}
	}

	public virtual int GetActiveSessionCountForUser(string userName) {
		if (GenericUtils.IsEmpty(Strings.Chars(userName))) {
			return 0;
		}
		IIoSession networkSession = IoSession;
		IIoService service = networkSession.Service;
		Map<long?, IIoSession> sessionsMap = service.ManagedSessions;
		if (MapEntryUtils.IsEmpty(sessionsMap)) {
			return 0;
		}
		int totalCount = 0;
		foreach (IIoSession @is in sessionsMap.Values()) {
			IServerSession session = (IServerSession)AbstractSession.GetSession(@is, true);
			if (session == null) {
				continue;
			}
			string sessionUser = session.Username;
			if ((!GenericUtils.IsEmpty(Strings.Chars(sessionUser))) && Objects.Equals(sessionUser, userName)) {
				totalCount++;
			}
		}
		return totalCount;
	}

	/// <summary>The underlying <see cref="IIoSession"/> id.</summary>
	/// <value>The underlying <see cref="IIoSession"/> id.</value>
	public virtual long Id {
		get {
			IIoSession networkSession = IoSession;
			return networkSession.Id;
		}
	}

	protected internal override IConnectionService ConnectionService => (this.currentService is IConnectionService) ? (IConnectionService)this.currentService : null;
}
