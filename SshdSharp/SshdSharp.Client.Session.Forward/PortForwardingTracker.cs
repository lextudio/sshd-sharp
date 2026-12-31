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
using ClientSessionHolder = SshdSharp.Client.Session.ClientSessionHolder;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class PortForwardingTracker : Channel, global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Client.Session.ClientSession>, ClientSessionHolder {
	protected internal readonly AtomicBoolean open = new AtomicBoolean(true);

	private readonly global::SshdSharp.Client.Session.ClientSession session;

	private readonly SshdSocketAddress localAddress;

	private readonly SshdSocketAddress boundAddress;

	protected internal PortForwardingTracker(global::SshdSharp.Client.Session.ClientSession session, SshdSocketAddress localAddress, SshdSocketAddress boundAddress) {
		this.session = Objects.RequireNonNull<global::SshdSharp.Client.Session.ClientSession>(session, "No client session provided");
		this.localAddress = Objects.RequireNonNull<SshdSocketAddress>(localAddress, "No local address specified");
		this.boundAddress = Objects.RequireNonNull<SshdSocketAddress>(boundAddress, "No bound address specified");
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual SshdSocketAddress LocalAddress => localAddress;

	public virtual SshdSocketAddress BoundAddress => boundAddress;

	public virtual global::SshdSharp.Client.Session.ClientSession ClientSession => session;

	public virtual global::SshdSharp.Client.Session.ClientSession Session => ClientSession;

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[session=" + ClientSession + ", localAddress=" + LocalAddress + ", boundAddress=" + BoundAddress + ", open=" + Strings.Of(IsOpen()) + "]";
	}

	public abstract void Close();
}
