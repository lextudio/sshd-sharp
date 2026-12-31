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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

[Sharpen.JavaName("KeyPairResourceParser")]
public interface IKeyPairResourceParser : IKeyPairResourceLoader {
	internal sealed class KeyPairResourceParser_1 : IKeyPairResourceParser {
		internal KeyPairResourceParser_1() {
		}

		public Collection<KeyPair> LoadKeyPairs(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider passwordProvider, List<string> lines) {
			return Collections.EmptyList<KeyPair>();
		}

		public bool CanExtractKeyPairs(INamedResource resourceKey, List<string> lines) {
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
	public static readonly IKeyPairResourceParser EMPTY = new KeyPairResourceParser_1();

	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="lines">The resource lines</param>
	/// <returns><c>true</c> if the parser can extract some key pairs from the lines</returns>
	/// <exception cref="System.IO.IOException">If failed to process the lines</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to extract information regarding the possibility to extract the key
	///                                  pairs
	/// </remarks>
	bool CanExtractKeyPairs(INamedResource resourceKey, List<string> lines);

	/// <summary>Converts the lines assumed to contain BASE-64 encoded data into the actual content bytes.</summary>
	/// <param name="lines">
	/// The data lines - empty lines and spaces are automatically deleted before BASE-64 decoding
	///               takes place.
	/// </param>
	/// <returns>The decoded data bytes</returns>
	/// <seealso cref="IKeyPairResourceParser.JoinDataLines"/>
	public static byte[] ExtractDataBytes(Collection<string> lines) {
		string data = IKeyPairResourceParser.JoinDataLines(lines);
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
		return IKeyPairResourceParser.ContainsMarkerLine(lines, Collections.SingletonList<string>(ValidateUtils.CheckNotNullAndNotEmpty(marker, "No marker")));
	}

	public static bool ContainsMarkerLine(List<string> lines, List<string> markers) {
		return IKeyPairResourceParser.FindMarkerLine(lines, markers) != null;
	}

	/// <summary>Attempts to locate a line that contains one of the markers</summary>
	/// <param name="lines">The list of lines to scan - ignored if <c>null</c>/empty</param>
	/// <param name="markers">The markers to match - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> whose key is the first line index that matched and value
	///                 the matched marker index - <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="IKeyPairResourceParser.FindMarkerLine"/>
	public static AbstractMap.SimpleImmutableEntry<int?, int?> FindMarkerLine(List<string> lines, List<string> markers) {
		return IKeyPairResourceParser.FindMarkerLine(lines, 0, markers);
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

	public static IKeyPairResourceParser Aggregate(params IKeyPairResourceParser[] parsers) {
		return IKeyPairResourceParser.Aggregate(Arrays.AsList<IKeyPairResourceParser>(ValidateUtils.CheckNotNullAndNotEmpty<IKeyPairResourceParser>(parsers, "No parsers to aggregate")));
	}

	internal sealed class KeyPairResourceParser_2 : IKeyPairResourceParser {
		internal KeyPairResourceParser_2(Collection<IKeyPairResourceParser> val_parsers) {
			this.val_parsers = val_parsers;
		}

		public Collection<KeyPair> LoadKeyPairs(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider passwordProvider, List<string> lines) {
			Collection<KeyPair> keyPairs = Collections.EmptyList<KeyPair>();
			foreach (IKeyPairResourceParser p in val_parsers) {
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

		public bool CanExtractKeyPairs(INamedResource resourceKey, List<string> lines) {
			foreach (IKeyPairResourceParser p in val_parsers) {
				if (p.CanExtractKeyPairs(resourceKey, lines)) {
					return true;
				}
			}
			return false;
		}

		public override string ToString() {
			return (typeof(IKeyPairResourceParser)).GetSimpleName() + "[aggregate]";
		}

		internal readonly Collection<IKeyPairResourceParser> val_parsers;
	}

	public static IKeyPairResourceParser Aggregate(Collection<IKeyPairResourceParser> parsers) {
		ValidateUtils.CheckNotNullAndNotEmpty<IKeyPairResourceParser, Collection<IKeyPairResourceParser>>(parsers, "No parsers to aggregate");
		return new KeyPairResourceParser_2(parsers);
	}
}
