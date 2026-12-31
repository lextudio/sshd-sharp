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
namespace SshdSharp.Common.Util.Net;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// A simple socket address holding the host name and port number. The reason it does not extend
/// <c>InetSocketAddress</c> is twofold:
/// </summary>
/// <remarks>
/// <list type="number">
/// <item><description>
/// <para>
/// The <c>InetSocketAddress</c> performs a DNS resolution on the provided host name - which we don't want do use until
/// we want to create a connection using this address (thus the <see cref="SshdSocketAddress.ToInetSocketAddress"/> call which executes this
/// query
/// </para>
/// </description></item>
///
/// <item><description>
/// <para>
/// If empty host name is provided we replace it with the any address of 0.0.0.0
/// </para>
/// </description></item>
/// </list>
/// </remarks>
public class SshdSocketAddress : SocketAddress {
	public const string LOCALHOST_NAME = "localhost";

	public const string LOCALHOST_IPV4 = "127.0.0.1";

	public const string IPV4_ANYADDR = "0.0.0.0";

	public static readonly Set<string> WELL_KNOWN_IPV4_ADDRESSES = Collections.UnmodifiableSet<string>(new LinkedHashSet<string>(Arrays.AsList<string>(LOCALHOST_IPV4, IPV4_ANYADDR)));

	// 10.0.0.0 - 10.255.255.255
	public const string PRIVATE_CLASS_A_PREFIX = "10.";

	// 172.16.0.0 - 172.31.255.255
	public const string PRIVATE_CLASS_B_PREFIX = "172.";

	// 192.168.0.0 - 192.168.255.255
	public const string PRIVATE_CLASS_C_PREFIX = "192.168.";

	// 100.64.0.0 - 100.127.255.255
	public const string CARRIER_GRADE_NAT_PREFIX = "100.";

	// The IPv4 broadcast address
	public const string BROADCAST_ADDRESS = "255.255.255.255";

	/// <summary>Max. number of hex groups (separated by &quot;:&quot;) in an IPV6 address</summary>
	public const int IPV6_MAX_HEX_GROUPS = 8;

	/// <summary>Max. hex digits in each IPv6 group</summary>
	public const int IPV6_MAX_HEX_DIGITS_PER_GROUP = 4;

	public const string IPV6_LONG_ANY_ADDRESS = "0:0:0:0:0:0:0:0";

	public const string IPV6_SHORT_ANY_ADDRESS = "::";

	public const string IPV6_LONG_LOCALHOST = "0:0:0:0:0:0:0:1";

	public const string IPV6_SHORT_LOCALHOST = "::1";

	public static readonly Set<string> WELL_KNOWN_IPV6_ADDRESSES = Collections.UnmodifiableSet<string>(new LinkedHashSet<string>(Arrays.AsList<string>(IPV6_LONG_LOCALHOST, IPV6_SHORT_LOCALHOST, IPV6_LONG_ANY_ADDRESS, IPV6_SHORT_ANY_ADDRESS)));

	/// <summary>A dummy placeholder that can be used instead of <c>null</c>s</summary>
	public static readonly SshdSocketAddress LOCALHOST_ADDRESS = new SshdSocketAddress(LOCALHOST_IPV4, 0);

	/// <summary>
	/// Compares <c>InetAddress</c>-es according to their <c>InetAddress.getHostAddress()</c> value case
	/// insensitive
	/// </summary>
	/// <seealso cref="SshdSocketAddress.ToAddressString"/>
	public static readonly Comparator<InetAddress> BY_HOST_ADDRESS = new ComparatorLambda<InetAddress>((a1, a2) => {
		string n1 = GenericUtils.TrimToEmpty(ToAddressString(a1));
		string n2 = GenericUtils.TrimToEmpty(ToAddressString(a2));
		return Strings.CASE_INSENSITIVE_ORDER.Compare(n1, n2);
	});

