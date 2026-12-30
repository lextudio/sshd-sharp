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
namespace SshdSharp.Server.Forward;

using Sharpen;
using Session = SshdSharp.Common.Session.Session;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * Determines if a forwarding request will be permitted.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ForwardingFilter : AgentForwardingFilter, X11ForwardingFilter, TcpForwardingFilter {
	internal sealed class ForwardingFilter_1 : ForwardingFilter {
		internal ForwardingFilter_1(AgentForwardingFilter val_agentFilter, X11ForwardingFilter val_x11Filter, TcpForwardingFilter val_tcpFilter) {
			this.val_agentFilter = val_agentFilter;
			this.val_x11Filter = val_x11Filter;
			this.val_tcpFilter = val_tcpFilter;
		}

		public bool CanForwardAgent(Session session, string requestType) {
			return (val_agentFilter != null) && val_agentFilter.CanForwardAgent(session, requestType);
		}

		public bool CanForwardX11(Session session, string requestType) {
			return (val_x11Filter != null) && val_x11Filter.CanForwardX11(session, requestType);
		}

		public bool CanListen(SshdSocketAddress address, Session session) {
			return (val_tcpFilter != null) && val_tcpFilter.CanListen(address, session);
		}

		public bool CanConnect(TcpForwardingFilter.Type type, SshdSocketAddress address, Session session) {
			return (val_tcpFilter != null) && val_tcpFilter.CanConnect(type, address, session);
		}

		internal readonly AgentForwardingFilter val_agentFilter;

		internal readonly X11ForwardingFilter val_x11Filter;

		internal readonly TcpForwardingFilter val_tcpFilter;
	}

	/*
	 * Wraps separate filtering policies into one - any {@code null} one is assumed to be disabled
	 *
	 * @param  agentFilter The {@link AgentForwardingFilter}
	 * @param  x11Filter   The {@link X11ForwardingFilter}
	 * @param  tcpFilter   The {@link TcpForwardingFilter}
	 * @return             The combined implementation
	 */
	public static ForwardingFilter AsForwardingFilter(AgentForwardingFilter agentFilter, X11ForwardingFilter x11Filter, TcpForwardingFilter tcpFilter) {
		if ((agentFilter == null) && (x11Filter == null) && (tcpFilter == null)) {
			return RejectAllForwardingFilter.INSTANCE;
		}
		return new ForwardingFilter_1(agentFilter, x11Filter, tcpFilter);
	}
}
