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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IReadable = SshdSharp.Common.Util.IReadable;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides an implementation of <see cref="Buffer"/> using a backing byte array</summary>
public class ByteArrayBuffer : Buffer {
	/// <summary>Initial default allocated buffer size if none specified</summary>
	[Sharpen.JavaName("DEFAULT_SIZE")] public const int DefaultSize = 256;

	private byte[] data;

	private int rpos;

	private int wpos;

	/// <summary>Allocates a buffer for writing purposes with <c>#DEFAULT_SIZE</c> bytes</summary>
	public ByteArrayBuffer() : this(DefaultSize, false) {
	}

	/// <summary>Allocates a buffer for writing purposes</summary>
	/// <param name="size">
	/// Initial buffer size - Note: it is rounded to the closest power of 2 that is greater or
	///             equal to it.
	/// </param>
	/// <seealso cref="ByteArrayBuffer"/>
	public ByteArrayBuffer(int size) : this(size, true) {
	}

	/// <summary>Allocates a buffer for writing purposes</summary>
	/// <param name="size">Initial buffer size</param>
	/// <param name="roundOff">Whether to round it to closest power of 2 that is greater or equal to the specified size</param>
	public ByteArrayBuffer(int size, bool roundOff) : this(new byte[roundOff ? BufferUtils.GetNextPowerOf2(size) : size], false) {
	}

	/// <summary>Wraps data bytes for reading</summary>
	/// <param name="data">Data bytes to read from</param>
	/// <seealso cref="ByteArrayBuffer"/>
	public ByteArrayBuffer(byte[] data) : this(data, 0, data.Length, true) {
	}

	/// <param name="data">Data bytes to use</param>
	/// <param name="read">Whether the data bytes are for reading or writing</param>
	public ByteArrayBuffer(byte[] data, bool read) : this(data, 0, data.Length, read) {
	}

	/// <summary>Wraps data bytes for reading</summary>
	/// <param name="data">Data bytes to read from</param>
	/// <param name="off">Offset to read from</param>
	/// <param name="len">Available bytes from given offset</param>
	/// <seealso cref="ByteArrayBuffer"/>
	public ByteArrayBuffer(byte[] data, int off, int len) : this(data, off, len, true) {
	}

	/// <param name="data">Data bytes to use</param>
	/// <param name="off">Offset to read/write (according to <c>read</c> parameter)</param>
	/// <param name="len">Available bytes from given offset</param>
	/// <param name="read">Whether the data bytes are for reading or writing</param>
	public ByteArrayBuffer(byte[] data, int off, int len, bool read) {
		if ((off < 0) || (len < 0)) {
			throw new System.IndexOutOfRangeException("Invalid offset(" + off + ")/length(" + len + ")");
		}
		this.data = data;
		this.rpos = off;
		this.wpos = (read ? len : 0) + off;
	}

	public override int Rpos() {
		return rpos;
	}

	public override void Rpos(int rpos) {
		this.rpos = rpos;
	}

	public override int Wpos() {
		return wpos;
	}

	public override void Wpos(int wpos) {
		if (wpos > this.wpos) {
			EnsureCapacity(wpos - this.wpos);
		}
		this.wpos = wpos;
	}

	public override int Available() {
		return wpos - rpos;
	}

	public override int Capacity() {
		return data.Length - wpos;
	}

	public override byte[] Array() {
		return data;
	}

	public override byte[] BytesConsumed {
		get {
			byte[] consumed = new byte[rpos];
			JavaSystem.Arraycopy(data, 0, consumed, 0, rpos);
			return consumed;
		}
	}

	public override byte[] GetBytesConsumed(int from) {
		if (from >= rpos) {
			return new byte[0];
		}
		return Arrays.CopyOfRange(data, from, rpos);
	}

	public override byte RawByte(int pos) {
		return data[pos];
	}

	public override long RawUInt(int pos) {
		return BufferUtils.GetUInt(data, pos, Integer.BYTES);
	}

	public override void Compact() {
		int avail = Available();
		if (avail > 0) {
			JavaSystem.Arraycopy(data, rpos, data, 0, avail);
		}
		wpos -= rpos;
		rpos = 0;
	}

	public override Buffer Clear(bool wipeData) {
		rpos = 0;
		wpos = 0;
		if (wipeData) {
			Arrays.Fill(data, unchecked((byte)(0)));
		}
		return this;
	}

	public override byte GetByte() {
		if (rpos >= wpos) {
			throw new BufferException("Underflow: no available bytes in buffer");
		}
		return data[rpos++];
	}

	public override void PutByte(byte b) {
		if (wpos >= data.Length) {
			EnsureCapacity(Byte.BYTES);
		}
		data[wpos++] = b;
	}

	public override int GetInt() {
		if (rpos + Integer.BYTES > wpos) {
			throw new BufferException("Underflow: not enough bytes in buffer, need " + Integer.BYTES);
		}
		int i = BufferUtils.GetInt(data, rpos, Integer.BYTES);
		rpos += Integer.BYTES;
		return i;
	}

	public override void PutInt(long i) {
		ValidateUtils.CheckTrue(((int)i) == i, "Invalid INT32 value: %d", i);
		if (wpos + Integer.BYTES > data.Length) {
			EnsureCapacity(Integer.BYTES);
		}
		BufferUtils.PutUInt(i, data, wpos, Integer.BYTES);
		wpos += Integer.BYTES;
	}

