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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using ISession = SshdSharp.Common.Session.ISession;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using ISshAgentServer = SshdSharp.Agent.ISshAgentServer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class ProxyAgentFactory : ISshAgentFactory {
	private readonly Map<string, AgentServerProxy> proxies = new ConcurrentHashMap<string, AgentServerProxy>();

	public ProxyAgentFactory() {
	}

	public virtual List<IChannelFactory> GetChannelForwardingFactories(IFactoryManager manager) {
		return LocalAgentFactory.DefaultForwardingChannels;
	}

	public virtual ISshAgent CreateClient(ISession session, IFactoryManager manager) {
		string proxyId = manager.GetString(ISshAgent.SshAuthsocketEnvName);
		if (GenericUtils.IsEmpty(Strings.Chars(proxyId))) {
			throw new System.InvalidOperationException("No " + ISshAgent.SshAuthsocketEnvName + " environment variable set");
		}
		AgentServerProxy proxy = proxies.Get(proxyId);
		if (proxy == null) {
			throw new System.InvalidOperationException("No ssh agent found for ID=" + proxyId);
		}
		return proxy.CreateClient();
	}

	internal sealed class SshAgentServer_1 : ISshAgentServer {
		internal SshAgentServer_1(ProxyAgentFactory outer_, AgentServerProxy val_proxy) {
			this.outer_ = outer_;
			this.val_proxy = val_proxy;
		}

		internal readonly AtomicBoolean open = new AtomicBoolean(true);

		public string Id => val_proxy.Id;

		public bool IsOpen() {
			return open.Get() && val_proxy.IsOpen();
		}

		public void Close() {
			if (open.GetAndSet(false)) {
				outer_.proxies.Remove(val_proxy.Id);
				val_proxy.Close();
			}
		}

		internal readonly AgentServerProxy val_proxy;

		internal readonly ProxyAgentFactory outer_;
	}

	public virtual ISshAgentServer CreateServer(IConnectionService service) {
		ISession session = service.Session;
		ValidateUtils.CheckInstanceOf<IServerSession>(session, typeof(IServerSession), "The session used to create an agent server proxy must be a server session: %s", session);
		AgentServerProxy proxy = new AgentServerProxy(service);
		proxies.Put(proxy.Id, proxy);
		return new SshAgentServer_1(this, proxy);
	}
}
