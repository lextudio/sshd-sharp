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
using ISession = SshdSharp.Common.Session.ISession;
using ISshdEventListener = SshdSharp.Common.Util.ISshdEventListener;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

[Sharpen.JavaName("PortForwardingEventListener")]
public interface IPortForwardingEventListener : ISshdEventListener {
	internal sealed class PortForwardingEventListener_1 : IPortForwardingEventListener {
		internal PortForwardingEventListener_1() {
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	[Sharpen.JavaName("EMPTY")] public static readonly IPortForwardingEventListener Empty = new PortForwardingEventListener_1();

	/// <summary>Signals the attempt to establish a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the attempt is made</param>
	/// <param name="local">The local address - may be <c>null</c> on the receiver side</param>
	/// <param name="remote">The remote address - may be <c>null</c> on the receiver side</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - in which case the attempt is aborted and the exception
	///                         re-thrown to the caller
	/// </exception>
	void EstablishingExplicitTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
		// ignored
	}

	/// <summary>Signals a successful/failed attempt to establish a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the attempt was made</param>
	/// <param name="local">The local address - may be <c>null</c> on the receiver side</param>
	/// <param name="remote">The remote address - may be <c>null</c> on the receiver side</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <param name="boundAddress">The bound address - non-<c>null</c> if successful</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the established tunnel is aborted</exception>
	void EstablishedExplicitTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals a request to tear down a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <param name="localForwarding">Local/remote port forwarding indicator</param>
	/// <param name="remoteAddress">
	/// The specified peer address when tunnel was established - may be <c>null</c> for
	///                         server-side local tunneling requests
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the request is aborted</exception>
	void TearingDownExplicitTunnel(ISession session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress) {
		// ignored
	}

	/// <summary>Signals a successful/failed request to tear down a local/remote port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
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
	void TornDownExplicitTunnel(ISession session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals the attempt to establish a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the attempt is made</param>
	/// <param name="local">The local address</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - in which case the attempt is aborted and the exception
	///                     re-thrown to the caller
	/// </exception>
	void EstablishingDynamicTunnel(ISession session, SshdSocketAddress local) {
		// ignored
	}

	/// <summary>Signals a successful/failed attempt to establish a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the attempt is made</param>
	/// <param name="local">The local address</param>
	/// <param name="boundAddress">The bound address - non-<c>null</c> if successful</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the established tunnel is aborted</exception>
	void EstablishedDynamicTunnel(ISession session, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/// <summary>Signals a request to tear down a dynamic forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <exception cref="System.IO.IOException">If failed to handle the event - in which case the request is aborted</exception>
	void TearingDownDynamicTunnel(ISession session, SshdSocketAddress address) {
		// ignored
	}

	/// <summary>Signals a successful/failed request to tear down a dynamic port forwarding</summary>
	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
	/// <param name="address">The (bound) address - local/remote according to the forwarding type</param>
	/// <param name="reason">Reason for failure - <c>null</c> if successful</param>
	/// <exception cref="System.IO.IOException">
	/// If failed to handle the event - Note: the exception is propagated, but the port
	///                     forwarding may have been torn down - no rollback
	/// </exception>
	void TornDownDynamicTunnel(ISession session, SshdSocketAddress address, System.Exception reason) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : IPortForwardingEventListener {
		return ISshdEventListener.ValidateListener<L>(listener, (typeof(IPortForwardingEventListener)).GetSimpleName());
	}

	/// <summary>A listener that calls what it is given.</summary>
	public sealed class Handlers : IPortForwardingEventListener {
		public System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> WhenEstablishedDynamicTunnel { get; set; }
		public void EstablishedDynamicTunnel(ISession a0, SshdSocketAddress a1, SshdSocketAddress a2, System.Exception a3) => WhenEstablishedDynamicTunnel?.Invoke(a0, a1, a2, a3);
		public System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> WhenEstablishedExplicitTunnel { get; set; }
		public void EstablishedExplicitTunnel(ISession a0, SshdSocketAddress a1, SshdSocketAddress a2, bool a3, SshdSocketAddress a4, System.Exception a5) => WhenEstablishedExplicitTunnel?.Invoke(a0, a1, a2, a3, a4, a5);
		public System.Action<ISession, SshdSocketAddress> WhenEstablishingDynamicTunnel { get; set; }
		public void EstablishingDynamicTunnel(ISession a0, SshdSocketAddress a1) => WhenEstablishingDynamicTunnel?.Invoke(a0, a1);
		public System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> WhenEstablishingExplicitTunnel { get; set; }
		public void EstablishingExplicitTunnel(ISession a0, SshdSocketAddress a1, SshdSocketAddress a2, bool a3) => WhenEstablishingExplicitTunnel?.Invoke(a0, a1, a2, a3);
		public System.Action<ISession, SshdSocketAddress> WhenTearingDownDynamicTunnel { get; set; }
		public void TearingDownDynamicTunnel(ISession a0, SshdSocketAddress a1) => WhenTearingDownDynamicTunnel?.Invoke(a0, a1);
		public System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> WhenTearingDownExplicitTunnel { get; set; }
		public void TearingDownExplicitTunnel(ISession a0, SshdSocketAddress a1, bool a2, SshdSocketAddress a3) => WhenTearingDownExplicitTunnel?.Invoke(a0, a1, a2, a3);
		public System.Action<ISession, SshdSocketAddress, System.Exception> WhenTornDownDynamicTunnel { get; set; }
		public void TornDownDynamicTunnel(ISession a0, SshdSocketAddress a1, System.Exception a2) => WhenTornDownDynamicTunnel?.Invoke(a0, a1, a2);
		public System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> WhenTornDownExplicitTunnel { get; set; }
		public void TornDownExplicitTunnel(ISession a0, SshdSocketAddress a1, bool a2, SshdSocketAddress a3, System.Exception a4) => WhenTornDownExplicitTunnel?.Invoke(a0, a1, a2, a3, a4);
	}
}
