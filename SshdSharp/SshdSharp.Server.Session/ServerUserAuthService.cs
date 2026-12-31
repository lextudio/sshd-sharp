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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using AsyncAuthException = SshdSharp.Server.Auth.AsyncAuthException;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KeyRandomArt = SshdSharp.Common.Config.Keys.KeyRandomArt;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using Service = SshdSharp.Common.Service;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using SessionDisconnectHandler = SshdSharp.Common.Session.SessionDisconnectHandler;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UserAuth = SshdSharp.Server.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using UserAuthKeyboardInteractive = SshdSharp.Client.Auth.Keyboard.UserAuthKeyboardInteractive;
using UserAuthNoneFactory = SshdSharp.Server.Auth.UserAuthNoneFactory;
using UserAuthPassword = SshdSharp.Client.Auth.Password.UserAuthPassword;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WelcomeBannerPhase = SshdSharp.Server.Auth.WelcomeBannerPhase;

public class ServerUserAuthService : AbstractCloseable, Service, ServerSessionHolder {
	private readonly AtomicBoolean welcomeSent = new AtomicBoolean(false);

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly global::SshdSharp.Server.Session.ServerSession serverSession;

	private readonly WelcomeBannerPhase welcomePhase;

	private List<UserAuthFactory> userAuthFactories;

	private List<List<string>> authMethods;

	private string authUserName;

	private string authMethod;

	private string authService;

	private UserAuth currentAuth;

	private AsyncAuthException pendingAuth;

	private int maxAuthRequests;

	private int nbAuthRequests;

	public ServerUserAuthService(global::SshdSharp.Common.Session.Session s) {
		bool debugEnabled = log.IsDebugEnabled();
		serverSession = ValidateUtils.CheckInstanceOf<global::SshdSharp.Server.Session.ServerSession>(s, typeof(global::SshdSharp.Server.Session.ServerSession), "Server side service used on client side: %s", s);
		if (s.IsAuthenticated) {
			throw new SshException("Session already authenticated");
		}
		welcomePhase = CoreModuleProperties.WELCOME_BANNER_PHASE.GetRequired(this);
		maxAuthRequests = CoreModuleProperties.MAX_AUTH_REQUESTS.GetRequired(this).Value;
		List<UserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(serverSession.UserAuthFactories, "No user auth factories for %s", s);
		userAuthFactories = new ArrayList<UserAuthFactory>(factories);
		// Get authentication methods
		authMethods = new ArrayList<List<string>>();
		string mths = CoreModuleProperties.AUTH_METHODS.GetOrNull(this);
		if (GenericUtils.IsEmpty(Strings.Chars(mths))) {
			foreach (UserAuthFactory uaf in factories) {
				authMethods.Add(new ArrayList<string>(Collections.SingletonList<string>(uaf.Name)));
			}
		}
		else {
			if (debugEnabled) {
				log.Debug("ServerUserAuthService({}) using configured methods={}", s, mths);
			}
			foreach (string mthl in mths.SplitRegex("\\s")) {
				authMethods.Add(new ArrayList<string>(Arrays.AsList<string>(GenericUtils.Split(mthl, ','))));
			}
		}
		// Verify all required methods are supported
		foreach (List<string> l in authMethods) {
			foreach (string m in l) {
				UserAuthFactory factory = NamedResource.FindByName<UserAuthFactory>(m, Strings.CASE_INSENSITIVE_ORDER, userAuthFactories);
				if (factory == null) {
					throw new SshException("Configured method is not supported: " + m);
				}
			}
		}
		if (debugEnabled) {
			log.Debug("ServerUserAuthService({}) authorized authentication methods: {}", s, NamedResource.GetNames<UserAuthFactory>(userAuthFactories));
		}
		s.ResetAuthTimeout();
	}

	public virtual WelcomeBannerPhase WelcomePhase => welcomePhase;

	public virtual void Start() {
		// do nothing
	}

	public virtual global::SshdSharp.Server.Session.ServerSession Session => ServerSession;

	public virtual global::SshdSharp.Server.Session.ServerSession ServerSession => serverSession;

	public virtual Map<string, object> Properties => properties;

