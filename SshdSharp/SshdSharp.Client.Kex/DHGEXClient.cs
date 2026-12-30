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
namespace SshdSharp.Client.Kex;

using Sharpen;
using AbstractClientSession = SshdSharp.Client.Session.AbstractClientSession;
using AbstractDH = SshdSharp.Common.Kex.AbstractDH;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DHGEXClient : AbstractDHClientKeyExchange {
	protected internal readonly DHFactory factory;

	protected internal byte expected;

	protected internal int min;

	protected internal int prf;

	protected internal int max;

	protected internal AbstractDH dh;

	protected internal byte[] g;

	private byte[] p;

	private BigInteger pValue;

	protected internal DHGEXClient(DHFactory factory, Session session) : base(session) {
		this.factory = Objects.RequireNonNull<DHFactory>(factory, "No factory");
		// SSHD-941 give the user a chance to intervene in the choice
		min = CoreModuleProperties.PROP_DHGEX_CLIENT_MIN_KEY.Get(session).OrElse(SecurityUtils.GetMinDHGroupExchangeKeySize()).Value;
		max = CoreModuleProperties.PROP_DHGEX_CLIENT_MAX_KEY.Get(session).OrElse(SecurityUtils.GetMaxDHGroupExchangeKeySize()).Value;
		prf = CoreModuleProperties.PROP_DHGEX_CLIENT_PRF_KEY.Get(session).OrElse(JavaMath.Min(SecurityUtils.PREFERRED_DHGEX_KEY_SIZE, max)).Value;
	}

	public sealed override string GetName() {
		return factory.GetName();
	}

	protected internal virtual byte[] GetP() {
		return p;
	}

	protected internal virtual BigInteger GetPValue() {
		if (pValue == null) {
			pValue = BufferUtils.FromMPIntBytes(GetP());
		}
		return pValue;
	}

	protected internal virtual void SetP(byte[] p) {
		this.p = p;
		if (pValue != null) {
			pValue = null;
			// force lazy re-initialization
		}
	}

	protected internal virtual void ValidateEValue() {
		ValidateEValue(GetPValue());
	}

	protected internal virtual void ValidateFValue() {
		ValidateFValue(GetPValue());
	}

	internal sealed class KeyExchangeFactory_1 : KeyExchangeFactory {
		internal KeyExchangeFactory_1(DHFactory val_delegate) {
			this.val_delegate = val_delegate;
		}

		public string GetName() {
			return val_delegate.GetName();
		}

		public KeyExchange CreateKeyExchange(Session session) {
			return new DHGEXClient(val_delegate, session);
		}

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.NamedFactory<object>)).GetSimpleName() + "<" + (typeof(KeyExchange)).GetSimpleName() + ">" + "[" + GetName() + "]";
		}

		internal readonly DHFactory val_delegate;
	}

	public static KeyExchangeFactory NewFactory(DHFactory @delegate) {
		return new KeyExchangeFactory_1(@delegate);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		Session s = GetSession();
		if (log.IsDebugEnabled()) {
			log.Debug("init({})[{}] Send SSH_MSG_KEX_DH_GEX_REQUEST - min={}, prf={}, max={}", this, s, min, prf, max);
		}
		if ((max < min) || (prf < min) || (max < prf)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: bad parameters " + min + " !< " + prf + " !< " + max);
		}
		Buffer buffer = s.CreateBuffer(SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST, Integer.SIZE);
		buffer.PutInt(min);
		buffer.PutInt(prf);
		buffer.PutInt(max);
		s.WritePacket(buffer);
		expected = SshConstants.SSH_MSG_KEX_DH_GEX_GROUP;
	}

	public override bool Next(int cmd, Buffer buffer) {
		AbstractClientSession session = GetClientSession();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("next({})[{}] process command={} (expected={})", this, session, KeyExchange.GetGroupKexOpcodeName(cmd), KeyExchange.GetGroupKexOpcodeName((sbyte)expected));
		}
		if (cmd != (sbyte)expected) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: expected packet " + KeyExchange.GetGroupKexOpcodeName((sbyte)expected) + ", got " + KeyExchange.GetGroupKexOpcodeName(cmd));
		}
		if (cmd == (sbyte)SshConstants.SSH_MSG_KEX_DH_GEX_GROUP) {
			SetP(buffer.GetMPIntAsBytes());
			g = buffer.GetMPIntAsBytes();
			dh = GetDH(GetPValue(), new BigInteger(g));
			hash = dh.GetHash();
			hash.Init();
			byte[] e = UpdateE(dh.GetE());
			ValidateEValue();
			if (debugEnabled) {
				log.Debug("next({})[{}] Send SSH_MSG_KEX_DH_GEX_INIT", this, session);
			}
			buffer = session.CreateBuffer(SshConstants.SSH_MSG_KEX_DH_GEX_INIT, e.Length + Byte.SIZE);
			buffer.PutMPInt(e);
			session.WritePacket(buffer);
			expected = SshConstants.SSH_MSG_KEX_DH_GEX_REPLY;
			return false;
		}
		if (cmd == (sbyte)SshConstants.SSH_MSG_KEX_DH_GEX_REPLY) {
			if (debugEnabled) {
				log.Debug("next({})[{}] validate SSH_MSG_KEX_DH_GEX_REPLY - min={}, prf={}, max={}", this, session, min, prf, max);
			}
			byte[] k_s = buffer.GetBytes();
			byte[] f = UpdateF(buffer);
			byte[] sig = buffer.GetBytes();
			ValidateFValue();
			dh.SetF(f);
			k = Normalize(dh.GetK());
			buffer = new ByteArrayBuffer(k_s);
			PublicKey serverKey = buffer.GetRawPublicKey();
			string keyAlg = session.GetNegotiatedKexParameter(KexProposalOption.SERVERKEYS);
			if (GenericUtils.IsEmpty(Strings.Chars(keyAlg))) {
				throw new SshException("Unsupported server key type: " + serverKey.GetAlgorithm() + " [" + serverKey.GetFormat() + "]");
			}
			buffer = new ByteArrayBuffer();
			buffer.PutBytes(v_c);
			buffer.PutBytes(v_s);
			buffer.PutBytes(i_c);
			buffer.PutBytes(i_s);
			buffer.PutBytes(k_s);
			buffer.PutInt(min);
			buffer.PutInt(prf);
			buffer.PutInt(max);
			buffer.PutMPInt(GetP());
			buffer.PutMPInt(g);
			buffer.PutMPInt(GetE());
			buffer.PutMPInt(f);
			buffer.PutBytes(k);
			hash.Update(buffer.Array(), 0, buffer.Available());
			h = hash.DoDigest();
			Signature verif = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(session.GetSignatureFactories(), keyAlg), "No verifier located for algorithm=%s", keyAlg);
			verif.InitVerifier(session, serverKey);
			verif.Update(session, h);
			if (!verif.Verify(session, sig)) {
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed for key type=" + keyAlg);
			}
			session.SetServerKey(serverKey);
			return true;
		}
		throw new System.InvalidOperationException("Unknown command value: " + KeyExchange.GetGroupKexOpcodeName(cmd));
	}

	protected internal virtual AbstractDH GetDH(BigInteger p, BigInteger g) {
		return factory.Create(p, g);
	}
}
