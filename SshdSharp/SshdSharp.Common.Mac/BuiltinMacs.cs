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
namespace SshdSharp.Common.Mac;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using INamedResource = SshdSharp.Common.INamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides easy access to the currently implemented macs</summary>
public class BuiltinMacs : Sharpen.Enum, IMacFactory {
	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinMacs hmacmd5 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacMd5, "HmacMD5", 16, 16).Init("hmacmd5", 0);

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinMacs hmacmd596 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacMd5_96, "HmacMD5", 12, 16).Init("hmacmd596", 1);

	public static readonly BuiltinMacs hmacsha1 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacSha1, "HmacSHA1", 20, 20).Init("hmacsha1", 2);

	internal sealed class BuiltinMacs_1 : BuiltinMacs, IMacInformation {
		internal BuiltinMacs_1(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac => true;
	}

	public static readonly BuiltinMacs hmacsha1etm = (BuiltinMacs)new BuiltinMacs_1(BuiltinMacs.Constants.EtmHmacSha1, "HmacSHA1", 20, 20).Init("hmacsha1etm", 3);

	/// <remarks>Deprecated.</remarks>
	public static readonly BuiltinMacs hmacsha196 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacSha1_96, "HmacSHA1", 12, 20).Init("hmacsha196", 4);

	/// <summary>See RFC 6668</summary>
	public static readonly BuiltinMacs hmacsha256 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacSha2_256, "HmacSHA256", 32, 32).Init("hmacsha256", 5);

	internal sealed class BuiltinMacs_2 : BuiltinMacs, IMacInformation {
		internal BuiltinMacs_2(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac => true;
	}

	public static readonly BuiltinMacs hmacsha256etm = (BuiltinMacs)new BuiltinMacs_2(BuiltinMacs.Constants.EtmHmacSha2_256, "HmacSHA256", 32, 32).Init("hmacsha256etm", 6);

	/// <summary>See RFC 6668</summary>
	public static readonly BuiltinMacs hmacsha512 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HmacSha2_512, "HmacSHA512", 64, 64).Init("hmacsha512", 7);

	internal sealed class BuiltinMacs_3 : BuiltinMacs, IMacInformation {
		internal BuiltinMacs_3(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac => true;
	}

	public static readonly BuiltinMacs hmacsha512etm = (BuiltinMacs)new BuiltinMacs_3(BuiltinMacs.Constants.EtmHmacSha2_512, "HmacSHA512", 64, 64).Init("hmacsha512etm", 8);

	private static readonly BuiltinMacs[] values_ = { hmacmd5, hmacmd596, hmacsha1, hmacsha1etm, hmacsha196, hmacsha256, hmacsha256etm, hmacsha512, hmacsha512etm };

	public static BuiltinMacs[] Values() {
		return (BuiltinMacs[])values_.Clone();
	}

	public static BuiltinMacs ValueOf(string name) {
		return (BuiltinMacs)Sharpen.Enum.ValueOf(typeof(BuiltinMacs), name);
	}

	public static readonly Set<BuiltinMacs> VALUES = Collections.UnmodifiableSet<BuiltinMacs>(EnumSet.AllOf<BuiltinMacs>(typeof(BuiltinMacs)));

	[Sharpen.JavaName("EXTENSIONS")] private static readonly Map<string, IMacFactory> Extensions = new TreeMap<string, IMacFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string factoryName;

	private readonly string algorithm;

	private readonly int defbsize;

	private readonly int bsize;

	internal BuiltinMacs(string factoryName, string algorithm, int bsize, int defbsize) {
		this.factoryName = factoryName;
		this.algorithm = algorithm;
		this.bsize = bsize;
		this.defbsize = defbsize;
	}

	public virtual IMac Create() {
		return new BaseMac(Algorithm, BlockSize, DefaultBlockSize, ((IMacInformation)this).IsEncryptThenMac);
	}

	public string Name => factoryName;

	public string Algorithm => algorithm;

	public int BlockSize => bsize;

	public int DefaultBlockSize => defbsize;

	public bool IsSupported => true;

	public sealed override string ToString() {
		return Name;
	}

	/// <summary>
	/// Registered a <see cref="global::SshdSharp.Common.INamedFactory{T}"/> to be available besides the built-in ones when parsing configuration
	/// </summary>
	/// <param name="extension">The factory to register</param>
	/// <exception cref="System.ArgumentException">
	/// if factory instance is <c>null</c>, or overrides a built-in one or overrides
	///                                  another registered factory with the same name (case insensitive).
	/// </exception>
	public static void RegisterExtension(IMacFactory extension) {
		string name = Objects.RequireNonNull<IMacFactory>(extension, "No extension provided").Name;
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
	public static NavigableSet<IMacFactory> GetRegisteredExtensions() {
		lock (Extensions) {
			return GenericUtils.AsSortedSet<IMacFactory>(INamedResource.ByNameComparator, Extensions.Values());
		}
	}

	/// <summary>Unregisters specified extension</summary>
	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>The registered extension - <c>null</c> if not found</returns>
	public static IMacFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (Extensions) {
			return Extensions.Remove(name);
		}
	}

	/// <param name="s">The <c>Enum</c>'s name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinMacs"/> whose <c>Enum.name()</c> matches (case
	///           insensitive) the provided argument - <c>null</c> if no match
	/// </returns>
	public static BuiltinMacs FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinMacs c in VALUES) {
			if (s.EqualsIgnoreCase(((Sharpen.Enum)c).Name())) {
				return c;
			}
		}
		return null;
	}

	/// <param name="factory">
	/// The <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the MAC - ignored if <c>null</c>
	/// </param>
	/// <returns>
	/// The matching <see cref="BuiltinMacs"/> whose factory name matches (case
	///                 insensitive) the digest factory name
	/// </returns>
	/// <seealso cref="BuiltinMacs.FromFactoryName"/>
	public static BuiltinMacs FromFactory(global::SshdSharp.Common.INamedFactory<IMac> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.Name);
		}
	}

	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="BuiltinMacs"/> whose factory name matches (case insensitive) the provided
	///              name - <c>null</c> if no match
	/// </returns>
	public static BuiltinMacs FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinMacs>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="macs">A comma-separated list of MACs' names - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <see cref="BuiltinMacs.ParseResult"/> containing the successfully parsed factories and the unknown ones.
	///              Note: it is up to caller to ensure that the lists do not contain duplicates
	/// </returns>
	public static BuiltinMacs.ParseResult ParseMacsList(string macs) {
		return ParseMacsList(GenericUtils.Split(macs, ','));
	}

	public static BuiltinMacs.ParseResult ParseMacsList(params string[] macs) {
		return ParseMacsList(GenericUtils.IsEmpty<object>((object[])macs) ? Collections.EmptyList<string>() : Arrays.AsList<string>(macs));
	}

	public static BuiltinMacs.ParseResult ParseMacsList(Collection<string> macs) {
		if (GenericUtils.IsEmpty(macs)) {
			return BuiltinMacs.ParseResult.Empty;
		}
		List<IMacFactory> factories = new ArrayList<IMacFactory>(macs.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in macs) {
			IMacFactory m = ResolveFactory(name);
			if (m != null) {
				factories.Add(m);
			}
			else {
				// replace the (unmodifiable) empty list with a real one
				if (unknown.IsEmpty()) {
					unknown = new ArrayList<string>();
				}
				unknown.Add(name);
			}
		}
		return new BuiltinMacs.ParseResult(factories, unknown);
	}

	/// <param name="name">The factory name</param>
	/// <returns>The factory or <c>null</c> if it is neither a built-in one or a registered extension</returns>
	public static IMacFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		IMacFactory m = FromFactoryName(name);
		if (m != null) {
			return m;
		}
		lock (Extensions) {
			return Extensions.Get(name);
		}
	}

	public sealed class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<IMac, IMacFactory> {
		[Sharpen.JavaName("EMPTY")] public static readonly BuiltinMacs.ParseResult Empty = new BuiltinMacs.ParseResult(Collections.EmptyList<IMacFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<IMacFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		[Sharpen.JavaName("HMAC_MD5")] public const string HmacMd5 = "hmac-md5";

		[Sharpen.JavaName("HMAC_MD5_96")] public const string HmacMd5_96 = "hmac-md5-96";

		[Sharpen.JavaName("HMAC_SHA1")] public const string HmacSha1 = "hmac-sha1";

		[Sharpen.JavaName("HMAC_SHA1_96")] public const string HmacSha1_96 = "hmac-sha1-96";

		[Sharpen.JavaName("HMAC_SHA2_256")] public const string HmacSha2_256 = "hmac-sha2-256";

		[Sharpen.JavaName("HMAC_SHA2_512")] public const string HmacSha2_512 = "hmac-sha2-512";

		[Sharpen.JavaName("ETM_HMAC_SHA1")] public const string EtmHmacSha1 = "hmac-sha1-etm@openssh.com";

		[Sharpen.JavaName("ETM_HMAC_SHA2_256")] public const string EtmHmacSha2_256 = "hmac-sha2-256-etm@openssh.com";

		[Sharpen.JavaName("ETM_HMAC_SHA2_512")] public const string EtmHmacSha2_512 = "hmac-sha2-512-etm@openssh.com";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
