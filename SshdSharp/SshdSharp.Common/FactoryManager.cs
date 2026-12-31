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
namespace SshdSharp.Common;

using Sharpen;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelListenerManager = SshdSharp.Common.Channel.ChannelListenerManager;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using IoServiceEventListenerManager = SshdSharp.Common.Io.IoServiceEventListenerManager;
using KexFactoryManager = SshdSharp.Common.Kex.KexFactoryManager;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using ReservedSessionMessagesManager = SshdSharp.Common.Session.ReservedSessionMessagesManager;
using SessionDisconnectHandlerManager = SshdSharp.Common.Session.SessionDisconnectHandlerManager;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;
using SessionListenerManager = SshdSharp.Common.Session.SessionListenerManager;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using UnknownChannelReferenceHandlerManager = SshdSharp.Common.Session.UnknownChannelReferenceHandlerManager;

/// <summary>This interface allows retrieving all the <c>NamedFactory</c> used in the SSH protocol.</summary>
public interface FactoryManager : KexFactoryManager, SessionListenerManager, ReservedSessionMessagesManager, SessionDisconnectHandlerManager, ChannelListenerManager, ChannelStreamWriterResolverManager, UnknownChannelReferenceHandlerManager, PortForwardingEventListenerManager, IoServiceEventListenerManager, AttributeStore, SessionHeartbeatController {
	/// <summary>
	/// The default <c>REPORTED_VERSION</c> of <see cref="FactoryManager.Version"/> if the built-in version information
	/// cannot be accessed
	/// </summary>
	[Sharpen.JavaName("DEFAULT_VERSION")] public const string DefaultVersion = "SSHD-UNKNOWN";

	/// <summary>
	/// An upper case string identifying the version of the software used on client or server side. This version includes
	/// the name and version of the software and usually looks like this: <c>SSHD-CORE-1.0</c>
	/// </summary>
	/// <value>the version of the software</value>
	string Version { get; }

	global::SshdSharp.Common.Io.IoServiceFactory IoServiceFactory { get; }

	/// <summary>Retrieve the <c>Random</c> factory to be used.</summary>
	/// <value>The <c>Random</c> factory, never <c>null</c></value>
	Factory<global::SshdSharp.Common.Random.Random> RandomFactory { get; }

	/// <summary>Retrieve the list of named factories for <c>Channel</c> objects.</summary>
	/// <value>A list of <see cref="ChannelFactory"/>-ies, never <c>null</c></value>
	List<ChannelFactory> ChannelFactories { get; }

	/// <summary>Retrieve the agent factory for creating <c>SshAgent</c> objects.</summary>
	/// <value>The <see cref="SshAgentFactory"/></value>
	SshAgentFactory AgentFactory { get; }

	/// <summary>Retrieve the <c>ScheduledExecutorService</c> to be used.</summary>
	/// <value>The <c>ScheduledExecutorService</c>, never <c>null</c></value>
	global::Sharpen.ScheduledExecutorService ScheduledExecutorService { get; }

	/// <summary>
	/// Retrieve the <c>ForwardingFilter</c> to be used by the SSH server. If no filter has been configured (i.e.
	/// this method returns <c>null</c>), then all forwarding requests will be rejected.
	/// </summary>
	/// <value>The <see cref="global::SshdSharp.Server.Forward.ForwardingFilter"/> or <c>null</c></value>
	global::SshdSharp.Server.Forward.ForwardingFilter ForwardingFilter { get; }

	global::SshdSharp.Server.Forward.TcpForwardingFilter TcpForwardingFilter => ForwardingFilter;

	global::SshdSharp.Server.Forward.AgentForwardingFilter AgentForwardingFilter => ForwardingFilter;

	global::SshdSharp.Server.Forward.X11ForwardingFilter X11ForwardingFilter => ForwardingFilter;

	/// <summary>Retrieve the forwarder factory used to support forwarding.</summary>
	/// <value>The <see cref="global::SshdSharp.Common.Forward.ForwarderFactory"/></value>
	global::SshdSharp.Common.Forward.ForwarderFactory ForwarderFactory { get; }

	/// <summary>Retrieve the <c>FileSystemFactory</c> to be used to traverse the file system.</summary>
	/// <value>
	/// a valid <see cref="global::SshdSharp.Common.File.FileSystemFactory"/> instance or <c>null</c> if file based interactions are not supported
	///         on this server
	/// </value>
	global::SshdSharp.Common.File.FileSystemFactory FileSystemFactory { get; }

	/// <summary>Retrieve the list of SSH <c>Service</c> factories.</summary>
	/// <value>a list of named <c>Service</c> factories, never <c>null</c></value>
	List<ServiceFactory> ServiceFactories { get; }

	/// <summary>Retrieve the list of global request handlers.</summary>
	/// <value>a list of named <c>GlobalRequestHandler</c></value>
	List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> GlobalRequestHandlers { get; }

	T ResolveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return FactoryManager.ResolveAttribute<T>(this, key);
	}

	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="manager">The <see cref="FactoryManager"/> - ignored if <c>null</c></param>
	/// <param name="key">The attribute key - never <c>null</c></param>
	/// <returns>Associated value - <c>null</c> if not found</returns>
	public static T ResolveAttribute<T>(FactoryManager manager, AttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key");
		return (manager == null) ? default : manager.GetAttribute<T>(key);
	}

	T AttributeRepository.ResolveAttribute<T>(AttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
