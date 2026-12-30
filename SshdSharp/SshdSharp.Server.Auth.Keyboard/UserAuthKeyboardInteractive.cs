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
namespace SshdSharp.Server.Auth.Keyboard;

using Sharpen;
using AbstractUserAuth = SshdSharp.Server.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;

/*
 * Issue a &quot;keyboard-interactive&quot; command according to
 * <A HREF="https://tools.ietf.org/html/rfc4256">RFC4256</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthKeyboardInteractive : AbstractUserAuth {
	public const string NAME = "keyboard-interactive";

	private int numberOfPrompts = -1;

	public UserAuthKeyboardInteractive() : base(NAME) {
	}

	public override bool? DoAuth(Buffer buffer, bool init) {
		ServerSession session = GetServerSession();
		string username = GetUsername();
		KeyboardInteractiveAuthenticator auth = session.GetKeyboardInteractiveAuthenticator();
		if (init) {
			return DoInitialAuth(session, username, auth, buffer);
		}
		else {
			return DoValidateAuthResponse(session, username, auth, buffer);
		}
	}

	protected internal virtual bool? DoInitialAuth(ServerSession session, string username, KeyboardInteractiveAuthenticator auth, Buffer buffer) {
		string lang = buffer.GetString();
		string subMethods = buffer.GetString();
		bool debugEnabled = log.IsDebugEnabled();
		if (auth == null) {
			if (debugEnabled) {
				log.Debug("doAuth({}@{})[methods={}, lang={}] - no interactive authenticator to generate challenge", username, session, subMethods, lang);
			}
			return false;
		}
		InteractiveChallenge challenge;
		try {
			challenge = auth.GenerateChallenge(session, username, lang, subMethods);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("doAuth({}@{}) failed ({}) to generate authenticator challenge: {}", username, session, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (challenge == null) {
			if (debugEnabled) {
				log.Debug("doAuth({}@{})[methods={}, lang={}] - no interactive challenge generated", username, session, subMethods, lang);
			}
			return false;
		}
		if (debugEnabled) {
			log.Debug("doAuth({}@{})[methods={}, lang={}] challenge name={}, instruction={}, lang={}, num. prompts={}", username, session, subMethods, lang, challenge.GetInteractionName(), challenge.GetInteractionInstruction(), challenge.GetLanguageTag(), GenericUtils.Size(challenge.GetPrompts()));
		}
		numberOfPrompts = challenge.GetPrompts().Size();
		// Prompt for password
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_INFO_REQUEST);
		challenge.Append<Buffer>(buffer);
		session.WritePacket(buffer);
		return null;
	}

	protected internal virtual bool? DoValidateAuthResponse(ServerSession session, string username, KeyboardInteractiveAuthenticator auth, Buffer buffer) {
		int cmd = buffer.GetUByte();
		if (cmd != (sbyte)SshConstants.SSH_MSG_USERAUTH_INFO_RESPONSE) {
			throw new SshException("Received unexpected message: " + SshConstants.GetCommandMessageName(cmd));
		}
		int num = buffer.GetInt();
		if (num != numberOfPrompts) {
			// RFC 4256: if the num-responses field does not match the num-prompts field in the request message, the
			// server MUST send a failure message.
			return false;
		}
		List<string> responses = (num <= 0) ? Collections.EmptyList<string>() : new ArrayList<string>(num);
		for (int index = 1; index <= num; index++) {
			string value = buffer.GetString();
			responses.Add(value);
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (auth == null) {
			if (debugEnabled) {
				log.Debug("doAuth({}@{}) no interactive authenticator to validate {} responses", username, session, num);
			}
			return false;
		}
		bool authed;
		try {
			authed = auth.Authenticate(session, username, responses);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("doAuth({}@{}) failed ({}) to consult authenticator: {}", username, session, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) authenticate {} responses result: {}", username, session, num, authed);
		}
		return authed;
	}
}
