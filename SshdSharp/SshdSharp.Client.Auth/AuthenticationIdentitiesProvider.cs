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
namespace SshdSharp.Client.Auth;

using Sharpen;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using IPasswordIdentityProvider = SshdSharp.Client.Auth.Password.IPasswordIdentityProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

[Sharpen.JavaName("AuthenticationIdentitiesProvider")]
public interface IAuthenticationIdentitiesProvider : IKeyIdentityProvider, IPasswordIdentityProvider {
	/// <summary>
	/// Compares 2 password identities - returns zero ONLY if both compared objects are <c>String</c>s and equal
	/// to each other
	/// </summary>
	[Sharpen.JavaName("PASSWORD_IDENTITY_COMPARATOR")] public static readonly Comparator<object> PasswordIdentityComparator = new ComparatorLambda<object>((o1, o2) => {
		if (!(o1 is string) || !(o2 is string)) {
			return -1;
		}
		else {
			return ((string)o1).CompareToOrdinal((string)o2);
		}
	});

	/// <summary>
	/// Compares 2 <c>KeyPair</c> identities - returns zero ONLY if both compared objects are <c>KeyPair</c>s
	/// and equal to each other
	/// </summary>
	[Sharpen.JavaName("KEYPAIR_IDENTITY_COMPARATOR")] public static readonly Comparator<object> KeypairIdentityComparator = new ComparatorLambda<object>((o1, o2) => {
		if ((!(o1 is KeyPair)) || (!(o2 is KeyPair))) {
			return -1;
		}
		else if (KeyUtils.CompareKeyPairs((KeyPair)o1, (KeyPair)o2)) {
			return 0;
		}
		else {
			return 1;
		}
	});

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <returns>All the currently available identities - passwords, keys, etc...</returns>
	/// <exception cref="System.IO.IOException">If failed to load the identities</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If some security issue with the identities (e.g., keys)
	/// </remarks>
	Iterable<object> LoadIdentities(ISessionContext session);

	public static int FindIdentityIndex<T0_>(List<T0_> identities, Comparator<object> comp, object target) {
		for (int index = 0; index < identities.Size(); index++) {
			object value = identities.Get(index);
			if (comp.Compare(value, target) == 0) {
				return index;
			}
		}
		return -1;
	}

	internal sealed class AuthenticationIdentitiesProvider_1 : IAuthenticationIdentitiesProvider {
		internal AuthenticationIdentitiesProvider_1(Iterable<object> val_identities) {
			this.val_identities = val_identities;
		}

		public Iterable<KeyPair> LoadKeys(ISessionContext session) {
			return global::SshdSharp.Common.Util.Helper.LazyMatchingTypeIterable.LazySelectMatchingTypes<KeyPair>(val_identities, typeof(KeyPair));
		}

		public Iterable<string> LoadPasswords(ISessionContext session) {
			return global::SshdSharp.Common.Util.Helper.LazyMatchingTypeIterable.LazySelectMatchingTypes<string>(val_identities, typeof(string));
		}

		public Iterable<object> LoadIdentities(ISessionContext session) {
			return global::SshdSharp.Common.Util.Helper.LazyMatchingTypeIterable.LazySelectMatchingTypes<object>(val_identities, typeof(object));
		}

		internal readonly Iterable<object> val_identities;
	}

	/// <param name="identities">The <c>Iterable</c> identities - OK if <c>null</c>/empty</param>
	/// <returns>An <see cref="IAuthenticationIdentitiesProvider"/> wrapping the identities</returns>
	public static IAuthenticationIdentitiesProvider WrapIdentities(Iterable<object> identities) {
		return new AuthenticationIdentitiesProvider_1(identities);
	}
}
