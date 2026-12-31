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
using IoService = SshdSharp.Common.Io.IoService;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexFactoryManager = SshdSharp.Common.Kex.KexFactoryManager;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerAuthenticationManager = SshdSharp.Server.ServerAuthenticationManager;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using Service = SshdSharp.Common.Service;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactory = SshdSharp.Common.Signature.SignatureFactory;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WelcomeBannerPhase = SshdSharp.Server.Auth.WelcomeBannerPhase;

/// <summary>Provides default implementations for <see cref="ServerSession"/> related methods</summary>
public abstract class AbstractServerSession : AbstractSession, ServerSession {
	private global::SshdSharp.Server.Session.ServerProxyAcceptor proxyAcceptor;

	private SocketAddress clientAddress;

	private global::SshdSharp.Server.Auth.Password.PasswordAuthenticator passwordAuthenticator;

	private global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator publickeyAuthenticator;

	private global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator interactiveAuthenticator;

	private global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator hostBasedAuthenticator;

	private List<UserAuthFactory> userAuthFactories;

	private global::SshdSharp.Common.Keyprovider.KeyPairProvider keyPairProvider;

	private global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider hostKeyCertificateProvider;

	protected internal AbstractServerSession(ServerFactoryManager factoryManager, global::SshdSharp.Common.Io.IoSession ioSession) : base(true, factoryManager, ioSession) {
	}

	public override ServerFactoryManager FactoryManager => (ServerFactoryManager)base.FactoryManager;

	public virtual global::SshdSharp.Server.Session.ServerProxyAcceptor ServerProxyAcceptor {
		get {
			return ResolveEffectiveProvider<global::SshdSharp.Server.Session.ServerProxyAcceptor>(typeof(global::SshdSharp.Server.Session.ServerProxyAcceptor), proxyAcceptor, FactoryManager.ServerProxyAcceptor);
		}
		set {
			this.proxyAcceptor = value;
		}
	}

	public virtual SocketAddress ClientAddress => ResolvePeerAddress(clientAddress);

	public virtual void SetClientAddress(SocketAddress clientAddress) {
		this.clientAddress = clientAddress;
	}

	public virtual global::SshdSharp.Server.Auth.Password.PasswordAuthenticator PasswordAuthenticator {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Server.Auth.Password.PasswordAuthenticator>(typeof(global::SshdSharp.Server.Auth.Password.PasswordAuthenticator), passwordAuthenticator, manager.PasswordAuthenticator);
		}
		set {
			this.passwordAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator PublickeyAuthenticator {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator>(typeof(global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator), publickeyAuthenticator, manager.PublickeyAuthenticator);
		}
		set {
			this.publickeyAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator KeyboardInteractiveAuthenticator {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator>(typeof(global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator), interactiveAuthenticator, manager.KeyboardInteractiveAuthenticator);
		}
		set {
			this.interactiveAuthenticator = value;
			// OK if null - inherit from parent
		}
	}

	public virtual global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator HostBasedAuthenticator {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator>(typeof(global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator), hostBasedAuthenticator, manager.HostBasedAuthenticator);
		}
		set {
			this.hostBasedAuthenticator = value;
		}
	}

