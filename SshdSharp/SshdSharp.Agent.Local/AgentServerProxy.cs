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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using ISession = SshdSharp.Common.Session.ISession;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using ISshAgentServer = SshdSharp.Agent.ISshAgentServer;

/// <summary>
/// The server side fake agent, acting as an agent, but actually forwarding the requests to the auth channel on the
/// client side.
/// </summary>
public class AgentServerProxy : AbstractLoggingBean, ISshAgentServer {
	private readonly IConnectionService service;

	private readonly string id;

	private readonly AtomicBoolean open = new AtomicBoolean(true);

	public AgentServerProxy(IConnectionService service) {
		this.service = Objects.RequireNonNull<IConnectionService>(service, "No connection service provided");
		this.id = UUID.RandomUUID().ToString();
	}

	public virtual ISshAgent CreateClient() {
		try {
			ISession session = this.service.Session;
			string channelType = CoreModuleProperties.ProxyChannelType.GetRequired(session);
			AgentForwardedChannel channel = new AgentForwardedChannel(channelType);
			this.service.RegisterChannel(channel);
			channel.Open().Verify(CoreModuleProperties.ChannelOpenTimeout.GetRequired(channel));
			return channel.GetAgent();
		}
		catch (System.Exception t) {
			if (log.IsDebugEnabled()) {
				log.Warn("createClient({})[{}] failed to create client: {}", service.Session, Id, Strings.Of(t));
			}
			if (t is System.IO.IOException) {
				throw (System.IO.IOException)t;
			}
			throw new System.IO.IOException("Failed (" + t.GetType().GetSimpleName() + ") to create client: " + t.Message, t);
		}
	}

	public virtual string Id => id;

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual void Close() {
		if (open.GetAndSet(false)) {
			if (log.IsDebugEnabled()) {
				log.Debug("closed({})[{}]", service.Session, Id);
			}
		}
	}
}
