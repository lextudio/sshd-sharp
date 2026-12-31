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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using MappedKeyPairProvider = SshdSharp.Common.Keyprovider.MappedKeyPairProvider;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class IdentityUtils {
	private IdentityUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <param name="prefix">The file name prefix - ignored if <c>null</c>/empty</param>
	/// <param name="type">The identity type - ignored if <c>null</c>/empty</param>
	/// <param name="suffix">The file name suffix - ignored if <c>null</c>/empty</param>
	/// <returns>The identity file name or <c>null</c> if no name</returns>
	public static string GetIdentityFileName(string prefix, string type, string suffix) {
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			return null;
		}
		else {
			return GenericUtils.TrimToEmpty(prefix) + type.ToLowerCase() + GenericUtils.TrimToEmpty(suffix);
		}
	}

	/// <param name="ids">
	/// A <c>Map</c> of the loaded identities where key=the identity type, value=the matching
	///                       <c>KeyPair</c> - ignored if <c>null</c>/empty
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <returns>
	/// A <c>KeyPair</c> for the identities - <c>null</c> if no identities available (e.g., after
	///                       filtering unsupported ones)
	/// </returns>
	/// <seealso cref="BuiltinIdentities"/>
	public static IKeyPairProvider CreateKeyPairProvider(Map<string, KeyPair> ids, bool supportedOnly) {
		if (MapEntryUtils.IsEmpty(ids)) {
			return null;
		}
		Map<string, KeyPair> pairsMap = new TreeMap<string, KeyPair>(Strings.CASE_INSENSITIVE_ORDER);
		ids.ForEach(new BiConsumerLambda<string, KeyPair>((type, kp) => {
			BuiltinIdentities id = BuiltinIdentities.FromName(type);
			if (id == null) {
				id = BuiltinIdentities.FromKeyPair(kp);
			}
			if (supportedOnly && ((id == null) || (!id.IsSupported))) {
				return;
			}
			string keyType = KeyUtils.GetKeyType(kp);
			if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
				return;
			}
			KeyPair prev = pairsMap.Put(keyType, kp);
			if (prev != null) {
				return;
				// less of an offense if 2 pairs mapped to same key type
			}
		}));
		if (MapEntryUtils.IsEmpty(pairsMap)) {
			return null;
		}
		else {
			return new MappedKeyPairProvider(pairsMap);
		}
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="paths">
	/// A <c>Map</c> of the identities where key=identity type (case
	///                                  insensitive), value=the <c>Path</c> of file with the identity key
	/// </param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>OpenOption</c>s to use when reading the key data</param>
	/// <returns>
	/// A <c>NavigableMap</c> of the identities where key=identity type (case
	///                                  insensitive), value=the <c>KeyPair</c> of the identity
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static NavigableMap<string, KeyPair> LoadIdentities<T0_>(ISessionContext session, Map<string, T0_> paths, IFilePasswordProvider provider, params OpenOption[] options) where T0_ : Path {
		if (MapEntryUtils.IsEmpty(paths)) {
			return Collections.EmptyNavigableMap<string, KeyPair>();
		}
		NavigableMap<string, KeyPair> ids = new TreeMap<string, KeyPair>(Strings.CASE_INSENSITIVE_ORDER);
		// Cannot use forEach because the potential for IOExceptions being thrown
		foreach (var pe in paths.EntrySet()) {
			string type = pe.GetKey();
			Path path = pe.GetValue();
			PathResource location = new PathResource(path, options);
			Iterable<KeyPair> pairs;
			using (InputStream inputStream = location.OpenInputStream())
			{
				pairs = SecurityUtils.LoadKeyPairIdentities(session, location, inputStream, provider);
			}
			if (pairs == null) {
				continue;
			}
			foreach (KeyPair kp in pairs) {
				KeyPair prev = ids.Put(type, kp);
				ValidateUtils.CheckTrue(prev == null, "Multiple keys for type=%s due to %s", type, path);
			}
		}
		return ids;
	}
}
