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

/// <summary>Implements the server-side &quot;password&quot; authentication mechanism</summary>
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

	/// <summary>
	/// Invokes the configured <see cref="PasswordAuthenticator"/> and returns the result. If
	/// <see cref="PasswordChangeRequiredException"/> thrown by the authenticator then
	/// <see cref="UserAuthPassword.HandleServerPasswordChangeRequest"/>
	/// is invoked
	/// </summary>
	/// <param name="buffer">The received <see cref="Buffer"/> to be re-used if need to send a password change request</param>
	/// <param name="session">
	/// The <see cref="global::SshdSharp.Server.Session.ServerSession"/> through which the request was received
	/// </param>
	/// <param name="username">The username</param>
	/// <param name="password">The password</param>
	/// <returns>
	/// The authentication result - if <c>null</c> then exception was handled internally and
	///                   authentication is still in progress
	/// </returns>
	/// <exception cref="System.Exception">
	/// If internal error during authentication (exception for <see cref="PasswordChangeRequiredException"/>
	///                   which is handled internally)
	/// </exception>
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

	/// <summary>
	/// Invoked when the client sends a <c>SSH_MSG_USERAUTH_REQUEST</c> indicating a password change. Throws
	/// <see cref="System.NotSupportedException"/> by default
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to re-use in order to respond</param>
	/// <param name="session">The associated <see cref="global::SshdSharp.Server.Session.ServerSession"/></param>
	/// <param name="username">The username</param>
	/// <param name="oldPassword">The old password</param>
	/// <param name="newPassword">The new password</param>
	/// <returns>
	/// Password change and authentication result - <c>null</c> means authentication incomplete -
	///                     i.e., handler has sent some extra query.
	/// </returns>
	/// <exception cref="System.Exception">If failed to handle the request.</exception>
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

	/// <summary>
	/// Invoked by <see cref="UserAuthPassword.CheckPassword"/> when a
	/// <see cref="PasswordChangeRequiredException"/> was thrown by the authenticator. By default it re-throws the original
	/// exception.
	/// </summary>
	/// <param name="buffer">The received <see cref="Buffer"/> to be re-used if need to send a password change request</param>
	/// <param name="session">
	/// The <see cref="global::SshdSharp.Server.Session.ServerSession"/> through which the request was received
	/// </param>
	/// <param name="username">The username</param>
	/// <param name="password">The (rejected) password</param>
	/// <param name="e">The original thrown exception</param>
	/// <returns><c>null</c> by default to indicate incomplete authentication</returns>
	/// <exception cref="System.Exception">If failed to dispatch the message</exception>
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
