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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ASN1Type : Sharpen.Enum {
	public static readonly ASN1Type ANY = (ASN1Type)new ASN1Type(unchecked((byte)(0x00))).Init("ANY", 0);

	public static readonly ASN1Type BOOLEAN = (ASN1Type)new ASN1Type(unchecked((byte)(0x01))).Init("BOOLEAN", 1);

	public static readonly ASN1Type INTEGER = (ASN1Type)new ASN1Type(unchecked((byte)(0x02))).Init("INTEGER", 2);

	public static readonly ASN1Type BIT_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x03))).Init("BIT_STRING", 3);

	public static readonly ASN1Type OCTET_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x04))).Init("OCTET_STRING", 4);

	public static readonly ASN1Type NULL = (ASN1Type)new ASN1Type(unchecked((byte)(0x05))).Init("NULL", 5);

	public static readonly ASN1Type OBJECT_IDENTIFIER = (ASN1Type)new ASN1Type(unchecked((byte)(0x06))).Init("OBJECT_IDENTIFIER", 6);

	public static readonly ASN1Type REAL = (ASN1Type)new ASN1Type(unchecked((byte)(0x09))).Init("REAL", 7);

	public static readonly ASN1Type ENUMERATED = (ASN1Type)new ASN1Type(unchecked((byte)(0x0a))).Init("ENUMERATED", 8);

	public static readonly ASN1Type RELATIVE_OID = (ASN1Type)new ASN1Type(unchecked((byte)(0x0d))).Init("RELATIVE_OID", 9);

	public static readonly ASN1Type SEQUENCE = (ASN1Type)new ASN1Type(unchecked((byte)(0x10))).Init("SEQUENCE", 10);

	public static readonly ASN1Type SET = (ASN1Type)new ASN1Type(unchecked((byte)(0x11))).Init("SET", 11);

	public static readonly ASN1Type NUMERIC_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x12))).Init("NUMERIC_STRING", 12);

	public static readonly ASN1Type PRINTABLE_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x13))).Init("PRINTABLE_STRING", 13);

	public static readonly ASN1Type T61_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x14))).Init("T61_STRING", 14);

	public static readonly ASN1Type VIDEOTEX_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x15))).Init("VIDEOTEX_STRING", 15);

	public static readonly ASN1Type IA5_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x16))).Init("IA5_STRING", 16);

	public static readonly ASN1Type GRAPHIC_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x19))).Init("GRAPHIC_STRING", 17);

	public static readonly ASN1Type ISO646_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x1A))).Init("ISO646_STRING", 18);

	public static readonly ASN1Type GENERAL_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x1B))).Init("GENERAL_STRING", 19);

	public static readonly ASN1Type UTF8_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x0C))).Init("UTF8_STRING", 20);

	public static readonly ASN1Type UNIVERSAL_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x1C))).Init("UNIVERSAL_STRING", 21);

	public static readonly ASN1Type BMP_STRING = (ASN1Type)new ASN1Type(unchecked((byte)(0x1E))).Init("BMP_STRING", 22);

	public static readonly ASN1Type UTC_TIME = (ASN1Type)new ASN1Type(unchecked((byte)(0x17))).Init("UTC_TIME", 23);

	public static readonly ASN1Type GENERALIZED_TIME = (ASN1Type)new ASN1Type(unchecked((byte)(0x18))).Init("GENERALIZED_TIME", 24);

	private static readonly ASN1Type[] values_ = { ANY, BOOLEAN, INTEGER, BIT_STRING, OCTET_STRING, NULL, OBJECT_IDENTIFIER, REAL, ENUMERATED, RELATIVE_OID, SEQUENCE, SET, NUMERIC_STRING, PRINTABLE_STRING, T61_STRING, VIDEOTEX_STRING, IA5_STRING, GRAPHIC_STRING, ISO646_STRING, GENERAL_STRING, UTF8_STRING, UNIVERSAL_STRING, BMP_STRING, UTC_TIME, GENERALIZED_TIME };

	public static ASN1Type[] Values() {
		return (ASN1Type[])values_.Clone();
	}

	public static ASN1Type ValueOf(string name) {
		return (ASN1Type)Sharpen.Enum.ValueOf(typeof(ASN1Type), name);
	}

	public static readonly Set<ASN1Type> VALUES = Collections.UnmodifiableSet<ASN1Type>(EnumSet.AllOf<ASN1Type>(typeof(ASN1Type)));

	private readonly byte typeValue;

	internal ASN1Type(byte typeVal) {
		typeValue = typeVal;
	}

	public virtual byte GetTypeValue() {
		return typeValue;
	}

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

	/*
	 * <P>
	 * The first byte in DER encoding is made of following fields
	 * </P>
	 *
	 * <pre>
	 *-------------------------------------------------
	 *|Bit 8|Bit 7|Bit 6|Bit 5|Bit 4|Bit 3|Bit 2|Bit 1|
	 *-------------------------------------------------
	 *|  Class    | CF  |        Type                 |
	 *-------------------------------------------------
	 * </pre>
	 *
	 * @param  value The original DER encoded byte
	 * @return       The {@link ASN1Type} value - {@code null} if no match found
	 * @see          #fromTypeValue(int)
	 */
	public static ASN1Type FromDERValue(int value) {
		return FromTypeValue(value & 0x1F);
	}

	/*
	 * @param  value The &quot;pure&quot; type value - with no extra bits set
	 * @return       The {@link ASN1Type} value - {@code null} if no match found
	 */
	public static ASN1Type FromTypeValue(int value) {
		if ((value < 0) || (value > 0x1F)) {
			// only 5 bits are used
			return null;
		}
		foreach (ASN1Type t in VALUES) {
			if ((sbyte)t.GetTypeValue() == value) {
				return t;
			}
		}
		return null;
	}
}
