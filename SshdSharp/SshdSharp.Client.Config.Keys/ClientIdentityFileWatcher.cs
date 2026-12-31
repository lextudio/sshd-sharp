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
using FilePasswordProviderHolder = SshdSharp.Common.Config.Keys.FilePasswordProviderHolder;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * A {@link ClientIdentityProvider} that watches a given key file re-loading its contents if it is ever modified,
 * deleted or (re-)created
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClientIdentityFileWatcher : ModifiableFileWatcher, ClientIdentityProvider, ClientIdentityLoaderHolder, FilePasswordProviderHolder {
	private readonly AtomicReference<Iterable<KeyPair>> identitiesHolder = new AtomicReference<Iterable<KeyPair>>(null);

	private readonly ClientIdentityLoaderHolder loaderHolder;

	private readonly FilePasswordProviderHolder providerHolder;

	private readonly bool strict;

	public ClientIdentityFileWatcher(global::Sharpen.Path path, global::SshdSharp.Client.Config.Keys.ClientIdentityLoader loader, global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) : this(path, loader, provider, true) {
	}

	public ClientIdentityFileWatcher(global::Sharpen.Path path, global::SshdSharp.Client.Config.Keys.ClientIdentityLoader loader, global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider, bool strict) : this(path, ClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<global::SshdSharp.Client.Config.Keys.ClientIdentityLoader>(loader, "No client identity loader")), FilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.FilePasswordProvider>(provider, "No password provider")), strict) {
	}

	public ClientIdentityFileWatcher(global::Sharpen.Path path, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider) : this(path, loader, provider, true) {
	}

	public ClientIdentityFileWatcher(global::Sharpen.Path path, ClientIdentityLoaderHolder loader, FilePasswordProviderHolder provider, bool strict) : base(path) {
		this.loaderHolder = Objects.RequireNonNull<ClientIdentityLoaderHolder>(loader, "No client identity loader");
		this.providerHolder = Objects.RequireNonNull<FilePasswordProviderHolder>(provider, "No password provider");
		this.strict = strict;
	}

	public virtual bool IsStrict => strict;

	public virtual global::SshdSharp.Client.Config.Keys.ClientIdentityLoader ClientIdentityLoader => loaderHolder.ClientIdentityLoader;

	public virtual global::SshdSharp.Common.Config.Keys.FilePasswordProvider FilePasswordProvider => providerHolder.FilePasswordProvider;

	public virtual Iterable<KeyPair> GetClientIdentities(SessionContext session) {
		if (!CheckReloadRequired()) {
			return identitiesHolder.Get();
		}
		identitiesHolder.Set(null);
		// start fresh
		global::Sharpen.Path path = Path;
		if (!Exists()) {
			return identitiesHolder.Get();
		}
		Iterable<KeyPair> kp = ReloadClientIdentities(session, path);
		UpdateReloadAttributes();
		identitiesHolder.Set(kp);
		return kp;
	}

	protected internal virtual Iterable<KeyPair> ReloadClientIdentities(SessionContext session, global::Sharpen.Path path) {
		if (IsStrict) {
			Map.Entry<string, object> violation = KeyUtils.ValidateStrictKeyFilePermissions(path, IoUtils.EMPTY_LINK_OPTIONS);
			if (violation != null) {
				if (log.IsDebugEnabled()) {
					log.Debug("reloadClientIdentity({}) ignore due to {}", path, violation.GetKey());
				}
				return null;
			}
		}
		PathResource location = new PathResource(path);
		global::SshdSharp.Client.Config.Keys.ClientIdentityLoader idLoader = Objects.RequireNonNull<global::SshdSharp.Client.Config.Keys.ClientIdentityLoader>(ClientIdentityLoader, "No client identity loader");
		if (idLoader.IsValidLocation(location)) {
			Iterable<KeyPair> ids = idLoader.LoadClientIdentities(session, location, FilePasswordProvider);
			if (log.IsTraceEnabled()) {
				if (ids == null) {
					log.Trace("reloadClientIdentity({}) no keys loaded", location);
				}
				else {
					foreach (KeyPair kp in ids) {
						PublicKey key = (kp == null) ? null : kp.GetPublic();
						if (key != null) {
							log.Trace("reloadClientIdentity({}) loaded {}-{}", location, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
						}
					}
				}
			}
			return ids;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("reloadClientIdentity({}) invalid location", location);
		}
		return null;
	}
}
