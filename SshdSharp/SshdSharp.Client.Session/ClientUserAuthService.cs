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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using AuthFuture = SshdSharp.Client.Future.AuthFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CancelFuture = SshdSharp.Common.Future.CancelFuture;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultAuthFuture = SshdSharp.Client.Future.DefaultAuthFuture;
using DefaultCancelFuture = SshdSharp.Common.Future.DefaultCancelFuture;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using NamedResource = SshdSharp.Common.NamedResource;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Service = SshdSharp.Common.Service;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
using UserAuthPublicKey = SshdSharp.Client.Auth.Pubkey.UserAuthPublicKey;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Client side <c>ssh-auth</c> service.</summary>
public class ClientUserAuthService : AbstractCloseable, Service, ClientSessionHolder {
	/// <summary>
	/// The AuthFuture that is being used by the current auth request. It is set while an authentication is ongoing.
	/// </summary>
	protected internal readonly AtomicReference<AuthFuture> authFutureHolder = new AtomicReference<AuthFuture>();

	protected internal readonly ClientSessionImpl clientSession;

	protected internal readonly List<UserAuthFactory> authFactories;

	protected internal readonly List<string> clientMethods;

	protected internal List<string> serverMethods;

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private string service;

	private UserAuth currentUserAuth;

	private int currentMethod;

	private UserAuth pubkeyAuth;

	private readonly object initLock = new object();

	private bool started;

	private Runnable initialRequestSender;

	public ClientUserAuthService(global::SshdSharp.Common.Session.Session s) {
		clientSession = ValidateUtils.CheckInstanceOf<ClientSessionImpl>(s, typeof(ClientSessionImpl), "Client side service used on server side: %s", s);
		authFactories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(clientSession.UserAuthFactories, "No user auth factories for %s", s);
		clientMethods = new ArrayList<string>();
		string prefs = CoreModuleProperties.PREFERRED_AUTHS.GetOrNull(s);
		bool debugEnabled = log.IsDebugEnabled();
		if (GenericUtils.IsEmpty(Strings.Chars(prefs))) {
			foreach (UserAuthFactory factory in authFactories) {
				clientMethods.Add(factory.Name);
			}
		}
		else {
			if (debugEnabled) {
				log.Debug("ClientUserAuthService({}) use configured preferences: {}", s, prefs);
			}
			foreach (string pref in GenericUtils.Split(prefs, ',')) {
				UserAuthFactory factory = NamedResource.FindByName<UserAuthFactory>(pref, Strings.CASE_INSENSITIVE_ORDER, authFactories);
				if (factory != null) {
					clientMethods.Add(pref);
				}
				else {
					if (debugEnabled) {
						log.Debug("ClientUserAuthService({}) skip unknown preferred authentication method: {}", s, pref);
					}
				}
			}
		}
		if (debugEnabled) {
			log.Debug("ClientUserAuthService({}) client methods: {}", s, clientMethods);
		}
		clientSession.ResetAuthTimeout();
	}

	public virtual global::SshdSharp.Client.Session.ClientSession Session => ClientSession;

	public virtual global::SshdSharp.Client.Session.ClientSession ClientSession => clientSession;

	public virtual Map<string, object> Properties => properties;

	public virtual void Start() {
		Runnable initial;
		lock (initLock) {
			started = true;
			initial = initialRequestSender;
			initialRequestSender = null;
		}
		if (initial != null) {
			initial.Run();
		}
	}

	public virtual string CurrentServiceName => service;

	public virtual AuthFuture Auth(string service) {
		this.service = ValidateUtils.CheckNotNullAndNotEmpty(service, "No service name");
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		AuthFuture authFuture = UpdateCurrentAuthFuture(session, service);
		// start from scratch
		serverMethods = null;
		pubkeyAuth = null;
		currentMethod = 0;
		ClearUserAuth();
		Runnable sender = new RunnableLambda(() => {
			try {
				SendInitialAuthRequest(session, service);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				authFuture.SetException(e);
			}
		});
		lock (initLock) {
			if (!started) {
				initialRequestSender = sender;
				sender = null;
			}
		}
		if (sender != null) {
			sender.Run();
		}
		return authFuture;
	}

