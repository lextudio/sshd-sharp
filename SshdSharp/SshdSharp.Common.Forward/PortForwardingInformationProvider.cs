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

[Sharpen.JavaName("PortForwardingInformationProvider")]
public interface IPortForwardingInformationProvider {
	/// <summary>A <c>List</c> snapshot of the currently started local port forward bindings</summary>
	/// <value>A <c>List</c> snapshot of the currently started local port forward bindings</value>
	List<SshdSocketAddress> StartedLocalPortForwards { get; }

	/// <param name="port">The port number</param>
	/// <returns>The local bound <see cref="SshdSocketAddress"/>-es for the port</returns>
	/// <seealso cref="IPortForwardingInformationProvider.IsLocalPortForwardingStartedForPort"/>
	/// <seealso cref="IPortForwardingInformationProvider.StartedLocalPortForwards"/>
	List<SshdSocketAddress> GetBoundLocalPortForwards(int port);

	/// <summary>
	/// A snapshot of the currently bound forwarded local ports as &quot;pairs&quot; of local/remote
	///         <see cref="SshdSocketAddress"/>-es
	/// </summary>
	/// <value>
	/// A snapshot of the currently bound forwarded local ports as &quot;pairs&quot; of local/remote
	///         <see cref="SshdSocketAddress"/>-es
	/// </value>
	List<Map.Entry<SshdSocketAddress, SshdSocketAddress>> LocalForwardsBindings { get; }

	/// <summary>Test if local port forwarding is started</summary>
	/// <param name="port">The local port</param>
	/// <returns><c>true</c> if local port forwarding is started</returns>
	/// <seealso cref="IPortForwardingInformationProvider.GetBoundLocalPortForwards"/>
	bool IsLocalPortForwardingStartedForPort(int port) {
		return GenericUtils.IsNotEmpty(GetBoundLocalPortForwards(port));
	}

	/// <summary>A <c>NavigableSet</c> snapshot of the currently started remote port forwards</summary>
	/// <value>A <c>NavigableSet</c> snapshot of the currently started remote port forwards</value>
	NavigableSet<int?> StartedRemotePortForwards { get; }

	/// <param name="port">The port number</param>
	/// <returns>The remote bound <see cref="SshdSocketAddress"/> for the port - <c>null</c> if none bound</returns>
	/// <seealso cref="IPortForwardingInformationProvider.IsRemotePortForwardingStartedForPort"/>
	/// <seealso cref="IPortForwardingInformationProvider.StartedRemotePortForwards"/>
	SshdSocketAddress GetBoundRemotePortForward(int port);

	/// <summary>
	/// A snapshot of the currently bound forwarded remote ports as &quot;pairs&quot; of port + bound
	///         <see cref="SshdSocketAddress"/>
	/// </summary>
	/// <value>
	/// A snapshot of the currently bound forwarded remote ports as &quot;pairs&quot; of port + bound
	///         <see cref="SshdSocketAddress"/>
	/// </value>
	List<Map.Entry<int?, SshdSocketAddress>> RemoteForwardsBindings { get; }

	/// <summary>Test if remote port forwarding is started</summary>
	/// <param name="port">The remote port</param>
	/// <returns><c>true</c> if remote port forwarding is started</returns>
	/// <seealso cref="IPortForwardingInformationProvider.GetBoundRemotePortForward"/>
	bool IsRemotePortForwardingStartedForPort(int port) {
		return GetBoundRemotePortForward(port) != null;
	}
}