	public virtual List<UserAuthFactory> UserAuthFactories {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveFactories<UserAuthFactory, List<UserAuthFactory>>(userAuthFactories, manager.UserAuthFactories);
		}
		set {
			this.userAuthFactories = value;
			// OK if null/empty - inherit from parent
		}
	}

	public virtual global::SshdSharp.Common.Keyprovider.KeyPairProvider KeyPairProvider {
		get {
			KexFactoryManager parent = Delegate;
			return ResolveEffectiveProvider<global::SshdSharp.Common.Keyprovider.KeyPairProvider>(typeof(global::SshdSharp.Common.Keyprovider.KeyPairProvider), keyPairProvider, (parent == null) ? null : ((ServerAuthenticationManager)parent).KeyPairProvider);
		}
		set {
			this.keyPairProvider = value;
		}
	}

	public virtual global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider HostKeyCertificateProvider {
		get {
			ServerFactoryManager manager = FactoryManager;
			return ResolveEffectiveProvider<global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider>(typeof(global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider), hostKeyCertificateProvider, manager.HostKeyCertificateProvider);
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
	/// An <see cref="IoWriteFuture"/> that can be used to be notified of identification data being written
	///                     successfully or failing
	/// </returns>
	/// <exception cref="System.Exception">If failed to send identification</exception>
	protected internal virtual IoWriteFuture SendServerIdentification(List<string> headerLines) {
		serverVersion = ResolveIdentificationString(CoreModuleProperties.SERVER_IDENTIFICATION.Name);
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
		if (AbstractUserAuthServiceFactory.DEFAULT_NAME.Equals(serviceName)) {
			Service service = currentService.Service;
			if (service is ServerUserAuthService) {
				ServerUserAuthService authService = (ServerUserAuthService)service;
				if (WelcomeBannerPhase.IMMEDIATE.Equals(authService.WelcomePhase)) {
					authService.SendWelcomeBanner(this);
				}
			}
		}
		return true;
	}

	public override void StartService(string name, Buffer buffer) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No service name specified");
		Service service = null;
		string factoryName = null;
		if (name != null && !name.Equals(currentService.Name)) {
			global::SshdSharp.Common.FactoryManager factoryManager = FactoryManager;
			ServiceFactory factory = NamedResource.FindByName<ServiceFactory>(name, new ComparatorLambda<string>((a0_, a1_) => a0_.CompareToOrdinal(a1_)), factoryManager.ServiceFactories);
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
				global::SshdSharp.Common.Session.SessionDisconnectHandler handler = SessionDisconnectHandler;
				if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SSH_MSG_SERVICE_REQUEST, name, buffer)) {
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
			throw new SshException(SshConstants.SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE, "Unknown service: " + name);
		}
		currentService.Set(service, factoryName, true);
	}

	public virtual IoWriteFuture SignalAuthenticationSuccess(string username, string authService, Buffer buffer) {
		global::SshdSharp.Common.Kex.KexState curState = kexState.Get();
		if (!global::SshdSharp.Common.Kex.KexState.DONE.Equals(curState)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Authentication success signalled though KEX state=" + curState);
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
		global::SshdSharp.Common.Kex.Extension.KexExtensionHandler extHandler = KexExtensionHandler;
		if ((extHandler != null) && extHandler.IsKexExtensionsAvailable(this, global::SshdSharp.Common.Kex.Extension.KexExtensionHandler.AvailabilityPhase.AUTHOK)) {
			extHandler.SendKexExtensions(this, global::SshdSharp.Common.Kex.Extension.KexExtensionHandler.KexPhase.AUTHOK);
		}
		Buffer response = CreateBuffer(SshConstants.SSH_MSG_USERAUTH_SUCCESS, Byte.SIZE);
		IoWriteFuture future;
		global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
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
			global::SshdSharp.Common.Session.SessionDisconnectHandler handler = SessionDisconnectHandler;
			if ((handler != null) && handler.HandleUnsupportedServiceDisconnectReason(this, (sbyte)SshConstants.SSH_MSG_SERVICE_ACCEPT, serviceName, buffer)) {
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
		Disconnect(SshConstants.SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE, "Unsupported packet: SSH_MSG_SERVICE_ACCEPT for " + serviceName);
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

	protected internal override string ResolveAvailableSignaturesProposal(global::SshdSharp.Common.FactoryManager proposedManager) {
		/*
		 * Make sure we can provide key(s) for the available signatures
		 */
		ValidateUtils.CheckTrue((object)proposedManager == (object)FactoryManager, "Mismatched signatures proposed factory manager");
		global::SshdSharp.Common.Keyprovider.KeyPairProvider kpp = KeyPairProvider;
		Collection<string> provided = null;
		try {
			if (kpp != null) {
				provided = GenericUtils.Stream<string>(kpp.GetKeyTypes(this)).Collect<Set<string>, object>(Collectors.ToSet<string>());
				global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider hostKeyCertificateProvider = HostKeyCertificateProvider;
				if (hostKeyCertificateProvider != null) {
					Iterable<OpenSshCertificate> certificates = hostKeyCertificateProvider.LoadCertificates(this);
					foreach (OpenSshCertificate certificate in certificates) {
						// Actually the HostKeyCertificateProvider is supposed to check for
						// SSH_CERT_TYPE_HOST. We check again because a server may be configured to use
						// a third-party implementation.
						if (OpenSshCertificate.Type.HOST.Equals(certificate.GetType())) {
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
		Collection<string> available = NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Signature>>(SignatureFactories);
		if ((provided == null) || GenericUtils.IsEmpty(available)) {
			return ResolveEmptySignaturesProposal(available, provided);
		}
		Collection<string> supported = SignatureFactory.ResolveSignatureFactoryNamesProposal(provided, available);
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
		global::SshdSharp.Server.Session.ServerProxyAcceptor acceptor = ServerProxyAcceptor;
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
		if (SessionContext.IsValidVersionPrefix(clientVersion)) {
			/*
			 * NOTE: because of the way that "doReadIdentification" works we are assured that there are no extra lines
			 * beyond the version one, but we check this nevertheless
			 */
			err = (numLines > 1) ? new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Unexpected extra " + (numLines - 1) + " lines from client=" + clientVersion) : null;
		}
		else {
			err = new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_VERSION_NOT_SUPPORTED, "Unsupported protocol version: " + clientVersion);
		}
		if (err != null) {
			global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
			networkSession.WriteBuffer(new ByteArrayBuffer((err.Message + "\n").GetBytes(StandardCharsets.UTF_8))).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((future) => Close(true)));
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
			string proposedKey = GetNegotiatedKexParameter(KexProposalOption.SERVERKEYS);
			string keyType = KeyUtils.GetCanonicalKeyType(proposedKey);
			if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
				return null;
				// OK if not negotiated yet
			}
			global::SshdSharp.Common.Keyprovider.KeyPairProvider provider = Objects.RequireNonNull<global::SshdSharp.Common.Keyprovider.KeyPairProvider>(KeyPairProvider, "No host keys provider");
			try {
				global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider hostKeyCertificateProvider = HostKeyCertificateProvider;
				if (hostKeyCertificateProvider != null) {
					OpenSshCertificate publicKey = hostKeyCertificateProvider.LoadCertificate(this, keyType);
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
		global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
		IoService service = networkSession.Service;
		Map<long?, global::SshdSharp.Common.Io.IoSession> sessionsMap = service.ManagedSessions;
		if (MapEntryUtils.IsEmpty(sessionsMap)) {
			return 0;
		}
		int totalCount = 0;
		foreach (global::SshdSharp.Common.Io.IoSession @is in sessionsMap.Values()) {
			ServerSession session = (ServerSession)AbstractSession.GetSession(@is, true);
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

	/// <summary>The underlying <see cref="global::SshdSharp.Common.Io.IoSession"/> id.</summary>
	/// <value>The underlying <see cref="global::SshdSharp.Common.Io.IoSession"/> id.</value>
	public virtual long Id {
		get {
			global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
			return networkSession.Id;
		}
	}

	protected internal override global::SshdSharp.Common.Session.ConnectionService ConnectionService => (this.currentService is global::SshdSharp.Common.Session.ConnectionService) ? (global::SshdSharp.Common.Session.ConnectionService)this.currentService : null;
}
