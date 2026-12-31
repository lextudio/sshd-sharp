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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <typeparam name="PUB">Type of <c>PublicKey</c></typeparam>
/// <typeparam name="PRV">Type of <c>PrivateKey</c></typeparam>
[Sharpen.JavaName("KeyEntryResolver")]
public interface IKeyEntryResolver<out PUB, out PRV> : IIdentityResourceLoader<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	/// <param name="keySize">Key size in bits</param>
	/// <returns>A <c>KeyPair</c> with the specified key size</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> if unable to generate the pair</remarks>
	KeyPair GenerateKeyPair(int keySize) {
		global::Sharpen.KeyPairGenerator gen = KeyPairGenerator;
		gen.Initialize(keySize);
		return gen.GenerateKeyPair();
	}

	/// <param name="kp">The <c>KeyPair</c> to be cloned - ignored if <c>null</c></param>
	/// <returns>A cloned pair (or <c>null</c> if no original pair)</returns>
	/// <seealso cref="IIdentityResourceLoader{PUB,PRV}.PublicKeyType"/>
	/// <seealso cref="IIdentityResourceLoader{PUB,PRV}.PrivateKeyType"/>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to clone - e.g., provided key pair does not contain keys of the
	///                                  expected type
	/// </remarks>
	KeyPair CloneKeyPair(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		PUB pubCloned = default;
		PublicKey pubOriginal = kp.GetPublic();
		System.Type pubExpected = PublicKeyType;
		if (pubOriginal != null) {
			System.Type orgType = pubOriginal.GetType();
			if (!pubExpected.IsAssignableFrom(orgType)) {
				throw new InvalidKeyException("Mismatched public key types: expected=" + pubExpected.GetSimpleName() + ", actual=" + orgType.GetSimpleName());
			}
			PUB castPub = ((PUB)pubExpected.Cast(pubOriginal));
			pubCloned = ClonePublicKey(castPub);
		}
		PRV prvCloned = default;
		PrivateKey prvOriginal = kp.GetPrivate();
		System.Type prvExpected = PrivateKeyType;
		if (prvOriginal != null) {
			System.Type orgType = prvOriginal.GetType();
			if (!prvExpected.IsAssignableFrom(orgType)) {
				throw new InvalidKeyException("Mismatched private key types: expected=" + prvExpected.GetSimpleName() + ", actual=" + orgType.GetSimpleName());
			}
			PRV castPrv = ((PRV)prvExpected.Cast(prvOriginal));
			prvCloned = ClonePrivateKey(castPrv);
		}
		return new KeyPair(pubCloned, prvCloned);
	}

	/// <param name="key">The <c>PublicKey</c> to clone - ignored if <c>null</c></param>
	/// <returns>The cloned key (or <c>null</c> if no original key)</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to clone the key</remarks>
	PUB ClonePublicKey(PublicKey key);

	/// <param name="key">The <c>PrivateKey</c> to clone - ignored if <c>null</c></param>
	/// <returns>The cloned key (or <c>null</c> if no original key)</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to clone the key</remarks>
	PRV ClonePrivateKey(PrivateKey key);

	/// <summary>A <c>KeyPairGenerator</c> suitable for this decoder</summary>
	/// <value>A <c>KeyPairGenerator</c> suitable for this decoder</value>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to create the generator</remarks>
	global::Sharpen.KeyPairGenerator KeyPairGenerator { get; }

	/// <summary>A <c>KeyFactory</c> suitable for the specific decoder type</summary>
	/// <value>A <c>KeyFactory</c> suitable for the specific decoder type</value>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to create one</remarks>
	KeyFactory KeyFactoryInstance { get; }
}

public static class IKeyEntryResolver {
	public static int EncodeString(OutputStream s, string v) {
		return IKeyEntryResolver.EncodeString(s, v, StandardCharsets.UTF_8);
	}

	public static int EncodeString(OutputStream s, string v, string charset) {
		return IKeyEntryResolver.EncodeString(s, v, Charset.ForName(charset));
	}

	public static int EncodeString(OutputStream s, string v, Charset cs) {
		return IKeyEntryResolver.WriteRLEBytes(s, v.GetBytes(cs));
	}

	public static int EncodeBigInt(OutputStream s, BigInteger v) {
		return IKeyEntryResolver.WriteRLEBytes(s, v.ToByteArray());
	}

	public static int WriteRLEBytes(OutputStream s, params byte[] bytes) {
		return IKeyEntryResolver.WriteRLEBytes(s, bytes, 0, bytes.Length);
	}

	public static int WriteRLEBytes(OutputStream s, byte[] bytes, int off, int len) {
		byte[] lenBytes = IKeyEntryResolver.EncodeInt(s, len);
		s.Write(bytes, off, len);
		return lenBytes.Length + len;
	}

	public static byte[] EncodeInt(OutputStream s, int v) {
		byte[] bytes = new byte[] { (byte)((v >> 24) & 0xFF), (byte)((v >> 16) & 0xFF), (byte)((v >> 8) & 0xFF), (byte)(v & 0xFF) };
		s.Write(bytes);
		return bytes;
	}

	public static string DecodeString(InputStream s, int maxChars) {
		return IKeyEntryResolver.DecodeString(s, StandardCharsets.UTF_8, maxChars);
	}

	public static string DecodeString(InputStream s, string charset, int maxChars) {
		return IKeyEntryResolver.DecodeString(s, Charset.ForName(charset), maxChars);
	}

