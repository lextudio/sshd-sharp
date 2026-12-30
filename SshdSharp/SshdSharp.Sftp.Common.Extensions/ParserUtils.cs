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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH - section 3.4</A>
 */
public sealed class ParserUtils {
	public static readonly Collection<ExtensionParser<object>> BUILT_IN_PARSERS = Collections.UnmodifiableList<ExtensionParser<object>>(Arrays.AsList<ExtensionParser<object>>(VendorIdParser.INSTANCE, NewlineParser.INSTANCE, VersionsParser.INSTANCE, SupportedParser.INSTANCE, Supported2Parser.INSTANCE, AclSupportedParser.INSTANCE, FilenameCharsetParser.INSTANCE, PosixRenameExtensionParser.INSTANCE, StatVfsExtensionParser.INSTANCE, FstatVfsExtensionParser.INSTANCE, HardLinkExtensionParser.INSTANCE, FsyncExtensionParser.INSTANCE, LSetStatExtensionParser.INSTANCE, LimitsExtensionParser.INSTANCE));

	private static readonly NavigableMap<string, ExtensionParser<object>> PARSERS_MAP = Collections.UnmodifiableNavigableMap<string, ExtensionParser<object>>(BUILT_IN_PARSERS.Stream().Collect<TreeMap<string, ExtensionParser<object>>, object>(Collectors.ToMap<ExtensionParser<object>, string, ExtensionParser<object>, TreeMap<string, ExtensionParser<object>>>(new FunctionLambda<ExtensionParser<object>, string>((a0_) => a0_.GetName()), Function.Identity<ExtensionParser<object>>(), MapEntryUtils.ThrowingMerger<ExtensionParser<object>>(), new SupplierLambda<TreeMap<string, ExtensionParser<object>>>(() => new TreeMap<string, ExtensionParser<object>>(Strings.CASE_INSENSITIVE_ORDER)))));

	private ParserUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * @param  parser The {@link ExtensionParser} to register
	 * @return        The replaced parser (by name) - {@code null} if no previous parser for this extension name
	 */
	public static ExtensionParser<object> RegisterParser(ExtensionParser<object> parser) {
		Objects.RequireNonNull<ExtensionParser<object>>(parser, "No parser instance");
		lock (PARSERS_MAP) {
			return PARSERS_MAP.Put(parser.GetName(), parser);
		}
	}

	/*
	 * @param  name The extension name - ignored if {@code null}/empty
	 * @return      The removed {@link ExtensionParser} - {@code null} if none registered for this extension name
	 */
	public static ExtensionParser<object> UnregisterParser(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (PARSERS_MAP) {
			return PARSERS_MAP.Remove(name);
		}
	}

	/*
	 * @param  name The extension name - ignored if {@code null}/empty
	 * @return      The registered {@link ExtensionParser} - {@code null} if none registered for this extension name
	 */
	public static ExtensionParser<object> GetRegisteredParser(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return null;
		}
		lock (PARSERS_MAP) {
			return PARSERS_MAP.Get(name);
		}
	}

	public static Set<string> GetRegisteredParsersNames() {
		lock (PARSERS_MAP) {
			if (PARSERS_MAP.IsEmpty()) {
				return Collections.EmptySet<string>();
			}
			else {
				// return a copy in order to avoid concurrent modification issues
				return GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, PARSERS_MAP.KeySet());
			}
		}
	}

	public static List<ExtensionParser<object>> GetRegisteredParsers() {
		lock (PARSERS_MAP) {
			if (PARSERS_MAP.IsEmpty()) {
				return Collections.EmptyList<ExtensionParser<object>>();
			}
			else {
				// return a copy in order to avoid concurrent modification issues
				return new ArrayList<ExtensionParser<object>>(PARSERS_MAP.Values());
			}
		}
	}

	public static Set<string> SupportedExtensions(Map<string, object> parsed) {
		if (MapEntryUtils.IsEmpty(parsed)) {
			return Collections.EmptySet<string>();
		}
		SupportedParser.Supported sup = (SupportedParser.Supported)parsed.Get(SupportedParser.INSTANCE.GetName());
		Collection<string> extra = (sup == null) ? null : sup.extensionNames;
		Supported2Parser.Supported2 sup2 = (Supported2Parser.Supported2)parsed.Get(Supported2Parser.INSTANCE.GetName());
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

	/*
	 * @param  extensions The received extensions in encoded form
	 * @return            A {@link Map} of all the successfully decoded extensions where key=extension name (same as in
	 *                    the original map), value=the decoded extension value. Extensions for which there is no
	 *                    registered parser are <U>ignored</U>
	 * @see               #getRegisteredParser(String)
	 * @see               ExtensionParser#parse(byte[])
	 */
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
		ExtensionParser<object> parser = GetRegisteredParser(name);
		if (parser == null) {
			return null;
		}
		else {
			return parser.Parse(encoded);
		}
	}
}
