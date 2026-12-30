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
using AbstractKeyPairProvider = SshdSharp.Common.Keyprovider.AbstractKeyPairProvider;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using FilePasswordProviderHolder = SshdSharp.Common.Config.Keys.FilePasswordProviderHolder;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Watches over a group of files that contains client identities
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClientIdentitiesWatcher : AbstractKeyPairProvider {
	private readonly Collection<ClientIdentityProvider> providers;

	public ClientIdentitiesWatcher(Collection<Path> paths, ClientIdentityLoader loader, FilePasswordProvider provider) : this(paths, loader, provider, true) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, ClientIdentityLoader loader, FilePasswordProvider provider, bool strict) : this(paths, ClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<ClientIdentityLoader>(loader, "No client identity loader")), FilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<FilePasswordProvider>(provider, "No password provider")), strict) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider) : this(paths, loader, provider, true) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider, bool strict) : this(BuildProviders(paths, loader, provider, strict)) {
	}

	public ClientIdentitiesWatcher(Collection<ClientIdentityProvider> providers) {
		this.providers = providers;
	}

	public override Iterable<KeyPair> LoadKeys(SessionContext session) {
		return LoadKeys(session, null);
	}

	protected internal virtual Iterable<KeyPair> LoadKeys(SessionContext session, Predicate<KeyPair> filter) {
		return ClientIdentityProvider.LazyKeysLoader(providers, new FunctionLambda<ClientIdentityProvider, Iterable<KeyPair>>((p) => DoGetKeyPairs(session, p)), filter);
	}

	protected internal virtual Iterable<KeyPair> DoGetKeyPairs(SessionContext session, ClientIdentityProvider p) {
		try {
			Iterable<KeyPair> kp = p.GetClientIdentities(session);
			if (kp == null) {
				if (log.IsDebugEnabled()) {
					log.Debug("loadKeys({}) no key loaded", p);
				}
			}
			return kp;
		}
		catch (System.Exception e) {
			Warn("loadKeys({}) failed ({}) to load key: {}", p, e.GetType().GetSimpleName(), e.Message, e);
			return null;
		}
	}

	public static List<ClientIdentityProvider> BuildProviders<T0_>(Collection<T0_> paths, ClientIdentityLoader loader, FilePasswordProvider provider, bool strict) where T0_ : Path {
		return BuildProviders(paths, ClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<ClientIdentityLoader>(loader, "No client identity loader")), FilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<FilePasswordProvider>(provider, "No password provider")), strict);
	}

	public static List<ClientIdentityProvider> BuildProviders<T0_>(Collection<T0_> paths, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider, bool strict) where T0_ : Path {
		if (GenericUtils.IsEmpty(paths)) {
			return Collections.EmptyList<ClientIdentityProvider>();
		}
		return GenericUtils.Map<Path, ClientIdentityProvider>(Collections.ListOf<Path>(paths), new FunctionLambda<Path, ClientIdentityProvider>((p) => new ClientIdentityFileWatcher(p, loader, provider, strict)));
	}
}
