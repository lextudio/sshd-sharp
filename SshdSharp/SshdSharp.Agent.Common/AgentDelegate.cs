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
namespace SshdSharp.Agent.Common;

using Sharpen;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using SshAgentKeyConstraint = SshdSharp.Agent.SshAgentKeyConstraint;

public class AgentDelegate : ISshAgent {
	private readonly ISshAgent agent;

	public AgentDelegate(ISshAgent agent) {
		this.agent = agent;
	}

	public virtual bool IsOpen() {
		return agent.IsOpen();
	}

	public virtual void Close() {
		// ignored
	}

	public virtual Iterable<Map.Entry<PublicKey, string>> GetIdentities() {
		return agent.GetIdentities();
	}

	public virtual Map.Entry<string, byte[]> Sign(ISessionContext session, PublicKey key, string algo, byte[] data) {
		return agent.Sign(session, key, algo, data);
	}

	public virtual void AddIdentity(KeyPair key, string comment, params SshAgentKeyConstraint[] constraints) {
		agent.AddIdentity(key, comment, constraints);
	}

	public virtual void RemoveIdentity(PublicKey key) {
		agent.RemoveIdentity(key);
	}

	public virtual void RemoveAllIdentities() {
		agent.RemoveAllIdentities();
	}
}
