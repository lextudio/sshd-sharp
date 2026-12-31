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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ISession = SshdSharp.Common.Session.ISession;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>
/// A <see cref="IForwardingFilter"/> implementation that returns the same &quot;static&quot; result for all the queries.
/// </summary>
public class StaticDecisionForwardingFilter : AbstractLoggingBean, IForwardingFilter {
	private readonly bool acceptance;

	/// <param name="acceptance">The acceptance status for all the queries</param>
	public StaticDecisionForwardingFilter(bool acceptance) {
		this.acceptance = acceptance;
	}

	public bool IsAccepted => acceptance;

	public virtual bool CanForwardAgent(ISession session, string requestType) {
		return CheckAcceptance(requestType, session, SshdSocketAddress.LocalhostAddress);
	}

	public virtual bool CanForwardX11(ISession session, string requestType) {
		return CheckAcceptance(requestType, session, SshdSocketAddress.LocalhostAddress);
	}

	public virtual bool CanListen(SshdSocketAddress address, ISession session) {
		return CheckAcceptance("tcpip-forward", session, address);
	}

	public virtual bool CanConnect(ITcpForwardingFilter.Type type, SshdSocketAddress address, ISession session) {
		return CheckAcceptance(type.Name, session, address);
	}

	/// <param name="request">The SSH request that ultimately led to this filter being consulted</param>
	/// <param name="session">The requesting <see cref="ISession"/></param>
	/// <param name="target">The request target - may be <see cref="SshdSocketAddress.LocalhostAddress"/> if no real target</param>
	/// <returns>The (static) <see cref="StaticDecisionForwardingFilter.IsAccepted"/> flag</returns>
	protected internal virtual bool CheckAcceptance(string request, ISession session, SshdSocketAddress target) {
		bool accepted = IsAccepted;
		if (log.IsDebugEnabled()) {
			log.Debug("checkAcceptance({})[{}] acceptance for target={} is {}", request, session, target, accepted);
		}
		return accepted;
	}
}
