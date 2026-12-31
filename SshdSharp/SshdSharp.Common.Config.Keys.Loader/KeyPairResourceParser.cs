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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public interface KeyPairResourceParser : KeyPairResourceLoader {
	internal sealed class KeyPairResourceParser_1 : KeyPairResourceParser {
		internal KeyPairResourceParser_1() {
		}

		public Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
			return Collections.EmptyList<KeyPair>();
		}

		public bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines) {
			return false;
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/// <summary>
	/// An empty parser that never fails, but always report that it cannot extract key pairs and returns empty list if
	/// asked to load
	/// </summary>
	public static readonly KeyPairResourceParser EMPTY = new KeyPairResourceParser_1();

	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="lines">The resource lines</param>
	/// <returns><c>true</c> if the parser can extract some key pairs from the lines</returns>
	/// <exception cref="System.IO.IOException">If failed to process the lines</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to extract information regarding the possibility to extract the key
	///                                  pairs
	/// </remarks>
	bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines);

	/// <summary>Converts the lines assumed to contain BASE-64 encoded data into the actual content bytes.</summary>
	/// <param name="lines">
	/// The data lines - empty lines and spaces are automatically deleted before BASE-64 decoding
	///               takes place.
	/// </param>
	/// <returns>The decoded data bytes</returns>
	/// <seealso cref="KeyPairResourceParser.JoinDataLines"/>
	public static byte[] ExtractDataBytes(Collection<string> lines) {
		string data = KeyPairResourceParser.JoinDataLines(lines);
		Base64.Decoder decoder = Base64.GetDecoder();
		return decoder.Decode(data);
	}

	public static string JoinDataLines(Collection<string> lines) {
		string data = GenericUtils.Join<string>(lines, ' ');
		data = data.ReplaceAll("\\s", "");
		data = data.TrimAscii();
		return data;
	}

	public static bool ContainsMarkerLine(List<string> lines, string marker) {
		return KeyPairResourceParser.ContainsMarkerLine(lines, Collections.SingletonList<string>(ValidateUtils.CheckNotNullAndNotEmpty(marker, "No marker")));
	}

	public static bool ContainsMarkerLine(List<string> lines, List<string> markers) {
		return KeyPairResourceParser.FindMarkerLine(lines, markers) != null;
	}

	/// <summary>Attempts to locate a line that contains one of the markers</summary>
	/// <param name="lines">The list of lines to scan - ignored if <c>null</c>/empty</param>
	/// <param name="markers">The markers to match - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> whose key is the first line index that matched and value
	///                 the matched marker index - <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="KeyPairResourceParser.FindMarkerLine"/>
	public static AbstractMap.SimpleImmutableEntry<int?, int?> FindMarkerLine(List<string> lines, List<string> markers) {
		return KeyPairResourceParser.FindMarkerLine(lines, 0, markers);
	}

	/// <summary>Attempts to locate a line that contains one of the markers</summary>
	/// <param name="lines">The list of lines to scan - ignored if <c>null</c>/empty</param>
	/// <param name="startLine">The scan start line index</param>
	/// <param name="markers">The markers to match - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> whose key is the first line index that matched and value
	///                   the matched marker index - <c>null</c> if no match found
	/// </returns>
	public static AbstractMap.SimpleImmutableEntry<int?, int?> FindMarkerLine(List<string> lines, int startLine, List<string> markers) {
		if (GenericUtils.IsEmpty(lines) || GenericUtils.IsEmpty(markers)) {
			return null;
		}
		for (int lineIndex = startLine; lineIndex < lines.Size(); lineIndex++) {
			string l = lines.Get(lineIndex);
			for (int markerIndex = 0; markerIndex < markers.Size(); markerIndex++) {
				string m = markers.Get(markerIndex);
				if (l.Contains(m)) {
					return new AbstractMap.SimpleImmutableEntry<int?, int?>(lineIndex, markerIndex);
				}
			}
		}
		return null;
	}

	public static KeyPairResourceParser Aggregate(params KeyPairResourceParser[] parsers) {
		return KeyPairResourceParser.Aggregate(Arrays.AsList<KeyPairResourceParser>(ValidateUtils.CheckNotNullAndNotEmpty<KeyPairResourceParser>(parsers, "No parsers to aggregate")));
	}

	internal sealed class KeyPairResourceParser_2 : KeyPairResourceParser {
		internal KeyPairResourceParser_2(Collection<KeyPairResourceParser> val_parsers) {
			this.val_parsers = val_parsers;
		}

		public Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
			Collection<KeyPair> keyPairs = Collections.EmptyList<KeyPair>();
			foreach (KeyPairResourceParser p in val_parsers) {
				if (!p.CanExtractKeyPairs(resourceKey, lines)) {
					continue;
				}
				Collection<KeyPair> kps = p.LoadKeyPairs(session, resourceKey, passwordProvider, lines);
				if (GenericUtils.IsEmpty(kps)) {
					continue;
				}
				if (GenericUtils.IsEmpty(keyPairs)) {
					keyPairs = new LinkedList<KeyPair>(kps);
				}
				else {
					keyPairs.AddAll(kps);
				}
			}
			return keyPairs;
		}

		public bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines) {
			foreach (KeyPairResourceParser p in val_parsers) {
				if (p.CanExtractKeyPairs(resourceKey, lines)) {
					return true;
				}
			}
			return false;
		}

		public override string ToString() {
			return (typeof(KeyPairResourceParser)).GetSimpleName() + "[aggregate]";
		}

		internal readonly Collection<KeyPairResourceParser> val_parsers;
	}

	public static KeyPairResourceParser Aggregate(Collection<KeyPairResourceParser> parsers) {
		ValidateUtils.CheckNotNullAndNotEmpty<KeyPairResourceParser, Collection<KeyPairResourceParser>>(parsers, "No parsers to aggregate");
		return new KeyPairResourceParser_2(parsers);
	}
}
