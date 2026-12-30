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
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides easy access to the currently implemented ciphers
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class BuiltinCiphers : Sharpen.Enum, CipherFactory {
	internal sealed class BuiltinCiphers_1 : BuiltinCiphers {
		internal BuiltinCiphers_1(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new CipherNone();
		}

		public override bool IsSupported() {
			return !SecurityUtils.IsFipsMode();
		}
	}

	public static readonly BuiltinCiphers none = (BuiltinCiphers)new BuiltinCiphers_1(BuiltinCiphers.Constants.NONE, 0, 0, "None", 0, "None", 8).Init("none", 0);

	internal sealed class BuiltinCiphers_2 : BuiltinCiphers {
		internal BuiltinCiphers_2(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCBCCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes128cbc = (BuiltinCiphers)new BuiltinCiphers_2(BuiltinCiphers.Constants.AES128_CBC, 16, 0, "AES", 128, "AES/CBC/NoPadding", 16).Init("aes128cbc", 1);

	internal sealed class BuiltinCiphers_3 : BuiltinCiphers {
		internal BuiltinCiphers_3(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCTRCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes128ctr = (BuiltinCiphers)new BuiltinCiphers_3(BuiltinCiphers.Constants.AES128_CTR, 16, 0, "AES", 128, "AES/CTR/NoPadding", 16).Init("aes128ctr", 2);

	internal sealed class BuiltinCiphers_4 : BuiltinCiphers {
		internal BuiltinCiphers_4(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseGCMCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes128gcm = (BuiltinCiphers)new BuiltinCiphers_4(BuiltinCiphers.Constants.AES128_GCM, 12, 16, "AES", 128, "AES/GCM/NoPadding", 16).Init("aes128gcm", 3);

	internal sealed class BuiltinCiphers_5 : BuiltinCiphers {
		internal BuiltinCiphers_5(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseGCMCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes256gcm = (BuiltinCiphers)new BuiltinCiphers_5(BuiltinCiphers.Constants.AES256_GCM, 12, 16, "AES", 256, "AES/GCM/NoPadding", 16).Init("aes256gcm", 4);

	internal sealed class BuiltinCiphers_6 : BuiltinCiphers {
		internal BuiltinCiphers_6(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCBCCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes192cbc = (BuiltinCiphers)new BuiltinCiphers_6(BuiltinCiphers.Constants.AES192_CBC, 16, 0, "AES", 192, "AES/CBC/NoPadding", 16).Init("aes192cbc", 5);

	internal sealed class BuiltinCiphers_7 : BuiltinCiphers {
		internal BuiltinCiphers_7(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCTRCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes192ctr = (BuiltinCiphers)new BuiltinCiphers_7(BuiltinCiphers.Constants.AES192_CTR, 16, 0, "AES", 192, "AES/CTR/NoPadding", 16).Init("aes192ctr", 6);

	internal sealed class BuiltinCiphers_8 : BuiltinCiphers {
		internal BuiltinCiphers_8(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCBCCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes256cbc = (BuiltinCiphers)new BuiltinCiphers_8(BuiltinCiphers.Constants.AES256_CBC, 16, 0, "AES", 256, "AES/CBC/NoPadding", 16).Init("aes256cbc", 7);

	internal sealed class BuiltinCiphers_9 : BuiltinCiphers {
		internal BuiltinCiphers_9(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCTRCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	public static readonly BuiltinCiphers aes256ctr = (BuiltinCiphers)new BuiltinCiphers_9(BuiltinCiphers.Constants.AES256_CTR, 16, 0, "AES", 256, "AES/CTR/NoPadding", 16).Init("aes256ctr", 8);

	internal sealed class BuiltinCiphers_10 : BuiltinCiphers {
		internal BuiltinCiphers_10(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseRC4Cipher(GetIVSize(), GetKdfSize(), GetKeySize(), GetCipherBlockSize());
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinCiphers arcfour128 = (BuiltinCiphers)new BuiltinCiphers_10(BuiltinCiphers.Constants.ARCFOUR128, 8, 0, "ARCFOUR", 128, "RC4", 8).Init("arcfour128", 9);

	internal sealed class BuiltinCiphers_11 : BuiltinCiphers {
		internal BuiltinCiphers_11(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseRC4Cipher(GetIVSize(), GetKdfSize(), GetKeySize(), GetCipherBlockSize());
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinCiphers arcfour256 = (BuiltinCiphers)new BuiltinCiphers_11(BuiltinCiphers.Constants.ARCFOUR256, 8, 0, "ARCFOUR", 256, "RC4", 8).Init("arcfour256", 10);

	internal sealed class BuiltinCiphers_12 : BuiltinCiphers {
		internal BuiltinCiphers_12(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCBCCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinCiphers blowfishcbc = (BuiltinCiphers)new BuiltinCiphers_12(BuiltinCiphers.Constants.BLOWFISH_CBC, 8, 0, "Blowfish", 128, "Blowfish/CBC/NoPadding", 8).Init("blowfishcbc", 11);

	internal sealed class BuiltinCiphers_13 : BuiltinCiphers {
		internal BuiltinCiphers_13(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new ChaCha20Cipher();
		}

		public override bool IsSupported() {
			return !SecurityUtils.IsFipsMode();
		}
	}

	public static readonly BuiltinCiphers cc20p1305_openssh = (BuiltinCiphers)new BuiltinCiphers_13(BuiltinCiphers.Constants.CC20P1305_OPENSSH, 8, 16, "ChaCha", 512, "ChaCha", 8).Init("cc20p1305_openssh", 12);

	internal sealed class BuiltinCiphers_14 : BuiltinCiphers {
		internal BuiltinCiphers_14(string base0_, int base1_, int base2_, string base3_, int base4_, string base5_, int base6_) : base(base0_, base1_, base2_, base3_, base4_, base5_, base6_) {
		}

		public override Cipher Create() {
			return new BaseCBCCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
		}
	}

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinCiphers tripledescbc = (BuiltinCiphers)new BuiltinCiphers_14(BuiltinCiphers.Constants.TRIPLE_DES_CBC, 8, 0, "DESede", 192, "DESede/CBC/NoPadding", 8).Init("tripledescbc", 13);

	private static readonly BuiltinCiphers[] values_ = { none, aes128cbc, aes128ctr, aes128gcm, aes256gcm, aes192cbc, aes192ctr, aes256cbc, aes256ctr, arcfour128, arcfour256, blowfishcbc, cc20p1305_openssh, tripledescbc };

	public static BuiltinCiphers[] Values() {
		return (BuiltinCiphers[])values_.Clone();
	}

	public static BuiltinCiphers ValueOf(string name) {
		return (BuiltinCiphers)Sharpen.Enum.ValueOf(typeof(BuiltinCiphers), name);
	}

	public static readonly Set<BuiltinCiphers> VALUES = Collections.UnmodifiableSet<BuiltinCiphers>(EnumSet.AllOf<BuiltinCiphers>(typeof(BuiltinCiphers)));

	private static readonly Map<string, CipherFactory> EXTENSIONS = new TreeMap<string, CipherFactory>(Strings.CASE_INSENSITIVE_ORDER);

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

	public string GetName() {
		return factoryName;
	}

	public sealed override string ToString() {
		return GetName();
	}

	/*
	 * @return {@code true} if the current JVM configuration supports this cipher - e.g., AES-256 requires the
	 *         <A HREF="http://www.oracle.com/technetwork/java/javase/downloads/"> Java Cryptography Extension (JCE)</A>
	 */
	public virtual bool IsSupported() {
		bool? value = supported.Get();
		if (value == null) {
			value = Cipher.CheckSupported(this.transformation, this.keySize);
			if (!supported.CompareAndSet(null, value)) {
				value = supported.Get();
			}
		}
		return value.BooleanValue();
	}

	public virtual int GetKeySize() {
		return keySize;
	}

	public virtual int GetIVSize() {
		return ivsize;
	}

	public virtual int GetAuthenticationTagSize() {
		return authSize;
	}

	public virtual int GetKdfSize() {
		return keySize / Byte.SIZE;
	}

	public virtual int GetCipherBlockSize() {
		return blkSize;
	}

	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public virtual string GetTransformation() {
		return transformation;
	}

	public virtual Cipher Create() {
		return new BaseCipher(GetIVSize(), GetAuthenticationTagSize(), GetKdfSize(), GetAlgorithm(), GetKeySize(), GetTransformation(), GetCipherBlockSize());
	}

	/*
	 * Registered a {@link NamedFactory} to be available besides the built-in ones when parsing configuration
	 *
	 * @param  extension                The factory to register
	 * @throws IllegalArgumentException if factory instance is {@code null}, or overrides a built-in one or overrides
	 *                                  another registered factory with the same name (case <U>insensitive</U>).
	 */
	public static void RegisterExtension(CipherFactory extension) {
		string name = Objects.RequireNonNull<CipherFactory>(extension, "No extension provided").GetName();
		ValidateUtils.CheckTrue(FromFactoryName(name) == null, "Extension overrides built-in: %s", name);
		lock (EXTENSIONS) {
			ValidateUtils.CheckTrue(!EXTENSIONS.ContainsKey(name), "Extension overrides existing: %s", name);
			EXTENSIONS.Put(name, extension);
		}
	}

	/*
	 * @return A {@link SortedSet} of the currently registered extensions, sorted according to the factory name (case
	 *         <U>insensitive</U>)
	 */
	public static NavigableSet<CipherFactory> GetRegisteredExtensions() {
		lock (EXTENSIONS) {
			return GenericUtils.AsSortedSet<CipherFactory>(NamedResource.BY_NAME_COMPARATOR, EXTENSIONS.Values());
		}
	}

	/*
	 * Unregisters specified extension
	 *
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The registered extension - {@code null} if not found
	 */
	public static global::SshdSharp.Common.NamedFactory<Cipher> UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Remove(name);
		}
	}

	/*
	 * @param  s The {@link Enum}'s name - ignored if {@code null}/empty
	 * @return   The matching {@link BuiltinCiphers} whose {@link Enum#name()} matches (case <U>insensitive</U>) the
	 *           provided argument - {@code null} if no match
	 */
	public static BuiltinCiphers FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinCiphers c in VALUES) {
			if (s.EqualsIgnoreCase(c.Name())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  factory The {@link NamedFactory} for the cipher - ignored if {@code null}
	 * @return         The matching {@link BuiltinCiphers} whose factory name matches (case <U>insensitive</U>) the
	 *                 cipher factory name
	 * @see            #fromFactoryName(String)
	 */
	public static BuiltinCiphers FromFactory(global::SshdSharp.Common.NamedFactory<Cipher> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.GetName());
		}
	}

	/*
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The matching {@link BuiltinCiphers} whose factory name matches (case <U>insensitive</U>) the
	 *              provided name - {@code null} if no match
	 */
	public static BuiltinCiphers FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinCiphers>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  ciphers A comma-separated list of ciphers' names - ignored if {@code null}/empty
	 * @return         A {@link ParseResult} containing the successfully parsed factories and the unknown ones.
	 *                 <B>Note:</B> it is up to caller to ensure that the lists do not contain duplicates
	 */
	public static BuiltinCiphers.ParseResult ParseCiphersList(string ciphers) {
		return ParseCiphersList(GenericUtils.Split(ciphers, ','));
	}

	public static BuiltinCiphers.ParseResult ParseCiphersList(params string[] ciphers) {
		return ParseCiphersList(GenericUtils.IsEmpty<object>((object[])ciphers) ? Collections.EmptyList<string>() : Arrays.AsList<string>(ciphers));
	}

	public static BuiltinCiphers.ParseResult ParseCiphersList(Collection<string> ciphers) {
		if (GenericUtils.IsEmpty(ciphers)) {
			return BuiltinCiphers.ParseResult.EMPTY;
		}
		List<CipherFactory> factories = new ArrayList<CipherFactory>(ciphers.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in ciphers) {
			CipherFactory c = ResolveFactory(name);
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

	/*
	 * @param  name The factory name
	 * @return      The factory or {@code null} if it is neither a built-in one or a registered extension
	 */
	public static CipherFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		CipherFactory c = FromFactoryName(name);
		if (c != null) {
			return c;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Get(name);
		}
	}

	/*
	 * Holds the result of {@link BuiltinCiphers#parseCiphersList(String)}
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<Cipher, CipherFactory> {
		public static readonly BuiltinCiphers.ParseResult EMPTY = new BuiltinCiphers.ParseResult(Collections.EmptyList<CipherFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<CipherFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		public const string NONE = "none";

		public static readonly Pattern NONE_CIPHER_PATTERN = Pattern.Compile("(^|.*,)" + NONE + "($|,.*)");

		public const string AES128_CBC = "aes128-cbc";

		public const string AES128_CTR = "aes128-ctr";

		public const string AES128_GCM = "aes128-gcm@openssh.com";

		public const string AES192_CBC = "aes192-cbc";

		public const string AES192_CTR = "aes192-ctr";

		public const string AES256_CBC = "aes256-cbc";

		public const string AES256_CTR = "aes256-ctr";

		public const string AES256_GCM = "aes256-gcm@openssh.com";

		public const string ARCFOUR128 = "arcfour128";

		public const string ARCFOUR256 = "arcfour256";

		public const string BLOWFISH_CBC = "blowfish-cbc";

		public const string CC20P1305_OPENSSH = "chacha20-poly1305@openssh.com";

		public const string TRIPLE_DES_CBC = "3des-cbc";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}

		/*
		 * @param  s A comma-separated list of ciphers - ignored if {@code null}/empty
		 * @return   {@code true} if the {@link #NONE} cipher name appears in it
		 */
		public static bool IsNoneCipherIncluded(string s) {
			if (GenericUtils.IsEmpty(Strings.Chars(s))) {
				return false;
			}
			Matcher m = NONE_CIPHER_PATTERN.Matcher(Strings.Chars(s));
			return m.Matches();
		}
	}
}
