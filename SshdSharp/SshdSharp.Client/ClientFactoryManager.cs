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
namespace SshdSharp.Client;

using Sharpen;
using IClientIdentityLoaderManager = SshdSharp.Client.Config.Keys.IClientIdentityLoaderManager;
using IClientProxyConnectorHolder = SshdSharp.Client.Session.IClientProxyConnectorHolder;
using IClientSessionCreator = SshdSharp.Client.Session.IClientSessionCreator;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFilePasswordProviderManager = SshdSharp.Common.Config.Keys.IFilePasswordProviderManager;
using IHostConfigEntryResolver = SshdSharp.Client.Config.Hosts.IHostConfigEntryResolver;

/// <summary>
/// The <c>ClientFactoryManager</c> enable the retrieval of additional configuration needed specifically for the
/// client side.
/// </summary>
[Sharpen.JavaName("ClientFactoryManager")]
public interface IClientFactoryManager : IFactoryManager, IClientSessionCreator, IClientProxyConnectorHolder, IFilePasswordProviderManager, IClientIdentityLoaderManager, IClientAuthenticationManager {
	/// <summary>
	/// The <see cref="IHostConfigEntryResolver"/> to use in order to resolve the effective session parameters - never
	///         <c>null</c>
	/// </summary>
	/// <value>
	/// The <see cref="IHostConfigEntryResolver"/> to use in order to resolve the effective session parameters - never
	///         <c>null</c>
	/// </value>
	IHostConfigEntryResolver HostConfigEntryResolver { get; set; }
}
