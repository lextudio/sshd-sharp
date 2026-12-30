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
using ClientIdentityLoaderManager = SshdSharp.Client.Config.Keys.ClientIdentityLoaderManager;
using ClientProxyConnectorHolder = SshdSharp.Client.Session.ClientProxyConnectorHolder;
using ClientSessionCreator = SshdSharp.Client.Session.ClientSessionCreator;
using FactoryManager = SshdSharp.Common.FactoryManager;
using FilePasswordProviderManager = SshdSharp.Common.Config.Keys.FilePasswordProviderManager;
using HostConfigEntryResolver = SshdSharp.Client.Config.Hosts.HostConfigEntryResolver;

/*
 * The <code>ClientFactoryManager</code> enable the retrieval of additional configuration needed specifically for the
 * client side.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientFactoryManager : FactoryManager, ClientSessionCreator, ClientProxyConnectorHolder, FilePasswordProviderManager, ClientIdentityLoaderManager, ClientAuthenticationManager {
	/*
	 * @return The {@link HostConfigEntryResolver} to use in order to resolve the effective session parameters - never
	 *         {@code null}
	 */
	HostConfigEntryResolver GetHostConfigEntryResolver();

	void SetHostConfigEntryResolver(HostConfigEntryResolver resolver);
}
