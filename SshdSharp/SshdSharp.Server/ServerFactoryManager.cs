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
using ICommandFactory = SshdSharp.Server.Command.ICommandFactory;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IServerProxyAcceptorHolder = SshdSharp.Server.Session.IServerProxyAcceptorHolder;
using IShellFactory = SshdSharp.Server.Shell.IShellFactory;
using ISubsystemFactory = SshdSharp.Server.Subsystem.ISubsystemFactory;

/// <summary>
/// The <c>ServerFactoryManager</c> enable the retrieval of additional configuration needed specifically for the
/// server side.
/// </summary>
[Sharpen.JavaName("ServerFactoryManager")]
public interface IServerFactoryManager : IFactoryManager, IServerProxyAcceptorHolder, IServerAuthenticationManager {
	/// <summary>Retrieve the <see cref="IShellFactory"/> object to be used to create shells.</summary>
	/// <value>
	/// a valid <see cref="IShellFactory"/> object or <c>null</c> if shells are not supported on this server
	/// </value>
	IShellFactory ShellFactory { get; }

	/// <summary>Retrieve the <c>CommandFactory</c> to be used to process commands requests.</summary>
	/// <value>
	/// A valid <see cref="ICommandFactory"/> object or <c>null</c> if commands are not supported on this server
	/// </value>
	ICommandFactory CommandFactory { get; }

	/// <summary>
	/// Retrieve the list of named factories for <c>CommandFactory.Command</c> to be used to create subsystems.
	/// </summary>
	/// <value>
	/// a list of named <see cref="ISubsystemFactory"/>-ies or <c>null</c>/empty if subsystems are not supported on
	///         this server
	/// </value>
	List<ISubsystemFactory> SubsystemFactories { get; }
}
