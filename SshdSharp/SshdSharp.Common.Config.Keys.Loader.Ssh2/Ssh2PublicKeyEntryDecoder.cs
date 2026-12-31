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
namespace SshdSharp.Common.Config.Keys.Loader.Ssh2;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IKeyPairResourceLoader = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceLoader;
using IKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceParser;
using IKeyTypeNamesSupport = SshdSharp.Common.Config.Keys.IKeyTypeNamesSupport;
using INamedResource = SshdSharp.Common.INamedResource;
using IPublicKeyEntryResolver = SshdSharp.Common.Config.Keys.IPublicKeyEntryResolver;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Decodes a public key file encoded according to The Secure Shell (SSH)
/// Public Key File Format
/// </summary>
public class Ssh2PublicKeyEntryDecoder : global::SshdSharp.Common.Config.Keys.IPublicKeyRawDataDecoder<PublicKey>, IPublicKeyEntryResolver, global::SshdSharp.Common.Config.Keys.IPublicKeyRawDataReader<PublicKey>, IKeyTypeNamesSupport {
	public static readonly NavigableSet<string> SUPPORTED_KEY_TYPES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, IKeyPairProvider.SshRsa, IKeyPairProvider.SshDss, IKeyPairProvider.SshEd25519, IKeyPairProvider.EcdsaSha2Nistp256, IKeyPairProvider.EcdsaSha2Nistp384, IKeyPairProvider.EcdsaSha2Nistp521));

	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN SSH2 PUBLIC KEY";

	[Sharpen.JavaName("START_MARKERS")] public static readonly List<string> StartMarkers = Collections.SingletonList<string>(BeginMarker);

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END SSH2 PUBLIC KEY";

	[Sharpen.JavaName("STOP_MARKERS")] public static readonly List<string> StopMarkers = Collections.SingletonList<string>(EndMarker);

	/// <summary>According to RFC-4716 section 3.3:</summary>
	/// <remarks>
	/// <c>
	///      A line is continued if the last character in the line is a &quot;\&quot;.  If
	///      the last character of a line is a &quot;\&quot;, then the logical contents of
	///      the line are formed by removing the &quot;\&quot; and the line termination
	///      characters, and appending the contents of the next line.
	/// </c>
	/// </remarks>
	[Sharpen.JavaName("HEADER_CONTINUATION_INDICATOR")] public const char HeaderContinuationIndicator = '\\';

	[Sharpen.JavaName("INSTANCE")] public static readonly Ssh2PublicKeyEntryDecoder Instance = new Ssh2PublicKeyEntryDecoder();

	public Ssh2PublicKeyEntryDecoder() {
	}

	public virtual NavigableSet<string> SupportedKeyTypes => SUPPORTED_KEY_TYPES;

	public virtual PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Collection<string> supported = SupportedKeyTypes;
		if ((GenericUtils.Size(supported) > 0) && supported.Contains(keyType)) {
			return ((global::SshdSharp.Common.Config.Keys.IPublicKeyRawDataDecoder<PublicKey>)this).DecodePublicKey(session, keyType, keyData, headers);
		}
		throw new InvalidKeySpecException("resolve(" + keyType + ") not in listed supported types: " + supported);
	}

	public virtual PublicKey DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		return DecodePublicKeyByType(session, keyType, keyData, headers);
	}

	public virtual PublicKey DecodePublicKeyByType(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = KeyUtils.GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder for key type=" + keyType);
		}
		return decoder.DecodePublicKeyByType(session, keyType, keyData, headers);
	}

	public virtual PublicKey ReadPublicKey(ISessionContext session, INamedResource resourceKey, List<string> lines) {
		Map.Entry<int?, int?> markerPos = IKeyPairResourceParser.FindMarkerLine(lines, StartMarkers);
		if (markerPos == null) {
			return null;
			// be lenient
		}
		int startIndex = markerPos.GetKey().Value;
		string startLine = lines.Get(startIndex);
		startIndex++;
		// skip the starting marker
		markerPos = IKeyPairResourceParser.FindMarkerLine(lines, startIndex, StopMarkers);
		if (markerPos == null) {
			throw new StreamCorruptedException("Missing end marker (" + EndMarker + ") after line #" + startIndex);
		}
		int endIndex = markerPos.GetKey().Value;
		string endLine = lines.Get(endIndex);
		Map.Entry<Map<string, string>, List<string>> result = SeparateDataLinesFromHeaders(session, resourceKey, startLine, endLine, lines.SubList(startIndex, endIndex));
		Map<string, string> headers = result.GetKey();
		List<string> dataLines = result.GetValue();
		return ReadPublicKey(session, resourceKey, BeginMarker, EndMarker, (dataLines == null) ? Collections.EmptyList<string>() : dataLines, (headers == null) ? Collections.EmptyMap<string, string>() : headers);
	}

	public virtual PublicKey ReadPublicKey(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, List<string> lines, Map<string, string> headers) {
		byte[] dataBytes = IKeyPairResourceParser.ExtractDataBytes(lines);
		try {
			return ReadPublicKey(session, resourceKey, beginMarker, endMarker, dataBytes, headers);
		}
		finally {
			Arrays.Fill(dataBytes, unchecked((byte)(0)));
			// clean up sensitive data a.s.a.p.
		}
	}

	public virtual PublicKey ReadPublicKey(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, byte[] dataBytes, Map<string, string> headers) {
		Map.Entry<string, int?> result = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(dataBytes, IKeyPairResourceLoader.MaxKeyTypeNameLength);
		string keyType = result.GetKey();
		return Resolve(session, keyType, dataBytes, headers);
	}

	protected internal virtual Map.Entry<Map<string, string>, List<string>> SeparateDataLinesFromHeaders(ISessionContext session, INamedResource resourceKey, string startLine, string endLine, List<string> lines) {
		// According to RFC-4716: The Header-tag is case-insensitive
		Map<string, string> headers = new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER);
		int len = lines.Size();
		for (int index = 0; index < len; index++) {
			string l = lines.Get(index);
			l = l.TrimAscii();
			if (l.IsEmpty()) {
				continue;
			}
			int pos = l.IndexOfOrdinal(':');
			// assume all the rest are data lines
			if (pos < 0) {
				return new AbstractMap.SimpleImmutableEntry<Map<string, string>, List<string>>(headers, lines.SubList(index, len));
			}
			string name = l.SubstringTo(0, pos).TrimAscii();
			string value = l.Substring(pos + 1).TrimAscii();
			int vLen = value.Length;
			if (value[vLen - 1] == HeaderContinuationIndicator) {
				value = value.SubstringTo(0, vLen - 1);
				for (index++; index < len; index++) {
					l = lines.Get(index);
					vLen = l.Length;
					if (l[vLen - 1] == HeaderContinuationIndicator) {
						value += l.SubstringTo(0, vLen - 1);
						continue;
						// still continuation
					}
					value += l;
					break;
					// no more continuations
				}
			}
			headers.Put(name, value.TrimAscii());
		}
		throw new StreamCorruptedException("No viable data lines found in " + resourceKey.Name + " after " + startLine);
	}
}
