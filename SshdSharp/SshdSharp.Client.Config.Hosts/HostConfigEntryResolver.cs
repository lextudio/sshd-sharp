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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using AttributeRepository = SshdSharp.Common.AttributeRepository;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://linux.die.net/man/5/ssh_config">ssh_config</A>
 */
public interface HostConfigEntryResolver {
	internal sealed class HostConfigEntryResolver_1 : HostConfigEntryResolver {
		internal HostConfigEntryResolver_1() {
		}

		public HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, AttributeRepository context) {
			return null;
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/*
	 * An &quot;empty&quot; implementation that does not resolve any entry - i.e., uses the original entry as-is
	 */
	public static readonly HostConfigEntryResolver EMPTY = new HostConfigEntryResolver_1();

	/*
	 * Invoked when creating a new client session in order to allow for overriding of the original parameters
	 *
	 * @param  host         The requested host - never {@code null}/empty
	 * @param  port         The requested port
	 * @param  localAddress Optional binding endpoint for the local peer
	 * @param  username     The requested username
	 * @param  proxyJump    The requested proxyJump
	 * @param  context      An optional &quot;context&quot; provided during the connection request (to be attached to
	 *                      the established session if successfully connected)
	 * @return              A {@link HostConfigEntry} for the actual target - {@code null} if use original parameters.
	 *                      <B>Note:</B> if any identity files are attached to the configuration then they must point to
	 *                      <U>existing</U> locations. This means that any macros such as <code>~, %d, %h</code>, etc.
	 *                      must be resolved <U>prior</U> to returning the value
	 * @throws IOException  If failed to resolve the configuration
	 */
	HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, AttributeRepository context);
}

public sealed class HostConfigEntryResolverLambda(System.Func<string, int, SocketAddress, string, string, AttributeRepository, HostConfigEntry> body) : HostConfigEntryResolver {
	public HostConfigEntry ResolveEffectiveHost(string a0, int a1, SocketAddress a2, string a3, string a4, AttributeRepository a5) {
		return body(a0, a1, a2, a3, a4, a5);
	}
}
