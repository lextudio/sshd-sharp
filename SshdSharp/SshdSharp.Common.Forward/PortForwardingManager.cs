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
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

[Sharpen.JavaName("PortForwardingManager")]
public interface IPortForwardingManager : IPortForwardingInformationProvider {
	/// <summary>Start forwarding the given local port on the client to the given address on the server.</summary>
	/// <param name="localPort">The local port - if zero then one will be allocated</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The bound <see cref="SshdSocketAddress"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested binding</exception>
	SshdSocketAddress StartLocalPortForwarding(int localPort, SshdSocketAddress remote) {
		return StartLocalPortForwarding(new SshdSocketAddress(localPort), remote);
	}

	/// <summary>Start forwarding the given local address on the client to the given address on the server.</summary>
	/// <param name="local">The local address</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The bound <see cref="SshdSocketAddress"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested binding</exception>
	SshdSocketAddress StartLocalPortForwarding(SshdSocketAddress local, SshdSocketAddress remote);

	/// <summary>Stop forwarding the given local address.</summary>
	/// <param name="local">The local address</param>
	/// <exception cref="System.IO.IOException">If failed to cancel the requested binding</exception>
	void StopLocalPortForwarding(SshdSocketAddress local);

	/// <summary>
	/// <para>
	/// Start forwarding tcpip from the given address on the server to the given address on the client.
	/// </para>
	/// The remote host name is the address to bind to on the server:
	/// </summary>
	/// <param name="local">The local address</param>
	/// <param name="remote">The remote address</param>
	/// <returns>The bound <see cref="SshdSocketAddress"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested binding</exception>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>"" means that connections are to be accepted on all protocol families supported by the SSH
	/// implementation</description></item>
	/// <item><description>"0.0.0.0" means to listen on all IPv4 addresses</description></item>
	/// <item><description>"::" means to listen on all IPv6 addresses</description></item>
	/// <item><description>"localhost" means to listen on all protocol families supported by the SSH implementation on loopback
	/// addresses only, [RFC3330] and RFC3513]</description></item>
	/// <item><description>"127.0.0.1" and "::1" indicate listening on the loopback interfaces for IPv4 and IPv6 respectively</description></item>
	/// </list>
	/// </remarks>
	SshdSocketAddress StartRemotePortForwarding(SshdSocketAddress remote, SshdSocketAddress local);

	/// <summary>Stop forwarding of the given remote address.</summary>
	/// <param name="remote">The remote address</param>
	/// <exception cref="System.IO.IOException">If failed to cancel the requested binding</exception>
	void StopRemotePortForwarding(SshdSocketAddress remote);

	/// <summary>Start dynamic local port forwarding using a SOCKS proxy.</summary>
	/// <param name="local">The local address</param>
	/// <returns>The bound <see cref="SshdSocketAddress"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested binding</exception>
	SshdSocketAddress StartDynamicPortForwarding(SshdSocketAddress local);

	/// <summary>Stop a previously started dynamic port forwarding.</summary>
	/// <param name="local">The local address</param>
	/// <exception cref="System.IO.IOException">If failed to cancel the requested binding</exception>
	void StopDynamicPortForwarding(SshdSocketAddress local);
}
