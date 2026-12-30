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
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using MappedKeyPairProvider = SshdSharp.Common.Keyprovider.MappedKeyPairProvider;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class IdentityUtils {
	private IdentityUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * @param  prefix The file name prefix - ignored if {@code null}/empty
	 * @param  type   The identity type - ignored if {@code null}/empty
	 * @param  suffix The file name suffix - ignored if {@code null}/empty
	 * @return        The identity file name or {@code null} if no name
	 */
	public static string GetIdentityFileName(string prefix, string type, string suffix) {
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			return null;
		}
		else {
			return GenericUtils.TrimToEmpty(prefix) + type.ToLowerCase() + GenericUtils.TrimToEmpty(suffix);
		}
	}

	/*
	 * @param  ids           A {@link Map} of the loaded identities where key=the identity type, value=the matching
	 *                       {@link KeyPair} - ignored if {@code null}/empty
	 * @param  supportedOnly If {@code true} then ignore identities that are not supported internally
	 * @return               A {@link KeyPair} for the identities - {@code null} if no identities available (e.g., after
	 *                       filtering unsupported ones)
	 * @see                  BuiltinIdentities
	 */
	public static KeyPairProvider CreateKeyPairProvider(Map<string, KeyPair> ids, bool supportedOnly) {
		if (MapEntryUtils.IsEmpty(ids)) {
			return null;
		}
		Map<string, KeyPair> pairsMap = new TreeMap<string, KeyPair>(Strings.CASE_INSENSITIVE_ORDER);
		ids.ForEach(new BiConsumerLambda<string, KeyPair>((type, kp) => {
			BuiltinIdentities id = BuiltinIdentities.FromName(type);
			if (id == null) {
				id = BuiltinIdentities.FromKeyPair(kp);
			}
			if (supportedOnly && ((id == null) || (!id.IsSupported()))) {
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

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  paths                    A {@link Map} of the identities where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link Path} of file with the identity key
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link OpenOption}s to use when reading the key data
	 * @return                          A {@link NavigableMap} of the identities where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link KeyPair} of the identity
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 */
	public static NavigableMap<string, KeyPair> LoadIdentities<T0_>(SessionContext session, Map<string, T0_> paths, FilePasswordProvider provider, params OpenOption[] options) where T0_ : Path {
		if (MapEntryUtils.IsEmpty(paths)) {
			return Collections.EmptyNavigableMap<string, KeyPair>();
		}
		NavigableMap<string, KeyPair> ids = new TreeMap<string, KeyPair>(Strings.CASE_INSENSITIVE_ORDER);
		// Cannot use forEach because the potential for IOExceptions being thrown
		foreach (Map.Entry<string, Path> pe in paths.EntrySet()) {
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
