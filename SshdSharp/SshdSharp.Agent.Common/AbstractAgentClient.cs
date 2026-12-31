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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentConstants = SshdSharp.Agent.SshAgentConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractAgentClient : AbstractLoggingBean {
	private readonly Buffer buffer = new ByteArrayBuffer();

	private readonly SshAgent agent;

	protected internal AbstractAgentClient(SshAgent agent) {
		this.agent = agent;
	}

	public virtual void MessageReceived(Buffer message) {
		lock (this) {
			buffer.PutBuffer(message);
			int avail = buffer.Available();
			if (avail < 4) {
				if (log.IsTraceEnabled()) {
					log.Trace("Received message total length ({}) below minimum ({})", avail, 4);
				}
				return;
			}
			int rpos = buffer.Rpos();
			int len = buffer.GetInt();
			// Protect against malicious or corrupted packets
			if (len < 0) {
				throw new StreamCorruptedException("Illogical message length: " + len);
			}
			buffer.Rpos(rpos);
			avail = buffer.Available();
			if (avail < (len + 4)) {
				if (log.IsTraceEnabled()) {
					log.Trace("Received request length ({}) below minimum ({})", avail, len + 4);
				}
				return;
			}
			Buffer rep = new ByteArrayBuffer();
			rep.PutUInt(0L);
			rep.Rpos(rep.Wpos());
			Buffer req = new ByteArrayBuffer(buffer.GetBytes());
			int cmd = -1;
			try {
				cmd = req.GetUByte();
				Process(cmd, req, rep);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Debug("Failed ({}) to handle command={}: {}", e.GetType().GetSimpleName(), cmd, e.Message, e);
				rep.Clear();
				rep.PutUInt(0L);
				rep.Rpos(rep.Wpos());
				rep.PutUInt(1L);
				rep.PutByte(SshAgentConstants.SSH2_AGENT_FAILURE);
			}
			Reply(Prepare(rep));
		}
	}

	protected internal virtual void Process(int cmd, Buffer req, Buffer rep) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("process(cmd={})", SshAgentConstants.GetCommandMessageName(cmd));
		}
		switch (cmd) {
		case (sbyte)SshAgentConstants.SSH2_AGENTC_REQUEST_IDENTITIES:
			{
				Iterable<Map.Entry<PublicKey, string>> ids = agent.GetIdentities();
				Collection<Map.Entry<PublicKey, string>> keys;
				if (ids is Collection<Map.Entry<PublicKey, string>>) {
					keys = (Collection<Map.Entry<PublicKey, string>>)(object)ids;
				}
				else {
					Collection<Map.Entry<PublicKey, string>> c = new LinkedList<Map.Entry<PublicKey, string>>();
					foreach (Map.Entry<PublicKey, string> i in ids) {
						c.Add(i);
					}
					keys = c;
				}
				rep.PutByte(SshAgentConstants.SSH2_AGENT_IDENTITIES_ANSWER);
				rep.PutUInt(keys.Size());
				foreach (Map.Entry<PublicKey, string> key in keys) {
					rep.PutPublicKey(key.GetKey());
					rep.PutString(key.GetValue());
				}
				break;
			}
		case (sbyte)SshAgentConstants.SSH2_AGENTC_SIGN_REQUEST:
			{
				PublicKey signingKey = req.GetPublicKey();
				byte[] data = req.GetBytes();
				int flags = req.GetInt();
				if (debugEnabled) {
					log.Debug("SSH2_AGENTC_SIGN_REQUEST key={}, flags=0x{}, data={}", signingKey.GetAlgorithm(), Integer.ToHexString(flags), BufferUtils.ToHex(':', data));
				}
				string keyType = ValidateUtils.CheckNotNullAndNotEmpty(KeyUtils.GetKeyType(signingKey), "Cannot resolve key type of %s", signingKey.GetType().GetSimpleName());
				string signatureAlgorithm = keyType;
				if (KeyPairProvider.SSH_RSA.Equals(keyType)) {
					switch (flags) {
					case 4:
						signatureAlgorithm = KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS;
						break;
					case 2:
						signatureAlgorithm = KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS;
						break;
					case 0:
						break;
					default:
						throw new System.ArgumentException("SSH2_AGENTC_SIGN_REQUEST: Unknown flag value 0x" + Integer.ToHexString(flags) + ", only 0, 2, or 4 are allowed.");
					}
				}
				Map.Entry<string, byte[]> result = agent.Sign(null, signingKey, signatureAlgorithm, data);
				string algo = result.GetKey();
				byte[] signature = result.GetValue();
				Buffer sig = new ByteArrayBuffer(algo.Length + signature.Length + Long.SIZE, false);
				sig.PutString(algo);
				if (signingKey is global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>) {
					sig.PutRawBytes(signature);
				}
				else {
					sig.PutBytes(signature);
				}
				rep.PutByte(SshAgentConstants.SSH2_AGENT_SIGN_RESPONSE);
				rep.PutBytes(sig.Array(), sig.Rpos(), sig.Available());
				break;
			}
		case (sbyte)SshAgentConstants.SSH2_AGENTC_ADD_IDENTITY:
			{
				KeyPair keyToAdd = req.GetKeyPair();
				string comment = req.GetString();
				if (debugEnabled) {
					log.Debug("SSH2_AGENTC_ADD_IDENTITY comment={}", comment);
				}
				agent.AddIdentity(keyToAdd, comment);
				rep.PutByte(SshAgentConstants.SSH_AGENT_SUCCESS);
				break;
			}
		case (sbyte)SshAgentConstants.SSH2_AGENTC_REMOVE_IDENTITY:
			{
				PublicKey keyToRemove = req.GetPublicKey();
				if (debugEnabled) {
					log.Debug("SSH2_AGENTC_REMOVE_IDENTITY {}", keyToRemove.GetType().GetSimpleName());
				}
				agent.RemoveIdentity(keyToRemove);
				rep.PutByte(SshAgentConstants.SSH_AGENT_SUCCESS);
				break;
			}
		case (sbyte)SshAgentConstants.SSH2_AGENTC_REMOVE_ALL_IDENTITIES:
			agent.RemoveAllIdentities();
			rep.PutByte(SshAgentConstants.SSH_AGENT_SUCCESS);
			break;
		default:
			if (debugEnabled) {
				log.Debug("Unknown command: {}", SshAgentConstants.GetCommandMessageName(cmd));
			}
			rep.PutByte(SshAgentConstants.SSH2_AGENT_FAILURE);
			break;
		}
	}

	protected internal virtual Buffer Prepare(Buffer buf) {
		int len = buf.Available();
		int rpos = buf.Rpos();
		int wpos = buf.Wpos();
		buf.Rpos(rpos - 4);
		buf.Wpos(rpos - 4);
		buf.PutUInt(len);
		buf.Wpos(wpos);
		return buf;
	}

	protected internal abstract void Reply(Buffer buf);
}
