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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;

public class DESPrivateKeyObfuscator : AbstractPrivateKeyObfuscator {
	[Sharpen.JavaName("DEFAULT_KEY_LENGTH")] public const int DefaultKeyLength = 24;

	[Sharpen.JavaName("AVAILABLE_KEY_LENGTHS")] public static readonly List<int?> AvailableKeyLengths = Collections.UnmodifiableList<int?>(Collections.SingletonList<int?>(Integer.ValueOf(DefaultKeyLength)));

	[Sharpen.JavaName("INSTANCE")] public static readonly DESPrivateKeyObfuscator Instance = new DESPrivateKeyObfuscator();

	public DESPrivateKeyObfuscator() : base("DES") {
	}

	public override byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt) {
		PrivateKeyEncryptionContext effContext = ResolveEffectiveContext(encContext);
		byte[] keyValue = DeriveEncryptionKey(effContext, DefaultKeyLength);
		return ApplyPrivateKeyCipher(bytes, effContext, keyValue.Length * Byte.SIZE, keyValue, encryptIt);
	}

	public override List<int?> SupportedKeySizes => AvailableKeyLengths;

	protected internal override int ResolveKeyLength(PrivateKeyEncryptionContext encContext) {
		return DefaultKeyLength;
	}

	protected internal override int ResolveInitializationVectorLength(PrivateKeyEncryptionContext encContext) {
		return 8;
	}

	public static PrivateKeyEncryptionContext ResolveEffectiveContext(PrivateKeyEncryptionContext encContext) {
		if (encContext == null) {
			return null;
		}
		string cipherName = encContext.CipherName;
		string cipherType = encContext.CipherType;
		PrivateKeyEncryptionContext effContext = encContext;
		if ("EDE3".EqualsIgnoreCase(cipherType)) {
			cipherName += "ede";
			effContext = encContext.Clone();
			effContext.CipherName = cipherName;
		}
		return effContext;
	}
}
