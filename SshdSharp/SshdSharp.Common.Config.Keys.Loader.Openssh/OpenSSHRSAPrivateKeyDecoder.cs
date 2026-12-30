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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class OpenSSHRSAPrivateKeyDecoder : global::SshdSharp.Common.Config.Keys.Impl.AbstractPrivateKeyEntryDecoder<RSAPublicKey, RSAPrivateKey>, global::SshdSharp.Common.Config.Keys.PrivateKeyEntryDecoder<RSAPublicKey, RSAPrivateKey> {
	public static readonly BigInteger DEFAULT_PUBLIC_EXPONENT = KeyUtils.DEFAULT_RSA_PUBLIC_EXPONENT;

	public static readonly OpenSSHRSAPrivateKeyDecoder INSTANCE = new OpenSSHRSAPrivateKeyDecoder();

	public OpenSSHRSAPrivateKeyDecoder() : base(typeof(RSAPublicKey), typeof(RSAPrivateKey), Collections.UnmodifiableList<string>(Collections.SingletonList<string>(KeyPairProvider.SSH_RSA))) {
	}

	public override RSAPrivateKey DecodePrivateKey(SessionContext session, string keyType, FilePasswordProvider passwordProvider, InputStream keyData) {
		if (!KeyPairProvider.SSH_RSA.Equals(keyType)) {
			// just in case we were invoked directly
			throw new InvalidKeySpecException("Unexpected key type: " + keyType);
		}
		BigInteger n = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		BigInteger e = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		if (!Objects.Equals(e, DEFAULT_PUBLIC_EXPONENT)) {
			log.Warn("decodePrivateKey({}) non-standard RSA exponent found: {}", keyType, e);
		}
		BigInteger d = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		BigInteger inverseQmodP = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		Objects.RequireNonNull<BigInteger>(inverseQmodP, "Missing iqmodp");
		// TODO run some validation on it
		BigInteger p = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		BigInteger q = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		BigInteger modulus = p.Multiply(q);
		if (!Objects.Equals(n, modulus)) {
			log.Warn("decodePrivateKey({}) mismatched modulus values: encoded={}, calculated={}", keyType, n, modulus);
		}
		return GeneratePrivateKey(new RSAPrivateCrtKeySpec(n, e, d, p, q, d.Mod(p.Subtract(BigInteger.ONE)), d.Mod(q.Subtract(BigInteger.ONE)), inverseQmodP));
	}

	public virtual string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key0, PublicKey pubKey0) {
		RSAPrivateKey key = (RSAPrivateKey)key0;
		RSAPublicKey pubKey = (RSAPublicKey)pubKey0;
		Objects.RequireNonNull<RSAPrivateKey>(key, "No private key provided");
		if (key is RSAPrivateCrtKey) {
			RSAPrivateCrtKey a = (RSAPrivateCrtKey)key;
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetModulus());
			// n
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetPublicExponent());
			// e
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetPrivateExponent());
			// d
			// CRT coefficient q^-1 mod p
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetCrtCoefficient());
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetPrimeP());
			// p
			global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, a.GetPrimeQ());
			// q
			return KeyPairProvider.SSH_RSA;
		}
		return null;
	}

	public virtual bool IsPublicKeyRecoverySupported() {
		return true;
	}

	public virtual RSAPublicKey RecoverPublicKey(PrivateKey privateKey0) {
		RSAPrivateKey privateKey = (RSAPrivateKey)privateKey0;
		return KeyUtils.RecoverRSAPublicKey(privateKey);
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