	public override long GetUInt() {
		if (rpos + Integer.BYTES > wpos) {
			throw new BufferException("Underflow: not enough bytes in buffer, need " + Integer.BYTES);
		}
		long l = BufferUtils.GetUInt(data, rpos, Integer.BYTES);
		rpos += Integer.BYTES;
		return l;
	}

	public override void PutUInt(long i) {
		ValidateUtils.CheckTrue((i & 0xFFFF_FFFFL) == i, "Invalid UINT32 value: %d", i);
		if (wpos + Integer.BYTES > data.Length) {
			EnsureCapacity(Integer.BYTES);
		}
		BufferUtils.PutUInt(i, data, wpos, Integer.BYTES);
		wpos += Integer.BYTES;
	}

	public override int PutBuffer(IReadable buffer, bool expand) {
		int required = expand ? buffer.Available() : JavaMath.Min(buffer.Available(), Capacity());
		EnsureCapacity(required);
		buffer.GetRawBytes(data, wpos, required);
		wpos += required;
		return required;
	}

	public override void PutBuffer(ByteBuffer buffer) {
		int required = buffer.Remaining();
		EnsureCapacity(required + Integer.BYTES);
		PutUInt(required);
		buffer.Get(data, wpos, required);
		wpos += required;
	}

	public override void PutBytes(byte[] b, int off, int len) {
		ValidateUtils.CheckTrue(len >= 0, "Negative raw bytes length: %d", len);
		if (wpos + Integer.BYTES + len > data.Length) {
			EnsureCapacity(Integer.BYTES + len);
		}
		BufferUtils.PutUInt(len, data, wpos, Integer.BYTES);
		wpos += Integer.BYTES;
		JavaSystem.Arraycopy(b, off, data, wpos, len);
		wpos += len;
	}

	public override void PutRawBytes(byte[] d, int off, int len) {
		ValidateUtils.CheckTrue(len >= 0, "Negative raw bytes length: %d", len);
		if (wpos + len > data.Length) {
			EnsureCapacity(len);
		}
		JavaSystem.Arraycopy(d, off, data, wpos, len);
		wpos += len;
	}

	public override string GetString(Charset charset) {
		Objects.RequireNonNull<Charset>(charset, "No charset specified");
		int reqLen = GetInt();
		int len = EnsureAvailable(reqLen);
		string s = Strings.New(data, rpos, len, charset);
		rpos += len;
		return s;
	}

	public override void GetRawBytes(byte[] buf, int off, int len) {
		EnsureAvailable(len);
		CopyRawBytes(0, buf, off, len);
		rpos += len;
	}

	protected internal override void CopyRawBytes(int offset, byte[] buf, int pos, int len) {
		if ((offset < 0) || (pos < 0) || (len < 0)) {
			throw new System.IndexOutOfRangeException("Invalid offset(" + offset + ")/position(" + pos + ")/length(" + len + ") required");
		}
		JavaSystem.Arraycopy(data, rpos + offset, buf, pos, len);
	}

	public override Buffer EnsureCapacity(int capacity, IntUnaryOperator growthFactor) {
		ValidateUtils.CheckTrue(capacity >= 0, "Negative capacity requested: %d", capacity);
		int maxSize = Size();
		int curPos = Wpos();
		int remaining = maxSize - curPos;
		if (remaining < capacity) {
			int minimum = curPos + capacity;
			int actual = growthFactor.ApplyAsInt(minimum);
			if (actual < minimum) {
				throw new System.InvalidOperationException("ensureCapacity(" + capacity + ") actual (" + actual + ") below min. (" + minimum + ")");
			}
			byte[] tmp = new byte[actual];
			JavaSystem.Arraycopy(data, 0, tmp, 0, data.Length);
			data = tmp;
		}
		return this;
	}

	protected internal override int Size() {
		return data.Length;
	}

	/// <summary>
	/// Creates a compact buffer (i.e., one that starts at offset zero) containing a copy of the original data
	/// </summary>
	/// <param name="data">The original data buffer</param>
	/// <returns>
	/// A <see cref="ByteArrayBuffer"/> containing a copy of the original data starting at zero read
	///              position
	/// </returns>
	/// <seealso cref="ByteArrayBuffer.GetCompactClone"/>
	public static ByteArrayBuffer GetCompactClone(byte[] data) {
		return GetCompactClone(data, 0, NumberUtils.Length(data));
	}

	/// <summary>
	/// Creates a compact buffer (i.e., one that starts at offset zero) containing a copy of the original data
	/// </summary>
	/// <param name="data">The original data buffer</param>
	/// <param name="offset">The offset of the valid data in the buffer</param>
	/// <param name="len">The size (in bytes) of of the valid data in the buffer</param>
	/// <returns>
	/// A <see cref="ByteArrayBuffer"/> containing a copy of the original data starting at zero read
	///                position
	/// </returns>
	public static ByteArrayBuffer GetCompactClone(byte[] data, int offset, int len) {
		byte[] clone = (len > 0) ? new byte[len] : GenericUtils.EmptyByteArray;
		if (len > 0) {
			JavaSystem.Arraycopy(data, offset, clone, 0, len);
		}
		return new ByteArrayBuffer(clone, true);
	}
}
