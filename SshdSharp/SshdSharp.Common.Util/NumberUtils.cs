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
namespace SshdSharp.Common.Util;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class NumberUtils {
	/*
	 * A {@link List} of all the {@link Class} types used to represent the primitive numerical values
	 */
	public static readonly List<System.Type> NUMERIC_PRIMITIVE_CLASSES = GenericUtils.UnmodifiableList<System.Type>(Byte.TYPE, Short.TYPE, Integer.TYPE, Long.TYPE, Float.TYPE, Double.TYPE);

	private NumberUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * @param  value The original (non-negative) value
	 * @return       The closest <U>positive</U> power of 2 that is greater or equal to the value. If none can be found
	 *               then returns the original value
	 */
	public static int GetNextPowerOf2(int value) {
		if (value < 0) {
			throw new System.ArgumentException("Negative value N/A: " + value);
		}
		int j = 1;
		while (j < value) {
			j <<= 1;
			// Did we stumble onto the realm of values beyond 2GB ?
			if (j <= 0) {
				return value;
			}
		}
		return j;
	}

	public static int HashCode(params long[] values) {
		return Arrays.HashCode(values);
	}

	public static int HashCode(params int[] values) {
		return Arrays.HashCode(values);
	}

	public static int HashCode(params byte[] values) {
		return Arrays.HashCode(values);
	}

	public static int HashCode(byte[] a, int offset, int len) {
		if (len == 0) {
			return 0;
		}
		int result = 1;
		for (int pos = offset, count = 0; count < len; pos++, count++) {
			byte element = a[pos];
			result = 31 * result + (sbyte)element;
		}
		return result;
	}

	public static int DiffOffset(byte[] a1, int startPos1, byte[] a2, int startPos2, int len) {
		for (int pos1 = startPos1, pos2 = startPos2, count = 0; count < len; pos1++, pos2++, count++) {
			byte v1 = a1[pos1];
			byte v2 = a2[pos2];
			if (v1 != v2) {
				return count;
			}
		}
		return -1;
	}

	/*
	 * @param  clazz The {@link Class} to examine - ignored if {@code null}
	 * @return       If the class is a {@link Number} or one of the primitive numerical types
	 * @see          #NUMERIC_PRIMITIVE_CLASSES
	 */
	public static bool IsNumericClass(System.Type clazz) {
		if (clazz == null) {
			return false;
		}
		// turns out that the primitive types are not assignable to Number
		if ((typeof(object)).IsAssignableFrom(clazz)) {
			return true;
		}
		return NUMERIC_PRIMITIVE_CLASSES.IndexOf(clazz) >= 0;
	}

	/*
	 * Converts a {@link Number} into an {@link Integer} if not already such
	 *
	 * @param  n The {@link Number} - ignored if {@code null}
	 * @return   The equivalent {@link Integer} value
	 */
	public static int? ToInteger(object n) {
		if (n == null) {
			return null;
		}
		else if (n is int) {
			return (int?)n;
		}
		else {
			return Number.IntValue(n);
		}
	}

	public static string Join(CharSequence separator, params long[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (long v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(v);
		}
		return sb.ToString();
	}

	public static string Join(char separator, params long[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (long v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(v);
		}
		return sb.ToString();
	}

	public static string Join(CharSequence separator, bool unsigned, params byte[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (byte v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(unsigned ? (v & 0xFF) : (sbyte)v);
		}
		return sb.ToString();
	}

	public static string Join(char separator, bool unsigned, params byte[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (byte v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(unsigned ? (v & 0xFF) : (sbyte)v);
		}
		return sb.ToString();
	}

	public static string Join(CharSequence separator, params int[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (int v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(v);
		}
		return sb.ToString();
	}

	public static string Join(char separator, params int[] values) {
		if (IsEmpty(values)) {
			return "";
		}
		StringBuilder sb = new StringBuilder(values.Length * Byte.SIZE);
		foreach (int v in values) {
			if (sb.Length() > 0) {
				sb.Append(separator);
			}
			sb.Append(v);
		}
		return sb.ToString();
	}

	public static byte[] EmptyIfNull(byte[] a) {
		return (a == null) ? GenericUtils.EMPTY_BYTE_ARRAY : a;
	}

	public static bool IsEmpty(byte[] a) {
		return Length(a) <= 0;
	}

	public static bool IsEmpty(int[] a) {
		return Length(a) <= 0;
	}

	public static bool IsEmpty(long[] a) {
		return Length(a) <= 0;
	}

	public static int Length(params byte[] a) {
		return (a == null) ? 0 : a.Length;
	}

	public static int Length(params int[] a) {
		return (a == null) ? 0 : a.Length;
	}

	public static int Length(params long[] a) {
		return (a == null) ? 0 : a.Length;
	}

	public static List<int?> AsList(params int[] values) {
		int len = Length(values);
		if (len <= 0) {
			return Collections.EmptyList<int?>();
		}
		List<int?> l = new ArrayList<int?>(len);
		foreach (int v in values) {
			l.Add(v);
		}
		return l;
	}

	/*
	 * Checks if optional sign and all others are '0'-'9'
	 *
	 * @param  cs The {@link CharSequence} to check
	 * @return    {@code true} if valid integer number
	 */
	public static bool IsIntegerNumber(CharSequence cs) {
		if (GenericUtils.IsEmpty(cs)) {
			return false;
		}
		for (int index = 0, len = cs.Length(); index < len; index++) {
			char c = cs.CharAt(index);
			if ((c >= '0') && (c <= '9')) {
				continue;
			}
			if ((c == '+') || (c == '-')) {
				if (index == 0) {
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
