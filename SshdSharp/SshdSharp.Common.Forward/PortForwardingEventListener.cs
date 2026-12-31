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
using Session = SshdSharp.Common.Session.Session;
using SshdEventListener = SshdSharp.Common.Util.SshdEventListener;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public interface PortForwardingEventListener : SshdEventListener {
	internal sealed class PortForwardingEventListener_1 : PortForwardingEventListener {
		internal PortForwardingEventListener_1() {
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	[Sharpen.JavaName("EMPTY")] public static readonly PortForwardingEventListener Empty = new PortForwardingEventListener_1();

	/// <summary>Signals the attempt to establish a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the attempt is made</param>
	/// <param name="local">The local address - may be <c>null</c> on the receiver side</param>
	/// <param name="remote">The remote address - may be <c>null</c> on the receiver side</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - in which case the attempt is aborted and the exception
	///                         re-thrown to the caller
	/// </exception>
	void EstablishingExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
		// ignored
	}

	/// <summary>Signals a successful/failed attempt to establish a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the attempt was made</param>
	/// <param name="local">The local address - may be <c>null</c> on the receiver side</param>
	/// <param name="remote">The remote address - may be <c>null</c> on the receiver side</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <param name="boundAddress">The bound address - non-<c>null</c> if successful</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the established tunnel is aborted</exception>
	void EstablishedExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals a request to tear down a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <param name="remoteAddress">
	/// The specified peer address when tunnel was established - may be <c>null</c> for
	///                         server-side local tunneling requests
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the request is aborted</exception>
	void TearingDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress) {
		// ignored
	}

	/// <summary>Signals a successful/failed request to tear down a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <param name="remoteAddress">
	/// The specified peer address when tunnel was established - may be <c>null</c> for
	///                         server-side local tunneling requests
	/// </param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - Note: the exception is propagated, but the port
	///                         forwarding may have been torn down - no rollback
	/// </exception>
	void TornDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals the attempt to establish a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the attempt is made</param>
	/// <param name="local">The local address</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - in which case the attempt is aborted and the exception
	///                     re-thrown to the caller
	/// </exception>
	void EstablishingDynamicTunnel(Session session, SshdSocketAddress local) {
		// ignored
	}

	/// <summary>Signals a successful/failed attempt to establish a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the attempt is made</param>
	/// <param name="local">The local address</param>
	/// <param name="boundAddress">The bound address - non-<c>null</c> if successful</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the established tunnel is aborted</exception>
	void EstablishedDynamicTunnel(Session session, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals a request to tear down a dynamic forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the request is aborted</exception>
	void TearingDownDynamicTunnel(Session session, SshdSocketAddress address) {
		// ignored
	}

	/// <summary>Signals a successful/failed request to tear down a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - Note: the exception is propagated, but the port
	///                     forwarding may have been torn down - no rollback
	/// </exception>
	void TornDownDynamicTunnel(Session session, SshdSocketAddress address, System.Exception reason) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : PortForwardingEventListener {
		return SshdEventListener.ValidateListener<L>(listener, (typeof(PortForwardingEventListener)).GetSimpleName());
	}
}
