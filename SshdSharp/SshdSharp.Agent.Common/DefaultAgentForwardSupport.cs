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
namespace SshdSharp.Agent.Common;

using Sharpen;
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using Closeable = SshdSharp.Common.Closeable;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using FactoryManager = SshdSharp.Common.FactoryManager;
using Session = SshdSharp.Common.Session.Session;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshAgentServer = SshdSharp.Agent.SshAgentServer;
using SshException = SshdSharp.Common.SshException;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultAgentForwardSupport : AbstractCloseable, AgentForwardSupport, Closeable {
	private readonly ConnectionService serviceInstance;

	private readonly AtomicReference<SshAgentServer> agentServerHolder = new AtomicReference<SshAgentServer>();

	public DefaultAgentForwardSupport(ConnectionService service) {
		serviceInstance = Objects.RequireNonNull<ConnectionService>(service, "No connection service");
	}

	public virtual string Initialize() {
		Session session = serviceInstance.GetSession();
		try {
			SshAgentServer agentServer;
			lock (agentServerHolder) {
				agentServer = agentServerHolder.Get();
				if (agentServer != null) {
					return agentServer.GetId();
				}
				agentServer = Objects.RequireNonNull<SshAgentServer>(CreateSshAgentServer(serviceInstance, session), "No agent server created");
				agentServerHolder.Set(agentServer);
			}
			string agentId = agentServer.GetId();
			if (log.IsDebugEnabled()) {
				log.Debug("initialize({}) id={}, server={}", session, agentId, agentServer);
			}
			return agentId;
		}
		catch (System.Exception t) {
			Error("initialize({}) failed ({}) to create server: {}", session, t.GetType().GetSimpleName(), t.Message, t);
			if (t is System.IO.IOException) {
				throw (System.IO.IOException)t;
			}
			else {
				throw new SshException(t);
			}
		}
	}

	protected internal virtual SshAgentServer CreateSshAgentServer(ConnectionService service, Session session) {
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No session factory manager");
		SshAgentFactory factory = Objects.RequireNonNull<SshAgentFactory>(manager.GetAgentFactory(), "No agent factory");
		return factory.CreateServer(service);
	}

	public virtual void Close() {
		SshAgentServer agentServer = agentServerHolder.GetAndSet(null);
		if (agentServer != null) {
			if (log.IsDebugEnabled()) {
				log.Debug("close({}) closing server={}", serviceInstance.GetSession(), agentServer);
			}
			agentServer.Close();
		}
	}

	protected internal override void DoCloseImmediately() {
		try {
			Close();
		}
		catch (System.IO.IOException e) {
			throw new UncheckedIOException("Failed (" + e.GetType().GetSimpleName() + ") to close agent: " + e.Message, e);
		}
		base.DoCloseImmediately();
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + serviceInstance.GetSession() + "]";
	}
}
