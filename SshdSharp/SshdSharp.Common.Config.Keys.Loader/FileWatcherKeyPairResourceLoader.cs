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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;
using NamedResource = SshdSharp.Common.NamedResource;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Tracks a file containing {@link KeyPair}-s an re-loads it whenever a change has been sensed in the monitored file (if
 * it exists)
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class FileWatcherKeyPairResourceLoader : ModifiableFileWatcher, global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader {
	protected internal readonly AtomicReference<Collection<KeyPair>> keysHolder = new AtomicReference<Collection<KeyPair>>(Collections.EmptyList<KeyPair>());

	private global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader delegateLoader;

	public FileWatcherKeyPairResourceLoader(global::Sharpen.Path file, global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader delegateLoader) : this(file, delegateLoader, IoUtils.GetLinkOptions(true)) {
	}

	public FileWatcherKeyPairResourceLoader(global::Sharpen.Path file, global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader delegateLoader, params LinkOption[] options) : base(file, options) {
		this.delegateLoader = Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader>(delegateLoader, "No delegate loader provided");
	}

	public virtual global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader KeyPairResourceLoader {
		get {
			return delegateLoader;
		}
		set {
			this.delegateLoader = Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader>(value, "No delegate loader provided");
		}
	}

	public virtual Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
		Collection<KeyPair> ids = keysHolder.Get();
		if (GenericUtils.IsEmpty(ids) || CheckReloadRequired()) {
			keysHolder.Set(Collections.EmptyList<KeyPair>());
			// mark stale
			if (!Exists()) {
				return keysHolder.Get();
			}
			global::Sharpen.Path path = Path;
			ids = ReloadKeyPairs(session, new PathResource(path), passwordProvider, lines);
			int numKeys = GenericUtils.Size(ids);
			if (log.IsDebugEnabled()) {
				log.Debug("loadKeyPairs({})[{}] reloaded {} keys from {}", session, resourceKey, numKeys, path);
			}
			if (numKeys > 0) {
				keysHolder.Set(ids);
				UpdateReloadAttributes();
			}
		}
		return ids;
	}

	protected internal virtual Collection<KeyPair> ReloadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
		global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader loader = ValidateUtils.CheckNotNull<global::SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader>(KeyPairResourceLoader, "No resource loader for %s", resourceKey.Name);
		return loader.LoadKeyPairs(session, resourceKey, passwordProvider, lines);
	}
}
