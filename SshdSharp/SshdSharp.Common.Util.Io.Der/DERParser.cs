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
namespace SshdSharp.Common.Util.Io.Der;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <summary>A bare minimum DER parser - just enough to be able to decode signatures and private keys</summary>
public class DERParser : FilterInputStream {
	/// <summary>
	/// Maximum size of data allowed by <see cref="DERParser.ReadLength"/> - it is a bit arbitrary since one can encode 32-bit length
	/// data, but it is good enough for the keys.
	/// </summary>
	/// <remarks>
	/// Some cryptosystems may have large keys (McEliece: &gt; 1MB) or large signatures. While such large keys are not used
	/// in SSH yet, let's make this value large enough.
	/// </remarks>
	[Sharpen.JavaName("MAX_DER_VALUE_LENGTH")] public const int MaxDerValueLength = 1 << 21;

	// 2 MB
	public DERParser(params byte[] bytes) : this(bytes, 0, NumberUtils.Length(bytes)) {
	}

	public DERParser(byte[] bytes, int offset, int len) : this(new ByteArrayInputStream(bytes, offset, len)) {
	}

	public DERParser(InputStream s) : base(s) {
	}

	/// <summary>
	/// Decode the length of the field. Can only support length encoding up to 4 octets. In BER/DER encoding, length can
	/// be encoded in 2 forms:
	/// </summary>
	/// <returns>The length as integer</returns>
	/// <exception cref="System.IO.IOException">If invalid format found</exception>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>
	/// <para>
	/// Short form - One octet. Bit 8 has value "0" and bits 7-1 give the length.
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// Long form - Two to 127 octets (only 4 is supported here). Bit 8 of first octet has value "1" and bits 7-1 give
	/// the number of additional length octets. Second and following octets give the length, base 256, most significant
	/// digit first.
	/// </para>
	/// </description></item>
	/// </list>
	/// </remarks>
	public virtual int ReadLength() {
		int uByte = Read();
		if (uByte < 0) {
			throw new StreamCorruptedException("Invalid DER: length missing");
		}
		// A single byte short length
		if (uByte <= 127) {
			return uByte;
		}
		int num = uByte & 0x7F;
		if (num == 0) {
			throw new StreamCorruptedException("Invalid DER: length must have at least 1 byte");
		}
		if (num > Integer.BYTES) {
			throw new StreamCorruptedException("Invalid DER: length too large; must be <= " + Integer.BYTES + ": " + num);
		}
		long len = 0;
		for (int i = 0; i < num; i++) {
			uByte = Read();
			if (uByte < 0) {
				throw new StreamCorruptedException("Invalid DER: length data too short: expected=" + num + ", actual=" + i);
			}
			else if (uByte == 0 && len == 0) {
				throw new StreamCorruptedException("Invalid DER: length not in shortest form");
			}
			len = (len << 8) + uByte;
		}
		if (len <= 127) {
			throw new StreamCorruptedException("Invalid DER: length not in shortest form");
		}
		if (len > MaxDerValueLength) {
			throw new StreamCorruptedException("Invalid DER: data length too big: " + len + " (max=" + MaxDerValueLength + ")");
		}
		// We know the cast is safe since it is <= MAX_DER_VALUE_LENGTH.
		return (int)len;
	}

	public virtual ASN1Object ReadObject() {
		int tag = Read();
		if (tag == -1) {
			return null;
		}
		ASN1Type objType = ASN1Type.FromDERValue(tag);
		if (objType == ASN1Type.Null) {
			return new ASN1Object((byte)tag, 0, GenericUtils.EmptyByteArray);
		}
		int length = ReadLength();
		byte[] value = new byte[length];
		int n = Read(value);
		if (n < length) {
			throw new StreamCorruptedException("Invalid DER: stream too short, missing value: read " + n + " out of required " + length);
		}
		return new ASN1Object((byte)tag, length, value);
	}

	public virtual BigInteger ReadBigInteger() {
		int type = Read();
		if (type != 0x02) {
			throw new StreamCorruptedException("Invalid DER: data type is not an INTEGER: 0x" + Integer.ToHexString(type));
		}
		int len = ReadLength();
		byte[] value = new byte[len];
		int n = Read(value);
		if (n < len) {
			throw new StreamCorruptedException("Invalid DER: stream too short, missing value: read " + n + " out of required " + len);
		}
		return new BigInteger(value);
	}
}
