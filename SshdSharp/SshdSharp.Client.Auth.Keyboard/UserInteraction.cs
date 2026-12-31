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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IClientSession = SshdSharp.Client.Session.IClientSession;

/// <summary>Interface used by the ssh client to communicate with the end user.</summary>
/// <seealso href="https://tools.ietf.org/html/rfc4256"/>
[Sharpen.JavaName("UserInteraction")]
public interface IUserInteraction {
	/// <summary>Whether to auto-detect password challenge prompt</summary>
	/// <seealso cref="IUserInteraction.InteractivePasswordPrompt"/>
	/// <seealso cref="IUserInteraction.CheckInteractivePasswordDelim"/>
	[Sharpen.JavaName("AUTO_DETECT_PASSWORD_PROMPT")] public const string AutoDetectPasswordPrompt = "user-interaction-auto-detect-password-prompt";

	/// <summary>Default value for <c>#AUTO_DETECT_PASSWORD_PROMPT</c></summary>
	[Sharpen.JavaName("DEFAULT_AUTO_DETECT_PASSWORD_PROMPT")] public const bool DefaultAutoDetectPasswordPrompt = true;

	/// <summary>
	/// Comma separated list of values used to detect request for a password in interactive mode. Note: the
	/// matched prompt is assumed to be lowercase.
	/// </summary>
	[Sharpen.JavaName("INTERACTIVE_PASSWORD_PROMPT")] public const string InteractivePasswordPrompt = "user-interaction-password-prompt";

	/// <summary>Default value for <c>#INTERACTIVE_PASSWORD_PROMPT</c></summary>
	[Sharpen.JavaName("DEFAULT_INTERACTIVE_PASSWORD_PROMPT")] public const string DefaultInteractivePasswordPrompt = "password";

	/// <summary>
	/// If password prompt detected then check it ends with any of the comma separated list of these values. Use
	/// &quot;none&quot; to disable this extra check. Note: the matched prompt is assumed to be lowercase.
	/// </summary>
	[Sharpen.JavaName("CHECK_INTERACTIVE_PASSWORD_DELIM")] public const string CheckInteractivePasswordDelim = "user-interaction-check-password-delimiter";

	/// <summary>Default value of <c>#CHECK_INTERACTIVE_PASSWORD_DELIM</c></summary>
	[Sharpen.JavaName("DEFAULT_CHECK_INTERACTIVE_PASSWORD_DELIM")] public const string DefaultCheckInteractivePasswordDelim = ":";

	internal sealed class UserInteraction_1 : IUserInteraction {
		internal UserInteraction_1() {
		}

		public bool IsInteractionAllowed(IClientSession session) {
			return false;
		}

		public string[] Interactive(IClientSession session, string name, string instruction, string lang, string[] prompt, bool[] echo) {
			throw new System.InvalidOperationException("interactive(" + session + ")[" + name + "] unexpected call");
		}

		public string GetUpdatedPassword(IClientSession session, string prompt, string lang) {
			throw new System.InvalidOperationException("getUpdatedPassword(" + session + ")[" + prompt + "] unexpected call");
		}

		public override string ToString() {
			return "NONE";
		}
	}

	/// <summary>
	/// A useful &quot;placeholder&quot; that indicates that no interaction is expected. Note: throws
	/// <see cref="System.InvalidOperationException"/> is any of the interaction methods is called
	/// </summary>
	[Sharpen.JavaName("NONE")] public static readonly IUserInteraction None = new UserInteraction_1();

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <returns><c>true</c> if user interaction allowed for this session (default)</returns>
	bool IsInteractionAllowed(IClientSession session) {
		return true;
	}

	/// <summary>Called if the server sent any extra information beyond the standard version line</summary>
	/// <param name="session">The <see cref="IClientSession"/> through which this information was received</param>
	/// <param name="lines">The sent extra lines - without the server version</param>
	void ServerVersionInfo(IClientSession session, List<string> lines) {
		// do nothing
	}

	/// <summary>Displays the welcome banner to the user.</summary>
	/// <param name="session">The <see cref="IClientSession"/> through which the banner was received</param>
	/// <param name="banner">The welcome banner</param>
	/// <param name="lang">The banner language code - may be empty</param>
	void Welcome(IClientSession session, string banner, string lang) {
		// do nothing
	}

	/// <summary>
	/// Invoked when &quot;keyboard-interactive&quot; authentication mechanism is used in order to provide responses for
	/// the server's challenges (a.k.a. prompts)
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/> through which the request was received</param>
	/// <param name="name">The interaction name (may be empty)</param>
	/// <param name="instruction">The instruction (may be empty)</param>
	/// <param name="lang">The language for the data (may be empty)</param>
	/// <param name="prompt">The prompts to be displayed (may be empty)</param>
	/// <param name="echo">For each prompt whether to echo the user's response</param>
	/// <returns>
	/// The replies - Note: the protocol states that the number of replies should be
	///                     exactly the same as the number of prompts, however we do not enforce it since it is
	///                     defined as the server's job to check and manage this violation.
	/// </returns>
	string[] Interactive(IClientSession session, string name, string instruction, string lang, string[] prompt, bool[] echo);

	/// <summary>
	/// Invoked when the server returns an <c>SSH_MSG_USERAUTH_PASSWD_CHANGEREQ</c> response indicating that the
	/// password should be changed - e.g., expired or not strong enough (as per the server's policy).
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/> through which the request was received</param>
	/// <param name="prompt">The server's prompt (may be empty)</param>
	/// <param name="lang">The prompt's language (may be empty)</param>
	/// <returns>
	/// The password to use - if <c>null</c>/empty then no updated password was provided - thus failing
	///                 the authentication via passwords (Note: authentication might still succeed via some other
	///                 means - be it other passwords, public keys, etc...)
	/// </returns>
	string GetUpdatedPassword(IClientSession session, string prompt, string lang);

	/// <summary>Invoked during password authentication when no more pre-registered passwords are available</summary>
	/// <param name="session">The <see cref="IClientSession"/> through which the request was received</param>
	/// <returns>The password to use - <c>null</c> signals no more passwords available</returns>
	/// <exception cref="System.Exception">if failed to handle the request - Note: may cause session termination</exception>
	string ResolveAuthPasswordAttempt(IClientSession session) {
		return null;
	}

	/// <summary>Invoked during public key authentication when no more pre-registered keys are available</summary>
	/// <param name="session">The <see cref="IClientSession"/> through which the request was received</param>
	/// <returns>The <c>KeyPair</c> to use - <c>null</c> signals no more keys available</returns>
	/// <exception cref="System.Exception">if failed to handle the request - Note: may cause session termination</exception>
	KeyPair ResolveAuthPublicKeyIdentityAttempt(IClientSession session) {
		return null;
	}

	/// <param name="prompt">The user interaction prompt</param>
	/// <param name="tokensList">A comma-separated list of tokens whose last index is prompt is sought.</param>
	/// <returns>The position of any token in the prompt - negative if not found</returns>
	public static int FindPromptComponentLastPosition(string prompt, string tokensList) {
		if (GenericUtils.IsEmpty(Strings.Chars(prompt)) || GenericUtils.IsEmpty(Strings.Chars(tokensList))) {
			return -1;
		}
		string[] tokens = GenericUtils.Split(tokensList, ',');
		foreach (string t in tokens) {
			int pos = prompt.LastIndexOfOrdinal(t);
			if (pos >= 0) {
				return pos;
			}
		}
		return -1;
	}
}
