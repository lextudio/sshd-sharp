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
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostBasedAuthenticator = SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator;
using HostKeyCertificateProvider = SshdSharp.Common.Keyprovider.HostKeyCertificateProvider;
using IoService = SshdSharp.Common.Io.IoService;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexExtensionHandler = SshdSharp.Common.Kex.Extension.KexExtensionHandler;
using KexFactoryManager = SshdSharp.Common.Kex.KexFactoryManager;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KexState = SshdSharp.Common.Kex.KexState;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using KeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using PasswordAuthenticator = SshdSharp.Server.Auth.Password.PasswordAuthenticator;
using PublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerAuthenticationManager = SshdSharp.Server.ServerAuthenticationManager;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using Service = SshdSharp.Common.Service;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SessionDisconnectHandler = SshdSharp.Common.Session.SessionDisconnectHandler;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactory = SshdSharp.Common.Signature.SignatureFactory;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WelcomeBannerPhase = SshdSharp.Server.Auth.WelcomeBannerPhase;

/*
 * Provides default implementations for {@link ServerSession} related methods
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractServerSession : AbstractSession, ServerSession {
	private ServerProxyAcceptor proxyAcceptor;

	private SocketAddress clientAddress;

	private PasswordAuthenticator passwordAuthenticator;

	private PublickeyAuthenticator publickeyAuthenticator;

	private KeyboardInteractiveAuthenticator interactiveAuthenticator;

	private HostBasedAuthenticator hostBasedAuthenticator;

	private List<UserAuthFactory> userAuthFactories;

	private KeyPairProvider keyPairProvider;

	private HostKeyCertificateProvider hostKeyCertificateProvider;

	protected internal AbstractServerSession(ServerFactoryManager factoryManager, IoSession ioSession) : base(true, factoryManager, ioSession) {
	}

	public override ServerFactoryManager GetFactoryManager() {
		return (ServerFactoryManager)base.GetFactoryManager();
	}

	public virtual ServerProxyAcceptor GetServerProxyAcceptor() {
		return ResolveEffectiveProvider<ServerProxyAcceptor>(typeof(ServerProxyAcceptor), proxyAcceptor, GetFactoryManager().GetServerProxyAcceptor());
	}

	public virtual void SetServerProxyAcceptor(ServerProxyAcceptor proxyAcceptor) {
		this.proxyAcceptor = proxyAcceptor;
	}

	public virtual SocketAddress GetClientAddress() {
		return ResolvePeerAddress(clientAddress);
	}

	public virtual void SetClientAddress(SocketAddress clientAddress) {
		this.clientAddress = clientAddress;
	}

	public virtual PasswordAuthenticator GetPasswordAuthenticator() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<PasswordAuthenticator>(typeof(PasswordAuthenticator), passwordAuthenticator, manager.GetPasswordAuthenticator());
	}

	public virtual void SetPasswordAuthenticator(PasswordAuthenticator passwordAuthenticator) {
		this.passwordAuthenticator = passwordAuthenticator;
		// OK if null - inherit from parent
	}

	public virtual PublickeyAuthenticator GetPublickeyAuthenticator() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<PublickeyAuthenticator>(typeof(PublickeyAuthenticator), publickeyAuthenticator, manager.GetPublickeyAuthenticator());
	}

	public virtual void SetPublickeyAuthenticator(PublickeyAuthenticator publickeyAuthenticator) {
		this.publickeyAuthenticator = publickeyAuthenticator;
		// OK if null - inherit from parent
	}

	public virtual KeyboardInteractiveAuthenticator GetKeyboardInteractiveAuthenticator() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<KeyboardInteractiveAuthenticator>(typeof(KeyboardInteractiveAuthenticator), interactiveAuthenticator, manager.GetKeyboardInteractiveAuthenticator());
	}

	public virtual void SetKeyboardInteractiveAuthenticator(KeyboardInteractiveAuthenticator interactiveAuthenticator) {
		this.interactiveAuthenticator = interactiveAuthenticator;
		// OK if null - inherit from parent
	}

	public virtual HostBasedAuthenticator GetHostBasedAuthenticator() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<HostBasedAuthenticator>(typeof(HostBasedAuthenticator), hostBasedAuthenticator, manager.GetHostBasedAuthenticator());
	}

	public virtual void SetHostBasedAuthenticator(HostBasedAuthenticator hostBasedAuthenticator) {
		this.hostBasedAuthenticator = hostBasedAuthenticator;
	}

	public virtual List<UserAuthFactory> GetUserAuthFactories() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveFactories<UserAuthFactory, List<UserAuthFactory>>(userAuthFactories, manager.GetUserAuthFactories());
	}

	public virtual void SetUserAuthFactories(List<UserAuthFactory> userAuthFactories) {
		this.userAuthFactories = userAuthFactories;
		// OK if null/empty - inherit from parent
	}

	public virtual KeyPairProvider GetKeyPairProvider() {
		KexFactoryManager parent = GetDelegate();
		return ResolveEffectiveProvider<KeyPairProvider>(typeof(KeyPairProvider), keyPairProvider, (parent == null) ? null : ((ServerAuthenticationManager)parent).GetKeyPairProvider());
	}

	public virtual HostKeyCertificateProvider GetHostKeyCertificateProvider() {
		ServerFactoryManager manager = GetFactoryManager();
		return ResolveEffectiveProvider<HostKeyCertificateProvider>(typeof(HostKeyCertificateProvider), hostKeyCertificateProvider, manager.GetHostKeyCertificateProvider());
	}

	public virtual void SetHostKeyCertificateProvider(HostKeyCertificateProvider hostKeyCertificateProvider) {
		this.hostKeyCertificateProvider = hostKeyCertificateProvider;
	}

	public virtual void SetKeyPairProvider(KeyPairProvider keyPairProvider) {
		this.keyPairProvider = keyPairProvider;
	}

	/*
	 * Sends the server identification + any extra header lines
	 *
	 * @param  headerLines Extra header lines to be prepended to the actual identification string - ignored if
	 *                     {@code null}/empty
	 * @return             An {@link IoWriteFuture} that can be used to be notified of identification data being written
	 *                     successfully or failing
	 * @throws Exception   If failed to send identification
	 * @see                <A HREF="https://tools.ietf.org/html/rfc4253#section-4.2">RFC 4253 - section 4.2</A>
	 */
	protected internal virtual IoWriteFuture SendServerIdentification(List<string> headerLines) {
		serverVersion = ResolveIdentificationString(CoreModuleProperties.SERVER_IDENTIFICATION.GetName());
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
			Service service = currentService.GetService();
			if (service is ServerUserAuthService) {
				ServerUserAuthService authService = (ServerUserAuthService)service;
				if (WelcomeBannerPhase.IMMEDIATE.Equals(authService.GetWelcomePhase())) {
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
		if (name != null && !name.Equals(currentService.GetName())) {
			FactoryManager factoryManager = GetFactoryManager();
			ServiceFactory factory = NamedResource.FindByName<ServiceFactory>(name, new ComparatorLambda<string>((a0_, a1_) => a0_.CompareToOrdinal(a1_)), factoryManager.GetServiceFactories());
			if (factory != null) {
				service = factory.Create(this);
				factoryName = factory.GetName();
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
				SessionDisconnectHandler handler = GetSessionDisconnectHandler();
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
		KexState curState = kexState.Get();
		if (!KexState.DONE.Equals(curState)) {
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
		KexExtensionHandler extHandler = GetKexExtensionHandler();
		if ((extHandler != null) && extHandler.IsKexExtensionsAvailable(this, KexExtensionHandler.AvailabilityPhase.AUTHOK)) {
			extHandler.SendKexExtensions(this, KexExtensionHandler.KexPhase.AUTHOK);
		}
		Buffer response = CreateBuffer(SshConstants.SSH_MSG_USERAUTH_SUCCESS, Byte.SIZE);
		IoWriteFuture future;
		IoSession networkSession = GetIoSession();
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
		log.Info("Session {}@{} authenticated", username, networkSession.GetRemoteAddress());
		return future;
	}

	protected internal override void HandleServiceAccept(string serviceName, Buffer buffer) {
		base.HandleServiceAccept(serviceName, buffer);
		try {
			SessionDisconnectHandler handler = GetSessionDisconnectHandler();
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
		SetServerKexData(seed);
	}

	public virtual string GetCurrentServiceName() {
		if (currentService == null) {
			return null;
		}
		return currentService.GetName();
	}

	protected internal override string ResolveAvailableSignaturesProposal(FactoryManager proposedManager) {
		/*
		 * Make sure we can provide key(s) for the available signatures
		 */
		ValidateUtils.CheckTrue((object)proposedManager == (object)GetFactoryManager(), "Mismatched signatures proposed factory manager");
		KeyPairProvider kpp = GetKeyPairProvider();
		Collection<string> provided = null;
		try {
			if (kpp != null) {
				provided = GenericUtils.Stream<string>(kpp.GetKeyTypes(this)).Collect<Set<string>, object>(Collectors.ToSet<string>());
				HostKeyCertificateProvider hostKeyCertificateProvider = GetHostKeyCertificateProvider();
				if (hostKeyCertificateProvider != null) {
					Iterable<OpenSshCertificate> certificates = hostKeyCertificateProvider.LoadCertificates(this);
					foreach (OpenSshCertificate certificate in certificates) {
						// Actually the HostKeyCertificateProvider is supposed to check for
						// SSH_CERT_TYPE_HOST. We check again because a server may be configured to use
						// a third-party implementation.
						if (OpenSshCertificate.Type.HOST.Equals(certificate.GetType())) {
							// Add the certificate alg only if the corresponding keyPair type is available
							string rawKeyType = certificate.GetRawKeyType();
							if (provided.Contains(rawKeyType)) {
								provided.Add(certificate.GetKeyType());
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
		Collection<string> available = NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Signature>>(GetSignatureFactories());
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

	/*
	 * Called by {@link #resolveAvailableSignaturesProposal(FactoryManager)} if none of the provided keys is supported -
	 * last chance for the derived implementation to do something
	 *
	 * @param  supported The supported key types - may be {@code null}/empty
	 * @param  provided  The available signature types - may be {@code null}/empty
	 * @return           The resolved proposal - {@code null} by default
	 */
	protected internal virtual string ResolveEmptySignaturesProposal(Iterable<string> supported, Iterable<string> provided) {
		if (log.IsDebugEnabled()) {
			log.Debug("resolveEmptySignaturesProposal({})[{}] none of the keys appears in supported list: {}", this, provided, supported);
		}
		return null;
	}

	protected internal override bool ReadIdentification(Buffer buffer) {
		ServerProxyAcceptor acceptor = GetServerProxyAcceptor();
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
			IoSession networkSession = GetIoSession();
			networkSession.WriteBuffer(new ByteArrayBuffer((err.Message + "\n").GetBytes(StandardCharsets.UTF_8))).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((future) => Close(true)));
			throw err;
		}
		SignalPeerIdentificationReceived(clientVersion, ident);
		kexState.Set(KexState.INIT);
		SendKexInit();
		return true;
	}

	protected internal override void ReceiveKexInit(Map<KexProposalOption, string> proposal, byte[] seed) {
		MergeProposals(clientProposal, proposal);
		SetClientKexData(seed);
	}

	public virtual KeyPair GetHostKey() {
		string proposedKey = GetNegotiatedKexParameter(KexProposalOption.SERVERKEYS);
		string keyType = KeyUtils.GetCanonicalKeyType(proposedKey);
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return null;
			// OK if not negotiated yet
		}
		KeyPairProvider provider = Objects.RequireNonNull<KeyPairProvider>(GetKeyPairProvider(), "No host keys provider");
		try {
			HostKeyCertificateProvider hostKeyCertificateProvider = GetHostKeyCertificateProvider();
			if (hostKeyCertificateProvider != null) {
				OpenSshCertificate publicKey = hostKeyCertificateProvider.LoadCertificate(this, keyType);
				if (publicKey != null) {
					string rawKeyType = publicKey.GetRawKeyType();
					if (log.IsDebugEnabled()) {
						log.Debug("getHostKey({}) using certified key {}/{} with ID={}", this, keyType, rawKeyType, publicKey.GetId());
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

	public virtual int GetActiveSessionCountForUser(string userName) {
		if (GenericUtils.IsEmpty(Strings.Chars(userName))) {
			return 0;
		}
		IoSession networkSession = GetIoSession();
		IoService service = networkSession.GetService();
		Map<long?, IoSession> sessionsMap = service.GetManagedSessions();
		if (MapEntryUtils.IsEmpty(sessionsMap)) {
			return 0;
		}
		int totalCount = 0;
		foreach (IoSession @is in sessionsMap.Values()) {
			ServerSession session = (ServerSession)AbstractSession.GetSession(@is, true);
			if (session == null) {
				continue;
			}
			string sessionUser = session.GetUsername();
			if ((!GenericUtils.IsEmpty(Strings.Chars(sessionUser))) && Objects.Equals(sessionUser, userName)) {
				totalCount++;
			}
		}
		return totalCount;
	}

	/*
	 * @return The underlying {@link IoSession} id.
	 */
	public virtual long GetId() {
		IoSession networkSession = GetIoSession();
		return networkSession.GetId();
	}

	protected internal override ConnectionService GetConnectionService() {
		return (this.currentService is ConnectionService) ? (ConnectionService)this.currentService : null;
	}
}
