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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkECDSAPublicKeyEntryDecoder;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides easy access to the currently implemented signatures
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class BuiltinSignatures : Sharpen.Enum, SignatureFactory {
	internal sealed class BuiltinSignatures_1 : BuiltinSignatures {
		internal BuiltinSignatures_1(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureDSA();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinSignatures dsa = (BuiltinSignatures)new BuiltinSignatures_1(KeyPairProvider.SSH_DSS).Init("dsa", 0);

	internal sealed class BuiltinSignatures_2 : BuiltinSignatures {
		internal BuiltinSignatures_2(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureDSA();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinSignatures dsa_cert = (BuiltinSignatures)new BuiltinSignatures_2(KeyPairProvider.SSH_DSS_CERT).Init("dsa_cert", 1);

	internal sealed class BuiltinSignatures_3 : BuiltinSignatures {
		internal BuiltinSignatures_3(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureRSASHA1();
		}
	}

	public static readonly BuiltinSignatures rsa = (BuiltinSignatures)new BuiltinSignatures_3(KeyPairProvider.SSH_RSA).Init("rsa", 2);

	internal sealed class BuiltinSignatures_4 : BuiltinSignatures {
		internal BuiltinSignatures_4(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureRSASHA1();
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinSignatures rsa_cert = (BuiltinSignatures)new BuiltinSignatures_4(KeyPairProvider.SSH_RSA_CERT).Init("rsa_cert", 3);

	internal sealed class BuiltinSignatures_5 : BuiltinSignatures {
		internal BuiltinSignatures_5(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureRSASHA256();
		}
	}

	public static readonly BuiltinSignatures rsaSHA256 = (BuiltinSignatures)new BuiltinSignatures_5(KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS).Init("rsaSHA256", 4);

	internal sealed class BuiltinSignatures_6 : BuiltinSignatures {
		internal BuiltinSignatures_6(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureRSASHA256();
		}
	}

	public static readonly BuiltinSignatures rsaSHA256_cert = (BuiltinSignatures)new BuiltinSignatures_6(KeyUtils.RSA_SHA256_CERT_TYPE_ALIAS).Init("rsaSHA256_cert", 5);

	internal sealed class BuiltinSignatures_7 : BuiltinSignatures {
		internal BuiltinSignatures_7(string base0_) : base(base0_) {
		}

		internal readonly AtomicReference<bool?> supportHolder = new AtomicReference<bool?>();

		public override Signature Create() {
			return new SignatureRSASHA512();
		}

		public override bool IsSupported() {
			bool? supported = supportHolder.Get();
			if (supported == null) {
				try {
					global::Sharpen.Signature sig = SecurityUtils.GetSignature(SignatureRSASHA512.ALGORITHM);
					supported = sig != null;
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					supported = Boolean.FALSE;
				}
				supportHolder.Set(supported);
			}
			return supported.Value;
		}
	}

	public static readonly BuiltinSignatures rsaSHA512 = (BuiltinSignatures)new BuiltinSignatures_7(KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS).Init("rsaSHA512", 6);

	internal sealed class BuiltinSignatures_8 : BuiltinSignatures {
		internal BuiltinSignatures_8(string base0_) : base(base0_) {
		}

		internal readonly AtomicReference<bool?> supportHolder = new AtomicReference<bool?>();

		public override Signature Create() {
			return new SignatureRSASHA512();
		}

		public override bool IsSupported() {
			bool? supported = supportHolder.Get();
			if (supported == null) {
				try {
					global::Sharpen.Signature sig = SecurityUtils.GetSignature(SignatureRSASHA512.ALGORITHM);
					supported = sig != null;
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					supported = Boolean.FALSE;
				}
				supportHolder.Set(supported);
			}
			return supported.Value;
		}
	}

	public static readonly BuiltinSignatures rsaSHA512_cert = (BuiltinSignatures)new BuiltinSignatures_8(KeyUtils.RSA_SHA512_CERT_TYPE_ALIAS).Init("rsaSHA512_cert", 7);

	internal sealed class BuiltinSignatures_9 : BuiltinSignatures {
		internal BuiltinSignatures_9(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA256();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp256 = (BuiltinSignatures)new BuiltinSignatures_9(KeyPairProvider.ECDSA_SHA2_NISTP256).Init("nistp256", 8);

	internal sealed class BuiltinSignatures_10 : BuiltinSignatures {
		internal BuiltinSignatures_10(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA256();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp256_cert = (BuiltinSignatures)new BuiltinSignatures_10(KeyPairProvider.SSH_ECDSA_SHA2_NISTP256_CERT).Init("nistp256_cert", 9);

	internal sealed class BuiltinSignatures_11 : BuiltinSignatures {
		internal BuiltinSignatures_11(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA384();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp384 = (BuiltinSignatures)new BuiltinSignatures_11(KeyPairProvider.ECDSA_SHA2_NISTP384).Init("nistp384", 10);

	internal sealed class BuiltinSignatures_12 : BuiltinSignatures {
		internal BuiltinSignatures_12(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA384();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp384_cert = (BuiltinSignatures)new BuiltinSignatures_12(KeyPairProvider.SSH_ECDSA_SHA2_NISTP384_CERT).Init("nistp384_cert", 11);

	internal sealed class BuiltinSignatures_13 : BuiltinSignatures {
		internal BuiltinSignatures_13(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA521();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp521 = (BuiltinSignatures)new BuiltinSignatures_13(KeyPairProvider.ECDSA_SHA2_NISTP521).Init("nistp521", 12);

	internal sealed class BuiltinSignatures_14 : BuiltinSignatures {
		internal BuiltinSignatures_14(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureECDSA.SignatureECDSA521();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures nistp521_cert = (BuiltinSignatures)new BuiltinSignatures_14(KeyPairProvider.SSH_ECDSA_SHA2_NISTP521_CERT).Init("nistp521_cert", 13);

	internal sealed class BuiltinSignatures_15 : BuiltinSignatures {
		internal BuiltinSignatures_15(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureSkECDSA();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsECCSupported();
		}
	}

	public static readonly BuiltinSignatures sk_ecdsa_sha2_nistp256 = (BuiltinSignatures)new BuiltinSignatures_15(SkECDSAPublicKeyEntryDecoder.KEY_TYPE).Init("sk_ecdsa_sha2_nistp256", 14);

	internal sealed class BuiltinSignatures_16 : BuiltinSignatures {
		internal BuiltinSignatures_16(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return SecurityUtils.GetEDDSASigner();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsEDDSACurveSupported();
		}
	}

	public static readonly BuiltinSignatures ed25519 = (BuiltinSignatures)new BuiltinSignatures_16(KeyPairProvider.SSH_ED25519).Init("ed25519", 15);

	internal sealed class BuiltinSignatures_17 : BuiltinSignatures {
		internal BuiltinSignatures_17(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return SecurityUtils.GetEDDSASigner();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsEDDSACurveSupported();
		}
	}

	public static readonly BuiltinSignatures ed25519_cert = (BuiltinSignatures)new BuiltinSignatures_17(KeyPairProvider.SSH_ED25519_CERT).Init("ed25519_cert", 16);

	internal sealed class BuiltinSignatures_18 : BuiltinSignatures {
		internal BuiltinSignatures_18(string base0_) : base(base0_) {
		}

		public override Signature Create() {
			return new SignatureSkED25519();
		}

		public override bool IsSupported() {
			return SecurityUtils.IsEDDSACurveSupported();
		}
	}

	public static readonly BuiltinSignatures sk_ssh_ed25519 = (BuiltinSignatures)new BuiltinSignatures_18(SkED25519PublicKeyEntryDecoder.KEY_TYPE).Init("sk_ssh_ed25519", 17);

	private static readonly BuiltinSignatures[] values_ = { dsa, dsa_cert, rsa, rsa_cert, rsaSHA256, rsaSHA256_cert, rsaSHA512, rsaSHA512_cert, nistp256, nistp256_cert, nistp384, nistp384_cert, nistp521, nistp521_cert, sk_ecdsa_sha2_nistp256, ed25519, ed25519_cert, sk_ssh_ed25519 };

	public static BuiltinSignatures[] Values() {
		return (BuiltinSignatures[])values_.Clone();
	}

	public static BuiltinSignatures ValueOf(string name) {
		return (BuiltinSignatures)Sharpen.Enum.ValueOf(typeof(BuiltinSignatures), name);
	}

	public static readonly Set<BuiltinSignatures> VALUES = Collections.UnmodifiableSet<BuiltinSignatures>(EnumSet.AllOf<BuiltinSignatures>(typeof(BuiltinSignatures)));

	private static readonly Map<string, SignatureFactory> EXTENSIONS = new TreeMap<string, SignatureFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string factoryName;

	internal BuiltinSignatures(string facName) {
		factoryName = facName;
	}

	public static BuiltinSignatures GetFactoryByCurveSize(ECParameterSpec @params) {
		int curveSize = ECCurves.GetCurveSize(@params);
		if (curveSize <= 256) {
			return nistp256;
		}
		else if (curveSize <= 384) {
			return nistp384;
		}
		else {
			return nistp521;
		}
	}

	public static Signature GetSignerByCurveSize(ECParameterSpec @params) {
		global::SshdSharp.Common.NamedFactory<Signature> factory = GetFactoryByCurveSize(@params);
		return (factory == null) ? null : factory.Create();
	}

	public string GetName() {
		return factoryName;
	}

	public sealed override string ToString() {
		return GetName();
	}

	public virtual bool IsSupported() {
		return true;
	}

	/*
	 * Registered a {@link NamedFactory} to be available besides the built-in ones when parsing configuration
	 *
	 * @param  extension                The factory to register
	 * @throws IllegalArgumentException if factory instance is {@code null}, or overrides a built-in one or overrides
	 *                                  another registered factory with the same name (case <U>insensitive</U>).
	 */
	public static void RegisterExtension(SignatureFactory extension) {
		string name = Objects.RequireNonNull<SignatureFactory>(extension, "No extension provided").GetName();
		ValidateUtils.CheckTrue(FromFactoryName(name) == null, "Extension overrides built-in: %s", name);
		lock (EXTENSIONS) {
			ValidateUtils.CheckTrue(!EXTENSIONS.ContainsKey(name), "Extension overrides existing: %s", name);
			EXTENSIONS.Put(name, extension);
		}
	}

	/*
	 * @return A {@link NavigableSet} of the currently registered extensions, sorted according to the factory name (case
	 *         <U>insensitive</U>)
	 */
	public static NavigableSet<SignatureFactory> GetRegisteredExtensions() {
		lock (EXTENSIONS) {
			return GenericUtils.AsSortedSet<SignatureFactory>(NamedResource.BY_NAME_COMPARATOR, EXTENSIONS.Values());
		}
	}

	/*
	 * Unregisters specified extension
	 *
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The registered extension - {@code null} if not found
	 */
	public static SignatureFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Remove(name);
		}
	}

	/*
	 * @param  s The {@link Enum}'s name - ignored if {@code null}/empty
	 * @return   The matching {@link org.apache.sshd.common.signature.BuiltinSignatures} whose {@link Enum#name()}
	 *           matches (case <U>insensitive</U>) the provided argument - {@code null} if no match
	 */
	public static BuiltinSignatures FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinSignatures c in VALUES) {
			if (s.EqualsIgnoreCase(c.Name())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  factory The {@link org.apache.sshd.common.NamedFactory} for the signature - ignored if {@code null}
	 * @return         The matching {@link org.apache.sshd.common.signature.BuiltinSignatures} whose factory name
	 *                 matches (case <U>insensitive</U>) the digest factory name
	 * @see            #fromFactoryName(String)
	 */
	public static BuiltinSignatures FromFactory(global::SshdSharp.Common.NamedFactory<Signature> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.GetName());
		}
	}

	/*
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The matching {@link BuiltinSignatures} whose factory name matches (case <U>insensitive</U>) the
	 *              provided name - {@code null} if no match
	 */
	public static BuiltinSignatures FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinSignatures>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  sigs A comma-separated list of signatures' names - ignored if {@code null}/empty
	 * @return      A {@link ParseResult} of all the {@link NamedFactory} whose name appears in the string and represent
	 *              a built-in signature. Any unknown name is <U>ignored</U>. The order of the returned result is the
	 *              same as the original order - bar the unknown signatures. <B>Note:</B> it is up to caller to ensure
	 *              that the list does not contain duplicates
	 */
	public static BuiltinSignatures.ParseResult ParseSignatureList(string sigs) {
		return ParseSignatureList(GenericUtils.Split(sigs, ','));
	}

	public static BuiltinSignatures.ParseResult ParseSignatureList(params string[] sigs) {
		return ParseSignatureList(GenericUtils.IsEmpty<object>((object[])sigs) ? Collections.EmptyList<string>() : Arrays.AsList<string>(sigs));
	}

	public static BuiltinSignatures.ParseResult ParseSignatureList(Collection<string> sigs) {
		if (GenericUtils.IsEmpty(sigs)) {
			return BuiltinSignatures.ParseResult.EMPTY;
		}
		List<SignatureFactory> factories = new ArrayList<SignatureFactory>(sigs.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in sigs) {
			SignatureFactory s = ResolveFactory(name);
			if (s != null) {
				factories.Add(s);
			}
			else {
				// replace the (unmodifiable) empty list with a real one
				if (unknown.IsEmpty()) {
					unknown = new ArrayList<string>();
				}
				unknown.Add(name);
			}
		}
		return new BuiltinSignatures.ParseResult(factories, unknown);
	}

	/*
	 * @param  name The factory name
	 * @return      The factory or {@code null} if it is neither a built-in one or a registered extension
	 */
	public static SignatureFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		SignatureFactory s = FromFactoryName(name);
		if (s != null) {
			return s;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Get(name);
		}
	}

	/*
	 * Holds the result of the {@link BuiltinSignatures#parseSignatureList(String)}
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public sealed class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<Signature, SignatureFactory> {
		public static readonly BuiltinSignatures.ParseResult EMPTY = new BuiltinSignatures.ParseResult(Collections.EmptyList<SignatureFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<SignatureFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public abstract Signature Create();
}
