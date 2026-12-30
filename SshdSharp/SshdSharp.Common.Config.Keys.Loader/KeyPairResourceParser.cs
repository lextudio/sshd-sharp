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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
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

	/*
	 * An empty parser that never fails, but always report that it cannot extract key pairs and returns empty list if
	 * asked to load
	 */
	public static readonly KeyPairResourceParser EMPTY = new KeyPairResourceParser_1();

	/*
	 * @param  resourceKey              A hint as to the origin of the text lines
	 * @param  lines                    The resource lines
	 * @return                          {@code true} if the parser can extract some key pairs from the lines
	 * @throws IOException              If failed to process the lines
	 * @throws GeneralSecurityException If failed to extract information regarding the possibility to extract the key
	 *                                  pairs
	 */
	bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines);

	/*
	 * Converts the lines assumed to contain BASE-64 encoded data into the actual content bytes.
	 *
	 * @param  lines The data lines - empty lines and spaces are automatically deleted <U>before</U> BASE-64 decoding
	 *               takes place.
	 * @return       The decoded data bytes
	 * @see          #joinDataLines(Collection)
	 */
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

	/*
	 * Attempts to locate a line that contains one of the markers
	 *
	 * @param  lines   The list of lines to scan - ignored if {@code null}/empty
	 * @param  markers The markers to match - ignored if {@code null}/empty
	 * @return         A {@link SimpleImmutableEntry} whose key is the <U>first</U> line index that matched and value
	 *                 the matched marker index - {@code null} if no match found
	 * @see            #findMarkerLine(List, int, List)
	 */
	public static AbstractMap.SimpleImmutableEntry<int?, int?> FindMarkerLine(List<string> lines, List<string> markers) {
		return KeyPairResourceParser.FindMarkerLine(lines, 0, markers);
	}

	/*
	 * Attempts to locate a line that contains one of the markers
	 *
	 * @param  lines     The list of lines to scan - ignored if {@code null}/empty
	 * @param  startLine The scan start line index
	 * @param  markers   The markers to match - ignored if {@code null}/empty
	 * @return           A {@link SimpleImmutableEntry} whose key is the <U>first</U> line index that matched and value
	 *                   the matched marker index - {@code null} if no match found
	 */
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
