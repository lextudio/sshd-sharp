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
namespace SshdSharp.Client.Auth.Hostbased;

using Sharpen;
using IClientSession = SshdSharp.Client.Session.IClientSession;

/// <summary>Provides report about the client side host-based authentication progress</summary>
/// <seealso href="https://tools.ietf.org/html/rfc4252#section-9"/>
[Sharpen.JavaName("HostBasedAuthenticationReporter")]
public interface IHostBasedAuthenticationReporter {
	/// <summary>Sending the initial request to use host based authentication</summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">The <c>KeyPair</c> identity being attempted</param>
	/// <param name="hostname">The host name value sent to the server</param>
	/// <param name="username">The username value sent to the server</param>
	/// <param name="signature">The signature data that is being sent to the server</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationAttempt(IClientSession session, string service, KeyPair identity, string hostname, string username, byte[] signature) {
		// ignored
	}

	/// <summary>
	/// Signals end of host based attempts and optionally switching to other authentication methods. Note: neither
	/// <see cref="IHostBasedAuthenticationReporter.SignalAuthenticationSuccess">signalAuthenticationSuccess</see>
	/// nor <see cref="IHostBasedAuthenticationReporter.SignalAuthenticationFailure">signalAuthenticationFailure</see> are invoked.
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="hostname">The host name value sent to the server</param>
	/// <param name="username">The username value sent to the server</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationExhausted(IClientSession session, string service, string hostname, string username) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">The <c>KeyPair</c> identity being attempted</param>
	/// <param name="hostname">The host name value sent to the server</param>
	/// <param name="username">The username value sent to the server</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationSuccess(IClientSession session, string service, KeyPair identity, string hostname, string username) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">The <c>KeyPair</c> identity being attempted</param>
	/// <param name="hostname">The host name value sent to the server</param>
	/// <param name="username">The username value sent to the server</param>
	/// <param name="partial"><c>true</c> if some partial authentication success so far</param>
	/// <param name="serverMethods">The <c>List</c> of authentication methods that can continue</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationFailure(IClientSession session, string service, KeyPair identity, string hostname, string username, bool partial, List<string> serverMethods) {
		// ignored
	}
}
