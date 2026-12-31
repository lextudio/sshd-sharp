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
namespace SshdSharp.Common.Kex;

using Sharpen;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <summary>Simple class holding the data for DH group key exchanges.</summary>
public sealed class DHGroupData {
	[Sharpen.JavaName("OAKLEY_GROUPS")] private static readonly ConcurrentHashMap<string, byte[]> OakleyGroups = new ConcurrentHashMap<string, byte[]>();

	private DHGroupData() {
		throw new System.NotSupportedException("No instance allowed");
	}

	public static byte[] GetG() {
		return new byte[] { unchecked((byte)(0x02)) };
	}

	public static byte[] GetP1() {
		return new byte[] { unchecked((byte)(0x00)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xC9)), unchecked((byte)(0x0F)), unchecked((byte)(0xDA)), unchecked((byte)(0xA2)), unchecked((byte)(0x21)), unchecked((byte)(0x68)), unchecked((byte)(0xC2)), unchecked((byte)(0x34)), unchecked((byte)(0xC4)), unchecked((byte)(0xC6)), unchecked((byte)(0x62)), unchecked((byte)(0x8B)), unchecked((byte)(0x80)), unchecked((byte)(0xDC)), unchecked((byte)(0x1C)), unchecked((byte)(0xD1)), unchecked((byte)(0x29)), unchecked((byte)(0x02)), unchecked((byte)(0x4E)), unchecked((byte)(0x08)), unchecked((byte)(0x8A)), unchecked((byte)(0x67)), unchecked((byte)(0xCC)), unchecked((byte)(0x74)), unchecked((byte)(0x02)), unchecked((byte)(0x0B)), unchecked((byte)(0xBE)), unchecked((byte)(0xA6)), unchecked((byte)(0x3B)), unchecked((byte)(0x13)), unchecked((byte)(0x9B)), unchecked((byte)(0x22)), unchecked((byte)(0x51)), unchecked((byte)(0x4A)), unchecked((byte)(0x08)), unchecked((byte)(0x79)), unchecked((byte)(0x8E)), unchecked((byte)(0x34)), unchecked((byte)(0x04)), unchecked((byte)(0xDD)), unchecked((byte)(0xEF)), unchecked((byte)(0x95)), unchecked((byte)(0x19)), unchecked((byte)(0xB3)), unchecked((byte)(0xCD)), unchecked((byte)(0x3A)), unchecked((byte)(0x43)), unchecked((byte)(0x1B)), unchecked((byte)(0x30)), unchecked((byte)(0x2B)), unchecked((byte)(0x0A)), unchecked((byte)(0x6D)), unchecked((byte)(0xF2)), unchecked((byte)(0x5F)), unchecked((byte)(0x14)), unchecked((byte)(0x37)), unchecked((byte)(0x4F)), unchecked((byte)(0xE1)), unchecked((byte)(0x35)), unchecked((byte)(0x6D)), unchecked((byte)(0x6D)), unchecked((byte)(0x51)), unchecked((byte)(0xC2)), unchecked((byte)(0x45)), unchecked((byte)(0xE4)), unchecked((byte)(0x85)), unchecked((byte)(0xB5)), unchecked((byte)(0x76)), unchecked((byte)(0x62)), unchecked((byte)(0x5E)), unchecked((byte)(0x7E)), unchecked((byte)(0xC6)), unchecked((byte)(0xF4)), unchecked((byte)(0x4C)), unchecked((byte)(0x42)), unchecked((byte)(0xE9)), unchecked((byte)(0xA6)), unchecked((byte)(0x37)), unchecked((byte)(0xED)), unchecked((byte)(0x6B)), unchecked((byte)(0x0B)), unchecked((byte)(0xFF)), unchecked((byte)(0x5C)), unchecked((byte)(0xB6)), unchecked((byte)(0xF4)), unchecked((byte)(0x06)), unchecked((byte)(0xB7)), unchecked((byte)(0xED)), unchecked((byte)(0xEE)), unchecked((byte)(0x38)), unchecked((byte)(0x6B)), unchecked((byte)(0xFB)), unchecked((byte)(0x5A)), unchecked((byte)(0x89)), unchecked((byte)(0x9F)), unchecked((byte)(0xA5)), unchecked((byte)(0xAE)), unchecked((byte)(0x9F)), unchecked((byte)(0x24)), unchecked((byte)(0x11)), unchecked((byte)(0x7C)), unchecked((byte)(0x4B)), unchecked((byte)(0x1F)), unchecked((byte)(0xE6)), unchecked((byte)(0x49)), unchecked((byte)(0x28)), unchecked((byte)(0x66)), unchecked((byte)(0x51)), unchecked((byte)(0xEC)), unchecked((byte)(0xE6)), unchecked((byte)(0x53)), unchecked((byte)(0x81)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)) };
	}

	public static byte[] GetP14() {
		return new byte[] { unchecked((byte)(0x00)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xC9)), unchecked((byte)(0x0F)), unchecked((byte)(0xDA)), unchecked((byte)(0xA2)), unchecked((byte)(0x21)), unchecked((byte)(0x68)), unchecked((byte)(0xC2)), unchecked((byte)(0x34)), unchecked((byte)(0xC4)), unchecked((byte)(0xC6)), unchecked((byte)(0x62)), unchecked((byte)(0x8B)), unchecked((byte)(0x80)), unchecked((byte)(0xDC)), unchecked((byte)(0x1C)), unchecked((byte)(0xD1)), unchecked((byte)(0x29)), unchecked((byte)(0x02)), unchecked((byte)(0x4E)), unchecked((byte)(0x08)), unchecked((byte)(0x8A)), unchecked((byte)(0x67)), unchecked((byte)(0xCC)), unchecked((byte)(0x74)), unchecked((byte)(0x02)), unchecked((byte)(0x0B)), unchecked((byte)(0xBE)), unchecked((byte)(0xA6)), unchecked((byte)(0x3B)), unchecked((byte)(0x13)), unchecked((byte)(0x9B)), unchecked((byte)(0x22)), unchecked((byte)(0x51)), unchecked((byte)(0x4A)), unchecked((byte)(0x08)), unchecked((byte)(0x79)), unchecked((byte)(0x8E)), unchecked((byte)(0x34)), unchecked((byte)(0x04)), unchecked((byte)(0xDD)), unchecked((byte)(0xEF)), unchecked((byte)(0x95)), unchecked((byte)(0x19)), unchecked((byte)(0xB3)), unchecked((byte)(0xCD)), unchecked((byte)(0x3A)), unchecked((byte)(0x43)), unchecked((byte)(0x1B)), unchecked((byte)(0x30)), unchecked((byte)(0x2B)), unchecked((byte)(0x0A)), unchecked((byte)(0x6D)), unchecked((byte)(0xF2)), unchecked((byte)(0x5F)), unchecked((byte)(0x14)), unchecked((byte)(0x37)), unchecked((byte)(0x4F)), unchecked((byte)(0xE1)), unchecked((byte)(0x35)), unchecked((byte)(0x6D)), unchecked((byte)(0x6D)), unchecked((byte)(0x51)), unchecked((byte)(0xC2)), unchecked((byte)(0x45)), unchecked((byte)(0xE4)), unchecked((byte)(0x85)), unchecked((byte)(0xB5)), unchecked((byte)(0x76)), unchecked((byte)(0x62)), unchecked((byte)(0x5E)), unchecked((byte)(0x7E)), unchecked((byte)(0xC6)), unchecked((byte)(0xF4)), unchecked((byte)(0x4C)), unchecked((byte)(0x42)), unchecked((byte)(0xE9)), unchecked((byte)(0xA6)), unchecked((byte)(0x37)), unchecked((byte)(0xED)), unchecked((byte)(0x6B)), unchecked((byte)(0x0B)), unchecked((byte)(0xFF)), unchecked((byte)(0x5C)), unchecked((byte)(0xB6)), unchecked((byte)(0xF4)), unchecked((byte)(0x06)), unchecked((byte)(0xB7)), unchecked((byte)(0xED)), unchecked((byte)(0xEE)), unchecked((byte)(0x38)), unchecked((byte)(0x6B)), unchecked((byte)(0xFB)), unchecked((byte)(0x5A)), unchecked((byte)(0x89)), unchecked((byte)(0x9F)), unchecked((byte)(0xA5)), unchecked((byte)(0xAE)), unchecked((byte)(0x9F)), unchecked((byte)(0x24)), unchecked((byte)(0x11)), unchecked((byte)(0x7C)), unchecked((byte)(0x4B)), unchecked((byte)(0x1F)), unchecked((byte)(0xE6)), unchecked((byte)(0x49)), unchecked((byte)(0x28)), unchecked((byte)(0x66)), unchecked((byte)(0x51)), unchecked((byte)(0xEC)), unchecked((byte)(0xE4)), unchecked((byte)(0x5B)), unchecked((byte)(0x3D)), unchecked((byte)(0xC2)), unchecked((byte)(0x00)), unchecked((byte)(0x7C)), unchecked((byte)(0xB8)), unchecked((byte)(0xA1)), unchecked((byte)(0x63)), unchecked((byte)(0xBF)), unchecked((byte)(0x05)), unchecked((byte)(0x98)), unchecked((byte)(0xDA)), unchecked((byte)(0x48)), unchecked((byte)(0x36)), unchecked((byte)(0x1C)), unchecked((byte)(0x55)), unchecked((byte)(0xD3)), unchecked((byte)(0x9A)), unchecked((byte)(0x69)), unchecked((byte)(0x16)), unchecked((byte)(0x3F)), unchecked((byte)(0xA8)), unchecked((byte)(0xFD)), unchecked((byte)(0x24)), unchecked((byte)(0xCF)), unchecked((byte)(0x5F)), unchecked((byte)(0x83)), unchecked((byte)(0x65)), unchecked((byte)(0x5D)), unchecked((byte)(0x23)), unchecked((byte)(0xDC)), unchecked((byte)(0xA3)), unchecked((byte)(0xAD)), unchecked((byte)(0x96)), unchecked((byte)(0x1C)), unchecked((byte)(0x62)), unchecked((byte)(0xF3)), unchecked((byte)(0x56)), unchecked((byte)(0x20)), unchecked((byte)(0x85)), unchecked((byte)(0x52)), unchecked((byte)(0xBB)), unchecked((byte)(0x9E)), unchecked((byte)(0xD5)), unchecked((byte)(0x29)), unchecked((byte)(0x07)), unchecked((byte)(0x70)), unchecked((byte)(0x96)), unchecked((byte)(0x96)), unchecked((byte)(0x6D)), unchecked((byte)(0x67)), unchecked((byte)(0x0C)), unchecked((byte)(0x35)), unchecked((byte)(0x4E)), unchecked((byte)(0x4A)), unchecked((byte)(0xBC)), unchecked((byte)(0x98)), unchecked((byte)(0x04)), unchecked((byte)(0xF1)), unchecked((byte)(0x74)), unchecked((byte)(0x6C)), unchecked((byte)(0x08)), unchecked((byte)(0xCA)), unchecked((byte)(0x18)), unchecked((byte)(0x21)), unchecked((byte)(0x7C)), unchecked((byte)(0x32)), unchecked((byte)(0x90)), unchecked((byte)(0x5E)), unchecked((byte)(0x46)), unchecked((byte)(0x2E)), unchecked((byte)(0x36)), unchecked((byte)(0xCE)), unchecked((byte)(0x3B)), unchecked((byte)(0xE3)), unchecked((byte)(0x9E)), unchecked((byte)(0x77)), unchecked((byte)(0x2C)), unchecked((byte)(0x18)), unchecked((byte)(0x0E)), unchecked((byte)(0x86)), unchecked((byte)(0x03)), unchecked((byte)(0x9B)), unchecked((byte)(0x27)), unchecked((byte)(0x83)), unchecked((byte)(0xA2)), unchecked((byte)(0xEC)), unchecked((byte)(0x07)), unchecked((byte)(0xA2)), unchecked((byte)(0x8F)), unchecked((byte)(0xB5)), unchecked((byte)(0xC5)), unchecked((byte)(0x5D)), unchecked((byte)(0xF0)), unchecked((byte)(0x6F)), unchecked((byte)(0x4C)), unchecked((byte)(0x52)), unchecked((byte)(0xC9)), unchecked((byte)(0xDE)), unchecked((byte)(0x2B)), unchecked((byte)(0xCB)), unchecked((byte)(0xF6)), unchecked((byte)(0x95)), unchecked((byte)(0x58)), unchecked((byte)(0x17)), unchecked((byte)(0x18)), unchecked((byte)(0x39)), unchecked((byte)(0x95)), unchecked((byte)(0x49)), unchecked((byte)(0x7C)), unchecked((byte)(0xEA)), unchecked((byte)(0x95)), unchecked((byte)(0x6A)), unchecked((byte)(0xE5)), unchecked((byte)(0x15)), unchecked((byte)(0xD2)), unchecked((byte)(0x26)), unchecked((byte)(0x18)), unchecked((byte)(0x98)), unchecked((byte)(0xFA)), unchecked((byte)(0x05)), unchecked((byte)(0x10)), unchecked((byte)(0x15)), unchecked((byte)(0x72)), unchecked((byte)(0x8E)), unchecked((byte)(0x5A)), unchecked((byte)(0x8A)), unchecked((byte)(0xAC)), unchecked((byte)(0xAA)), unchecked((byte)(0x68)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)), unchecked((byte)(0xFF)) };
	}

	public static byte[] GetP15() {
		return GetOakleyGroupPrimeValue("group15.prime");
	}

	public static byte[] GetP16() {
		return GetOakleyGroupPrimeValue("group16.prime");
	}

	public static byte[] GetP17() {
		return GetOakleyGroupPrimeValue("group17.prime");
	}

	public static byte[] GetP18() {
		return GetOakleyGroupPrimeValue("group18.prime");
	}

	/// <param name="name">The name of the resource file containing the prime value data</param>
	/// <returns>The prime value bytes suitable for building a <c>BigInteger</c></returns>
	public static byte[] GetOakleyGroupPrimeValue(string name) {
		byte[] value = OakleyGroups.ComputeIfAbsent(name, new FunctionLambda<string, byte[]>((a0_) => ReadOakleyGroupPrimeValue(a0_)));
		return (value == null) ? null : ((byte[])value.Clone());
	}

	/// <summary>Reads a HEX-encoded Oakley prime value from an internal resource file</summary>
	/// <param name="name">
	/// The name of the resource file containing the prime value data. See
	///                 <c>org.apache.sshd.common.kex</c> package for available primes
	/// </param>
	/// <returns>The prime value bytes suitable for building a <c>BigInteger</c></returns>
	/// <seealso cref="DHGroupData.ReadOakleyGroupPrimeValue"/>
	/// <remarks>Throws <c>IOError</c> If failed to access/read the required resource</remarks>
	public static byte[] ReadOakleyGroupPrimeValue(string name) {
		try {
			using (InputStream stream = (typeof(DHGroupData)).GetResourceAsStream(name))
			{
				if (stream == null) {
					throw new System.IO.FileNotFoundException("Resource not found: " + name);
				}
				return ReadOakleyGroupPrimeValue(stream);
			}
		}
		catch (System.IO.IOException e) {
			throw new IOError(e);
		}
	}

	public static byte[] ReadOakleyGroupPrimeValue(InputStream stream) {
		using (Reader rdr = new InputStreamReader(stream, StandardCharsets.UTF_8))
		{
			return ReadOakleyGroupPrimeValue(rdr);
		}
	}

	public static byte[] ReadOakleyGroupPrimeValue(Reader r) {
		using (BufferedReader br = new BufferedReader(r))
		{
			return ReadOakleyGroupPrimeValue(br);
		}
	}

	/// <summary>Reads a HEX encoded prime value from a possibly multi-line input as follows:</summary>
	/// <param name="br">The <c>BufferedReader</c> to read the data from</param>
	/// <returns>The prime value bytes suitable for building a <c>BigInteger</c></returns>
	/// <exception cref="System.IO.IOException">If invalid data or no encoded value found</exception>
	/// <seealso cref="DHGroupData.ParseOakleyGroupPrimeValue"/>
	/// <remarks>
	/// <list type="bullet">
	/// <para>
	/// <item><description>Lines are trimmed and all whitespaces removed.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Empty lines (after trimming) are ignored.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Lines beginning with &quot;#&quot; are ignored (assumed to be comments).</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Remaining lines are appended to one big string assumed to contain the HEX-encoded value</description></item>
	/// </para>
	/// </list>
	/// </remarks>
	public static byte[] ReadOakleyGroupPrimeValue(BufferedReader br) {
		try {
			byte[] value = ReadOakleyGroupPrimeValue(br.Lines());
			if (NumberUtils.IsEmpty(value)) {
				throw new System.IO.EndOfStreamException("No prime value data found");
			}
			return value;
		}
		catch (NumberFormatException e) {
			throw new StreamCorruptedException("Invalid value: " + e.Message);
		}
	}

	public static byte[] ReadOakleyGroupPrimeValue(Stream<string> lines) {
		string str = lines.Map<string>(new FunctionLambda<string, string>((a0_) => GenericUtils.TrimToEmpty(a0_))).Map<string>(new FunctionLambda<string, string>((s) => s.ReplaceAll("\\s", ""))).Filter(new PredicateLambda<string>((a0_) => GenericUtils.IsNotEmpty(Strings.Chars(a0_)))).Filter(new PredicateLambda<string>((s) => !s.StartsWithOrdinal("#"))).Collect<string, object>(Collectors.Joining());
		return ParseOakleyGroupPrimeValue(str);
	}

	/// <summary>Parses the string assumed to contain a HEX-encoded Oakely prime value in big endian format</summary>
	/// <param name="str">The HEX-encoded string to decode - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The prime value bytes suitable for building a <c>BigInteger</c> or empty array if
	///                               no input
	/// </returns>
	/// <remarks>Throws <c>NumberFormatException</c> if malformed encoded value</remarks>
	public static byte[] ParseOakleyGroupPrimeValue(string str) {
		int len = GenericUtils.Length(Strings.Chars(str));
		if (len <= 0) {
			return GenericUtils.EmptyByteArray;
		}
		if ((len & 0x01) != 0) {
			throw new NumberFormatException("Incomplete HEX value representation");
		}
		byte[] group = new byte[(len / 2) + 1];
		group[0] = 0;
		for (int l = 1, pos = 0; l < group.Length; l++, pos += 2) {
			char hi = str[pos];
			char lo = str[pos + 1];
			group[l] = BufferUtils.FromHex(hi, lo);
		}
		return group;
	}
}
