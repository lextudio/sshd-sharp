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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractKeyPairResourceParser : AbstractLoggingBean, IKeyPairResourceParser {
	private readonly List<string> beginners;

	private readonly List<string> enders;

	private readonly List<List<string>> endingMarkers;

	/// <param name="beginners">The markers that indicate the beginning of a parsing block</param>
	/// <param name="enders">The matching (by position) markers that indicate the end of a parsing block</param>
	protected internal AbstractKeyPairResourceParser(List<string> beginners, List<string> enders) {
		this.beginners = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(beginners, "No begin markers");
		this.enders = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(enders, "No end markers");
		ValidateUtils.CheckTrue(beginners.Size() == enders.Size(), "Mismatched begin(%d)/end(%d) markers sizes", beginners.Size(), enders.Size());
		endingMarkers = new ArrayList<List<string>>(enders.Size());
		enders.ForEach(new ConsumerLambda<string>((m) => endingMarkers.Add(Collections.SingletonList<string>(m))));
	}

	public virtual List<string> Beginners => beginners;

	public virtual List<string> Enders => enders;

	/// <summary>
	/// A <c>List</c> of same size as the ending markers, where each ending marker is encapsulated inside a
	///         singleton list and resides as the same index as the marker it encapsulates
	/// </summary>
	/// <value>
	/// A <c>List</c> of same size as the ending markers, where each ending marker is encapsulated inside a
	///         singleton list and resides as the same index as the marker it encapsulates
	/// </value>
	public virtual List<List<string>> EndingMarkers => endingMarkers;

	public virtual bool CanExtractKeyPairs(INamedResource resourceKey, List<string> lines) {
		return IKeyPairResourceParser.ContainsMarkerLine(lines, Beginners);
	}

	public virtual Collection<KeyPair> LoadKeyPairs(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider passwordProvider, List<string> lines) {
		Collection<KeyPair> keyPairs = Collections.EmptyList<KeyPair>();
		List<string> beginMarkers = Beginners;
		List<List<string>> endMarkers = EndingMarkers;
		for (Map.Entry<int?, int?> markerPos = IKeyPairResourceParser.FindMarkerLine(lines, beginMarkers); markerPos != null; ) {
			int startIndex = markerPos.GetKey().Value;
			string startLine = lines.Get(startIndex);
			startIndex++;
			int markerIndex = markerPos.GetValue().Value;
			List<string> ender = endMarkers.Get(markerIndex);
			markerPos = IKeyPairResourceParser.FindMarkerLine(lines, startIndex, ender);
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
			markerPos = IKeyPairResourceParser.FindMarkerLine(lines, endIndex + 1, beginMarkers);
		}
		return keyPairs;
	}

	protected internal virtual Map.Entry<Map<string, string>, List<string>> SeparateDataLinesFromHeaders(ISessionContext session, INamedResource resourceKey, string startLine, string endLine, List<string> dataLines) {
		return new AbstractMap.SimpleImmutableEntry<Map<string, string>, List<string>>(Collections.EmptyMap<string, string>(), dataLines);
	}

	/// <summary>
	/// Extracts the key pairs within a single delimited by markers block of lines. By default cleans up the empty
	/// lines, joins them and converts them from BASE64
	/// </summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="beginMarker">The line containing the begin marker</param>
	/// <param name="endMarker">The line containing the end marker</param>
	/// <param name="passwordProvider">
	/// The <see cref="IFilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted
	/// </param>
	/// <param name="lines">The block of lines between the markers</param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The extracted <c>KeyPair</c>s - may be <c>null</c>/empty if none.</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	public virtual Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, List<string> lines, Map<string, string> headers) {
		byte[] dataBytes = IKeyPairResourceParser.ExtractDataBytes(lines);
		try {
			return ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, dataBytes, headers);
		}
		finally {
			Arrays.Fill(dataBytes, unchecked((byte)(0)));
			// clean up sensitive data a.s.a.p.
		}
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="beginMarker">The line containing the begin marker</param>
	/// <param name="endMarker">The line containing the end marker</param>
	/// <param name="passwordProvider">
	/// The <see cref="IFilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted
	/// </param>
	/// <param name="bytes">The decoded bytes from the lines containing the data</param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The extracted <c>KeyPair</c>s - may be <c>null</c>/empty if none.</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	public virtual Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, byte[] bytes, Map<string, string> headers) {
		if (log.IsTraceEnabled()) {
			BufferUtils.DumpHex(SimplifiedLogger, Level.FINER, beginMarker, ':', 16, bytes);
		}
		using (InputStream bais = new ByteArrayInputStream(bytes))
		{
			return ExtractKeyPairs(session, resourceKey, beginMarker, endMarker, passwordProvider, bais, headers);
		}
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="beginMarker">The line containing the begin marker</param>
	/// <param name="endMarker">The line containing the end marker</param>
	/// <param name="passwordProvider">
	/// The <see cref="IFilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted
	/// </param>
	/// <param name="stream">The decoded data <c>InputStream</c></param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The extracted <c>KeyPair</c>s - may be <c>null</c>/empty if none.</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	public abstract Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers);
}
