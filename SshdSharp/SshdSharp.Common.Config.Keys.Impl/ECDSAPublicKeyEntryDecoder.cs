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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class ECDSAPublicKeyEntryDecoder : AbstractPublicKeyEntryDecoder<ECPublicKey, ECPrivateKey>, global::SshdSharp.Common.Config.Keys.IKeyEntryResolver<ECPublicKey, ECPrivateKey> {
	[Sharpen.JavaName("MAX_ALLOWED_POINT_SIZE")] public const int MaxAllowedPointSize = global::SshdSharp.Common.Config.Keys.IIdentityResourceLoader.MaxBigintOctetsCount;

	[Sharpen.JavaName("MAX_CURVE_NAME_LENGTH")] public const int MaxCurveNameLength = 1024;

	[Sharpen.JavaName("INSTANCE")] public static readonly ECDSAPublicKeyEntryDecoder Instance = new ECDSAPublicKeyEntryDecoder();

	// see rfc5480 section 2.2
	[Sharpen.JavaName("ECPOINT_UNCOMPRESSED_FORM_INDICATOR")] public const byte EcpointUncompressedFormIndicator = 0x04;

	[Sharpen.JavaName("ECPOINT_COMPRESSED_VARIANT_2")] public const byte EcpointCompressedVariant2 = 0x02;

	[Sharpen.JavaName("ECPOINT_COMPRESSED_VARIANT_3")] public const byte EcpointCompressedVariant3 = 0x02;

	public ECDSAPublicKeyEntryDecoder() : base(typeof(ECPublicKey), typeof(ECPrivateKey), ECCurves.KeyTypes) {
	}

	public override ECPublicKey DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		ECCurves curve = ECCurves.FromKeyType(keyType);
		if (curve == null) {
			throw new InvalidKeySpecException("Not an EC curve name: " + keyType);
		}
		return DecodePublicKey(curve, keyData);
	}

	internal virtual ECPublicKey DecodePublicKey(ECCurves curve, InputStream keyData) {
		if (!SecurityUtils.IsECCSupported()) {
			throw new NoSuchProviderException("ECC not supported");
		}
		string keyCurveName = curve.Name;
		// see rfc5656 section 3.1
		string encCurveName = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(keyData, MaxCurveNameLength);
		if (!keyCurveName.Equals(encCurveName)) {
			throw new InvalidKeySpecException("Mismatched key curve name (" + keyCurveName + ") vs. encoded one (" + encCurveName + ")");
		}
		byte[] octets = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(keyData, MaxAllowedPointSize);
		ECPoint w;
		try {
			w = ECCurves.OctetStringToEcPoint(octets);
			if (w == null) {
				throw new InvalidKeySpecException("No ECPoint generated for curve=" + keyCurveName + " from octets=" + BufferUtils.ToHex(':', octets));
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new InvalidKeySpecException("Failed (" + e.GetType().GetSimpleName() + ")" + " to generate ECPoint for curve=" + keyCurveName + " from octets=" + BufferUtils.ToHex(':', octets) + ": " + e.Message);
		}
		ECParameterSpec paramSpec = curve.Parameters;
		return GeneratePublicKey(new ECPublicKeySpec(w, paramSpec));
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

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		ECPublicKey key = (ECPublicKey)key0;
		Objects.RequireNonNull<ECPublicKey>(key, "No public key provided");
		ECParameterSpec @params = Objects.RequireNonNull<ECParameterSpec>(key.GetParams(), "No EC parameters available");
		ECCurves curve = Objects.RequireNonNull<ECCurves>(ECCurves.FromCurveParameters(@params), "Cannot determine curve");
		string keyType = curve.KeyType;
		EncodePublicKey(s, keyType, curve, key.GetW());
		return keyType;
	}

	internal static void EncodePublicKey(OutputStream s, string keyType, ECCurves curve, ECPoint w) {
		string curveName = curve.Name;
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(s, keyType);
		// see rfc5656 section 3.1
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(s, curveName);
		ECCurves.ECPointCompression.Uncompressed.WriteECPoint(s, curveName, w);
	}

	public override KeyFactory KeyFactoryInstance {
		get {
			if (SecurityUtils.IsECCSupported()) {
				return SecurityUtils.GetKeyFactory(KeyUtils.EcAlgorithm);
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
				return SecurityUtils.GetKeyPairGenerator(KeyUtils.EcAlgorithm);
			}
			else {
				throw new NoSuchProviderException("ECC not supported");
			}
		}
	}
}