	/// <summary>
	/// Compares <c>SocketAddress</c>-es according to their host case insensitive and if equals, then according
	/// to their port value (if any)
	/// </summary>
	/// <seealso cref="SshdSocketAddress.ToAddressString"/>
	/// <seealso cref="SshdSocketAddress.ToAddressPort"/>
	public static readonly Comparator<SocketAddress> BY_HOST_AND_PORT = new ComparatorLambda<SocketAddress>((a1, a2) => {
		string n1 = GenericUtils.TrimToEmpty(ToAddressString(a1));
		string n2 = GenericUtils.TrimToEmpty(ToAddressString(a2));
		int nRes = Strings.CASE_INSENSITIVE_ORDER.Compare(n1, n2);
		if (nRes != 0) {
			return nRes;
		}
		int p1 = ToAddressPort(a1);
		int p2 = ToAddressPort(a2);
		nRes = Integer.Compare(p1, p2);
		if (nRes != 0) {
			return nRes;
		}
		return 0;
	});

	private readonly string hostName;

	private readonly int port;

	public SshdSocketAddress(int port) : this(IPV4_ANYADDR, port) {
	}

	public SshdSocketAddress(InetSocketAddress addr) {
		Objects.RequireNonNull<InetSocketAddress>(addr, "No address provided");
		string host = addr.GetHostString();
		hostName = GenericUtils.IsEmpty(Strings.Chars(host)) ? IPV4_ANYADDR : host;
		port = addr.GetPort();
		ValidateUtils.CheckTrue(port >= 0, "Port must be >= 0: %d", port);
	}

	public SshdSocketAddress(string hostName, int port) {
		Objects.RequireNonNull<string>(hostName, "Host name may not be null");
		this.hostName = GenericUtils.IsEmpty(Strings.Chars(hostName)) ? IPV4_ANYADDR : hostName;
		ValidateUtils.CheckTrue(port >= 0, "Port must be >= 0: %d", port);
		this.port = port;
	}

	public virtual string HostName => hostName;

	public virtual int Port => port;

	public virtual InetSocketAddress ToInetSocketAddress() {
		return new InetSocketAddress(HostName, Port);
	}

	public override string ToString() {
		return HostName + ":" + Port;
	}

	protected internal virtual bool IsEquivalent(SshdSocketAddress that) {
		if (that == null) {
			return false;
		}
		else if (that == this) {
			return true;
		}
		else {
			return (this.Port == that.Port) && IsEquivalentHostName(this.HostName, that.HostName, false);
		}
	}

	public override bool Equals(object o) {
		if (o == null) {
			return false;
		}
		if (this.GetType() != o.GetType()) {
			return false;
		}
		return IsEquivalent((SshdSocketAddress)o);
	}

	public override int GetHashCode() {
		return GenericUtils.HashCode(HostName, Boolean.FALSE) + 31 * Integer.HashCode(Port);
	}

	/// <summary>
	/// Returns the first external network address assigned to this machine or null if one is not found.
	/// </summary>
	/// <returns>
	/// Inet4Address associated with an external interface DevNote: We actually return InetAddress here, as
	///         Inet4Addresses are final and cannot be mocked.
	/// </returns>
	public static InetAddress GetFirstExternalNetwork4Address() {
		List<InetAddress> addresses = GetExternalNetwork4Addresses();
		return (GenericUtils.Size(addresses) > 0) ? addresses.Get(0) : null;
	}

	/// <returns>
	/// a <c>List</c> of local network addresses which are not multicast or localhost sorted according to
	///         <see cref="SshdSocketAddress.BY_HOST_ADDRESS"/>
	/// </returns>
	public static List<InetAddress> GetExternalNetwork4Addresses() {
		List<InetAddress> addresses = new ArrayList<InetAddress>();
		try {
			for (Enumeration<NetworkInterface> nets = NetworkInterface.GetNetworkInterfaces(); (nets != null) && nets.HasMoreElements(); ) {
				NetworkInterface netint = nets.NextElement();
				/*
				 * TODO - uncomment when 1.5 compatibility no longer required if (!netint.isUp()) { continue; // ignore
				 * non-running interfaces }
				 */
				for (Enumeration<InetAddress> inetAddresses = netint.GetInetAddresses(); (inetAddresses != null) && inetAddresses.HasMoreElements(); ) {
					InetAddress inetAddress = inetAddresses.NextElement();
					if (IsValidHostAddress(inetAddress)) {
						addresses.Add(inetAddress);
					}
				}
			}
		}
		catch (SocketException e) {
			// swallow
		}
		if (GenericUtils.Size(addresses) > 1) {
			Collections.Sort<InetAddress>(addresses, BY_HOST_ADDRESS);
		}
		return addresses;
	}

