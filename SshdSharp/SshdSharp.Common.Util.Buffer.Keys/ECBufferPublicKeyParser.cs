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
namespace SshdSharp.Common.Util.Buffer.Keys;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ECBufferPublicKeyParser : AbstractBufferPublicKeyParser<ECPublicKey> {
	public static readonly ECBufferPublicKeyParser INSTANCE = new ECBufferPublicKeyParser();

	public ECBufferPublicKeyParser() : base(typeof(ECPublicKey), ECCurves.KEY_TYPES) {
	}

	public override ECPublicKey GetRawPublicKey(string keyType, Buffer buffer) {
		ValidateUtils.CheckTrue(IsKeyTypeSupported(keyType), "Unsupported key type: %s", keyType);
		ECCurves curve = ECCurves.FromKeyType(keyType);
		if (curve == null) {
			throw new NoSuchAlgorithmException("Unsupported raw public algorithm: " + keyType);
		}
		string curveName = curve.GetName();
		ECParameterSpec @params = curve.GetParameters();
		return GetRawECKey(curveName, @params, buffer);
	}

	protected internal virtual ECPublicKey GetRawECKey(string expectedCurve, ECParameterSpec spec, Buffer buffer) {
		string curveName = buffer.GetString();
		if (!expectedCurve.Equals(curveName)) {
			throw new InvalidKeySpecException("getRawECKey(" + expectedCurve + ") curve name does not match expected: " + curveName);
		}
		if (spec == null) {
			throw new InvalidKeySpecException("getRawECKey(" + expectedCurve + ") missing curve parameters");
		}
		byte[] octets = buffer.GetBytes();
		ECPoint w;
		try {
			w = ECCurves.OctetStringToEcPoint(octets);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new InvalidKeySpecException("getRawECKey(" + expectedCurve + ")" + " cannot (" + e.GetType().GetSimpleName() + ")" + " retrieve W value: " + e.Message, e);
		}
		return GeneratePublicKey<ECPublicKeySpec>(KeyUtils.EC_ALGORITHM, new ECPublicKeySpec(w, spec));
	}
}
