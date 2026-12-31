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
using BuiltinIdentities = SshdSharp.Common.Config.Keys.BuiltinIdentities;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IFilePasswordProviderHolder = SshdSharp.Common.Config.Keys.IFilePasswordProviderHolder;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

public class BuiltinClientIdentitiesWatcher : ClientIdentitiesWatcher {
	private readonly bool supportedOnly;

	public BuiltinClientIdentitiesWatcher(Path keysFolder, bool supportedOnly, IClientIdentityLoader loader, IFilePasswordProvider provider, bool strict) : this(keysFolder, INamedResource.GetNameList<BuiltinIdentities>(BuiltinIdentities.VALUES), supportedOnly, loader, provider, strict) {
	}

	public BuiltinClientIdentitiesWatcher(Path keysFolder, Collection<string> ids, bool supportedOnly, IClientIdentityLoader loader, IFilePasswordProvider provider, bool strict) : this(keysFolder, ids, supportedOnly, IClientIdentityLoaderHolder.LoaderHolderOf(Objects.RequireNonNull<IClientIdentityLoader>(loader, "No client identity loader")), IFilePasswordProviderHolder.ProviderHolderOf(Objects.RequireNonNull<IFilePasswordProvider>(provider, "No password provider")), strict) {
	}

	public BuiltinClientIdentitiesWatcher(Path keysFolder, bool supportedOnly, IClientIdentityLoaderHolder loader, IFilePasswordProviderHolder provider, bool strict) : this(keysFolder, INamedResource.GetNameList<BuiltinIdentities>(BuiltinIdentities.VALUES), supportedOnly, loader, provider, strict) {
	}

	public BuiltinClientIdentitiesWatcher(Path keysFolder, Collection<string> ids, bool supportedOnly, IClientIdentityLoaderHolder loader, IFilePasswordProviderHolder provider, bool strict) : base(GetBuiltinIdentitiesPaths(keysFolder, ids), loader, provider, strict) {
		this.supportedOnly = supportedOnly;
	}

	public bool IsSupportedOnly => supportedOnly;

	public override Iterable<KeyPair> LoadKeys(ISessionContext session) {
		return IsSupportedOnly ? LoadKeys(session, new PredicateLambda<KeyPair>((p) => IsSupported(session, p))) : base.LoadKeys(session);
	}

	protected internal virtual bool IsSupported(ISessionContext session, KeyPair kp) {
		BuiltinIdentities id = BuiltinIdentities.FromKeyPair(kp);
		if ((id != null) && id.IsSupported) {
			return true;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("loadKeys - remove unsupported identity={}, key-type={}, key={}", id, KeyUtils.GetKeyType(kp), KeyUtils.GetFingerPrint(kp.GetPublic()));
		}
		return false;
	}

	public static List<Path> GetDefaultBuiltinIdentitiesPaths(Path keysFolder) {
		return GetBuiltinIdentitiesPaths(keysFolder, INamedResource.GetNameList<BuiltinIdentities>(BuiltinIdentities.VALUES));
	}

	public static List<Path> GetBuiltinIdentitiesPaths(Path keysFolder, Collection<string> ids) {
		Objects.RequireNonNull<Path>(keysFolder, "No keys folder");
		if (GenericUtils.IsEmpty(ids)) {
			return Collections.EmptyList<Path>();
		}
		List<Path> paths = new ArrayList<Path>(ids.Size());
		foreach (string id in ids) {
			string fileName = ClientIdentity.GetIdentityFileName(id);
			paths.Add(keysFolder.Resolve(fileName));
		}
		return paths;
	}
}