	public virtual void Process(int cmd, Buffer buffer) {
		lock (this) {
			global::SshdSharp.Server.Session.ServerSession session = ServerSession;
			if (cmd < (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST || cmd >= (sbyte)SshConstants.SSH_MSG_GLOBAL_REQUEST) {
				log.Error("process({}) received non-authentication command {}", session, SshConstants.GetCommandMessageName(cmd));
				throw new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Received non-authentication message in authentication service");
			}
			// A new request or continuation supersedes any pending result, even on the same authenticator.
			pendingAuth = null;
			bool? authed = Boolean.FALSE;
			bool debugEnabled = log.IsDebugEnabled();
			if (cmd == (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST) {
				AtomicReference<bool?> authHolder = new AtomicReference<bool?>(authed);
				if (!HandleUserAuthRequestMessage(session, buffer, authHolder)) {
					return;
				}
				authed = authHolder.Get();
			}
			else {
				if (WelcomeBannerPhase.FIRST_AUTHCMD.Equals(WelcomePhase)) {
					SendWelcomeBanner(session);
				}
				if (this.currentAuth == null) {
					// This should not happen
					throw new System.InvalidOperationException("No current authentication mechanism for cmd=" + SshConstants.GetCommandMessageName(cmd));
				}
				if (debugEnabled) {
					log.Debug("process({}) Received authentication message={} for mechanism={}", session, SshConstants.GetCommandMessageName(cmd), currentAuth.Name);
				}
				buffer.Rpos(buffer.Rpos() - 1);
				try {
					authed = currentAuth.Next(buffer);
				}
				catch (AsyncAuthException async) {
					string authName = currentAuth.Name;
					if (UserAuthPassword.NAME.Equals(authName) || UserAuthKeyboardInteractive.NAME.Equals(authName)) {
						AddAsyncAuthListener(async, cmd, buffer);
						return;
					}
					throw new System.InvalidOperationException("Async authentication only allowed for password or keyboard-interactive authentication", async);
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					// Continue
					Warn("process({}) Failed ({}) to authenticate using current method={}: {}", session, e.GetType().GetSimpleName(), currentAuth.Name, e.Message, e);
				}
			}
			if (authed == null) {
				HandleAuthenticationInProgress(cmd, buffer);
			}
			else if (authed.Value) {
				HandleAuthenticationSuccess(cmd, buffer);
			}
			else {
				HandleAuthenticationFailure(cmd, buffer);
			}
		}
	}

	protected internal virtual bool HandleUserAuthRequestMessage(global::SshdSharp.Server.Session.ServerSession session, Buffer buffer, AtomicReference<bool?> authHolder) {
		bool debugEnabled = log.IsDebugEnabled();
		/*
		 * According to RFC4252 section 5.1:
		 *
		 *
		 * When SSH_MSG_USERAUTH_SUCCESS has been sent, any further authentication requests received after that SHOULD
		 * be silently ignored.
		 */
		if (session.IsAuthenticated) {
			string username = buffer.GetString();
			string service = buffer.GetString();
			string method = buffer.GetString();
			if (debugEnabled) {
				log.Debug("handleUserAuthRequestMessage({}) ignore user={}, service={}, method={}" + " auth. request since session already authenticated", session, username, service, method);
			}
			return false;
		}
		if (WelcomeBannerPhase.FIRST_REQUEST.Equals(WelcomePhase)) {
			SendWelcomeBanner(session);
		}
		if (currentAuth != null) {
			try {
				currentAuth.Destroy();
			}
			finally {
				currentAuth = null;
			}
		}
		string username_1 = buffer.GetString();
		string service_1 = buffer.GetString();
		string method_1 = buffer.GetString();
		if (debugEnabled) {
			log.Debug("handleUserAuthRequestMessage({}) Received SSH_MSG_USERAUTH_REQUEST user={}, service={}, method={}", session, username_1, service_1, method_1);
		}
		if ((this.authUserName == null) || (this.authService == null)) {
			// RFC 4252, section 5: "If the requested service is not available, the server MAY disconnect immediately or
			// at any later time. Sending a proper disconnect message is RECOMMENDED. In any case, if the service does
			// not exist, authentication MUST NOT be accepted."
			//
			// Since we do not allow changing the user name or service during authentication, check up front whether the
			// service exists at all:
			string currentService = Session.CurrentServiceName;
			bool wrongService = currentService == null || currentService.Equals(service_1);
			if (!wrongService) {
				global::SshdSharp.Common.FactoryManager manager = FactoryManager;
				ServiceFactory serviceFactory = NamedResource.FindByName<ServiceFactory>(service_1, new ComparatorLambda<string>((a0_, a1_) => a0_.CompareToOrdinal(a1_)), manager.ServiceFactories);
				wrongService = serviceFactory == null;
			}
			if (wrongService) {
				bool disconnected = Disconnect(session, SshConstants.SSH2_DISCONNECT_SERVICE_NOT_AVAILABLE, "Service " + service_1 + " unknown", username_1, service_1, method_1);
				if (debugEnabled && !disconnected) {
					log.Debug("handleUserAuthRequestMessage({}) ignore invalid service name: user={}, service={}", session, username_1, service_1);
				}
				return false;
			}
			this.authUserName = username_1;
			this.authService = service_1;
		}
		else if (this.authUserName.Equals(username_1) && this.authService.Equals(service_1)) {
			nbAuthRequests++;
			if (nbAuthRequests > maxAuthRequests) {
				if (Disconnect(session, SshConstants.SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE, "Too many authentication failures: " + nbAuthRequests, username_1, service_1, method_1)) {
					return false;
				}
				if (debugEnabled) {
					log.Debug("handleUserAuthRequestMessage({}) ignore mismatched authentication counts: user={}/{}, service={}/{}: {}/{}", session, this.authUserName, username_1, this.authService, service_1, nbAuthRequests, maxAuthRequests);
				}
			}
		}
		else {
			bool disconnected = Disconnect(session, SshConstants.SSH2_DISCONNECT_ILLEGAL_USER_NAME, "Change of username or service is not allowed (" + this.authUserName + ", " + this.authService + ")" + " -> (" + username_1 + ", " + service_1 + ")", username_1, service_1, method_1);
			if (debugEnabled && !disconnected) {
				log.Debug("handleUserAuthRequestMessage({}) ignore mismatched authentication parameters: user={}/{}, service={}/{}", session, this.authUserName, username_1, this.authService, service_1);
			}
			return false;
		}
		if (!authMethods.Stream().Filter(new PredicateLambda<List<string>>((a0_) => GenericUtils.IsNotEmpty(a0_))).Map<string>(new FunctionLambda<List<string>, string>((l) => l.Get(0))).AnyMatch(new PredicateLambda<string>((arg0) => method_1.Equals(arg0)))) {
			if (!UserAuthNoneFactory.NAME.Equals(method_1)) {
				log.Warn("handleUserAuthRequestMessage({}) client sent method={} not in methods that can proceed {}", session, method_1, authMethods);
			}
			return true;
		}
		this.authMethod = method_1;
		if (debugEnabled) {
			log.Debug("handleUserAuthRequestMessage({}) Authenticating user '{}' with service '{}' and method '{}' (attempt {} / {})", session, username_1, service_1, method_1, nbAuthRequests, maxAuthRequests);
		}
		UserAuthFactory factory = NamedResource.FindByName<UserAuthFactory>(method_1, Strings.CASE_INSENSITIVE_ORDER, userAuthFactories);
		if (factory == null) {
			if (debugEnabled) {
				log.Debug("handleUserAuthRequestMessage({}) no authentication factory for method={}", session, method_1);
			}
			return true;
		}
		currentAuth = ValidateUtils.CheckNotNull<UserAuth>(factory.CreateUserAuth(session), "No authenticator created for method=%s", method_1);
		try {
			bool? authed = currentAuth.Auth(session, username_1, service_1, buffer);
			authHolder.Set(authed);
		}
		catch (AsyncAuthException async) {
			string authName = currentAuth.Name;
			if (UserAuthPassword.NAME.Equals(authName) || UserAuthKeyboardInteractive.NAME.Equals(authName)) {
				AddAsyncAuthListener(async, (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST, buffer);
				return false;
			}
			throw new System.InvalidOperationException("Async authentication only allowed for password or keyboard-interactive authentication", async);
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			Warn("handleUserAuthRequestMessage({}) Failed ({}) to authenticate using factory method={}: {}", session, e.GetType().GetSimpleName(), method_1, e.Message, e);
		}
		return true;
	}

	private bool Disconnect(global::SshdSharp.Server.Session.ServerSession session, int reason, string message, string username, string service, string method) {
		bool disconnectSession = true;
		try {
			SessionDisconnectHandler handler = session.SessionDisconnectHandler;
			if (handler != null) {
				if (reason == SshConstants.SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE) {
					disconnectSession = !handler.HandleAuthCountDisconnectReason(session, this, service, method, username, nbAuthRequests, maxAuthRequests);
				}
				else {
					disconnectSession = !handler.HandleAuthParamsDisconnectReason(session, this, this.authUserName, username, this.authService, service);
				}
			}
		}
		catch (System.IO.IOException e) {
			Warn("handleUserAuthRequestMessage({}) failed ({}) to invoke disconnect handler due to" + " user={}/{}, service={}/{} - {}/{} auth requests: {}", session, e.GetType().GetSimpleName(), this.authUserName, username, this.authService, service, nbAuthRequests, maxAuthRequests, e.Message, e);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleUserAuthRequestMessage({}) failed ({}) to invoke disconnect handler due to" + " user={}/{}, service={}/{} - {}/{} auth requests: {}", session, e.GetType().GetSimpleName(), this.authUserName, username, this.authService, service, nbAuthRequests, maxAuthRequests, e.Message, e);
		}
		if (disconnectSession) {
			session.Disconnect(reason, message);
		}
		return disconnectSession;
	}

	private void AddAsyncAuthListener(AsyncAuthException async, int cmd, Buffer buffer) {
		UserAuth auth = currentAuth;
		pendingAuth = async;
		async.AddListener(new ConsumerLambda<bool?>((authenticated) => {
			lock (this) {
				if (pendingAuth != async) {
					return;
				}
				pendingAuth = null;
				global::SshdSharp.Server.Session.ServerSession session = ServerSession;
				if (currentAuth != auth || IsClosing || session.IsClosing || session.IsAuthenticated) {
					return;
				}
				AsyncAuth(cmd, buffer, authenticated.Value);
			}
		}));
	}

	protected internal virtual void AsyncAuth(int cmd, Buffer buffer, bool authed) {
		lock (this) {
			try {
				if (authed) {
					HandleAuthenticationSuccess(cmd, buffer);
				}
				else {
					HandleAuthenticationFailure(cmd, buffer);
				}
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				global::SshdSharp.Server.Session.ServerSession session = ServerSession;
				Warn("asyncAuth({}) Error ({}) performing async authentication via cmd={}: {}", session, e.GetType().GetSimpleName(), cmd, e.Message, e);
			}
		}
	}

	protected internal virtual void HandleAuthenticationInProgress(int cmd, Buffer buffer) {
		string username = (currentAuth == null) ? null : currentAuth.Username;
		if (log.IsDebugEnabled()) {
			log.Debug("handleAuthenticationInProgress({}@{}) {}", username, ServerSession, SshConstants.GetCommandMessageName(cmd));
		}
	}

	protected internal virtual void HandleAuthenticationSuccess(int cmd, Buffer buffer) {
		string username = Objects.RequireNonNull<UserAuth>(currentAuth, "No current auth").Username;
		global::SshdSharp.Server.Session.ServerSession session = ServerSession;
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleAuthenticationSuccess({}@{}) {}", username, session, SshConstants.GetCommandMessageName(cmd));
		}
		bool success = false;
		foreach (List<string> l in authMethods) {
			if ((GenericUtils.Size(l) > 0) && l.Get(0).Equals(authMethod)) {
				l.Remove(0);
				success |= l.IsEmpty();
			}
		}
		if (success) {
			int? maxSessionCount = CoreModuleProperties.MAX_CONCURRENT_SESSIONS.GetOrNull(session);
			if (maxSessionCount != null) {
				int currentSessionCount = session.GetActiveSessionCountForUser(username);
				if (currentSessionCount >= maxSessionCount.Value) {
					bool disconnectSession = true;
					try {
						SessionDisconnectHandler handler = session.SessionDisconnectHandler;
						disconnectSession = (handler == null) || (!handler.HandleSessionsCountDisconnectReason(session, this, username, currentSessionCount, maxSessionCount.Value));
					}
					catch (System.IO.IOException e) {
						Warn("handleAuthenticationSuccess({}@{}) failed ({}) to invoke disconnect handler due to {}/{} sessions count: {}", username, session, e.GetType().GetSimpleName(), currentSessionCount, maxSessionCount, e.Message, e);
					}
					catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
						Warn("handleAuthenticationSuccess({}@{}) failed ({}) to invoke disconnect handler due to {}/{} sessions count: {}", username, session, e.GetType().GetSimpleName(), currentSessionCount, maxSessionCount, e.Message, e);
					}
					if (disconnectSession) {
						session.Disconnect(SshConstants.SSH2_DISCONNECT_TOO_MANY_CONNECTIONS, "Too many concurrent connections (" + currentSessionCount + ") - max. allowed: " + Strings.Of(maxSessionCount));
						return;
					}
					if (debugEnabled) {
						log.Debug("handleAuthenticationSuccess({}@{}) ignore {}/{} sessions count due to handler intervention", username, session, currentSessionCount, maxSessionCount);
					}
				}
			}
			if (WelcomeBannerPhase.POST_SUCCESS.Equals(WelcomePhase)) {
				SendWelcomeBanner(session);
			}
			session.SignalAuthenticationSuccess(username, authService, buffer);
		}
		else {
			string remaining = authMethods.Stream().Filter(new PredicateLambda<List<string>>((a0_) => GenericUtils.IsNotEmpty(a0_))).Map<string>(new FunctionLambda<List<string>, string>((l) => l.Get(0))).Collect<string, object>(Collectors.Joining(Strings.Chars(",")));
			if (debugEnabled) {
				log.Debug("handleAuthenticationSuccess({}@{}) remaining methods={}", username, session, remaining);
			}
			Buffer response = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_FAILURE, remaining.Length + Byte.SIZE);
			response.PutString(remaining);
			response.PutBoolean(true);
			// partial success ...
			session.WritePacket(response);
		}
		try {
			currentAuth.Destroy();
		}
		finally {
			currentAuth = null;
		}
	}

