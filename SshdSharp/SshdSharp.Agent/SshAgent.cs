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
namespace SshdSharp.Agent;

using Sharpen;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>SSH key agent server</summary>
[Sharpen.JavaName("SshAgent")]
public interface ISshAgent : Channel {
	[Sharpen.JavaName("SSH_AUTHSOCKET_ENV_NAME")] public const string SshAuthsocketEnvName = "SSH_AUTH_SOCK";

	Iterable<Map.Entry<PublicKey, string>> GetIdentities();

	/// <param name="session">The current <see cref="ISessionContext"/></param>
	/// <param name="key">The <c>PublicKey</c> to use for signing</param>
	/// <param name="algo">
	/// Recommended signature algorithm - if <c>null</c>/empty then one will be selected based on
	///                     the key type and/or signature factories. Note: even if specific algorithm specified,
	///                     the implementation may disregard and choose another
	/// </param>
	/// <param name="data">Data to sign</param>
	/// <returns>used algorithm + signed data - using the identity</returns>
	/// <exception cref="System.IO.IOException">If failed to sign</exception>
	Map.Entry<string, byte[]> Sign(ISessionContext session, PublicKey key, string algo, byte[] data);

	/// <summary>Used for reporting client-side public key authentication via agent</summary>
	/// <param name="key">The <c>PublicKey</c> that is going to be used</param>
	/// <returns>The <c>KeyPair</c> identity for it - if available - <c>null</c> otherwise</returns>
	KeyPair ResolveLocalIdentity(PublicKey key) {
		return null;
	}

	/// <summary>Adds a key to the agent.</summary>
	/// <param name="key"><c>KeyPair</c> to add</param>
	/// <param name="comment">to associate with the key</param>
	/// <param name="constraints"><see cref="SshAgentKeyConstraint"/>s for this key to pass on to the agent</param>
	/// <exception cref="System.IO.IOException">
	/// if an error in the communication with the agent occurred, or the agent did not return a reply
	///                     indicating successful addition of the key
	/// </exception>
	void AddIdentity(KeyPair key, string comment, params SshAgentKeyConstraint[] constraints);

	void RemoveIdentity(PublicKey key);

	void RemoveAllIdentities();
}
