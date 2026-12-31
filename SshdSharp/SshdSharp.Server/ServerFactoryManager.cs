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
namespace SshdSharp.Server;

using Sharpen;
using FactoryManager = SshdSharp.Common.FactoryManager;
using ServerProxyAcceptorHolder = SshdSharp.Server.Session.ServerProxyAcceptorHolder;
using SubsystemFactory = SshdSharp.Server.Subsystem.SubsystemFactory;

/// <summary>
/// The <c>ServerFactoryManager</c> enable the retrieval of additional configuration needed specifically for the
/// server side.
/// </summary>
public interface ServerFactoryManager : FactoryManager, ServerProxyAcceptorHolder, ServerAuthenticationManager {
	/// <summary>
	/// Retrieve the <see cref="global::SshdSharp.Server.Shell.ShellFactory"/> object to be used to create shells.
	/// </summary>
	/// <value>
	/// a valid <see cref="global::SshdSharp.Server.Shell.ShellFactory"/> object or <c>null</c> if shells are not supported on this server
	/// </value>
	global::SshdSharp.Server.Shell.ShellFactory ShellFactory { get; }

	/// <summary>Retrieve the <c>CommandFactory</c> to be used to process commands requests.</summary>
	/// <value>
	/// A valid <see cref="global::SshdSharp.Server.Command.CommandFactory"/> object or <c>null</c> if commands are not supported on this server
	/// </value>
	global::SshdSharp.Server.Command.CommandFactory CommandFactory { get; }

	/// <summary>
	/// Retrieve the list of named factories for <c>CommandFactory.Command</c> to be used to create subsystems.
	/// </summary>
	/// <value>
	/// a list of named <see cref="SubsystemFactory"/>-ies or <c>null</c>/empty if subsystems are not supported on
	///         this server
	/// </value>
	List<SubsystemFactory> SubsystemFactories { get; }
}
