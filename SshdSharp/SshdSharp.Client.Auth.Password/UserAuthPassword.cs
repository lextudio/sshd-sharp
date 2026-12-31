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
namespace SshdSharp.Client.Auth.Password;

using Sharpen;
using AbstractUserAuth = SshdSharp.Client.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;

/// <summary>Implements the client-side &quot;password&quot; authentication mechanism</summary>
public class UserAuthPassword : AbstractUserAuth, UserAuth {
	public const string NAME = "password";

	private Iterator<string> passwords;

	private string current;

	private int maxAttempts;

	private int nOfAttempts;

	public UserAuthPassword() : base(NAME) {
	}

	public override void Init(global::SshdSharp.Client.Session.ClientSession session, string service) {
		base.Init(session, service);
		passwords = global::SshdSharp.Client.Session.ClientSession.PasswordIteratorOf(session);
		maxAttempts = JavaMath.Max(1, CoreModuleProperties.PASSWORD_PROMPTS.GetRequired(session).Value);
	}

	protected internal override bool SendAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service) {
		if (!global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsSecureAuthenticationTransport(session)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendAuthDataRequest({})[{}] session is not secure", session, service);
			}
			return false;
		}
		current = ResolveAttemptedPassword(session, service);
		if (current == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("resolveAttemptedPassword({})[{}] no more passwords to send", session, service);
			}
			PasswordAuthenticationReporter reporter = session.PasswordAuthenticationReporter;
			if (reporter != null) {
				reporter.SignalAuthenticationExhausted(session, service);
			}
			return false;
		}
		string username = session.Username;
		int length = username.Length + service.Length + GenericUtils.Length(Strings.Chars(Name)) + current.Length + Integer.SIZE;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, length);
		SendPassword(buffer, session, current, current);
		return true;
	}

	protected internal virtual string ResolveAttemptedPassword(global::SshdSharp.Client.Session.ClientSession session, string service) {
		if ((passwords != null) && passwords.HasNext()) {
			return passwords.Next();
		}
		nOfAttempts++;
		if (nOfAttempts > maxAttempts) {
			if (log.IsDebugEnabled()) {
				log.Debug("resolveAttemptedPassword({})[{}] aborting after {} interactive attempts", session, service, maxAttempts);
			}
			return null;
		}
		UserInteraction ui = session.UserInteraction;
		if ((ui == null) || (!ui.IsInteractionAllowed(session))) {
			return null;
		}
		return ui.ResolveAuthPasswordAttempt(session);
	}

	protected internal override bool ProcessAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		int cmd = buffer.GetUByte();
		if (cmd != (sbyte)SshConstants.SSH_MSG_USERAUTH_PASSWD_CHANGEREQ) {
			throw new System.InvalidOperationException("processAuthDataRequest(" + session + ")[" + service + "]" + " received unknown packet: cmd=" + SshConstants.GetCommandMessageName(cmd));
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (!global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsSecureAuthenticationTransport(session)) {
			if (debugEnabled) {
				log.Debug("processAuthDataRequest({})[{}] session is not secure", session, service);
			}
			return false;
		}
		if (!global::SshdSharp.Common.Auth.UserAuthMethodFactory.IsDataIntegrityAuthenticationTransport(session)) {
			if (debugEnabled) {
				log.Debug("processAuthDataRequest({})[{}] session is not validated via MAC", session, service);
			}
			return false;
		}
		string prompt = buffer.GetString();
		string lang = buffer.GetString();
		UserInteraction ui = session.UserInteraction;
		bool interactive;
		string password;
		try {
			interactive = (ui != null) && ui.IsInteractionAllowed(session);
			password = interactive ? ui.GetUpdatedPassword(session, prompt, lang) : null;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("processAuthDataRequest({})[{}] failed ({}) to consult interaction: {}", session, service, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (interactive) {
			if (GenericUtils.IsEmpty(Strings.Chars(password))) {
				if (debugEnabled) {
					log.Debug("processAuthDataRequest({})[{}] No updated password for prompt={}, lang={}", session, service, prompt, lang);
				}
				return false;
			}
			else {
				SendPassword(buffer, session, password, password);
				return true;
			}
		}
		if (debugEnabled) {
			log.Debug("processAuthDataRequest({})[{}] no UI for password change request for prompt={}, lang={}", session, service, prompt, lang);
		}
		return false;
	}

	/// <summary>
	/// Sends the password via a <c>SSH_MSG_USERAUTH_REQUEST</c> message. If old and new password are not the same then
	/// it requests a password modification from the server (which may be denied if the server does not support this
	/// feature).
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to re-use for sending the message</param>
	/// <param name="session">The target <see cref="global::SshdSharp.Client.Session.ClientSession"/></param>
	/// <param name="oldPassword">The previous password</param>
	/// <param name="newPassword">The new password</param>
	/// <returns>
	/// An <see cref="IoWriteFuture"/> that can be used to wait and check on the success/failure of the
	///                     request packet being sent
	/// </returns>
	/// <exception cref="System.Exception">If failed to send the message.</exception>
	protected internal virtual IoWriteFuture SendPassword(Buffer buffer, global::SshdSharp.Client.Session.ClientSession session, string oldPassword, string newPassword) {
		string username = session.Username;
		string service = Service;
		string name = Name;
		bool modified = !Objects.Equals(oldPassword, newPassword);
		if (log.IsDebugEnabled()) {
			log.Debug("sendPassword({})[{}] send SSH_MSG_USERAUTH_REQUEST for {} - modified={}", session, service, name, modified);
		}
		int length = GenericUtils.Length(Strings.Chars(username)) + GenericUtils.Length(Strings.Chars(service)) + GenericUtils.Length(Strings.Chars(name)) + GenericUtils.Length(Strings.Chars(oldPassword)) + (modified ? GenericUtils.Length(Strings.Chars(newPassword)) : 0) + Long.SIZE;
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, length);
		buffer.PutString(username);
		buffer.PutString(service);
		buffer.PutString(name);
		buffer.PutBoolean(modified);
		// see RFC-4252 section 8
		buffer.PutString(oldPassword);
		if (modified) {
			buffer.PutString(newPassword);
		}
		PasswordAuthenticationReporter reporter = session.PasswordAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationAttempt(session, service, oldPassword, modified, newPassword);
		}
		return session.WritePacket(buffer);
	}

	public virtual void SignalAuthMethodSuccess(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		PasswordAuthenticationReporter reporter = session.PasswordAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationSuccess(session, service, current);
		}
	}

	public virtual void SignalAuthMethodFailure(global::SshdSharp.Client.Session.ClientSession session, string service, bool partial, List<string> serverMethods, Buffer buffer) {
		PasswordAuthenticationReporter reporter = session.PasswordAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationFailure(session, service, current, partial, serverMethods);
		}
	}
}
