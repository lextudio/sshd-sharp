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
using EdDSAUtils = SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSAUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkED25519PublicKey = SshdSharp.Common.Config.Keys.U2f.SkED25519PublicKey;

public class SkED25519PublicKeyEntryDecoder : AbstractPublicKeyEntryDecoder<SkED25519PublicKey, PrivateKey>, global::SshdSharp.Common.Config.Keys.IKeyEntryResolver<SkED25519PublicKey, PrivateKey> {
	[Sharpen.JavaName("KEY_TYPE")] public const string KeyType = "sk-ssh-ed25519@openssh.com";

	[Sharpen.JavaName("MAX_APP_NAME_LENGTH")] public const int MaxAppNameLength = 1024;

	[Sharpen.JavaName("INSTANCE")] public static readonly SkED25519PublicKeyEntryDecoder Instance = new SkED25519PublicKeyEntryDecoder();

	[Sharpen.JavaName("NO_TOUCH_REQUIRED_HEADER")] private const string NoTouchRequiredHeader = "no-touch-required";

	[Sharpen.JavaName("VERIFY_REQUIRED_HEADER")] private const string VerifyRequiredHeader = "verify-required";

	public SkED25519PublicKeyEntryDecoder() : base(typeof(SkED25519PublicKey), typeof(PrivateKey), Collections.Singleton<string>(KeyType)) {
	}

	public override SkED25519PublicKey DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		if (!KeyType.Equals(keyType)) {
			throw new InvalidKeySpecException("Invalid keyType: " + keyType);
		}
		bool noTouchRequired = ParseBooleanHeader(headers, NoTouchRequiredHeader, false);
		bool verifyRequired = ParseBooleanHeader(headers, VerifyRequiredHeader, false);
		PublicKey pk = SecurityUtils.GetEDDSAPublicKeyEntryDecoder().DecodePublicKey(session, IKeyPairProvider.SshEd25519, keyData, headers);
		string appName = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(keyData, MaxAppNameLength);
		return new SkED25519PublicKey(appName, noTouchRequired, verifyRequired, pk);
	}

	public override SkED25519PublicKey ClonePublicKey(PublicKey key0) {
		SkED25519PublicKey key = (SkED25519PublicKey)key0;
		if (key == null) {
			return null;
		}
		return new SkED25519PublicKey(key.AppName, key.IsNoTouchRequired, key.IsVerifyRequired, key.DelegatePublicKey);
	}

	public override string EncodePublicKey(OutputStream s, PublicKey key0) {
		SkED25519PublicKey key = (SkED25519PublicKey)key0;
		Objects.RequireNonNull<SkED25519PublicKey>(key, "No public key provided");
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(s, KeyType);
		try {
			byte[] keyData = EdDSAUtils.GetBytes(key.DelegatePublicKey);
			global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(s, keyData);
		}
		catch (InvalidKeyException e) {
			throw new System.IO.IOException(e.Message, e);
		}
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
