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
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("ClientIdentityProvider")]
public interface IClientIdentityProvider {
	/// <summary>Provides a <c>KeyPair</c> representing the client identity</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <returns>
	/// The client identities - may be <c>null</c>/empty if no currently available
	///                                  identity from this provider. Note: the provider may return a
	///                                  different value every time this method is called - e.g., if it is
	///                                  (re-)loading contents from a file.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to load the identity</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to parse the identity</remarks>
	Iterable<KeyPair> GetClientIdentities(ISessionContext session);

	/// <summary>
	/// Wraps a <c>KeyPair</c> into a <see cref="IClientIdentityProvider"/> that simply returns this value as it
	/// <see cref="IClientIdentityProvider.GetClientIdentities"/>.
	/// </summary>
	/// <param name="kp">The <c>KeyPair</c> instance (including <c>null</c>)</param>
	/// <returns>The wrapping provider</returns>
	public static IClientIdentityProvider Of(KeyPair kp) {
		return new ClientIdentityProviderLambda((session) => Collections.SingletonList<KeyPair>(kp));
	}

	internal sealed class Iterable_1 : Iterable<KeyPair> {
		internal Iterable_1(Iterable<IClientIdentityProvider> val_providers, Function<IClientIdentityProvider, Iterable<KeyPair>> val_kpExtractor, Predicate<KeyPair> val_filter) {
			this.val_providers = val_providers;
			this.val_kpExtractor = val_kpExtractor;
			this.val_filter = val_filter;
		}

		public global::Sharpen.Iterator<KeyPair> Iterator() {
			return IClientIdentityProvider.LazyKeysIterator(val_providers.Iterator(), val_kpExtractor, val_filter);
		}

		public override string ToString() {
			return (typeof(IClientIdentityProvider)).GetSimpleName() + "[lazy-iterable]";
		}

		internal readonly Iterable<IClientIdentityProvider> val_providers;

		internal readonly Function<IClientIdentityProvider, Iterable<KeyPair>> val_kpExtractor;

		internal readonly Predicate<KeyPair> val_filter;
	}

	/// <summary>
	/// Wraps several <see cref="IClientIdentityProvider"/> into a <c>KeyPair</c> <c>Iterable</c> that invokes each provider
	/// &quot;lazily&quot; - i.e., only when <c>Iterator.hasNext()</c> is invoked. This prevents password protected
	/// private keys to be decrypted until they are actually needed.
	/// </summary>
	/// <param name="providers">The providers - ignored if <c>null</c></param>
	/// <param name="kpExtractor">
	/// The (never <c>null</c>) extractor of the <c>KeyPair</c> from the
	///                     <see cref="IClientIdentityProvider"/> argument. If returned pair is <c>null</c> then next provider
	///                     is queried.
	/// </param>
	/// <param name="filter">
	/// Any further filter to apply on (non-<c>null</c>) key pairs before returning it as the
	///                     <c>Iterator.next()</c> result.
	/// </param>
	/// <returns>
	/// The wrapper <c>Iterable</c>. Note: a new <c>Iterator</c> instance is returned
	///                     on each <c>Iterable.iterator()</c> call - i.e., any encrypted private key may require the
	///                     user to re-enter the relevant password. If the default <c>ClientIdentityFileWatcher</c> is
	///                     used, this is not a problem since it caches the decoded result (unless the file has changed).
	/// </returns>
	public static Iterable<KeyPair> LazyKeysLoader(Iterable<IClientIdentityProvider> providers, Function<IClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		Objects.RequireNonNull<Function<IClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		if (providers == null) {
			return Collections.EmptyList<KeyPair>();
		}
		return new Iterable_1(providers, kpExtractor, filter);
	}

	/// <summary>
	/// Wraps several <see cref="IClientIdentityProvider"/> into a <c>KeyPair</c> <c>Iterator</c> that invokes each provider
	/// &quot;lazily&quot; - i.e., only when <c>Iterator.hasNext()</c> is invoked. This prevents password protected
	/// private keys to be decrypted until they are actually needed.
	/// </summary>
	/// <param name="providers">The providers - ignored if <c>null</c></param>
	/// <param name="kpExtractor">
	/// The (never <c>null</c>) extractor of the <c>KeyPair</c> from the
	///                     <see cref="IClientIdentityProvider"/> argument. If returned pair is <c>null</c> then next provider
	///                     is queried.
	/// </param>
	/// <param name="filter">
	/// Any further filter to apply on (non-<c>null</c>) key pairs before returning it as the
	///                     <c>Iterator.next()</c> result.
	/// </param>
	/// <returns>The wrapper <c>Iterator</c></returns>
	public static Iterator<KeyPair> LazyKeysIterator(Iterator<IClientIdentityProvider> providers, Function<IClientIdentityProvider, Iterable<KeyPair>> kpExtractor, Predicate<KeyPair> filter) {
		Objects.RequireNonNull<Function<IClientIdentityProvider, Iterable<KeyPair>>>(kpExtractor, "No key pair extractor provided");
		return (providers == null) ? Collections.EmptyIterator<KeyPair>() : new LazyClientIdentityIterator(providers, kpExtractor, filter);
	}
}

public sealed class ClientIdentityProviderLambda(System.Func<ISessionContext, Iterable<KeyPair>> body) : IClientIdentityProvider {
	public Iterable<KeyPair> GetClientIdentities(ISessionContext a0) {
		return body(a0);
	}
}
