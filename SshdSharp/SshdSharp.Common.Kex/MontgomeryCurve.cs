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
using KeySizeIndicator = SshdSharp.Common.Keyprovider.KeySizeIndicator;
using OptionalFeature = SshdSharp.Common.OptionalFeature;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * Provides implementation details for Montgomery curves and their key exchange algorithms Curve25519/X25519 and
 * Curve448/X448 specified in RFC 7748 and RFC 8731. Montgomery curves provide improved security and flexibility over
 * Weierstrass curves used in ECDH.
 *
 * @see <a href="https://tools.ietf.org/html/rfc7748">RFC 7748</a>
 * @see <a href="https://tools.ietf.org/html/rfc8731">RFC 8731</a>
 */
public class MontgomeryCurve : Sharpen.Enum, KeySizeIndicator, CurveSizeIndicator, OptionalFeature {
	/*
	 * The "magic" bytes below are the beginning of a DER encoding of the ASN.1 of the SubjectPublicKeyInfo as specified
	 * in <a href="https://tools.ietf.org/html/rfc8410">RFC 8410</a>, sections 3 and 4.
	 *
	 * <pre>
	 * AlgorithmIdentifier  ::=  SEQUENCE  {
	 *   algorithm   OBJECT IDENTIFIER,
	 *   parameters  ANY DEFINED BY algorithm OPTIONAL -- absent for these keys
	 * }
	 * SubjectPublicKeyInfo ::= SEQUENCE {
	 *   algorithm AlgorithmIdentifier,
	 *   subjectPublicKey BIT STRING
	 * }
	 * </pre>
	 * <p>
	 * If we take it apart the first one for x25519:
	 * </p>
	 *
	 * <pre>
	 *   0x30  - SEQUENCE (start of SubjectPublicKeyInfo)
	 *   0x2a  -  of 42 bytes
	 *     0x30  - SEQUENCE (start of AlgorithmIdentifier)
	 *     0x05  -  of 5 bytes
	 *       0x06  - OID
	 *       0x03  -  of 3 bytes
	 *         0x2b  -  1 3 (encoded as 1*40 + 3 = 43 = 0x2b)
	 *         0x65  -  101
	 *         0x6e  -  110
	 *     0x03  - BIT STRING
	 *     0x21  -  of 33 bytes
	 *         0x00  -  NUL byte
	 * </pre>
	 * <p>
	 * If one appends now the 32 public key bytes, the DER encoding for the x25519 public key is complete. The NUL byte
	 * at the end ensures that the raw key bytes appended are always interpreted as unsigned, even if the most
	 * significant bit is set.
	 * </p>
	 * <p>
	 * The OID for x25519 is { 1 3 101 110 }, for x448 { 1 3 101 111 }.
	 * </p>
	 */
	/*
	 * X25519 uses Curve25519 and SHA-256 with a 32-byte key size.
	 */
	public static readonly MontgomeryCurve x25519 = (MontgomeryCurve)new MontgomeryCurve("X25519", 32, new byte[] { 0x30, 0x2a, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x6e, 0x03, 0x21, 0x00 }).Init("x25519", 0);

	/*
	 * X448 uses Curve448 and SHA-512 with a 56-byte key size.
	 */
	public static readonly MontgomeryCurve x448 = (MontgomeryCurve)new MontgomeryCurve("X448", 56, new byte[] { 0x30, 0x42, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x6f, 0x03, 0x39, 0x00 }).Init("x448", 1);

	private static readonly MontgomeryCurve[] values_ = { x25519, x448 };

	public static MontgomeryCurve[] Values() {
		return (MontgomeryCurve[])values_.Clone();
	}

	public static MontgomeryCurve ValueOf(string name) {
		return (MontgomeryCurve)Sharpen.Enum.ValueOf(typeof(MontgomeryCurve), name);
	}

	private readonly string algorithm;

	private readonly int keySize;

	private readonly bool supported;

	private readonly KeyPairGenerator keyPairGenerator;

	private readonly KeyFactory keyFactory;

	private readonly byte[] encodedPublicKeyPrefix;

	internal MontgomeryCurve(string algorithm, int keySize, byte[] encodedPublicKeyPrefix) {
		this.algorithm = algorithm;
		this.keySize = keySize;
		this.encodedPublicKeyPrefix = encodedPublicKeyPrefix;
		bool isSupported;
		KeyPairGenerator generator = null;
		KeyFactory factory = null;
		try {
			SecurityUtils.GetKeyAgreement(algorithm);
			generator = SecurityUtils.GetKeyPairGenerator(algorithm);
			factory = SecurityUtils.GetKeyFactory(algorithm);
			isSupported = true;
		}
		catch (GeneralSecurityException ignored) {
			isSupported = false;
		}
		this.supported = isSupported;
		keyPairGenerator = generator;
		keyFactory = factory;
	}

	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public virtual int GetByteLength() {
		return keySize;
	}

	public virtual int GetKeySize() {
		return GetByteLength() * Byte.SIZE;
	}

	public virtual bool IsSupported() {
		return supported && !SecurityUtils.IsFipsMode();
	}

	public virtual KeyAgreement CreateKeyAgreement() {
		return SecurityUtils.GetKeyAgreement(algorithm);
	}

	public virtual KeyPair GenerateKeyPair() {
		lock (this) {
			return keyPairGenerator.GenerateKeyPair();
		}
	}

	public virtual byte[] Encode(PublicKey key) {
		// Per the ASN.1 of SubjectPublicKeyInfo, the key must be the last keySize bytes of the X.509 encoding
		byte[] subjectPublicKeyInfo = key.GetEncoded();
		byte[] result = Arrays.CopyOfRange(subjectPublicKeyInfo, subjectPublicKeyInfo.Length - GetByteLength(), subjectPublicKeyInfo.Length);
		return result;
	}

	public virtual PublicKey Decode(byte[] key) {
		int size = GetByteLength();
		int offset = key.Length - size;
		// We're lenient here and accept a key prefixed by a zero byte.
		if (offset < 0 || offset > 1) {
			throw new InvalidKeySpecException("Provided key has wrong length (" + key.Length + " bytes) for " + GetAlgorithm());
		}
		else if (offset == 1) {
			if (key[0] != 0) {
				throw new InvalidKeySpecException("Provided key for " + GetAlgorithm() + " has extra byte, but it's non-zero: 0x" + Integer.ToHexString(key[0] & 0xFF));
			}
		}
		// Ideally, we'd just parse the key as a BigInteger and then create a XECPublicKeySpec in Java 11
		// BouncyCastle supports a separate API, but we can use the generic X.509 encoding scheme supported by both
		byte[] encoded = Arrays.CopyOf(encodedPublicKeyPrefix, encodedPublicKeyPrefix.Length + size);
		JavaSystem.Arraycopy(key, offset, encoded, encodedPublicKeyPrefix.Length, size);
		return keyFactory.GeneratePublic(new X509EncodedKeySpec(encoded));
	}
}
