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
namespace SshdSharp.Client.Session.Forward;

using Sharpen;
using ConnectionEndpointsIndicator = SshdSharp.Common.Util.Net.ConnectionEndpointsIndicator;
using PortForwardingManager = SshdSharp.Common.Forward.PortForwardingManager;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ExplicitPortForwardingTracker : PortForwardingTracker, ConnectionEndpointsIndicator {
	private readonly bool localForwarding;

	private readonly SshdSocketAddress remoteAddress;

	public ExplicitPortForwardingTracker(global::SshdSharp.Client.Session.ClientSession session, bool localForwarding, SshdSocketAddress localAddress, SshdSocketAddress remoteAddress, SshdSocketAddress boundAddress) : base(session, localAddress, boundAddress) {
		this.localForwarding = localForwarding;
		this.remoteAddress = Objects.RequireNonNull<SshdSocketAddress>(remoteAddress, "No remote address specified");
	}

	public virtual bool IsLocalForwarding => localForwarding;

	public virtual SshdSocketAddress RemoteAddress => remoteAddress;

	public override void Close() {
		if (open.GetAndSet(false)) {
			PortForwardingManager manager = ClientSession;
			if (IsLocalForwarding) {
				manager.StopLocalPortForwarding(BoundAddress);
			}
			else {
				manager.StopRemotePortForwarding(RemoteAddress);
			}
		}
	}

	public override string ToString() {
		return base.ToString() + "[localForwarding=" + Strings.Of(IsLocalForwarding) + ", remote=" + RemoteAddress + "]";
	}

	SocketAddress ConnectionEndpointsIndicator.LocalAddress => LocalAddress;

	SocketAddress ConnectionEndpointsIndicator.RemoteAddress => RemoteAddress;
}
