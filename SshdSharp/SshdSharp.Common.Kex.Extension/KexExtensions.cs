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
using IReadable = SshdSharp.Common.Util.IReadable;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NoFlowControl = SshdSharp.Common.Kex.Extension.Parser.NoFlowControl;
using ServerSignatureAlgorithms = SshdSharp.Common.Kex.Extension.Parser.ServerSignatureAlgorithms;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides some helpers for RFC 8308</summary>
public sealed class KexExtensions {
	[Sharpen.JavaName("SSH_MSG_EXT_INFO")] public const byte SshMsgExtInfo = 7;

	[Sharpen.JavaName("SSH_MSG_NEWCOMPRESS")] public const byte SshMsgNewcompress = 8;

	[Sharpen.JavaName("CLIENT_KEX_EXTENSION")] public const string ClientKexExtension = "ext-info-c";

	[Sharpen.JavaName("SERVER_KEX_EXTENSION")] public const string ServerKexExtension = "ext-info-s";

	[Sharpen.JavaName("IS_KEX_EXTENSION_SIGNAL")] public static readonly Predicate<string> IsKexExtensionSignal = new PredicateLambda<string>((n) => ClientKexExtension.EqualsIgnoreCase(n) || ServerKexExtension.EqualsIgnoreCase(n));

	/// <summary>
	/// Reminder:
	///
	/// These pseudo-algorithms are only valid in the initial SSH2_MSG_KEXINIT and MUST be ignored if they are present in
	/// subsequent SSH2_MSG_KEXINIT packets.
	///
	/// Note: these values are appended to the initial proposals and removed if received before proceeding
	/// with the standard KEX proposals negotiation.
	/// </summary>
	[Sharpen.JavaName("STRICT_KEX_CLIENT_EXTENSION")] public const string StrictKexClientExtension = "kex-strict-c-v00@openssh.com";

	[Sharpen.JavaName("STRICT_KEX_SERVER_EXTENSION")] public const string StrictKexServerExtension = "kex-strict-s-v00@openssh.com";

	/// <summary>
	/// A case insensitive map of all the default known <see cref="IKexExtensionParser{T}"/> where key=the extension name
	/// </summary>
	[Sharpen.JavaName("EXTENSION_PARSERS")] private static readonly NavigableMap<string, IKexExtensionParser<object>> ExtensionParsers = Stream.Of<IKexExtensionParser<object>>(ServerSignatureAlgorithms.Instance, NoFlowControl.Instance, Elevation.Instance, DelayCompression.Instance).Collect<TreeMap<string, IKexExtensionParser<object>>, object>(Collectors.ToMap<IKexExtensionParser<object>, string, IKexExtensionParser<object>, TreeMap<string, IKexExtensionParser<object>>>(new FunctionLambda<IKexExtensionParser<object>, string>((a0_) => a0_.Name), Function.Identity<IKexExtensionParser<object>>(), MapEntryUtils.ThrowingMerger<IKexExtensionParser<object>>(), new SupplierLambda<TreeMap<string, IKexExtensionParser<object>>>(() => new TreeMap<string, IKexExtensionParser<object>>(Strings.CASE_INSENSITIVE_ORDER))));

	private KexExtensions() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <returns>
	/// A case insensitive copy of the currently registered <see cref="IKexExtensionParser{T}"/>s names
	/// </returns>
	public static NavigableSet<string> GetRegisteredExtensionParserNames() {
		lock (ExtensionParsers) {
			return ExtensionParsers.IsEmpty() ? Collections.EmptyNavigableSet<string>() : GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, ExtensionParsers.KeySet());
		}
	}

	/// <param name="name">The (never <c>null</c>/empty) extension name</param>
	/// <returns>
	/// The registered <c>KexExtensionParser</c> for the (case insensitive) extension name -
	///              <c>null</c> if no match found
	/// </returns>
	public static IKexExtensionParser<object> GetRegisteredExtensionParser(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name provided");
		lock (ExtensionParsers) {
			return ExtensionParsers.Get(name);
		}
	}

	/// <summary>Registers a <see cref="IKexExtensionParser{T}"/> for a named extension</summary>
	/// <param name="parser">The (never <c>null</c>) parser to register</param>
	/// <returns>
	/// The replaced parser for the named extension (case insensitive) - <c>null</c> if no
	///                previous parser registered for this extension
	/// </returns>
	public static IKexExtensionParser<object> RegisterExtensionParser(IKexExtensionParser<object> parser) {
		Objects.RequireNonNull<IKexExtensionParser<object>>(parser, "No parser provided");
		string name = ValidateUtils.CheckNotNullAndNotEmpty(parser.Name, "No extension name provided");
		lock (ExtensionParsers) {
			return ExtensionParsers.Put(name, parser);
		}
	}

	/// <summary>Registers <see cref="IKexExtensionParser{T}"/> for a named extension</summary>
	/// <param name="name">The (never <c>null</c>/empty) extension name</param>
	/// <returns>
	/// The removed <c>KexExtensionParser</c> for the (case insensitive) extension name -
	///              <c>null</c> if no match found
	/// </returns>
	public static IKexExtensionParser<object> UnregisterExtensionParser(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name provided");
		lock (ExtensionParsers) {
			return ExtensionParsers.Remove(name);
		}
	}

	/// <summary>Attempts to parse an <c>SSH_MSG_EXT_INFO</c> message</summary>
	/// <param name="buffer">The <see cref="Buffer"/> containing the message</param>
	/// <returns>
	/// A <c>List</c> of key/value &quot;pairs&quot; where key=the extension name, value=the parsed
	///                     value using the matching registered <see cref="IKexExtensionParser{T}"/>. If no such parser found then
	///                     the raw value bytes are set as the extension value.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to parse one of the extensions</exception>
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
			IKexExtensionParser<object> parser = GetRegisteredExtensionParser(name);
			object value = (parser == null) ? data : parser.ParseExtension(data);
			entries.Add(new AbstractMap.SimpleImmutableEntry<string, object>(name, value));
		}
		return entries;
	}

	/// <summary>Creates an <c>SSH_MSG_EXT_INFO</c> message using the provided extensions.</summary>
	/// <param name="exts">
	/// A <c>Collection</c> of key/value &quot;pairs&quot; where key=the extension name, value=the
	///                     extension value. Note: if a registered <see cref="IKexExtensionParser{T}"/> exists for the name,
	///                     then it is assumed that the value is of the correct type. If no registered parser found the
	///                     value is assumed to be either the encoded value as an array of bytes or as another
	///                     <see cref="IReadable"/> (e.g., another <see cref="Buffer"/>) or a <c>ByteBuffer</c>.
	/// </param>
	/// <param name="buffer">
	/// The target <see cref="Buffer"/> - assumed to already contain the <c>SSH_MSG_EXT_INFO</c> opcode
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to encode</exception>
	public static void PutExtensions<T0_>(Collection<T0_> exts, Buffer buffer) where T0_ : class, Map.Entry<string, object> {
		int count = GenericUtils.Size(exts);
		buffer.PutUInt(count);
		if (count <= 0) {
			return;
		}
		foreach (var ee in exts) {
			string name = ee.GetKey();
			object value = ee.GetValue();
			IKexExtensionParser<object> parser = GetRegisteredExtensionParser(name);
			if (parser != null) {
				parser.PutExtension(value, buffer);
			}
			else {
				buffer.PutOptionalBufferedData(value);
			}
		}
	}
}
