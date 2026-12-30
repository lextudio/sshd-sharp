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
namespace SshdSharp.Common.Signature;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SignatureFactory : global::SshdSharp.Common.BuiltinFactory<Signature> {
	/*
	 * ECC signature types in ascending order of preference (i.e., most preferred 1st)
	 */
	public static readonly List<string> ECC_SIGNATURE_TYPE_PREFERENCES = Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyPairProvider.ECDSA_SHA2_NISTP521, KeyPairProvider.ECDSA_SHA2_NISTP384, KeyPairProvider.ECDSA_SHA2_NISTP256));

	/*
	 * RSA signature types in ascending order of preference (i.e., most preferred 1st)
	 */
	public static readonly List<string> RSA_SIGNATURE_TYPE_PREFERENCES = Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS, KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS, KeyPairProvider.SSH_RSA));

	/*
	 * @param  provided  The provided signature key types
	 * @param  factories The available signature factories
	 * @return           A {@link List} of the matching available factories names that are also listed as provided ones
	 *                   - in the same <U>order</U> of preference as they appear in the available listing. May be empty
	 *                   if no provided signature key types, or no available ones or no match found.
	 * @see              #resolveSignatureFactoryNamesProposal(Iterable, Collection)
	 */
	public static List<string> ResolveSignatureFactoriesProposal<T0_>(Iterable<string> provided, Collection<T0_> factories) where T0_ : class, global::SshdSharp.Common.NamedFactory<Signature> {
		return SignatureFactory.ResolveSignatureFactoryNamesProposal(provided, NamedResource.GetNameList<global::SshdSharp.Common.NamedFactory<Signature>>(factories));
	}

	/*
	 * @param  provided  The provided signature key types
	 * @param  available The available signature factories names
	 * @return           A {@link List} of the matching available factories names that are also listed as provided ones
	 *                   - in the same <U>order</U> of preference as they appear in the available listing. May be empty
	 *                   if no provided signature key types, or no available ones or no match found.
	 */
	public static List<string> ResolveSignatureFactoryNamesProposal(Iterable<string> provided, Collection<string> available) {
		if ((provided == null) || GenericUtils.IsEmpty(available)) {
			return Collections.EmptyList<string>();
		}
		Set<string> providedKeys = new HashSet<string>();
		foreach (string providedType in provided) {
			Collection<string> equivTypes = KeyUtils.GetAllEquivalentKeyTypes(providedType);
			providedKeys.AddAll(equivTypes);
		}
		if (GenericUtils.IsEmpty(providedKeys)) {
			return Collections.EmptyList<string>();
		}
		// We want to preserve the original available order as it indicates the preference
		List<string> supported = new ArrayList<string>(available);
		for (int index = 0; index < supported.Size(); index++) {
			string kt = supported.Get(index);
			if (!providedKeys.Contains(kt)) {
				supported.Remove(index);
				index--;
				// compensate for auto-increment
			}
		}
		return supported;
	}

	// returns -1 or > size() if append to end
	public static int ResolvePreferredSignaturePosition<T0_>(List<T0_> factories, global::SshdSharp.Common.NamedFactory<Signature> factory) where T0_ : class, global::SshdSharp.Common.NamedFactory<Signature> {
		if (GenericUtils.IsEmpty(factories)) {
			return -1;
			// just add it to the end
		}
		string name = factory.GetName();
		if (KeyPairProvider.SSH_RSA.EqualsIgnoreCase(name)) {
			return -1;
		}
		int pos = SignatureFactory.RSA_SIGNATURE_TYPE_PREFERENCES.IndexOf(name);
		if (pos >= 0) {
			Map<string, int?> posMap = new TreeMap<string, int?>(Strings.CASE_INSENSITIVE_ORDER);
			for (int index = 0, count = factories.Size(); index < count; index++) {
				global::SshdSharp.Common.NamedFactory<Signature> f = factories.Get(index);
				string keyType = f.GetName();
				string canonicalName = KeyUtils.GetCanonicalKeyType(keyType);
				if (!KeyPairProvider.SSH_RSA.EqualsIgnoreCase(canonicalName)) {
					continue;
					// debug breakpoint
				}
				posMap.Put(keyType, index);
			}
			return SignatureFactory.ResolvePreferredSignaturePosition(SignatureFactory.RSA_SIGNATURE_TYPE_PREFERENCES, pos, posMap);
		}
		pos = SignatureFactory.ECC_SIGNATURE_TYPE_PREFERENCES.IndexOf(name);
		if (pos >= 0) {
			Map<string, int?> posMap = new TreeMap<string, int?>(Strings.CASE_INSENSITIVE_ORDER);
			for (int index = 0, count = factories.Size(); index < count; index++) {
				global::SshdSharp.Common.NamedFactory<Signature> f = factories.Get(index);
				string keyType = f.GetName();
				if (!SignatureFactory.ECC_SIGNATURE_TYPE_PREFERENCES.Contains(keyType)) {
					continue;
					// debug breakpoint
				}
				posMap.Put(keyType, index);
			}
			return SignatureFactory.ResolvePreferredSignaturePosition(SignatureFactory.ECC_SIGNATURE_TYPE_PREFERENCES, pos, posMap);
		}
		return -1;
		// no special preference - stick it as last
	}

	public static int ResolvePreferredSignaturePosition(List<string> preferredOrder, int prefValue, Map<string, int?> posMap) {
		if (GenericUtils.IsEmpty(preferredOrder) || (prefValue < 0) || MapEntryUtils.IsEmpty(posMap)) {
			return -1;
		}
		int posValue = -1;
		foreach (Map.Entry<string, int?> pe in posMap.EntrySet()) {
			string name = pe.GetKey();
			int order = preferredOrder.IndexOf(name);
			if (order < 0) {
				continue;
				// should not happen, but tolerate
			}
			int? curIndex = pe.GetValue();
			int resIndex;
			if (order < prefValue) {
				resIndex = curIndex.IntValue() + 1;
			}
			else if (order > prefValue) {
				resIndex = curIndex.IntValue();
				// by using same index we insert in front of it in effect
			}
			else {
				continue;
				// should not happen, but tolerate
			}
			// Preferred factories should be as close as possible to the beginning of the list
			if ((posValue < 0) || (resIndex < posValue)) {
				posValue = resIndex;
			}
		}
		return posValue;
	}

	public static global::SshdSharp.Common.NamedFactory<Signature> ResolveSignatureFactory<T0_>(string keyType, Collection<T0_> factories) where T0_ : class, global::SshdSharp.Common.NamedFactory<Signature> {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType)) || GenericUtils.IsEmpty(factories)) {
			return null;
		}
		Collection<string> aliases = KeyUtils.GetAllEquivalentKeyTypes(keyType);
		if (GenericUtils.IsEmpty(aliases)) {
			return NamedResource.FindByName<global::SshdSharp.Common.NamedFactory<Signature>>(keyType, Strings.CASE_INSENSITIVE_ORDER, factories);
		}
		else {
			return NamedResource.FindFirstMatchByName<global::SshdSharp.Common.NamedFactory<Signature>>(aliases, Strings.CASE_INSENSITIVE_ORDER, factories);
		}
	}

	/*
	 * @param  pubKey                  The intended {@link PublicKey} - ignored if {@code null}
	 * @param  algo                    The intended signature algorithm - if {@code null}/empty and multiple signatures
	 *                                 available for the key type then a default will be used. Otherwise, it is
	 *                                 validated to make sure it matches the public key type
	 * @return                         The {@link Signature} factory or {@code null} if no match found
	 * @throws InvalidKeySpecException If specified algorithm does not match the selected public key
	 */
	public static global::SshdSharp.Common.NamedFactory<Signature> ResolveSignatureFactoryByPublicKey(PublicKey pubKey, string algo) {
		if (pubKey == null) {
			return null;
		}
		global::SshdSharp.Common.NamedFactory<Signature> factory = null;
		if (pubKey is DSAPublicKey) {
			factory = BuiltinSignatures.dsa;
		}
		else if (pubKey is ECPublicKey) {
			ECPublicKey ecKey = (ECPublicKey)pubKey;
			factory = BuiltinSignatures.GetFactoryByCurveSize(ecKey.GetParams());
		}
		else if (pubKey is RSAPublicKey) {
			// SSHD-1104 take into account key aliases
			if (GenericUtils.IsEmpty(Strings.Chars(algo))) {
				factory = BuiltinSignatures.rsa;
			}
			else if (algo.Contains("rsa")) {
				factory = BuiltinSignatures.FromFactoryName(algo);
			}
		}
		else if (SecurityUtils.EDDSA.EqualsIgnoreCase(pubKey.GetAlgorithm()) || SecurityUtils.ED25519.EqualsIgnoreCase(pubKey.GetAlgorithm())) {
			factory = BuiltinSignatures.ed25519;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || (factory == null)) {
			return factory;
		}
		string name = factory.GetName();
		if (!algo.EqualsIgnoreCase(name)) {
			throw new InvalidKeySpecException("Mismatched factory name (" + name + ")" + " for algorithm=" + algo + " when using key type" + KeyUtils.GetKeyType(pubKey));
		}
		return factory;
	}
}
