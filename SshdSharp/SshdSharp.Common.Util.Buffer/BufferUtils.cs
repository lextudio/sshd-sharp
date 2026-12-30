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
namespace SshdSharp.Common.Util.Buffer;

using Sharpen;
using CommonModuleProperties = SshdSharp.Common.CommonModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using SimplifiedLog = SshdSharp.Common.Util.Logging.SimplifiedLog;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * General utilities for working with byte-encoded data.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class BufferUtils {
	public const char DEFAULT_HEX_SEPARATOR = ' ';

	public const char EMPTY_HEX_SEPARATOR = '\u0000';

	public const string HEX_DIGITS = "0123456789abcdef";

	public static readonly Level DEFAULT_HEXDUMP_LEVEL = Level.FINEST;

	public static readonly IntUnaryOperator DEFAULT_BUFFER_GROWTH_FACTOR = new IntUnaryOperatorLambda((a0_) => GetNextPowerOf2(a0_));

	/*
	 * Maximum value of a {@code uint32} field
	 */
	public const long MAX_UINT32_VALUE = 0x0FFFFFFFFL;

	/*
	 * Maximum value of a {@code uint8} field
	 */
	public const int MAX_UINT8_VALUE = 0x0FF;

	/*
	 * Private Constructor
	 */
	private BufferUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * <p>
	 * Finds the index of the given value in the array starting at the given index and checking up to specified number
	 * of elements.
	 * </p>
	 *
	 * <p>
	 * This method returns {@code -1}) for a {@code null} input array.
	 * </p>
	 *
	 * <p>
	 * A negative startIndex is treated as zero. A startIndex larger than the array length will return {@code -1}.
	 * </p>
	 *
	 * @param  array       the array to search through for the object, may be {@code null}
	 * @param  valueToFind the value to find
	 * @param  startIndex  the index to start searching at
	 * @param  len         the number of elements to search from the start index
	 * @return             the index of the value within the array, {@code -1} if not found or {@code null} array input
	 *                     or non-positive number of elements
	 */
	public static int IndexOf(byte[] array, byte valueToFind, int startIndex, int len) {
		if (array == null) {
			return -1;
		}
		for (int i = JavaMath.Max(startIndex, 0), l = 0; l < len; i++, l++) {
			if (valueToFind == array[i]) {
				return i;
			}
		}
		return -1;
	}

	public static void DumpHex(SimplifiedLog logger, Level level, string prefix, PropertyResolver resolver, char sep, params byte[] data) {
		DumpHex(logger, level, prefix, resolver, sep, data, 0, NumberUtils.Length(data));
	}

	public static void DumpHex(SimplifiedLog logger, Level level, string prefix, PropertyResolver resolver, char sep, byte[] data, int offset, int len) {
		DumpHex(logger, level, prefix, sep, CommonModuleProperties.HEXDUMP_CHUNK_SIZE.GetRequired(resolver).Value, data, offset, len);
	}

	public static void DumpHex(SimplifiedLog logger, Level level, string prefix, char sep, int chunkSize, params byte[] data) {
		DumpHex(logger, level, prefix, sep, chunkSize, data, 0, NumberUtils.Length(data));
	}

	public static void DumpHex(SimplifiedLog logger, Level level, string prefix, char sep, int chunkSize, byte[] data, int offset, int len) {
		if ((logger == null) || (level == null) || (!logger.IsEnabledLevel(level))) {
			return;
		}
		StringBuilder sb = new StringBuilder(chunkSize * 3 + prefix.Length + Long.SIZE);
		sb.Append(prefix);
		for (int remainLen = len, chunkIndex = 1, curOffset = offset, totalLen = 0; remainLen > 0; chunkIndex++) {
			sb.SetLength(prefix.Length);
			// reset for next chunk
			sb.Append(" [chunk #").Append(chunkIndex).Append(']');
			int dumpSize = JavaMath.Min(chunkSize, remainLen);
			totalLen += dumpSize;
			sb.Append('(').Append(totalLen).Append('/').Append(len).Append(')');
			try {
				AppendHex<StringBuilder>(sb.Append(' '), data, curOffset, dumpSize, sep);
			}
			catch (System.IO.IOException e) {
				// unexpected
				sb.Append(e.GetType().GetSimpleName()).Append(": ").Append(e.Message);
			}
			// Pad the last (incomplete) line to align its data view
			for (int index = dumpSize; index < chunkSize; index++) {
				if (sep != EMPTY_HEX_SEPARATOR) {
					sb.Append(' ');
				}
				sb.Append("  ");
			}
			sb.Append("    ");
			for (int pos = curOffset, l = 0; l < dumpSize; pos++, l++) {
				int b = data[pos] & 0xFF;
				if ((b > ' ') && (b < 0x7E)) {
					sb.Append((char)b);
				}
				else {
					sb.Append('.');
				}
			}
			logger.Log(level, sb.ToString());
			remainLen -= dumpSize;
			curOffset += dumpSize;
		}
	}

	public static string ToHex(params byte[] array) {
		return ToHex(array, 0, NumberUtils.Length(array));
	}

	public static string ToHex(char sep, params byte[] array) {
		return ToHex(array, 0, NumberUtils.Length(array), sep);
	}

	public static string ToHex(byte[] array, int offset, int len) {
		return ToHex(array, offset, len, DEFAULT_HEX_SEPARATOR);
	}

	public static string ToHex(byte[] array, int offset, int len, char sep) {
		if (len <= 0) {
			return "";
		}
		try {
			return AppendHex<StringBuilder>(new StringBuilder(len * 3), array, offset, len, sep).ToString();
		}
		catch (System.IO.IOException e) {
			// unexpected
			return e.GetType().GetSimpleName() + ": " + e.Message;
		}
	}

	public static A AppendHex<A>(A sb, char sep, params byte[] array) where A : Appendable {
		return AppendHex<A>(sb, array, 0, NumberUtils.Length(array), sep);
	}

	public static A AppendHex<A>(A sb, byte[] array, int offset, int len, char sep) where A : Appendable {
		if (len <= 0) {
			return sb;
		}
		for (int curOffset = offset, maxOffset = offset + len; curOffset < maxOffset; curOffset++) {
			byte b = array[curOffset];
			if ((curOffset > offset) && (sep != EMPTY_HEX_SEPARATOR)) {
				sb.Append(sep);
			}
			sb.Append(HEX_DIGITS[((sbyte)b >> 4) & 0x0F]);
			sb.Append(HEX_DIGITS[b & 0x0F]);
		}
		return sb;
	}

	/*
	 * @param  separator                The separator between the HEX values - may be {@link #EMPTY_HEX_SEPARATOR}
	 * @param  csq                      The {@link CharSequence} containing the HEX encoded bytes
	 * @return                          The decoded bytes
	 * @throws IllegalArgumentException If invalid HEX sequence length
	 * @throws NumberFormatException    If invalid HEX characters found
	 * @see                             #decodeHex(char, CharSequence, int, int)
	 */
	public static byte[] DecodeHex(char separator, CharSequence csq) {
		return DecodeHex(separator, csq, 0, GenericUtils.Length(csq));
	}

	/*
	 * @param  separator                The separator between the HEX values - may be {@link #EMPTY_HEX_SEPARATOR}
	 * @param  csq                      The {@link CharSequence} containing the HEX encoded bytes
	 * @param  start                    Start offset of the HEX sequence (inclusive)
	 * @param  end                      End offset of the HEX sequence (exclusive)
	 * @return                          The decoded bytes
	 * @throws IllegalArgumentException If invalid HEX sequence length
	 * @throws NumberFormatException    If invalid HEX characters found
	 */
	public static byte[] DecodeHex(char separator, CharSequence csq, int start, int end) {
		int len = end - start;
		ValidateUtils.CheckTrue(len >= 0, "Bad HEX sequence length: %d", len);
		if (len == 0) {
			return GenericUtils.EMPTY_BYTE_ARRAY;
		}
		int delta = 2;
		byte[] bytes;
		if (separator != EMPTY_HEX_SEPARATOR) {
			// last character cannot be the separator
			ValidateUtils.CheckTrue((len % 3) == 2, "Invalid separated HEX sequence length: %d", len);
			bytes = new byte[(len + 1) / 3];
			delta++;
		}
		else {
			ValidateUtils.CheckTrue((len & 0x01) == 0, "Invalid contiguous HEX sequence length: %d", len);
			bytes = new byte[len >>> 1];
		}
		int writeLen = 0;
		for (int curPos = start; curPos < end; curPos += delta, writeLen++) {
			bytes[writeLen] = FromHex(csq.CharAt(curPos), csq.CharAt(curPos + 1));
		}
		System.Diagnostics.Debug.Assert(writeLen == bytes.Length);
		return bytes;
	}

	/*
	 * @param  <S>                      The {@link OutputStream} generic type
	 * @param  stream                   The target {@link OutputStream}
	 * @param  separator                The separator between the HEX values - may be {@link #EMPTY_HEX_SEPARATOR}
	 * @param  csq                      The {@link CharSequence} containing the HEX encoded bytes
	 * @return                          The number of bytes written to the stream
	 * @throws IOException              If failed to write
	 * @throws IllegalArgumentException If invalid HEX sequence length
	 * @throws NumberFormatException    If invalid HEX characters found
	 * @see                             #decodeHex(OutputStream, char, CharSequence, int, int)
	 */
	public static int DecodeHex<S>(S stream, char separator, CharSequence csq) where S : OutputStream {
		return DecodeHex<S>(stream, separator, csq, 0, GenericUtils.Length(csq));
	}

	/*
	 * @param  <S>                      The {@link OutputStream} generic type
	 * @param  stream                   The target {@link OutputStream}
	 * @param  separator                The separator between the HEX values - may be {@link #EMPTY_HEX_SEPARATOR}
	 * @param  csq                      The {@link CharSequence} containing the HEX encoded bytes
	 * @param  start                    Start offset of the HEX sequence (inclusive)
	 * @param  end                      End offset of the HEX sequence (exclusive)
	 * @return                          The number of bytes written to the stream
	 * @throws IOException              If failed to write
	 * @throws IllegalArgumentException If invalid HEX sequence length
	 * @throws NumberFormatException    If invalid HEX characters found
	 */
	public static int DecodeHex<S>(S stream, char separator, CharSequence csq, int start, int end) where S : OutputStream {
		int len = end - start;
		ValidateUtils.CheckTrue(len >= 0, "Bad HEX sequence length: %d", len);
		int delta = 2;
		if (separator != EMPTY_HEX_SEPARATOR) {
			// last character cannot be the separator
			ValidateUtils.CheckTrue((len % 3) == 2, "Invalid separated HEX sequence length: %d", len);
			delta++;
		}
		else {
			ValidateUtils.CheckTrue((len & 0x01) == 0, "Invalid contiguous HEX sequence length: %d", len);
		}
		int writeLen = 0;
		for (int curPos = start; curPos < end; curPos += delta, writeLen++) {
			stream.Write(FromHex(csq.CharAt(curPos), csq.CharAt(curPos + 1)) & 0xFF);
		}
		return writeLen;
	}

	public static byte FromHex(char hi, char lo) {
		int hiValue = HEX_DIGITS.IndexOfOrdinal(((hi >= 'A') && (hi <= 'F')) ? ('a' + (hi - 'A')) : hi);
		int loValue = HEX_DIGITS.IndexOfOrdinal(((lo >= 'A') && (lo <= 'F')) ? ('a' + (lo - 'A')) : lo);
		if ((hiValue < 0) || (loValue < 0)) {
			throw new NumberFormatException("fromHex(" + Strings.New(new char[] { hi, lo }) + ") non-HEX characters");
		}
		return (byte)((hiValue << 4) + loValue);
	}

	/*
	 * Read a 32-bit value in network order
	 *
	 * @param  input       The {@link InputStream}
	 * @param  buf         Work buffer to use
	 * @return             The read 32-bit value
	 * @throws IOException If failed to read 4 bytes or not enough room in work buffer
	 * @see                #readInt(InputStream, byte[], int, int)
	 */
	public static int ReadInt(InputStream input, byte[] buf) {
		return ReadInt(input, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * Read a 32-bit value in network order
	 *
	 * @param  input       The {@link InputStream}
	 * @param  buf         Work buffer to use
	 * @param  offset      Offset in buffer to us
	 * @param  len         Available length - must have at least 4 bytes available
	 * @return             The read 32-bit value
	 * @throws IOException If failed to read 4 bytes or not enough room in work buffer
	 * @see                #readUInt(InputStream, byte[], int, int)
	 */
	public static int ReadInt(InputStream input, byte[] buf, int offset, int len) {
		return (int)ReadUInt(input, buf, offset, len);
	}

	/*
	 * Read a 32-bit value in network order
	 *
	 * @param  input       The {@link InputStream}
	 * @param  buf         Work buffer to use
	 * @return             The read 32-bit value
	 * @throws IOException If failed to read 4 bytes or not enough room in work buffer
	 * @see                #readUInt(InputStream, byte[], int, int)
	 */
	public static long ReadUInt(InputStream input, byte[] buf) {
		return ReadUInt(input, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * Read a 32-bit value in network order
	 *
	 * @param  input       The {@link InputStream}
	 * @param  buf         Work buffer to use
	 * @param  offset      Offset in buffer to us
	 * @param  len         Available length - must have at least 4 bytes available
	 * @return             The read 32-bit value
	 * @throws IOException If failed to read 4 bytes or not enough room in work buffer
	 * @see                #getUInt(byte[], int, int)
	 */
	public static long ReadUInt(InputStream input, byte[] buf, int offset, int len) {
		try {
			if (len < Integer.BYTES) {
				throw new System.ArgumentException("Not enough data for a UINT: required=" + Integer.BYTES + ", available=" + len);
			}
			IoUtils.ReadFully(input, buf, offset, Integer.BYTES);
			return GetUInt(buf, offset, len);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to read UINT value: " + e.Message);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to read UINT value: " + e.Message);
		}
	}

	/*
	 * @param  buf A buffer holding a 32-bit signed integer in <B>big endian</B> format.
	 * @param  off The offset of the data in the buffer
	 * @param  len The available data length. <B>Note:</B> if more than 4 bytes are available, then only the
	 *             <U>first</U> 4 bytes in the buffer will be used (starting at the specified <tt>offset</tt>)
	 * @return     The integer value read
	 */
	public static int GetInt(byte[] buf, int off, int len) {
		if (len < Integer.BYTES) {
			throw new System.ArgumentException("Not enough data for an INT: required=" + Integer.BYTES + ", available=" + len);
		}
		int i = (buf[off++] & 0xFF) << 24;
		i |= (buf[off++] & 0xFF) << 16;
		i |= (buf[off++] & 0xFF) << 8;
		i |= buf[off] & 0xFF;
		return i;
	}

	/*
	 * @param  buf A buffer holding a 32-bit unsigned integer in <B>big endian</B> format. <B>Note:</B> if more than 4
	 *             bytes are available, then only the <U>first</U> 4 bytes in the buffer will be used
	 * @return     The result as a {@code long} whose 32 high-order bits are zero
	 * @see        #getUInt(byte[], int, int)
	 */
	public static long GetUInt(params byte[] buf) {
		return GetUInt(buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * @param  buf A buffer holding a 32-bit unsigned integer in <B>big endian</B> format.
	 * @param  off The offset of the data in the buffer
	 * @param  len The available data length. <B>Note:</B> if more than 4 bytes are available, then only the
	 *             <U>first</U> 4 bytes in the buffer will be used (starting at the specified <tt>offset</tt>)
	 * @return     The result as a {@code long} whose 32 high-order bits are zero
	 */
	public static long GetUInt(byte[] buf, int off, int len) {
		return GetInt(buf, off, len) & 0xFFFF_FFFFL;
	}

	public static long GetLong(byte[] buf, int off, int len) {
		if (len < Long.BYTES) {
			throw new System.ArgumentException("Not enough data for a long: required=" + Long.BYTES + ", available=" + len);
		}
		long l = (long)(sbyte)buf[off] << 56;
		l |= ((long)(sbyte)buf[off + 1] & 0xff) << 48;
		l |= ((long)(sbyte)buf[off + 2] & 0xff) << 40;
		l |= ((long)(sbyte)buf[off + 3] & 0xff) << 32;
		l |= ((long)(sbyte)buf[off + 4] & 0xff) << 24;
		l |= ((long)(sbyte)buf[off + 5] & 0xff) << 16;
		l |= ((long)(sbyte)buf[off + 6] & 0xff) << 8;
		l |= (long)(sbyte)buf[off + 7] & 0xff;
		return l;
	}

	public static BigInteger FromMPIntBytes(byte[] mpInt) {
		if (NumberUtils.IsEmpty(mpInt)) {
			return null;
		}
		if ((mpInt[0] & 0x80) != 0) {
			return new BigInteger(1, mpInt);
		}
		else {
			return new BigInteger(mpInt);
		}
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  output      The {@link OutputStream} to write the value
	 * @param  value       The 32-bit value
	 * @param  buf         A work buffer to use - must have enough space to contain 4 bytes
	 * @throws IOException If failed to write the value or work buffer too small
	 * @see                #writeInt(OutputStream, int, byte[], int, int)
	 */
	public static void WriteInt(OutputStream output, int value, byte[] buf) {
		WriteUInt(output, value, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  output      The {@link OutputStream} to write the value
	 * @param  value       The 32-bit value
	 * @param  buf         A work buffer to use - must have enough space to contain 4 bytes
	 * @param  off         The offset to write the value
	 * @param  len         The available space
	 * @throws IOException If failed to write the value or work buffer too small
	 * @see                #writeUInt(OutputStream, long, byte[], int, int)
	 */
	public static void WriteInt(OutputStream output, int value, byte[] buf, int off, int len) {
		WriteUInt(output, value & 0xFFFFFFFFL, buf, off, len);
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  output      The {@link OutputStream} to write the value
	 * @param  value       The 32-bit value
	 * @param  buf         A work buffer to use - must have enough space to contain 4 bytes
	 * @throws IOException If failed to write the value or work buffer too small
	 * @see                #writeUInt(OutputStream, long, byte[], int, int)
	 */
	public static void WriteUInt(OutputStream output, long value, byte[] buf) {
		WriteUInt(output, value, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  output      The {@link OutputStream} to write the value
	 * @param  value       The 32-bit value
	 * @param  buf         A work buffer to use - must have enough space to contain 4 bytes
	 * @param  off         The offset to write the value
	 * @param  len         The available space
	 * @throws IOException If failed to write the value or work buffer to small
	 * @see                #putUInt(long, byte[], int, int)
	 */
	public static void WriteUInt(OutputStream output, long value, byte[] buf, int off, int len) {
		try {
			int writeLen = PutUInt(value, buf, off, len);
			output.Write(buf, off, writeLen);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to write UINT value=" + value + ": " + e.Message);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to write UINT value=" + value + ": " + e.Message);
		}
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  value                    The 32-bit value
	 * @param  buf                      The buffer
	 * @return                          The number of bytes used in the buffer
	 * @throws IllegalArgumentException if not enough space available
	 * @see                             #putUInt(long, byte[], int, int)
	 */
	public static int PutUInt(long value, byte[] buf) {
		return PutUInt(value, buf, 0, NumberUtils.Length(buf));
	}

	/*
	 * Writes a 32-bit value in network order (i.e., MSB 1st)
	 *
	 * @param  value                    The 32-bit value
	 * @param  buf                      The buffer
	 * @param  off                      The offset to write the value
	 * @param  len                      The available space
	 * @return                          The number of bytes used in the buffer
	 * @throws IllegalArgumentException if not enough space available
	 */
	public static int PutUInt(long value, byte[] buf, int off, int len) {
		if (len < Integer.BYTES) {
			throw new System.ArgumentException("Not enough data for a UINT: required=" + Integer.BYTES + ", available=" + len);
		}
		buf[off] = (byte)((value >> 24) & 0xFF);
		buf[off + 1] = (byte)((value >> 16) & 0xFF);
		buf[off + 2] = (byte)((value >> 8) & 0xFF);
		buf[off + 3] = (byte)(value & 0xFF);
		return Integer.BYTES;
	}

	public static int PutLong(long value, byte[] buf, int off, int len) {
		if (len < Long.BYTES) {
			throw new System.ArgumentException("Not enough data for a long: required=" + Long.BYTES + ", available=" + len);
		}
		buf[off] = (byte)(value >> 56);
		buf[off + 1] = (byte)(value >> 48);
		buf[off + 2] = (byte)(value >> 40);
		buf[off + 3] = (byte)(value >> 32);
		buf[off + 4] = (byte)(value >> 24);
		buf[off + 5] = (byte)(value >> 16);
		buf[off + 6] = (byte)(value >> 8);
		buf[off + 7] = (byte)value;
		return Long.BYTES;
	}

	/*
	 * Compares the contents of 2 arrays of bytes - <B>Note:</B> do not use it to execute security related comparisons
	 * (e.g. MACs) since the method leaks timing information. Use {@code Mac#equals} method instead.
	 *
	 * @param  a1 1st array
	 * @param  a2 2nd array
	 * @return    {@code true} if all bytes in the compared arrays are equal
	 */
	public static bool Equals(byte[] a1, byte[] a2) {
		int len1 = NumberUtils.Length(a1);
		int len2 = NumberUtils.Length(a2);
		if (len1 != len2) {
			return false;
		}
		else {
			return Equals(a1, 0, a2, 0, len1);
		}
	}

	/*
	 * Compares the contents of 2 arrays of bytes - <B>Note:</B> do not use it to execute security related comparisons
	 * (e.g. MACs) since the method leaks timing information. Use {@code Mac#equals} method instead.
	 *
	 * @param  a1       1st array
	 * @param  a1Offset Offset to start comparing in 1st array
	 * @param  a2       2nd array
	 * @param  a2Offset Offset to start comparing in 2nd array
	 * @param  length   Number of bytes to compare
	 * @return          {@code true} if all bytes in the compared arrays are equal when compared from the specified
	 *                  offsets and up to specified length
	 */
	public static bool Equals(byte[] a1, int a1Offset, byte[] a2, int a2Offset, int length) {
		int len1 = NumberUtils.Length(a1);
		int len2 = NumberUtils.Length(a2);
		if ((len1 < (a1Offset + length)) || (len2 < (a2Offset + length))) {
			return false;
		}
		while (length-- > 0) {
			if (a1[a1Offset++] != a2[a2Offset++]) {
				return false;
			}
		}
		return true;
	}

	public static int GetNextPowerOf2(int value) {
		// for 0-7 return 8
		return (value < Byte.SIZE) ? Byte.SIZE : (value > (1 << 30)) ? value : NumberUtils.GetNextPowerOf2(value);
	}

	/*
	 * Used for encodings where we don't know the data length before adding it to the buffer. The idea is to place a
	 * 32-bit &quot;placeholder&quot;, encode the data and then return back to the placeholder and update the length.
	 * The method calculates the encoded data length, moves the write position to the specified placeholder position,
	 * updates the length value and then moves the write position it back to its original value.
	 *
	 * @param  buffer The {@link Buffer}
	 * @param  lenPos The offset in the buffer where the length placeholder is to be update - <B>Note:</B> assumption is
	 *                that the encoded data starts <U>immediately</U> after the placeholder
	 * @return        The amount of data that has been encoded
	 */
	public static int UpdateLengthPlaceholder(Buffer buffer, int lenPos) {
		int startPos = lenPos + Integer.BYTES;
		int endPos = buffer.Wpos();
		int dataLength = endPos - startPos;
		// NOTE: although data length is defined as UINT32, we do not expected sizes above Integer.MAX_VALUE
		ValidateUtils.CheckTrue(dataLength >= 0, "Illegal data length: %d", dataLength);
		buffer.Wpos(lenPos);
		buffer.PutUInt(dataLength);
		buffer.Wpos(endPos);
		return dataLength;
	}

	/*
	 * Updates a 32-bit &quot;placeholder&quot; location for data length - moves the write position to the specified
	 * placeholder position, updates the length value and then moves the write position it back to its original value.
	 *
	 * @param buffer     The {@link Buffer}
	 * @param lenPos     The offset in the buffer where the length placeholder is to be update - <B>Note:</B> assumption
	 *                   is that the encoded data starts <U>immediately</U> after the placeholder
	 * @param dataLength The length to update - a UINT32 value as a {@code long}
	 */
	public static void UpdateLengthPlaceholder(Buffer buffer, int lenPos, long dataLength) {
		int curPos = buffer.Wpos();
		buffer.Wpos(lenPos);
		buffer.PutUInt(dataLength);
		buffer.Wpos(curPos);
	}

	/*
	 * Invokes {@link Buffer#clear()}
	 *
	 * @param  <B>    The generic buffer type
	 * @param  buffer A {@link Buffer} instance - ignored if {@code null}
	 * @return        The same as the input instance
	 */
	public static B Clear<B>(B buffer) where B : Buffer {
		if (buffer != null) {
			buffer.Clear();
		}
		return buffer;
	}

	public static long ValidateInt32Value(long value, string message) {
		ValidateUtils.CheckTrue(IsValidInt32Value(value), message, value);
		return value;
	}

	public static long ValidateInt32Value(long value, string format, object arg) {
		ValidateUtils.CheckTrue(IsValidInt32Value(value), format, arg);
		return value;
	}

	public static long ValidateInt32Value(long value, string format, params object[] args) {
		ValidateUtils.CheckTrue(IsValidInt32Value(value), format, args);
		return value;
	}

	public static bool IsValidInt32Value(long value) {
		return (value >= Integer.MIN_VALUE) && (value <= Integer.MAX_VALUE);
	}

	public static long ValidateUint32Value(long value, string message) {
		ValidateUtils.CheckTrue(IsValidUint32Value(value), message, value);
		return value;
	}

	public static long ValidateUint32Value(long value, string format, object arg) {
		ValidateUtils.CheckTrue(IsValidUint32Value(value), format, arg);
		return value;
	}

	public static long ValidateUint32Value(long value, string format, params object[] args) {
		ValidateUtils.CheckTrue(IsValidUint32Value(value), format, args);
		return value;
	}

	public static bool IsValidUint32Value(long value) {
		return (value >= 0L) && (value <= MAX_UINT32_VALUE);
	}
}
