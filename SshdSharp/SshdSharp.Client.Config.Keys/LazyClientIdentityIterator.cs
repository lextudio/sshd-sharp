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
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;

/// <summary>
/// Wraps several <see cref="IClientIdentityProvider"/> into a <c>KeyPair</c> <c>Iterator</c> that invokes each provider
/// &quot;lazily&quot; - i.e., only when <c>Iterator.hasNext()</c> is invoked. This prevents password protected private
/// keys to be decrypted until they are actually needed.
/// </summary>
public class LazyClientIdentityIterator : Iterator<KeyPair> {
	protected internal bool finished;

	protected internal Iterator<KeyPair> currentIdentities;

	protected internal KeyPair currentPair;

	private readonly Iterator<IClientIdentityProvider> providers;

	private readonly Function<IClientIdentityProvider, Iterable<KeyPair>> kpExtractor;

	private readonly Predicate<KeyPair> filter;

	/// <param name="providers">The providers - ignored if <c>null</c></param>
	/// <param name="kpExtractor">
	/// The (never <c>null</c>) extractor of the <c>KeyPair</c> from the
	///                    <see cref="IClientIdentityProvider"/> argument. If returned pair is <c>null</c> then next provider
	///                    is queried.
	/// </param>
	/// <param name="filter">
	/// Any further filter to apply on (non-<c>null</c>) key pairs before returning it as the
	///                    <c>Iterator.next()</c> result.
	/// </param>
	public LazyClientIdentityIterator(Iterator<IClientIdentityProvider> providers, Function<IClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		this.providers = providers;
		this.kpExtractor = Objects.RequireNonNull<Function<IClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		this.filter = filter;
	}

	public virtual Iterator<IClientIdentityProvider> Providers => providers;

	public virtual Function<IClientIdentityProvider, Iterable<KeyPair>> IdentitiesExtractor => kpExtractor;

	public virtual Predicate<KeyPair> Filter => filter;

	public virtual bool HasNext() {
		if (finished) {
			return false;
		}
		Iterator<IClientIdentityProvider> provs = Providers;
		if (provs == null) {
			finished = true;
			return false;
		}
		currentPair = IKeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
		if (currentPair != null) {
			return true;
		}
		Function<IClientIdentityProvider, Iterable<KeyPair>> x = IdentitiesExtractor;
		Predicate<KeyPair> f = Filter;
		while (provs.HasNext()) {
			IClientIdentityProvider p = provs.Next();
			if (p == null) {
				continue;
			}
			Iterable<KeyPair> ids = x.Apply(p);
			currentIdentities = (ids == null) ? null : ids.Iterator();
			currentPair = IKeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
			if (currentPair == null) {
				continue;
			}
			if ((f != null) && (!f.Test(currentPair))) {
				continue;
			}
			return true;
		}
		finished = true;
		return false;
	}

	public virtual KeyPair Next() {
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
		return (typeof(IClientIdentityProvider)).GetSimpleName() + "[lazy-iterator]";
	}
}