	protected internal virtual AuthFuture UpdateCurrentAuthFuture(global::SshdSharp.Client.Session.ClientSession session, string service) {
		// check if any previous future in use
		AuthFuture authFuture = CreateAuthFuture(session, service);
		if (!authFutureHolder.CompareAndSet(null, authFuture)) {
			throw new SshException("Authentication already ongoing");
		}
		return authFuture;
	}

	internal sealed class DefaultAuthFuture_1(ClientUserAuthService outer_, object base0_, object base1_) : DefaultAuthFuture(base0_, base1_) {
		internal void Clear() {
			outer_.authFutureHolder.CompareAndSet(this, null);
		}

		protected internal override void OnValueSet(object value) {
			if (!(value is CancelFuture)) {
				Clear();
			}
		}

		internal sealed class DefaultCancelFuture_2 : DefaultCancelFuture {
			internal DefaultCancelFuture_2(DefaultAuthFuture_1 outer_, object base0_) : base(base0_) {
				this.outer_ = outer_;
			}

			protected internal override void OnValueSet(object value) {
				outer_.Clear();
			}

			internal readonly DefaultAuthFuture_1 outer_;
		}

		protected internal override CancelFuture CreateCancellation() {
			return new DefaultCancelFuture_2(this, Id);
		}

		internal readonly ClientUserAuthService outer_ = outer_;
	}

	protected internal virtual AuthFuture CreateAuthFuture(global::SshdSharp.Client.Session.ClientSession session, string service) {
		return new DefaultAuthFuture_1(this, service, clientSession.FutureLock);
	}

