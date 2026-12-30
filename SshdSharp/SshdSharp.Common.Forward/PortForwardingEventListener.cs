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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PortForwardingEventListener : SshdEventListener {
	internal sealed class PortForwardingEventListener_1 : PortForwardingEventListener {
		internal PortForwardingEventListener_1() {
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	public static readonly PortForwardingEventListener EMPTY = new PortForwardingEventListener_1();

	/*
	 * Signals the attempt to establish a local/remote port forwarding
	 *
	 * @param  session         The {@link Session} through which the attempt is made
	 * @param  local           The local address - may be {@code null} on the receiver side
	 * @param  remote          The remote address - may be {@code null} on the receiver side
	 * @param  localForwarding Local/remote port forwarding indicator
	 * @throws IOException     If failed to handle the event - in which case the attempt is aborted and the exception
	 *                         re-thrown to the caller
	 */
	void EstablishingExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding) {
		// ignored
	}

	/*
	 * Signals a successful/failed attempt to establish a local/remote port forwarding
	 *
	 * @param  session         The {@link Session} through which the attempt was made
	 * @param  local           The local address - may be {@code null} on the receiver side
	 * @param  remote          The remote address - may be {@code null} on the receiver side
	 * @param  localForwarding Local/remote port forwarding indicator
	 * @param  boundAddress    The bound address - non-{@code null} if successful
	 * @param  reason          Reason for failure - {@code null} if successful
	 * @throws IOException     If failed to handle the event - in which case the established tunnel is aborted
	 */
	void EstablishedExplicitTunnel(Session session, SshdSocketAddress local, SshdSocketAddress remote, bool localForwarding, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/*
	 * Signals a request to tear down a local/remote port forwarding
	 *
	 * @param  session         The {@link Session} through which the request is made
	 * @param  address         The (bound) address - local/remote according to the forwarding type
	 * @param  localForwarding Local/remote port forwarding indicator
	 * @param  remoteAddress   The specified peer address when tunnel was established - may be {@code null} for
	 *                         server-side local tunneling requests
	 * @throws IOException     If failed to handle the event - in which case the request is aborted
	 */
	void TearingDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress) {
		// ignored
	}

	/*
	 * Signals a successful/failed request to tear down a local/remote port forwarding
	 *
	 * @param  session         The {@link Session} through which the request is made
	 * @param  address         The (bound) address - local/remote according to the forwarding type
	 * @param  localForwarding Local/remote port forwarding indicator
	 * @param  remoteAddress   The specified peer address when tunnel was established - may be {@code null} for
	 *                         server-side local tunneling requests
	 * @param  reason          Reason for failure - {@code null} if successful
	 * @throws IOException     If failed to handle the event - <B>Note:</B> the exception is propagated, but the port
	 *                         forwarding may have been torn down - no rollback
	 */
	void TornDownExplicitTunnel(Session session, SshdSocketAddress address, bool localForwarding, SshdSocketAddress remoteAddress, System.Exception reason) {
		// ignored
	}

	/*
	 * Signals the attempt to establish a dynamic port forwarding
	 *
	 * @param  session     The {@link Session} through which the attempt is made
	 * @param  local       The local address
	 * @throws IOException If failed to handle the event - in which case the attempt is aborted and the exception
	 *                     re-thrown to the caller
	 */
	void EstablishingDynamicTunnel(Session session, SshdSocketAddress local) {
		// ignored
	}

	/*
	 * Signals a successful/failed attempt to establish a dynamic port forwarding
	 *
	 * @param  session      The {@link Session} through which the attempt is made
	 * @param  local        The local address
	 * @param  boundAddress The bound address - non-{@code null} if successful
	 * @param  reason       Reason for failure - {@code null} if successful
	 * @throws IOException  If failed to handle the event - in which case the established tunnel is aborted
	 */
	void EstablishedDynamicTunnel(Session session, SshdSocketAddress local, SshdSocketAddress boundAddress, System.Exception reason) {
		// ignored
	}

	/*
	 * Signals a request to tear down a dynamic forwarding
	 *
	 * @param  session     The {@link Session} through which the request is made
	 * @param  address     The (bound) address - local/remote according to the forwarding type
	 * @throws IOException If failed to handle the event - in which case the request is aborted
	 */
	void TearingDownDynamicTunnel(Session session, SshdSocketAddress address) {
		// ignored
	}

	/*
	 * Signals a successful/failed request to tear down a dynamic port forwarding
	 *
	 * @param  session     The {@link Session} through which the request is made
	 * @param  address     The (bound) address - local/remote according to the forwarding type
	 * @param  reason      Reason for failure - {@code null} if successful
	 * @throws IOException If failed to handle the event - <B>Note:</B> the exception is propagated, but the port
	 *                     forwarding may have been torn down - no rollback
	 */
	void TornDownDynamicTunnel(Session session, SshdSocketAddress address, System.Exception reason) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : PortForwardingEventListener {
		return SshdEventListener.ValidateListener<L>(listener, (typeof(PortForwardingEventListener)).GetSimpleName());
	}
}
