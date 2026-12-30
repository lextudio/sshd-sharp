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
namespace SshdSharp.Common.Compression;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class BuiltinCompressions : Sharpen.Enum, CompressionFactory {
	internal sealed class BuiltinCompressions_1 : BuiltinCompressions {
		internal BuiltinCompressions_1(string base0_) : base(base0_) {
		}

		public override Compression Create() {
			return new CompressionNone();
		}

		public override bool IsCompressionExecuted() {
			return false;
		}
	}

	public static readonly BuiltinCompressions none = (BuiltinCompressions)new BuiltinCompressions_1(BuiltinCompressions.Constants.NONE).Init("none", 0);

	internal sealed class BuiltinCompressions_2 : BuiltinCompressions {
		internal BuiltinCompressions_2(string base0_) : base(base0_) {
		}

		public override Compression Create() {
			return new CompressionZlib();
		}
	}

	public static readonly BuiltinCompressions zlib = (BuiltinCompressions)new BuiltinCompressions_2(BuiltinCompressions.Constants.ZLIB).Init("zlib", 1);

	internal sealed class BuiltinCompressions_3 : BuiltinCompressions {
		internal BuiltinCompressions_3(string base0_) : base(base0_) {
		}

		public override Compression Create() {
			return new CompressionDelayedZlib();
		}

		public override bool IsDelayed() {
			return true;
		}
	}

	public static readonly BuiltinCompressions delayedZlib = (BuiltinCompressions)new BuiltinCompressions_3(BuiltinCompressions.Constants.DELAYED_ZLIB).Init("delayedZlib", 2);

	private static readonly BuiltinCompressions[] values_ = { none, zlib, delayedZlib };

	public static BuiltinCompressions[] Values() {
		return (BuiltinCompressions[])values_.Clone();
	}

	public static BuiltinCompressions ValueOf(string name) {
		return (BuiltinCompressions)Sharpen.Enum.ValueOf(typeof(BuiltinCompressions), name);
	}

	public static readonly Set<BuiltinCompressions> VALUES = Collections.UnmodifiableSet<BuiltinCompressions>(EnumSet.AllOf<BuiltinCompressions>(typeof(BuiltinCompressions)));

	private static readonly Map<string, CompressionFactory> EXTENSIONS = new TreeMap<string, CompressionFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string name;

	internal BuiltinCompressions(string n) {
		name = n;
	}

	public string GetName() {
		return name;
	}

	public virtual bool IsDelayed() {
		return false;
	}

	public virtual bool IsCompressionExecuted() {
		return true;
	}

	public sealed override string ToString() {
		return GetName();
	}

	public bool IsSupported() {
		return true;
	}

	/*
	 * Registered a {@link org.apache.sshd.common.NamedFactory} to be available besides the built-in ones when parsing
	 * configuration
	 *
	 * @param  extension                The factory to register
	 * @throws IllegalArgumentException if factory instance is {@code null}, or overrides a built-in one or overrides
	 *                                  another registered factory with the same name (case <U>insensitive</U>).
	 */
	public static void RegisterExtension(CompressionFactory extension) {
		string name = Objects.RequireNonNull<CompressionFactory>(extension, "No extension provided").GetName();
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
	public static NavigableSet<CompressionFactory> GetRegisteredExtensions() {
		lock (EXTENSIONS) {
			return GenericUtils.AsSortedSet<CompressionFactory>(NamedResource.BY_NAME_COMPARATOR, EXTENSIONS.Values());
		}
	}

	/*
	 * Unregisters specified extension
	 *
	 * @param  name The factory name - ignored if {@code null}/empty
	 * @return      The registered extension - {@code null} if not found
	 */
	public static CompressionFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Remove(name);
		}
	}

	public static BuiltinCompressions FromFactoryName(string name) {
		return NamedResource.FindByName<BuiltinCompressions>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/*
	 * @param  compressions A comma-separated list of Compressions' names - ignored if {@code null}/empty
	 * @return              A {@link ParseResult} containing the successfully parsed factories and the unknown ones.
	 *                      <B>Note:</B> it is up to caller to ensure that the lists do not contain duplicates
	 */
	public static BuiltinCompressions.ParseResult ParseCompressionsList(string compressions) {
		return ParseCompressionsList(GenericUtils.Split(compressions, ','));
	}

	public static BuiltinCompressions.ParseResult ParseCompressionsList(params string[] compressions) {
		return ParseCompressionsList(GenericUtils.IsEmpty<object>((object[])compressions) ? Collections.EmptyList<string>() : Arrays.AsList<string>(compressions));
	}

	public static BuiltinCompressions.ParseResult ParseCompressionsList(Collection<string> compressions) {
		if (GenericUtils.IsEmpty(compressions)) {
			return BuiltinCompressions.ParseResult.EMPTY;
		}
		List<CompressionFactory> factories = new ArrayList<CompressionFactory>(compressions.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in compressions) {
			CompressionFactory c = ResolveFactory(name);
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
		return new BuiltinCompressions.ParseResult(factories, unknown);
	}

	/*
	 * @param  name The factory name
	 * @return      The factory or {@code null} if it is neither a built-in one or a registered extension
	 */
	public static CompressionFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		CompressionFactory c = FromFactoryName(name);
		if (c != null) {
			return c;
		}
		lock (EXTENSIONS) {
			return EXTENSIONS.Get(name);
		}
	}

	/*
	 * Holds the result of {@link BuiltinCompressions#parseCompressionsList(String)}
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<Compression, CompressionFactory> {
		public static readonly BuiltinCompressions.ParseResult EMPTY = new BuiltinCompressions.ParseResult(Collections.EmptyList<CompressionFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<CompressionFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		public const string NONE = "none";

		public const string ZLIB = "zlib";

		public const string DELAYED_ZLIB = "zlib@openssh.com";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	public abstract Compression Create();
}
