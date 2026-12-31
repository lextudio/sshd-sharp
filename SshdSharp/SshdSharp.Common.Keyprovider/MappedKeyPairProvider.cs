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
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Holds a <c>Map</c> of <c>String</c>-&gt;<c>KeyPair</c> where the map key is the type and value is the associated
/// <c>KeyPair</c>
/// </summary>
public class MappedKeyPairProvider : IKeyPairProvider {
	/// <summary>
	/// Transforms a <c>Map</c> of <c>String</c>-&gt;<c>KeyPair</c> to a <see cref="IKeyPairProvider"/> where map key is the
	/// type and value is the associated <c>KeyPair</c>
	/// </summary>
	[Sharpen.JavaName("MAP_TO_KEY_PAIR_PROVIDER")] public static readonly Function<Map<string, KeyPair>, IKeyPairProvider> MapToKeyPairProvider = new FunctionLambda<Map<string, KeyPair>, IKeyPairProvider>((a0_) => new MappedKeyPairProvider(a0_));

	private readonly Map<string, KeyPair> pairsMap;

	public MappedKeyPairProvider(params KeyPair[] pairs) : this(GenericUtils.IsEmpty<KeyPair>(pairs) ? Collections.EmptyList<KeyPair>() : Arrays.AsList<KeyPair>(pairs)) {
	}

	public MappedKeyPairProvider(Collection<KeyPair> pairs) : this(MapUniquePairs(pairs)) {
	}

	public MappedKeyPairProvider(Map<string, KeyPair> pairsMap) {
		this.pairsMap = ValidateUtils.CheckNotNullAndNotEmpty<string, KeyPair, Map<string, KeyPair>>(pairsMap, "No pairs map provided");
	}

	public virtual Iterable<KeyPair> LoadKeys(ISessionContext session) {
		return pairsMap.Values();
	}

	public virtual KeyPair LoadKey(ISessionContext session, string type) {
		return pairsMap.Get(type);
	}

	public virtual Iterable<string> GetKeyTypes(ISessionContext session) {
		return pairsMap.KeySet();
	}

	public override string ToString() {
		return Strings.ValueOf(pairsMap.KeySet());
	}

	public static Map<string, KeyPair> MapUniquePairs(Collection<KeyPair> pairs) {
		if (GenericUtils.IsEmpty(pairs)) {
			return Collections.EmptyMap<string, KeyPair>();
		}
		Map<string, KeyPair> pairsMap = new TreeMap<string, KeyPair>(Strings.CASE_INSENSITIVE_ORDER);
		foreach (KeyPair kp in pairs) {
			string keyType = ValidateUtils.CheckNotNullAndNotEmpty(KeyUtils.GetKeyType(kp), "Cannot determine key type");
			KeyPair prev = pairsMap.Put(keyType, kp);
			ValidateUtils.CheckTrue(prev == null, "Multiple keys of type=%s", keyType);
		}
		return pairsMap;
	}
}
