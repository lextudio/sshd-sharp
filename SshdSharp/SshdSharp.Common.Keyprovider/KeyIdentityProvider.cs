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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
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

	/*
	 * An &quot;empty&quot; implementation of {@link KeyIdentityProvider} that returns an empty group of key pairs
	 */
	public static readonly KeyIdentityProvider EMPTY_KEYS_PROVIDER = new KeyIdentityProvider_1();

	/*
	 * Load available keys.
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @throws IOException              If failed to read/parse the keys data
	 * @throws GeneralSecurityException If failed to generate the keys
	 * @return                          an {@link Iterable} instance of available keys - ignored if {@code null}
	 */
	Iterable<KeyPair> LoadKeys(SessionContext session);

	/*
	 * @param  provider The {@link KeyIdentityProvider} instance to verify
	 * @return          {@code true} if instance is {@code null} or the {@link #EMPTY_KEYS_PROVIDER}
	 */
	public static bool IsEmpty(KeyIdentityProvider provider) {
		return (provider == null) || global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<KeyIdentityProvider>(provider, KeyIdentityProvider.EMPTY_KEYS_PROVIDER);
	}

	/*
	 * <P>
	 * Creates a &quot;unified&quot; {@link KeyIdentityProvider} out of 2 possible ones as follows:
	 * </P>
	 * </BR>
	 * <UL>
	 * <LI>If both are {@code null} then return {@code null}.</LI>
	 * <LI>If either one is {@code null}/{@link #EMPTY_KEYS_PROVIDER empty} then use the non-{@code null} one.</LI>
	 * <LI>If both are the same instance then use the instance.</U>
	 * <LI>Otherwise, returns a wrapper that groups both providers.</LI>
	 * </UL>
	 *
	 * @param  identities The registered key pair identities
	 * @param  keys       The extra available key pairs
	 * @return            The resolved provider
	 * @see               #multiProvider(KeyIdentityProvider...)
	 */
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

	/*
	 * Wraps a group of {@link KeyIdentityProvider} into a single one
	 *
	 * @param  providers The providers - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_KEYS_PROVIDER})
	 * @return           The wrapping provider
	 * @see              #multiProvider(Collection)
	 */
	public static KeyIdentityProvider MultiProvider(params KeyIdentityProvider[] providers) {
		return KeyIdentityProvider.MultiProvider(GenericUtils.AsList<KeyIdentityProvider>(providers));
	}

	/*
	 * Wraps a group of {@link KeyIdentityProvider} into a single one
	 *
	 * @param  providers The providers - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_KEYS_PROVIDER})
	 * @return           The wrapping provider
	 * @see              MultiKeyIdentityProvider
	 */
	public static KeyIdentityProvider MultiProvider(Collection<KeyIdentityProvider> providers) {
		int numProviders = GenericUtils.Size(providers);
		if (numProviders <= 0) {
			return KeyIdentityProvider.EMPTY_KEYS_PROVIDER;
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

	/*
	 * Wraps a group of {@link KeyIdentityProvider} into an {@link Iterable} of {@link KeyPair}s
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool or session unknown).
	 * @param  providers The group of providers - ignored if {@code null}/empty (i.e., returns an empty iterable
	 *                   instance)
	 * @return           The wrapping iterable
	 */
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

	/*
	 * Wraps a group of {@link KeyPair}s into a {@link KeyIdentityProvider}
	 *
	 * @param  pairs The key pairs - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_KEYS_PROVIDER}).
	 * @return       The provider wrapper
	 */
	public static KeyIdentityProvider WrapKeyPairs(params KeyPair[] pairs) {
		return KeyIdentityProvider.WrapKeyPairs(GenericUtils.AsList<KeyPair>(pairs));
	}

	/*
	 * Wraps a group of {@link KeyPair}s into a {@link KeyIdentityProvider}
	 *
	 * @param  pairs The key pairs {@link Iterable} - ignored if {@code null} (i.e., returns
	 *               {@link #EMPTY_KEYS_PROVIDER}).
	 * @return       The provider wrapper
	 */
	public static KeyIdentityProvider WrapKeyPairs(Iterable<KeyPair> pairs) {
		return (pairs == null) ? KeyIdentityProvider.EMPTY_KEYS_PROVIDER : new KeyIdentityProviderLambda((session) => pairs);
	}

	/*
	 * Attempts to find the first non-{@code null} {@link KeyPair}
	 *
	 * @param  ids The {@link Iterator} - ignored if {@code null} or no next element available
	 * @return     The first non-{@code null} key pair found in the iterator - {@code null} if all elements exhausted
	 *             without such an entry
	 */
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
