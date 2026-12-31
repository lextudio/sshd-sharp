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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkECDSAPublicKeyEntryDecoder;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides easy access to the currently implemented signatures</summary>
public abstract class BuiltinSignatures : Sharpen.Enum, ISignatureFactory {
	internal sealed class BuiltinSignatures_1 : BuiltinSignatures {
		internal BuiltinSignatures_1(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureDSA();
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinSignatures dsa = (BuiltinSignatures)new BuiltinSignatures_1(IKeyPairProvider.SshDss).Init("dsa", 0);

	internal sealed class BuiltinSignatures_2 : BuiltinSignatures {
		internal BuiltinSignatures_2(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureDSA();
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinSignatures dsa_cert = (BuiltinSignatures)new BuiltinSignatures_2(IKeyPairProvider.SshDssCert).Init("dsa_cert", 1);

	internal sealed class BuiltinSignatures_3 : BuiltinSignatures {
		internal BuiltinSignatures_3(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureRSASHA1();
		}
	}

	public static readonly BuiltinSignatures rsa = (BuiltinSignatures)new BuiltinSignatures_3(IKeyPairProvider.SshRsa).Init("rsa", 2);

	internal sealed class BuiltinSignatures_4 : BuiltinSignatures {
		internal BuiltinSignatures_4(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureRSASHA1();
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinSignatures rsa_cert = (BuiltinSignatures)new BuiltinSignatures_4(IKeyPairProvider.SshRsaCert).Init("rsa_cert", 3);

	internal sealed class BuiltinSignatures_5 : BuiltinSignatures {
		internal BuiltinSignatures_5(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureRSASHA256();
		}
	}

	public static readonly BuiltinSignatures rsaSHA256 = (BuiltinSignatures)new BuiltinSignatures_5(KeyUtils.RsaSha256KeyTypeAlias).Init("rsaSHA256", 4);

	internal sealed class BuiltinSignatures_6 : BuiltinSignatures {
		internal BuiltinSignatures_6(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureRSASHA256();
		}
	}

	public static readonly BuiltinSignatures rsaSHA256_cert = (BuiltinSignatures)new BuiltinSignatures_6(KeyUtils.RsaSha256CertTypeAlias).Init("rsaSHA256_cert", 5);

	internal sealed class BuiltinSignatures_7 : BuiltinSignatures {
		internal BuiltinSignatures_7(string base0_) : base(base0_) {
		}

		internal readonly AtomicReference<bool?> supportHolder = new AtomicReference<bool?>();

		public override ISignature Create() {
			return new SignatureRSASHA512();
		}

		public override bool IsSupported {
			get {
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
	}

	public static readonly BuiltinSignatures rsaSHA512 = (BuiltinSignatures)new BuiltinSignatures_7(KeyUtils.RsaSha512KeyTypeAlias).Init("rsaSHA512", 6);

	internal sealed class BuiltinSignatures_8 : BuiltinSignatures {
		internal BuiltinSignatures_8(string base0_) : base(base0_) {
		}

		internal readonly AtomicReference<bool?> supportHolder = new AtomicReference<bool?>();

		public override ISignature Create() {
			return new SignatureRSASHA512();
		}

		public override bool IsSupported {
			get {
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
	}

	public static readonly BuiltinSignatures rsaSHA512_cert = (BuiltinSignatures)new BuiltinSignatures_8(KeyUtils.RsaSha512CertTypeAlias).Init("rsaSHA512_cert", 7);

	internal sealed class BuiltinSignatures_9 : BuiltinSignatures {
		internal BuiltinSignatures_9(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA256();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp256 = (BuiltinSignatures)new BuiltinSignatures_9(IKeyPairProvider.EcdsaSha2Nistp256).Init("nistp256", 8);

	internal sealed class BuiltinSignatures_10 : BuiltinSignatures {
		internal BuiltinSignatures_10(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA256();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp256_cert = (BuiltinSignatures)new BuiltinSignatures_10(IKeyPairProvider.SshEcdsaSha2Nistp256Cert).Init("nistp256_cert", 9);

	internal sealed class BuiltinSignatures_11 : BuiltinSignatures {
		internal BuiltinSignatures_11(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA384();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp384 = (BuiltinSignatures)new BuiltinSignatures_11(IKeyPairProvider.EcdsaSha2Nistp384).Init("nistp384", 10);

	internal sealed class BuiltinSignatures_12 : BuiltinSignatures {
		internal BuiltinSignatures_12(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA384();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp384_cert = (BuiltinSignatures)new BuiltinSignatures_12(IKeyPairProvider.SshEcdsaSha2Nistp384Cert).Init("nistp384_cert", 11);

	internal sealed class BuiltinSignatures_13 : BuiltinSignatures {
		internal BuiltinSignatures_13(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA521();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp521 = (BuiltinSignatures)new BuiltinSignatures_13(IKeyPairProvider.EcdsaSha2Nistp521).Init("nistp521", 12);

	internal sealed class BuiltinSignatures_14 : BuiltinSignatures {
		internal BuiltinSignatures_14(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureECDSA.SignatureECDSA521();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures nistp521_cert = (BuiltinSignatures)new BuiltinSignatures_14(IKeyPairProvider.SshEcdsaSha2Nistp521Cert).Init("nistp521_cert", 13);

	internal sealed class BuiltinSignatures_15 : BuiltinSignatures {
		internal BuiltinSignatures_15(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureSkECDSA();
		}

		public override bool IsSupported => SecurityUtils.IsECCSupported();
	}

	public static readonly BuiltinSignatures sk_ecdsa_sha2_nistp256 = (BuiltinSignatures)new BuiltinSignatures_15(SkECDSAPublicKeyEntryDecoder.KeyType).Init("sk_ecdsa_sha2_nistp256", 14);

	internal sealed class BuiltinSignatures_16 : BuiltinSignatures {
		internal BuiltinSignatures_16(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return SecurityUtils.GetEDDSASigner();
		}

		public override bool IsSupported => SecurityUtils.IsEDDSACurveSupported();
	}

	public static readonly BuiltinSignatures ed25519 = (BuiltinSignatures)new BuiltinSignatures_16(IKeyPairProvider.SshEd25519).Init("ed25519", 15);

	internal sealed class BuiltinSignatures_17 : BuiltinSignatures {
		internal BuiltinSignatures_17(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return SecurityUtils.GetEDDSASigner();
		}

		public override bool IsSupported => SecurityUtils.IsEDDSACurveSupported();
	}

	public static readonly BuiltinSignatures ed25519_cert = (BuiltinSignatures)new BuiltinSignatures_17(IKeyPairProvider.SshEd25519Cert).Init("ed25519_cert", 16);

	internal sealed class BuiltinSignatures_18 : BuiltinSignatures {
		internal BuiltinSignatures_18(string base0_) : base(base0_) {
		}

		public override ISignature Create() {
			return new SignatureSkED25519();
		}

		public override bool IsSupported => SecurityUtils.IsEDDSACurveSupported();
	}

	public static readonly BuiltinSignatures sk_ssh_ed25519 = (BuiltinSignatures)new BuiltinSignatures_18(SkED25519PublicKeyEntryDecoder.KeyType).Init("sk_ssh_ed25519", 17);

	private static readonly BuiltinSignatures[] values_ = { dsa, dsa_cert, rsa, rsa_cert, rsaSHA256, rsaSHA256_cert, rsaSHA512, rsaSHA512_cert, nistp256, nistp256_cert, nistp384, nistp384_cert, nistp521, nistp521_cert, sk_ecdsa_sha2_nistp256, ed25519, ed25519_cert, sk_ssh_ed25519 };

	public static BuiltinSignatures[] Values() {
		return (BuiltinSignatures[])values_.Clone();
	}

	public static BuiltinSignatures ValueOf(string name) {
		return (BuiltinSignatures)Sharpen.Enum.ValueOf(typeof(BuiltinSignatures), name);
	}

	public static readonly Set<BuiltinSignatures> VALUES = Collections.UnmodifiableSet<BuiltinSignatures>(EnumSet.AllOf<BuiltinSignatures>(typeof(BuiltinSignatures)));

	[Sharpen.JavaName("EXTENSIONS")] private static readonly Map<string, ISignatureFactory> Extensions = new TreeMap<string, ISignatureFactory>(Strings.CASE_INSENSITIVE_ORDER);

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

	public static ISignature GetSignerByCurveSize(ECParameterSpec @params) {
		global::SshdSharp.Common.INamedFactory<ISignature> factory = GetFactoryByCurveSize(@params);
		return (factory == null) ? null : factory.Create();
	}

	public string Name => factoryName;

	public sealed override string ToString() {
		return Name;
	}

	public virtual bool IsSupported => true;

	/// <summary>
	/// Registered a <see cref="global::SshdSharp.Common.INamedFactory{T}"/> to be available besides the built-in ones when parsing configuration
	/// </summary>
	/// <param name="extension">The factory to register</param>
	/// <exception cref="System.ArgumentException">
	/// if factory instance is <c>null</c>, or overrides a built-in one or overrides
	///                                  another registered factory with the same name (case insensitive).
	/// </exception>
	public static void RegisterExtension(ISignatureFactory extension) {
		string name = Objects.RequireNonNull<ISignatureFactory>(extension, "No extension provided").Name;
		ValidateUtils.CheckTrue(FromFactoryName(name) == null, "Extension overrides built-in: %s", name);
		lock (Extensions) {
			ValidateUtils.CheckTrue(!Extensions.ContainsKey(name), "Extension overrides existing: %s", name);
			Extensions.Put(name, extension);
		}
	}

	/// <returns>
	/// A <c>NavigableSet</c> of the currently registered extensions, sorted according to the factory name (case
	///         insensitive)
	/// </returns>
	public static NavigableSet<ISignatureFactory> GetRegisteredExtensions() {
		lock (Extensions) {
			return GenericUtils.AsSortedSet<ISignatureFactory>(INamedResource.ByNameComparator, Extensions.Values());
		}
	}

	/// <summary>Unregisters specified extension</summary>
	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>The registered extension - <c>null</c> if not found</returns>
	public static ISignatureFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (Extensions) {
			return Extensions.Remove(name);
		}
	}

	/// <param name="s">The <c>Enum</c>'s name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinSignatures"/> whose <c>Enum.name()</c>
	///           matches (case insensitive) the provided argument - <c>null</c> if no match
	/// </returns>
	public static BuiltinSignatures FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinSignatures c in VALUES) {
			if (s.EqualsIgnoreCase(((Sharpen.Enum)c).Name())) {
				return c;
			}
		}
		return null;
	}

	/// <param name="factory">
	/// The <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the signature - ignored if <c>null</c>
	/// </param>
	/// <returns>
	/// The matching <see cref="BuiltinSignatures"/> whose factory name
	///                 matches (case insensitive) the digest factory name
	/// </returns>
	/// <seealso cref="BuiltinSignatures.FromFactoryName"/>
	public static BuiltinSignatures FromFactory(global::SshdSharp.Common.INamedFactory<ISignature> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.Name);
		}
	}

	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinSignatures"/> whose factory name matches (case insensitive) the
	///              provided name - <c>null</c> if no match
	/// </returns>
	public static BuiltinSignatures FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinSignatures>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="sigs">A comma-separated list of signatures' names - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <see cref="BuiltinSignatures.ParseResult"/> of all the <see cref="global::SshdSharp.Common.INamedFactory{T}"/> whose name appears in the string and represent
	///              a built-in signature. Any unknown name is ignored. The order of the returned result is the
	///              same as the original order - bar the unknown signatures. Note: it is up to caller to ensure
	///              that the list does not contain duplicates
	/// </returns>
	public static BuiltinSignatures.ParseResult ParseSignatureList(string sigs) {
		return ParseSignatureList(GenericUtils.Split(sigs, ','));
	}

	public static BuiltinSignatures.ParseResult ParseSignatureList(params string[] sigs) {
		return ParseSignatureList(GenericUtils.IsEmpty<object>((object[])sigs) ? Collections.EmptyList<string>() : Arrays.AsList<string>(sigs));
	}

	public static BuiltinSignatures.ParseResult ParseSignatureList(Collection<string> sigs) {
		if (GenericUtils.IsEmpty(sigs)) {
			return BuiltinSignatures.ParseResult.Empty;
		}
		List<ISignatureFactory> factories = new ArrayList<ISignatureFactory>(sigs.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in sigs) {
			ISignatureFactory s = ResolveFactory(name);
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

	/// <param name="name">The factory name</param>
	/// <returns>The factory or <c>null</c> if it is neither a built-in one or a registered extension</returns>
	public static ISignatureFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		ISignatureFactory s = FromFactoryName(name);
		if (s != null) {
			return s;
		}
		lock (Extensions) {
			return Extensions.Get(name);
		}
	}

	/// <summary>Holds the result of the <see cref="BuiltinSignatures.ParseSignatureList"/></summary>
	public sealed class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<ISignature, ISignatureFactory> {
		[Sharpen.JavaName("EMPTY")] public static readonly BuiltinSignatures.ParseResult Empty = new BuiltinSignatures.ParseResult(Collections.EmptyList<ISignatureFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<ISignatureFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public abstract ISignature Create();
}