	protected internal virtual void HandleAuthenticationFailure(int cmd, Buffer buffer) {
		global::SshdSharp.Server.Session.ServerSession session = ServerSession;
		bool debugEnabled = log.IsDebugEnabled();
		if (WelcomeBannerPhase.FIRST_FAILURE.Equals(WelcomePhase)) {
			SendWelcomeBanner(session);
		}
		string username = (currentAuth == null) ? null : currentAuth.Username;
		if (debugEnabled) {
			log.Debug("handleAuthenticationFailure({}@{}) {}", username, session, SshConstants.GetCommandMessageName(cmd));
		}
		StringBuilder sb = new StringBuilder((authMethods.Size() + 1) * Byte.SIZE);
		foreach (List<string> l in authMethods) {
			if (GenericUtils.Size(l) > 0) {
				string m = l.Get(0);
				if (!UserAuthNoneFactory.NAME.Equals(m)) {
					if (sb.Length() > 0) {
						sb.Append(',');
					}
					sb.Append(m);
				}
			}
		}
		string remaining = sb.ToString();
		if (debugEnabled) {
			log.Debug("handleAuthenticationFailure({}@{}) remaining methods: {}", username, session, remaining);
		}
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_FAILURE, remaining.Length + Byte.SIZE);
		buffer.PutString(remaining);
		buffer.PutBoolean(false);
		// no partial success ...
		session.WritePacket(buffer);
		if (currentAuth != null) {
			try {
				currentAuth.Destroy();
			}
			finally {
				currentAuth = null;
			}
		}
	}

	/// <summary>Sends the welcome banner (if any configured) and if not already invoked</summary>
	/// <param name="session">The <see cref="global::SshdSharp.Server.Session.ServerSession"/> to send the welcome banner to</param>
	/// <returns>The sent welcome banner <see cref="IoWriteFuture"/> - <c>null</c> if none sent</returns>
	/// <exception cref="System.IO.IOException">If failed to send the banner</exception>
	public virtual IoWriteFuture SendWelcomeBanner(global::SshdSharp.Server.Session.ServerSession session) {
		if (welcomeSent.GetAndSet(true)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendWelcomeBanner({}) already sent", session);
			}
			return null;
		}
		string welcomeBanner = ResolveWelcomeBanner(session);
		if (GenericUtils.IsEmpty(Strings.Chars(welcomeBanner))) {
			return null;
		}
		string lang = CoreModuleProperties.WELCOME_BANNER_LANGUAGE.GetRequired(this);
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_BANNER, welcomeBanner.Length + GenericUtils.Length(Strings.Chars(lang)) + Long.SIZE);
		buffer.PutString(welcomeBanner);
		buffer.PutString(lang);
		if (log.IsDebugEnabled()) {
			log.Debug("sendWelcomeBanner({}) send banner (length={}, lang={})", session, welcomeBanner.Length, lang);
		}
		return session.WritePacket(buffer);
	}

	protected internal virtual string ResolveWelcomeBanner(global::SshdSharp.Server.Session.ServerSession session) {
		object bannerValue = CoreModuleProperties.WELCOME_BANNER.GetOrNull(this);
		if (bannerValue == null) {
			return null;
		}
		if (bannerValue is CharSequence) {
			string message = bannerValue.ToString();
			if (GenericUtils.IsEmpty(Strings.Chars(message))) {
				return null;
			}
			if (CoreModuleProperties.AUTO_WELCOME_BANNER_VALUE.EqualsIgnoreCase(message)) {
				try {
					return KeyRandomArt.Combine(session, ' ', session.KeyPairProvider);
				}
				catch (System.IO.IOException e) {
					throw e;
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					throw new System.IO.IOException(Throwables.TextOf(e), e);
				}
			}
			if (!message.Contains("://")) {
				return message;
			}
			try {
				bannerValue = new URI(message);
			}
			catch (URISyntaxException e) {
				log.Error("resolveWelcomeBanner({}) bad path URI {}: {}", session, message, e.Message);
				throw new MalformedURLException(e.GetType().GetSimpleName() + " - bad URI (" + message + "): " + e.Message);
			}
			if (message.StartsWithOrdinal("file:/")) {
				bannerValue = Paths.Get((URI)bannerValue);
			}
		}
		if (bannerValue is File) {
			bannerValue = ((File)bannerValue).ToPath();
		}
		if (bannerValue is Path) {
			Path path = (Path)bannerValue;
			if ((!Files.Exists(path)) || (Files.Size(path) <= 0L)) {
				if (log.IsDebugEnabled()) {
					log.Debug("resolveWelcomeBanner({}) file is empty/does not exist {}", session, path);
				}
				return null;
			}
			bannerValue = path.ToUri();
		}
		if (bannerValue is URI) {
			bannerValue = ((URI)bannerValue).ToURL();
		}
		if (bannerValue is URL) {
			Charset cs = CoreModuleProperties.WELCOME_BANNER_CHARSET.GetRequired(this);
			return LoadWelcomeBanner(session, (URL)bannerValue, cs);
		}
		return bannerValue.ToString();
	}

	protected internal virtual string LoadWelcomeBanner(global::SshdSharp.Server.Session.ServerSession session, URL url, Charset cs) {
		using (InputStream stream = url.OpenStream())
		{
			byte[] bytes = IoUtils.ToByteArray(stream);
			return NumberUtils.IsEmpty(bytes) ? "" : Strings.New(bytes, cs);
		}
	}

	public virtual ServerFactoryManager FactoryManager => serverSession.FactoryManager;

	global::SshdSharp.Common.Session.Session global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Common.Session.Session>.Session => Session;
}