	/// <param name="addr">The <c>InetAddress</c> to be verified</param>
	/// <returns>
	/// <para>
	///              <c>true</c> if the address is:
	///              </para>
	///
	///              <list type="bullet">
	///              <item><description>Not <c>null</c></description></item>
	///              <item><description>An <c>Inet4Address</c></description></item>
	///              <item><description>Not link local</description></item>
	///              <item><description>Not a multicast</description></item>
	///              <item><description>Not a loopback</description></item>
	///              </list>
	/// </returns>
	public static bool IsValidHostAddress(InetAddress addr) {
		if (addr == null) {
			return false;
		}
		if (addr.IsLinkLocalAddress()) {
			return false;
		}
		if (addr.IsMulticastAddress()) {
			return false;
		}
		if (!(addr is Inet4Address)) {
			return false;
			// TODO add support for IPv6 - see SSHD-746
		}
		return !IsLoopback(addr);
	}

	/// <param name="addr">The <c>InetAddress</c> to be considered</param>
	/// <returns>
	/// <c>true</c> if the address is a loopback one. Note: if
	///              <c>InetAddress.isLoopbackAddress()</c> returns <c>false</c> the address string is
	///              checked
	/// </returns>
	/// <seealso cref="SshdSocketAddress.ToAddressString"/>
	/// <seealso cref="SshdSocketAddress.IsLoopback"/>
	public static bool IsLoopback(InetAddress addr) {
		if (addr == null) {
			return false;
		}
		if (addr.IsLoopbackAddress()) {
			return true;
		}
		string ip = ToAddressString(addr);
		return IsLoopback(ip);
	}

	/// <param name="ip">IP value to be tested</param>
	/// <returns><c>true</c> if the IP is &quot;localhost&quot; or &quot;127.x.x.x&quot;.</returns>
	public static bool IsLoopback(string ip) {
		if (GenericUtils.IsEmpty(Strings.Chars(ip))) {
			return false;
		}
		if (LOCALHOST_NAME.Equals(ip)) {
			return true;
		}
		return IsIPv4LoopbackAddress(ip) || IsIPv6LoopbackAddress(ip);
	}

	public static bool IsIPv4LoopbackAddress(string ip) {
		if (GenericUtils.IsEmpty(Strings.Chars(ip))) {
			return false;
		}
		if (LOCALHOST_IPV4.Equals(ip)) {
			return true;
			// most used
		}
		string[] values = GenericUtils.Split(ip, '.');
		if (GenericUtils.Length<string>(values) != 4) {
			return false;
		}
		for (int index = 0; index < values.Length; index++) {
			string val = values[index];
			if (!IsValidIPv4AddressComponent(Strings.Chars(val))) {
				return false;
			}
			if (index == 0) {
				int number = Integer.ParseInt(val);
				if (number != 127) {
					return false;
				}
			}
		}
		return true;
	}

	public static bool IsIPv6LoopbackAddress(string ip) {
		// TODO add more patterns - e.g., https://tools.ietf.org/id/draft-smith-v6ops-larger-ipv6-loopback-prefix-04.html
		return IPV6_LONG_LOCALHOST.Equals(ip) || IPV6_SHORT_LOCALHOST.Equals(ip);
	}

	public static bool IsEquivalentHostName(string h1, string h2, bool allowWildcard) {
		if (GenericUtils.SafeCompare(h1, h2, false) == 0) {
			return true;
		}
		if (allowWildcard) {
			return IsWildcardAddress(h1) || IsWildcardAddress(h2);
		}
		return false;
	}

	public static bool IsLoopbackAlias(string h1, string h2) {
		return (LOCALHOST_NAME.Equals(h1) && IsLoopback(h2)) || (LOCALHOST_NAME.Equals(h2) && IsLoopback(h1));
	}

