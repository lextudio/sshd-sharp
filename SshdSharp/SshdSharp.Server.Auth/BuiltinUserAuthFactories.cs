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
namespace SshdSharp.Server.Auth;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using UserAuthHostBasedFactory = SshdSharp.Server.Auth.Hostbased.UserAuthHostBasedFactory;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Server.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Server.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKeyFactory = SshdSharp.Server.Auth.Pubkey.UserAuthPublicKeyFactory;

/// <summary>Provides a centralized location for the default built-in authentication factories</summary>
public class BuiltinUserAuthFactories : Sharpen.Enum, global::SshdSharp.Common.NamedFactory<UserAuthFactory> {
	[Sharpen.JavaName("PASSWORD")] public static readonly BuiltinUserAuthFactories Password = (BuiltinUserAuthFactories)new BuiltinUserAuthFactories(UserAuthPasswordFactory.Instance).Init("PASSWORD", 0);

	[Sharpen.JavaName("PUBLICKEY")] public static readonly BuiltinUserAuthFactories Publickey = (BuiltinUserAuthFactories)new BuiltinUserAuthFactories(UserAuthPublicKeyFactory.Instance).Init("PUBLICKEY", 1);

	[Sharpen.JavaName("KBINTERACTIVE")] public static readonly BuiltinUserAuthFactories Kbinteractive = (BuiltinUserAuthFactories)new BuiltinUserAuthFactories(UserAuthKeyboardInteractiveFactory.Instance).Init("KBINTERACTIVE", 2);

	[Sharpen.JavaName("HOSTBASED")] public static readonly BuiltinUserAuthFactories Hostbased = (BuiltinUserAuthFactories)new BuiltinUserAuthFactories(UserAuthHostBasedFactory.Instance).Init("HOSTBASED", 3);

	private static readonly BuiltinUserAuthFactories[] values_ = { Password, Publickey, Kbinteractive, Hostbased };

	public static BuiltinUserAuthFactories[] Values() {
		return (BuiltinUserAuthFactories[])values_.Clone();
	}

	public static BuiltinUserAuthFactories ValueOf(string name) {
		return (BuiltinUserAuthFactories)Sharpen.Enum.ValueOf(typeof(BuiltinUserAuthFactories), name);
	}

	public static readonly Set<BuiltinUserAuthFactories> VALUES = Collections.UnmodifiableSet<BuiltinUserAuthFactories>(EnumSet.AllOf<BuiltinUserAuthFactories>(typeof(BuiltinUserAuthFactories)));

	private readonly UserAuthFactory factory;

	internal BuiltinUserAuthFactories(UserAuthFactory factory) {
		this.factory = Objects.RequireNonNull<UserAuthFactory>(factory, "No delegate factory instance");
	}

	public virtual UserAuthFactory Create() {
		return factory;
	}

	public virtual string Name => factory.Name;

	/// <param name="name">The factory name (case insensitive) - ignored if <c>null</c>/empty</param>
	/// <returns>The matching factory instance - <c>null</c> if no match found</returns>
	public static UserAuthFactory FromFactoryName(string name) {
		global::SshdSharp.Common.Factory<UserAuthFactory> factory = NamedResource.FindByName<BuiltinUserAuthFactories>(name, Strings.CASE_INSENSITIVE_ORDER, VALUES);
		if (factory == null) {
			return null;
		}
		return factory.Create();
	}

	/// <param name="factories">A comma-separated list of factories' names - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <see cref="BuiltinUserAuthFactories.ParseResult"/> containing the successfully parsed factories and the unknown ones.
	///                   Note: it is up to caller to ensure that the lists do not contain duplicates
	/// </returns>
	public static BuiltinUserAuthFactories.ParseResult ParseFactoriesList(string factories) {
		return ParseFactoriesList(GenericUtils.Split(factories, ','));
	}

	public static BuiltinUserAuthFactories.ParseResult ParseFactoriesList(params string[] factories) {
		return ParseFactoriesList(GenericUtils.IsEmpty<object>((object[])factories) ? Collections.EmptyList<string>() : Arrays.AsList<string>(factories));
	}

	public static BuiltinUserAuthFactories.ParseResult ParseFactoriesList(Collection<string> factories) {
		if (GenericUtils.IsEmpty(factories)) {
			return BuiltinUserAuthFactories.ParseResult.Empty;
		}
		List<UserAuthFactory> resolved = new ArrayList<UserAuthFactory>(factories.Size());
		List<string> unknown = Collections.EmptyList<string>();
		foreach (string name in factories) {
			UserAuthFactory c = ResolveFactory(name);
			if (c != null) {
				resolved.Add(c);
			}
			else {
				// replace the (unmodifiable) empty list with a real one
				if (unknown.IsEmpty()) {
					unknown = new ArrayList<string>();
				}
				unknown.Add(name);
			}
		}
		return new BuiltinUserAuthFactories.ParseResult(resolved, unknown);
	}

	public static UserAuthFactory ResolveFactory(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		return FromFactoryName(name);
	}

	/// <summary>Holds the result of <see cref="BuiltinUserAuthFactories.ParseFactoriesList"/></summary>
	public class ParseResult : global::SshdSharp.Common.Config.NamedFactoriesListParseResult<UserAuth, UserAuthFactory> {
		[Sharpen.JavaName("EMPTY")] public static readonly BuiltinUserAuthFactories.ParseResult Empty = new BuiltinUserAuthFactories.ParseResult(Collections.EmptyList<UserAuthFactory>(), Collections.EmptyList<string>());

		public ParseResult(List<UserAuthFactory> parsed, List<string> unsupported) : base(parsed, unsupported) {
		}
	}
}
