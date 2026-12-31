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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using ECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.ECDSAPublicKeyEntryDecoder;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class OpenSSHECDSAPrivateKeyEntryDecoder : global::SshdSharp.Common.Config.Keys.Impl.AbstractPrivateKeyEntryDecoder<ECPublicKey, ECPrivateKey>, global::SshdSharp.Common.Config.Keys.PrivateKeyEntryDecoder<ECPublicKey, ECPrivateKey>, global::SshdSharp.Common.Config.Keys.KeyEntryResolver<ECPublicKey, ECPrivateKey> {
	public static readonly OpenSSHECDSAPrivateKeyEntryDecoder INSTANCE = new OpenSSHECDSAPrivateKeyEntryDecoder();

	public OpenSSHECDSAPrivateKeyEntryDecoder() : base(typeof(ECPublicKey), typeof(ECPrivateKey), ECCurves.KEY_TYPES) {
	}

	public override ECPrivateKey DecodePrivateKey(SessionContext session, string keyType, FilePasswordProvider passwordProvider, InputStream keyData) {
		ECCurves curve = ECCurves.FromKeyType(keyType);
		if (curve == null) {
			throw new InvalidKeySpecException("Not an EC curve name: " + keyType);
		}
		if (!SecurityUtils.IsECCSupported()) {
			throw new NoSuchProviderException("ECC not supported");
		}
		string keyCurveName = curve.Name;
		// see rfc5656 section 3.1
		string encCurveName = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeString(keyData, ECDSAPublicKeyEntryDecoder.MAX_CURVE_NAME_LENGTH);
		if (!keyCurveName.Equals(encCurveName)) {
			throw new InvalidKeySpecException("Mismatched key curve name (" + keyCurveName + ") vs. encoded one (" + encCurveName + ")");
		}
		byte[] pubKey = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.ReadRLEBytes(keyData, ECDSAPublicKeyEntryDecoder.MAX_ALLOWED_POINT_SIZE);
		Objects.RequireNonNull<byte[]>(pubKey, "No public point");
		// TODO validate it is a valid ECPoint
		BigInteger s = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeBigInt(keyData);
		ECParameterSpec @params = curve.Parameters;
		return GeneratePrivateKey(new ECPrivateKeySpec(s, @params));
	}

	public virtual string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key0, PublicKey pubKey0) {
		ECPrivateKey key = (ECPrivateKey)key0;
		ECPublicKey pubKey = (ECPublicKey)pubKey0;
		Objects.RequireNonNull<ECPrivateKey>(key, "No private key provided");
		Objects.RequireNonNull<ECPublicKey>(pubKey, "No public key provided");
		ECCurves curve = ECCurves.FromECKey(key);
		if (curve == null) {
			return null;
		}
		string curveName = curve.Name;
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeString(s, curveName);
		ECCurves.ECPointCompression.UNCOMPRESSED.WriteECPoint(s, curveName, pubKey.GetW());
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeBigInt(s, key.GetS());
		return curve.KeyType;
	}

	public virtual ECPublicKey RecoverPublicKey(PrivateKey prvKey0) {
		ECPrivateKey prvKey = (ECPrivateKey)prvKey0;
		ECCurves curve = ECCurves.FromECKey(prvKey);
		if (curve == null) {
			throw new InvalidKeyException("Unknown curve");
		}
		// TODO see how we can figure out the public value
		return null;
	}

	public override ECPublicKey ClonePublicKey(PublicKey key0) {
		ECPublicKey key = (ECPublicKey)key0;
		if (!SecurityUtils.IsECCSupported()) {
			throw new NoSuchProviderException("ECC not supported");
		}
		if (key == null) {
			return null;
		}
		ECParameterSpec @params = key.GetParams();
		if (@params == null) {
			throw new InvalidKeyException("Missing parameters in key");
		}
		return GeneratePublicKey(new ECPublicKeySpec(key.GetW(), @params));
	}

	public override ECPrivateKey ClonePrivateKey(PrivateKey key0) {
		ECPrivateKey key = (ECPrivateKey)key0;
		if (!SecurityUtils.IsECCSupported()) {
			throw new NoSuchProviderException("ECC not supported");
		}
		if (key == null) {
			return null;
		}
		ECParameterSpec @params = key.GetParams();
		if (@params == null) {
			throw new InvalidKeyException("Missing parameters in key");
		}
		return GeneratePrivateKey(new ECPrivateKeySpec(key.GetS(), @params));
	}

	public override KeyFactory KeyFactoryInstance {
		get {
			if (SecurityUtils.IsECCSupported()) {
				return SecurityUtils.GetKeyFactory(KeyUtils.EC_ALGORITHM);
			}
			else {
				throw new NoSuchProviderException("ECC not supported");
			}
		}
	}

	public virtual KeyPair GenerateKeyPair(int keySize) {
		ECCurves curve = ECCurves.FromCurveSize(keySize);
		if (curve == null) {
			throw new InvalidKeySpecException("Unknown curve for key size=" + keySize);
		}
		global::Sharpen.KeyPairGenerator gen = KeyPairGenerator;
		gen.Initialize(curve.Parameters);
		return gen.GenerateKeyPair();
	}

	public override global::Sharpen.KeyPairGenerator KeyPairGenerator {
		get {
			if (SecurityUtils.IsECCSupported()) {
				return SecurityUtils.GetKeyPairGenerator(KeyUtils.EC_ALGORITHM);
			}
			else {
				throw new NoSuchProviderException("ECC not supported");
			}
		}
	}
}
