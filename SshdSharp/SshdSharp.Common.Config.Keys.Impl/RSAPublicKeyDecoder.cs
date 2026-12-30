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
namespace SshdSharp.Common.Config.Keys.Impl;

using Sharpen;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class RSAPublicKeyDecoder : AbstractPublicKeyEntryDecoder<RSAPublicKey, RSAPrivateKey> {
	public static readonly RSAPublicKeyDecoder INSTANCE = new RSAPublicKeyDecoder();

	public RSAPublicKeyDecoder() : base(typeof(RSAPublicKey), typeof(RSAPrivateKey), Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyPairProvider.SSH_RSA, KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS, KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS))) {
		// Not really required, but allow it
	}

	public override RSAPublicKey DecodePublicKey(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		// Not really required, but allow it
		string canonicalName = KeyUtils.GetCanonicalKeyType(keyType);
		if (!KeyPairProvider.SSH_RSA.Equals(canonicalName)) {
			// just in case we were invoked directly
			throw new InvalidKeySpecException("Unexpected key type: " + keyType);
		}
		BigInteger e = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		BigInteger n = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		return GeneratePublicKey(new RSAPublicKeySpec(n, e));
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		RSAPublicKey key = (RSAPublicKey)key0;
		Objects.RequireNonNull<RSAPublicKey>(key, "No public key provided");
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeString(s, KeyPairProvider.SSH_RSA);
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, key.GetPublicExponent());
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, key.GetModulus());
		return KeyPairProvider.SSH_RSA;
	}

	public override RSAPublicKey ClonePublicKey(PublicKey key0) {
		RSAPublicKey key = (RSAPublicKey)key0;
		if (key == null) {
			return null;
		}
		else {
			return GeneratePublicKey(new RSAPublicKeySpec(key.GetModulus(), key.GetPublicExponent()));
		}
	}

	public override RSAPrivateKey ClonePrivateKey(PrivateKey key0) {
		RSAPrivateKey key = (RSAPrivateKey)key0;
		if (key == null) {
			return null;
		}
		if (!(key is RSAPrivateCrtKey)) {
			throw new InvalidKeyException("Cannot clone a non-RSAPrivateCrtKey: " + key.GetType().GetSimpleName());
		}
		RSAPrivateCrtKey rsaPrv = (RSAPrivateCrtKey)key;
		return GeneratePrivateKey(new RSAPrivateCrtKeySpec(rsaPrv.GetModulus(), rsaPrv.GetPublicExponent(), rsaPrv.GetPrivateExponent(), rsaPrv.GetPrimeP(), rsaPrv.GetPrimeQ(), rsaPrv.GetPrimeExponentP(), rsaPrv.GetPrimeExponentQ(), rsaPrv.GetCrtCoefficient()));
	}

	public override KeyPairGenerator GetKeyPairGenerator() {
		return SecurityUtils.GetKeyPairGenerator(KeyUtils.RSA_ALGORITHM);
	}

	public override KeyFactory GetKeyFactoryInstance() {
		return SecurityUtils.GetKeyFactory(KeyUtils.RSA_ALGORITHM);
	}
}
