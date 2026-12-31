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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

public interface KeyIdentityProvider {
	internal sealed class KeyIdentityProvider_1 : KeyIdentityProvider {
		internal KeyIdentityProvider_1() {
		}

		public Iterable<KeyPair> LoadKeys(SessionContext session) {
			return Collections.EmptyList<KeyPair>();
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/// <summary>
	/// An &quot;empty&quot; implementation of <see cref="KeyIdentityProvider"/> that returns an empty group of key pairs
	/// </summary>
	[Sharpen.JavaName("EMPTY_KEYS_PROVIDER")] public static readonly KeyIdentityProvider EmptyKeysProvider = new KeyIdentityProvider_1();

	/// <summary>Load available keys.</summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to read/parse the keys data</exception>
	/// <returns>an <c>Iterable</c> instance of available keys - ignored if <c>null</c></returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	Iterable<KeyPair> LoadKeys(SessionContext session);

	/// <param name="provider">The <see cref="KeyIdentityProvider"/> instance to verify</param>
	/// <returns>
	/// <c>true</c> if instance is <c>null</c> or the <see cref="KeyIdentityProvider.EmptyKeysProvider"/>
	/// </returns>
	public static bool IsEmpty(KeyIdentityProvider provider) {
		return (provider == null) || global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<KeyIdentityProvider>(provider, KeyIdentityProvider.EmptyKeysProvider);
	}

	/// <summary>
	/// Creates a &quot;unified&quot; <see cref="KeyIdentityProvider"/> out of 2 possible ones as follows:
	/// </summary>
	/// <param name="identities">The registered key pair identities</param>
	/// <param name="keys">The extra available key pairs</param>
	/// <returns>The resolved provider</returns>
	/// <seealso cref="KeyIdentityProvider.MultiProvider"/>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If both are <c>null</c> then return <c>null</c>.</description></item>
	/// <item><description>If either one is <c>null</c>/<see cref="KeyIdentityProvider.EmptyKeysProvider">empty</see> then use the non-<c>null</c> one.</description></item>
	/// <item><description>If both are the same instance then use the instance.
	/// </description></item><item><description>Otherwise, returns a wrapper that groups both providers.</description></item>
	/// </list>
	/// </remarks>
	public static KeyIdentityProvider ResolveKeyIdentityProvider(KeyIdentityProvider identities, KeyIdentityProvider keys) {
		if (KeyIdentityProvider.IsEmpty(keys) || global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<KeyIdentityProvider>(identities, keys)) {
			// Prefer EMPTY over null
			return (identities == null) ? keys : identities;
		}
		else if (KeyIdentityProvider.IsEmpty(identities)) {
			return keys;
		}
		else {
			return KeyIdentityProvider.MultiProvider(identities, keys);
		}
	}

	/// <summary>Wraps a group of <see cref="KeyIdentityProvider"/> into a single one</summary>
	/// <param name="providers">
	/// The providers - ignored if <c>null</c>/empty (i.e., returns <see cref="KeyIdentityProvider.EmptyKeysProvider"/>)
	/// </param>
	/// <returns>The wrapping provider</returns>
	/// <seealso cref="KeyIdentityProvider.MultiProvider"/>
	public static KeyIdentityProvider MultiProvider(params KeyIdentityProvider[] providers) {
		return KeyIdentityProvider.MultiProvider(GenericUtils.AsList<KeyIdentityProvider>(providers));
	}

	/// <summary>Wraps a group of <see cref="KeyIdentityProvider"/> into a single one</summary>
	/// <param name="providers">
	/// The providers - ignored if <c>null</c>/empty (i.e., returns <see cref="KeyIdentityProvider.EmptyKeysProvider"/>)
	/// </param>
	/// <returns>The wrapping provider</returns>
	/// <seealso cref="MultiKeyIdentityProvider"/>
	public static KeyIdentityProvider MultiProvider(Collection<KeyIdentityProvider> providers) {
		int numProviders = GenericUtils.Size(providers);
		if (numProviders <= 0) {
			return KeyIdentityProvider.EmptyKeysProvider;
		}
		else if (numProviders == 1) {
			return GenericUtils.Head<KeyIdentityProvider>(providers);
		}
		else {
			return new MultiKeyIdentityProvider(providers);
		}
	}

	internal sealed class Iterable_2 : Iterable<KeyPair> {
		internal Iterable_2(SessionContext val_session, Collection<KeyIdentityProvider> val_providers) {
			this.val_session = val_session;
			this.val_providers = val_providers;
		}

		public global::Sharpen.Iterator<KeyPair> Iterator() {
			return new MultiKeyIdentityIterator(val_session, val_providers);
		}

		public override string ToString() {
			return (typeof(Iterable<object>)).GetSimpleName() + "[of(providers)]";
		}

		internal readonly SessionContext val_session;

		internal readonly Collection<KeyIdentityProvider> val_providers;
	}

	/// <summary>
	/// Wraps a group of <see cref="KeyIdentityProvider"/> into an <c>Iterable</c> of <c>KeyPair</c>s
	/// </summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="providers">
	/// The group of providers - ignored if <c>null</c>/empty (i.e., returns an empty iterable
	///                   instance)
	/// </param>
	/// <returns>The wrapping iterable</returns>
	public static Iterable<KeyPair> IterableOf(SessionContext session, Collection<KeyIdentityProvider> providers) {
		int numProviders = GenericUtils.Size(providers);
		if (numProviders <= 0) {
			return Collections.EmptyList<KeyPair>();
		}
		else if (numProviders == 1) {
			KeyIdentityProvider p = GenericUtils.Head<KeyIdentityProvider>(providers);
			try {
				return p.LoadKeys(session);
			}
			catch (System.IO.IOException e) {
				throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
			}
			catch (GeneralSecurityException e) {
				throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
			}
		}
		else {
			return new Iterable_2(session, providers);
		}
	}

	/// <summary>Wraps a group of <c>KeyPair</c>s into a <see cref="KeyIdentityProvider"/></summary>
	/// <param name="pairs">
	/// The key pairs - ignored if <c>null</c>/empty (i.e., returns <see cref="KeyIdentityProvider.EmptyKeysProvider"/>).
	/// </param>
	/// <returns>The provider wrapper</returns>
	public static KeyIdentityProvider WrapKeyPairs(params KeyPair[] pairs) {
		return KeyIdentityProvider.WrapKeyPairs(GenericUtils.AsList<KeyPair>(pairs));
	}

	/// <summary>Wraps a group of <c>KeyPair</c>s into a <see cref="KeyIdentityProvider"/></summary>
	/// <param name="pairs">
	/// The key pairs <c>Iterable</c> - ignored if <c>null</c> (i.e., returns
	///               <see cref="KeyIdentityProvider.EmptyKeysProvider"/>).
	/// </param>
	/// <returns>The provider wrapper</returns>
	public static KeyIdentityProvider WrapKeyPairs(Iterable<KeyPair> pairs) {
		return (pairs == null) ? KeyIdentityProvider.EmptyKeysProvider : new KeyIdentityProviderLambda((session) => pairs);
	}

	/// <summary>Attempts to find the first non-<c>null</c> <c>KeyPair</c></summary>
	/// <param name="ids">The <c>Iterator</c> - ignored if <c>null</c> or no next element available</param>
	/// <returns>
	/// The first non-<c>null</c> key pair found in the iterator - <c>null</c> if all elements exhausted
	///             without such an entry
	/// </returns>
	public static KeyPair ExhaustCurrentIdentities(Iterator<KeyPair> ids) {
		while ((ids != null) && ids.HasNext()) {
			KeyPair kp = ids.Next();
			if (kp != null) {
				return kp;
			}
		}
		return null;
	}
}

public sealed class KeyIdentityProviderLambda(System.Func<SessionContext, Iterable<KeyPair>> body) : KeyIdentityProvider {
	public Iterable<KeyPair> LoadKeys(SessionContext a0) {
		return body(a0);
	}
}