	public static string DecodeString(InputStream s, Charset cs, int maxChars) {
		byte[] bytes = IKeyEntryResolver.ReadRLEBytes(s, maxChars * 4);
		return Strings.New(bytes, cs);
	}

	public static BigInteger DecodeBigInt(InputStream s) {
		return new BigInteger(IKeyEntryResolver.ReadRLEBytes(s, IIdentityResourceLoader.MaxBigintOctetsCount));
	}

	public static byte[] ReadRLEBytes(InputStream s, int maxAllowed) {
		int len = IKeyEntryResolver.DecodeInt(s);
		if (len > maxAllowed) {
			throw new StreamCorruptedException("Requested block length (" + len + ") exceeds max. allowed (" + maxAllowed + ")");
		}
		if (len < 0) {
			throw new StreamCorruptedException("Negative block length requested: " + len);
		}
		byte[] bytes = new byte[len];
		IoUtils.ReadFully(s, bytes);
		return bytes;
	}

	public static int DecodeInt(InputStream s) {
		byte[] bytes = new byte[] { 0, 0, 0, 0 };
		IoUtils.ReadFully(s, bytes);
		return ((bytes[0] & 0xFF) << 24) | ((bytes[1] & 0xFF) << 16) | ((bytes[2] & 0xFF) << 8) | (bytes[3] & 0xFF);
	}

	public static Map.Entry<string, int?> DecodeString(byte[] buf, int maxChars) {
		return IKeyEntryResolver.DecodeString(buf, 0, NumberUtils.Length(buf), maxChars);
	}

	public static Map.Entry<string, int?> DecodeString(byte[] buf, int offset, int available, int maxChars) {
		return IKeyEntryResolver.DecodeString(buf, offset, available, StandardCharsets.UTF_8, maxChars);
	}

	public static Map.Entry<string, int?> DecodeString(byte[] buf, Charset cs, int maxChars) {
		return IKeyEntryResolver.DecodeString(buf, 0, NumberUtils.Length(buf), cs, maxChars);
	}

	/// <summary>Decodes a run-length encoded string</summary>
	/// <param name="buf">The buffer with the data bytes</param>
	/// <param name="offset">The offset in the buffer to decode the string</param>
	/// <param name="available">The max. available data starting from the offset</param>
	/// <param name="cs">The <c>Charset</c> to use to decode the string</param>
	/// <param name="maxChars">
	/// Max. allowed characters in string - if more than that is encoded then an
	///                   <c>IndexOutOfBoundsException</c> will be thrown
	/// </param>
	/// <returns>The decoded string + the offset of the next byte after it</returns>
	/// <seealso cref="IKeyEntryResolver.ReadRLEBytes"/>
	public static Map.Entry<string, int?> DecodeString(byte[] buf, int offset, int available, Charset cs, int maxChars) {
		Map.Entry<byte[], int?> result = IKeyEntryResolver.ReadRLEBytes(buf, offset, available, maxChars * 4);
		byte[] bytes = result.GetKey();
		int? nextOffset = result.GetValue();
		return new AbstractMap.SimpleImmutableEntry<string, int?>(Strings.New(bytes, cs), nextOffset);
	}

	public static Map.Entry<byte[], int?> ReadRLEBytes(byte[] buf, int maxAllowed) {
		return IKeyEntryResolver.ReadRLEBytes(buf, 0, NumberUtils.Length(buf), maxAllowed);
	}

	/// <summary>Decodes a run-length encoded byte array</summary>
	/// <param name="buf">The buffer with the data bytes</param>
	/// <param name="offset">The offset in the buffer to decode the array</param>
	/// <param name="available">The max. available data starting from the offset</param>
	/// <param name="maxAllowed">
	/// Max. allowed data in decoded buffer - if more than that is encoded then an
	///                    <c>IndexOutOfBoundsException</c> will be thrown
	/// </param>
	/// <returns>The decoded data buffer + the offset of the next byte after it</returns>
	public static Map.Entry<byte[], int?> ReadRLEBytes(byte[] buf, int offset, int available, int maxAllowed) {
		int len = IKeyEntryResolver.DecodeInt(buf, offset, available);
		if (len > maxAllowed) {
			throw new System.IndexOutOfRangeException("Requested block length (" + len + ") exceeds max. allowed (" + maxAllowed + ")");
		}
		if (len < 0) {
			throw new System.IndexOutOfRangeException("Negative block length requested: " + len);
		}
		available -= Integer.BYTES;
		if (len > available) {
			throw new System.IndexOutOfRangeException("Requested block length (" + len + ") exceeds remaing (" + available + ")");
		}
		byte[] bytes = new byte[len];
		offset += Integer.BYTES;
		JavaSystem.Arraycopy(buf, offset, bytes, 0, len);
		return new AbstractMap.SimpleImmutableEntry<byte[], int?>(bytes, Integer.ValueOf(offset + len));
	}

	public static int DecodeInt(byte[] buf) {
		return IKeyEntryResolver.DecodeInt(buf, 0, NumberUtils.Length(buf));
	}

	public static int DecodeInt(byte[] buf, int offset, int available) {
		if (available < Integer.BYTES) {
			throw new System.IndexOutOfRangeException("Available data length (" + available + ") cannot accommodate integer encoding");
		}
		return ((buf[offset] & 0xFF) << 24) | ((buf[offset + 1] & 0xFF) << 16) | ((buf[offset + 2] & 0xFF) << 8) | (buf[offset + 3] & 0xFF);
	}
}
