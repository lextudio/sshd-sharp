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
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using ICipherInformation = SshdSharp.Common.Cipher.ICipherInformation;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class AESPrivateKeyObfuscator : AbstractPrivateKeyObfuscator {
	public const string CIPHER_NAME = "AES";

	[Sharpen.JavaName("INSTANCE")] public static readonly AESPrivateKeyObfuscator Instance = new AESPrivateKeyObfuscator();

	public AESPrivateKeyObfuscator() : base(CIPHER_NAME) {
	}

	public override List<int?> SupportedKeySizes => GetAvailableKeyLengths();

	public override byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt) {
		int keyLength = ResolveKeyLength(encContext);
		byte[] keyValue = DeriveEncryptionKey(encContext, keyLength / Byte.SIZE);
		return ApplyPrivateKeyCipher(bytes, encContext, keyLength, keyValue, encryptIt);
	}

	protected internal override int ResolveInitializationVectorLength(PrivateKeyEncryptionContext encContext) {
		int keyLength = ResolveKeyLength(encContext);
		ICipherInformation ci = ResolveCipherInformation(keyLength, encContext.CipherMode);
		if (ci == null) {
			throw new NoSuchAlgorithmException("No match found for " + encContext);
		}
		return ci.IVSize;
	}

	protected internal virtual ICipherInformation ResolveCipherInformation(int keyLength, string cipherMode) {
		Predicate<ICipherInformation> selector = CreateCipherSelector(keyLength, cipherMode);
		return BuiltinCiphers.VALUES.Stream().Filter(selector).FindFirst().OrElse(null);
	}

	protected internal override int ResolveKeyLength(PrivateKeyEncryptionContext encContext) {
		string cipherType = encContext.CipherType;
		try {
			int keyLength = Integer.ParseInt(cipherType);
			List<int?> sizes = SupportedKeySizes;
			foreach (int? s in sizes) {
				if (s.IntValue() == keyLength) {
					return keyLength;
				}
			}
			throw new InvalidKeySpecException("Unknown " + CipherName + " key length: " + cipherType + " - supported: " + sizes);
		}
		catch (NumberFormatException e) {
			throw new InvalidKeySpecException("Bad " + CipherName + " key length (" + cipherType + "): " + e.Message, e);
		}
	}

	/// <returns>
	/// A <c>List</c> of <c>Integer</c>s holding the available key lengths values (in bits) for the JVM.
	///         Note: AES 256 requires special JCE policy extension installation (e.g., for Java 7 see
	///         this
	///         link)
	/// </returns>
	public static List<int?> GetAvailableKeyLengths() {
		return AESPrivateKeyObfuscator.LazyKeyLengthsHolder.KeyLengths;
	}

	public static Predicate<ICipherInformation> CreateCipherSelector(int keyLength, string cipherMode) {
		string xformMode = "/" + cipherMode.ToUpperCase() + "/";
		return new PredicateLambda<ICipherInformation>((c) => CIPHER_NAME.EqualsIgnoreCase(c.Algorithm) && (keyLength == c.KeySize) && c.Transformation.Contains(xformMode));
	}

	internal sealed class LazyKeyLengthsHolder {
		[Sharpen.JavaName("KEY_LENGTHS")] internal static readonly List<int?> KeyLengths = Collections.UnmodifiableList<int?>(DetectSupportedKeySizes());

		internal LazyKeyLengthsHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}

		// AES 256 requires special JCE policy extension installation
		internal static List<int?> DetectSupportedKeySizes() {
			List<int?> sizes = new ArrayList<int?>();
			for (int keyLength = 128; keyLength < Short.MAX_VALUE; keyLength += 64) {
				try {
					byte[] keyAsBytes = new byte[keyLength / Byte.SIZE];
					Key key = new SecretKeySpec(keyAsBytes, CIPHER_NAME);
					Cipher c = SecurityUtils.GetCipher(CIPHER_NAME);
					c.Init(Cipher.DECRYPT_MODE, key);
					sizes.Add(Integer.ValueOf(keyLength));
				}
				catch (GeneralSecurityException e) {
					return sizes;
				}
			}
			throw new System.InvalidOperationException("No limit encountered: " + sizes);
		}
	}
}
