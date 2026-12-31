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

public sealed class SshAgentConstants {
	// Generic replies from agent to client
	[Sharpen.JavaName("SSH_AGENT_FAILURE")] public const byte SshAgentFailure = 5;

	[Sharpen.JavaName("SSH_AGENT_SUCCESS")] public const byte SshAgentSuccess = 6;

	// Replies from agent to client for protocol 1 key operations
	[Sharpen.JavaName("SSH_AGENT_RSA_IDENTITIES_ANSWER")] public const byte SshAgentRsaIdentitiesAnswer = 2;

	[Sharpen.JavaName("SSH_AGENT_RSA_RESPONSE")] public const byte SshAgentRsaResponse = 4;

	// Requests from client to agent for protocol 1 key operations
	[Sharpen.JavaName("SSH_AGENTC_REQUEST_RSA_IDENTITIES")] public const byte SshAgentcRequestRsaIdentities = 1;

	[Sharpen.JavaName("SSH_AGENTC_RSA_CHALLENGE")] public const byte SshAgentcRsaChallenge = 3;

	[Sharpen.JavaName("SSH_AGENTC_ADD_RSA_IDENTITY")] public const byte SshAgentcAddRsaIdentity = 7;

	[Sharpen.JavaName("SSH_AGENTC_REMOVE_RSA_IDENTITY")] public const byte SshAgentcRemoveRsaIdentity = 8;

	[Sharpen.JavaName("SSH_AGENTC_REMOVE_ALL_RSA_IDENTITIES")] public const byte SshAgentcRemoveAllRsaIdentities = 9;

	[Sharpen.JavaName("SSH_AGENTC_ADD_RSA_ID_CONSTRAINED")] public const byte SshAgentcAddRsaIdConstrained = 24;

	// Requests from client to agent for protocol 2 key operations
	[Sharpen.JavaName("SSH2_AGENTC_REQUEST_IDENTITIES")] public const byte Ssh2AgentcRequestIdentities = 11;

	[Sharpen.JavaName("SSH2_AGENTC_SIGN_REQUEST")] public const byte Ssh2AgentcSignRequest = 13;

	[Sharpen.JavaName("SSH2_AGENTC_ADD_IDENTITY")] public const byte Ssh2AgentcAddIdentity = 17;

	[Sharpen.JavaName("SSH2_AGENTC_REMOVE_IDENTITY")] public const byte Ssh2AgentcRemoveIdentity = 18;

	[Sharpen.JavaName("SSH2_AGENTC_REMOVE_ALL_IDENTITIES")] public const byte Ssh2AgentcRemoveAllIdentities = 19;

	[Sharpen.JavaName("SSH2_AGENTC_ADD_ID_CONSTRAINED")] public const byte Ssh2AgentcAddIdConstrained = 25;

	// Key-type independent requests from client to agent
	[Sharpen.JavaName("SSH_AGENTC_ADD_SMARTCARD_KEY")] public const byte SshAgentcAddSmartcardKey = 20;

	[Sharpen.JavaName("SSH_AGENTC_REMOVE_SMARTCARD_KEY")] public const byte SshAgentcRemoveSmartcardKey = 21;

	[Sharpen.JavaName("SSH_AGENTC_LOCK")] public const byte SshAgentcLock = 22;

	[Sharpen.JavaName("SSH_AGENTC_UNLOCK")] public const byte SshAgentcUnlock = 23;

	[Sharpen.JavaName("SSH_AGENTC_ADD_SMARTCARD_KEY_CONSTRAINED")] public const byte SshAgentcAddSmartcardKeyConstrained = 26;

	[Sharpen.JavaName("SSH2_AGENT_FAILURE")] public const byte Ssh2AgentFailure = 30;

	// Replies from agent to client for protocol 2 key operations
	[Sharpen.JavaName("SSH2_AGENT_IDENTITIES_ANSWER")] public const byte Ssh2AgentIdentitiesAnswer = 12;

	[Sharpen.JavaName("SSH2_AGENT_SIGN_RESPONSE")] public const byte Ssh2AgentSignResponse = 14;

	// OpenSSH key constraint identifiers
	[Sharpen.JavaName("SSH_AGENT_CONSTRAIN_LIFETIME")] public const byte SshAgentConstrainLifetime = 1;

	[Sharpen.JavaName("SSH_AGENT_CONSTRAIN_CONFIRM")] public const byte SshAgentConstrainConfirm = 2;

	[Sharpen.JavaName("SSH_AGENT_CONSTRAIN_EXTENSION")] public const byte SshAgentConstrainExtension = unchecked((byte)(0xFF));

	// Packet types defined by IETF (https://tools.ietf.org/html/draft-ietf-secsh-agent-02)
	// Messages sent by the client
	[Sharpen.JavaName("SSH_AGENT_LIST_KEYS")] public const int SshAgentListKeys = 204;

	[Sharpen.JavaName("SSH_AGENT_PRIVATE_KEY_OP")] public const int SshAgentPrivateKeyOp = 205;

	// Messages sent by the agent
	[Sharpen.JavaName("SSH_AGENT_KEY_LIST")] public const byte SshAgentKeyList = 104;

	[Sharpen.JavaName("SSH_AGENT_OPERATION_COMPLETE")] public const byte SshAgentOperationComplete = 105;

	private SshAgentConstants() {
		throw new System.NotSupportedException("N/A instance");
	}

	internal sealed class LazyMessagesMapHolder {
		[Sharpen.JavaName("MESSAGES_MAP")] internal static readonly Map<int?, string> MessagesMap = LoggingUtils.GenerateMnemonicMap(typeof(SshAgentConstants), new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return !name.StartsWithOrdinal("SSH_AGENT_CONSTRAIN") && (name.StartsWithOrdinal("SSH_AGENT") || name.StartsWithOrdinal("SSH2_AGENT"));
		}));

		internal LazyMessagesMapHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts a command value to a user-friendly name</summary>
	/// <param name="cmd">The command value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH2_AGENT</c> values then returns the string
	///             representation of the command's value
	/// </returns>
	public static string GetCommandMessageName(int cmd) {
		string name = SshAgentConstants.LazyMessagesMapHolder.MessagesMap.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}
}
