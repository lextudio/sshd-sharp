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
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;

/*
 * Wraps several {@link ClientIdentityProvider} into a {@link KeyPair} {@link Iterator} that invokes each provider
 * &quot;lazily&quot; - i.e., only when {@link Iterator#hasNext()} is invoked. This prevents password protected private
 * keys to be decrypted until they are actually needed.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LazyClientIdentityIterator : Iterator<KeyPair> {
	protected internal bool finished;

	protected internal Iterator<KeyPair> currentIdentities;

	protected internal KeyPair currentPair;

	private readonly Iterator<ClientIdentityProvider> providers;

	private readonly Function<ClientIdentityProvider, Iterable<KeyPair>> kpExtractor;

	private readonly Predicate<KeyPair> filter;

	/*
	 * @param providers   The providers - ignored if {@code null}
	 * @param kpExtractor The (never {@code null}) extractor of the {@link KeyPair} from the
	 *                    {@link ClientIdentityProvider} argument. If returned pair is {@code null} then next provider
	 *                    is queried.
	 * @param filter      Any further filter to apply on (non-{@code null}) key pairs before returning it as the
	 *                    {@link Iterator#next()} result.
	 */
	public LazyClientIdentityIterator(Iterator<ClientIdentityProvider> providers, Function<ClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		this.providers = providers;
		this.kpExtractor = Objects.RequireNonNull<Function<ClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		this.filter = filter;
	}

	public virtual Iterator<ClientIdentityProvider> GetProviders() {
		return providers;
	}

	public virtual Function<ClientIdentityProvider, Iterable<KeyPair>> GetIdentitiesExtractor() {
		return kpExtractor;
	}

	public virtual Predicate<KeyPair> GetFilter() {
		return filter;
	}

	public virtual bool HasNext() {
		if (finished) {
			return false;
		}
		Iterator<ClientIdentityProvider> provs = GetProviders();
		if (provs == null) {
			finished = true;
			return false;
		}
		currentPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
		if (currentPair != null) {
			return true;
		}
		Function<ClientIdentityProvider, Iterable<KeyPair>> x = GetIdentitiesExtractor();
		Predicate<KeyPair> f = GetFilter();
		while (provs.HasNext()) {
			ClientIdentityProvider p = provs.Next();
			if (p == null) {
				continue;
			}
			Iterable<KeyPair> ids = x.Apply(p);
			currentIdentities = (ids == null) ? null : ids.Iterator();
			currentPair = KeyIdentityProvider.ExhaustCurrentIdentities(currentIdentities);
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
		return (typeof(ClientIdentityProvider)).GetSimpleName() + "[lazy-iterator]";
	}
}
