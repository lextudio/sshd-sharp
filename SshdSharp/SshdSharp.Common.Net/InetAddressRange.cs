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
namespace SshdSharp.Common.Net;

using Sharpen;

/// <summary>Describes a range of IP addresses specified in CIDR notation.</summary>
public sealed class InetAddressRange {
	[Sharpen.JavaName("IP4_BYTE")] private const string Ip4Byte = "(\\d{1,3})";

	[Sharpen.JavaName("IP4_DOT_BYTE")] private const string Ip4DotByte = "(?:\\.(\\d{1,3}))";

	[Sharpen.JavaName("IP4_PREFIX")] private const string Ip4Prefix = "(\\d{1,3})(?:(?:\\.(\\d{1,3}))(?:(?:\\.(\\d{1,3}))(?:(?:\\.(\\d{1,3})))?)?)?";

	[Sharpen.JavaName("BITS")] private const string Bits = "(\\d{1,3})";

	[Sharpen.JavaName("IP4_CIDR")] private static readonly Pattern Ip4Cidr = Pattern.Compile('^' + Ip4Prefix + "/" + Bits + '$');

	[Sharpen.JavaName("IP6_WORD")] private const string Ip6Word = "(?:[0-9a-fA-F]{1,4})";

	[Sharpen.JavaName("IP6_PART")] private const string Ip6Part = "((?:[0-9a-fA-F]{1,4})(?::(?:[0-9a-fA-F]{1,4}))*+)";

	[Sharpen.JavaName("IP6_CIDR")] private static readonly Pattern Ip6Cidr = Pattern.Compile('^' + Ip6Part + "?(?:::" + Ip6Part + "?)?" + '/' + Bits + '$');

	private readonly byte[] @base;

	private readonly byte[] mask;

	private readonly byte[] broadcast;

	private readonly int networkZoneBits;

	private InetAddressRange(byte[] @base, int bits) {
		byte[] netmask = new byte[@base.Length];
		InetAddressRange.Builder.ComputeMask(netmask, bits);
		byte[] net = InetAddressRange.Builder.And(@base, netmask);
		this.broadcast = InetAddressRange.Builder.InvertedOr(net, netmask);
		this.@base = net;
		this.mask = netmask;
		this.networkZoneBits = bits;
	}

	/// <summary>Creates an <see cref="InetAddressRange"/> for a CIDR.</summary>
	/// <param name="cidr">the CIDR</param>
	/// <returns>an <see cref="InetAddressRange"/></returns>
	/// <exception cref="System.ArgumentException">if the <c>cidr</c> cannot be parsed as a CIDR.</exception>
	public static InetAddressRange FromCIDR(string cidr) {
		return InetAddressRange.Builder.Build(cidr);
	}

	/// <summary>Tests whether a given string is a valid CIDR.</summary>
	/// <param name="cidr">the string to test</param>
	/// <returns><c>true</c> if the string can be parsed as a CIDR; <c>false</c> otherwise</returns>
	public static bool IsCIDR(string cidr) {
		try {
			return FromCIDR(cidr) != null;
		}
		catch (System.ArgumentException e) {
			return false;
		}
	}

	/// <summary>Tells whether this is an IPv4 address range.</summary>
	/// <value><c>true</c> if this is an IPv4 address range, <c>false</c> otherwise</value>
	public bool IsIpV4 => @base.Length == 4;

	/// <summary>Tells whether this is an IPv6 address range.</summary>
	/// <value><c>true</c> if this is an IPv6 address range, <c>false</c> otherwise</value>
	public bool IsIpV6 => @base.Length == 16;

	/// <summary>Retrieves the first address of this range as a MSB-first byte array.</summary>
	/// <param name="inclusive">whether to consider the zeroth address the first.</param>
	/// <returns>the first address of the range</returns>
	/// <remarks>If <c>subnetBits() &lt;= 1</c>, the address returned is always the zeroth address.</remarks>
	public byte[] First(bool inclusive) {
		if (inclusive || networkZoneBits + 1 >= @base.Length * 8) {
			return ((byte[])@base.Clone());
		}
		byte[] result = ((byte[])@base.Clone());
		result[result.Length - 1] = unchecked((byte)(result[result.Length - 1] | (1)));
		return result;
	}

	/// <summary>Retrieves the last address of this range as a MSB-first byte array.</summary>
	/// <param name="inclusive">whether to consider the direct broadcast address the last.</param>
	/// <returns>the last address of the range</returns>
	/// <remarks>
	/// If <c>subnetBits() &lt;= 1</c>, the address returned is always the <see cref="InetAddressRange.BroadcastAddress"/>.
	/// </remarks>
	public byte[] Last(bool inclusive) {
		if (inclusive || networkZoneBits + 1 >= @base.Length * 8) {
			return ((byte[])broadcast.Clone());
		}
		byte[] result = ((byte[])broadcast.Clone());
		result[result.Length - 1] = unchecked((byte)(result[result.Length - 1] & (~1)));
		return result;
	}

