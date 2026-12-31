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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LazyClientKeyIdentityProvider : KeyIdentityProvider, ClientIdentityLoaderHolder, FilePasswordProviderHolder {
	private readonly global::SshdSharp.Client.Config.Keys.ClientIdentityLoader clientIdentityLoader;

	private readonly Collection<NamedResource> locations;

	private readonly global::SshdSharp.Common.Config.Keys.FilePasswordProvider passwordProvider;

	private readonly bool ignoreNonExisting;

	public LazyClientKeyIdentityProvider(global::SshdSharp.Client.Config.Keys.ClientIdentityLoader loader, Collection<NamedResource> locations, global::SshdSharp.Common.Config.Keys.FilePasswordProvider passwordProvider, bool ignoreNonExisting) {
		this.clientIdentityLoader = Objects.RequireNonNull<global::SshdSharp.Client.Config.Keys.ClientIdentityLoader>(loader, "No client identity loader provided");
		this.locations = locations;
		this.passwordProvider = passwordProvider;
		this.ignoreNonExisting = ignoreNonExisting;
	}

	public virtual global::SshdSharp.Client.Config.Keys.ClientIdentityLoader ClientIdentityLoader => clientIdentityLoader;

	public virtual Collection<NamedResource> Locations => locations;

	public virtual global::SshdSharp.Common.Config.Keys.FilePasswordProvider FilePasswordProvider => passwordProvider;

	public virtual bool IsIgnoreNonExisting => ignoreNonExisting;

	internal sealed class Iterator_1 : Iterator<KeyPair> {
		internal Iterator_1(LazyClientKeyIdentityProvider outer_, Collection<NamedResource> val_locs, SessionContext val_session) {
			this.outer_ = outer_;
			this.val_locs = val_locs;
			this.val_session = val_session;
			Init_();
		}

		internal Iterator<NamedResource> iter;

		internal Iterator<KeyPair> currentIdentities;

		internal KeyPair currentPair;

		internal bool finished;

		public bool HasNext() {
			if (finished) {
				return false;
			}
			currentPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
			if (currentPair != null) {
				return true;
			}
			while (iter.HasNext()) {
				NamedResource l = iter.Next();
				Iterable<KeyPair> ids;
				try {
					ids = outer_.LoadClientIdentities(val_session, l);
				}
				catch (System.IO.IOException e) {
					throw new System.InvalidOperationException("Failed (" + e.GetType().GetSimpleName() + ")" + " to load key from " + l.Name + ": " + e.Message, e);
				}
				catch (GeneralSecurityException e) {
					throw new System.InvalidOperationException("Failed (" + e.GetType().GetSimpleName() + ")" + " to load key from " + l.Name + ": " + e.Message, e);
				}
				currentIdentities = (ids == null) ? null : ids.Iterator();
				currentPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
				if (currentPair != null) {
					return true;
				}
			}
			finished = true;
			return false;
		}

		public KeyPair Next() {
			if (finished) {
				throw new NoSuchElementException("All identities have been exhausted");
			}
			if (currentPair == null) {
				throw new System.InvalidOperationException("'next()' called without asking 'hasNext()'");
			}
			KeyPair kp = currentPair;
			currentPair = null;
			return kp;
		}

		public override string ToString() {
			return (typeof(Iterator<object>)).GetSimpleName() + "[" + (typeof(LazyClientKeyIdentityProvider)).GetSimpleName() + "]";
		}

		private void Init_() {
			iter = val_locs.Iterator();
		}

		internal readonly Collection<NamedResource> val_locs;

		internal readonly SessionContext val_session;

		internal readonly LazyClientKeyIdentityProvider outer_;
	}

	public virtual Iterable<KeyPair> LoadKeys(SessionContext session) {
		Collection<NamedResource> locs = Locations;
		if (GenericUtils.IsEmpty(locs)) {
			return Collections.EmptyList<KeyPair>();
		}
		return new IterableLambda<KeyPair>(() => new Iterator_1(this, locs, session));
	}

	protected internal virtual Iterable<KeyPair> LoadClientIdentities(SessionContext session, NamedResource location) {
		global::SshdSharp.Client.Config.Keys.ClientIdentityLoader loader = ClientIdentityLoader;
		bool ignoreInvalid = IsIgnoreNonExisting;
		try {
			if (!loader.IsValidLocation(location)) {
				if (ignoreInvalid) {
					return null;
				}
				throw new System.IO.FileNotFoundException("Invalid identity location: " + location.Name);
			}
		}
		catch (System.IO.IOException e) {
			if (ignoreInvalid) {
				return null;
			}
			throw e;
		}
		return loader.LoadClientIdentities(session, location, FilePasswordProvider);
	}
}
