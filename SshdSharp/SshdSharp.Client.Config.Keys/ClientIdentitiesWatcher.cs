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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IFilePasswordProviderHolder = SshdSharp.Common.Config.Keys.IFilePasswordProviderHolder;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>Watches over a group of files that contains client identities</summary>
public class ClientIdentitiesWatcher : AbstractKeyPairProvider {
	private readonly Collection<IClientIdentityProvider> providers;

	public ClientIdentitiesWatcher(Collection<Path> paths, IClientIdentityLoader loader, IFilePasswordProvider provider) : this(paths, loader, provider, true) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, IClientIdentityLoader loader, IFilePasswordProvider provider, bool strict) : this(paths, IClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<IClientIdentityLoader>(loader, "No client identity loader")), IFilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<IFilePasswordProvider>(provider, "No password provider")), strict) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, IClientIdentityLoaderHolder loader, IFilePasswordProviderHolder provider) : this(paths, loader, provider, true) {
	}

	public ClientIdentitiesWatcher(Collection<Path> paths, IClientIdentityLoaderHolder loader, IFilePasswordProviderHolder provider, bool strict) : this(BuildProviders(paths, loader, provider, strict)) {
	}

	public ClientIdentitiesWatcher(Collection<IClientIdentityProvider> providers) {
		this.providers = providers;
	}

	public override Iterable<KeyPair> LoadKeys(ISessionContext session) {
		return LoadKeys(session, null);
	}

	protected internal virtual Iterable<KeyPair> LoadKeys(ISessionContext session, Predicate<KeyPair> filter) {
		return IClientIdentityProvider.LazyKeysLoader(providers, new FunctionLambda<IClientIdentityProvider, Iterable<KeyPair>>((p) => DoGetKeyPairs(session, p)), filter);
	}

	protected internal virtual Iterable<KeyPair> DoGetKeyPairs(ISessionContext session, IClientIdentityProvider p) {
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

	public static List<IClientIdentityProvider> BuildProviders<T0_>(Collection<T0_> paths, IClientIdentityLoader loader, IFilePasswordProvider provider, bool strict) where T0_ : Path {
		return BuildProviders(paths, IClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<IClientIdentityLoader>(loader, "No client identity loader")), IFilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<IFilePasswordProvider>(provider, "No password provider")), strict);
	}

	public static List<IClientIdentityProvider> BuildProviders<T0_>(Collection<T0_> paths, IClientIdentityLoaderHolder loader, IFilePasswordProviderHolder provider, bool strict) where T0_ : Path {
		if (GenericUtils.IsEmpty(paths)) {
			return Collections.EmptyList<IClientIdentityProvider>();
		}
		return GenericUtils.Map<Path, IClientIdentityProvider>(Collections.ListOf<Path>(paths), new FunctionLambda<Path, IClientIdentityProvider>((p) => new ClientIdentityFileWatcher(p, loader, provider, strict)));
	}
}
