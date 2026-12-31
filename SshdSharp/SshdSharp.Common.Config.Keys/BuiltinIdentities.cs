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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class BuiltinIdentities : Sharpen.Enum, IIdentity {
	[Sharpen.JavaName("RSA")] public static readonly BuiltinIdentities Rsa = (BuiltinIdentities)new BuiltinIdentities(BuiltinIdentities.Constants.Rsa, typeof(RSAPublicKey), typeof(RSAPrivateKey), IKeyPairProvider.SshRsa).Init("RSA", 0);

	[Sharpen.JavaName("DSA")] public static readonly BuiltinIdentities Dsa = (BuiltinIdentities)new BuiltinIdentities(BuiltinIdentities.Constants.Dsa, typeof(DSAPublicKey), typeof(DSAPrivateKey), IKeyPairProvider.SshDss).Init("DSA", 1);

	internal sealed class BuiltinIdentities_1 : BuiltinIdentities {
		internal BuiltinIdentities_1(string base0_, string base1_, System.Type base2_, System.Type base3_, Collection<string> base4_) : base(base0_, base1_, base2_, base3_, base4_) {
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	[Sharpen.JavaName("ECDSA")] public static readonly BuiltinIdentities Ecdsa = (BuiltinIdentities)new BuiltinIdentities_1(BuiltinIdentities.Constants.Ecdsa, KeyUtils.EcAlgorithm, typeof(ECPublicKey), typeof(ECPrivateKey), ECCurves.VALUES.Stream().Map<string>(new FunctionLambda<ECCurves, string>((a0_) => a0_.KeyType)).Collect<List<string>, object>(Collectors.ToList<string>())).Init("ECDSA", 2);

	internal sealed class BuiltinIdentities_2 : BuiltinIdentities {
		internal BuiltinIdentities_2(string base0_, string base1_, System.Type base2_, System.Type base3_, string base4_) : base(base0_, base1_, base2_, base3_, base4_) {
		}

		public override bool IsSupported => SecurityUtils.IsEDDSACurveSupported();
	}

	[Sharpen.JavaName("ED25119")] public static readonly BuiltinIdentities Ed25119 = (BuiltinIdentities)new BuiltinIdentities_2(BuiltinIdentities.Constants.Ed25519, SecurityUtils.Eddsa, SecurityUtils.GetEDDSAPublicKeyType(), SecurityUtils.GetEDDSAPrivateKeyType(), IKeyPairProvider.SshEd25519).Init("ED25119", 3);

	private static readonly BuiltinIdentities[] values_ = { Rsa, Dsa, Ecdsa, Ed25119 };

	public static BuiltinIdentities[] Values() {
		return (BuiltinIdentities[])values_.Clone();
	}

	public static BuiltinIdentities ValueOf(string name) {
		return (BuiltinIdentities)Sharpen.Enum.ValueOf(typeof(BuiltinIdentities), name);
	}

	public static readonly Set<BuiltinIdentities> VALUES = Collections.UnmodifiableSet<BuiltinIdentities>(EnumSet.AllOf<BuiltinIdentities>(typeof(BuiltinIdentities)));

	/// <summary>A case insensitive <c>NavigableSet</c> of all built-in identities names</summary>
	[Sharpen.JavaName("NAMES")] public static readonly NavigableSet<string> Names = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, INamedResource.GetNameList<BuiltinIdentities>(VALUES)));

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

	public string Name => name;

	public virtual bool IsSupported => true;

	public virtual NavigableSet<string> SupportedKeyTypes => types;

	public virtual string Algorithm => algorithm;

	public System.Type PublicKeyType => pubType;

	public System.Type PrivateKeyType => prvType;

	/// <param name="name">The identity name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinIdentities"/> whose <see cref="BuiltinIdentities.Name"/> value matches case
	///              insensitive or <c>null</c> if no match found
	/// </returns>
	public static BuiltinIdentities FromName(string name) {
		return INamedResource.FindByName<BuiltinIdentities>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="algorithm">The algorithm - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinIdentities"/> whose <see cref="BuiltinIdentities.Algorithm"/> value matches case
	///                   insensitive or <c>null</c> if no match found
	/// </returns>
	public static BuiltinIdentities FromAlgorithm(string algorithm) {
		if (GenericUtils.IsEmpty(Strings.Chars(algorithm))) {
			return null;
		}
		foreach (BuiltinIdentities id in VALUES) {
			if (algorithm.EqualsIgnoreCase(id.Algorithm)) {
				return id;
			}
		}
		return null;
	}

	/// <param name="kp">The <c>KeyPair</c> - ignored if <c>null</c></param>
	/// <returns>
	/// The matching <see cref="BuiltinIdentities"/> provided both public and public keys are of the same
	///            type - <c>null</c> if no match could be found
	/// </returns>
	/// <seealso cref="BuiltinIdentities.FromKey"/>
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

	/// <param name="key">The <c>Key</c> instance - ignored if <c>null</c></param>
	/// <returns>
	/// The matching <see cref="BuiltinIdentities"/> whose either public or private key type matches the requested
	///             one or <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="BuiltinIdentities.FromKeyType"/>
	public static BuiltinIdentities FromKey(Key key) {
		return FromKeyType((key == null) ? null : key.GetType());
	}

	/// <param name="clazz">The key type - ignored if <c>null</c> or not a <c>Key</c> class</param>
	/// <returns>
	/// The matching <see cref="BuiltinIdentities"/> whose either public or private key type matches the
	///               requested one or <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="BuiltinIdentities.PublicKeyType"/>
	/// <seealso cref="BuiltinIdentities.PrivateKeyType"/>
	public static BuiltinIdentities FromKeyType(System.Type clazz) {
		if ((clazz == null) || (!(typeof(Key)).IsAssignableFrom(clazz))) {
			return null;
		}
		foreach (BuiltinIdentities id in VALUES) {
			System.Type pubType = id.PublicKeyType;
			System.Type prvType = id.PrivateKeyType;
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

	/// <param name="typeName">
	/// The <c>OpenSSH</c> key type e.g., <c>ssh-rsa, ssh-dss, ecdsa-sha2-nistp384</c>. Ignored if
	///                  <c>null</c>/empty.
	/// </param>
	/// <returns>
	/// The <see cref="BuiltinIdentities"/> that reported the type name as its <see cref="BuiltinIdentities.SupportedKeyTypes"/>
	///                  (case insensitive) - <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="IKeyTypeNamesSupport.FindSupporterByKeyTypeName"/>
	public static BuiltinIdentities FromKeyTypeName(string typeName) {
		return IKeyTypeNamesSupport.FindSupporterByKeyTypeName<BuiltinIdentities>(typeName, VALUES);
	}

	/// <summary>Contains the names of the identities</summary>
	public sealed class Constants {
		[Sharpen.JavaName("RSA")] public const string Rsa = "RSA";

		[Sharpen.JavaName("DSA")] public const string Dsa = "DSA";

		[Sharpen.JavaName("ECDSA")] public const string Ecdsa = "ECDSA";

		[Sharpen.JavaName("ED25519")] public const string Ed25519 = "ED25519";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
