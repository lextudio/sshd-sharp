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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using ISession = SshdSharp.Common.Session.ISession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactoriesManager = SshdSharp.Common.Signature.ISignatureFactoriesManager;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>An initial handler for &quot;hostkeys-prove-00@openssh.com&quot; request</summary>
/// <seealso href="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL"/>
public class OpenSshHostKeysHandler : AbstractOpenSshHostKeysHandler, ISignatureFactoriesManager {
	[Sharpen.JavaName("REQUEST")] public const string Request = "hostkeys-prove-00@openssh.com";

	internal sealed class OpenSshHostKeysHandler_1 : OpenSshHostKeysHandler {
		internal OpenSshHostKeysHandler_1() {
		}

		public override List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => null;

		public override void SetSignatureFactories(List<global::SshdSharp.Common.INamedFactory<ISignature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}
	}

	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSshHostKeysHandler Instance = new OpenSshHostKeysHandler_1();

	private List<global::SshdSharp.Common.INamedFactory<ISignature>> factories;

	public OpenSshHostKeysHandler() : base(Request) {
	}

	public OpenSshHostKeysHandler(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser) : base(Request, parser) {
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.INamedFactory<ISignature>> factories) {
		this.factories = factories;
	}

	protected internal override global::SshdSharp.Common.Channel.IRequestHandler.Result HandleHostKeys<T0_>(ISession session, Collection<T0_> keys, bool wantReply, Buffer buffer) {
		// according to the specification there MUST be reply required by the server
		ValidateUtils.CheckTrue(wantReply, "No reply required for host keys of %s", session);
		Collection<global::SshdSharp.Common.INamedFactory<ISignature>> factories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ISignature>, List<global::SshdSharp.Common.INamedFactory<ISignature>>>(ISignatureFactoriesManager.ResolveSignatureFactories(this, session), "No signature factories available for host keys of session=%s", session);
		if (log.IsDebugEnabled()) {
			log.Debug("handleHostKeys({})[want-reply={}] received {} keys - factories={}", session, wantReply, GenericUtils.Size(keys), INamedResource.GetNames<global::SshdSharp.Common.INamedFactory<ISignature>>(factories));
		}
		// generate the required signatures
		buffer = session.CreateBuffer(SshConstants.SshMsgRequestSuccess);
		Buffer buf = new ByteArrayBuffer();
		byte[] sessionId = session.SessionId;
		IKeyPairProvider kpp = Objects.RequireNonNull<IKeyPairProvider>(((IServerSession)session).KeyPairProvider, "No server keys provider");
		foreach (PublicKey k in keys) {
			string keyType = KeyUtils.GetKeyType(k);
			ISignature verifier = ValidateUtils.CheckNotNull<ISignature>(global::SshdSharp.Common.INamedFactory.Create<ISignature>(factories, keyType), "No signer could be located for key type=%s", keyType);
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
			buf.PutString(Request);
			buf.PutBytes(sessionId);
			buf.PutPublicKey(k);
			byte[] data = buf.CompactData;
			verifier.Update(session, data);
			byte[] signature = verifier.Sign(session);
			buffer.PutBytes(signature);
		}
		session.WritePacket(buffer);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied;
	}
}
