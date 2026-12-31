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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SkEcdsaPublicKey = SshdSharp.Common.Config.Keys.U2f.SkEcdsaPublicKey;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SkECDSAPublicKeyEntryDecoder : AbstractPublicKeyEntryDecoder<SkEcdsaPublicKey, PrivateKey>, global::SshdSharp.Common.Config.Keys.KeyEntryResolver<SkEcdsaPublicKey, PrivateKey> {
	public const string KEY_TYPE = "sk-ecdsa-sha2-nistp256@openssh.com";

	public const int MAX_APP_NAME_LENGTH = 1024;

	public static readonly SkECDSAPublicKeyEntryDecoder INSTANCE = new SkECDSAPublicKeyEntryDecoder();

	private const string NO_TOUCH_REQUIRED_HEADER = "no-touch-required";

	private const string VERIFY_REQUIRED_HEADER = "verify-required";

	public SkECDSAPublicKeyEntryDecoder() : base(typeof(SkEcdsaPublicKey), typeof(PrivateKey), Collections.Singleton<string>(KEY_TYPE)) {
	}

	public override SkEcdsaPublicKey DecodePublicKey(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		if (!KEY_TYPE.Equals(keyType)) {
			throw new InvalidKeySpecException("Invalid keyType: " + keyType);
		}
		bool noTouchRequired = ParseBooleanHeader(headers, NO_TOUCH_REQUIRED_HEADER, false);
		bool verifyRequired = ParseBooleanHeader(headers, VERIFY_REQUIRED_HEADER, false);
		ECPublicKey ecPublicKey = ECDSAPublicKeyEntryDecoder.INSTANCE.DecodePublicKey(ECCurves.nistp256, keyData);
		string appName = global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeString(keyData, MAX_APP_NAME_LENGTH);
		return new SkEcdsaPublicKey(appName, noTouchRequired, verifyRequired, ecPublicKey);
	}

	public override SkEcdsaPublicKey ClonePublicKey(PublicKey key0) {
		SkEcdsaPublicKey key = (SkEcdsaPublicKey)key0;
		if (key == null) {
			return null;
		}
		return new SkEcdsaPublicKey(key.AppName, key.IsNoTouchRequired, key.IsVerifyRequired, ECDSAPublicKeyEntryDecoder.INSTANCE.ClonePublicKey(key.DelegatePublicKey));
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		SkEcdsaPublicKey key = (SkEcdsaPublicKey)key0;
		Objects.RequireNonNull<SkEcdsaPublicKey>(key, "No public key provided");
		ECDSAPublicKeyEntryDecoder.EncodePublicKey(s, KEY_TYPE, ECCurves.nistp256, key.DelegatePublicKey.GetW());
		global::SshdSharp.Common.Config.Keys.KeyEntryResolver.EncodeString(s, key.AppName);
		return KEY_TYPE;
	}

	public override PrivateKey ClonePrivateKey(PrivateKey key) {
		throw new System.NotSupportedException("Private key operations are not supported for security keys.");
	}

	public override KeyFactory KeyFactoryInstance {
		get {
			throw new System.NotSupportedException("Private key operations are not supported for security keys.");
		}
	}

	public virtual KeyPair GenerateKeyPair(int keySize) {
		throw new System.NotSupportedException("Private key operations are not supported for security keys.");
	}

	public override global::Sharpen.KeyPairGenerator KeyPairGenerator {
		get {
			throw new System.NotSupportedException("Private key operations are not supported for security keys.");
		}
	}
}
