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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using IClientSession = SshdSharp.Client.Session.IClientSession;

/// <summary>Provides report about the client side public key authentication progress</summary>
/// <seealso href="https://tools.ietf.org/html/rfc4252#section-7"/>
[Sharpen.JavaName("PublicKeyAuthenticationReporter")]
public interface IPublicKeyAuthenticationReporter {
	/// <summary>Sending the initial request to use public key authentication</summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">
	/// The <c>KeyPair</c> identity being attempted - Note: for agent based authentications the
	///                   private key may be <c>null</c>
	/// </param>
	/// <param name="signature">The type of signature that is being used</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationAttempt(IClientSession session, string service, KeyPair identity, string signature) {
		// ignored
	}

	/// <summary>
	/// Signals end of public key attempts and optionally switching to other authentication methods. Note: neither
	/// <see cref="IPublicKeyAuthenticationReporter.SignalAuthenticationSuccess">signalAuthenticationSuccess</see> nor
	/// <see cref="IPublicKeyAuthenticationReporter.SignalAuthenticationFailure">signalAuthenticationFailure</see>
	/// are invoked.
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationExhausted(IClientSession session, string service) {
		// ignored
	}

	/// <summary>
	/// A <c>KeyPair</c> is is present, but is not attempted because no signature factory for it could be found.
	/// </summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">
	/// The <c>KeyPair</c> identity being skipped - Note: for agent based authentications the
	///                   private key may be <c>null</c>
	/// </param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalIdentitySkipped(IClientSession session, string service, KeyPair identity) {
		// ignored
	}

	/// <summary>Sending the signed response to the server's challenge</summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">
	/// The <c>KeyPair</c> identity being attempted - Note: for agent based authentications the
	///                   private key may be <c>null</c>
	/// </param>
	/// <param name="signature">The type of signature that is being used</param>
	/// <param name="signed">The generated signature data</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalSignatureAttempt(IClientSession session, string service, KeyPair identity, string signature, byte[] signed) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">
	/// The <c>KeyPair</c> identity being attempted - Note: for agent based authentications the
	///                   private key may be <c>null</c>
	/// </param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationSuccess(IClientSession session, string service, KeyPair identity) {
		// ignored
	}

	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="identity">
	/// The <c>KeyPair</c> identity being attempted - Note: for agent based authentications
	///                       the private key may be <c>null</c>
	/// </param>
	/// <param name="partial"><c>true</c> if some partial authentication success so far</param>
	/// <param name="serverMethods">The <c>List</c> of authentication methods that can continue</param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthenticationFailure(IClientSession session, string service, KeyPair identity, bool partial, List<string> serverMethods) {
		// ignored
	}
}
