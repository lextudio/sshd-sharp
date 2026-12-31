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
using ICloseable = SshdSharp.Common.ICloseable;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("Forwarder")]
public interface IForwarder : IPortForwardingManager, IPortForwardingEventListenerManager, IPortForwardingEventListenerManagerHolder, ICloseable {
	/// <param name="remotePort">The remote port</param>
	/// <returns>The local <see cref="SshdSocketAddress"/> that the remote port is forwarded to</returns>
	SshdSocketAddress GetForwardedPort(int remotePort);

	/// <summary>Called when the other side requested a remote port forward.</summary>
	/// <param name="local">The request address</param>
	/// <returns>The bound local <see cref="SshdSocketAddress"/> - <c>null</c> if not allowed to forward</returns>
	/// <exception cref="System.IO.IOException">If failed to handle request</exception>
	SshdSocketAddress LocalPortForwardingRequested(SshdSocketAddress local);

	/// <summary>Called when the other side cancelled a remote port forward.</summary>
	/// <param name="local">The local <see cref="SshdSocketAddress"/></param>
	/// <exception cref="System.IO.IOException">If failed to handle request</exception>
	void LocalPortForwardingCancelled(SshdSocketAddress local);
}
