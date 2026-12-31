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
namespace SshdSharp.Server.Auth.Password;

using Sharpen;
using AbstractUserAuth = SshdSharp.Server.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Implements the server-side &quot;password&quot; authentication mechanism
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthPassword : AbstractUserAuth {
	public const string NAME = "password";

	public UserAuthPassword() : base(NAME) {
	}

	public override bool? DoAuth(Buffer buffer, bool init) {
		ValidateUtils.CheckTrue(init, "Instance not initialized");
		global::SshdSharp.Server.Session.ServerSession session = ServerSession;
		if (!global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsSecureAuthenticationTransport(session)) {
			if (log.IsDebugEnabled()) {
				log.Debug("doAuth({}) session is not secure", session);
			}
			return false;
		}
		string username = Username;
		bool newPassword = buffer.GetBoolean();
		string password = buffer.GetString();
		if (newPassword) {
			return HandleClientPasswordChangeRequest(buffer, session, username, password, buffer.GetString());
		}
		else {
			return CheckPassword(buffer, session, username, password);
		}
	}

	/*
	 * Invokes the configured {@link PasswordAuthenticator} and returns the result. If
	 * {@link PasswordChangeRequiredException} thrown by the authenticator then
	 * {@link #handleServerPasswordChangeRequest(Buffer, ServerSession, String, String, PasswordChangeRequiredException)}
	 * is invoked
	 *
	 * @param  buffer    The received {@link Buffer} to be re-used if need to send a password change request
	 * @param  session   The {@link ServerSession} through which the request was received
	 * @param  username  The username
	 * @param  password  The password
	 * @return           The authentication result - if {@code null} then exception was handled internally and
	 *                   authentication is still in progress
	 * @throws Exception If internal error during authentication (exception for {@link PasswordChangeRequiredException}
	 *                   which is handled internally)
	 * @see              #handleServerPasswordChangeRequest(Buffer, ServerSession, String, String,
	 *                   PasswordChangeRequiredException)
	 */
	protected internal virtual bool? CheckPassword(Buffer buffer, global::SshdSharp.Server.Session.ServerSession session, string username, string password) {
		bool debugEnabled = log.IsDebugEnabled();
		PasswordAuthenticator auth = session.PasswordAuthenticator;
		if (auth == null) {
			if (debugEnabled) {
				log.Debug("checkPassword({}) no password authenticator", session);
			}
			return false;
		}
		try {
			bool authed;
			try {
				authed = auth.Authenticate(username, password, session);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("checkPassword({}) failed ({}) to consult authenticator: {}", session, e.GetType().GetSimpleName(), e.Message, e);
				throw new RuntimeSshException(e);
			}
			if (debugEnabled) {
				log.Debug("checkPassword({}) authentication result: {}", session, authed);
			}
			return authed;
		}
		catch (PasswordChangeRequiredException e) {
			if (debugEnabled) {
				log.Debug("checkPassword({}) password change required: {}", session, e.Message);
			}
			return HandleServerPasswordChangeRequest(buffer, session, username, password, e);
		}
	}

	/*
	 * Invoked when the client sends a {@code SSH_MSG_USERAUTH_REQUEST} indicating a password change. Throws
	 * {@link UnsupportedOperationException} by default
	 *
	 * @param  buffer      The {@link Buffer} to re-use in order to respond
	 * @param  session     The associated {@link ServerSession}
	 * @param  username    The username
	 * @param  oldPassword The old password
	 * @param  newPassword The new password
	 * @return             Password change and authentication result - {@code null} means authentication incomplete -
	 *                     i.e., handler has sent some extra query.
	 * @throws Exception   If failed to handle the request.
	 */
	protected internal virtual bool? HandleClientPasswordChangeRequest(Buffer buffer, global::SshdSharp.Server.Session.ServerSession session, string username, string oldPassword, string newPassword) {
		bool debugEnabled = log.IsDebugEnabled();
		if (!global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsDataIntegrityAuthenticationTransport(session)) {
			if (debugEnabled) {
				log.Debug("handleClientPasswordChangeRequest({}) session is not validated via MAC", session);
			}
			return false;
		}
		PasswordAuthenticator auth = session.PasswordAuthenticator;
		if (auth == null) {
			if (debugEnabled) {
				log.Debug("handleClientPasswordChangeRequest({}) no password authenticator", session);
			}
			return false;
		}
		return auth.HandleClientPasswordChangeRequest(session, username, oldPassword, newPassword);
	}

	/*
	 * Invoked by {@link #checkPassword(Buffer, ServerSession, String, String)} when a
	 * {@link PasswordChangeRequiredException} was thrown by the authenticator. By default it re-throws the original
	 * exception.
	 *
	 * @param  buffer    The received {@link Buffer} to be re-used if need to send a password change request
	 * @param  session   The {@link ServerSession} through which the request was received
	 * @param  username  The username
	 * @param  password  The (rejected) password
	 * @param  e         The original thrown exception
	 * @return           {@code null} by default to indicate incomplete authentication
	 * @throws Exception If failed to dispatch the message
	 */
	protected internal virtual bool? HandleServerPasswordChangeRequest(Buffer buffer, global::SshdSharp.Server.Session.ServerSession session, string username, string password, PasswordChangeRequiredException e) {
		string prompt = e.Prompt;
		string lang = e.Language;
		if (log.IsDebugEnabled()) {
			log.Debug("handlePasswordChangeRequest({}) password change required - prompt={}, lang={}", session, prompt, lang);
		}
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_PASSWD_CHANGEREQ, GenericUtils.Length(Strings.Chars(prompt)) + GenericUtils.Length(Strings.Chars(lang)) + Integer.SIZE);
		buffer.PutString(prompt);
		buffer.PutString(lang);
		session.WritePacket(buffer);
		return null;
		// authentication incomplete
	}
}
