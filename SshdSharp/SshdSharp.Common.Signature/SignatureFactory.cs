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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

[Sharpen.JavaName("SignatureFactory")]
public interface ISignatureFactory : global::SshdSharp.Common.IBuiltinFactory<ISignature> {
	/// <summary>ECC signature types in ascending order of preference (i.e., most preferred 1st)</summary>
	[Sharpen.JavaName("ECC_SIGNATURE_TYPE_PREFERENCES")] public static readonly List<string> EccSignatureTypePreferences = Collections.UnmodifiableList<string>(Arrays.AsList<string>(IKeyPairProvider.EcdsaSha2Nistp521, IKeyPairProvider.EcdsaSha2Nistp384, IKeyPairProvider.EcdsaSha2Nistp256));

	/// <summary>RSA signature types in ascending order of preference (i.e., most preferred 1st)</summary>
	[Sharpen.JavaName("RSA_SIGNATURE_TYPE_PREFERENCES")] public static readonly List<string> RsaSignatureTypePreferences = Collections.UnmodifiableList<string>(Arrays.AsList<string>(KeyUtils.RsaSha512KeyTypeAlias, KeyUtils.RsaSha256KeyTypeAlias, IKeyPairProvider.SshRsa));

	/// <param name="provided">The provided signature key types</param>
	/// <param name="factories">The available signature factories</param>
	/// <returns>
	/// A <c>List</c> of the matching available factories names that are also listed as provided ones
	///                   - in the same order of preference as they appear in the available listing. May be empty
	///                   if no provided signature key types, or no available ones or no match found.
	/// </returns>
	/// <seealso cref="ISignatureFactory.ResolveSignatureFactoryNamesProposal"/>
	public static List<string> ResolveSignatureFactoriesProposal<T0_>(Iterable<string> provided, Collection<T0_> factories) where T0_ : class, global::SshdSharp.Common.INamedFactory<ISignature> {
		return ISignatureFactory.ResolveSignatureFactoryNamesProposal(provided, INamedResource.GetNameList<global::SshdSharp.Common.INamedFactory<ISignature>>(factories));
	}

	/// <param name="provided">The provided signature key types</param>
	/// <param name="available">The available signature factories names</param>
	/// <returns>
	/// A <c>List</c> of the matching available factories names that are also listed as provided ones
	///                   - in the same order of preference as they appear in the available listing. May be empty
	///                   if no provided signature key types, or no available ones or no match found.
	/// </returns>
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
	public static int ResolvePreferredSignaturePosition<T0_>(List<T0_> factories, global::SshdSharp.Common.INamedFactory<ISignature> factory) where T0_ : class, global::SshdSharp.Common.INamedFactory<ISignature> {
		if (GenericUtils.IsEmpty(factories)) {
			return -1;
			// just add it to the end
		}
		string name = factory.Name;
		if (IKeyPairProvider.SshRsa.EqualsIgnoreCase(name)) {
			return -1;
		}
		int pos = ISignatureFactory.RsaSignatureTypePreferences.IndexOf(name);
		if (pos >= 0) {
			Map<string, int?> posMap = new TreeMap<string, int?>(Strings.CASE_INSENSITIVE_ORDER);
			for (int index = 0, count = factories.Size(); index < count; index++) {
				global::SshdSharp.Common.INamedFactory<ISignature> f = factories.Get(index);
				string keyType = f.Name;
				string canonicalName = KeyUtils.GetCanonicalKeyType(keyType);
				if (!IKeyPairProvider.SshRsa.EqualsIgnoreCase(canonicalName)) {
					continue;
					// debug breakpoint
				}
				posMap.Put(keyType, index);
			}
			return ISignatureFactory.ResolvePreferredSignaturePosition(ISignatureFactory.RsaSignatureTypePreferences, pos, posMap);
		}
		pos = ISignatureFactory.EccSignatureTypePreferences.IndexOf(name);
		if (pos >= 0) {
			Map<string, int?> posMap = new TreeMap<string, int?>(Strings.CASE_INSENSITIVE_ORDER);
			for (int index = 0, count = factories.Size(); index < count; index++) {
				global::SshdSharp.Common.INamedFactory<ISignature> f = factories.Get(index);
				string keyType = f.Name;
				if (!ISignatureFactory.EccSignatureTypePreferences.Contains(keyType)) {
					continue;
					// debug breakpoint
				}
				posMap.Put(keyType, index);
			}
			return ISignatureFactory.ResolvePreferredSignaturePosition(ISignatureFactory.EccSignatureTypePreferences, pos, posMap);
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

	public static global::SshdSharp.Common.INamedFactory<ISignature> ResolveSignatureFactory<T0_>(string keyType, Collection<T0_> factories) where T0_ : class, global::SshdSharp.Common.INamedFactory<ISignature> {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType)) || GenericUtils.IsEmpty(factories)) {
			return null;
		}
		Collection<string> aliases = KeyUtils.GetAllEquivalentKeyTypes(keyType);
		if (GenericUtils.IsEmpty(aliases)) {
			return INamedResource.FindByName<global::SshdSharp.Common.INamedFactory<ISignature>>(keyType, Strings.CASE_INSENSITIVE_ORDER, factories);
		}
		else {
			return INamedResource.FindFirstMatchByName<global::SshdSharp.Common.INamedFactory<ISignature>>(aliases, Strings.CASE_INSENSITIVE_ORDER, factories);
		}
	}

	/// <param name="pubKey">The intended <c>PublicKey</c> - ignored if <c>null</c></param>
	/// <param name="algo">
	/// The intended signature algorithm - if <c>null</c>/empty and multiple signatures
	///                                 available for the key type then a default will be used. Otherwise, it is
	///                                 validated to make sure it matches the public key type
	/// </param>
	/// <returns>The <see cref="ISignature"/> factory or <c>null</c> if no match found</returns>
	/// <remarks>
	/// Throws <c>InvalidKeySpecException</c> If specified algorithm does not match the selected public key
	/// </remarks>
	public static global::SshdSharp.Common.INamedFactory<ISignature> ResolveSignatureFactoryByPublicKey(PublicKey pubKey, string algo) {
		if (pubKey == null) {
			return null;
		}
		global::SshdSharp.Common.INamedFactory<ISignature> factory = null;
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
		else if (SecurityUtils.Eddsa.EqualsIgnoreCase(pubKey.GetAlgorithm()) || SecurityUtils.Ed25519.EqualsIgnoreCase(pubKey.GetAlgorithm())) {
			factory = BuiltinSignatures.ed25519;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(algo)) || (factory == null)) {
			return factory;
		}
		string name = factory.Name;
		if (!algo.EqualsIgnoreCase(name)) {
			throw new InvalidKeySpecException("Mismatched factory name (" + name + ")" + " for algorithm=" + algo + " when using key type" + KeyUtils.GetKeyType(pubKey));
		}
		return factory;
	}
}
