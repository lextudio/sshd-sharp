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
using CurveSizeIndicator = SshdSharp.Common.Kex.CurveSizeIndicator;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using Digest = SshdSharp.Common.Digest.Digest;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyEncapsulationMethod = SshdSharp.Common.Kex.KeyEncapsulationMethod;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DHGServer : AbstractDHServerKeyExchange {
	protected internal readonly DHFactory factory;

	protected internal AbstractDH dh;

	protected internal DHGServer(DHFactory factory, Session session) : base(session) {
		this.factory = Objects.RequireNonNull<DHFactory>(factory, "No factory");
	}

	public sealed override string GetName() {
		return factory.GetName();
	}

	internal sealed class KeyExchangeFactory_1 : KeyExchangeFactory {
		internal KeyExchangeFactory_1(DHFactory val_factory) {
			this.val_factory = val_factory;
		}

		public KeyExchange CreateKeyExchange(Session session) {
			return new DHGServer(val_factory, session);
		}

		public string GetName() {
			return val_factory.GetName();
		}

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.NamedFactory<object>)).GetSimpleName() + "<" + (typeof(KeyExchange)).GetSimpleName() + ">" + "[" + GetName() + "]";
		}

		internal readonly DHFactory val_factory;
	}

	public static KeyExchangeFactory NewFactory(DHFactory factory) {
		return new KeyExchangeFactory_1(factory);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		dh = factory.Create();
		hash = dh.GetHash();
		hash.Init();
		SetF(dh.GetE());
	}

	public override bool Next(int cmd, Buffer buffer) {
		ServerSession session = GetServerSession();
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] process command={}", this, session, KeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		if (cmd != (sbyte)SshConstants.SSH_MSG_KEXDH_INIT) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: expected packet SSH_MSG_KEXDH_INIT, got " + KeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		byte[] e = UpdateE(buffer);
		KeyEncapsulationMethod kem = dh.GetKeyEncapsulation();
		if (kem == null) {
			dh.SetF(e);
			k = Normalize(dh.GetK());
		}
		else {
			try {
				KeyEncapsulationMethod.Server kemServer = kem.GetServer();
				if (dh is CurveSizeIndicator) {
					int expectedLength = kemServer.GetPublicKeyLength() + ((CurveSizeIndicator)dh).GetByteLength();
					if (e.Length != expectedLength) {
						throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Wrong E length (should be " + expectedLength + " bytes): " + e.Length);
					}
				}
				else {
					int minLength = kemServer.GetPublicKeyLength();
					if (e.Length <= minLength) {
						throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Strange E length: " + e.Length + "  <= " + minLength);
					}
				}
				dh.SetF(kemServer.Init(e));
				byte[] dhK = dh.GetK();
				Digest keyHash = dh.GetHash();
				keyHash.Init();
				keyHash.Update(kemServer.GetSecret());
				keyHash.Update(dhK);
				k = keyHash.DoDigest();
				byte[] newF = kemServer.GetEncapsulation();
				int l = newF.Length;
				newF = Arrays.CopyOf(newF, l + dh.GetE().Length);
				JavaSystem.Arraycopy(dh.GetE(), 0, newF, l, dh.GetE().Length);
				SetF(newF);
			}
			catch (System.ArgumentException ex) {
				log.Error("Key encapsulation error", ex);
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Key encapsulation error: " + ex.Message);
			}
		}
		KeyPair kp = Objects.RequireNonNull<KeyPair>(session.GetHostKey(), "No server key pair available");
		string algo = session.GetNegotiatedKexParameter(KexProposalOption.SERVERKEYS);
		Signature sig = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(session.GetSignatureFactories(), algo), "Unknown negotiated server keys: %s", algo);
		sig.InitSigner(session, kp.GetPrivate());
		buffer = new ByteArrayBuffer();
		buffer.PutRawPublicKey(kp.GetPublic());
		byte[] k_s = buffer.GetCompactData();
		buffer.Clear();
		buffer.PutBytes(v_c);
		buffer.PutBytes(v_s);
		buffer.PutBytes(i_c);
		buffer.PutBytes(i_s);
		buffer.PutBytes(k_s);
		dh.PutE(buffer, e);
		byte[] f = GetF();
		dh.PutF(buffer, f);
		buffer.PutBytes(k);
		hash.Update(buffer.Array(), 0, buffer.Available());
		h = hash.DoDigest();
		sig.Update(session, h);
		buffer.Clear();
		buffer.PutString(sig.GetSshAlgorithmName(algo));
		byte[] sigBytes = sig.Sign(session);
		buffer.PutBytes(sigBytes);
		byte[] sigH = buffer.GetCompactData();
		if (log.IsTraceEnabled()) {
			log.Trace("next({})[{}][K_S]:  {}", this, session, BufferUtils.ToHex(k_s));
			log.Trace("next({})[{}][f]:    {}", this, session, BufferUtils.ToHex(f));
			log.Trace("next({})[{}][sigH]: {}", this, session, BufferUtils.ToHex(sigH));
		}
		// Send response
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] Send SSH_MSG_KEXDH_REPLY", this, session);
		}
		buffer = session.PrepareBuffer(SshConstants.SSH_MSG_KEXDH_REPLY, BufferUtils.Clear<Buffer>(buffer));
		buffer.PutBytes(k_s);
		dh.PutF(buffer, f);
		buffer.PutBytes(sigH);
		session.WritePacket(buffer);
		return true;
	}
}
