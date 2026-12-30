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
using ClientSession = SshdSharp.Client.Session.ClientSession;

/*
 * Provides report about the client side public key authentication progress
 *
 * @see    <a href="https://tools.ietf.org/html/rfc4252#section-7">RFC-4252 section 7</a>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PublicKeyAuthenticationReporter {
	/*
	 * Sending the initial request to use public key authentication
	 *
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @param  identity  The {@link KeyPair} identity being attempted - <B>Note:</B> for agent based authentications the
	 *                   private key may be {@code null}
	 * @param  signature The type of signature that is being used
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthenticationAttempt(ClientSession session, string service, KeyPair identity, string signature) {
		// ignored
	}

	/*
	 * Signals end of public key attempts and optionally switching to other authentication methods. <B>Note:</B> neither
	 * {@link #signalAuthenticationSuccess(ClientSession, String, KeyPair) signalAuthenticationSuccess} nor
	 * {@link #signalAuthenticationFailure(ClientSession, String, KeyPair, boolean, List) signalAuthenticationFailure}
	 * are invoked.
	 *
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthenticationExhausted(ClientSession session, string service) {
		// ignored
	}

	/*
	 * A {@link KeyPair} is is present, but is not attempted because no signature factory for it could be found.
	 *
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @param  identity  The {@link KeyPair} identity being skipped - <B>Note:</B> for agent based authentications the
	 *                   private key may be {@code null}
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalIdentitySkipped(ClientSession session, string service, KeyPair identity) {
		// ignored
	}

	/*
	 * Sending the signed response to the server's challenge
	 *
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @param  identity  The {@link KeyPair} identity being attempted - <B>Note:</B> for agent based authentications the
	 *                   private key may be {@code null}
	 * @param  signature The type of signature that is being used
	 * @param  signed    The generated signature data
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalSignatureAttempt(ClientSession session, string service, KeyPair identity, string signature, byte[] signed) {
		// ignored
	}

	/*
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @param  identity  The {@link KeyPair} identity being attempted - <B>Note:</B> for agent based authentications the
	 *                   private key may be {@code null}
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthenticationSuccess(ClientSession session, string service, KeyPair identity) {
		// ignored
	}

	/*
	 * @param  session       The {@link ClientSession}
	 * @param  service       The requesting service name
	 * @param  identity      The {@link KeyPair} identity being attempted - <B>Note:</B> for agent based authentications
	 *                       the private key may be {@code null}
	 * @param  partial       {@code true} if some partial authentication success so far
	 * @param  serverMethods The {@link List} of authentication methods that can continue
	 * @throws Exception     If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthenticationFailure(ClientSession session, string service, KeyPair identity, bool partial, List<string> serverMethods) {
		// ignored
	}
}
