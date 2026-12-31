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
using IClientSession = SshdSharp.Client.Session.IClientSession;

/// <summary>Used to inform the about the progress of a password authentication</summary>
/// <seealso href="https://tools.ietf.org/html/rfc4252#section-8"/>
[Sharpen.JavaName("PasswordAuthenticationReporter")]
public interface IPasswordAuthenticationReporter {
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="oldPassword">The password being attempted</param>
	/// <param name="modified"><c>true</c> if this is an attempt due to <c>SSH_MSG_USERAUTH_PASSWD_CHANGEREQ</c></param>
	/// <param name="newPassword">The changed password</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationAttempt(IClientSession session, string service, string oldPassword, bool modified, string newPassword) {
		// ignored
	}

	/// <summary>
	/// Signals end of passwords attempts and optionally switching to other authentication methods. Note: neither
	/// <see cref="IPasswordAuthenticationReporter.SignalAuthenticationSuccess">signalAuthenticationSuccess</see> nor
	/// <see cref="IPasswordAuthenticationReporter.SignalAuthenticationFailure">signalAuthenticationFailure</see>
	/// are invoked.
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationExhausted(IClientSession session, string service) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="password">The password that was attempted</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationSuccess(IClientSession session, string service, string password) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="password">The password that was attempted</param>
	/// <param name="partial"><c>true</c> if some partial authentication success so far</param>
	/// <param name="serverMethods">The <c>List</c> of authentication methods that can continue</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationFailure(IClientSession session, string service, string password, bool partial, List<string> serverMethods) {
		// ignored
	}
}
