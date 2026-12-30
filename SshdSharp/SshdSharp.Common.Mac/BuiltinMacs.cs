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
using NamedResource = SshdSharp.Common.NamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides easy access to the currently implemented macs
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BuiltinMacs : Sharpen.Enum, MacFactory {
	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinMacs hmacmd5 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_MD5, "HmacMD5", 16, 16).Init("hmacmd5", 0);

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinMacs hmacmd596 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_MD5_96, "HmacMD5", 12, 16).Init("hmacmd596", 1);

	public static readonly BuiltinMacs hmacsha1 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_SHA1, "HmacSHA1", 20, 20).Init("hmacsha1", 2);

	internal sealed class BuiltinMacs_1 : BuiltinMacs, MacInformation {
		internal BuiltinMacs_1(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac() {
			return true;
		}
	}

	public static readonly BuiltinMacs hmacsha1etm = (BuiltinMacs)new BuiltinMacs_1(BuiltinMacs.Constants.ETM_HMAC_SHA1, "HmacSHA1", 20, 20).Init("hmacsha1etm", 3);

	/*
	 * @deprecated
	 * @see        <A HREF="https://issues.apache.org/jira/browse/SSHD-1004">SSHD-1004</A>
	 */
	public static readonly BuiltinMacs hmacsha196 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_SHA1_96, "HmacSHA1", 12, 20).Init("hmacsha196", 4);

	/* See <A HREF="https://tools.ietf.org/html/rfc6668">RFC 6668</A> */
	public static readonly BuiltinMacs hmacsha256 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_SHA2_256, "HmacSHA256", 32, 32).Init("hmacsha256", 5);

	internal sealed class BuiltinMacs_2 : BuiltinMacs, MacInformation {
		internal BuiltinMacs_2(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac() {
			return true;
		}
	}

	public static readonly BuiltinMacs hmacsha256etm = (BuiltinMacs)new BuiltinMacs_2(BuiltinMacs.Constants.ETM_HMAC_SHA2_256, "HmacSHA256", 32, 32).Init("hmacsha256etm", 6);

	/* See <A HREF="https://tools.ietf.org/html/rfc6668">RFC 6668</A> */
	public static readonly BuiltinMacs hmacsha512 = (BuiltinMacs)new BuiltinMacs(BuiltinMacs.Constants.HMAC_SHA2_512, "HmacSHA512", 64, 64).Init("hmacsha512", 7);

	internal sealed class BuiltinMacs_3 : BuiltinMacs, MacInformation {
		internal BuiltinMacs_3(string base0_, string base1_, int base2_, int base3_) : base(base0_, base1_, base2_, base3_) {
		}

		public bool IsEncryptThenMac() {
			return true;
		}
	}

	public static readonly BuiltinMacs hmacsha512etm = (BuiltinMacs)new BuiltinMacs_3(BuiltinMacs.Constants.ETM_HMAC_SHA2_512, "HmacSHA512", 64, 64).Init("hmacsha512etm", 8);

	private static readonly BuiltinMacs[] values_ = { hmacmd5, hmacmd596, hmacsha1, hmacsha1etm, hmacsha196, hmacsha256, hmacsha256etm, hmacsha512, hmacsha512etm };

	public static BuiltinMacs[] Values() {
		return (BuiltinMacs[])values_.Clone();
	}

	public static BuiltinMacs ValueOf(string name) {
		return (BuiltinMacs)Sharpen.Enum.ValueOf(typeof(BuiltinMacs), name);
	}

	public static readonly Set<BuiltinMacs> VALUES = Collections.UnmodifiableSet<BuiltinMacs>(EnumSet.AllOf<BuiltinMacs>(typeof(BuiltinMacs)));

	private static readonly Map<string, MacFactory> EXTENSIONS = new TreeMap<string, MacFactory>(Strings.CASE_INSENSITIVE_ORDER);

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

	public virtual Mac Create() {
		return new BaseMac(GetAlgorithm(), GetBlockSize(), GetDefaultBlockSize(), ((MacInformation)this).IsEncryptThenMac());
	}

	public string GetName() {
		return factoryName;
	}

	public string GetAlgorithm() {
		return algorithm;
	}

	public int GetBlockSize() {
		return bsize;
	}

	public int GetDefaultBlockSize() {
		return defbsize;
	}

	public bool IsSupported() {
		return true;
	}

	public sealed override string ToString() {
		return GetName();
	}

	/*
	 * Registered a {@link NamedFactory} to be available besides the built-in ones when parsing configuration
	 *
	 * @param  extension                The factory to register
	 * @throws IllegalArgumentException if factory instance is {@code null}, or overrides a built-in one or overrides
	 *                                  another registered factory with the same name (case <U>insensitive</U>).
	 */
	public static void RegisterExtension(MacFactory extension) {
		string name = Objects.RequireNonNull<MacFactory>(extension, "No extension provided").GetName();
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
	public static NavigableSet<MacFactory> GetRegisteredExtensions() {
		lock (EXTENSIONS) {
			return GenericUtils.AsSortedSet<MacFactory>(NamedResource.BY_NAME_COMPARATOR, EXTENSIONS.Values());
		}
	}

	/*
	 * Unregisters specified extension
	 *
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The registered extension - {@code null} if not found
	 */
	public static MacFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Remove(name);
		}
	}

	/*
	 * @param  s The {@link Enum}'s name - ignored if {@code null}/empty
	 * @return   The matching {@link org.apache.sshd.common.mac.BuiltinMacs} whose {@link Enum#name()} matches (case
	 *           <U>insensitive</U>) the provided argument - {@code null} if no match
	 */
	public static BuiltinMacs FromString(string s) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		foreach (BuiltinMacs c in VALUES) {
			if (s.EqualsIgnoreCase(c.Name())) {
				return c;
			}
		}
		return null;
	}

	/*
	 * @param  factory The {@link org.apache.sshd.common.NamedFactory} for the MAC - ignored if {@code null}
	 * @return         The matching {@link org.apache.sshd.common.mac.BuiltinMacs} whose factory name matches (case
	 *                 <U>insensitive</U>) the digest factory name
	 * @see            #fromFactoryName(String)
	 */
	public static BuiltinMacs FromFactory(global::SshdSharp.Common.NamedFactory<Mac> factory) {
		if (factory == null) {
			return null;
		}
		else {
			return FromFactoryName(factory.GetName());
		}
	}

	/*
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The matching {@link BuiltinMacs} whose factory name matches (case <U>insensitive</U>) the provided
	 *              name - {@code null} if no match
	 */
	public static BuiltinMacs FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinMacs>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  macs A comma-separated list of MACs' names - ignored if {@code null}/empty
	 * @return      A {@link ParseResult} containing the successfully parsed factories and the unknown ones.
	 *              <B>Note:</B> it is up to caller to ensure that the lists do not contain duplicates
	 */
	public static BuiltinMacs.ParseResult ParseMacsList(string macs) {
		return ParseMacsList(GenericUtils.Split(macs, ','));
	}

	public static BuiltinMacs.ParseResult ParseMacsList(params string[] macs) {
		return ParseMacsList(GenericUtils.IsEmpty<object>((object[])macs) ? Collections.EmptyList<string>() : Arrays.AsList<string>(macs));
	}

	public static BuiltinMacs.ParseResult ParseMacsList(Collection<string> macs) {
		if (GenericUtils.IsEmpty(macs)) {
			return BuiltinMacs.ParseResult.EMPTY;
		}
		List<MacFactory> factories = new ArrayList<MacFactory>(macs.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in macs) {
			MacFactory m = ResolveFactory(name);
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

	/*
	 * @param  name The factory name
	 * @return      The factory or {@code null} if it is neither a built-in one or a registered extension
	 */
	public static MacFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		MacFactory m = FromFactoryName(name);
		if (m != null) {
			return m;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Get(name);
		}
	}

	public sealed class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<Mac, MacFactory> {
		public static readonly BuiltinMacs.ParseResult EMPTY = new BuiltinMacs.ParseResult(Collections.EmptyList<MacFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<MacFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		public const string HMAC_MD5 = "hmac-md5";

		public const string HMAC_MD5_96 = "hmac-md5-96";

		public const string HMAC_SHA1 = "hmac-sha1";

		public const string HMAC_SHA1_96 = "hmac-sha1-96";

		public const string HMAC_SHA2_256 = "hmac-sha2-256";

		public const string HMAC_SHA2_512 = "hmac-sha2-512";

		public const string ETM_HMAC_SHA1 = "hmac-sha1-etm@openssh.com";

		public const string ETM_HMAC_SHA2_256 = "hmac-sha2-256-etm@openssh.com";

		public const string ETM_HMAC_SHA2_512 = "hmac-sha2-512-etm@openssh.com";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}
}
