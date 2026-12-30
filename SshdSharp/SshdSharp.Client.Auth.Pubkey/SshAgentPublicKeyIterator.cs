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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SshAgent = SshdSharp.Agent.SshAgent;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SshAgentPublicKeyIterator : AbstractKeyPairIterator<KeyAgentIdentity> {
	private readonly SshAgent agent;

	private readonly Iterator<Map.Entry<PublicKey, string>> keys;

	public SshAgentPublicKeyIterator(ClientSession session, SshAgent agent) : base(session) {
		this.agent = Objects.RequireNonNull<SshAgent>(agent, "No agent");
		keys = GenericUtils.IteratorOf<Map.Entry<PublicKey, string>>(agent.GetIdentities());
	}

	public override bool HasNext() {
		return (keys != null) && keys.HasNext();
	}

	public override KeyAgentIdentity Next() {
		Map.Entry<PublicKey, string> kp = keys.Next();
		return new KeyAgentIdentity(agent, kp.GetKey(), kp.GetValue());
	}
}
