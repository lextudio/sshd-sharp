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
public class ASN1Class : Sharpen.Enum {
	// NOTE: order is crucial, so DON'T change it
	public static readonly ASN1Class UNIVERSAL = (ASN1Class)new ASN1Class(unchecked((byte)(0x00))).Init("UNIVERSAL", 0);

	public static readonly ASN1Class APPLICATION = (ASN1Class)new ASN1Class(unchecked((byte)(0x01))).Init("APPLICATION", 1);

	public static readonly ASN1Class CONTEXT = (ASN1Class)new ASN1Class(unchecked((byte)(0x02))).Init("CONTEXT", 2);

	public static readonly ASN1Class PRIVATE = (ASN1Class)new ASN1Class(unchecked((byte)(0x03))).Init("PRIVATE", 3);

	private static readonly ASN1Class[] values_ = { UNIVERSAL, APPLICATION, CONTEXT, PRIVATE };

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

	public virtual byte GetClassValue() {
		return byteValue;
	}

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
	 * @return       The {@link ASN1Class} value - {@code null} if no match found
	 * @see          #fromTypeValue(int)
	 */
	public static ASN1Class FromDERValue(int value) {
		return FromTypeValue((value >> 6) & 0x03);
	}

	/*
	 * @param  value The &quot;pure&quot; value - unshifted and with no extras
	 * @return       The {@link ASN1Class} value - {@code null} if no match found
	 */
	public static ASN1Class FromTypeValue(int value) {
		// all 4 values are defined
		if ((value < 0) || (value >= VALUES.Size())) {
			return null;
		}
		return VALUES.Get(value);
	}
}
