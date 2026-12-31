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

public class ASN1Class : Sharpen.Enum {
	// NOTE: order is crucial, so DON'T change it
	[Sharpen.JavaName("UNIVERSAL")] public static readonly ASN1Class Universal = (ASN1Class)new ASN1Class(unchecked((byte)(0x00))).Init("UNIVERSAL", 0);

	[Sharpen.JavaName("APPLICATION")] public static readonly ASN1Class Application = (ASN1Class)new ASN1Class(unchecked((byte)(0x01))).Init("APPLICATION", 1);

	[Sharpen.JavaName("CONTEXT")] public static readonly ASN1Class Context = (ASN1Class)new ASN1Class(unchecked((byte)(0x02))).Init("CONTEXT", 2);

	[Sharpen.JavaName("PRIVATE")] public static readonly ASN1Class Private = (ASN1Class)new ASN1Class(unchecked((byte)(0x03))).Init("PRIVATE", 3);

	private static readonly ASN1Class[] values_ = { Universal, Application, Context, Private };

	public static ASN1Class[] Values() {
		return (ASN1Class[])values_.Clone();
	}

	public static ASN1Class ValueOf(string name) {
		return (ASN1Class)Sharpen.Enum.ValueOf(typeof(ASN1Class), name);
	}

	public static readonly List<ASN1Class> VALUES = Collections.UnmodifiableList<ASN1Class>(Arrays.AsList<ASN1Class>(Values()));

	private readonly byte byteValue;

	internal ASN1Class(byte classValue) {
		byteValue = classValue;
	}

	public virtual byte ClassValue => byteValue;

	public static ASN1Class FromName(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (ASN1Class c in VALUES) {
			if (s.EqualsIgnoreCase(c.Name())) {
				return c;
			}
		}
		return null;
	}

	/// <summary>The first byte in DER encoding is made of following fields</summary>
	/// <param name="value">The original DER encoded byte</param>
	/// <returns>The <see cref="ASN1Class"/> value - <c>null</c> if no match found</returns>
	/// <seealso cref="ASN1Class.FromTypeValue"/>
	/// <remarks>
	/// <code>
	/// -------------------------------------------------
	/// |Bit 8|Bit 7|Bit 6|Bit 5|Bit 4|Bit 3|Bit 2|Bit 1|
	/// -------------------------------------------------
	/// |  Class    | CF  |        Type                 |
	/// -------------------------------------------------
	/// </code>
	/// </remarks>
	public static ASN1Class FromDERValue(int value) {
		return FromTypeValue((value >> 6) & 0x03);
	}

	/// <param name="value">The &quot;pure&quot; value - unshifted and with no extras</param>
	/// <returns>The <see cref="ASN1Class"/> value - <c>null</c> if no match found</returns>
	public static ASN1Class FromTypeValue(int value) {
		// all 4 values are defined
		if ((value < 0) || (value >= VALUES.Size())) {
			return null;
		}
		return VALUES.Get(value);
	}
}
