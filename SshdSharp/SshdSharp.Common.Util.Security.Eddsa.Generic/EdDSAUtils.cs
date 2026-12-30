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
namespace SshdSharp.Common.Util.Security.Eddsa.Generic;

using Sharpen;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;

/*
 * Utilities to extract the raw key bytes from ed25519 or ed448 public keys, in a manner that is independent of the
 * actual concrete key implementation classes.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class EdDSAUtils {
	private const int ED25519_LENGTH = 32;

	// bytes
	private const int ED448_LENGTH = 57;

	// bytes
	// These are the constant prefixes of X.509 encodings of ed25519 and ed448 keys. Appending the actual 32
	// or 57 key bytes yields valid encodings.
	// Sequence, length 42, Sequence, length 5, OID, length 3, O, I, D, Bit String, length 33, zero unused bits
	private static readonly byte[] ED25519_X509_PREFIX = new byte[] { 0x30, 0x2a, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x70, 0x03, 0x21, 0x00 };

	// Sequence, length 67, Sequence, length 5, OID, length 3, O, I, D, Bit String, length 58, zero unused bits
	private static readonly byte[] ED448_X509_PREFIX = new byte[] { 0x30, 0x43, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x71, 0x03, 0x3a, 0x00 };

	// For reconstructing private keys from raw bytes we construct a minimal PKCS#8 encoding, using RFC 5208 (version 0)
	// without the public key and without attributes. This is allowed by RFC 5958 (Asymmetric key packages).
	// Sequence, length 46, (3 bytes: Version 0), Sequence, length 5, OID, length 3, O, I, D, Octet String, length 34,
	// Octet String, length 32
	private static readonly byte[] ED25519_PKCS8_PREFIX = new byte[] { 0x30, 0x2e, 0x02, 0x01, 0x00, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x70, 0x04, 0x22, 0x04, 0x20 };

	// Sequence, length 71, (3 bytes: Version 0), Sequence, length 5, OID, length 3, O, I, D, Octet String, length 59,
	// Octet String, length 57
	private static readonly byte[] ED448_PKCS8_PREFIX = new byte[] { 0x30, 0x47, 0x02, 0x01, 0x00, 0x30, 0x05, 0x06, 0x03, 0x2b, 0x65, 0x71, 0x04, 0x3b, 0x04, 0x39 };

	// The first two numbers of the dotted notation are combined into one byte: (1 * 40 + 3) = 43 = 0x2b
	private static readonly byte[] ED25519_OID = new byte[] { 0x2b, 0x65, 0x70 };

	// 1.3.101.112
	private static readonly byte[] ED448_OID = new byte[] { 0x2b, 0x65, 0x71 };

	// 1.3.101.113
	private EdDSAUtils() {
		throw new System.InvalidOperationException("No instantiation");
	}

	private static bool ArrayEq(byte[] a, byte[] b) {
		if (a == null && b == null) {
			return true;
		}
		if (a == null || b == null) {
			return false;
		}
		int unequal = a.Length ^ b.Length;
		int length = JavaMath.Min(a.Length, b.Length);
		for (int i = 0; i < length; i++) {
			unequal |= (sbyte)a[i] ^ (sbyte)b[i];
		}
		return unequal == 0;
	}

	private static bool StartsWith(byte[] data, byte[] prefix) {
		if (data == null || prefix == null || prefix.Length == 0 || data.Length < prefix.Length) {
			return false;
		}
		int unequal = 0;
		int length = prefix.Length;
		for (int i = 0; i < length; i++) {
			unequal |= (sbyte)data[i] ^ (sbyte)prefix[i];
		}
		return unequal == 0;
	}

	/*
	 * Retrieves the raw key bytes from an ed25519 or ed448 {@link PublicKey}.
	 *
	 * @param  key                 {@link PublicKey} to get the bytes of
	 * @return                     the raw key bytes
	 * @throws InvalidKeyException if the key is not an ed25519 or ed448 key, or if it doesn't use X.509 encoding
	 */
	public static byte[] GetBytes(PublicKey key) {
		// Extract the public key bytes from the X.509 encoding (last n bytes, depending on the OID).
		if (!"X.509".EqualsIgnoreCase(key.GetFormat())) {
			throw new InvalidKeyException("Cannot extract public key bytes from a non-X.509 encoding");
		}
		byte[] encoded = key.GetEncoded();
		if (encoded == null) {
			throw new InvalidKeyException("Public key " + key.GetType().GetCanonicalName() + " does not support encoding");
		}
		int n;
		if (encoded.Length == ED25519_LENGTH + ED25519_X509_PREFIX.Length && StartsWith(encoded, ED25519_X509_PREFIX)) {
			n = ED25519_LENGTH;
		}
		else if (encoded.Length == ED448_LENGTH + ED448_X509_PREFIX.Length && StartsWith(encoded, ED448_X509_PREFIX)) {
			n = ED448_LENGTH;
		}
		else {
			throw new InvalidKeyException("Public key is neither ed25519 nor ed448");
		}
		return Arrays.CopyOfRange(encoded, encoded.Length - n, encoded.Length);
	}

	/*
	 * Retrieves the raw key bytes from an ed25519 or ed448 {@link PrivateKey}.
	 *
	 * @param  key                 {@link PrivateKey} to get the bytes of
	 * @return                     the raw key bytes
	 * @throws InvalidKeyException if the key is not an ed25519 or ed448 key, or if it doesn't use PKCS#8 encoding
	 */
	public static byte[] GetBytes(PrivateKey key) {
		// Extract the private key bytes from the PKCS#8 encoding.
		if (!"PKCS#8".EqualsIgnoreCase(key.GetFormat())) {
			throw new InvalidKeyException("Cannot extract private key bytes from a non-PKCS#8 encoding");
		}
		byte[] encoded = key.GetEncoded();
		if (encoded == null) {
			throw new InvalidKeyException("Private key " + key.GetType().GetCanonicalName() + " does not support encoding");
		}
		try {
			return Asn1Parse(encoded);
		}
		finally {
			Arrays.Fill(encoded, unchecked((byte)(0)));
		}
	}

	/*
	 * Extracts the private key bytes from an encoded EdDSA private key by parsing the bytes as ASN.1 according to RFC
	 * 5958 (PKCS #8 encoding):
	 *
	 * <pre>
	 * OneAsymmetricKey ::= SEQUENCE {
	 *   version Version,
	 *   privateKeyAlgorithm PrivateKeyAlgorithmIdentifier,
	 *   privateKey PrivateKey,
	 *   ...
	 * }
	 *
	 * Version ::= INTEGER
	 * PrivateKeyAlgorithmIdentifier ::= AlgorithmIdentifier
	 * PrivateKey ::= OCTET STRING
	 *
	 * AlgorithmIdentifier  ::=  SEQUENCE  {
	 *   algorithm   OBJECT IDENTIFIER,
	 *   parameters  ANY DEFINED BY algorithm OPTIONAL
	 * }
	 * </pre>
	 * <p>
	 * and RFC 8410: "... when encoding a OneAsymmetricKey object, the private key is wrapped in a CurvePrivateKey
	 * object and wrapped by the OCTET STRING of the 'privateKey' field."
	 * </p>
	 *
	 * <pre>
	 * CurvePrivateKey ::= OCTET STRING
	 * </pre>
	 *
	 * @param  encoded             encoded private key to extract the private key bytes from
	 * @return                     the extracted private key bytes
	 * @throws InvalidKeyException if the private key cannot be extracted
	 * @see                        <a href="https://tools.ietf.org/html/rfc5958">RFC 5958</a>
	 * @see                        <a href="https://tools.ietf.org/html/rfc8410">RFC 8410</a>
	 */
	private static byte[] Asn1Parse(byte[] encoded) {
		byte[] privateKey = null;
		try {
			using (DERParser byteParser = new DERParser(encoded))
			using (DERParser oneAsymmetricKey = byteParser.ReadObject().CreateParser())
			{
				oneAsymmetricKey.ReadObject();
				// Skip version
				int n;
				using (DERParser algorithmIdentifier = oneAsymmetricKey.ReadObject().CreateParser())
				{
					byte[] oid = algorithmIdentifier.ReadObject().GetValue();
					if (ArrayEq(ED25519_OID, oid)) {
						n = ED25519_LENGTH;
					}
					else if (ArrayEq(ED448_OID, oid)) {
						n = ED448_LENGTH;
					}
					else {
						throw new InvalidKeyException("Private key is neither ed25519 nor ed448");
					}
				}
				privateKey = oneAsymmetricKey.ReadObject().GetValue();
				// The last n bytes of this must be the private key bytes.
				return Arrays.CopyOfRange(privateKey, privateKey.Length - n, privateKey.Length);
				// Depending on the version there may be optional stuff following, but we don't care about that.
			}
		}
		catch (System.IO.IOException e) {
			throw new InvalidKeyException("Cannot parse EdDSA private key", e);
		}
		finally {
			if (privateKey != null) {
				Arrays.Fill(privateKey, unchecked((byte)(0)));
			}
		}
	}

	/*
	 * Creates a {@link KeySpec} for re-creating an ed25519 or ed448 public key from the raw key bytes.
	 *
	 * @param  keyData             the raw key bytes
	 * @return                     the {@link KeySpec}
	 * @throws InvalidKeyException if the key bytes do not have the appropriate length for an ed25519 or ed448 key
	 */
	public static KeySpec CreatePublicKeySpec(byte[] keyData) {
		// Create an X.509 encoding for ed25519 or ed448, depending on the length of keyData.
		if (keyData.Length == ED25519_LENGTH) {
			byte[] x509 = Arrays.CopyOf(ED25519_X509_PREFIX, ED25519_X509_PREFIX.Length + ED25519_LENGTH);
			JavaSystem.Arraycopy(keyData, 0, x509, ED25519_X509_PREFIX.Length, ED25519_LENGTH);
			return new X509EncodedKeySpec(x509);
		}
		else if (keyData.Length == ED448_LENGTH) {
			byte[] x509 = Arrays.CopyOf(ED448_X509_PREFIX, ED448_X509_PREFIX.Length + ED448_LENGTH);
			JavaSystem.Arraycopy(keyData, 0, x509, ED448_X509_PREFIX.Length, ED448_LENGTH);
			return new X509EncodedKeySpec(x509);
		}
		throw new InvalidKeyException("Public key data is neither ed25519 nor ed448");
	}

	/*
	 * Creates a {@link KeySpec} for re-creating an ed25519 or ed448 public key from the raw key bytes.
	 *
	 * @param  keyData             the raw key bytes
	 * @return                     the {@link KeySpec}
	 * @throws InvalidKeyException if the key bytes do not have the appropriate length for an ed25519 or ed448 key
	 */
	public static KeySpec CreatePrivateKeySpec(byte[] keyData) {
		// Create a PKCS#8 encoding for ed25519 or ed448, depending on the length of keyData.
		if (keyData.Length == ED25519_LENGTH) {
			byte[] pkcs8 = Arrays.CopyOf(ED25519_PKCS8_PREFIX, ED25519_PKCS8_PREFIX.Length + ED25519_LENGTH);
			try {
				JavaSystem.Arraycopy(keyData, 0, pkcs8, ED25519_PKCS8_PREFIX.Length, ED25519_LENGTH);
				return new PKCS8EncodedKeySpec(pkcs8);
			}
			finally {
				Arrays.Fill(pkcs8, unchecked((byte)(0)));
			}
		}
		else if (keyData.Length == ED448_LENGTH) {
			byte[] pkcs8 = Arrays.CopyOf(ED448_PKCS8_PREFIX, ED448_PKCS8_PREFIX.Length + ED448_LENGTH);
			try {
				JavaSystem.Arraycopy(keyData, 0, pkcs8, ED448_PKCS8_PREFIX.Length, ED448_LENGTH);
				return new PKCS8EncodedKeySpec(pkcs8);
			}
			finally {
				Arrays.Fill(pkcs8, unchecked((byte)(0)));
			}
		}
		throw new InvalidKeyException("Private key data is neither ed25519 nor ed448");
	}
}
