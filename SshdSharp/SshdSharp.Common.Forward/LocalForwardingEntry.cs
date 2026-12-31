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
namespace SshdSharp.Common.Forward;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public class LocalForwardingEntry {
	private readonly SshdSocketAddress local;

	private readonly SshdSocketAddress bound;

	private readonly SshdSocketAddress combined;

	public LocalForwardingEntry(SshdSocketAddress local, InetSocketAddress bound) : this(local, new SshdSocketAddress(bound)) {
	}

	public LocalForwardingEntry(SshdSocketAddress local, SshdSocketAddress bound) {
		this.local = Objects.RequireNonNull<SshdSocketAddress>(local, "No local address provided");
		this.bound = Objects.RequireNonNull<SshdSocketAddress>(bound, "No bound address provided");
		this.combined = ResolveCombinedBoundAddress(local, bound);
	}

	/// <summary>The original requested local address for binding</summary>
	/// <value>The original requested local address for binding</value>
	public virtual SshdSocketAddress LocalAddress => local;

	/// <summary>The actual bound address</summary>
	/// <value>The actual bound address</value>
	public virtual SshdSocketAddress BoundAddress => bound;

	/// <summary>A combined address using the following logic:</summary>
	/// <value>Combined result</value>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If original requested local binding has a specific port and non-wildcard address then use the local binding
	/// as-is</description></item>
	///
	/// <item><description>If original requested local binding has a specific address but no specific port, then combine its address
	/// with the actual auto-allocated port at binding.</description></item>
	///
	/// <item><description>If original requested local binding has neither a specific address nor a specific port then use the effective
	/// bound address.</description></item>
	/// <list type="bullet"></list></list>
	/// </remarks>
	public virtual SshdSocketAddress CombinedBoundAddress => combined;

	public override bool Equals(object o) {
		if (o == null) {
			return false;
		}
		if ((object)o == (object)this) {
			return true;
		}
		if (this.GetType() != o.GetType()) {
			return false;
		}
		LocalForwardingEntry other = (LocalForwardingEntry)o;
		return Objects.Equals(CombinedBoundAddress, other.CombinedBoundAddress);
	}

	public override int GetHashCode() {
		return Objects.HashCode(CombinedBoundAddress);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[local=" + LocalAddress + ", bound=" + BoundAddress + ", combined=" + CombinedBoundAddress + "]";
	}

	public static SshdSocketAddress ResolveCombinedBoundAddress(SshdSocketAddress local, SshdSocketAddress bound) {
		int localPort = local.Port;
		int boundPort = bound.Port;
		if ((localPort > 0) && (localPort != boundPort)) {
			throw new System.ArgumentException("Mismatched ports for local (" + local + ") vs. bound (" + bound + ") entry");
		}
		if (Objects.Equals(local, bound)) {
			return local;
		}
		string localName = local.HostName;
		bool wildcardLocal = SshdSocketAddress.IsWildcardAddress(localName);
		if (wildcardLocal) {
			return bound;
		}
		if (localPort > 0) {
			return local;
			// have a specific local address
		}
		// Missing the port from local address
		return new SshdSocketAddress(localName, boundPort);
	}

	public static LocalForwardingEntry FindMatchingEntry<T0_>(string host, int port, Collection<T0_> entries) where T0_ : LocalForwardingEntry {
		return FindMatchingEntry(host, SshdSocketAddress.IsWildcardAddress(host), port, entries);
	}

	/// <param name="host">
	/// The host - ignored if <c>null</c>/empty and not wildcard address match - i.e., no match
	///                         reported
	/// </param>
	/// <param name="anyLocalAddress">
	/// Is host the wildcard address - in which case, we try an exact match first for the host,
	///                         and if that fails then only the port is matched
	/// </param>
	/// <param name="port">The port - ignored if non-positive - i.e., no match reported</param>
	/// <param name="entries">
	/// The <c>Collection</c> of <see cref="LocalForwardingEntry"/> to check - ignored if
	///                         <c>null</c>/empty - i.e., no match reported
	/// </param>
	/// <returns>
	/// The first entry whose local or bound address matches the host name - case
	///                         insensitive and has a matching bound port - <c>null</c> if no match found
	/// </returns>
	public static LocalForwardingEntry FindMatchingEntry<T0_>(string host, bool anyLocalAddress, int port, Collection<T0_> entries) where T0_ : LocalForwardingEntry {
		if ((port <= 0) || (GenericUtils.IsEmpty(entries))) {
			return null;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(host)) && (!anyLocalAddress)) {
			return null;
		}
		LocalForwardingEntry candidate = null;
		foreach (LocalForwardingEntry e in entries) {
			SshdSocketAddress bound = e.BoundAddress;
			/*
			 * Note we don't check the local port since it could be zero.
			 * If it isn't then it must be equal to the bound port (enforced in constructor)
			 */
			if (port != bound.Port) {
				continue;
			}
			/*
			 * We first try an exact match - if not found, declare this
			 * a candidate and return it if host is any local address
			 */
			string boundName = bound.HostName;
			if (SshdSocketAddress.IsEquivalentHostName(host, boundName, false)) {
				return e;
			}
			SshdSocketAddress local = e.LocalAddress;
			string localName = local.HostName;
			if (SshdSocketAddress.IsEquivalentHostName(host, localName, false)) {
				return e;
			}
			if (SshdSocketAddress.IsLoopbackAlias(host, boundName) || SshdSocketAddress.IsLoopbackAlias(host, localName)) {
				return e;
			}
			if (anyLocalAddress) {
				if (candidate != null) {
					throw new System.InvalidOperationException("Multiple candidate matches for " + host + "@" + port + ": " + candidate + ", " + e);
				}
				candidate = e;
			}
		}
		if (anyLocalAddress) {
			return candidate;
		}
		return null;
		// no match found
	}
}
