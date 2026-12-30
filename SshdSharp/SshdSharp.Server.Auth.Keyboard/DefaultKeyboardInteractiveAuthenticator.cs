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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PasswordAuthenticator = SshdSharp.Server.Auth.Password.PasswordAuthenticator;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using SshException = SshdSharp.Common.SshException;

/*
 * Provides a default implementation for {@link KeyboardInteractiveAuthenticator} where it prompts for the password.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultKeyboardInteractiveAuthenticator : AbstractLoggingBean, KeyboardInteractiveAuthenticator {
	public static readonly DefaultKeyboardInteractiveAuthenticator INSTANCE = new DefaultKeyboardInteractiveAuthenticator();

	public DefaultKeyboardInteractiveAuthenticator() {
	}

	public virtual InteractiveChallenge GenerateChallenge(ServerSession session, string username, string lang, string subMethods) {
		PasswordAuthenticator auth = session.GetPasswordAuthenticator();
		if (auth == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("generateChallenge({})[{}] no password authenticator", session, username);
			}
			return null;
		}
		InteractiveChallenge challenge = new InteractiveChallenge();
		challenge.SetInteractionName(GetInteractionName(session));
		challenge.SetInteractionInstruction(GetInteractionInstruction(session));
		challenge.SetLanguageTag(GetInteractionLanguage(session));
		challenge.AddPrompt(GetInteractionPrompt(session), IsInteractionPromptEchoEnabled(session));
		return challenge;
	}

	public virtual bool Authenticate(ServerSession session, string username, List<string> responses) {
		PasswordAuthenticator auth = session.GetPasswordAuthenticator();
		if (auth == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("authenticate({})[{}] no password authenticator", session, username);
			}
			return false;
		}
		int numResp = GenericUtils.Size(responses);
		if (numResp != 1) {
			throw new SshException("Mismatched number of responses");
		}
		try {
			return auth.Authenticate(username, responses.Get(0), session);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("authenticate({})[{}] failed ({}) to consult password authenticator: {}", session, username, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
	}

	protected internal virtual string GetInteractionName(ServerSession session) {
		return CoreModuleProperties.KB_SERVER_INTERACTIVE_NAME.GetRequired(session);
	}

	protected internal virtual string GetInteractionInstruction(ServerSession session) {
		return CoreModuleProperties.KB_SERVER_INTERACTIVE_INSTRUCTION.GetRequired(session);
	}

	protected internal virtual string GetInteractionLanguage(ServerSession session) {
		return CoreModuleProperties.KB_SERVER_INTERACTIVE_LANG.GetRequired(session);
	}

	protected internal virtual string GetInteractionPrompt(ServerSession session) {
		return CoreModuleProperties.KB_SERVER_INTERACTIVE_PROMPT.GetRequired(session);
	}

	protected internal virtual bool IsInteractionPromptEchoEnabled(ServerSession session) {
		return CoreModuleProperties.KB_SERVER_INTERACTIVE_ECHO_PROMPT.GetRequired(session).Value;
	}
}
