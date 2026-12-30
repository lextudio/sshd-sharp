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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DESPrivateKeyObfuscator : AbstractPrivateKeyObfuscator {
	public const int DEFAULT_KEY_LENGTH = 24;

	public static readonly List<int?> AVAILABLE_KEY_LENGTHS = Collections.UnmodifiableList<int?>(Collections.SingletonList<int?>(Integer.ValueOf(DEFAULT_KEY_LENGTH)));

	public static readonly DESPrivateKeyObfuscator INSTANCE = new DESPrivateKeyObfuscator();

	public DESPrivateKeyObfuscator() : base("DES") {
	}

	public override byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt) {
		PrivateKeyEncryptionContext effContext = ResolveEffectiveContext(encContext);
		byte[] keyValue = DeriveEncryptionKey(effContext, DEFAULT_KEY_LENGTH);
		return ApplyPrivateKeyCipher(bytes, effContext, keyValue.Length * Byte.SIZE, keyValue, encryptIt);
	}

	public override List<int?> GetSupportedKeySizes() {
		return AVAILABLE_KEY_LENGTHS;
	}

	protected internal override int ResolveKeyLength(PrivateKeyEncryptionContext encContext) {
		return DEFAULT_KEY_LENGTH;
	}

	protected internal override int ResolveInitializationVectorLength(PrivateKeyEncryptionContext encContext) {
		return 8;
	}

	public static PrivateKeyEncryptionContext ResolveEffectiveContext(PrivateKeyEncryptionContext encContext) {
		if (encContext == null) {
			return null;
		}
		string cipherName = encContext.GetCipherName();
		string cipherType = encContext.GetCipherType();
		PrivateKeyEncryptionContext effContext = encContext;
		if ("EDE3".EqualsIgnoreCase(cipherType)) {
			cipherName += "ede";
			effContext = encContext.Clone();
			effContext.SetCipherName(cipherName);
		}
		return effContext;
	}
}
