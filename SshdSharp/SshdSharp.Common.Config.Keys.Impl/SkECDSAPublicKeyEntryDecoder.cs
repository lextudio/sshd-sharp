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
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using SkEcdsaPublicKey = SshdSharp.Common.Config.Keys.U2f.SkEcdsaPublicKey;

public class SkECDSAPublicKeyEntryDecoder : AbstractPublicKeyEntryDecoder<SkEcdsaPublicKey, PrivateKey>, global::SshdSharp.Common.Config.Keys.IKeyEntryResolver<SkEcdsaPublicKey, PrivateKey> {
	[Sharpen.JavaName("KEY_TYPE")] public const string KeyType = "sk-ecdsa-sha2-nistp256@openssh.com";

	[Sharpen.JavaName("MAX_APP_NAME_LENGTH")] public const int MaxAppNameLength = 1024;

	[Sharpen.JavaName("INSTANCE")] public static readonly SkECDSAPublicKeyEntryDecoder Instance = new SkECDSAPublicKeyEntryDecoder();

	[Sharpen.JavaName("NO_TOUCH_REQUIRED_HEADER")] private const string NoTouchRequiredHeader = "no-touch-required";

	[Sharpen.JavaName("VERIFY_REQUIRED_HEADER")] private const string VerifyRequiredHeader = "verify-required";

	public SkECDSAPublicKeyEntryDecoder() : base(typeof(SkEcdsaPublicKey), typeof(PrivateKey), Collections.Singleton<string>(KeyType)) {
	}

	public override SkEcdsaPublicKey DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		if (!KeyType.Equals(keyType)) {
			throw new InvalidKeySpecException("Invalid keyType: " + keyType);
		}
		bool noTouchRequired = ParseBooleanHeader(headers, NoTouchRequiredHeader, false);
		bool verifyRequired = ParseBooleanHeader(headers, VerifyRequiredHeader, false);
		ECPublicKey ecPublicKey = ECDSAPublicKeyEntryDecoder.Instance.DecodePublicKey(ECCurves.nistp256, keyData);
		string appName = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(keyData, MaxAppNameLength);
		return new SkEcdsaPublicKey(appName, noTouchRequired, verifyRequired, ecPublicKey);
	}

	public override SkEcdsaPublicKey ClonePublicKey(PublicKey key0) {
		SkEcdsaPublicKey key = (SkEcdsaPublicKey)key0;
		if (key == null) {
			return null;
		}
		return new SkEcdsaPublicKey(key.AppName, key.IsNoTouchRequired, key.IsVerifyRequired, ECDSAPublicKeyEntryDecoder.Instance.ClonePublicKey(key.DelegatePublicKey));
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		SkEcdsaPublicKey key = (SkEcdsaPublicKey)key0;
		Objects.RequireNonNull<SkEcdsaPublicKey>(key, "No public key provided");
		ECDSAPublicKeyEntryDecoder.EncodePublicKey(s, KeyType, ECCurves.nistp256, key.DelegatePublicKey.GetW());
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(s, key.AppName);
		return KeyType;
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