	public static bool IsWildcardAddress(string addr) {
		return IPV4_ANYADDR.EqualsIgnoreCase(addr) || IPV6_LONG_ANY_ADDRESS.EqualsIgnoreCase(addr) || IPV6_SHORT_ANY_ADDRESS.EqualsIgnoreCase(addr);
	}

	public static SshdSocketAddress ToSshdSocketAddress(SocketAddress addr) {
		if (addr == null) {
			return null;
		}
		else if (addr is SshdSocketAddress) {
			return (SshdSocketAddress)addr;
		}
		else if (addr is InetSocketAddress) {
			InetSocketAddress isockAddress = (InetSocketAddress)addr;
			return new SshdSocketAddress(isockAddress.GetHostString(), isockAddress.GetPort());
		}
		else {
			throw new System.NotSupportedException("Cannot convert " + addr.GetType().GetSimpleName() + "=" + addr + " to " + (typeof(SshdSocketAddress)).GetSimpleName());
		}
	}

	public static string ToAddressString(SocketAddress addr) {
		if (addr == null) {
			return null;
		}
		else if (addr is InetSocketAddress) {
			return ((InetSocketAddress)addr).GetHostString();
		}
		else if (addr is SshdSocketAddress) {
			return ((SshdSocketAddress)addr).HostName;
		}
		else {
			return addr.ToString();
		}
	}

	/// <summary>Attempts to resolve the port value</summary>
	/// <param name="addr">The <c>SocketAddress</c> to examine</param>
	/// <returns>The associated port value - negative if failed to resolve</returns>
	public static int ToAddressPort(SocketAddress addr) {
		if (addr is InetSocketAddress) {
			return ((InetSocketAddress)addr).GetPort();
		}
		else if (addr is SshdSocketAddress) {
			return ((SshdSocketAddress)addr).Port;
		}
		else {
			return -1;
		}
	}

	/// <summary>Converts a <c>SocketAddress</c> into an <c>InetSocketAddress</c> if possible:</summary>
	/// <param name="remoteAddress">The <c>SocketAddress</c> - ignored if <c>null</c></param>
	/// <returns>The <c>InetSocketAddress</c> instance</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If already an <c>InetSocketAddress</c> then cast it as such</description></item>
	/// <item><description>If an <c>SshdSocketAddress</c> then invoke <see cref="SshdSocketAddress.ToInetSocketAddress"/></description></item>
	/// <item><description>Otherwise, throw an exception</description></item>
	/// </list><para>Throws <c>ClassCastException</c> if argument is not already an <c>InetSocketAddress</c> or a <c>SshdSocketAddress</c></para>
	/// </remarks>
	public static InetSocketAddress ToInetSocketAddress(SocketAddress remoteAddress) {
		if (remoteAddress == null) {
			return null;
		}
		else if (remoteAddress is InetSocketAddress) {
			return (InetSocketAddress)remoteAddress;
		}
		else if (remoteAddress is SshdSocketAddress) {
			return ((SshdSocketAddress)remoteAddress).ToInetSocketAddress();
		}
		else {
			throw new System.InvalidCastException("Unknown remote address type: " + remoteAddress);
		}
	}

	public static string ToAddressString(InetAddress addr) {
		string ip = (addr == null) ? null : addr.ToString();
		if (GenericUtils.IsEmpty(Strings.Chars(ip))) {
			return null;
		}
		else {
			return ip.ReplaceAll(".*/", "");
		}
	}

	public static bool IsIPv4Address(string addr) {
		addr = GenericUtils.TrimToEmpty(addr);
		if (GenericUtils.IsEmpty(Strings.Chars(addr))) {
			return false;
		}
		if (WELL_KNOWN_IPV4_ADDRESSES.Contains(addr)) {
			return true;
		}
		string[] comps = GenericUtils.Split(addr, '.');
		if (GenericUtils.Length<string>(comps) != 4) {
			return false;
		}
		foreach (string c in comps) {
			if (!IsValidIPv4AddressComponent(Strings.Chars(c))) {
				return false;
			}
		}
		return true;
	}

