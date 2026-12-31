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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IExecutorServiceCarrier = SshdSharp.Common.Util.Threads.IExecutorServiceCarrier;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SshAgentConstants = SshdSharp.Agent.SshAgentConstants;
using SshAgentKeyConstraint = SshdSharp.Agent.SshAgentKeyConstraint;
using SshException = SshdSharp.Common.SshException;

public abstract class AbstractAgentProxy : AbstractLoggingBean, ISshAgent, IExecutorServiceCarrier {
	private ICloseableExecutorService executor;

	private string channelType = CoreModuleProperties.AgentForwardingTypeOpenssh;

	protected internal AbstractAgentProxy(ICloseableExecutorService executorService) {
		executor = executorService;
	}

	public virtual string ChannelType {
		get {
			return channelType;
		}
		set {
			this.channelType = value;
		}
	}

	public virtual ICloseableExecutorService ExecutorService => executor;

	public virtual Iterable<Map.Entry<PublicKey, string>> GetIdentities() {
		int cmd = (sbyte)SshAgentConstants.Ssh2AgentcRequestIdentities;
		int okcmd = (sbyte)SshAgentConstants.Ssh2AgentIdentitiesAnswer;
		if (CoreModuleProperties.AgentForwardingTypeIetf.Equals(channelType)) {
			cmd = SshAgentConstants.SshAgentListKeys;
			okcmd = (sbyte)SshAgentConstants.SshAgentKeyList;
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

	public virtual Map.Entry<string, byte[]> Sign(ISessionContext session, PublicKey key, string algo, byte[] data) {
		int cmd = (sbyte)SshAgentConstants.Ssh2AgentcSignRequest;
		int okcmd = (sbyte)SshAgentConstants.Ssh2AgentSignResponse;
		if (CoreModuleProperties.AgentForwardingTypeIetf.Equals(channelType)) {
			cmd = SshAgentConstants.SshAgentPrivateKeyOp;
			okcmd = (sbyte)SshAgentConstants.SshAgentOperationComplete;
		}
		Buffer buffer = CreateBuffer((byte)cmd);
		string keyType = KeyUtils.GetKeyType(key);
		int flags = 0;
		if (CoreModuleProperties.AgentForwardingTypeIetf.Equals(channelType)) {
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
			case KeyUtils.RsaSha512KeyTypeAlias:
			case KeyUtils.RsaSha512CertTypeAlias:
				flags = 4;
				break;
			case KeyUtils.RsaSha256KeyTypeAlias:
			case KeyUtils.RsaSha256CertTypeAlias:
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
		if (CoreModuleProperties.AgentForwardingTypeIetf.Equals(channelType)) {
			if (debugEnabled) {
				log.Debug("sign({}/{})[{}] : {}", algo, keyType, KeyUtils.GetFingerPrint(key), BufferUtils.ToHex(':', signature));
			}
			return new AbstractMap.SimpleImmutableEntry<string, byte[]>(keyType, signature);
		}
		else {
			Buffer buf = new ByteArrayBuffer(signature);
			string algorithm = buf.GetString();
			if (key is global::SshdSharp.Common.Config.Keys.U2f.ISecurityKeyPublicKey<PublicKey>) {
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
		byte[] signature = buf.CompactData;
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
		byte cmd = SshAgentConstants.Ssh2AgentcAddIdentity;
		if (!GenericUtils.IsEmpty<SshAgentKeyConstraint>(constraints)) {
			cmd = SshAgentConstants.Ssh2AgentcAddIdConstrained;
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
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SshAgentSuccess)) {
			throw new SshException("Bad addIdentity response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void RemoveIdentity(PublicKey key) {
		Buffer buffer = CreateBuffer(SshAgentConstants.Ssh2AgentcRemoveIdentity);
		buffer.PutPublicKey(key);
		if (log.IsDebugEnabled()) {
			log.Debug("removeIdentity({}) {}", KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
		}
		buffer = Request(Prepare(buffer));
		int available = buffer.Available();
		int response = (available >= 1) ? buffer.GetUByte() : -1;
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SshAgentSuccess)) {
			throw new SshException("Bad removeIdentity response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void RemoveAllIdentities() {
		Buffer buffer = CreateBuffer(SshAgentConstants.Ssh2AgentcRemoveAllIdentities, 1);
		if (log.IsDebugEnabled()) {
			log.Debug("removeAllIdentities");
		}
		buffer = Request(Prepare(buffer));
		int available = buffer.Available();
		int response = (available >= 1) ? buffer.GetUByte() : -1;
		if ((available != 1) || (response != (sbyte)SshAgentConstants.SshAgentSuccess)) {
			throw new SshException("Bad removeAllIdentities response (" + SshAgentConstants.GetCommandMessageName(response) + ") - available=" + available);
		}
	}

	public virtual void Close() {
		ICloseableExecutorService service = ExecutorService;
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
		Buffer buffer = new ByteArrayBuffer((extraLen <= 0) ? ByteArrayBuffer.DefaultSize : extraLen + Byte.SIZE, false);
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
