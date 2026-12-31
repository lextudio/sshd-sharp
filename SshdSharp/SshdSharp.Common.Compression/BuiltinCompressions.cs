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
using INamedResource = SshdSharp.Common.INamedResource;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class BuiltinCompressions : Sharpen.Enum, ICompressionFactory {
	internal sealed class BuiltinCompressions_1 : BuiltinCompressions {
		internal BuiltinCompressions_1(string base0_) : base(base0_) {
		}

		public override ICompression Create() {
			return new CompressionNone();
		}

		public override bool IsCompressionExecuted => false;
	}

	public static readonly BuiltinCompressions none = (BuiltinCompressions)new BuiltinCompressions_1(BuiltinCompressions.Constants.None).Init("none", 0);

	internal sealed class BuiltinCompressions_2 : BuiltinCompressions {
		internal BuiltinCompressions_2(string base0_) : base(base0_) {
		}

		public override ICompression Create() {
			return new CompressionZlib();
		}
	}

	public static readonly BuiltinCompressions zlib = (BuiltinCompressions)new BuiltinCompressions_2(BuiltinCompressions.Constants.Zlib).Init("zlib", 1);

	internal sealed class BuiltinCompressions_3 : BuiltinCompressions {
		internal BuiltinCompressions_3(string base0_) : base(base0_) {
		}

		public override ICompression Create() {
			return new CompressionDelayedZlib();
		}

		public override bool IsDelayed => true;
	}

	public static readonly BuiltinCompressions delayedZlib = (BuiltinCompressions)new BuiltinCompressions_3(BuiltinCompressions.Constants.DelayedZlib).Init("delayedZlib", 2);

	private static readonly BuiltinCompressions[] values_ = { none, zlib, delayedZlib };

	public static BuiltinCompressions[] Values() {
		return (BuiltinCompressions[])values_.Clone();
	}

	public static BuiltinCompressions ValueOf(string name) {
		return (BuiltinCompressions)Sharpen.Enum.ValueOf(typeof(BuiltinCompressions), name);
	}

	public static readonly Set<BuiltinCompressions> VALUES = Collections.UnmodifiableSet<BuiltinCompressions>(EnumSet.AllOf<BuiltinCompressions>(typeof(BuiltinCompressions)));

	[Sharpen.JavaName("EXTENSIONS")] private static readonly Map<string, ICompressionFactory> Extensions = new TreeMap<string, ICompressionFactory>(Strings.CASE_INSENSITIVE_ORDER);

	private readonly string name;

	internal BuiltinCompressions(string n) {
		name = n;
	}

	public string Name => name;

	public virtual bool IsDelayed => false;

	public virtual bool IsCompressionExecuted => true;

	public sealed override string ToString() {
		return Name;
	}

	public bool IsSupported => true;

	/// <summary>
	/// Registered a <see cref="global::SshdSharp.Common.INamedFactory{T}"/> to be available besides the built-in ones when parsing
	/// configuration
	/// </summary>
	/// <param name="extension">The factory to register</param>
	/// <exception cref="System.ArgumentException">
	/// if factory instance is <c>null</c>, or overrides a built-in one or overrides
	///                                  another registered factory with the same name (case insensitive).
	/// </exception>
	public static void RegisterExtension(ICompressionFactory extension) {
		string name = Objects.RequireNonNull<ICompressionFactory>(extension, "No extension provided").Name;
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
	public static NavigableSet<ICompressionFactory> GetRegisteredExtensions() {
		lock (Extensions) {
			return GenericUtils.AsSortedSet<ICompressionFactory>(INamedResource.ByNameComparator, Extensions.Values());
		}
	}

	/// <summary>Unregisters specified extension</summary>
	/// <param name="name">The factory name - ignored if <c>null</c>/empty</param>
	/// <returns>The registered extension - <c>null</c> if not found</returns>
	public static ICompressionFactory UnregisterExtension(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (Extensions) {
			return Extensions.Remove(name);
		}
	}

	public static BuiltinCompressions FromFactoryName(string name) {
		return INamedResource.FindByName<BuiltinCompressions>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	/// <param name="compressions">A comma-separated list of Compressions' names - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <see cref="BuiltinCompressions.ParseResult"/> containing the successfully parsed factories and the unknown ones.
	///                      Note: it is up to caller to ensure that the lists do not contain duplicates
	/// </returns>
	public static BuiltinCompressions.ParseResult ParseCompressionsList(string compressions) {
		return ParseCompressionsList(GenericUtils.Split(compressions, ','));
	}

	public static BuiltinCompressions.ParseResult ParseCompressionsList(params string[] compressions) {
		return ParseCompressionsList(GenericUtils.IsEmpty<object>((object[])compressions) ? Collections.EmptyList<string>() : Arrays.AsList<string>(compressions));
	}

	public static BuiltinCompressions.ParseResult ParseCompressionsList(Collection<string> compressions) {
		if (GenericUtils.IsEmpty(compressions)) {
			return BuiltinCompressions.ParseResult.Empty;
		}
		List<ICompressionFactory> factories = new ArrayList<ICompressionFactory>(compressions.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in compressions) {
			ICompressionFactory c = ResolveFactory(name);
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

	/// <param name="name">The factory name</param>
	/// <returns>The factory or <c>null</c> if it is neither a built-in one or a registered extension</returns>
	public static ICompressionFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		ICompressionFactory c = FromFactoryName(name);
		if (c != null) {
			return c;
		}
		lock (Extensions) {
			return Extensions.Get(name);
		}
	}

	/// <summary>Holds the result of <see cref="BuiltinCompressions.ParseCompressionsList"/></summary>
	public class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<ICompression, ICompressionFactory> {
		[Sharpen.JavaName("EMPTY")] public static readonly BuiltinCompressions.ParseResult Empty = new BuiltinCompressions.ParseResult(Collections.EmptyList<ICompressionFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<ICompressionFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}

	public sealed class Constants {
		[Sharpen.JavaName("NONE")] public const string None = "none";

		[Sharpen.JavaName("ZLIB")] public const string Zlib = "zlib";

		[Sharpen.JavaName("DELAYED_ZLIB")] public const string DelayedZlib = "zlib@openssh.com";

		internal Constants() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	public abstract ICompression Create();
}
