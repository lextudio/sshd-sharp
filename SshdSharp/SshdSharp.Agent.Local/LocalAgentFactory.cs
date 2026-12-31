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
using AgentDelegate = SshdSharp.Agent.Common.AgentDelegate;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using FactoryManager = SshdSharp.Common.FactoryManager;
using Session = SshdSharp.Common.Session.Session;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshAgentServer = SshdSharp.Agent.SshAgentServer;

public class LocalAgentFactory : SshAgentFactory {
	[Sharpen.JavaName("DEFAULT_FORWARDING_CHANNELS")] public static readonly List<ChannelFactory> DefaultForwardingChannels = Collections.UnmodifiableList<ChannelFactory>(Collections.ListOf<ChannelFactory>(Arrays.AsList<ChannelAgentForwardingFactory>(ChannelAgentForwardingFactory.Openssh, ChannelAgentForwardingFactory.Ietf)));

	private readonly SshAgent agent;

	public LocalAgentFactory() {
		this.agent = new AgentImpl();
	}

	public LocalAgentFactory(SshAgent agent) {
		this.agent = agent;
	}

	public virtual SshAgent Agent => agent;

	public virtual List<ChannelFactory> GetChannelForwardingFactories(FactoryManager manager) {
		return DefaultForwardingChannels;
	}

	public virtual SshAgent CreateClient(Session session, FactoryManager manager) {
		return new AgentDelegate(agent);
	}

	public virtual SshAgentServer CreateServer(ConnectionService service) {
		return null;
	}
}
