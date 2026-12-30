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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BuiltinIdentities : Sharpen.Enum, Identity {
	public static readonly BuiltinIdentities RSA = (BuiltinIdentities)new BuiltinIdentities(BuiltinIdentities.Constants.RSA, typeof(RSAPublicKey), typeof(RSAPrivateKey), KeyPairProvider.SSH_RSA).Init("RSA", 0);

	public static readonly BuiltinIdentities DSA = (BuiltinIdentities)new BuiltinIdentities(BuiltinIdentities.Constants.DSA, typeof(DSAPublicKey), typeof(DSAPrivateKey), KeyPairProvider.SSH_DSS).Init("DSA", 1);

	internal sealed class BuiltinIdentities_1 : BuiltinIdentities {
		internal BuiltinIdentities_1(string base0_, string base1_, System.Type base2_, System.Type base3_, Collection<string> base4_) : base(base0_, base1_, base2_, base3_, base4_) {
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinIdentities ECDSA = (BuiltinIdentities)new BuiltinIdentities_1(BuiltinIdentities.Constants.ECDSA, KeyUtils.EC_ALGORITHM, typeof(ECPublicKey), typeof(ECPrivateKey), ECCurves.VALUES.Stream().Map<string>(new FunctionLambda<ECCurves, string>((a0_) => a0_.GetKeyType())).Collect<List<string>, object>(Collectors.ToList<string>())).Init("ECDSA", 2);

	internal sealed class BuiltinIdentities_2 : BuiltinIdentities {
		internal BuiltinIdentities_2(string base0_, string base1_, System.Type base2_, System.Type base3_, string base4_) : base(base0_, base1_, base2_, base3_, base4_) {
		}

		public override bool IsSupported() {
			return SecurityUtils.IsEDDSACurveSupported();
		}
	}

	public static readonly BuiltinIdentities ED25119 = (BuiltinIdentities)new BuiltinIdentities_2(BuiltinIdentities.Constants.ED25519, SecurityUtils.EDDSA, SecurityUtils.GetEDDSAPublicKeyType(), SecurityUtils.GetEDDSAPrivateKeyType(), KeyPairProvider.SSH_ED25519).Init("ED25119", 3);

	private static readonly BuiltinIdentities[] values_ = { RSA, DSA, ECDSA, ED25119 };

	public static BuiltinIdentities[] Values() {
		return (BuiltinIdentities[])values_.Clone();
	}

	public static BuiltinIdentities ValueOf(string name) {
		return (BuiltinIdentities)Sharpen.Enum.ValueOf(typeof(BuiltinIdentities), name);
	}

	public static readonly Set<BuiltinIdentities> VALUES = Collections.UnmodifiableSet<BuiltinIdentities>(EnumSet.AllOf<BuiltinIdentities>(typeof(BuiltinIdentities)));

	/*
	 * A case <u>insensitive</u> {@link NavigableSet} of all built-in identities names
	 */
	public static readonly NavigableSet<string> NAMES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, NamedResource.GetNameList<BuiltinIdentities>(VALUES)));

	private readonly string name;

	private readonly string algorithm;

	private readonly System.Type pubType;

	private readonly System.Type prvType;

	private readonly NavigableSet<string> types;

	internal BuiltinIdentities(string type, System.Type pubType, System.Type prvType, string keyType) : this(type, type, pubType, prvType, keyType) {
	}

	internal BuiltinIdentities(string name, string algorithm, System.Type pubType, System.Type prvType, string keyType) : this(name, algorithm, pubType, prvType, Collections.SingletonList<string>(ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type specified"))) {
	}

	internal BuiltinIdentities(string name, string algorithm, System.Type pubType, System.Type prvType, Collection<string> keyTypes) {
		this.name = name.ToLowerCase();
		this.algorithm = algorithm.ToUpperCase();
		this.pubType = pubType;
		this.prvType = prvType;
		this.types = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(keyTypes, "No key type names provided")));
	}

	public string GetName() {
		return name;
	}

	public virtual bool IsSupported() {
		return true;
	}

	public virtual NavigableSet<string> GetSupportedKeyTypes() {
		return types;
	}

	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public System.Type GetPublicKeyType() {
		return pubType;
	}

	public System.Type GetPrivateKeyType() {
		return prvType;
	}

	/*
	 * @param  name The identity name - ignored if {@code null}/empty
	 * @return      The matching {@link BuiltinIdentities} whose {@link #getName()} value matches case
	 *              <U>insensitive</U> or {@code null} if no match found
	 */
	public static BuiltinIdentities FromName(string name) {
		return NamedResource.FindByName<BuiltinIdentities>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  algorithm The algorithm - ignored if {@code null}/empty
	 * @return           The matching {@link BuiltinIdentities} whose {@link #getAlgorithm()} value matches case
	 *                   <U>insensitive</U> or {@code null} if no match found
	 */
	public static BuiltinIdentities FromAlgorithm(string algorithm) {
		if (GenericUtils.IsEmpty(Strings.Chars(algorithm))) {
			return null;
		}
		foreach (BuiltinIdentities id in VALUES) {
			if (algorithm.EqualsIgnoreCase(id.GetAlgorithm())) {
				return id;
			}
		}
		return null;
	}

	/*
	 * @param  kp The {@link KeyPair} - ignored if {@code null}
	 * @return    The matching {@link BuiltinIdentities} provided <U>both</U> public and public keys are of the same
	 *            type - {@code null} if no match could be found
	 * @see       #fromKey(Key)
	 */
	public static BuiltinIdentities FromKeyPair(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		BuiltinIdentities i1 = FromKey(kp.GetPublic());
		BuiltinIdentities i2 = FromKey(kp.GetPrivate());
		if (Objects.Equals(i1, i2)) {
			return i1;
		}
		else {
			return null;
			// some kind of mixed keys...
		}
	}

	/*
	 * @param  key The {@link Key} instance - ignored if {@code null}
	 * @return     The matching {@link BuiltinIdentities} whose either public or private key type matches the requested
	 *             one or {@code null} if no match found
	 * @see        #fromKeyType(Class)
	 */
	public static BuiltinIdentities FromKey(Key key) {
		return FromKeyType((key == null) ? null : key.GetType());
	}

	/*
	 * @param  clazz The key type - ignored if {@code null} or not a {@link Key} class
	 * @return       The matching {@link BuiltinIdentities} whose either public or private key type matches the
	 *               requested one or {@code null} if no match found
	 * @see          #getPublicKeyType()
	 * @see          #getPrivateKeyType()
	 */
	public static BuiltinIdentities FromKeyType(System.Type clazz) {
		if ((clazz == null) || (!(typeof(Key)).IsAssignableFrom(clazz))) {
			return null;
		}
		foreach (BuiltinIdentities id in VALUES) {
			System.Type pubType = id.GetPublicKeyType();
			System.Type prvType = id.GetPrivateKeyType();
			// Ignore placeholder classes (e.g., if ed25519 is not supported)
			if ((prvType == null) || (pubType == null)) {
				continue;
			}
			if ((prvType == typeof(PrivateKey)) || (pubType == typeof(PublicKey))) {
				continue;
			}
			if (pubType.IsAssignableFrom(clazz) || prvType.IsAssignableFrom(clazz)) {
				return id;
			}
		}
		return null;
	}

	/*
	 * @param  typeName The {@code OpenSSH} key type e.g., {@code ssh-rsa, ssh-dss, ecdsa-sha2-nistp384}. Ignored if
	 *                  {@code null}/empty.
	 * @return          The {@link BuiltinIdentities} that reported the type name as its {@link #getSupportedKeyTypes()}
	 *                  (case <U>insensitive</U>) - {@code null} if no match found
	 * @see             KeyTypeNamesSupport#findSupporterByKeyTypeName(String, Collection)
	 */
	public static BuiltinIdentities FromKeyTypeName(string typeName) {
		return KeyTypeNamesSupport.FindSupporterByKeyTypeName<BuiltinIdentities>(typeName, VALUES);
	}

	/*
	 * Contains the names of the identities
	 */
	public sealed class Constants {
		public const string RSA = "RSA";

		public const string DSA = "DSA";

		public const string ECDSA = "ECDSA";

		public const string ED25519 = "ED25519";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
