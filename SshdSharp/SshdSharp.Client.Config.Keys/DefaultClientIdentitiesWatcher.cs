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
namespace SshdSharp.Client.Config.Keys;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using FilePasswordProviderHolder = SshdSharp.Common.Config.Keys.FilePasswordProviderHolder;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultClientIdentitiesWatcher : BuiltinClientIdentitiesWatcher {
	public DefaultClientIdentitiesWatcher(ClientIdentityLoader loader, FilePasswordProvider provider) : this(loader, provider, true) {
	}

	public DefaultClientIdentitiesWatcher(ClientIdentityLoader loader, FilePasswordProvider provider, bool strict) : this(true, loader, provider, strict) {
	}

	public DefaultClientIdentitiesWatcher(bool supportedOnly, ClientIdentityLoader loader, FilePasswordProvider provider, bool strict) : this(supportedOnly, ClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<ClientIdentityLoader>(loader, "No client identity loader")), FilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<FilePasswordProvider>(provider, "No password provider")), strict) {
	}

	public DefaultClientIdentitiesWatcher(ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider) : this(loader, provider, true) {
	}

	public DefaultClientIdentitiesWatcher(ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider, bool strict) : this(true, loader, provider, strict) {
	}

	public DefaultClientIdentitiesWatcher(bool supportedOnly, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider, bool strict) : base(PublicKeyEntry.GetDefaultKeysFolderPath(), supportedOnly, loader, provider, strict) {
	}

	public static List<Path> GetDefaultBuiltinIdentitiesPaths() {
		return BuiltinClientIdentitiesWatcher.GetDefaultBuiltinIdentitiesPaths(PublicKeyEntry.GetDefaultKeysFolderPath());
	}
}