	/// <summary>Retrieves the broadcast address of this range as a MSB-first byte array.</summary>
	/// <returns>the broadcast address of the range</returns>
	public byte[] BroadcastAddress() {
		return ((byte[])broadcast.Clone());
	}

	/// <summary>Tests whether this range contains the given <c>InetAddress</c>.</summary>
	/// <param name="address"><c>InetAddress</c> to test</param>
	/// <returns><c>true</c> if the address is in the range; <c>false</c> otherwise</returns>
	public bool Contains(InetAddress address) {
		return Contains(address.GetAddress());
	}

	/// <summary>Tests whether this range contains the given IP address.</summary>
	/// <param name="address">the IP address to test, as an MSB-first byte array</param>
	/// <returns><c>true</c> if the address is in the range; <c>false</c> otherwise</returns>
	public bool Contains(byte[] address) {
		if (address.Length != mask.Length) {
			return false;
		}
		return Arrays.Equals(@base, InetAddressRange.Builder.And(address, mask));
	}

	/// <summary>Tests whether this range completely contains a given other range.</summary>
	/// <param name="other"><see cref="InetAddressRange"/> to test</param>
	/// <returns><c>true</c> if the other range is completely contained in this range; <c>false</c> otherwise</returns>
	public bool Contains(InetAddressRange other) {
		return Contains(other.First(true)) && Contains(other.Last(true));
	}

	/// <summary>Tests whether this range overlaps a given other range.</summary>
	/// <param name="other"><see cref="InetAddressRange"/> to test</param>
	/// <returns><c>true</c> if this range overlaps with the other range; <c>false</c> otherwise</returns>
	public bool Overlaps(InetAddressRange other) {
		return Contains(other.First(true)) || Contains(other.Last(true));
	}

	/// <summary>Retrieves the number of bits for the network zone.</summary>
	/// <returns>the number of bits for the network zone</returns>
	public int NetworkZoneBits() {
		return networkZoneBits;
	}

	/// <summary>Retrieves the number of bits for the subnet.</summary>
	/// <returns>the number of bits for the subnet</returns>
	public int SubnetBits() {
		return @base.Length * 8 - networkZoneBits;
	}

	/// <summary>Determines the number of IP addresses in the range.</summary>
	/// <param name="inclusive">whether to include the first and last (broadcast) addresses in the count</param>
	/// <returns>the number of addresses in the subnet</returns>
	/// <remarks>If <c>subnetBits() &lt;= 1</c>, the count always includes the first and last address.</remarks>
	public long NumberOfAddresses(bool inclusive) {
		long n = 1L << SubnetBits();
		return (inclusive || n <= 2) ? n : n - 2;
	}

	public override int GetHashCode() {
		int prime = 31;
		int result = 1;
		result = prime * result + Arrays.HashCode(@base);
		result = prime * result + Integer.HashCode(networkZoneBits);
		return result;
	}

	public override bool Equals(object obj) {
		if ((object)this == (object)obj) {
			return true;
		}
		if (obj == null || this.GetType() != obj.GetType()) {
			return false;
		}
		InetAddressRange other = (InetAddressRange)obj;
		return Arrays.Equals(@base, other.@base) && networkZoneBits == other.networkZoneBits;
	}

	public override string ToString() {
		if (@base.Length == 4) {
			return ToStringIp4();
		}
		return ToStringIp6();
	}

	private string ToStringIp4() {
		StringBuilder b = new StringBuilder();
		int j = @base.Length;
		// Omit trailing zeroes
		while (j > 0 && @base[j - 1] == 0) {
			j--;
		}
		for (int i = 0; i < j; i++) {
			if (i > 0) {
				b.Append('.');
			}
			b.Append(@base[i] & 0xFF);
		}
		return b.Append('/').Append(networkZoneBits).ToString();
	}

