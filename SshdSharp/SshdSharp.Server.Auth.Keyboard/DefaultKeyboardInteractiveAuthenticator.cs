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
using IPasswordAuthenticator = SshdSharp.Server.Auth.Password.IPasswordAuthenticator;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshException = SshdSharp.Common.SshException;

/// <summary>
/// Provides a default implementation for <see cref="IKeyboardInteractiveAuthenticator"/> where it prompts for the password.
/// </summary>
public class DefaultKeyboardInteractiveAuthenticator : AbstractLoggingBean, IKeyboardInteractiveAuthenticator {
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultKeyboardInteractiveAuthenticator Instance = new DefaultKeyboardInteractiveAuthenticator();

	public DefaultKeyboardInteractiveAuthenticator() {
	}

	public virtual InteractiveChallenge GenerateChallenge(IServerSession session, string username, string lang, string subMethods) {
		IPasswordAuthenticator auth = session.PasswordAuthenticator;
		if (auth == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("generateChallenge({})[{}] no password authenticator", session, username);
			}
			return null;
		}
		InteractiveChallenge challenge = new InteractiveChallenge();
		challenge.InteractionName = GetInteractionName(session);
		challenge.InteractionInstruction = GetInteractionInstruction(session);
		challenge.LanguageTag = GetInteractionLanguage(session);
		challenge.AddPrompt(GetInteractionPrompt(session), IsInteractionPromptEchoEnabled(session));
		return challenge;
	}

	public virtual bool Authenticate(IServerSession session, string username, List<string> responses) {
		IPasswordAuthenticator auth = session.PasswordAuthenticator;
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

	protected internal virtual string GetInteractionName(IServerSession session) {
		return CoreModuleProperties.KbServerInteractiveName.GetRequired(session);
	}

	protected internal virtual string GetInteractionInstruction(IServerSession session) {
		return CoreModuleProperties.KbServerInteractiveInstruction.GetRequired(session);
	}

	protected internal virtual string GetInteractionLanguage(IServerSession session) {
		return CoreModuleProperties.KbServerInteractiveLang.GetRequired(session);
	}

	protected internal virtual string GetInteractionPrompt(IServerSession session) {
		return CoreModuleProperties.KbServerInteractivePrompt.GetRequired(session);
	}

	protected internal virtual bool IsInteractionPromptEchoEnabled(IServerSession session) {
		return CoreModuleProperties.KbServerInteractiveEchoPrompt.GetRequired(session).Value;
	}
}
