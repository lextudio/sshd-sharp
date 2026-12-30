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
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SshAgent = SshdSharp.Agent.SshAgent;

/*
 * Uses an {@link SshAgent} to generate the identity signature
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KeyAgentIdentity : PublicKeyIdentity {
	private readonly SshAgent agent;

	private readonly KeyPair keyPair;

	private KeyPair resolvedPair;

	private readonly string comment;

	public KeyAgentIdentity(SshAgent agent, PublicKey key, string comment) {
		this.agent = Objects.RequireNonNull<SshAgent>(agent, "No signing agent");
		this.keyPair = new KeyPair(Objects.RequireNonNull<PublicKey>(key, "No public key"), null);
		this.comment = comment;
	}

	public virtual KeyPair GetKeyIdentity() {
		if (resolvedPair == null) {
			resolvedPair = agent.ResolveLocalIdentity(keyPair.GetPublic());
		}
		return (resolvedPair == null) ? keyPair : resolvedPair;
	}

	public virtual string GetComment() {
		return comment;
	}

	public virtual Map.Entry<string, byte[]> Sign(SessionContext session, string algo, byte[] data) {
		KeyPair kp = GetKeyIdentity();
		return agent.Sign(session, kp.GetPublic(), algo, data);
	}

	public override string ToString() {
		KeyPair kp = GetKeyIdentity();
		PublicKey pubKey = kp.GetPublic();
		return this.GetType().GetSimpleName() + "[" + KeyUtils.GetKeyType(pubKey) + "]" + " fingerprint=" + KeyUtils.GetFingerPrint(pubKey) + ", comment=" + GetComment();
	}
}
