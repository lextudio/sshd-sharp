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
namespace SshdSharp.Server.Forward;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using Session = SshdSharp.Common.Session.Session;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public interface TcpForwardingFilter {
	internal sealed class TcpForwardingFilter_1 : TcpForwardingFilter {
		internal TcpForwardingFilter_1() {
		}

		public bool CanListen(SshdSocketAddress address, Session session) {
			return true;
		}

		public bool CanConnect(TcpForwardingFilter.Type type, SshdSocketAddress address, Session session) {
			return true;
		}

		public override string ToString() {
			return (typeof(TcpForwardingFilter)).GetSimpleName() + "[DEFAULT]";
		}
	}

	// According to http://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5
	[Sharpen.JavaName("DEFAULT")] public static readonly TcpForwardingFilter Default = new TcpForwardingFilter_1();

	/// <summary>Determine if the session may listen for inbound connections.</summary>
	/// <param name="address">
	/// address the client has requested this server listen for inbound connections on, and relay them
	///                 through the client.
	/// </param>
	/// <param name="session">The <see cref="Session"/> requesting permission to listen for connections.</param>
	/// <returns>true if the socket is permitted; false if it must be denied.</returns>
	/// <remarks>
	/// This server process will open a new listen socket on the address given by the client (usually 127.0.0.1 but may
	/// be any address). Any inbound connections to this socket will be tunneled over the session to the client, which
	/// the client will then forward the connection to another host on the client's side of the network.
	/// </remarks>
	bool CanListen(SshdSocketAddress address, Session session);

	/// <summary>
	/// The type of requested connection forwarding. The type's <see cref="TcpForwardingFilter.Type.Name"/> method returns the SSH request type
	/// </summary>
	public class Type : Sharpen.Enum, NamedResource {
		public static readonly Type Direct = (Type)new Type("direct-tcpip").Init("Direct", 0);

		public static readonly Type Forwarded = (Type)new Type("forwarded-tcpip").Init("Forwarded", 1);

		private static readonly Type[] values_ = { Direct, Forwarded };

		public static Type[] Values() {
			return (Type[])values_.Clone();
		}

		public static Type ValueOf(string name) {
			return (Type)Sharpen.Enum.ValueOf(typeof(Type), name);
		}

		public static readonly Set<TcpForwardingFilter.Type> VALUES = Collections.UnmodifiableSet<TcpForwardingFilter.Type>(EnumSet.AllOf<TcpForwardingFilter.Type>(typeof(TcpForwardingFilter.Type)));

		internal readonly string name;

		internal Type(string name) {
			this.name = name;
		}

		public string Name => name;

		/// <param name="name">Either the enum name or the request - ignored if <c>null</c>/empty</param>
		/// <returns>
		/// The matching <see cref="TcpForwardingFilter.Type"/> value - case insensitive, or <c>null</c> if no match found
		/// </returns>
		/// <seealso cref="TcpForwardingFilter.Type.FromName"/>
		/// <seealso cref="TcpForwardingFilter.Type.FromEnumName"/>
		public static TcpForwardingFilter.Type FromString(string name) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return null;
			}
			TcpForwardingFilter.Type t = FromName(name);
			if (t == null) {
				t = FromEnumName(name);
			}
			return t;
		}

		/// <param name="name">The request name - ignored if <c>null</c>/empty</param>
		/// <returns>
		/// The matching <see cref="TcpForwardingFilter.Type"/> value - case insensitive, or <c>null</c> if no match found
		/// </returns>
		public static TcpForwardingFilter.Type FromName(string name) {
			return NamedResource.FindByName<TcpForwardingFilter.Type>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
		}

		/// <param name="name">The enum value name - ignored if <c>null</c>/empty</param>
		/// <returns>
		/// The matching <see cref="TcpForwardingFilter.Type"/> value - case insensitive, or <c>null</c> if no match found
		/// </returns>
		public static TcpForwardingFilter.Type FromEnumName(string name) {
			if (GenericUtils.IsEmpty(Strings.Chars(name))) {
				return null;
			}
			foreach (TcpForwardingFilter.Type t in VALUES) {
				if (name.EqualsIgnoreCase(((Sharpen.Enum)t).Name())) {
					return t;
				}
			}
			return null;
		}
	}

	/// <summary>Determine if the session may create an outbound connection.</summary>
	/// <param name="type">The <see cref="TcpForwardingFilter.Type"/> of requested connection forwarding</param>
	/// <param name="address">
	/// address the client has requested this server listen for inbound connections on, and relay them
	///                 through the client.
	/// </param>
	/// <param name="session">session requesting permission to listen for connections.</param>
	/// <returns>true if the socket is permitted; false if it must be denied.</returns>
	/// <remarks>
	/// This server process will connect to another server listening on the address specified by the client. Usually this
	/// is to another port on the same host (127.0.0.1) but may be to any other system this server can reach on the
	/// server's side of the network.
	/// </remarks>
	bool CanConnect(TcpForwardingFilter.Type type, SshdSocketAddress address, Session session);
}
