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
namespace SshdSharp.Sftp.Common.Extensions;

using Sharpen;
using FstatVfsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.FstatVfsExtensionParser;
using FsyncExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.FsyncExtensionParser;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HardLinkExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.HardLinkExtensionParser;
using LSetStatExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.LSetStatExtensionParser;
using LimitsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.LimitsExtensionParser;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PosixRenameExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.PosixRenameExtensionParser;
using StatVfsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.StatVfsExtensionParser;

public sealed class ParserUtils {
	[Sharpen.JavaName("BUILT_IN_PARSERS")] public static readonly Collection<IExtensionParser<object>> BuiltInParsers = Collections.UnmodifiableList<IExtensionParser<object>>(Arrays.AsList<IExtensionParser<object>>(VendorIdParser.Instance, NewlineParser.Instance, VersionsParser.Instance, SupportedParser.Instance, Supported2Parser.Instance, AclSupportedParser.Instance, FilenameCharsetParser.Instance, PosixRenameExtensionParser.Instance, StatVfsExtensionParser.Instance, FstatVfsExtensionParser.Instance, HardLinkExtensionParser.Instance, FsyncExtensionParser.Instance, LSetStatExtensionParser.Instance, LimitsExtensionParser.Instance));

	[Sharpen.JavaName("PARSERS_MAP")] private static readonly NavigableMap<string, IExtensionParser<object>> ParsersMap = Collections.UnmodifiableNavigableMap<string, IExtensionParser<object>>(BuiltInParsers.Stream().Collect<TreeMap<string, IExtensionParser<object>>, object>(Collectors.ToMap<IExtensionParser<object>, string, IExtensionParser<object>, TreeMap<string, IExtensionParser<object>>>(new FunctionLambda<IExtensionParser<object>, string>((a0_) => a0_.Name), Function.Identity<IExtensionParser<object>>(), MapEntryUtils.ThrowingMerger<IExtensionParser<object>>(), new SupplierLambda<TreeMap<string, IExtensionParser<object>>>(() => new TreeMap<string, IExtensionParser<object>>(Strings.CASE_INSENSITIVE_ORDER)))));

	private ParserUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <param name="parser">The <see cref="IExtensionParser{T}"/> to register</param>
	/// <returns>The replaced parser (by name) - <c>null</c> if no previous parser for this extension name</returns>
	public static IExtensionParser<object> RegisterParser(IExtensionParser<object> parser) {
		Objects.RequireNonNull<IExtensionParser<object>>(parser, "No parser instance");
		lock (ParsersMap) {
			return ParsersMap.Put(parser.Name, parser);
		}
	}

	/// <param name="name">The extension name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The removed <see cref="IExtensionParser{T}"/> - <c>null</c> if none registered for this extension name
	/// </returns>
	public static IExtensionParser<object> UnregisterParser(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (ParsersMap) {
			return ParsersMap.Remove(name);
		}
	}

	/// <param name="name">The extension name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The registered <see cref="IExtensionParser{T}"/> - <c>null</c> if none registered for this extension name
	/// </returns>
	public static IExtensionParser<object> GetRegisteredParser(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (ParsersMap) {
			return ParsersMap.Get(name);
		}
	}

	public static Set<string> GetRegisteredParsersNames() {
		lock (ParsersMap) {
			if (ParsersMap.IsEmpty()) {
				return Collections.EmptySet<string>();
			}
			else {
				// return a copy in order to avoid concurrent modification issues
				return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, ParsersMap.KeySet());
			}
		}
	}

	public static List<IExtensionParser<object>> GetRegisteredParsers() {
		lock (ParsersMap) {
			if (ParsersMap.IsEmpty()) {
				return Collections.EmptyList<IExtensionParser<object>>();
			}
			else {
				// return a copy in order to avoid concurrent modification issues
				return new ArrayList<IExtensionParser<object>>(ParsersMap.Values());
			}
		}
	}

	public static Set<string> SupportedExtensions(Map<string, object> parsed) {
		if (MapEntryUtils.IsEmpty(parsed)) {
			return Collections.EmptySet<string>();
		}
		SupportedParser.Supported sup = (SupportedParser.Supported)parsed.Get(SupportedParser.Instance.Name);
		Collection<string> extra = (sup == null) ? null : sup.extensionNames;
		Supported2Parser.Supported2 sup2 = (Supported2Parser.Supported2)parsed.Get(Supported2Parser.Instance.Name);
		Collection<string> extra2 = (sup2 == null) ? null : sup2.extensionNames;
		if (GenericUtils.IsEmpty(extra)) {
			return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, extra2);
		}
		else if (GenericUtils.IsEmpty(extra2)) {
			return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, extra);
		}
		Set<string> result = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
		result.AddAll(extra);
		result.AddAll(extra2);
		return result;
	}

	/// <param name="extensions">The received extensions in encoded form</param>
	/// <returns>
	/// A <c>Map</c> of all the successfully decoded extensions where key=extension name (same as in
	///                    the original map), value=the decoded extension value. Extensions for which there is no
	///                    registered parser are ignored
	/// </returns>
	/// <seealso cref="ParserUtils.GetRegisteredParser"/>
	/// <seealso cref="IExtensionParser{T}.Parse"/>
	public static Map<string, object> Parse(Map<string, byte[]> extensions) {
		if (MapEntryUtils.IsEmpty(extensions)) {
			return Collections.EmptyMap<string, object>();
		}
		Map<string, object> data = new TreeMap<string, object>(Strings.CASE_INSENSITIVE_ORDER);
		extensions.ForEach(new BiConsumerLambda<string, byte[]>((name, value) => {
			object result = Parse(name, value);
			if (result == null) {
				return;
			}
			data.Put(name, result);
		}));
		return data;
	}

	public static object Parse(string name, params byte[] encoded) {
		IExtensionParser<object> parser = GetRegisteredParser(name);
		if (parser == null) {
			return null;
		}
		else {
			return parser.Parse(encoded);
		}
	}
}