	protected internal virtual IoWriteFuture SendInitialAuthRequest(global::SshdSharp.Client.Session.ClientSession session, string service) {
		if (log.IsDebugEnabled()) {
			log.Debug("auth({})[{}] send SSH_MSG_USERAUTH_REQUEST for 'none'", session, service);
		}
		string username = session.Username;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, username.Length + service.Length + Integer.SIZE);
		buffer.PutString(username);
		buffer.PutString(service);
		buffer.PutString("none");
		return session.WritePacket(buffer);
	}

	public virtual void Process(int cmd, Buffer buffer) {
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		AuthFuture authFuture = authFutureHolder.Get();
		if (cmd <= (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST || cmd >= (sbyte)SshConstants.SSH_MSG_GLOBAL_REQUEST) {
			log.Error("process({}) received non-authentication command {}", session, SshConstants.GetCommandMessageName(cmd));
			System.Exception e = new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Received non-authentication message in ClientUserAuthService");
			if (authFuture != null) {
				authFuture.SetException(e);
			}
			throw e;
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (authFuture != null) {
			if (authFuture.IsSuccess) {
				log.Error("process({}) unexpected authenticated client command: {}", session, SshConstants.GetCommandMessageName(cmd));
				throw new System.InvalidOperationException("UserAuth message delivered to authenticated client");
			}
			else if (authFuture.IsCanceled) {
				return;
			}
			else if (authFuture.IsDone) {
				// ignore for now; TODO: random packets
				if (debugEnabled) {
					log.Debug("process({}) Ignoring random message - cmd={}", session, SshConstants.GetCommandMessageName(cmd));
				}
				return;
			}
		}
		if (cmd == (sbyte)SshConstants.SSH_MSG_USERAUTH_BANNER) {
			string welcome = buffer.GetString();
			string lang = buffer.GetString();
			if (debugEnabled) {
				log.Debug("process({}) Welcome banner(lang={}): {}", session, lang, welcome);
			}
			UserInteraction ui = session.UserInteraction;
			try {
				if ((ui != null) && ui.IsInteractionAllowed(session)) {
					ui.Welcome(session, welcome, lang);
				}
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("process({}) failed ({}) to consult interaction: {}", session, e.GetType().GetSimpleName(), e.Message, e);
				RuntimeSshException ex = new RuntimeSshException(e);
				if (authFuture != null) {
					authFuture.SetException(ex);
				}
				throw ex;
			}
		}
		else if (authFuture != null) {
			ProcessUserAuth(cmd, buffer, authFuture);
		}
		else if (debugEnabled) {
			// authFuture == null
			log.Debug("process({}) Ignoring random message - cmd={}", session, SshConstants.GetCommandMessageName(cmd));
		}
	}

	/// <summary>Execute one step in user authentication.</summary>
	/// <param name="cmd">the command</param>
	/// <param name="buffer">the input <see cref="Buffer"/>, with the reading position after the command byte</param>
	/// <param name="authFuture">the <see cref="AuthFuture"/></param>
	/// <exception cref="System.Exception">If failed to process</exception>
	protected internal virtual void ProcessUserAuth(int cmd, Buffer buffer, AuthFuture authFuture) {
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		if (cmd == (sbyte)SshConstants.SSH_MSG_USERAUTH_SUCCESS) {
			if (log.IsDebugEnabled()) {
				log.Debug("processUserAuth({}) SSH_MSG_USERAUTH_SUCCESS Succeeded with {}", session, (currentUserAuth == null) ? "<unknown>" : currentUserAuth.Name);
			}
			if (currentUserAuth != null) {
				try {
					currentUserAuth.SignalAuthMethodSuccess(session, service, buffer);
				}
				finally {
					ClearUserAuth();
				}
			}
			else {
				DestroyPubkeyAuth();
			}
			session.SetAuthenticated();
			((ClientSessionImpl)session).SwitchToNextService();
			// Will wake up anyone sitting in waitFor
			authFuture.SetAuthed(true);
			return;
		}
		authFuture.SetCancellable(true);
		if (authFuture.IsCanceled) {
			authFuture.Cancellation.SetCanceled();
			ClearUserAuth();
			return;
		}
		if (cmd == (sbyte)SshConstants.SSH_MSG_USERAUTH_FAILURE) {
			string methods = buffer.GetString();
			bool partial = buffer.GetBoolean();
			if (log.IsDebugEnabled()) {
				log.Debug("processUserAuth({}) Received SSH_MSG_USERAUTH_FAILURE - partial={}, methods={}", session, partial, methods);
			}
			List<string> allowedMethods;
			if (GenericUtils.IsEmpty(Strings.Chars(methods))) {
				if (serverMethods == null) {
					// RFC 4252 section 5.2 says that in the SSH_MSG_USERAUTH_FAILURE response
					// to a 'none' request a server MAY return a list of methods. Here it didn't,
					// so we just assume all methods that the client knows are fine.
					//
					// https://datatracker.ietf.org/doc/html/rfc4252#section-5.2
					allowedMethods = new ArrayList<string>(clientMethods);
				}
				else if (partial) {
					// Don't reset to an empty list; keep going with the previous methods. Sending
					// a partial success without methods that may continue makes no sense and would
					// be a server bug.
					//
					// currentUserAuth should always be set here!
					if (log.IsDebugEnabled()) {
						log.Debug("processUserAuth({}) : potential bug in {} server: SSH_MSG_USERAUTH_FAILURE with partial success after {} authentication, but without continuation methods", session, session.ServerVersion, currentUserAuth != null ? currentUserAuth.Name : "UNKNOWN");
					}
					allowedMethods = serverMethods;
				}
				else {
					allowedMethods = new ArrayList<string>();
				}
			}
			else {
				allowedMethods = Arrays.AsList<string>(GenericUtils.Split(methods, ','));
			}
			if (currentUserAuth != null) {
				try {
					currentUserAuth.SignalAuthMethodFailure(session, service, partial, Collections.UnmodifiableList<string>(allowedMethods), buffer);
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					ClearUserAuth();
					throw e;
				}
				// Check if the current method is still allowed.
				if (allowedMethods.IndexOf(currentUserAuth.Name) < 0) {
					if (currentUserAuth == pubkeyAuth) {
						// Don't destroy it yet, we might still need it later on
						currentUserAuth = null;
					}
					else {
						DestroyUserAuth();
					}
				}
			}
			if (partial || (serverMethods == null)) {
				currentMethod = 0;
			}
			serverMethods = allowedMethods;
			TryNext(cmd, authFuture);
			return;
		}
		if (currentUserAuth == null) {
			throw new System.InvalidOperationException("Received unknown packet: " + SshConstants.GetCommandMessageName(cmd));
		}
		if (log.IsDebugEnabled()) {
			log.Debug("processUserAuth({}) delegate processing of {} to {}", session, SshConstants.GetCommandMessageName(cmd), currentUserAuth.Name);
		}
		buffer.Rpos(buffer.Rpos() - 1);
		if (!currentUserAuth.Process(buffer)) {
			TryNext(cmd, authFuture);
		}
		else {
			authFuture.SetCancellable(currentUserAuth.IsCancellable);
		}
	}

	protected internal virtual void TryNext(int cmd, AuthFuture authFuture) {
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		// Loop until we find something to try
		for (bool debugEnabled = log.IsDebugEnabled(); ; debugEnabled = log.IsDebugEnabled()) {
			if (currentUserAuth == null) {
				if (debugEnabled) {
					log.Debug("tryNext({}) starting authentication mechanisms: client={}, client index={}, server={}", session, clientMethods, currentMethod, serverMethods);
				}
			}
			else if (!currentUserAuth.Process(null)) {
				if (debugEnabled) {
					log.Debug("tryNext({}) no initial request sent by method={}", session, currentUserAuth.Name);
				}
				if (currentUserAuth == pubkeyAuth) {
					// Don't destroy it yet. It might re-appear later if the server requires multiple methods.
					// It doesn't have any more keys, but we don't want to re-create it from scratch and re-try
					// all the keys already tried again.
					currentUserAuth = null;
				}
				else {
					DestroyUserAuth();
				}
				currentMethod++;
			}
			else {
				if (debugEnabled) {
					log.Debug("tryNext({}) successfully processed initial buffer by method={}", session, currentUserAuth.Name);
				}
				return;
			}
			string method = null;
			for (; currentMethod < clientMethods.Size(); currentMethod++) {
				method = clientMethods.Get(currentMethod);
				if (serverMethods.Contains(method)) {
					break;
				}
			}
			if (currentMethod >= clientMethods.Size()) {
				if (debugEnabled) {
					log.Debug("tryNext({}) exhausted all methods - client={}, server={}", session, clientMethods, serverMethods);
				}
				ClearUserAuth();
				// also wake up anyone sitting in waitFor
				authFuture.SetException(new SshException(SshConstants.SSH2_DISCONNECT_NO_MORE_AUTH_METHODS_AVAILABLE, "No more authentication methods available"));
				return;
			}
			authFuture.SetCancellable(false);
			if (authFuture.IsCanceled) {
				authFuture.Cancellation.SetCanceled();
				ClearUserAuth();
				return;
			}
			if (UserAuthPublicKey.NAME.Equals(method) && pubkeyAuth != null) {
				currentUserAuth = pubkeyAuth;
			}
			else {
				currentUserAuth = global::SshdSharp.Common.Auth.UserAuthMethodFactory.CreateUserAuth<global::SshdSharp.Client.Session.ClientSession, UserAuth>(session, authFactories, method);
				if (currentUserAuth == null) {
					throw new System.NotSupportedException("Failed to find a user-auth factory for method=" + method);
				}
			}
			if (debugEnabled) {
				log.Debug("tryNext({}) attempting method={}", session, method);
			}
			if (currentUserAuth != pubkeyAuth) {
				currentUserAuth.Init(session, service);
			}
			if (UserAuthPublicKey.NAME.Equals(currentUserAuth.Name)) {
				pubkeyAuth = currentUserAuth;
			}
			authFuture.SetCancellable(currentUserAuth.IsCancellable);
			if (authFuture.IsCanceled) {
				authFuture.Cancellation.SetCanceled();
				ClearUserAuth();
				return;
			}
		}
	}

	private void ClearUserAuth() {
		if (currentUserAuth == pubkeyAuth) {
			pubkeyAuth = null;
			DestroyUserAuth();
		}
		else {
			DestroyUserAuth();
			DestroyPubkeyAuth();
		}
	}

	private void DestroyUserAuth() {
		if (currentUserAuth != null) {
			try {
				currentUserAuth.Destroy();
			}
			finally {
				currentUserAuth = null;
			}
		}
	}

	private void DestroyPubkeyAuth() {
		if (pubkeyAuth != null) {
			try {
				pubkeyAuth.Destroy();
			}
			finally {
				pubkeyAuth = null;
			}
		}
	}

	protected internal override void PreClose() {
		AuthFuture authFuture = authFutureHolder.Get();
		if (authFuture != null) {
			authFuture.SetException(new SshException("Session is closed"));
		}
		base.PreClose();
	}

	global::SshdSharp.Common.Session.Session global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Common.Session.Session>.Session => Session;
}
