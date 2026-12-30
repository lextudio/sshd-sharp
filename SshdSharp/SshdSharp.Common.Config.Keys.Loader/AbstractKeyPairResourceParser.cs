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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractKeyPairResourceParser : AbstractLoggingBean, KeyPairResourceParser {
	private readonly List<string> beginners;

	private readonly List<string> enders;

	private readonly List<List<string>> endingMarkers;

	/*
	 * @param beginners The markers that indicate the beginning of a parsing block
	 * @param enders    The <U>matching</U> (by position) markers that indicate the end of a parsing block
	 */
	protected internal AbstractKeyPairResourceParser(List<string> beginners, List<string> enders) {
		this.beginners = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(beginners, "No begin markers");
		this.enders = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(enders, "No end markers");
		ValidateUtils.CheckTrue(beginners.Size() == enders.Size(), "Mismatched begin(%d)/end(%d) markers sizes", beginners.Size(), enders.Size());
		endingMarkers = new ArrayList<List<string>>(enders.Size());
		enders.ForEach(new ConsumerLambda<string>((m) => endingMarkers.Add(Collections.SingletonList<string>(m))));
	}

	public virtual List<string> GetBeginners() {
		return beginners;
	}

	public virtual List<string> GetEnders() {
		return enders;
	}

	/*
	 * @return A {@link List} of same size as the ending markers, where each ending marker is encapsulated inside a
	 *         singleton list and resides as the <U>same index</U> as the marker it encapsulates
	 */
	public virtual List<List<string>> GetEndingMarkers() {
		return endingMarkers;
	}

	public virtual bool CanExtractKeyPairs(NamedResource resourceKey, List<string> lines) {
		return KeyPairResourceParser.ContainsMarkerLine(lines, GetBeginners());
	}

	public virtual Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines) {
		Collection<KeyPair> keyPairs = Collections.EmptyList<KeyPair>();
		List<string> beginMarkers = GetBeginners();
		List<List<string>> endMarkers = GetEndingMarkers();
		for (Map.Entry<int?, int?> markerPos = KeyPairResourceParser.FindMarkerLine(lines, beginMarkers); markerPos != null; ) {
			int startIndex = markerPos.GetKey().Value;
			string startLine = lines.Get(startIndex);
			startIndex++;
			int markerIndex = markerPos.GetValue().Value;
			List<string> ender = endMarkers.Get(markerIndex);
			markerPos = KeyPairResourceParser.FindMarkerLine(lines, startIndex, ender);
			if (markerPos == null) {
				throw new StreamCorruptedException("Missing end marker (" + ender + ") after line #" + startIndex);
			}
			int endIndex = markerPos.GetKey().Value;
			string endLine = lines.Get(endIndex);
			Map.Entry<Map<string, string>, List<string>> result = SeparateDataLinesFromHeaders(session, resourceKey, startLine, endLine, lines.SubList(startIndex, endIndex));
			Map<string, string> headers = result.GetKey();
			List<string> dataLines = result.GetValue();
			Collection<KeyPair> kps = ExtractKeyPairs(session, resourceKey, startLine, endLine, passwordProvider, (dataLines == null) ? Collections.EmptyList<string>() : dataLines, (headers == null) ? Collections.EmptyMap<string, string>() : headers);
			if (GenericUtils.IsNotEmpty(kps)) {
				if (GenericUtils.IsEmpty(keyPairs)) {
					keyPairs = new LinkedList<KeyPair>(kps);
				}
				else {
					keyPairs.AddAll(kps);
				}
			}
			// see if there are more
			markerPos = KeyPairResourceParser.FindMarkerLine(lines, endIndex + 1, beginMarkers);
		}
		return keyPairs;
	}

	protected internal virtual Map.Entry<Map<string, string>, List<string>> SeparateDataLinesFromHeaders(SessionContext session, NamedResource resourceKey, string startLine, string endLine, List<string> dataLines) {
		return new AbstractMap.SimpleImmutableEntry<Map<string, string>, List<string>>(Collections.EmptyMap<string, string>(), dataLines);
	}

	/*
	 * Extracts the key pairs within a <U>single</U> delimited by markers block of lines. By default cleans up the empty
	 * lines, joins them and converts them from BASE64
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey              A hint as to the origin of the text lines
	 * @param  beginMarker              The line containing the begin marker
	 * @param  endMarker                The line containing the end marker
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted
	 * @param  lines                    The block of lines between the markers
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The extracted {@link KeyPair}s - may be {@code null}/empty if none.
	 * @throws IOException              If failed to parse the data
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	public virtual Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, List<string> lines, Map<string, string> headers) {
		byte[] dataBytes = KeyPairResourceParser.ExtractDataBytes(lines);
		try {
			return ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, dataBytes, headers);
		}
		finally {
			Arrays.Fill(dataBytes, unchecked((byte)(0)));
			// clean up sensitive data a.s.a.p.
		}
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey              A hint as to the origin of the text lines
	 * @param  beginMarker              The line containing the begin marker
	 * @param  endMarker                The line containing the end marker
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted
	 * @param  bytes                    The decoded bytes from the lines containing the data
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The extracted {@link KeyPair}s - may be {@code null}/empty if none.
	 * @throws IOException              If failed to parse the data
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	public virtual Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, byte[] bytes, Map<string, string> headers) {
		if (log.IsTraceEnabled()) {
			BufferUtils.DumpHex(GetSimplifiedLogger(), Level.FINER, beginMarker, ':', 16, bytes);
		}
		using (InputStream bais = new ByteArrayInputStream(bytes))
		{
			return ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, bais, headers);
		}
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey              A hint as to the origin of the text lines
	 * @param  beginMarker              The line containing the begin marker
	 * @param  endMarker                The line containing the end marker
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted
	 * @param  stream                   The decoded data {@link InputStream}
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The extracted {@link KeyPair}s - may be {@code null}/empty if none.
	 * @throws IOException              If failed to parse the data
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	public abstract Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers);
}
