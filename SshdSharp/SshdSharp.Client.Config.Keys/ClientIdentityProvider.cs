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
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientIdentityProvider {
	/*
	 * Provides a {@link KeyPair} representing the client identity
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @return                          The client identities - may be {@code null}/empty if no currently available
	 *                                  identity from this provider. <B>Note:</B> the provider may return a
	 *                                  <U>different</U> value every time this method is called - e.g., if it is
	 *                                  (re-)loading contents from a file.
	 * @throws IOException              If failed to load the identity
	 * @throws GeneralSecurityException If failed to parse the identity
	 */
	Iterable<KeyPair> GetClientIdentities(SessionContext session);

	/*
	 * Wraps a {@link KeyPair} into a {@link ClientIdentityProvider} that simply returns this value as it
	 * {@link #getClientIdentities(SessionContext)}.
	 *
	 * @param  kp The {@link KeyPair} instance (including {@code null})
	 * @return    The wrapping provider
	 */
	public static ClientIdentityProvider Of(KeyPair kp) {
		return new ClientIdentityProviderLambda((session) => Collections.SingletonList<KeyPair>(kp));
	}

	internal sealed class Iterable_1 : Iterable<KeyPair> {
		internal Iterable_1(Iterable<ClientIdentityProvider> val_providers, Function<ClientIdentityProvider, Iterable<KeyPair>> val_kpExtractor, Predicate<KeyPair> val_filter) {
			this.val_providers = val_providers;
			this.val_kpExtractor = val_kpExtractor;
			this.val_filter = val_filter;
		}

		public global::Sharpen.Iterator<KeyPair> Iterator() {
			return ClientIdentityProvider.LazyKeysIterator(val_providers.Iterator(), val_kpExtractor, val_filter);
		}

		public override string ToString() {
			return (typeof(ClientIdentityProvider)).GetSimpleName() + "[lazy-iterable]";
		}

		internal readonly Iterable<ClientIdentityProvider> val_providers;

		internal readonly Function<ClientIdentityProvider, Iterable<KeyPair>> val_kpExtractor;

		internal readonly Predicate<KeyPair> val_filter;
	}

	/*
	 * Wraps several {@link ClientIdentityProvider} into a {@link KeyPair} {@link Iterable} that invokes each provider
	 * &quot;lazily&quot; - i.e., only when {@link Iterator#hasNext()} is invoked. This prevents password protected
	 * private keys to be decrypted until they are actually needed.
	 *
	 * @param  providers   The providers - ignored if {@code null}
	 * @param  kpExtractor The (never {@code null}) extractor of the {@link KeyPair} from the
	 *                     {@link ClientIdentityProvider} argument. If returned pair is {@code null} then next provider
	 *                     is queried.
	 * @param  filter      Any further filter to apply on (non-{@code null}) key pairs before returning it as the
	 *                     {@link Iterator#next()} result.
	 * @return             The wrapper {@link Iterable}. <b>Note:</b> a <u>new</u> {@link Iterator} instance is returned
	 *                     on each {@link Iterable#iterator()} call - i.e., any encrypted private key may require the
	 *                     user to re-enter the relevant password. If the default {@code ClientIdentityFileWatcher} is
	 *                     used, this is not a problem since it caches the decoded result (unless the file has changed).
	 */
	public static Iterable<KeyPair> LazyKeysLoader(Iterable<ClientIdentityProvider> providers, Function<ClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		Objects.RequireNonNull<Function<ClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		if (providers == null) {
			return Collections.EmptyList<KeyPair>();
		}
		return new Iterable_1(providers, kpExtractor, filter);
	}

	/*
	 * Wraps several {@link ClientIdentityProvider} into a {@link KeyPair} {@link Iterator} that invokes each provider
	 * &quot;lazily&quot; - i.e., only when {@link Iterator#hasNext()} is invoked. This prevents password protected
	 * private keys to be decrypted until they are actually needed.
	 *
	 * @param  providers   The providers - ignored if {@code null}
	 * @param  kpExtractor The (never {@code null}) extractor of the {@link KeyPair} from the
	 *                     {@link ClientIdentityProvider} argument. If returned pair is {@code null} then next provider
	 *                     is queried.
	 * @param  filter      Any further filter to apply on (non-{@code null}) key pairs before returning it as the
	 *                     {@link Iterator#next()} result.
	 * @return             The wrapper {@link Iterator}
	 */
	public static Iterator<KeyPair> LazyKeysIterator(Iterator<ClientIdentityProvider> providers, Function<ClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		Objects.RequireNonNull<Function<ClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		return (providers == null) ? Collections.EmptyIterator<KeyPair>() : new LazyClientIdentityIterator(providers, kpExtractor, filter);
	}
}

public sealed class ClientIdentityProviderLambda(System.Func<SessionContext, Iterable<KeyPair>> body) : ClientIdentityProvider {
	public Iterable<KeyPair> GetClientIdentities(SessionContext a0) {
		return body(a0);
	}
}
