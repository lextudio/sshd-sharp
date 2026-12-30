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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ASN1Object {
	// Constructed Flag
	public const byte CONSTRUCTED = 0x20;

	private ASN1Class objClass;

	private ASN1Type objType;

	private bool constructed;

	private int length;

	private byte[] value;

	public ASN1Object() {
	}

	/*
	 * <P>The first byte in DER encoding is made of following fields</P> <pre>
	 * ------------------------------------------------- |Bit 8|Bit 7|Bit 6|Bit 5|Bit 4|Bit 3|Bit 2|Bit 1|
	 * ------------------------------------------------- | Class | CF | Type |
	 * ------------------------------------------------- </pre>
	 */
	public ASN1Object(byte tag, int len, params byte[] data) : this(ASN1Class.FromDERValue((sbyte)tag), ASN1Type.FromDERValue((sbyte)tag), (tag & (sbyte)CONSTRUCTED) == (sbyte)CONSTRUCTED, len, data) {
	}

	public ASN1Object(ASN1Class c, ASN1Type t, bool ctored, int len, params byte[] data) {
		objClass = c;
		objType = t;
		constructed = ctored;
		length = len;
		value = data;
	}

	public virtual ASN1Class GetObjClass() {
		return objClass;
	}

	public virtual void SetObjClass(ASN1Class c) {
		objClass = c;
	}

	public virtual ASN1Type GetObjType() {
		return objType;
	}

	public virtual void SetObjType(ASN1Type y) {
		objType = y;
	}

	public virtual bool IsConstructed() {
		return constructed;
	}

	public virtual void SetConstructed(bool c) {
		constructed = c;
	}

	public virtual int GetLength() {
		return length;
	}

	public virtual void SetLength(int l) {
		length = l;
	}

	public virtual byte[] GetValue() {
		return value;
	}

	// if length is less than value.length then returns copy of it
	public virtual byte[] GetPureValueBytes() {
		byte[] bytes = GetValue();
		int available = GetLength();
		int numBytes = NumberUtils.Length(bytes);
		if (numBytes == available) {
			return bytes;
		}
		if (available == 0) {
			return GenericUtils.EMPTY_BYTE_ARRAY;
		}
		byte[] pure = new byte[available];
		JavaSystem.Arraycopy(bytes, 0, pure, 0, available);
		return pure;
	}

	public virtual void SetValue(byte[] v) {
		value = v;
	}

	public virtual DERParser CreateParser() {
		return new DERParser(GetValue(), 0, GetLength());
	}

	public virtual object AsObject() {
		ASN1Type type = GetObjType();
		if (type == null) {
			throw new System.IO.IOException("No type set");
		}
		switch (type.Ordinal()) {
		case 2 /* INTEGER */:
			return AsInteger();
		case 12 /* NUMERIC_STRING */:
		case 13 /* PRINTABLE_STRING */:
		case 15 /* VIDEOTEX_STRING */:
		case 16 /* IA5_STRING */:
		case 17 /* GRAPHIC_STRING */:
		case 18 /* ISO646_STRING */:
		case 19 /* GENERAL_STRING */:
		case 22 /* BMP_STRING */:
		case 20 /* UTF8_STRING */:
			return AsString();
		case 6 /* OBJECT_IDENTIFIER */:
			return AsOID();
		case 10 /* SEQUENCE */:
			return GetValue();
		default:
			throw new System.IO.IOException("Invalid DER: unsupported type: " + type);
		}
	}

	/*
	 * Get the value as {@link BigInteger}
	 *
	 * @return             BigInteger
	 * @throws IOException if type not an {@link ASN1Type#INTEGER}
	 */
	public virtual BigInteger AsInteger() {
		ASN1Type typeValue = GetObjType();
		if (ASN1Type.INTEGER.Equals(typeValue)) {
			return ToInteger();
		}
		else {
			throw new System.IO.IOException("Invalid DER: object is not integer: " + typeValue);
		}
	}

	// does not check if this is an integer
	public virtual BigInteger ToInteger() {
		return new BigInteger(GetPureValueBytes());
	}

	/*
	 * Get value as string. Most strings are treated as Latin-1.
	 *
	 * @return             Java string
	 * @throws IOException if
	 */
	public virtual string AsString() {
		ASN1Type type = GetObjType();
		if (type == null) {
			throw new System.IO.IOException("No type set");
		}
		string encoding;
		switch (type.Ordinal()) {
		// Not all are Latin-1 but it's the closest thing
		case 12 /* NUMERIC_STRING */:
		case 13 /* PRINTABLE_STRING */:
		case 15 /* VIDEOTEX_STRING */:
		case 16 /* IA5_STRING */:
		case 17 /* GRAPHIC_STRING */:
		case 18 /* ISO646_STRING */:
		case 19 /* GENERAL_STRING */:
			encoding = "ISO-8859-1";
			break;
		case 22 /* BMP_STRING */:
			encoding = "UTF-16BE";
			break;
		case 20 /* UTF8_STRING */:
			encoding = "UTF-8";
			break;
		case 21 /* UNIVERSAL_STRING */:
			throw new System.IO.IOException("Invalid DER: can't handle UCS-4 string");
		default:
			throw new System.IO.IOException("Invalid DER: object is not a string: " + type);
		}
		return Strings.New(GetValue(), 0, GetLength(), encoding);
	}

	public virtual List<int?> AsOID() {
		ASN1Type typeValue = GetObjType();
		if (ASN1Type.OBJECT_IDENTIFIER.Equals(typeValue)) {
			return ToOID();
		}
		else {
			throw new StreamCorruptedException("Invalid DER: object is not an OID: " + typeValue);
		}
	}

	// Does not check that type is OID
	public virtual List<int?> ToOID() {
		int vLen = GetLength();
		if (vLen <= 0) {
			throw new System.IO.EndOfStreamException("Not enough data for an OID");
		}
		List<int?> oid = new ArrayList<int?>(vLen + 1);
		byte[] bytes = GetValue();
		int val1 = bytes[0] & 0xFF;
		oid.Add(Integer.ValueOf(val1 / 40));
		oid.Add(Integer.ValueOf(val1 % 40));
		for (int curPos = 1; curPos < vLen; curPos++) {
			int v = bytes[curPos] & 0xFF;
			if (v <= 0x7F) {
				// short form
				oid.Add(Integer.ValueOf(v));
				continue;
			}
			long curVal = v & 0x7F;
			curPos++;
			for (int subLen = 1; ; subLen++, curPos++) {
				if (curPos >= vLen) {
					throw new System.IO.EndOfStreamException("Incomplete OID value");
				}
				if (subLen > 5) {
					// 32 bit values can span at most 5 octets
					throw new StreamCorruptedException("OID component encoding beyond 5 bytes");
				}
				v = bytes[curPos] & 0xFF;
				curVal = ((curVal << 7) & 0xFFFFFFFF80L) | (v & 0x7FL);
				if (curVal > Integer.MAX_VALUE) {
					throw new StreamCorruptedException("OID value exceeds 32 bits: " + curVal);
				}
				if (v <= 0x7F) {
					// found last octet ?
					break;
				}
			}
			oid.Add(Integer.ValueOf((int)(curVal & 0x7FFFFFFFL)));
		}
		return oid;
	}

	public override int GetHashCode() {
		return Objects.Hash(GetObjClass(), GetObjType()) + Boolean.HashCode(IsConstructed()) + GetLength() + NumberUtils.HashCode(GetValue(), 0, GetLength());
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		ASN1Object other = (ASN1Object)obj;
		return Objects.Equals(this.GetObjClass(), other.GetObjClass()) && Objects.Equals(this.GetObjType(), other.GetObjType()) && (this.IsConstructed() == other.IsConstructed()) && (this.GetLength() == other.GetLength()) && (NumberUtils.DiffOffset(this.GetValue(), 0, other.GetValue(), 0, this.GetLength()) < 0);
	}

	public virtual ASN1Object Clone() {
		try {
			ASN1Object cpy = ((ASN1Object)this.GetType().Cast(MemberwiseClone()));
			byte[] data = cpy.GetValue();
			if (data != null) {
				cpy.SetValue(((byte[])data.Clone()));
			}
			return cpy;
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Unexpected clone failure: " + e.Message, e);
		}
	}

	public override string ToString() {
		return Objects.ToString(GetObjClass()) + "/" + GetObjType() + "/" + Strings.Of(IsConstructed()) + "[" + GetLength() + "]" + ": " + BufferUtils.ToHex(GetValue(), 0, GetLength(), ':');
	}
}
