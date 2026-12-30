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
using BufferException = SshdSharp.Common.Util.Buffer.BufferException;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ExecutorServiceCarrier = SshdSharp.Common.Util.Threads.ExecutorServiceCarrier;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentConstants = SshdSharp.Agent.SshAgentConstants;
using SshAgentKeyConstraint = SshdSharp.Agent.SshAgentKeyConstraint;
using SshException = SshdSharp.Common.SshException;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractAgentProxy : AbstractLoggingBean, SshAgent, ExecutorServiceCarrier {
	private CloseableExecutorService executor;

	private string channelType = CoreModuleProperties.AGENT_FORWARDING_TYPE_OPENSSH;

	protected internal AbstractAgentProxy(CloseableExecutorService executorService) {
		executor = executorService;
	}

	public virtual string GetChannelType() {
		return channelType;
	}

	public virtual void SetChannelType(string channelType) {
		this.channelType = channelType;
	}

	public virtual CloseableExecutorService GetExecutorService() {
		return executor;
	}

	public virtual Iterable<Map.Entry<PublicKey, string>> GetIdentities() {
		int cmd = (sbyte)SshAgentConstants.SSH2_AGENTC_REQUEST_IDENTITIES;
		int okcmd = (sbyte)SshAgentConstants.SSH2_AGENT_IDENTITIES_ANSWER;
		if (CoreModuleProperties.AGENT_FORWARDING_TYPE_IETF.Equals(channelType)) {
			cmd = SshAgentConstants.SSH_AGENT_LIST_KEYS;
			okcmd = (sbyte)SshAgentConstants.SSH_AGENT_KEY_LIST;
		}
		Buffer buffer = CreateBuffer((byte)cmd, 1);
		buffer = Request(Prepare(buffer));
		int type = buffer.GetUByte();
		if (type != okcmd) {
			throw new SshException("Bad agent identities answer: " + SshAgentConstants.GetCommandMessageName(type));
		}
		int nbIdentities = buffer.GetInt();
		// TODO make the maximum a Property
		if ((nbIdentities < 0) || (nbIdentities > 1024)) {
			throw new SshException("Illogical identities count: " + nbIdentities);
		}
		List<AbstractMap.SimpleImmutableEntry<PublicKey, string>> keys = new ArrayList<AbstractMap.SimpleImmutableEntry<PublicKey, string>>(nbIdentities);
		bool debugEnabled = log.IsDebugEnabled();
		for (int i = 0; i < nbIdentities; i++) {
			PublicKey key = null;
			string error = null;
			try {
				key = buffer.GetPublicKey();
			}
			catch (SshException e) {
				error = e.Message;
			}
			string comment = buffer.GetString();
			if (key == null) {
				if (log.IsTraceEnabled()) {
					log.Trace("getIdentities() ignoring an unknown key type; comment={}; error={}", comment, error);
				}
			}
			else {
				if (debugEnabled) {
					log.Debug("getIdentities() key type={}, comment={}, fingerprint={}", KeyUtils.GetKeyType(key), comment, KeyUtils.GetFingerPrint(key));
				}
				keys.Add(new AbstractMap.SimpleImmutableEntry<PublicKey, string>(key, comment));
			}
		}
		return keys;
	}

	public virtual Map.Entry<string, byte[]> Sign(SessionContext session, PublicKey key, string algo, byte[] data) {
		int cmd = (sbyte)SshAgentConstants.SSH2_AGENTC_SIGN_REQUEST;
		int okcmd = (sbyte)SshAgentConstants.SSH2_AGENT_SIGN_RESPONSE;
		if (CoreModuleProperties.AGENT_FORWARDING_TYPE_IETF.Equals(channelType)) {
			cmd = SshAgentConstants.SSH_AGENT_PRIVATE_KEY_OP;
			okcmd = (sbyte)SshAgentConstants.SSH_AGENT_OPERATION_COMPLETE;
		}
		Buffer buffer = CreateBuffer((byte)cmd);
		string keyType = KeyUtils.GetKeyType(key);
		int flags = 0;
		if (CoreModuleProperties.AGENT_FORWARDING_TYPE_IETF.Equals(channelType)) {
			buffer.PutString("sign");
		}
		else {
			string signatureAlgorithm;
			if (!GenericUtils.IsEmpty(Strings.Chars(algo))) {
				if (!KeyUtils.GetCanonicalKeyType(algo).Equals(keyType)) {
					throw new System.ArgumentException("Bad signing request: signature algorithm '" + algo + "' not applicable to '" + keyType + "' key");
				}
				signatureAlgorithm = algo;
			}
			else {
				signatureAlgorithm = keyType;
			}
			switch (signatureAlgorithm) {
			case KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS:
			case KeyUtils.RSA_SHA512_CERT_TYPE_ALIAS:
				flags = 4;
				break;
			case KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS:
			case KeyUtils.RSA_SHA256_CERT_TYPE_ALIAS:
				flags = 2;
				break;
			default:
				break;
			}
		}
		buffer.PutPublicKey(key);
		buffer.PutBytes(data);
		buffer.PutInt(flags);
		buffer = Request(Prepare(buffer));
		int responseType = buffer.GetUByte();
		if (responseType != okcmd) {
			throw new SshException("Bad signing response type: " + SshAgentConstants.GetCommandMessageName(responseType));
		}
		byte[] signature = buffer.GetBytes();
		bool debugEnabled = log.IsDebugEnabled();
		if (CoreModuleProperties.AGENT_FORWARDING_TYPE_IETF.Equals(channelType)) {
			if (debugEnabled) {
				log.Debug("sign({}/{})[{}] : {}", algo, keyType, KeyUtils.GetFingerPrint(key), BufferUtils.ToHex(':', signature));
			}
			return new AbstractMap.SimpleImmutableEntry<string, byte[]>(keyType, signature);
		}
		else {
			Buffer buf = new ByteArrayBuffer(signature);
			string algorithm = buf.GetString();
			if (key is global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>) {
				signature = GetSecurityKeySignature(buf);
			}
			else {
				signature = buf.GetBytes();
				if (buf.Available() > 0) {
					throw new SshException("Trailing garbage in signing response, got " + buf.Available() + " extra bytes");
				}
			}
			if (debugEnabled) {
				log.Debug("sign({}/{})[{}] {}: {}", algo, keyType, KeyUtils.GetFingerPrint(key), algorithm, BufferUtils.ToHex(':', signature));
			}
			return new AbstractMap.SimpleImmutableEntry<string, byte[]>(algorithm, signature);
		}
	}

	private static byte[] GetSecurityKeySignature(Buffer buf) {
		byte[] signature = buf.GetCompactData();
		Buffer verifier = new ByteArrayBuffer(signature);
		try {
			verifier.GetBytes();
			verifier.GetByte();
			verifier.GetUInt();
		}
		catch (BufferException e) {
			throw new SshException("Signing response too short", e);
		}
		if (verifier.Available() > 0) {
			throw new SshException("Trailing garbage in signing response, got " + verifier.Available() + " extra bytes");
		}
		return signature;
	}

	public virtual void AddIdentity(KeyPair kp, string comment, params SshAgentKeyConstraint[] constraints) {
		byte cmd = SshAgentConstants.SSH2_AGENTC_ADD_IDENTITY;
		if (!GenericUtils.IsEmpty<SshAgentKeyConstraint>(constraints)) {
			cmd = SshAgentConstants.SSH2_AGENTC_ADD_ID_CONSTRAINED;
		}
		Buffer buffer = CreateBuffer(cmd);
		buffer.PutKeyPair(kp);
		buffer.PutString(comment);
		if (!GenericUtils.IsEmpty<SshAgentKeyConstraint>(constraints)) {
			foreach (SshAgentKeyConstraint constraint in constraints) {
				constraint.Put(buffer);
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("addIdentity({})[{}]: {}", KeyUtils.GetKeyType(kp), comment, KeyUtils.GetFingerPrint(kp.GetPublic()));
		}
		buffer = Request(Prepare(buffer));
		int available = buffer.Available();
		int response = (available >= 1) ? buffer.GetUByte() : -1;
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SSH_AGENT_SUCCESS)) {
			throw new SshException("Bad addIdentity response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void RemoveIdentity(PublicKey key) {
		Buffer buffer = CreateBuffer(SshAgentConstants.SSH2_AGENTC_REMOVE_IDENTITY);
		buffer.PutPublicKey(key);
		if (log.IsDebugEnabled()) {
			log.Debug("removeIdentity({}) {}", KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
		}
		buffer = Request(Prepare(buffer));
		int available = buffer.Available();
		int response = (available >= 1) ? buffer.GetUByte() : -1;
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SSH_AGENT_SUCCESS)) {
			throw new SshException("Bad removeIdentity response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void RemoveAllIdentities() {
		Buffer buffer = CreateBuffer(SshAgentConstants.SSH2_AGENTC_REMOVE_ALL_IDENTITIES, 1);
		if (log.IsDebugEnabled()) {
			log.Debug("removeAllIdentities");
		}
		buffer = Request(Prepare(buffer));
		int available = buffer.Available();
		int response = (available >= 1) ? buffer.GetUByte() : -1;
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SSH_AGENT_SUCCESS)) {
			throw new SshException("Bad removeAllIdentities response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void Close() {
		CloseableExecutorService service = GetExecutorService();
		if ((service != null) && (!service.IsShutdown())) {
			Collection<object> runners = Collections.ListOf<object>(service.ShutdownNow());
			if (log.IsDebugEnabled()) {
				log.Debug("close() - shutdown runners count={}", GenericUtils.Size(runners));
			}
		}
	}

	protected internal virtual Buffer CreateBuffer(byte cmd) {
		return CreateBuffer(cmd, 0);
	}

	protected internal virtual Buffer CreateBuffer(byte cmd, int extraLen) {
		Buffer buffer = new ByteArrayBuffer((extraLen <= 0) ? ByteArrayBuffer.DEFAULT_SIZE : extraLen + Byte.SIZE, false);
		buffer.PutUInt(0L);
		buffer.PutByte(cmd);
		return buffer;
	}

	protected internal virtual Buffer Prepare(Buffer buffer) {
		int wpos = buffer.Wpos();
		buffer.Wpos(0);
		buffer.PutUInt(wpos - 4);
		buffer.Wpos(wpos);
		return buffer;
	}

	protected internal abstract Buffer Request(Buffer buffer);

	public abstract bool IsOpen();
}
