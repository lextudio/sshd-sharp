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
namespace SshdSharp.Server.Global;

using Sharpen;
using AbstractOpenSshHostKeysHandler = SshdSharp.Common.Global.AbstractOpenSshHostKeysHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * An initial handler for &quot;hostkeys-prove-00@openssh.com&quot; request
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH protocol - section 2.5</a>
 */
public class OpenSshHostKeysHandler : AbstractOpenSshHostKeysHandler, SignatureFactoriesManager {
	public const string REQUEST = "hostkeys-prove-00@openssh.com";

	internal sealed class OpenSshHostKeysHandler_1 : OpenSshHostKeysHandler {
		internal OpenSshHostKeysHandler_1() {
		}

		public override List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
			return null;
		}

		public override void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}
	}

	public static readonly OpenSshHostKeysHandler INSTANCE = new OpenSshHostKeysHandler_1();

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	public OpenSshHostKeysHandler() : base(REQUEST) {
	}

	public OpenSshHostKeysHandler(global::SshdSharp.Common.Util.Buffer.Keys.BufferPublicKeyParser<PublicKey> parser) : base(REQUEST, parser) {
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		return factories;
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	protected internal override global::SshdSharp.Common.Channel.RequestHandler.Result HandleHostKeys<T0_>(Session session, Collection<T0_> keys, bool wantReply, Buffer buffer) {
		// according to the specification there MUST be reply required by the server
		ValidateUtils.CheckTrue(wantReply, "No reply required for host keys of %s", session);
		Collection<global::SshdSharp.Common.NamedFactory<Signature>> factories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(SignatureFactoriesManager.ResolveSignatureFactories(this, session), "No signature factories available for host keys of session=%s", session);
		if (log.IsDebugEnabled()) {
			log.Debug("handleHostKeys({})[want-reply={}] received {} keys - factories={}", session, wantReply, GenericUtils.Size(keys), NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Signature>>(factories));
		}
		// generate the required signatures
		buffer = session.CreateBuffer(SshConstants.SSH_MSG_REQUEST_SUCCESS);
		Buffer buf = new ByteArrayBuffer();
		byte[] sessionId = session.GetSessionId();
		KeyPairProvider kpp = Objects.RequireNonNull<KeyPairProvider>(((ServerSession)session).GetKeyPairProvider(), "No server keys provider");
		foreach (PublicKey k in keys) {
			string keyType = KeyUtils.GetKeyType(k);
			Signature verifier = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(factories, keyType), "No signer could be located for key type=%s", keyType);
			KeyPair kp;
			try {
				kp = ValidateUtils.CheckNotNull<KeyPair>(kpp.LoadKey(session, keyType), "No key of type=%s available", keyType);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("handleHostKeys({}) failed ({}) to load key of type={}: {}", session, e.GetType().GetSimpleName(), keyType, e.Message, e);
				throw new RuntimeSshException(e);
			}
			verifier.InitSigner(session, kp.GetPrivate());
			buf.Clear();
			buf.PutString(REQUEST);
			buf.PutBytes(sessionId);
			buf.PutPublicKey(k);
			byte[] data = buf.GetCompactData();
			verifier.Update(session, data);
			byte[] signature = verifier.Sign(session);
			buffer.PutBytes(signature);
		}
		session.WritePacket(buffer);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Replied;
	}
}
