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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IDHFactory = SshdSharp.Common.Kex.IDHFactory;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using ISession = SshdSharp.Common.Session.ISession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class DHGEXClient : AbstractDHClientKeyExchange {
	protected internal readonly IDHFactory factory;

	protected internal byte expected;

	protected internal int min;

	protected internal int prf;

	protected internal int max;

	protected internal AbstractDH dh;

	protected internal byte[] g;

	private byte[] p;

	private BigInteger pValue;

	protected internal DHGEXClient(IDHFactory factory, ISession session) : base(session) {
		this.factory = Objects.RequireNonNull<IDHFactory>(factory, "No factory");
		// SSHD-941 give the user a chance to intervene in the choice
		min = CoreModuleProperties.PropDhgexClientMinKey.Get(session).OrElse(SecurityUtils.GetMinDHGroupExchangeKeySize()).Value;
		max = CoreModuleProperties.PropDhgexClientMaxKey.Get(session).OrElse(SecurityUtils.GetMaxDHGroupExchangeKeySize()).Value;
		prf = CoreModuleProperties.PropDhgexClientPrfKey.Get(session).OrElse(JavaMath.Min(SecurityUtils.PreferredDhgexKeySize, max)).Value;
	}

	public sealed override string Name => factory.Name;

	protected internal virtual byte[] P {
		get {
			return p;
		}
		set {
			this.p = value;
			if (pValue != null) {
				pValue = null;
				// force lazy re-initialization
			}
		}
	}

	protected internal virtual BigInteger PValue {
		get {
			if (pValue == null) {
				pValue = BufferUtils.FromMPIntBytes(P);
			}
			return pValue;
		}
	}

	protected internal virtual void ValidateEValue() {
		ValidateEValue(PValue);
	}

	protected internal virtual void ValidateFValue() {
		ValidateFValue(PValue);
	}

	internal sealed class KeyExchangeFactory_1 : IKeyExchangeFactory {
		internal KeyExchangeFactory_1(IDHFactory val_delegate) {
			this.val_delegate = val_delegate;
		}

		public string Name => val_delegate.Name;

		public IKeyExchange CreateKeyExchange(ISession session) {
			return new DHGEXClient(val_delegate, session);
		}

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.INamedFactory<object>)).GetSimpleName() + "<" + (typeof(IKeyExchange)).GetSimpleName() + ">" + "[" + Name + "]";
		}

		internal readonly IDHFactory val_delegate;
	}

	public static IKeyExchangeFactory NewFactory(IDHFactory @delegate) {
		return new KeyExchangeFactory_1(@delegate);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		ISession s = Session;
		if (log.IsDebugEnabled()) {
			log.Debug("init({})[{}] Send SSH_MSG_KEX_DH_GEX_REQUEST - min={}, prf={}, max={}", this, s, min, prf, max);
		}
		if ((max < min) || (prf < min) || (max < prf)) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Protocol error: bad parameters " + min + " !< " + prf + " !< " + max);
		}
		Buffer buffer = s.CreateBuffer(SshConstants.SshMsgKexDhGexRequest, Integer.SIZE);
		buffer.PutInt(min);
		buffer.PutInt(prf);
		buffer.PutInt(max);
		s.WritePacket(buffer);
		expected = SshConstants.SshMsgKexDhGexGroup;
	}

	public override bool Next(int cmd, Buffer buffer) {
		AbstractClientSession session = ClientSession;
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("next({})[{}] process command={} (expected={})", this, session, IKeyExchange.GetGroupKexOpcodeName(cmd), IKeyExchange.GetGroupKexOpcodeName((sbyte)expected));
		}
		if (cmd != (sbyte)expected) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Protocol error: expected packet " + IKeyExchange.GetGroupKexOpcodeName((sbyte)expected) + ", got " + IKeyExchange.GetGroupKexOpcodeName(cmd));
		}
		if (cmd == (sbyte)SshConstants.SshMsgKexDhGexGroup) {
			P = buffer.GetMPIntAsBytes();
			g = buffer.GetMPIntAsBytes();
			dh = GetDH(PValue, new BigInteger(g));
			hash = dh.Hash;
			hash.Init();
			byte[] e = UpdateE(dh.E);
			ValidateEValue();
			if (debugEnabled) {
				log.Debug("next({})[{}] Send SSH_MSG_KEX_DH_GEX_INIT", this, session);
			}
			buffer = session.CreateBuffer(SshConstants.SshMsgKexDhGexInit, e.Length + Byte.SIZE);
			buffer.PutMPInt(e);
			session.WritePacket(buffer);
			expected = SshConstants.SshMsgKexDhGexReply;
			return false;
		}
		if (cmd == (sbyte)SshConstants.SshMsgKexDhGexReply) {
			if (debugEnabled) {
				log.Debug("next({})[{}] validate SSH_MSG_KEX_DH_GEX_REPLY - min={}, prf={}, max={}", this, session, min, prf, max);
			}
			byte[] k_s = buffer.GetBytes();
			byte[] f = UpdateF(buffer);
			byte[] sig = buffer.GetBytes();
			ValidateFValue();
			dh.SetF(f);
			k = Normalize(dh.K);
			buffer = new ByteArrayBuffer(k_s);
			PublicKey serverKey = buffer.GetRawPublicKey();
			string keyAlg = session.GetNegotiatedKexParameter(KexProposalOption.Serverkeys);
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
			buffer.PutMPInt(P);
			buffer.PutMPInt(g);
			buffer.PutMPInt(E);
			buffer.PutMPInt(f);
			buffer.PutBytes(k);
			hash.Update(buffer.Array(), 0, buffer.Available());
			h = hash.Digest();
			ISignature verif = ValidateUtils.CheckNotNull<ISignature>(global::SshdSharp.Common.INamedFactory.Create<ISignature>(session.SignatureFactories, keyAlg), "No verifier located for algorithm=%s", keyAlg);
			verif.InitVerifier(session, serverKey);
			verif.Update(session, h);
			if (!verif.Verify(session, sig)) {
				throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed for key type=" + keyAlg);
			}
			session.SetServerKey(serverKey);
			return true;
		}
		throw new System.InvalidOperationException("Unknown command value: " + IKeyExchange.GetGroupKexOpcodeName(cmd));
	}

	protected internal virtual AbstractDH GetDH(BigInteger p, BigInteger g) {
		return factory.Create(p, g);
	}
}
