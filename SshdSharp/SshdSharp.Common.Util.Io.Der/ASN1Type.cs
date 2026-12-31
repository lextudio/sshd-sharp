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

public class ASN1Type : Sharpen.Enum {
	[Sharpen.JavaName("ANY")] public static readonly ASN1Type Any = (ASN1Type)new ASN1Type(unchecked((byte)(0x00))).Init("ANY", 0);

	[Sharpen.JavaName("BOOLEAN")] public static readonly ASN1Type Boolean = (ASN1Type)new ASN1Type(unchecked((byte)(0x01))).Init("BOOLEAN", 1);

	[Sharpen.JavaName("INTEGER")] public static readonly ASN1Type Integer = (ASN1Type)new ASN1Type(unchecked((byte)(0x02))).Init("INTEGER", 2);

	[Sharpen.JavaName("BIT_STRING")] public static readonly ASN1Type BitString = (ASN1Type)new ASN1Type(unchecked((byte)(0x03))).Init("BIT_STRING", 3);

	[Sharpen.JavaName("OCTET_STRING")] public static readonly ASN1Type OctetString = (ASN1Type)new ASN1Type(unchecked((byte)(0x04))).Init("OCTET_STRING", 4);

	[Sharpen.JavaName("NULL")] public static readonly ASN1Type Null = (ASN1Type)new ASN1Type(unchecked((byte)(0x05))).Init("NULL", 5);

	[Sharpen.JavaName("OBJECT_IDENTIFIER")] public static readonly ASN1Type ObjectIdentifier = (ASN1Type)new ASN1Type(unchecked((byte)(0x06))).Init("OBJECT_IDENTIFIER", 6);

	[Sharpen.JavaName("REAL")] public static readonly ASN1Type Real = (ASN1Type)new ASN1Type(unchecked((byte)(0x09))).Init("REAL", 7);

	[Sharpen.JavaName("ENUMERATED")] public static readonly ASN1Type Enumerated = (ASN1Type)new ASN1Type(unchecked((byte)(0x0a))).Init("ENUMERATED", 8);

	[Sharpen.JavaName("RELATIVE_OID")] public static readonly ASN1Type RelativeOid = (ASN1Type)new ASN1Type(unchecked((byte)(0x0d))).Init("RELATIVE_OID", 9);

	[Sharpen.JavaName("SEQUENCE")] public static readonly ASN1Type Sequence = (ASN1Type)new ASN1Type(unchecked((byte)(0x10))).Init("SEQUENCE", 10);

	[Sharpen.JavaName("SET")] public static readonly ASN1Type Set = (ASN1Type)new ASN1Type(unchecked((byte)(0x11))).Init("SET", 11);

	[Sharpen.JavaName("NUMERIC_STRING")] public static readonly ASN1Type NumericString = (ASN1Type)new ASN1Type(unchecked((byte)(0x12))).Init("NUMERIC_STRING", 12);

	[Sharpen.JavaName("PRINTABLE_STRING")] public static readonly ASN1Type PrintableString = (ASN1Type)new ASN1Type(unchecked((byte)(0x13))).Init("PRINTABLE_STRING", 13);

	[Sharpen.JavaName("T61_STRING")] public static readonly ASN1Type T61String = (ASN1Type)new ASN1Type(unchecked((byte)(0x14))).Init("T61_STRING", 14);

	[Sharpen.JavaName("VIDEOTEX_STRING")] public static readonly ASN1Type VideotexString = (ASN1Type)new ASN1Type(unchecked((byte)(0x15))).Init("VIDEOTEX_STRING", 15);

	[Sharpen.JavaName("IA5_STRING")] public static readonly ASN1Type Ia5String = (ASN1Type)new ASN1Type(unchecked((byte)(0x16))).Init("IA5_STRING", 16);

	[Sharpen.JavaName("GRAPHIC_STRING")] public static readonly ASN1Type GraphicString = (ASN1Type)new ASN1Type(unchecked((byte)(0x19))).Init("GRAPHIC_STRING", 17);

