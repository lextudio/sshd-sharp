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
namespace SshdSharp.Common.Session;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IService = SshdSharp.Common.IService;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using TimeoutIndicator = SshdSharp.Common.Session.Helpers.TimeoutIndicator;

/// <summary>
/// Invoked when the internal session code decides it should disconnect a session due to some consideration. Usually
/// allows intervening in the decision and even canceling it.
/// </summary>
[Sharpen.JavaName("SessionDisconnectHandler")]
public interface ISessionDisconnectHandler {
	/// <summary>Invoked when an internal timeout has expired (e.g., authentication, idle).</summary>
	/// <param name="session">The session whose timeout has expired</param>
	/// <param name="timeoutStatus">The expired timeout</param>
	/// <returns>
	/// <c>true</c> if expired timeout should be reset (i.e., no disconnect). If <c>false</c>
	///                       then session will disconnect due to the expired timeout
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to handle the event</exception>
	bool HandleTimeoutDisconnectReason(ISession session, TimeoutIndicator timeoutStatus) {
		return false;
	}

	/// <summary>
	/// Called to inform that the maximum allowed concurrent sessions threshold has been exceeded. Note: when
	/// handler is invoked the session is not yet marked as having been authenticated, nor has the authentication success
	/// been acknowledged to the peer.
	/// </summary>
	/// <param name="session">The session that caused the excess</param>
	/// <param name="service">The <see cref="IService"/> instance through which the request was received</param>
	/// <param name="username">The authenticated username that is associated with the session.</param>
	/// <param name="currentSessionCount">The current sessions count</param>
	/// <param name="maxSessionCount">The maximum allowed sessions count</param>
	/// <returns>
	/// <c>true</c> if accept the exceeding session regardless of the threshold. If
	///                             <c>false</c> then exceeding session will be disconnected
	/// </returns>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event, Note: choosing to ignore this disconnect reason
	///                             does not reset the current concurrent sessions counter in any way - i.e., the handler
	///                             will be re-invoked every time the threshold is exceeded.
	/// </exception>
	/// <seealso cref="CoreModuleProperties.MaxConcurrentSessions"/>
	bool HandleSessionsCountDisconnectReason(ISession session, IService service, string username, int currentSessionCount, int maxSessionCount) {
		return false;
	}

	/// <summary>
	/// Invoked when a request has been made related to an unknown SSH service as described in
	/// RFC 4253 - section 10.
	/// </summary>
	/// <param name="session">The session through which the command was received</param>
	/// <param name="cmd">The service related command</param>
	/// <param name="serviceName">The service name</param>
	/// <param name="buffer">Any extra data received in the packet containing the request</param>
	/// <returns><c>true</c> if disregard the request (e.g., the handler handled it)</returns>
	/// <exception cref="System.IO.IOException">If failed to handle the request</exception>
	bool HandleUnsupportedServiceDisconnectReason(ISession session, int cmd, string serviceName, Buffer buffer) {
		return false;
	}

	/// <summary>Invoked if the number of authentication attempts exceeded the maximum allowed</summary>
	/// <param name="session">The session being authenticated</param>
	/// <param name="service">The <see cref="IService"/> instance through which the request was received</param>
	/// <param name="serviceName">The authentication service name</param>
	/// <param name="method">The authentication method name</param>
	/// <param name="user">The authentication username</param>
	/// <param name="currentAuthCount">The authentication attempt count</param>
	/// <param name="maxAuthCount">The maximum allowed attempts</param>
	/// <returns>
	/// <c>true</c> if OK to ignore the exceeded attempt count and allow more attempts.
	///                          Note: choosing to ignore this disconnect reason does not reset the current count
	///                          - i.e., it will be re-invoked on the next attempt.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to handle the event</exception>
	bool HandleAuthCountDisconnectReason(ISession session, IService service, string serviceName, string method, string user, int currentAuthCount, int maxAuthCount) {
		return false;
	}

	/// <summary>Invoked if the authentication parameters changed in mid-authentication process.</summary>
	/// <param name="session">The session being authenticated</param>
	/// <param name="service">The <see cref="IService"/> instance through which the request was received</param>
	/// <param name="authUser">The original username being authenticated</param>
	/// <param name="username">The requested username</param>
	/// <param name="authService">The original authentication service name</param>
	/// <param name="serviceName">The requested service name</param>
	/// <returns><c>true</c> if OK to ignore the change</returns>
	/// <exception cref="System.IO.IOException">If failed to handle the event</exception>
	bool HandleAuthParamsDisconnectReason(ISession session, IService service, string authUser, string username, string authService, string serviceName) {
		return false;
	}

	/// <summary>
	/// Invoked if after KEX negotiation parameters resolved one of the options violates some internal constraint (e.g.,
	/// cannot negotiate a value, or RFC 8308 - section
	/// 2.2).
	/// </summary>
	/// <param name="session">The session where the violation occurred</param>
	/// <param name="c2sOptions">The client options</param>
	/// <param name="s2cOptions">The server options</param>
	/// <param name="negotiatedGuess">The negotiated KEX options</param>
	/// <param name="option">The violating <see cref="KexProposalOption"/></param>
	/// <returns><c>true</c> if disregard the violation - if <c>false</c> then session will disconnect</returns>
	/// <exception cref="System.IO.IOException">if attempted to exchange some packets to fix the situation</exception>
	bool HandleKexDisconnectReason(ISession session, Map<KexProposalOption, string> c2sOptions, Map<KexProposalOption, string> s2cOptions, Map<KexProposalOption, string> negotiatedGuess, KexProposalOption option) {
		if (KexProposalOption.S2clang.Equals(option) || KexProposalOption.C2slang.Equals(option)) {
			return true;
			// OK if cannot agree on a language
		}
		return false;
	}
}