	/// <summary>Checks if the address is one of the allocated private blocks</summary>
	/// <param name="addr">The address string</param>
	/// <returns>
	/// <c>true</c> if this is one of the allocated private blocks. Note: it assumes that the
	///              address string is indeed an IPv4 address
	/// </returns>
	/// <seealso cref="SshdSocketAddress.IsIPv4Address"/>
	/// <seealso cref="SshdSocketAddress.PRIVATE_CLASS_A_PREFIX"/>
	/// <seealso cref="SshdSocketAddress.PRIVATE_CLASS_B_PREFIX"/>
	/// <seealso cref="SshdSocketAddress.PRIVATE_CLASS_C_PREFIX"/>
	public static bool IsPrivateIPv4Address(string addr) {
		if (GenericUtils.IsEmpty(Strings.Chars(addr))) {
			return false;
		}
		if (addr.StartsWithOrdinal(PRIVATE_CLASS_A_PREFIX) || addr.StartsWithOrdinal(PRIVATE_CLASS_C_PREFIX)) {
			return true;
		}
		// for 172.x.x.x we need further checks
		if (!addr.StartsWithOrdinal(PRIVATE_CLASS_B_PREFIX)) {
			return false;
		}
		int nextCompPos = addr.IndexOfOrdinal('.', PRIVATE_CLASS_B_PREFIX.Length);
		if (nextCompPos <= PRIVATE_CLASS_B_PREFIX.Length) {
			return false;
		}
		string value = addr.SubstringTo(PRIVATE_CLASS_B_PREFIX.Length, nextCompPos);
		if (!IsValidIPv4AddressComponent(Strings.Chars(value))) {
			return false;
		}
		int v = Integer.ParseInt(value);
		return (v >= 16) && (v <= 31);
	}

	/// <param name="addr">The address to be checked</param>
	/// <returns><c>true</c> if the address is in the 100.64.0.0/10 range</returns>
	public static bool IsCarrierGradeNatIPv4Address(string addr) {
		if (GenericUtils.IsEmpty(Strings.Chars(addr))) {
			return false;
		}
		if (!addr.StartsWithOrdinal(CARRIER_GRADE_NAT_PREFIX)) {
			return false;
		}
		int nextCompPos = addr.IndexOfOrdinal('.', CARRIER_GRADE_NAT_PREFIX.Length);
		if (nextCompPos <= CARRIER_GRADE_NAT_PREFIX.Length) {
			return false;
		}
		string value = addr.SubstringTo(CARRIER_GRADE_NAT_PREFIX.Length, nextCompPos);
		if (!IsValidIPv4AddressComponent(Strings.Chars(value))) {
			return false;
		}
		int v = Integer.ParseInt(value);
		return (v >= 64) && (v <= 127);
	}

	/// <summary>Checks if the provided argument is a valid IPv4 address component:</summary>
	/// <param name="c">The <c>CharSequence</c> to be validate</param>
	/// <returns><c>true</c> if valid IPv4 address component</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>Not <c>null</c>/empty</description></item>
	/// <item><description>Has at most 3 digits</description></item>
	/// <item><description>Its value is &amp;le; 255</description></item>
	/// </list>
	/// </remarks>
	public static bool IsValidIPv4AddressComponent(CharSequence c) {
		if (GenericUtils.IsEmpty(c) || (c.Length() > 3)) {
			return false;
		}
		char ch = c.CharAt(0);
		if ((ch < '0') || (ch > '9')) {
			return false;
		}
		if (!NumberUtils.IsIntegerNumber(c)) {
			return false;
		}
		int v = Integer.ParseInt(c.ToString());
		return (v >= 0) && (v <= 255);
	}

