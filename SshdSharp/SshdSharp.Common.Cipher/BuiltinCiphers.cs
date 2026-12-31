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
namespace SshdSharp.Common.Cipher;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using INamedResource = SshdSharp.Common.INamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides easy access to the currently implemented ciphers</summary>
public abstract class BuiltinCiphers : Sharpen.Enum, ICipherFactory {
	internal sealed class BuiltinCiphers_1 : BuiltinCiphers {
		internal BuiltinCiphers_1(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new CipherNone();
		}

		public override bool IsSupported => !SecurityUtils.IsFipsMode();
	}

	public static readonly BuiltinCiphers none = (BuiltinCiphers)new BuiltinCiphers_1(BuiltinCiphers.Constants.None, 0, 0, "None", 0, "None", 8).Init("none", 0);

	internal sealed class BuiltinCiphers_2 : BuiltinCiphers {
		internal BuiltinCiphers_2(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCBCCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes128cbc = (BuiltinCiphers)new BuiltinCiphers_2(BuiltinCiphers.Constants.Aes128Cbc, 16, 0, "AES", 128, "AES/CBC/NoPadding", 16).Init("aes128cbc", 1);

	internal sealed class BuiltinCiphers_3 : BuiltinCiphers {
		internal BuiltinCiphers_3(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCTRCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes128ctr = (BuiltinCiphers)new BuiltinCiphers_3(BuiltinCiphers.Constants.Aes128Ctr, 16, 0, "AES", 128, "AES/CTR/NoPadding", 16).Init("aes128ctr", 2);

	internal sealed class BuiltinCiphers_4 : BuiltinCiphers {
		internal BuiltinCiphers_4(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseGCMCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes128gcm = (BuiltinCiphers)new BuiltinCiphers_4(BuiltinCiphers.Constants.Aes128Gcm, 12, 16, "AES", 128, "AES/GCM/NoPadding", 16).Init("aes128gcm", 3);

	internal sealed class BuiltinCiphers_5 : BuiltinCiphers {
		internal BuiltinCiphers_5(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseGCMCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes256gcm = (BuiltinCiphers)new BuiltinCiphers_5(BuiltinCiphers.Constants.Aes256Gcm, 12, 16, "AES", 256, "AES/GCM/NoPadding", 16).Init("aes256gcm", 4);

	internal sealed class BuiltinCiphers_6 : BuiltinCiphers {
		internal BuiltinCiphers_6(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCBCCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes192cbc = (BuiltinCiphers)new BuiltinCiphers_6(BuiltinCiphers.Constants.Aes192Cbc, 16, 0, "AES", 192, "AES/CBC/NoPadding", 16).Init("aes192cbc", 5);

	internal sealed class BuiltinCiphers_7 : BuiltinCiphers {
		internal BuiltinCiphers_7(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCTRCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes192ctr = (BuiltinCiphers)new BuiltinCiphers_7(BuiltinCiphers.Constants.Aes192Ctr, 16, 0, "AES", 192, "AES/CTR/NoPadding", 16).Init("aes192ctr", 6);

	internal sealed class BuiltinCiphers_8 : BuiltinCiphers {
		internal BuiltinCiphers_8(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCBCCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes256cbc = (BuiltinCiphers)new BuiltinCiphers_8(BuiltinCiphers.Constants.Aes256Cbc, 16, 0, "AES", 256, "AES/CBC/NoPadding", 16).Init("aes256cbc", 7);

	internal sealed class BuiltinCiphers_9 : BuiltinCiphers {
		internal BuiltinCiphers_9(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCTRCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	public static readonly BuiltinCiphers aes256ctr = (BuiltinCiphers)new BuiltinCiphers_9(BuiltinCiphers.Constants.Aes256Ctr, 16, 0, "AES", 256, "AES/CTR/NoPadding", 16).Init("aes256ctr", 8);

	internal sealed class BuiltinCiphers_10 : BuiltinCiphers {
		internal BuiltinCiphers_10(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseRC4Cipher(IVSize, KdfSize, KeySize, CipherBlockSize);
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinCiphers arcfour128 = (BuiltinCiphers)new BuiltinCiphers_10(BuiltinCiphers.Constants.Arcfour128, 8, 0, "ARCFOUR", 128, "RC4", 8).Init("arcfour128", 9);

	internal sealed class BuiltinCiphers_11 : BuiltinCiphers {
		internal BuiltinCiphers_11(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseRC4Cipher(IVSize, KdfSize, KeySize, CipherBlockSize);
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinCiphers arcfour256 = (BuiltinCiphers)new BuiltinCiphers_11(BuiltinCiphers.Constants.Arcfour256, 8, 0, "ARCFOUR", 256, "RC4", 8).Init("arcfour256", 10);

	internal sealed class BuiltinCiphers_12 : BuiltinCiphers {
		internal BuiltinCiphers_12(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCBCCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinCiphers blowfishcbc = (BuiltinCiphers)new BuiltinCiphers_12(BuiltinCiphers.Constants.BlowfishCbc, 8, 0, "Blowfish", 128, "Blowfish/CBC/NoPadding", 8).Init("blowfishcbc", 11);

	internal sealed class BuiltinCiphers_13 : BuiltinCiphers {
		internal BuiltinCiphers_13(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new ChaCha20Cipher();
		}

		public override bool IsSupported => !SecurityUtils.IsFipsMode();
	}

	public static readonly BuiltinCiphers cc20p1305_openssh = (BuiltinCiphers)new BuiltinCiphers_13(BuiltinCiphers.Constants.Cc20p1305Openssh, 8, 16, "ChaCha", 512, "ChaCha", 8).Init("cc20p1305_openssh", 12);

	internal sealed class BuiltinCiphers_14 : BuiltinCiphers {
		internal BuiltinCiphers_14(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override ICipher Create() {
			return new BaseCBCCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
		}
	}

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinCiphers tripledescbc = (BuiltinCiphers)new BuiltinCiphers_14(BuiltinCiphers.Constants.TripleDesCbc, 8, 0, "DESede", 192, "DESede/CBC/NoPadding", 8).Init("tripledescbc", 13);

	private static readonly BuiltinCiphers[] values_ = { none, aes128cbc, aes128ctr, aes128gcm, aes256gcm, aes192cbc, aes192ctr, aes256cbc, aes256ctr, arcfour128, arcfour256, blowfishcbc, cc20p1305_openssh, tripledescbc };

	public static BuiltinCiphers[] Values() {
		return (BuiltinCiphers[])values_.Clone();
	}

	public static BuiltinCiphers ValueOf(string name) {
		return (BuiltinCiphers)Sharpen.Enum.ValueOf(typeof(BuiltinCiphers), name);
	}

	public static readonly Set<BuiltinCiphers> VALUES = Collections.UnmodifiableSet<BuiltinCiphers>(EnumSet.AllOf<BuiltinCiphers>(typeof(BuiltinCiphers)));

	[Sharpen.JavaName("EXTENSIONS")] private static readonly Map<string, ICipherFactory> Extensions = new TreeMap<string, ICipherFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string factoryName;

	private readonly int ivsize;

	private readonly int authSize;

	private readonly int keySize;

	private readonly int blkSize;

	private readonly string algorithm;

	private readonly string transformation;

	private readonly AtomicReference<bool?> supported = new AtomicReference<bool?>();

	internal BuiltinCiphers(string factoryName, int ivsize, int authSize, string algorithm, int keySizeInBits, string transformation, int blkSize) {
		this.factoryName = factoryName;
		this.ivsize = ivsize;
		this.authSize = authSize;
		this.keySize = keySizeInBits;
		this.algorithm = algorithm;
		this.transformation = transformation;
		this.blkSize = blkSize;
	}

	public string Name => factoryName;

	public sealed override string ToString() {
		return Name;
	}

	/// <summary>
	/// <c>true</c> if the current JVM configuration supports this cipher - e.g., AES-256 requires the
	///          Java Cryptography Extension (JCE)
	/// </summary>
	/// <value>
	/// <c>true</c> if the current JVM configuration supports this cipher - e.g., AES-256 requires the
	///          Java Cryptography Extension (JCE)
	/// </value>
	public virtual bool IsSupported {
		get {
			bool? value = supported.Get();
			if (value == null) {
				value = ICipher.CheckSupported(this.transformation, this.keySize);
				if (!supported.CompareAndSet(null, value)) {
					value = supported.Get();
				}
			}
			return value.BooleanValue();
		}
	}

	public virtual int KeySize => keySize;

	public virtual int IVSize => ivsize;

	public virtual int AuthenticationTagSize => authSize;

	public virtual int KdfSize => keySize / Byte.SIZE;

	public virtual int CipherBlockSize => blkSize;

	public virtual string Algorithm => algorithm;

	public virtual string Transformation => transformation;

	public virtual ICipher Create() {
		return new BaseCipher(IVSize, AuthenticationTagSize, KdfSize, Algorithm, KeySize, Transformation, CipherBlockSize);
	}

	/// <summary>
	/// Registered a <see cref="global::SshdSharp.Common.INamedFactory{T}"/> to be available besides the built-in ones when parsing configuration
	/// </summary>
	/// <param name="extension">The factory to register</param>
	/// <exception cref="System.ArgumentException">
	/// if factory instance is <c>null</c>, or overrides a built-in one or overrides
	///                                  another registered factory with the same name (case insensitive).
	/// </exception>
	public static void RegisterExtension(ICipherFactory extension) {
		string name = Objects.RequireNonNull<ICipherFactory>(extension, "No extension provided").Name;
		ValidateUtils.CheckTrue(FromFactoryName(name) == null, "Extension overrides built-in: %s", name);
		lock (Extensions) {
			ValidateUtils.CheckTrue(!Extensions.ContainsKey(name), "Extension overrides existing: %s", name);
			Extensions.Put(name, extension);
		}
	}

	/// <returns>
	/// A <c>SortedSet</c> of the currently registered extensions, sorted according to the factory name (case
	///         insensitive)
	/// </returns>
	public static NavigableSet<ICipherFactory> GetRegisteredExtensions() {
		lock (Extensions) {
			return GenericUtils.AsSortedSet<ICipherFactory>(INamedResource.ByNameComparator, Extensions.Values());
		}
	}

	/// <summary>Unregisters specified extension</summary>
	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>The registered extension - <c>null</c> if not found</returns>
	public static global::SshdSharp.Common.INamedFactory<ICipher> UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (Extensions) {
			return Extensions.Remove(name);
		}
	}

	/// <param name="s">The <c>Enum</c>'s name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinCiphers"/> whose <c>Enum.name()</c> matches (case insensitive) the
	///           provided argument - <c>null</c> if no match
	/// </returns>
	public static BuiltinCiphers FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinCiphers c in VALUES) {
			if (s.EqualsIgnoreCase(((Sharpen.Enum)c).Name())) {
				return c;
			}
		}
		return null;
	}

	/// <param name="factory">
	/// The <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the cipher - ignored if <c>null</c>
	/// </param>
	/// <returns>
	/// The matching <see cref="BuiltinCiphers"/> whose factory name matches (case insensitive) the
	///                 cipher factory name
	/// </returns>
	/// <seealso cref="BuiltinCiphers.FromFactoryName"/>
	public static BuiltinCiphers FromFactory(global::SshdSharp.Common.INamedFactory<ICipher> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.Name);
		}
	}

	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinCiphers"/> whose factory name matches (case insensitive) the
	///              provided name - <c>null</c> if no match
	/// </returns>
	public static BuiltinCiphers FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinCiphers>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="ciphers">A comma-separated list of ciphers' names - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <see cref="BuiltinCiphers.ParseResult"/> containing the successfully parsed factories and the unknown ones.
	///                 Note: it is up to caller to ensure that the lists do not contain duplicates
	/// </returns>
	public static BuiltinCiphers.ParseResult ParseCiphersList(string ciphers) {
		return ParseCiphersList(GenericUtils.Split(ciphers, ','));
	}

	public static BuiltinCiphers.ParseResult ParseCiphersList(params string[] ciphers) {
		return ParseCiphersList(GenericUtils.IsEmpty<object>((object[])ciphers) ? Collections.EmptyList<string>() : Arrays.AsList<string>(ciphers));
	}

	public static BuiltinCiphers.ParseResult ParseCiphersList(Collection<string> ciphers) {
		if (GenericUtils.IsEmpty(ciphers)) {
			return BuiltinCiphers.ParseResult.Empty;
		}
		List<ICipherFactory> factories = new ArrayList<ICipherFactory>(ciphers.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in ciphers) {
			ICipherFactory c = ResolveFactory(name);
			if (c != null) {
				factories.Add(c);
			}
			else {
				// replace the (unmodifiable) empty list with a real one
				if (unknown.IsEmpty()) {
					unknown = new ArrayList<string>();
				}
				unknown.Add(name);
			}
		}
		return new BuiltinCiphers.ParseResult(factories, unknown);
	}

	/// <param name="name">The factory name</param>
	/// <returns>The factory or <c>null</c> if it is neither a built-in one or a registered extension</returns>
	public static ICipherFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		ICipherFactory c = FromFactoryName(name);
		if (c != null) {
			return c;
		}
		lock (Extensions) {
			return Extensions.Get(name);
		}
	}

	/// <summary>Holds the result of <see cref="BuiltinCiphers.ParseCiphersList"/></summary>
	public class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<ICipher, ICipherFactory> {
		[Sharpen.JavaName("EMPTY")] public static readonly BuiltinCiphers.ParseResult Empty = new BuiltinCiphers.ParseResult(Collections.EmptyList<ICipherFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<ICipherFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		[Sharpen.JavaName("NONE")] public const string None = "none";

		[Sharpen.JavaName("NONE_CIPHER_PATTERN")] public static readonly Pattern NoneCipherPattern = Pattern.Compile("(^|.*,)" + None + "($|,.*)");

		[Sharpen.JavaName("AES128_CBC")] public const string Aes128Cbc = "aes128-cbc";

		[Sharpen.JavaName("AES128_CTR")] public const string Aes128Ctr = "aes128-ctr";

		[Sharpen.JavaName("AES128_GCM")] public const string Aes128Gcm = "aes128-gcm@openssh.com";

		[Sharpen.JavaName("AES192_CBC")] public const string Aes192Cbc = "aes192-cbc";

		[Sharpen.JavaName("AES192_CTR")] public const string Aes192Ctr = "aes192-ctr";

		[Sharpen.JavaName("AES256_CBC")] public const string Aes256Cbc = "aes256-cbc";

		[Sharpen.JavaName("AES256_CTR")] public const string Aes256Ctr = "aes256-ctr";

		[Sharpen.JavaName("AES256_GCM")] public const string Aes256Gcm = "aes256-gcm@openssh.com";

		[Sharpen.JavaName("ARCFOUR128")] public const string Arcfour128 = "arcfour128";

		[Sharpen.JavaName("ARCFOUR256")] public const string Arcfour256 = "arcfour256";

		[Sharpen.JavaName("BLOWFISH_CBC")] public const string BlowfishCbc = "blowfish-cbc";

		[Sharpen.JavaName("CC20P1305_OPENSSH")] public const string Cc20p1305Openssh = "chacha20-poly1305@openssh.com";

		[Sharpen.JavaName("TRIPLE_DES_CBC")] public const string TripleDesCbc = "3des-cbc";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}

		/// <param name="s">A comma-separated list of ciphers - ignored if <c>null</c>/empty</param>
		/// <returns><c>true</c> if the <see cref="BuiltinCiphers.Constants.None"/> cipher name appears in it</returns>
		public static bool IsNoneCipherIncluded(string s) {
			if (GenericUtils.IsEmpty(Strings.Chars(s))) {
				return false;
			}
			Matcher m = NoneCipherPattern.Matcher(Strings.Chars(s));
			return m.Matches();
		}
	}
}
