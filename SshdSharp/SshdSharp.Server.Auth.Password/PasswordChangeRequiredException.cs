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

/*
 * A special exception that can be thrown by the {@link PasswordAuthenticator} to indicate that the password requires
 * changing or is not strong enough.
 *
 * @see    <A HREF="https://tools.ietf.org/html/rfc4252#section-8">RFC-4252 section 8 -
 *         SSH_MSG_USERAUTH_PASSWD_CHANGEREQ</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PasswordChangeRequiredException : Sharpen.RuntimeException {
	private readonly string prompt;

	private readonly string lang;

	public PasswordChangeRequiredException(string message, string prompt, string lang) : this(message, prompt, lang, null) {
	}

	public PasswordChangeRequiredException(System.Exception cause, string prompt, string lang) : this(cause.Message, prompt, lang, cause) {
	}

	public PasswordChangeRequiredException(string message, string prompt, string lang, System.Exception cause) : base(message, cause) {
		this.prompt = prompt;
		this.lang = lang;
	}

	/*
	 * @return The prompt to show to the user - may be {@code null}/empty
	 */
	public string GetPrompt() {
		return prompt;
	}

	/*
	 * @return The language code for the prompt - may be {@code null}/empty
	 */
	public string GetLanguage() {
		return lang;
	}
}
