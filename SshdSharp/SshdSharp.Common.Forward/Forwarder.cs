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
using Closeable = SshdSharp.Common.Closeable;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface Forwarder : PortForwardingManager, PortForwardingEventListenerManager, PortForwardingEventListenerManagerHolder, Closeable {
	/*
	 * @param  remotePort The remote port
	 * @return            The local {@link SshdSocketAddress} that the remote port is forwarded to
	 */
	SshdSocketAddress GetForwardedPort(int remotePort);

	/*
	 * Called when the other side requested a remote port forward.
	 *
	 * @param  local       The request address
	 * @return             The bound local {@link SshdSocketAddress} - {@code null} if not allowed to forward
	 * @throws IOException If failed to handle request
	 */
	SshdSocketAddress LocalPortForwardingRequested(SshdSocketAddress local);

	/*
	 * Called when the other side cancelled a remote port forward.
	 *
	 * @param  local       The local {@link SshdSocketAddress}
	 * @throws IOException If failed to handle request
	 */
	void LocalPortForwardingCancelled(SshdSocketAddress local);
}
