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
namespace SshdSharp.Common.Session;

using Sharpen;
using AgentForwardSupport = SshdSharp.Agent.Common.AgentForwardSupport;
using Channel = SshdSharp.Common.Channel.Channel;
using Forwarder = SshdSharp.Common.Forward.Forwarder;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using PortForwardingEventListenerManagerHolder = SshdSharp.Common.Forward.PortForwardingEventListenerManagerHolder;
using Service = SshdSharp.Common.Service;
using X11ForwardSupport = SshdSharp.Server.X11.X11ForwardSupport;

/*
 * Interface implementing ssh-connection service.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ConnectionService : Service, SessionHeartbeatController, UnknownChannelReferenceHandlerManager, PortForwardingEventListenerManager, PortForwardingEventListenerManagerHolder {
	/*
	 * Register a newly created channel with a new unique identifier
	 *
	 * @param  channel     The {@link Channel} to register
	 * @return             The assigned id of this channel - a UINT32 represented as a {@code long}
	 * @throws IOException If failed to initialize and register the channel
	 */
	long RegisterChannel(Channel channel);

	/*
	 * Remove this channel from the list of managed channels
	 *
	 * @param channel The {@link Channel} instance
	 */
	void UnregisterChannel(Channel channel);

	/*
	 * Retrieve the forwarder instance
	 *
	 * @return The {@link Forwarder}
	 */
	Forwarder GetForwarder();

	// TODO: remove from interface, it's server side only
	AgentForwardSupport GetAgentForwardSupport();

	// TODO: remove from interface, it's server side only
	X11ForwardSupport GetX11ForwardSupport();

	bool IsAllowMoreSessions();

	void SetAllowMoreSessions(bool allow);
}
