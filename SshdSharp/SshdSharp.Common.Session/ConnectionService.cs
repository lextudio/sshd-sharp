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
using Channel = SshdSharp.Common.Channel.Channel;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using PortForwardingEventListenerManagerHolder = SshdSharp.Common.Forward.PortForwardingEventListenerManagerHolder;
using Service = SshdSharp.Common.Service;

/// <summary>Interface implementing ssh-connection service.</summary>
public interface ConnectionService : Service, SessionHeartbeatController, UnknownChannelReferenceHandlerManager, PortForwardingEventListenerManager, PortForwardingEventListenerManagerHolder {
	/// <summary>Register a newly created channel with a new unique identifier</summary>
	/// <param name="channel">The <see cref="Channel"/> to register</param>
	/// <returns>The assigned id of this channel - a UINT32 represented as a <c>long</c></returns>
	/// <exception cref="System.IO.IOException">If failed to initialize and register the channel</exception>
	long RegisterChannel(Channel channel);

	/// <summary>Remove this channel from the list of managed channels</summary>
	/// <param name="channel">The <see cref="Channel"/> instance</param>
	void UnregisterChannel(Channel channel);

	/// <summary>Retrieve the forwarder instance</summary>
	/// <value>The <see cref="global::SshdSharp.Common.Forward.Forwarder"/></value>
	global::SshdSharp.Common.Forward.Forwarder Forwarder { get; }

	// TODO: remove from interface, it's server side only
	global::SshdSharp.Agent.Common.AgentForwardSupport AgentForwardSupport { get; }

	// TODO: remove from interface, it's server side only
	global::SshdSharp.Server.X11.X11ForwardSupport X11ForwardSupport { get; }

	bool AllowMoreSessions { get; set; }
}
