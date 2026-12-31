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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IFilePasswordProviderHolder = SshdSharp.Common.Config.Keys.IFilePasswordProviderHolder;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>TODO Add javadoc</summary>
public class LazyClientKeyIdentityProvider : IKeyIdentityProvider, IClientIdentityLoaderHolder, IFilePasswordProviderHolder {
	private readonly IClientIdentityLoader clientIdentityLoader;

	private readonly Collection<INamedResource> locations;

	private readonly IFilePasswordProvider passwordProvider;

	private readonly bool ignoreNonExisting;

	public LazyClientKeyIdentityProvider(IClientIdentityLoader loader, Collection<INamedResource> locations, IFilePasswordProvider passwordProvider, bool ignoreNonExisting) {
		this.clientIdentityLoader = Objects.RequireNonNull<IClientIdentityLoader>(loader, "No client identity loader provided");
		this.locations = locations;
		this.passwordProvider = passwordProvider;
		this.ignoreNonExisting = ignoreNonExisting;
	}

	public virtual IClientIdentityLoader ClientIdentityLoader => clientIdentityLoader;

	public virtual Collection<INamedResource> Locations => locations;

	public virtual IFilePasswordProvider FilePasswordProvider => passwordProvider;

	public virtual bool IsIgnoreNonExisting => ignoreNonExisting;

	internal sealed class Iterator_1 : Iterator<KeyPair> {
		internal Iterator_1(LazyClientKeyIdentityProvider outer_, Collection<INamedResource> val_locs, ISessionContext val_session) {
			this.outer_ = outer_;
			this.val_locs = val_locs;
			this.val_session = val_session;
			Init_();
		}

		internal Iterator<INamedResource> iter;

		internal Iterator<KeyPair> currentIdentities;

		internal KeyPair currentPair;

		internal bool finished;

		public bool HasNext() {
			if (finished) {
				return false;
			}
			currentPair = IKeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
			if (currentPair != null) {
				return true;
			}
			while (iter.HasNext()) {
				INamedResource l = iter.Next();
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
				currentPair = IKeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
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

		internal readonly Collection<INamedResource> val_locs;

		internal readonly ISessionContext val_session;

		internal readonly LazyClientKeyIdentityProvider outer_;
	}

	public virtual Iterable<KeyPair> LoadKeys(ISessionContext session) {
		Collection<INamedResource> locs = Locations;
		if (GenericUtils.IsEmpty(locs)) {
			return Collections.EmptyList<KeyPair>();
		}
		return new IterableLambda<KeyPair>(() => new Iterator_1(this, locs, session));
	}

	protected internal virtual Iterable<KeyPair> LoadClientIdentities(ISessionContext session, INamedResource location) {
		IClientIdentityLoader loader = ClientIdentityLoader;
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
