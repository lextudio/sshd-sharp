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
using AgentForwardingFilter = SshdSharp.Server.Forward.AgentForwardingFilter;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelListenerManager = SshdSharp.Common.Channel.ChannelListenerManager;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using FileSystemFactory = SshdSharp.Common.File.FileSystemFactory;
using ForwarderFactory = SshdSharp.Common.Forward.ForwarderFactory;
using ForwardingFilter = SshdSharp.Server.Forward.ForwardingFilter;
using IoServiceEventListenerManager = SshdSharp.Common.Io.IoServiceEventListenerManager;
using IoServiceFactory = SshdSharp.Common.Io.IoServiceFactory;
using KexFactoryManager = SshdSharp.Common.Kex.KexFactoryManager;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using ReservedSessionMessagesManager = SshdSharp.Common.Session.ReservedSessionMessagesManager;
using SessionDisconnectHandlerManager = SshdSharp.Common.Session.SessionDisconnectHandlerManager;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;
using SessionListenerManager = SshdSharp.Common.Session.SessionListenerManager;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using TcpForwardingFilter = SshdSharp.Server.Forward.TcpForwardingFilter;
using UnknownChannelReferenceHandlerManager = SshdSharp.Common.Session.UnknownChannelReferenceHandlerManager;
using X11ForwardingFilter = SshdSharp.Server.Forward.X11ForwardingFilter;

/*
 * This interface allows retrieving all the <code>NamedFactory</code> used in the SSH protocol.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface FactoryManager : KexFactoryManager, SessionListenerManager, ReservedSessionMessagesManager, SessionDisconnectHandlerManager, ChannelListenerManager, ChannelStreamWriterResolverManager, UnknownChannelReferenceHandlerManager, PortForwardingEventListenerManager, IoServiceEventListenerManager, AttributeStore, SessionHeartbeatController {
	/*
	 * The default {@code REPORTED_VERSION} of {@link FactoryManager#getVersion()} if the built-in version information
	 * cannot be accessed
	 */
	public const string DEFAULT_VERSION = "SSHD-UNKNOWN";

	/*
	 * An upper case string identifying the version of the software used on client or server side. This version includes
	 * the name and version of the software and usually looks like this: <code>SSHD-CORE-1.0</code>
	 *
	 * @return the version of the software
	 */
	string GetVersion();

	IoServiceFactory GetIoServiceFactory();

	/*
	 * Retrieve the <code>Random</code> factory to be used.
	 *
	 * @return The <code>Random</code> factory, never {@code null}
	 */
	Factory<global::SshdSharp.Common.Random.Random> GetRandomFactory();

	/*
	 * Retrieve the list of named factories for <code>Channel</code> objects.
	 *
	 * @return A list of {@link ChannelFactory}-ies, never {@code null}
	 */
	List<ChannelFactory> GetChannelFactories();

	/*
	 * Retrieve the agent factory for creating <code>SshAgent</code> objects.
	 *
	 * @return The {@link SshAgentFactory}
	 */
	SshAgentFactory GetAgentFactory();

	/*
	 * Retrieve the <code>ScheduledExecutorService</code> to be used.
	 *
	 * @return The {@link ScheduledExecutorService}, never {@code null}
	 */
	ScheduledExecutorService GetScheduledExecutorService();

	/*
	 * Retrieve the <code>ForwardingFilter</code> to be used by the SSH server. If no filter has been configured (i.e.
	 * this method returns {@code null}), then all forwarding requests will be rejected.
	 *
	 * @return The {@link ForwardingFilter} or {@code null}
	 */
	ForwardingFilter GetForwardingFilter();

	TcpForwardingFilter GetTcpForwardingFilter() {
		return GetForwardingFilter();
	}

	AgentForwardingFilter GetAgentForwardingFilter() {
		return GetForwardingFilter();
	}

	X11ForwardingFilter GetX11ForwardingFilter() {
		return GetForwardingFilter();
	}

	/*
	 * Retrieve the forwarder factory used to support forwarding.
	 *
	 * @return The {@link ForwarderFactory}
	 */
	ForwarderFactory GetForwarderFactory();

	/*
	 * Retrieve the <code>FileSystemFactory</code> to be used to traverse the file system.
	 *
	 * @return a valid {@link FileSystemFactory} instance or {@code null} if file based interactions are not supported
	 *         on this server
	 */
	FileSystemFactory GetFileSystemFactory();

	/*
	 * Retrieve the list of SSH <code>Service</code> factories.
	 *
	 * @return a list of named <code>Service</code> factories, never {@code null}
	 */
	List<ServiceFactory> GetServiceFactories();

	/*
	 * Retrieve the list of global request handlers.
	 *
	 * @return a list of named <code>GlobalRequestHandler</code>
	 */
	List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> GetGlobalRequestHandlers();

	T ResolveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return FactoryManager.ResolveAttribute<T>(this, key);
	}

	/*
	 * @param  <T>     The generic attribute type
	 * @param  manager The {@link FactoryManager} - ignored if {@code null}
	 * @param  key     The attribute key - never {@code null}
	 * @return         Associated value - {@code null} if not found
	 */
	public static T ResolveAttribute<T>(FactoryManager manager, AttributeRepository.AttributeKey<T> key) {
		Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key");
		return (manager == null) ? default : manager.GetAttribute<T>(key);
	}

	T AttributeRepository.ResolveAttribute<T>(AttributeRepository.AttributeKey<T> a0) {
		return ResolveAttribute(a0);
	}
}