	[Sharpen.JavaName("ISO646_STRING")] public static readonly ASN1Type Iso646String = (ASN1Type)new ASN1Type(unchecked((byte)(0x1A))).Init("ISO646_STRING", 18);

	[Sharpen.JavaName("GENERAL_STRING")] public static readonly ASN1Type GeneralString = (ASN1Type)new ASN1Type(unchecked((byte)(0x1B))).Init("GENERAL_STRING", 19);

	[Sharpen.JavaName("UTF8_STRING")] public static readonly ASN1Type Utf8String = (ASN1Type)new ASN1Type(unchecked((byte)(0x0C))).Init("UTF8_STRING", 20);

	[Sharpen.JavaName("UNIVERSAL_STRING")] public static readonly ASN1Type UniversalString = (ASN1Type)new ASN1Type(unchecked((byte)(0x1C))).Init("UNIVERSAL_STRING", 21);

	[Sharpen.JavaName("BMP_STRING")] public static readonly ASN1Type BmpString = (ASN1Type)new ASN1Type(unchecked((byte)(0x1E))).Init("BMP_STRING", 22);

	[Sharpen.JavaName("UTC_TIME")] public static readonly ASN1Type UtcTime = (ASN1Type)new ASN1Type(unchecked((byte)(0x17))).Init("UTC_TIME", 23);

	[Sharpen.JavaName("GENERALIZED_TIME")] public static readonly ASN1Type GeneralizedTime = (ASN1Type)new ASN1Type(unchecked((byte)(0x18))).Init("GENERALIZED_TIME", 24);

	private static readonly ASN1Type[] values_ = { Any, Boolean, Integer, BitString, OctetString, Null, ObjectIdentifier, Real, Enumerated, RelativeOid, Sequence, Set, NumericString, PrintableString, T61String, VideotexString, Ia5String, GraphicString, Iso646String, GeneralString, Utf8String, UniversalString, BmpString, UtcTime, GeneralizedTime };

	public static ASN1Type[] Values() {
		return (ASN1Type[])values_.Clone();
	}

	public static ASN1Type ValueOf(string name) {
		return (ASN1Type)Sharpen.Enum.ValueOf(typeof(ASN1Type), name);
	}

	public static readonly global::Sharpen.Set<ASN1Type> VALUES = Collections.UnmodifiableSet<ASN1Type>(EnumSet.AllOf<ASN1Type>(typeof(ASN1Type)));

	private readonly byte typeValue;

	internal ASN1Type(byte typeVal) {
		typeValue = typeVal;
	}

	public virtual byte TypeValue => typeValue;

	public static ASN1Type FromName(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (ASN1Type t in VALUES) {
			if (s.EqualsIgnoreCase(t.Name())) {
				return t;
			}
		}
		return null;
	}

	/// <summary>The first byte in DER encoding is made of following fields</summary>
	/// <param name="value">The original DER encoded byte</param>
	/// <returns>The <see cref="ASN1Type"/> value - <c>null</c> if no match found</returns>
	/// <seealso cref="ASN1Type.FromTypeValue"/>
	/// <remarks>
	/// <code>
	/// -------------------------------------------------
	/// |Bit 8|Bit 7|Bit 6|Bit 5|Bit 4|Bit 3|Bit 2|Bit 1|
	/// -------------------------------------------------
	/// |  Class    | CF  |        Type                 |
	/// -------------------------------------------------
	/// </code>
	/// </remarks>
	public static ASN1Type FromDERValue(int value) {
		return FromTypeValue(value & 0x1F);
	}

	/// <param name="value">The &quot;pure&quot; type value - with no extra bits set</param>
	/// <returns>The <see cref="ASN1Type"/> value - <c>null</c> if no match found</returns>
	public static ASN1Type FromTypeValue(int value) {
		if ((value < 0) || (value > 0x1F)) {
			// only 5 bits are used
			return null;
		}
		foreach (ASN1Type t in VALUES) {
			if ((sbyte)t.TypeValue == value) {
				return t;
			}
		}
		return null;
	}
}
