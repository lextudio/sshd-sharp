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
namespace SshdSharp.Common.Kex.Extension;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using DelayCompression = SshdSharp.Common.Kex.Extension.Parser.DelayCompression;
using Elevation = SshdSharp.Common.Kex.Extension.Parser.Elevation;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NoFlowControl = SshdSharp.Common.Kex.Extension.Parser.NoFlowControl;
using ServerSignatureAlgorithms = SshdSharp.Common.Kex.Extension.Parser.ServerSignatureAlgorithms;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides some helpers for <A HREF="https://tools.ietf.org/html/rfc8308">RFC 8308</A>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class KexExtensions {
	public const byte SSH_MSG_EXT_INFO = 7;

	public const byte SSH_MSG_NEWCOMPRESS = 8;

	public const string CLIENT_KEX_EXTENSION = "ext-info-c";

	public const string SERVER_KEX_EXTENSION = "ext-info-s";

	public static readonly Predicate<string> IS_KEX_EXTENSION_SIGNAL = new PredicateLambda<string>((n) => CLIENT_KEX_EXTENSION.EqualsIgnoreCase(n) || SERVER_KEX_EXTENSION.EqualsIgnoreCase(n));

	/*
	 * Reminder:
	 *
	 * These pseudo-algorithms are only valid in the initial SSH2_MSG_KEXINIT and MUST be ignored if they are present in
	 * subsequent SSH2_MSG_KEXINIT packets.
	 *
	 * <B>Note:</B> these values are <U>appended</U> to the initial proposals and removed if received before proceeding
	 * with the standard KEX proposals negotiation.
	 *
	 * @see <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH PROTOCOL - 1.9 transport:
	 *      strict key exchange extension</A>
	 */
	public const string STRICT_KEX_CLIENT_EXTENSION = "kex-strict-c-v00@openssh.com";

	public const string STRICT_KEX_SERVER_EXTENSION = "kex-strict-s-v00@openssh.com";

	/*
	 * A case <U>insensitive</U> map of all the default known {@link KexExtensionParser} where key=the extension name
	 */
	private static readonly NavigableMap<string, KexExtensionParser<object>> EXTENSION_PARSERS = Stream.Of<KexExtensionParser<object>>(ServerSignatureAlgorithms.INSTANCE, NoFlowControl.INSTANCE, Elevation.INSTANCE, DelayCompression.INSTANCE).Collect<TreeMap<string, KexExtensionParser<object>>, object>(Collectors.ToMap<KexExtensionParser<object>, string, KexExtensionParser<object>, TreeMap<string, KexExtensionParser<object>>>(new FunctionLambda<KexExtensionParser<object>, string>((a0_) => a0_.GetName()), Function.Identity<KexExtensionParser<object>>(), MapEntryUtils.ThrowingMerger<KexExtensionParser<object>>(), new SupplierLambda<TreeMap<string, KexExtensionParser<object>>>(() => new TreeMap<string, KexExtensionParser<object>>(Strings.CASE_INSENSITIVE_ORDER))));

	private KexExtensions() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * @return A case <U>insensitive</U> copy of the currently registered {@link KexExtensionParser}s names
	 */
	public static NavigableSet<string> GetRegisteredExtensionParserNames() {
		lock (EXTENSION_PARSERS) {
			return EXTENSION_PARSERS.IsEmpty() ? Collections.EmptyNavigableSet<string>() : GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, EXTENSION_PARSERS.KeySet());
		}
	}

	/*
	 * @param  name The (never {@code null}/empty) extension name
	 * @return      The registered {@code KexExtensionParser} for the (case <U>insensitive</U>) extension name -
	 *              {@code null} if no match found
	 */
	public static KexExtensionParser<object> GetRegisteredExtensionParser(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name provided");
		lock (EXTENSION_PARSERS) {
			return EXTENSION_PARSERS.Get(name);
		}
	}

	/*
	 * Registers a {@link KexExtensionParser} for a named extension
	 *
	 * @param  parser The (never {@code null}) parser to register
	 * @return        The replaced parser for the named extension (case <U>insensitive</U>) - {@code null} if no
	 *                previous parser registered for this extension
	 */
	public static KexExtensionParser<object> RegisterExtensionParser(KexExtensionParser<object> parser) {
		Objects.RequireNonNull<KexExtensionParser<object>>(parser, "No parser provided");
		string name = ValidateUtils.CheckNotNullAndNotEmpty(parser.GetName(), "No extension name provided");
		lock (EXTENSION_PARSERS) {
			return EXTENSION_PARSERS.Put(name, parser);
		}
	}

	/*
	 * Registers {@link KexExtensionParser} for a named extension
	 *
	 * @param  name The (never {@code null}/empty) extension name
	 * @return      The removed {@code KexExtensionParser} for the (case <U>insensitive</U>) extension name -
	 *              {@code null} if no match found
	 */
	public static KexExtensionParser<object> UnregisterExtensionParser(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name provided");
		lock (EXTENSION_PARSERS) {
			return EXTENSION_PARSERS.Remove(name);
		}
	}

	/*
	 * Attempts to parse an {@code SSH_MSG_EXT_INFO} message
	 *
	 * @param  buffer      The {@link Buffer} containing the message
	 * @return             A {@link List} of key/value &quot;pairs&quot; where key=the extension name, value=the parsed
	 *                     value using the matching registered {@link KexExtensionParser}. If no such parser found then
	 *                     the raw value bytes are set as the extension value.
	 * @throws IOException If failed to parse one of the extensions
	 * @see                <A HREF="https://tools.ietf.org/html/rfc8308#section-2.3">RFC-8308 - section 2.3</A>
	 */
	public static List<Map.Entry<string, object>> ParseExtensions(Buffer buffer) {
		int count = buffer.GetInt();
		// Protect agains malicious packets
		ValidateUtils.CheckTrue(count >= 0, "Invalid extensions count: %d", count);
		if (count == 0) {
			return Collections.EmptyList<Map.Entry<string, object>>();
		}
		List<Map.Entry<string, object>> entries = new ArrayList<Map.Entry<string, object>>(count);
		for (int index = 0; index < count; index++) {
			string name = buffer.GetString();
			byte[] data = buffer.GetBytes();
			KexExtensionParser<object> parser = GetRegisteredExtensionParser(name);
			object value = (parser == null) ? data : parser.ParseExtension(data);
			entries.Add(new AbstractMap.SimpleImmutableEntry<string, object>(name, value));
		}
		return entries;
	}

	/*
	 * Creates an {@code SSH_MSG_EXT_INFO} message using the provided extensions.
	 *
	 * @param  exts        A {@link Collection} of key/value &quot;pairs&quot; where key=the extension name, value=the
	 *                     extension value. <B>Note:</B> if a registered {@link KexExtensionParser} exists for the name,
	 *                     then it is assumed that the value is of the correct type. If no registered parser found the
	 *                     value is assumed to be either the encoded value as an array of bytes or as another
	 *                     {@link Readable} (e.g., another {@link Buffer}) or a {@link ByteBuffer}.
	 * @param  buffer      The target {@link Buffer} - assumed to already contain the {@code SSH_MSG_EXT_INFO} opcode
	 * @throws IOException If failed to encode
	 */
	public static void PutExtensions<T0_>(Collection<T0_> exts, Buffer buffer) where T0_ : class, Map.Entry<string, object> {
		int count = GenericUtils.Size(exts);
		buffer.PutUInt(count);
		if (count <= 0) {
			return;
		}
		foreach (Map.Entry<string, object> ee in exts) {
			string name = ee.GetKey();
			object value = ee.GetValue();
			KexExtensionParser<object> parser = GetRegisteredExtensionParser(name);
			if (parser != null) {
				parser.PutExtension(value, buffer);
			}
			else {
				buffer.PutOptionalBufferedData(value);
			}
		}
	}
}