	// Based on org.apache.commons.validator.routines.InetAddressValidator#isValidInet6Address
	public static bool IsIPv6Address(string address) {
		address = GenericUtils.TrimToEmpty(address);
		if (GenericUtils.IsEmpty(Strings.Chars(address))) {
			return false;
		}
		if (WELL_KNOWN_IPV6_ADDRESSES.Contains(address)) {
			return true;
		}
		bool containsCompressedZeroes = address.Contains("::");
		if (containsCompressedZeroes && (address.IndexOfOrdinal("::") != address.LastIndexOfOrdinal("::"))) {
			return false;
		}
		if (((address.IndexOfOrdinal(':') == 0) && (!address.StartsWithOrdinal("::"))) || (address.EndsWithOrdinal(":") && (!address.EndsWithOrdinal("::")))) {
			return false;
		}
		string[] splitOctets = GenericUtils.Split(address, ':');
		List<string> octetList = new ArrayList<string>(Arrays.AsList<string>(splitOctets));
		if (containsCompressedZeroes) {
			if (address.EndsWithOrdinal("::")) {
				// String.split() drops ending empty segments
				octetList.Add("");
			}
			else if (address.StartsWithOrdinal("::") && (!octetList.IsEmpty())) {
				octetList.Remove(0);
			}
		}
		int numOctests = octetList.Size();
		if (numOctests > IPV6_MAX_HEX_GROUPS) {
			return false;
		}
		int validOctets = 0;
		int emptyOctets = 0;
		// consecutive empty chunks
		for (int index = 0; index < numOctests; index++) {
			string octet = octetList.Get(index);
			int pos = octet.IndexOfOrdinal('%');
			// is it a zone index
			if (pos >= 0) {
				// zone index must come last
				if (index != (numOctests - 1)) {
					return false;
				}
				octet = (pos > 0) ? octet.SubstringTo(0, pos) : "";
			}
			int octetLength = octet.Length;
			if (octetLength == 0) {
				emptyOctets++;
				if (emptyOctets > 1) {
					return false;
				}
				validOctets++;
				continue;
			}
			emptyOctets = 0;
			// Is last chunk an IPv4 address?
			if ((index == (numOctests - 1)) && (octet.IndexOfOrdinal('.') > 0)) {
				if (!IsIPv4Address(octet)) {
					return false;
				}
				validOctets += 2;
				continue;
			}
			if (octetLength > IPV6_MAX_HEX_DIGITS_PER_GROUP) {
				return false;
			}
			int octetInt = 0;
			try {
				octetInt = Integer.ParseInt(octet, 16);
			}
			catch (NumberFormatException e) {
				return false;
			}
			if ((octetInt < 0) || (octetInt > 0x000ffff)) {
				return false;
			}
			validOctets++;
		}
		if ((validOctets > IPV6_MAX_HEX_GROUPS) || ((validOctets < IPV6_MAX_HEX_GROUPS) && (!containsCompressedZeroes))) {
			return false;
		}
		return true;
	}

	public static V FindByOptionalWildcardAddress<V>(Map<SshdSocketAddress, V> map, SshdSocketAddress address) {
		Map.Entry<SshdSocketAddress, V> entry = FindMatchingOptionalWildcardEntry<V>(map, address);
		return (entry == null) ? default : entry.GetValue();
	}

	public static V RemoveByOptionalWildcardAddress<V>(Map<SshdSocketAddress, V> map, SshdSocketAddress address) {
		Map.Entry<SshdSocketAddress, V> entry = FindMatchingOptionalWildcardEntry<V>(map, address);
		return (entry == null) ? default : map.Remove(entry.GetKey());
	}

	public static Map.Entry<SshdSocketAddress, V> FindMatchingOptionalWildcardEntry<V>(Map<SshdSocketAddress, V> map, SshdSocketAddress address) {
		if (MapEntryUtils.IsEmpty(map) || (address == null)) {
			return null;
		}
		string hostName = address.HostName;
		Map.Entry<SshdSocketAddress, V> candidate = null;
		foreach (var e in map.EntrySet()) {
			SshdSocketAddress a = e.GetKey();
			if (a.Port != address.Port) {
				continue;
			}
			string candidateName = a.HostName;
			if (hostName.EqualsIgnoreCase(candidateName)) {
				return e;
				// If found exact match then use it
			}
			if (IsEquivalentHostName(hostName, candidateName, true)) {
				if (candidate != null) {
					throw new System.InvalidOperationException("Multiple candidate matches for " + address + ": " + candidate + ", " + e);
				}
				candidate = e;
			}
		}
		return candidate;
	}
}
