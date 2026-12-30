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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using DHG = SshdSharp.Common.Kex.DHG;
using DHGroupData = SshdSharp.Common.Kex.DHGroupData;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using Random = SshdSharp.Common.Random.Random;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DHGEXServer : AbstractDHServerKeyExchange {
	protected internal readonly DHFactory factory;

	protected internal DHG dh;

	protected internal int min;

	protected internal int prf;

	protected internal int max;

	protected internal byte expected;

	protected internal bool oldRequest;

	protected internal DHGEXServer(DHFactory factory, Session session) : base(session) {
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
			return new DHGEXServer(val_factory, session);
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
		expected = SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST;
	}

	public override bool Next(int cmd, Buffer buffer) {
		ServerSession session = GetServerSession();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("next({})[{}] process command={} (expected={})", this, session, KeyExchange.GetGroupKexOpcodeName(cmd), KeyExchange.GetGroupKexOpcodeName((sbyte)expected));
		}
		if ((cmd == (sbyte)SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST_OLD) && (expected == SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST)) {
			oldRequest = true;
			min = CoreModuleProperties.PROP_DHGEX_SERVER_MIN_KEY.Get(session).OrElse(SecurityUtils.GetMinDHGroupExchangeKeySize()).Value;
			prf = buffer.GetInt();
			max = CoreModuleProperties.PROP_DHGEX_SERVER_MAX_KEY.Get(session).OrElse(SecurityUtils.GetMaxDHGroupExchangeKeySize()).Value;
			if ((max < min) || (prf < min) || (max < prf)) {
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: bad parameters " + min + " !< " + prf + " !< " + max);
			}
			dh = ChooseDH(min, prf, max);
			SetF(dh.GetE());
			BigInteger pValue = dh.GetP();
			ValidateFValue(pValue);
			hash = dh.GetHash();
			hash.Init();
			if (debugEnabled) {
				log.Debug("next({})[{}] send (old request) SSH_MSG_KEX_DH_GEX_GROUP - min={}, prf={}, max={}", this, session, min, prf, max);
			}
			buffer = session.CreateBuffer(SshConstants.SSH_MSG_KEX_DH_GEX_GROUP);
			buffer.PutMPInt(pValue);
			buffer.PutMPInt(dh.GetG());
			session.WritePacket(buffer);
			expected = SshConstants.SSH_MSG_KEX_DH_GEX_INIT;
			return false;
		}
		if ((cmd == (sbyte)SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST) && (expected == SshConstants.SSH_MSG_KEX_DH_GEX_REQUEST)) {
			min = buffer.GetInt();
			prf = buffer.GetInt();
			max = buffer.GetInt();
			if ((prf < min) || (max < prf)) {
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: bad parameters " + min + " !< " + prf + " !< " + max);
			}
			dh = ChooseDH(min, prf, max);
			SetF(dh.GetE());
			BigInteger pValue = dh.GetP();
			ValidateFValue(pValue);
			hash = dh.GetHash();
			hash.Init();
			if (debugEnabled) {
				log.Debug("next({})[{}] Send SSH_MSG_KEX_DH_GEX_GROUP - min={}, prf={}, max={}", this, session, min, prf, max);
			}
			buffer = session.CreateBuffer(SshConstants.SSH_MSG_KEX_DH_GEX_GROUP);
			buffer.PutMPInt(pValue);
			buffer.PutMPInt(dh.GetG());
			session.WritePacket(buffer);
			expected = SshConstants.SSH_MSG_KEX_DH_GEX_INIT;
			return false;
		}
		if (cmd != (sbyte)expected) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: expected packet " + KeyExchange.GetGroupKexOpcodeName((sbyte)expected) + ", got " + KeyExchange.GetGroupKexOpcodeName(cmd));
		}
		if (cmd == (sbyte)SshConstants.SSH_MSG_KEX_DH_GEX_INIT) {
			byte[] e = UpdateE(buffer.GetMPIntAsBytes());
			BigInteger pValue = dh.GetP();
			ValidateEValue(pValue);
			dh.SetF(e);
			k = Normalize(dh.GetK());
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
			if (oldRequest) {
				buffer.PutInt(prf);
			}
			else {
				buffer.PutInt(min);
				buffer.PutInt(prf);
				buffer.PutInt(max);
			}
			buffer.PutMPInt(pValue);
			buffer.PutMPInt(dh.GetG());
			buffer.PutMPInt(e);
			byte[] f = GetF();
			buffer.PutMPInt(f);
			buffer.PutBytes(k);
			hash.Update(buffer.Array(), 0, buffer.Available());
			h = hash.DoDigest();
			sig.Update(session, h);
			buffer.Clear();
			buffer.PutString(algo);
			byte[] sigBytes = sig.Sign(session);
			buffer.PutBytes(sigBytes);
			byte[] sigH = buffer.GetCompactData();
			if (log.IsTraceEnabled()) {
				log.Trace("next({})[{}][K_S]:  {}", this, session, BufferUtils.ToHex(k_s));
				log.Trace("next({})[{}][f]:    {}", this, session, BufferUtils.ToHex(f));
				log.Trace("next({})[{}][sigH]: {}", this, session, BufferUtils.ToHex(sigH));
			}
			// Send response
			if (debugEnabled) {
				log.Debug("next({})[{}] Send SSH_MSG_KEX_DH_GEX_REPLY - old={}, min={}, prf={}, max={}", this, session, oldRequest, min, prf, max);
			}
			buffer = session.PrepareBuffer(SshConstants.SSH_MSG_KEX_DH_GEX_REPLY, BufferUtils.Clear<Buffer>(buffer));
			buffer.PutBytes(k_s);
			buffer.PutBytes(f);
			buffer.PutBytes(sigH);
			session.WritePacket(buffer);
			return true;
		}
		return false;
	}

	protected internal virtual DHG ChooseDH(int min, int prf, int max) {
		ServerSession session = GetServerSession();
		List<Moduli.DhGroup> groups = LoadModuliGroups(session);
		List<Moduli.DhGroup> selected = SelectModuliGroups(session, min, prf, max, groups);
		if (GenericUtils.IsEmpty(selected)) {
			if (!CoreModuleProperties.ALLOW_DHG1_KEX_FALLBACK.GetRequired(session).Value) {
				log.Error("chooseDH({})[{}][prf={}, min={}, max={}] No suitable primes found - failing", this, session, prf, min, max);
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "No suitable primes found for DH group exchange");
			}
			log.Warn("chooseDH({})[{}][prf={}, min={}, max={}] No suitable primes found - defaulting to DHG1", this, session, prf, min, max);
			return GetDH(new BigInteger(DHGroupData.GetP1()), new BigInteger(DHGroupData.GetG()));
		}
		FactoryManager manager = Objects.RequireNonNull<ServerFactoryManager>(session.GetFactoryManager(), "No factory manager");
		global::SshdSharp.Common.Factory<Random> factory = Objects.RequireNonNull<global::SshdSharp.Common.Factory<Random>>(manager.GetRandomFactory(), "No random factory");
		Random random = Objects.RequireNonNull<Random>(factory.Create(), "No random generator");
		int which = random.DoRandom(selected.Size());
		Moduli.DhGroup group = selected.Get(which);
		if (log.IsTraceEnabled()) {
			log.Trace("chooseDH({})[{}][prf={}, min={}, max={}] selected {}", this, session, prf, min, max, group);
		}
		return GetDH(group.GetP(), group.GetG());
	}

	protected internal virtual List<Moduli.DhGroup> SelectModuliGroups(ServerSession session, int min, int prf, int max, List<Moduli.DhGroup> groups) {
		int maxDHGroupExchangeKeySize = SecurityUtils.GetMaxDHGroupExchangeKeySize();
		int minDHGroupExchangeKeySize = SecurityUtils.GetMinDHGroupExchangeKeySize();
		min = JavaMath.Max(min, minDHGroupExchangeKeySize);
		prf = JavaMath.Max(prf, minDHGroupExchangeKeySize);
		prf = JavaMath.Min(prf, maxDHGroupExchangeKeySize);
		max = JavaMath.Min(max, maxDHGroupExchangeKeySize);
		List<Moduli.DhGroup> selected = new ArrayList<Moduli.DhGroup>();
		int bestSize = 0;
		bool traceEnabled = log.IsTraceEnabled();
		foreach (Moduli.DhGroup group in groups) {
			int size = group.GetSize();
			if ((size < min) || (size > max)) {
				if (traceEnabled) {
					log.Trace("selectModuliGroups({})[{}] - skip group={} - size not in range [{}-{}]", this, session, group, min, max);
				}
				continue;
			}
			if (((size > prf) && (size < bestSize)) || ((size > bestSize) && (bestSize < prf))) {
				bestSize = size;
				if (traceEnabled) {
					log.Trace("selectModuliGroups({})[{}][prf={}, min={}, max={}] new best size={} from group={}", this, session, prf, min, max, bestSize, group);
				}
				selected.Clear();
			}
			if (size == bestSize) {
				if (traceEnabled) {
					log.Trace("selectModuliGroups({})[{}][prf={}, min={}, max={}] selected {}", this, session, prf, min, max, group);
				}
				selected.Add(group);
			}
		}
		return selected;
	}

	protected internal virtual List<Moduli.DhGroup> LoadModuliGroups(ServerSession session) {
		string moduliStr = CoreModuleProperties.MODULI_URL.GetOrNull(session);
		List<Moduli.DhGroup> groups = null;
		if (!GenericUtils.IsEmpty(Strings.Chars(moduliStr))) {
			try {
				URL moduli = new URL(moduliStr);
				groups = Moduli.ParseModuli(moduli);
			}
			catch (System.IO.IOException e) {
				// OK - use internal moduli
				log.Warn("loadModuliGroups({})[{}] Error ({}) loading external moduli from {}: {}", this, session, e.GetType().GetSimpleName(), moduliStr, e.Message);
			}
		}
		if (groups == null) {
			moduliStr = Moduli.INTERNAL_MODULI_RESPATH;
			try {
				URL moduli = this.GetType().GetResource(moduliStr);
				if (moduli == null) {
					throw new System.IO.FileNotFoundException("Missing internal moduli file");
				}
				moduliStr = moduli.ToExternalForm();
				groups = Moduli.LoadInternalModuli(moduli);
			}
			catch (System.IO.IOException e) {
				log.Warn("loadModuliGroups({})[{}] Error ({}) loading internal moduli from {}: {}", this, session, e.GetType().GetSimpleName(), moduliStr, e.Message);
				throw e;
				// this time we MUST throw the exception
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("loadModuliGroups({})[{}] Loaded {} moduli groups from {}", this, session, GenericUtils.Size(groups), moduliStr);
		}
		return groups;
	}

	protected internal virtual DHG GetDH(BigInteger p, BigInteger g) {
		return (DHG)factory.Create(p, g);
	}
}
