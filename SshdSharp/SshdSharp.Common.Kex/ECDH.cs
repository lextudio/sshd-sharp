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
namespace SshdSharp.Common.Kex;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using IDigest = SshdSharp.Common.Digest.IDigest;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Elliptic Curve Diffie-Hellman key agreement.</summary>
public class ECDH : AbstractDH {
	[Sharpen.JavaName("KEX_TYPE")] public const string KexType = "ECDH";

	private readonly bool raw;

	private ECCurves curve;

	private ECParameterSpec @params;

	private ECPoint f;

	public ECDH(string curveName) : this(curveName, false) {
	}

	public ECDH(ECCurves curve) : this(curve, false) {
	}

	public ECDH(ECParameterSpec paramSpec) : this(paramSpec, false) {
	}

	public ECDH(string curveName, bool raw) : this(ValidateUtils.CheckNotNull<ECCurves>(ECCurves.FromCurveName(curveName), "Unknown curve name: %s", curveName), raw) {
	}

	public ECDH(ECCurves curve, bool raw) : this(Objects.RequireNonNull<ECCurves>(curve, "No known curve instance provided").Parameters, raw) {
		this.curve = curve;
	}

	public ECDH(ECParameterSpec paramSpec, bool raw) {
		myKeyAgree = SecurityUtils.GetKeyAgreement(KexType);
		@params = Objects.RequireNonNull<ECParameterSpec>(paramSpec, "No EC curve parameters provided");
		this.raw = raw;
	}

	protected internal override byte[] CalculateE() {
		KeyPairGenerator myKpairGen = SecurityUtils.GetKeyPairGenerator(KeyUtils.EcAlgorithm);
		myKpairGen.Initialize(@params);
		KeyPair myKpair = myKpairGen.GenerateKeyPair();
		myKeyAgree.Init(myKpair.GetPrivate());
		ECPublicKey pubKey = (ECPublicKey)myKpair.GetPublic();
		ECPoint e = pubKey.GetW();
		return ECCurves.EncodeECPoint(e, @params);
	}

	protected internal override byte[] CalculateK() {
		Objects.RequireNonNull<ECPoint>(f, "Missing 'f' value");
		ECPublicKeySpec keySpec = new ECPublicKeySpec(f, @params);
		KeyFactory myKeyFac = SecurityUtils.GetKeyFactory(KeyUtils.EcAlgorithm);
		PublicKey yourPubKey = myKeyFac.GeneratePublic(keySpec);
		myKeyAgree.DoPhase(yourPubKey, true);
		byte[] secret = myKeyAgree.GenerateSecret();
		return raw ? secret : AbstractDH.StripLeadingZeroes(secret);
	}

	public override void SetF(byte[] f) {
		Objects.RequireNonNull<byte[]>(f, "No 'f' value specified");
		this.f = ECCurves.OctetStringToEcPoint(f);
	}

	public override void PutE(Buffer buffer, byte[] e) {
		// RFC 5656, section 4: Q_C and Q_S, which take the place of e and f, are written as "strings", i.e., byte
		// arrays.
		buffer.PutBytes(e);
	}

	public override void PutF(Buffer buffer, byte[] f) {
		// RFC 5656, section 4: Q_C and Q_S, which take the place of e and f, are written as "strings", i.e., byte
		// arrays.
		buffer.PutBytes(f);
	}

	public override IDigest Hash => FindCurve().DigestForParams;

	private ECCurves FindCurve() {
		if (curve == null) {
			curve = Objects.RequireNonNull<ECCurves>(ECCurves.FromCurveParameters(@params), "Unknown curve parameters");
		}
		return curve;
	}

	public override string ToString() {
		return base.ToString() + "[curve=" + curve + ", f=" + f + "]";
	}
}
