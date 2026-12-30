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
namespace SshdSharp.Agent.Local;

using Sharpen;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelAgentForwardingFactory : ChannelFactory {
	public static readonly ChannelAgentForwardingFactory OPENSSH = new ChannelAgentForwardingFactory("auth-agent@openssh.com");

	// see https://tools.ietf.org/html/draft-ietf-secsh-agent-02
	public static readonly ChannelAgentForwardingFactory IETF = new ChannelAgentForwardingFactory("auth-agent");

	private readonly string name;

	public ChannelAgentForwardingFactory(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No channel factory name specified");
	}

	public virtual string GetName() {
		return name;
	}

	public virtual Channel CreateChannel(Session session) {
		return new ChannelAgentForwarding(null);
	}
}
