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
namespace SshdSharp.Client.Auth.Keyboard;

using Sharpen;
using AbstractUserAuth = SshdSharp.Client.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * Manages a &quot;keyboard-interactive&quot; exchange according to
 * <A HREF="https://tools.ietf.org/html/rfc4256">RFC4256</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthKeyboardInteractive : AbstractUserAuth {
	public const string NAME = "keyboard-interactive";

	// Still way too high to be practical (typical servers send maybe 1 to 3 challenges), but high enough to allow even
	// really esoteric use cases while being low enough to be very comfortably able to allocate the arrays for the
	// prompts and echo flags.
	private const int MAX_PROMPTS = 100;

	private readonly AtomicBoolean requestPending = new AtomicBoolean(false);

	private Iterator<string> passwords;

	private int maxAttempts;

	private int nOfAttempts;

	private bool wasChallenged;

	private bool withUserInteraction;

	public UserAuthKeyboardInteractive() : base(NAME) {
	}

	public override void Init(global::SshdSharp.Client.Session.ClientSession session, string service) {
		base.Init(session, service);
		passwords = global::SshdSharp.Client.Session.ClientSession.PasswordIteratorOf(session);
		maxAttempts = JavaMath.Max(1, CoreModuleProperties.PASSWORD_PROMPTS.GetRequired(session).Value);
		nOfAttempts = 0;
		wasChallenged = false;
		withUserInteraction = false;
	}

	protected internal override bool SendAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service) {
		string name = Name;
		bool debugEnabled = log.IsDebugEnabled();
		if (requestPending.Get()) {
			if (debugEnabled) {
				log.Debug("sendAuthDataRequest({})[{}] no reply for previous request for {}", session, service, name);
			}
			return false;
		}
		nOfAttempts++;
		if (wasChallenged && !withUserInteraction) {
			// We did increment on the previous attempt, but then had no user interaction for the challenge(s). The
			// count is one too high.
			nOfAttempts--;
		}
		wasChallenged = false;
		withUserInteraction = false;
		if (!VerifyTrialsCount(session, service, (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST, nOfAttempts, maxAttempts)) {
			return false;
		}
		string username = session.Username;
		string lang = GetExchangeLanguageTag(session);
		string subMethods = GetExchangeSubMethods(session);
		if (debugEnabled) {
			log.Debug("sendAuthDataRequest({})[{}] send SSH_MSG_USERAUTH_REQUEST for {}: lang={}, methods={}", session, service, name, lang, subMethods);
		}
		int length = username.Length + service.Length + name.Length + GenericUtils.Length(Strings.Chars(lang)) + GenericUtils.Length(Strings.Chars(subMethods)) + Long.SIZE;
		// A bit extra for the length
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, length);
		buffer.PutString(username);
		buffer.PutString(service);
		buffer.PutString(name);
		buffer.PutString(lang);
		buffer.PutString(subMethods);
		requestPending.Set(true);
		session.WritePacket(buffer);
		return true;
	}

	protected internal override bool ProcessAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		int cmd = buffer.GetUByte();
		if (cmd != (sbyte)SshConstants.SSH_MSG_USERAUTH_INFO_REQUEST) {
			throw new System.InvalidOperationException("processAuthDataRequest(" + session + ")[" + service + "]" + " received unknown packet: cmd=" + SshConstants.GetCommandMessageName(cmd));
		}
		requestPending.Set(false);
		string name = buffer.GetString();
		string instruction = buffer.GetString();
		string lang = buffer.GetString();
		int num = buffer.GetInt();
		// Minimum length for one prompt is 6 bytes: 4 bytes string length of the prompt and at least one byte of data,
		// plus one byte for the echo boolean.
		int maxPrompts = buffer.Available() / 6;
		// Now maxPrompts can still be rather large (roughly 43690 -- we accept SSH packets up to 256kB). That many
		// prompts make no sense.
		maxPrompts = JavaMath.Min(maxPrompts, MAX_PROMPTS);
		// Protect against malicious or corrupted packets
		if ((num < 0) || (num > maxPrompts)) {
			log.Warn("processAuthDataRequest({})[{}] illogical challenges count ({}) for name={}, instruction={}", session, service, num, name, instruction);
			return false;
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("processAuthDataRequest({})[{}] SSH_MSG_USERAUTH_INFO_REQUEST name={}, instruction={}, language={}, num-prompts={}", session, service, name, instruction, lang, num);
		}
		string[] prompt = (num > 0) ? new string[num] : GenericUtils.EMPTY_STRING_ARRAY;
		bool[] echo = (num > 0) ? new bool[num] : GenericUtils.EMPTY_BOOLEAN_ARRAY;
		bool traceEnabled = log.IsTraceEnabled();
		for (int i = 0; i < num; i++) {
			// TODO according to RFC4256: "The prompt field(s) MUST NOT be empty strings."
			prompt[i] = buffer.GetString();
			echo[i] = buffer.GetBoolean();
			if (traceEnabled) {
				log.Trace("processAuthDataRequest({})[{}]({}) {}/{}: echo={}, prompt={}", session, service, name, i + 1, num, echo[i], prompt[i]);
			}
		}
		if (buffer.Available() > 0) {
			log.Warn("processAuthDataRequest({})[{}] {} trailing garbage bytes at end of SSH_MSG_USERAUTH_INFO_REQUEST", session, service, num, buffer.Available());
			return false;
		}
		string[] rep = GetUserResponses(name, instruction, lang, prompt, echo);
		if (rep == null) {
			if (debugEnabled) {
				log.Debug("processAuthDataRequest({})[{}] no responses for {}", session, service, name);
			}
			return false;
		}
		/*
		 * According to RFC4256:
		 *
		 * If the num-responses field does not match the num-prompts field in the request message, the server MUST send
		 * a failure message.
		 *
		 * However it is the server's (!) responsibility to fail, so we only warn...
		 */
		if (num != rep.Length) {
			log.Warn("processAuthDataRequest({})[{}] Mismatched prompts ({}) vs. responses count ({})", session, service, num, rep.Length);
		}
		int numResponses = rep.Length;
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_INFO_RESPONSE, numResponses * Long.SIZE + Byte.SIZE);
		buffer.PutUInt(numResponses);
		for (int index = 0; index < numResponses; index++) {
			string r = rep[index];
			if (traceEnabled) {
				log.Trace("processAuthDataRequest({})[{}] response #{}: {}", session, service, index + 1, (index < num && echo[index]) ? r : "(hidden)");
			}
			buffer.PutString(r);
		}
		session.WritePacket(buffer);
		return true;
	}

	protected internal virtual string GetExchangeLanguageTag(global::SshdSharp.Client.Session.ClientSession session) {
		return CoreModuleProperties.INTERACTIVE_LANGUAGE_TAG.GetRequired(session);
	}

	protected internal virtual string GetExchangeSubMethods(global::SshdSharp.Client.Session.ClientSession session) {
		return CoreModuleProperties.INTERACTIVE_SUBMETHODS.GetRequired(session);
	}

	protected internal virtual string GetCurrentPasswordCandidate() {
		if ((passwords != null) && passwords.HasNext()) {
			return passwords.Next();
		}
		else {
			return null;
		}
	}

	protected internal virtual bool VerifyTrialsCount(global::SshdSharp.Client.Session.ClientSession session, string service, int cmd, int nbTrials, int maxAllowed) {
		if (log.IsDebugEnabled()) {
			log.Debug("verifyTrialsCount({})[{}] cmd={} - {} out of {}", session, service, GetAuthCommandName(cmd), nbTrials, maxAllowed);
		}
		return nbTrials <= maxAllowed;
	}

	/*
	 * @param  name        The interaction name - may be empty
	 * @param  instruction The instruction - may be empty
	 * @param  lang        The language tag - may be empty
	 * @param  prompt      The prompts - may be empty
	 * @param  echo        Whether to echo the response for the prompt or not - same length as the prompts
	 * @return             The response for each prompt - if {@code null} then the assumption is that some internal
	 *                     error occurred and no response is sent. <B>Note:</B> according to
	 *                     <A HREF="https://tools.ietf.org/html/rfc4256">RFC4256</A> the number of responses should be
	 *                     <U>exactly</U> the same as the number of prompts. However, since it is the <U>server's</U>
	 *                     responsibility to enforce this we do not validate the response (other than logging it as a
	 *                     warning...)
	 */
	protected internal virtual string[] GetUserResponses(string name, string instruction, string lang, string[] prompt, bool[] echo) {
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		int num = GenericUtils.Length<string>(prompt);
		bool debugEnabled = log.IsDebugEnabled();
		/*
		 * According to RFC 4256 - section 3.4
		 *
		 * In the case that the server sends a `0' num-prompts field in the request message, the client MUST send a
		 * response message with a `0' num-responses field to complete the exchange.
		 */
		if (num == 0) {
			if (debugEnabled) {
				log.Debug("getUserResponses({}) no prompts for interaction={}", session, name);
			}
			return GenericUtils.EMPTY_STRING_ARRAY;
		}
		wasChallenged = true;
		if (PropertyResolverUtils.GetBooleanProperty(session, UserInteraction.AUTO_DETECT_PASSWORD_PROMPT, UserInteraction.DEFAULT_AUTO_DETECT_PASSWORD_PROMPT)) {
			string candidate = GetCurrentPasswordCandidate();
			if (UseCurrentPassword(session, candidate, name, instruction, lang, prompt, echo)) {
				if (debugEnabled) {
					log.Debug("getUserResponses({}) use password candidate for interaction={}", session, name);
				}
				return new string[] { candidate };
			}
		}
		withUserInteraction = true;
		UserInteraction ui = session.UserInteraction;
		try {
			if ((ui != null) && ui.IsInteractionAllowed(session)) {
				return ui.Interactive(session, name, instruction, lang, prompt, echo);
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("getUserResponses({}) failed ({}) to consult interaction: {}", session, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (debugEnabled) {
			log.Debug("getUserResponses({}) no user interaction for name={}", session, name);
		}
		return null;
	}

	/*
	 * Checks if we have a candidate password and <U>exactly one</U> prompt is requested with no echo, and the prompt
	 * matches a configurable pattern.
	 *
	 * @param  session     The {@link ClientSession} through which the request is received
	 * @param  password    The current password candidate to use
	 * @param  name        The service name
	 * @param  instruction The request instruction
	 * @param  lang        The reported language tag
	 * @param  prompt      The requested prompts
	 * @param  echo        The matching prompts echo flags
	 * @return             Whether to use the password candidate as reply to the prompts
	 * @see                UserInteraction#INTERACTIVE_PASSWORD_PROMPT INTERACTIVE_PASSWORD_PROMPT
	 * @see                UserInteraction#CHECK_INTERACTIVE_PASSWORD_DELIM CHECK_INTERACTIVE_PASSWORD_DELIM
	 */
	protected internal virtual bool UseCurrentPassword(global::SshdSharp.Client.Session.ClientSession session, string password, string name, string instruction, string lang, string[] prompt, bool[] echo) {
		int num = GenericUtils.Length<string>(prompt);
		if ((num != 1) || (password == null) || echo[0]) {
			return false;
		}
		// check if prompt is something like "XXX password YYY:"
		string value = GenericUtils.TrimToEmpty(prompt[0]);
		// Don't care about the case
		value = value.ToLowerCase();
		string promptList = PropertyResolverUtils.GetStringProperty(session, UserInteraction.INTERACTIVE_PASSWORD_PROMPT, UserInteraction.DEFAULT_INTERACTIVE_PASSWORD_PROMPT);
		int passPos = UserInteraction.FindPromptComponentLastPosition(value, promptList);
		if (passPos < 0) {
			// no password keyword in prompt
			return false;
		}
		string delimList = PropertyResolverUtils.GetStringProperty(session, UserInteraction.CHECK_INTERACTIVE_PASSWORD_DELIM, UserInteraction.DEFAULT_CHECK_INTERACTIVE_PASSWORD_DELIM);
		if (PropertyResolverUtils.IsNoneValue(delimList)) {
			return true;
		}
		int sepPos = UserInteraction.FindPromptComponentLastPosition(value, delimList);
		if (sepPos < passPos) {
			return false;
		}
		return true;
	}

	public static string GetAuthCommandName(int cmd) {
		switch (cmd) {
		case (sbyte)SshConstants.SSH_MSG_USERAUTH_REQUEST:
			return "SSH_MSG_USERAUTH_REQUEST";
		case (sbyte)SshConstants.SSH_MSG_USERAUTH_INFO_REQUEST:
			return "SSH_MSG_USERAUTH_INFO_REQUEST";
		default:
			return SshConstants.GetCommandMessageName(cmd);
		}
	}
}