	private string ToStringIp6() {
		StringBuilder b = new StringBuilder();
		int[] w = new int[@base.Length / 2];
		for (int i = 0; i < w.Length; i++) {
			w[i] = ((@base[2 * i] & 0xFF) << 8) + (@base[2 * i + 1] & 0xFF);
		}
		// Find the longest sequence of zeroes; we'll collapse it to a single ::
		int longest = -1;
		int longestStart = -1;
		int length = -1;
		int start = -1;
		for (int i = 0; i < w.Length; i++) {
			if (w[i] != 0) {
				if (length > longest) {
					longest = length;
					longestStart = start;
				}
				length = -1;
				start = -1;
			}
			else if (start < 0) {
				start = i;
				length = 1;
			}
			else {
				length++;
			}
		}
		if (length >= longest) {
			longest = length;
			longestStart = start;
		}
		if (longestStart < 0) {
			longestStart = w.Length;
			longest = 1;
		}
		for (int i = 0; i < longestStart; i++) {
			if (i > 0) {
				b.Append(':');
			}
			b.Append(Integer.ToHexString(w[i]));
		}
		if (longestStart < w.Length) {
			b.Append(':');
			if (longestStart + longest >= w.Length) {
				b.Append(':');
			}
			else {
				for (int i = longestStart + longest; i < w.Length; i++) {
					b.Append(':').Append(Integer.ToHexString(w[i]));
				}
			}
		}
		return b.Append('/').Append(networkZoneBits).ToString();
	}

	internal sealed class Builder {
		internal Builder() {
			throw new System.InvalidOperationException();
		}

		internal static InetAddressRange Build(string cidr) {
			System.ArgumentException ex = null;
			if (!cidr.IsEmpty()) {
				try {
					if ("/0".Equals(cidr)) {
						return new InetAddressRange(new byte[4], 0);
					}
					Matcher m = Ip4Cidr.Matcher(Strings.Chars(cidr));
					if (m.Matches()) {
						return FromIp4(m);
					}
					m = Ip6Cidr.Matcher(Strings.Chars(cidr));
					if (m.Matches() && cidr[0] != '/') {
						return FromIp6(m);
					}
				}
				catch (System.ArgumentException e) {
					ex = e;
				}
			}
			throw new System.ArgumentException(cidr + " is not a CIDR", ex);
		}

		internal static InetAddressRange FromIp4(Matcher m) {
			byte[] @base = new byte[4];
			for (int i = 0; i < 4; i++) {
				string s = m.Group(i + 1);
				if (s != null && !s.IsEmpty()) {
					@base[i] = ByteRange(Integer.ParseInt(s));
				}
			}
			int bits = Integer.ParseInt(m.Group(5));
			return new InetAddressRange(@base, bits);
		}

		internal static InetAddressRange FromIp6(Matcher m) {
			string prefix = m.Group(1);
			string suffix = m.Group(2);
			string[] pre = prefix == null ? new string[0] : prefix.SplitRegex(":");
			string[] post = suffix == null ? new string[0] : suffix.SplitRegex(":");
			if (pre.Length + post.Length > 8) {
				throw new System.ArgumentException("Too many components");
			}
			byte[] @base = new byte[16];
			for (int i = 0; i < pre.Length; i++) {
				int w = WordRange(Integer.ParseInt(pre[i], 16));
				@base[2 * i] = (byte)(w >>> 8);
				@base[2 * i + 1] = (byte)w;
			}
			for (int i = post.Length - 1, j = @base.Length / 2 - 1; i >= 0; i--, j--) {
				int w = WordRange(Integer.ParseInt(post[i], 16));
				@base[2 * j] = (byte)(w >>> 8);
				@base[2 * j + 1] = (byte)w;
			}
			int bits = Integer.ParseInt(m.Group(3));
			return new InetAddressRange(@base, bits);
		}

		internal static byte ByteRange(int x) {
			RangeCheck(x, 0, 255);
			return (byte)x;
		}

		internal static int WordRange(int x) {
			RangeCheck(x, 0, 1 << 16 - 1);
			return x;
		}

		internal static void RangeCheck(int x, int min, int max) {
			if (x < min || x > max) {
				throw new System.ArgumentException(x + " not in range [" + min + ',' + max + ']');
			}
		}

		internal static void ComputeMask(byte[] mask, int bits) {
			RangeCheck(bits, 0, mask.Length * 8);
			for (int i = 0; i < bits; i++) {
				int j = i / 8;
				int b = 1 << 7 - (i % 8);
				mask[j] = unchecked((byte)(mask[j] | (b)));
			}
		}

		internal static byte[] And(byte[] a, byte[] b) {
			if (a.Length != b.Length) {
				throw new System.ArgumentException();
			}
			byte[] r = ((byte[])a.Clone());
			for (int i = 0; i < a.Length; i++) {
				r[i] &= b[i];
			}
			return r;
		}

		internal static byte[] InvertedOr(byte[] a, byte[] b) {
			if (a.Length != b.Length) {
				throw new System.ArgumentException();
			}
			byte[] r = ((byte[])a.Clone());
			for (int i = 0; i < a.Length; i++) {
				r[i] = unchecked((byte)(r[i] | (~(sbyte)b[i])));
			}
			return r;
		}
	}
}
