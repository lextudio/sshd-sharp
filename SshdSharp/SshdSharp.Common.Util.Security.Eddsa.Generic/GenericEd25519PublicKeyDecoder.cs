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
namespace SshdSharp.Common.Util.Security.Eddsa.Generic;

using Sharpen;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class GenericEd25519PublicKeyDecoder<PUB, PRV> : global::SshdSharp.Common.Config.Keys.Impl.AbstractPublicKeyEntryDecoder<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	// in reality it is much less than this
	protected internal readonly EdDSASupport<PUB, PRV> edDSASupport;

	public GenericEd25519PublicKeyDecoder(System.Type pubType, System.Type prvType, EdDSASupport<PUB, PRV> edDSASupport) : base(pubType, prvType, Collections.SingletonList<string>(KeyPairProvider.SSH_ED25519)) {
		this.edDSASupport = edDSASupport;
	}

	public override PUB ClonePublicKey(PublicKey key0) {
		PUB key = (PUB)(object)key0;
		if (key == null) {
			return default;
		}
		else {
			return GeneratePublicKey(edDSASupport.CreatePublicKeySpec(key));
		}
	}

	public override PRV ClonePrivateKey(PrivateKey key0) {
		PRV key = (PRV)(object)key0;
		if (key == null) {
			return default;
		}
		else {
			return GeneratePrivateKey(edDSASupport.CreatePrivateKeySpec(key));
		}
	}

	public override KeyPairGenerator GetKeyPairGenerator() {
		return SecurityUtils.GetKeyPairGenerator(SecurityUtils.EDDSA);
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		PUB key = (PUB)(object)key0;
		Objects.RequireNonNull<PUB>(key, "No public key provided");
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeString(s, KeyPairProvider.SSH_ED25519);
		byte[] seed = edDSASupport.GetPublicKeyData(key);
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.WriteRLEBytes(s, seed);
		return KeyPairProvider.SSH_ED25519;
	}

	public override KeyFactory GetKeyFactoryInstance() {
		return SecurityUtils.GetKeyFactory(SecurityUtils.EDDSA);
	}

	public override PUB DecodePublicKey(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		byte[] seed = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.ReadRLEBytes(keyData, GenericEd25519PublicKeyDecoder.MAX_ALLOWED_SEED_LEN);
		return edDSASupport.GenerateEDDSAPublicKey(seed);
	}
}

public static class GenericEd25519PublicKeyDecoder {
	public const int MAX_ALLOWED_SEED_LEN = 1024;
}
