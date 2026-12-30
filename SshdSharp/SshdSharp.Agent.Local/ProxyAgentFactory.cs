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
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using Session = SshdSharp.Common.Session.Session;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshAgentServer = SshdSharp.Agent.SshAgentServer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ProxyAgentFactory : SshAgentFactory {
	private readonly Map<string, AgentServerProxy> proxies = new ConcurrentHashMap<string, AgentServerProxy>();

	public ProxyAgentFactory() {
	}

	public virtual List<ChannelFactory> GetChannelForwardingFactories(FactoryManager manager) {
		return LocalAgentFactory.DEFAULT_FORWARDING_CHANNELS;
	}

	public virtual SshAgent CreateClient(Session session, FactoryManager manager) {
		string proxyId = manager.GetString(SshAgent.SSH_AUTHSOCKET_ENV_NAME);
		if (GenericUtils.IsEmpty(Strings.Chars(proxyId))) {
			throw new System.InvalidOperationException("No " + SshAgent.SSH_AUTHSOCKET_ENV_NAME + " environment variable set");
		}
		AgentServerProxy proxy = proxies.Get(proxyId);
		if (proxy == null) {
			throw new System.InvalidOperationException("No ssh agent found for ID=" + proxyId);
		}
		return proxy.CreateClient();
	}

	internal sealed class SshAgentServer_1 : SshAgentServer {
		internal SshAgentServer_1(ProxyAgentFactory outer_, AgentServerProxy val_proxy) {
			this.outer_ = outer_;
			this.val_proxy = val_proxy;
		}

		internal readonly AtomicBoolean open = new AtomicBoolean(true);

		public string GetId() {
			return val_proxy.GetId();
		}

		public bool IsOpen() {
			return open.Get() && val_proxy.IsOpen();
		}

		public void Close() {
			if (open.GetAndSet(false)) {
				outer_.proxies.Remove(val_proxy.GetId());
				val_proxy.Close();
			}
		}

		internal readonly AgentServerProxy val_proxy;

		internal readonly ProxyAgentFactory outer_;
	}

	public virtual SshAgentServer CreateServer(ConnectionService service) {
		Session session = service.GetSession();
		ValidateUtils.CheckInstanceOf<ServerSession>(session, typeof(ServerSession), "The session used to create an agent server proxy must be a server session: %s", session);
		AgentServerProxy proxy = new AgentServerProxy(service);
		proxies.Put(proxy.GetId(), proxy);
		return new SshAgentServer_1(this, proxy);
	}
}
