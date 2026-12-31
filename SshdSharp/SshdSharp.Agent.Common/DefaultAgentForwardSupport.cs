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
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ISession = SshdSharp.Common.Session.ISession;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using ISshAgentServer = SshdSharp.Agent.ISshAgentServer;
using SshException = SshdSharp.Common.SshException;

public class DefaultAgentForwardSupport : AbstractCloseable, IAgentForwardSupport, ICloseable {
	private readonly IConnectionService serviceInstance;

	private readonly AtomicReference<ISshAgentServer> agentServerHolder = new AtomicReference<ISshAgentServer>();

	public DefaultAgentForwardSupport(IConnectionService service) {
		serviceInstance = Objects.RequireNonNull<IConnectionService>(service, "No connection service");
	}

	public virtual string Initialize() {
		ISession session = serviceInstance.Session;
		try {
			ISshAgentServer agentServer;
			lock (agentServerHolder) {
				agentServer = agentServerHolder.Get();
				if (agentServer != null) {
					return agentServer.Id;
				}
				agentServer = Objects.RequireNonNull<ISshAgentServer>(CreateSshAgentServer(serviceInstance, session), "No agent server created");
				agentServerHolder.Set(agentServer);
			}
			string agentId = agentServer.Id;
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

	protected internal virtual ISshAgentServer CreateSshAgentServer(IConnectionService service, ISession session) {
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No session factory manager");
		ISshAgentFactory factory = Objects.RequireNonNull<ISshAgentFactory>(manager.AgentFactory, "No agent factory");
		return factory.CreateServer(service);
	}

	public virtual void Close() {
		ISshAgentServer agentServer = agentServerHolder.GetAndSet(null);
		if (agentServer != null) {
			if (log.IsDebugEnabled()) {
				log.Debug("close({}) closing server={}", serviceInstance.Session, agentServer);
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
		return this.GetType().GetSimpleName() + "[" + serviceInstance.Session + "]";
	}
}
