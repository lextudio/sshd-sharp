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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using FilePasswordProviderManager = SshdSharp.Common.Config.Keys.FilePasswordProviderManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using ResourceStreamProvider = SshdSharp.Common.Util.Io.Resource.ResourceStreamProvider;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @param  <R> Type of resource from which the {@link KeyPair} is generated
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractResourceKeyPairProvider<R> : AbstractKeyPairProvider, FilePasswordProviderManager {
	internal global::SshdSharp.Common.Config.Keys.FilePasswordProvider passwordFinder;

	/*
	 * NOTE: the map is case insensitive even for Linux, as it is (very) bad practice to have 2 key files that differ
	 * from one another only in their case...
	 */
	internal readonly Map<string, Iterable<KeyPair>> cacheMap = new TreeMap<string, Iterable<KeyPair>>(Strings.CASE_INSENSITIVE_ORDER);

	protected internal AbstractResourceKeyPairProvider() {
	}

	/* For those who set the password finder of a provider without knowing what it loads its keys from. */
	public virtual global::SshdSharp.Common.Config.Keys.FilePasswordProvider FilePasswordProvider => PasswordFinder;

	public virtual void SetFilePasswordProvider(global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) {
		PasswordFinder = provider;
	}

	public virtual global::SshdSharp.Common.Config.Keys.FilePasswordProvider PasswordFinder {
		get {
			return passwordFinder;
		}
		set {
			this.passwordFinder = value;
		}
	}

	/*
	 * Checks which of the new resources we already loaded and can keep the associated key pair
	 *
	 * @param resources The collection of new resources - can be {@code null}/empty in which case the cache is cleared
	 */
	protected internal virtual void ResetCacheMap<T0_>(Collection<T0_> resources) {
		// if have any cached pairs then see what we can keep from previous load
		Collection<string> toDelete = Collections.EmptySet<string>();
		lock (cacheMap) {
			if (cacheMap.Size() <= 0) {
				return;
				// already empty - nothing to keep
			}
			if (GenericUtils.IsEmpty(resources)) {
				cacheMap.Clear();
				return;
			}
			foreach (object r in resources) {
				string resourceKey = ValidateUtils.HasContent(Objects.ToString(r, null), "No resource key value");
				if (cacheMap.ContainsKey(resourceKey)) {
					continue;
				}
				if (toDelete.IsEmpty()) {
					toDelete = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
				}
				if (!toDelete.Add(resourceKey)) {
					continue;
					// debug breakpoint
				}
			}
			if (GenericUtils.Size(toDelete) > 0) {
				toDelete.ForEach(new ConsumerLambda<string>((arg0) => cacheMap.Remove(arg0)));
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("resetCacheMap({}) removed previous cached keys for {}", resources, toDelete);
		}
	}

	protected internal virtual Iterable<KeyPair> LoadKeys(SessionContext session, Collection<R> resources) {
		if (GenericUtils.IsEmpty(resources)) {
			return Collections.EmptyList<KeyPair>();
		}
		else {
			return new IterableLambda<KeyPair>(() => new AbstractResourceKeyPairProvider<R>.KeyPairIterator(this, session, resources));
		}
	}

	protected internal virtual global::SshdSharp.Common.Util.Io.Resource.IoResource<object> GetIoResource(SessionContext session, R resource) {
		return global::SshdSharp.Common.Util.Io.Resource.IoResource.ForResource(resource);
	}

	protected internal virtual Iterable<KeyPair> DoLoadKeys(SessionContext session, R resource) {
		global::SshdSharp.Common.Util.Io.Resource.IoResource<object> ioResource = ValidateUtils.CheckNotNull<global::SshdSharp.Common.Util.Io.Resource.IoResource<object>>(GetIoResource(session, resource), "No I/O resource available for %s", resource);
		string resourceKey = ValidateUtils.HasContent(ioResource.Name, "No resource string value for %s", resource);
		Iterable<KeyPair> ids;
		lock (cacheMap) {
			// check if lucky enough to have already loaded this file
			ids = cacheMap.Get(resourceKey);
		}
		if (ids != null) {
			if (log.IsTraceEnabled()) {
				log.Trace("doLoadKeys({}) using cached identifiers", resourceKey);
			}
			return ids;
		}
		ids = DoLoadKeys(session, ioResource, resource, PasswordFinder);
		if (ids != null) {
			bool reusedKey;
			lock (cacheMap) {
				// if somebody else beat us to it, use the cached key - just in case file contents changed
				reusedKey = cacheMap.ContainsKey(resourceKey);
				if (reusedKey) {
					ids = cacheMap.Get(resourceKey);
				}
				else {
					cacheMap.Put(resourceKey, ids);
				}
			}
			if (log.IsDebugEnabled()) {
				log.Debug("doLoadKeys({}) {}", resourceKey, reusedKey ? "re-loaded" : "loaded");
			}
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("doLoadKeys({}) no key loaded", resourceKey);
			}
		}
		return ids;
	}

	protected internal virtual Iterable<KeyPair> DoLoadKeys(SessionContext session, NamedResource resourceKey, R resource, global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) {
		using (InputStream inputStream = OpenKeyPairResource(session, resourceKey, resource))
		{
			return DoLoadKeys(session, resourceKey, inputStream, provider);
		}
	}

	protected internal virtual InputStream OpenKeyPairResource(SessionContext session, NamedResource resourceKey, R resource) {
		if (resourceKey is ResourceStreamProvider) {
			return ((ResourceStreamProvider)resourceKey).OpenInputStream();
		}
		throw new StreamCorruptedException("Cannot open resource data for " + resource);
	}

	protected internal virtual Iterable<KeyPair> DoLoadKeys(SessionContext session, NamedResource resourceKey, InputStream inputStream, global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) {
		return SecurityUtils.LoadKeyPairIdentities(session, resourceKey, inputStream, provider);
	}

	public class KeyPairIterator : Iterator<KeyPair> {
		protected internal readonly SessionContext session;

		internal readonly Iterator<R> iterator;

		internal Iterator<KeyPair> currentIdentities;

		internal KeyPair nextKeyPair;

		internal bool nextKeyPairSet;

		protected internal KeyPairIterator(AbstractResourceKeyPairProvider<R> outer_, SessionContext session, Collection<R> resources) {
			this.outer_ = outer_;
			this.session = session;
			this.iterator = resources.Iterator();
		}

		public virtual bool HasNext() {
			return nextKeyPairSet || SetNextObject();
		}

		public virtual KeyPair Next() {
			if (!nextKeyPairSet && !SetNextObject()) {
				throw new NoSuchElementException("Out of files to try");
			}
			nextKeyPairSet = false;
			return nextKeyPair;
		}

		public virtual void Remove() {
			throw new System.NotSupportedException("loadKeys(files) Iterator#remove() N/A");
		}

		internal bool SetNextObject() {
			nextKeyPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
			if (nextKeyPair != null) {
				nextKeyPairSet = true;
				return true;
			}
			while (iterator.HasNext()) {
				R r = iterator.Next();
				try {
					Iterable<KeyPair> ids = outer_.DoLoadKeys(session, r);
					currentIdentities = (ids == null) ? null : ids.Iterator();
					nextKeyPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
				}
				catch (System.Exception e) {
					outer_.Warn("Failed ({}) to load key resource={}: {}", e.GetType().GetSimpleName(), r, e.Message, e);
					nextKeyPair = null;
					continue;
				}
				if (nextKeyPair != null) {
					nextKeyPairSet = true;
					return true;
				}
			}
			return false;
		}

		internal readonly AbstractResourceKeyPairProvider<R> outer_;
	}
}
