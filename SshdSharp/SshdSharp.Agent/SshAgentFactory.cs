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
namespace SshdSharp.Agent;

using Sharpen;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using ISession = SshdSharp.Common.Session.ISession;

/// <summary>The <c>SshAgentFactory</c> is used to communicate with an SshAgent.</summary>
[Sharpen.JavaName("SshAgentFactory")]
public interface ISshAgentFactory {
	/// <summary>
	/// The channels are requested by the ssh server when forwarding a client request. The channel will receive agent
	/// requests and needs to forward them to the agent, either local or through another proxy.
	/// </summary>
	/// <param name="manager">The <see cref="IFactoryManager"/> through which the request is made</param>
	/// <returns>
	/// The <see cref="IChannelFactory"/>-ies used to create channels for agent forwarding on the client side.
	///                 If <c>null</c> or empty, agent forwarding is not available.
	/// </returns>
	List<IChannelFactory> GetChannelForwardingFactories(IFactoryManager manager);

	/// <summary>
	/// Create an SshAgent that can be used on the client side by the authentication process to send possible keys.
	/// </summary>
	/// <param name="session">
	/// the <see cref="ISession"/> the <see cref="ISshAgent"/> is to be created for; may be <c>null</c>
	/// </param>
	/// <param name="manager">The <see cref="IFactoryManager"/> instance</param>
	/// <returns>The <see cref="ISshAgent"/> instance, or <c>null</c> if no SSH agent shall be used</returns>
	/// <exception cref="System.IO.IOException">If failed to create the client</exception>
	ISshAgent CreateClient(ISession session, IFactoryManager manager);

	/// <summary>
	/// Create the server side that will be used by other SSH clients. It will usually create a channel that will forward
	/// the requests to the original client.
	/// </summary>
	/// <param name="service">The <see cref="IConnectionService"/> to use</param>
	/// <returns>The <see cref="ISshAgentServer"/> instance</returns>
	/// <exception cref="System.IO.IOException">If failed to create the server</exception>
	ISshAgentServer CreateServer(IConnectionService service);
}
