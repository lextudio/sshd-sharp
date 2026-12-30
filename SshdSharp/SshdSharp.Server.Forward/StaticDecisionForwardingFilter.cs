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
using Session = SshdSharp.Common.Session.Session;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * A {@link ForwardingFilter} implementation that returns the same &quot;static&quot; result for <U>all</U> the queries.
 */
public class StaticDecisionForwardingFilter : AbstractLoggingBean, ForwardingFilter {
	private readonly bool acceptance;

	/*
	 * @param acceptance The acceptance status for <U>all</U> the queries
	 */
	public StaticDecisionForwardingFilter(bool acceptance) {
		this.acceptance = acceptance;
	}

	public bool IsAccepted() {
		return acceptance;
	}

	public virtual bool CanForwardAgent(Session session, string requestType) {
		return CheckAcceptance(requestType, session, SshdSocketAddress.LOCALHOST_ADDRESS);
	}

	public virtual bool CanForwardX11(Session session, string requestType) {
		return CheckAcceptance(requestType, session, SshdSocketAddress.LOCALHOST_ADDRESS);
	}

	public virtual bool CanListen(SshdSocketAddress address, Session session) {
		return CheckAcceptance("tcpip-forward", session, address);
	}

	public virtual bool CanConnect(TcpForwardingFilter.Type type, SshdSocketAddress address, Session session) {
		return CheckAcceptance(type.GetName(), session, address);
	}

	/*
	 * @param  request The SSH request that ultimately led to this filter being consulted
	 * @param  session The requesting {@link Session}
	 * @param  target  The request target - may be {@link SshdSocketAddress#LOCALHOST_ADDRESS} if no real target
	 * @return         The (static) {@link #isAccepted()} flag
	 */
	protected internal virtual bool CheckAcceptance(string request, Session session, SshdSocketAddress target) {
		bool accepted = IsAccepted();
		if (log.IsDebugEnabled()) {
			log.Debug("checkAcceptance({})[{}] acceptance for target={} is {}", request, session, target, accepted);
		}
		return accepted;
	}
}
