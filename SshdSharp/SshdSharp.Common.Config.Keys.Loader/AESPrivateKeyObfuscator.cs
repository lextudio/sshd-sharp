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
using CipherInformation = SshdSharp.Common.Cipher.CipherInformation;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class AESPrivateKeyObfuscator : AbstractPrivateKeyObfuscator {
	public const string CIPHER_NAME = "AES";

	public static readonly AESPrivateKeyObfuscator INSTANCE = new AESPrivateKeyObfuscator();

	public AESPrivateKeyObfuscator() : base(CIPHER_NAME) {
	}

	public override List<int?> GetSupportedKeySizes() {
		return GetAvailableKeyLengths();
	}

	public override byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt) {
		int keyLength = ResolveKeyLength(encContext);
		byte[] keyValue = DeriveEncryptionKey(encContext, keyLength / Byte.SIZE);
		return ApplyPrivateKeyCipher(bytes, encContext, keyLength, keyValue, encryptIt);
	}

	protected internal override int ResolveInitializationVectorLength(PrivateKeyEncryptionContext encContext) {
		int keyLength = ResolveKeyLength(encContext);
		CipherInformation ci = ResolveCipherInformation(keyLength, encContext.GetCipherMode());
		if (ci == null) {
			throw new NoSuchAlgorithmException("No match found for " + encContext);
		}
		return ci.GetIVSize();
	}

	protected internal virtual CipherInformation ResolveCipherInformation(int keyLength, string cipherMode) {
		Predicate<CipherInformation> selector = CreateCipherSelector(keyLength, cipherMode);
		return BuiltinCiphers.VALUES.Stream().Filter(selector).FindFirst().OrElse(null);
	}

	protected internal override int ResolveKeyLength(PrivateKeyEncryptionContext encContext) {
		string cipherType = encContext.GetCipherType();
		try {
			int keyLength = Integer.ParseInt(cipherType);
			List<int?> sizes = GetSupportedKeySizes();
			foreach (int? s in sizes) {
				if (s.IntValue() == keyLength) {
					return keyLength;
				}
			}
			throw new InvalidKeySpecException("Unknown " + GetCipherName() + " key length: " + cipherType + " - supported: " + sizes);
		}
		catch (NumberFormatException e) {
			throw new InvalidKeySpecException("Bad " + GetCipherName() + " key length (" + cipherType + "): " + e.Message, e);
		}
	}

	/*
	 * @return A {@link List} of {@link Integer}s holding the available key lengths values (in bits) for the JVM.
	 *         <B>Note:</B> AES 256 requires special JCE policy extension installation (e.g., for Java 7 see
	 *         <A HREF="http://www.oracle.com/technetwork/java/javase/downloads/jce-7-download-432124.html">this
	 *         link</A>)
	 */
	public static List<int?> GetAvailableKeyLengths() {
		return AESPrivateKeyObfuscator.LazyKeyLengthsHolder.KEY_LENGTHS;
	}

	public static Predicate<CipherInformation> CreateCipherSelector(int keyLength, string cipherMode) {
		string xformMode = "/" + cipherMode.ToUpperCase() + "/";
		return new PredicateLambda<CipherInformation>((c) => CIPHER_NAME.EqualsIgnoreCase(c.GetAlgorithm()) && (keyLength == c.GetKeySize()) && c.GetTransformation().Contains(xformMode));
	}

	internal sealed class LazyKeyLengthsHolder {
		internal static readonly List<int?> KEY_LENGTHS = Collections.UnmodifiableList<int?>(DetectSupportedKeySizes());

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
