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
using IAgentForwardingFilter = SshdSharp.Server.Forward.IAgentForwardingFilter;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IChannelListenerManager = SshdSharp.Common.Channel.IChannelListenerManager;
using IChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolverManager;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFileSystemFactory = SshdSharp.Common.File.IFileSystemFactory;
using IForwarderFactory = SshdSharp.Common.Forward.IForwarderFactory;
using IForwardingFilter = SshdSharp.Server.Forward.IForwardingFilter;
using IIoServiceEventListenerManager = SshdSharp.Common.Io.IIoServiceEventListenerManager;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;
using IKexFactoryManager = SshdSharp.Common.Kex.IKexFactoryManager;
using IPortForwardingEventListenerManager = SshdSharp.Common.Forward.IPortForwardingEventListenerManager;
using IRandom = SshdSharp.Common.Random.IRandom;
using IReservedSessionMessagesManager = SshdSharp.Common.Session.IReservedSessionMessagesManager;
using ISessionDisconnectHandlerManager = SshdSharp.Common.Session.ISessionDisconnectHandlerManager;
using ISessionHeartbeatController = SshdSharp.Common.Session.ISessionHeartbeatController;
using ISessionListenerManager = SshdSharp.Common.Session.ISessionListenerManager;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using ITcpForwardingFilter = SshdSharp.Server.Forward.ITcpForwardingFilter;
using IUnknownChannelReferenceHandlerManager = SshdSharp.Common.Session.IUnknownChannelReferenceHandlerManager;
using IX11ForwardingFilter = SshdSharp.Server.Forward.IX11ForwardingFilter;

/// <summary>This interface allows retrieving all the <c>NamedFactory</c> used in the SSH protocol.</summary>
[Sharpen.JavaName("FactoryManager")]
public interface IFactoryManager : IKexFactoryManager, ISessionListenerManager, IReservedSessionMessagesManager, ISessionDisconnectHandlerManager, IChannelListenerManager, IChannelStreamWriterResolverManager, IUnknownChannelReferenceHandlerManager, IPortForwardingEventListenerManager, IIoServiceEventListenerManager, IAttributeStore, ISessionHeartbeatController {
	/// <summary>
	/// The default <c>REPORTED_VERSION</c> of <see cref="IFactoryManager.Version"/> if the built-in version information
	/// cannot be accessed
	/// </summary>
	[Sharpen.JavaName("DEFAULT_VERSION")] public const string DefaultVersion = "SSHD-UNKNOWN";

	/// <summary>
	/// An upper case string identifying the version of the software used on client or server side. This version includes
	/// the name and version of the software and usually looks like this: <c>SSHD-CORE-1.0</c>
	/// </summary>
	/// <value>the version of the software</value>
	string Version { get; }

	IIoServiceFactory IoServiceFactory { get; }

	/// <summary>Retrieve the <c>Random</c> factory to be used.</summary>
	/// <value>The <c>Random</c> factory, never <c>null</c></value>
	IFactory<IRandom> RandomFactory { get; }

	/// <summary>Retrieve the list of named factories for <c>Channel</c> objects.</summary>
	/// <value>A list of <see cref="IChannelFactory"/>-ies, never <c>null</c></value>
	List<IChannelFactory> ChannelFactories { get; }

	/// <summary>Retrieve the agent factory for creating <c>SshAgent</c> objects.</summary>
	/// <value>The <see cref="ISshAgentFactory"/></value>
	ISshAgentFactory AgentFactory { get; }

	/// <summary>Retrieve the <c>ScheduledExecutorService</c> to be used.</summary>
	/// <value>The <c>ScheduledExecutorService</c>, never <c>null</c></value>
	global::Sharpen.ScheduledExecutorService ScheduledExecutorService { get; }

	/// <summary>
	/// Retrieve the <c>ForwardingFilter</c> to be used by the SSH server. If no filter has been configured (i.e.
	/// this method returns <c>null</c>), then all forwarding requests will be rejected.
	/// </summary>
	/// <value>The <see cref="IForwardingFilter"/> or <c>null</c></value>
	IForwardingFilter ForwardingFilter { get; }

	ITcpForwardingFilter TcpForwardingFilter => ForwardingFilter;

	IAgentForwardingFilter AgentForwardingFilter => ForwardingFilter;

	IX11ForwardingFilter X11ForwardingFilter => ForwardingFilter;

	/// <summary>Retrieve the forwarder factory used to support forwarding.</summary>
	/// <value>The <see cref="IForwarderFactory"/></value>
	IForwarderFactory ForwarderFactory { get; }

	/// <summary>Retrieve the <c>FileSystemFactory</c> to be used to traverse the file system.</summary>
	/// <value>
	/// a valid <see cref="IFileSystemFactory"/> instance or <c>null</c> if file based interactions are not supported
	///         on this server
	/// </value>
	IFileSystemFactory FileSystemFactory { get; }

	/// <summary>Retrieve the list of SSH <c>Service</c> factories.</summary>
	/// <value>a list of named <c>Service</c> factories, never <c>null</c></value>
	List<IServiceFactory> ServiceFactories { get; }

	/// <summary>Retrieve the list of global request handlers.</summary>
	/// <value>a list of named <c>GlobalRequestHandler</c></value>
	List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> GlobalRequestHandlers { get; }

	T ResolveAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return IFactoryManager.ResolveAttribute<T>(this, key);
	}

	/// <typeparam name="T">The generic attribute type</typeparam>
	/// <param name="manager">The <see cref="IFactoryManager"/> - ignored if <c>null</c></param>
	/// <param name="key">The attribute key - never <c>null</c></param>
	/// <returns>Associated value - <c>null</c> if not found</returns>
	public static T ResolveAttribute<T>(IFactoryManager manager, IAttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key");
		return (manager == null) ? default : manager.GetAttribute<T>(key);
	}

	T IAttributeRepository.ResolveAttribute<T>(IAttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
