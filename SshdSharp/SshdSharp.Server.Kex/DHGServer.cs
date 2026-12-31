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
namespace SshdSharp.Server.Kex;

using Sharpen;
using AbstractDH = SshdSharp.Common.Kex.AbstractDH;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ICurveSizeIndicator = SshdSharp.Common.Kex.ICurveSizeIndicator;
using IDHFactory = SshdSharp.Common.Kex.IDHFactory;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IKeyEncapsulationMethod = SshdSharp.Common.Kex.IKeyEncapsulationMethod;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using ISession = SshdSharp.Common.Session.ISession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class DHGServer : AbstractDHServerKeyExchange {
	protected internal readonly IDHFactory factory;

	protected internal AbstractDH dh;

	protected internal DHGServer(IDHFactory factory, ISession session) : base(session) {
		this.factory = Objects.RequireNonNull<IDHFactory>(factory, "No factory");
	}

	public sealed override string Name => factory.Name;

	internal sealed class KeyExchangeFactory_1 : IKeyExchangeFactory {
		internal KeyExchangeFactory_1(IDHFactory val_factory) {
			this.val_factory = val_factory;
		}

		public IKeyExchange CreateKeyExchange(ISession session) {
			return new DHGServer(val_factory, session);
		}

		public string Name => val_factory.Name;

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.INamedFactory<object>)).GetSimpleName() + "<" + (typeof(IKeyExchange)).GetSimpleName() + ">" + "[" + Name + "]";
		}

		internal readonly IDHFactory val_factory;
	}

	public static IKeyExchangeFactory NewFactory(IDHFactory factory) {
		return new KeyExchangeFactory_1(factory);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		dh = factory.Create();
		hash = dh.Hash;
		hash.Init();
		F = dh.E;
	}

	public override bool Next(int cmd, Buffer buffer) {
		IServerSession session = ServerSession;
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] process command={}", this, session, IKeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		if (cmd != (sbyte)SshConstants.SshMsgKexdhInit) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Protocol error: expected packet SSH_MSG_KEXDH_INIT, got " + IKeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		byte[] e = UpdateE(buffer);
		IKeyEncapsulationMethod kem = dh.KeyEncapsulation;
		if (kem == null) {
			dh.SetF(e);
			k = Normalize(dh.K);
		}
		else {
			try {
				IKeyEncapsulationMethod.IServer kemServer = kem.GetServer();
				if (dh is ICurveSizeIndicator) {
					int expectedLength = kemServer.PublicKeyLength + ((ICurveSizeIndicator)dh).ByteLength;
					if (e.Length != expectedLength) {
						throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Wrong E length (should be " + expectedLength + " bytes): " + e.Length);
					}
				}
				else {
					int minLength = kemServer.PublicKeyLength;
					if (e.Length <= minLength) {
						throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Strange E length: " + e.Length + "  <= " + minLength);
					}
				}
				dh.SetF(kemServer.Init(e));
				byte[] dhK = dh.K;
				IDigest keyHash = dh.Hash;
				keyHash.Init();
				keyHash.Update(kemServer.Secret);
				keyHash.Update(dhK);
				k = keyHash.Digest();
				byte[] newF = kemServer.Encapsulation;
				int l = newF.Length;
				newF = Arrays.CopyOf(newF, l + dh.E.Length);
				JavaSystem.Arraycopy(dh.E, 0, newF, l, dh.E.Length);
				F = newF;
			}
			catch (System.ArgumentException ex) {
				log.Error("Key encapsulation error", ex);
				throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Key encapsulation error: " + ex.Message);
			}
		}
		KeyPair kp = Objects.RequireNonNull<KeyPair>(session.HostKey, "No server key pair available");
		string algo = session.GetNegotiatedKexParameter(KexProposalOption.Serverkeys);
		ISignature sig = ValidateUtils.CheckNotNull<ISignature>(global::SshdSharp.Common.INamedFactory.Create<ISignature>(session.SignatureFactories, algo), "Unknown negotiated server keys: %s", algo);
		sig.InitSigner(session, kp.GetPrivate());
		buffer = new ByteArrayBuffer();
		buffer.PutRawPublicKey(kp.GetPublic());
		byte[] k_s = buffer.CompactData;
		buffer.Clear();
		buffer.PutBytes(v_c);
		buffer.PutBytes(v_s);
		buffer.PutBytes(i_c);
		buffer.PutBytes(i_s);
		buffer.PutBytes(k_s);
		dh.PutE(buffer, e);
		byte[] f = F;
		dh.PutF(buffer, f);
		buffer.PutBytes(k);
		hash.Update(buffer.Array(), 0, buffer.Available());
		h = hash.Digest();
		sig.Update(session, h);
		buffer.Clear();
		buffer.PutString(sig.GetSshAlgorithmName(algo));
		byte[] sigBytes = sig.Sign(session);
		buffer.PutBytes(sigBytes);
		byte[] sigH = buffer.CompactData;
		if (log.IsTraceEnabled()) {
			log.Trace("next({})[{}][K_S]:  {}", this, session, BufferUtils.ToHex(k_s));
			log.Trace("next({})[{}][f]:    {}", this, session, BufferUtils.ToHex(f));
			log.Trace("next({})[{}][sigH]: {}", this, session, BufferUtils.ToHex(sigH));
		}
		// Send response
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] Send SSH_MSG_KEXDH_REPLY", this, session);
		}
		buffer = session.PrepareBuffer(SshConstants.SshMsgKexdhReply, BufferUtils.Clear<Buffer>(buffer));
		buffer.PutBytes(k_s);
		dh.PutF(buffer, f);
		buffer.PutBytes(sigH);
		session.WritePacket(buffer);
		return true;
	}
}
