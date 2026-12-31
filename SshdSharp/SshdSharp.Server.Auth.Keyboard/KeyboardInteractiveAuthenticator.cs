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
using IServerSession = SshdSharp.Server.Session.IServerSession;

/// <summary>
/// Provides pluggable authentication using the &quot;keyboard-interactive&quot; method as specified by
/// RFC-4256?
/// </summary>
[Sharpen.JavaName("KeyboardInteractiveAuthenticator")]
public interface IKeyboardInteractiveAuthenticator {
	internal sealed class KeyboardInteractiveAuthenticator_1 : IKeyboardInteractiveAuthenticator {
		internal KeyboardInteractiveAuthenticator_1() {
		}

		public InteractiveChallenge GenerateChallenge(IServerSession session, string username, string lang, string subMethods) {
			return null;
		}

		public bool Authenticate(IServerSession session, string username, List<string> responses) {
			return false;
		}

		public override string ToString() {
			return "NONE";
		}
	}

	/// <summary>An authenticator that rejects any attempt to use it</summary>
	[Sharpen.JavaName("NONE")] public static readonly IKeyboardInteractiveAuthenticator None = new KeyboardInteractiveAuthenticator_1();

	/// <summary>Generates the interactive &quot;challenge&quot; to send to the client</summary>
	/// <param name="session">The <see cref="IServerSession"/> through which the request was received</param>
	/// <param name="username">The username</param>
	/// <param name="lang">The language tag</param>
	/// <param name="subMethods">Sub-methods hints sent by the client</param>
	/// <returns>
	/// The <see cref="InteractiveChallenge"/> - if <c>null</c> then authentication attempt via
	///                    &quot;keyboard-interactive&quot; method is rejected
	/// </returns>
	/// <exception cref="System.Exception">If unable to generate the challenge</exception>
	InteractiveChallenge GenerateChallenge(IServerSession session, string username, string lang, string subMethods);

	/// <summary>Called to authenticate the response to the challenge(s) sent previously</summary>
	/// <param name="session">The <see cref="IServerSession"/> through which the response was received</param>
	/// <param name="username">The username</param>
	/// <param name="responses">
	/// The received responses - Note: it is up to the authenticator to make sure that the
	///                   number of responses matches the number of prompts sent in the initial challenge. The
	///                   order of the responses matches the order of the prompts sent to the client
	/// </param>
	/// <returns><c>true</c> if responses have been validated</returns>
	/// <exception cref="System.Exception">if bad responses and server should terminate the connection</exception>
	bool Authenticate(IServerSession session, string username, List<string> responses);
}
