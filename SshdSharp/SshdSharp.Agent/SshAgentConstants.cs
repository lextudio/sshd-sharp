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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.agent">OpenSSH agent protocol</A>
 */
public sealed class SshAgentConstants {
	// Generic replies from agent to client
	public const byte SSH_AGENT_FAILURE = 5;

	public const byte SSH_AGENT_SUCCESS = 6;

	// Replies from agent to client for protocol 1 key operations
	public const byte SSH_AGENT_RSA_IDENTITIES_ANSWER = 2;

	public const byte SSH_AGENT_RSA_RESPONSE = 4;

	// Requests from client to agent for protocol 1 key operations
	public const byte SSH_AGENTC_REQUEST_RSA_IDENTITIES = 1;

	public const byte SSH_AGENTC_RSA_CHALLENGE = 3;

	public const byte SSH_AGENTC_ADD_RSA_IDENTITY = 7;

	public const byte SSH_AGENTC_REMOVE_RSA_IDENTITY = 8;

	public const byte SSH_AGENTC_REMOVE_ALL_RSA_IDENTITIES = 9;

	public const byte SSH_AGENTC_ADD_RSA_ID_CONSTRAINED = 24;

	// Requests from client to agent for protocol 2 key operations
	public const byte SSH2_AGENTC_REQUEST_IDENTITIES = 11;

	public const byte SSH2_AGENTC_SIGN_REQUEST = 13;

	public const byte SSH2_AGENTC_ADD_IDENTITY = 17;

	public const byte SSH2_AGENTC_REMOVE_IDENTITY = 18;

	public const byte SSH2_AGENTC_REMOVE_ALL_IDENTITIES = 19;

	public const byte SSH2_AGENTC_ADD_ID_CONSTRAINED = 25;

	// Key-type independent requests from client to agent
	public const byte SSH_AGENTC_ADD_SMARTCARD_KEY = 20;

	public const byte SSH_AGENTC_REMOVE_SMARTCARD_KEY = 21;

	public const byte SSH_AGENTC_LOCK = 22;

	public const byte SSH_AGENTC_UNLOCK = 23;

	public const byte SSH_AGENTC_ADD_SMARTCARD_KEY_CONSTRAINED = 26;

	public const byte SSH2_AGENT_FAILURE = 30;

	// Replies from agent to client for protocol 2 key operations
	public const byte SSH2_AGENT_IDENTITIES_ANSWER = 12;

	public const byte SSH2_AGENT_SIGN_RESPONSE = 14;

	// OpenSSH key constraint identifiers
	public const byte SSH_AGENT_CONSTRAIN_LIFETIME = 1;

	public const byte SSH_AGENT_CONSTRAIN_CONFIRM = 2;

	public const byte SSH_AGENT_CONSTRAIN_EXTENSION = unchecked((byte)(0xFF));

	// Packet types defined by IETF (https://tools.ietf.org/html/draft-ietf-secsh-agent-02)
	// Messages sent by the client
	public const int SSH_AGENT_LIST_KEYS = 204;

	public const int SSH_AGENT_PRIVATE_KEY_OP = 205;

	// Messages sent by the agent
	public const byte SSH_AGENT_KEY_LIST = 104;

	public const byte SSH_AGENT_OPERATION_COMPLETE = 105;

	private SshAgentConstants() {
		throw new System.NotSupportedException("N/A instance");
	}

	internal sealed class LazyMessagesMapHolder {
		internal static readonly Map<int?, string> MESSAGES_MAP = LoggingUtils.GenerateMnemonicMap(typeof(SshAgentConstants), new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return !name.StartsWithOrdinal("SSH_AGENT_CONSTRAIN") && (name.StartsWithOrdinal("SSH_AGENT") || name.StartsWithOrdinal("SSH2_AGENT"));
		}));

		internal LazyMessagesMapHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/*
	 * Converts a command value to a user-friendly name
	 *
	 * @param  cmd The command value
	 * @return     The user-friendly name - if not one of the defined {@code SSH2_AGENT} values then returns the string
	 *             representation of the command's value
	 */
	public static string GetCommandMessageName(int cmd) {
		string name = SshAgentConstants.LazyMessagesMapHolder.MESSAGES_MAP.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}
}
