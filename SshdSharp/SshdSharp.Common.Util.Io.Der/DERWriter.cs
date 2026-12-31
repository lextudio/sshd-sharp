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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A bare-minimum DER encoder - just enough so we can encoder signatures and keys data</summary>
public class DERWriter : FilterOutputStream {
	private readonly byte[] lenBytes = new byte[Integer.BYTES];

	public DERWriter() : this(ByteArrayBuffer.DEFAULT_SIZE) {
	}

	public DERWriter(int initialSize) : this(new ByteArrayOutputStream(initialSize)) {
	}

	public DERWriter(OutputStream stream) : base(Objects.RequireNonNull<OutputStream>(stream, "No output stream")) {
	}

	internal sealed class DERWriter_1 : DERWriter {
		internal DERWriter_1(DERWriter outer_, ByteArrayOutputStream val_baos, AtomicBoolean val_dataWritten, DERWriter val_encloser, OutputStream base0_) : base(base0_) {
			this.outer_ = outer_;
			this.val_baos = val_baos;
			this.val_dataWritten = val_dataWritten;
			this.val_encloser = val_encloser;
		}

		public override void Close() {
			val_baos.Close();
			if (!val_dataWritten.GetAndSet(true)) {
				// detect repeated calls and write this only once
				val_encloser.WriteObject(new ASN1Object(ASN1Class.UNIVERSAL, ASN1Type.SEQUENCE, false, val_baos.Size(), val_baos.ToByteArray()));
			}
		}

		internal readonly ByteArrayOutputStream val_baos;

		internal readonly AtomicBoolean val_dataWritten;

		internal readonly DERWriter val_encloser;

		internal readonly DERWriter outer_;
	}

	public virtual DERWriter StartSequence() {
		ByteArrayOutputStream baos = new ByteArrayOutputStream();
		AtomicBoolean dataWritten = new AtomicBoolean(false);
		DERWriter encloser = this;
		return new DERWriter_1(this, baos, dataWritten, encloser, baos);
	}

	public virtual void WriteBigInteger(BigInteger value) {
		WriteBigInteger(Objects.RequireNonNull<BigInteger>(value, "No value").ToByteArray());
	}

	/// <summary>
	/// The integer is always considered to be positive, so if the first byte is &lt; 0, we pad with a zero to make it
	/// positive
	/// </summary>
	/// <param name="bytes"><c>BigInteger</c> bytes</param>
	/// <exception cref="System.IO.IOException">If failed to write the bytes</exception>
	public virtual void WriteBigInteger(params byte[] bytes) {
		WriteBigInteger(bytes, 0, NumberUtils.Length(bytes));
	}

	/// <summary>
	/// The integer is always considered to be positive, so if the first byte is &lt; 0, we pad with a zero to make it
	/// positive
	/// </summary>
	/// <param name="bytes"><c>BigInteger</c> bytes</param>
	/// <param name="off">Offset in bytes data</param>
	/// <param name="len">Number of bytes to write</param>
	/// <exception cref="System.IO.IOException">If failed to write the bytes</exception>
	public virtual void WriteBigInteger(byte[] bytes, int off, int len) {
		// Strip leading zeroes
		while (len > 1 && bytes[off] == 0 && IsPositive(bytes[off + 1])) {
			off++;
			len--;
		}
		// indicate it is an INTEGER
		Write(0x02);
		// Pad with a zero if needed
		if (IsPositive(bytes[off])) {
			WriteLength(len);
		}
		else {
			WriteLength(len + 1);
			Write(0);
		}
		// Write data
		Write(bytes, off, len);
	}

	private bool IsPositive(byte b) {
		return (b & 0x80) == 0;
	}

	public virtual void WriteObject(ASN1Object obj) {
		Objects.RequireNonNull<ASN1Object>(obj, "No ASN.1 object");
		ASN1Type type = obj.ObjType;
		byte typeValue = type.TypeValue;
		ASN1Class clazz = obj.ObjClass;
		byte classValue = clazz.ClassValue;
		byte tagValue = (byte)((((sbyte)classValue << 6) & 0xC0) | (typeValue & 0x1F));
		WriteObject(tagValue, obj.Length, obj.Value);
	}

	public virtual void WriteObject(byte tag, int len, params byte[] data) {
		Write(tag & 0xFF);
		WriteLength(len);
		Write(data, 0, len);
	}

	public override void Write(byte[] b, int off, int len) {
		@out.Write(b, off, len);
	}

	public virtual void WriteLength(int len) {
		ValidateUtils.CheckTrue(len >= 0, "Invalid length: %d", len);
		// short form - MSBit is zero
		if (len <= 127) {
			Write(len);
			return;
		}
		BufferUtils.PutUInt(len, lenBytes);
		int nonZeroPos = 0;
		for (; nonZeroPos < lenBytes.Length; nonZeroPos++) {
			if (lenBytes[nonZeroPos] != 0) {
				break;
			}
		}
		if (nonZeroPos >= lenBytes.Length) {
			throw new StreamCorruptedException("All zeroes length representation for len=" + len);
		}
		int bytesLen = lenBytes.Length - nonZeroPos;
		Write(0x80 | bytesLen);
		// indicate number of octets
		Write(lenBytes, nonZeroPos, bytesLen);
	}

	public virtual byte[] ToByteArray() {
		if (this.@out is ByteArrayOutputStream) {
			return ((ByteArrayOutputStream)this.@out).ToByteArray();
		}
		else {
			throw new System.IO.IOException("The underlying stream is not a byte[] stream");
		}
	}
}
