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
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ISession = SshdSharp.Common.Session.ISession;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using ISshAgentServer = SshdSharp.Agent.ISshAgentServer;

public class LocalAgentFactory : ISshAgentFactory {
	[Sharpen.JavaName("DEFAULT_FORWARDING_CHANNELS")] public static readonly List<IChannelFactory> DefaultForwardingChannels = Collections.UnmodifiableList<IChannelFactory>(Collections.ListOf<IChannelFactory>(Arrays.AsList<ChannelAgentForwardingFactory>(ChannelAgentForwardingFactory.Openssh, ChannelAgentForwardingFactory.Ietf)));

	private readonly ISshAgent agent;

	public LocalAgentFactory() {
		this.agent = new AgentImpl();
	}

	public LocalAgentFactory(ISshAgent agent) {
		this.agent = agent;
	}

	public virtual ISshAgent Agent => agent;

	public virtual List<IChannelFactory> GetChannelForwardingFactories(IFactoryManager manager) {
		return DefaultForwardingChannels;
	}

	public virtual ISshAgent CreateClient(ISession session, IFactoryManager manager) {
		return new AgentDelegate(agent);
	}

	public virtual ISshAgentServer CreateServer(IConnectionService service) {
		return null;
	}
}
