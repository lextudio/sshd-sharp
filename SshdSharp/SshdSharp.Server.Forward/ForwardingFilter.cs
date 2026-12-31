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
using ISession = SshdSharp.Common.Session.ISession;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>Determines if a forwarding request will be permitted.</summary>
[Sharpen.JavaName("ForwardingFilter")]
public interface IForwardingFilter : IAgentForwardingFilter, IX11ForwardingFilter, ITcpForwardingFilter {
	internal sealed class ForwardingFilter_1 : IForwardingFilter {
		internal ForwardingFilter_1(IAgentForwardingFilter val_agentFilter, IX11ForwardingFilter val_x11Filter, ITcpForwardingFilter val_tcpFilter) {
			this.val_agentFilter = val_agentFilter;
			this.val_x11Filter = val_x11Filter;
			this.val_tcpFilter = val_tcpFilter;
		}

		public bool CanForwardAgent(ISession session, string requestType) {
			return (val_agentFilter != null) && val_agentFilter.CanForwardAgent(session, requestType);
		}

		public bool CanForwardX11(ISession session, string requestType) {
			return (val_x11Filter != null) && val_x11Filter.CanForwardX11(session, requestType);
		}

		public bool CanListen(SshdSocketAddress address, ISession session) {
			return (val_tcpFilter != null) && val_tcpFilter.CanListen(address, session);
		}

		public bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
			return (val_tcpFilter != null) && val_tcpFilter.CanConnect(type, address, session);
		}

		internal readonly IAgentForwardingFilter val_agentFilter;

		internal readonly IX11ForwardingFilter val_x11Filter;

		internal readonly ITcpForwardingFilter val_tcpFilter;
	}

	/// <summary>Wraps separate filtering policies into one - any <c>null</c> one is assumed to be disabled</summary>
	/// <param name="agentFilter">The <see cref="IAgentForwardingFilter"/></param>
	/// <param name="x11Filter">The <see cref="IX11ForwardingFilter"/></param>
	/// <param name="tcpFilter">The <see cref="ITcpForwardingFilter"/></param>
	/// <returns>The combined implementation</returns>
	public static IForwardingFilter AsForwardingFilter(IAgentForwardingFilter agentFilter, IX11ForwardingFilter x11Filter, ITcpForwardingFilter tcpFilter) {
		if ((agentFilter == null) && (x11Filter == null) && (tcpFilter == null)) {
			return RejectAllForwardingFilter.Instance;
		}
		return new ForwardingFilter_1(agentFilter, x11Filter, tcpFilter);
	}
}
