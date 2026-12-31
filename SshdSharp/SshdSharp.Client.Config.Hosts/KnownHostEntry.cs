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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Contains a representation of an entry in the <c>known_hosts</c> file</summary>
public class KnownHostEntry : HostPatternsHolder {
	/// <summary>Character that denotes that start of a marker</summary>
	[Sharpen.JavaName("MARKER_INDICATOR")] public const char MarkerIndicator = '@';

	/// <summary>Standard OpenSSH config file name</summary>
	[Sharpen.JavaName("STD_HOSTS_FILENAME")] public const string StdHostsFilename = "known_hosts";

	[Sharpen.JavaName("LOG")] private static readonly Logger Log = LoggerFactory.GetLogger(typeof(KnownHostEntry));

	internal sealed class LazyDefaultConfigFileHolder {
		[Sharpen.JavaName("HOSTS_FILE")] internal static readonly Path HostsFile = PublicKeyEntry.GetDefaultKeysFolderPath().Resolve(StdHostsFilename);

		internal LazyDefaultConfigFileHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	private string line;

	private string marker;

	private AuthorizedKeyEntry keyEntry;

	private KnownHostHashValue hashedEntry;

	public KnownHostEntry() {
	}

	/// <param name="line">The original line from which this entry was created</param>
	public KnownHostEntry(string line) {
		this.line = line;
	}

	/// <summary>The original line from which this entry was created</summary>
	/// <value>The original line from which this entry was created</value>
	public virtual string ConfigLine {
		get {
			return line;
		}
		set {
			this.line = value;
		}
	}

	public virtual string Marker {
		get {
			return marker;
		}
		set {
			this.marker = value;
		}
	}

	public virtual AuthorizedKeyEntry KeyEntry {
		get {
			return keyEntry;
		}
		set {
			this.keyEntry = value;
		}
	}

	public virtual KnownHostHashValue HashedEntry {
		get {
			return hashedEntry;
		}
		set {
			this.hashedEntry = value;
		}
	}

	public override bool IsHostMatch(string host, int port) {
		if (base.IsHostMatch(host, port)) {
			return true;
		}
		KnownHostHashValue hash = HashedEntry;
		return (hash != null) && hash.IsHostMatch(host, port);
	}

	public override string ToString() {
		return ConfigLine;
	}

	/// <returns>The default <c>Path</c> location of the OpenSSH known hosts file</returns>
	public static Path GetDefaultKnownHostsFile() {
		return KnownHostEntry.LazyDefaultConfigFileHolder.HostsFile;
	}

	public static List<KnownHostEntry> ReadKnownHostEntries(Path path, params OpenOption[] options) {
		using (InputStream input = Files.NewInputStream(path, options))
		{
			return ReadKnownHostEntries(input, true);
		}
	}

	public static List<KnownHostEntry> ReadKnownHostEntries(URL url) {
		using (InputStream input = url.OpenStream())
		{
			return ReadKnownHostEntries(input, true);
		}
	}

	public static List<KnownHostEntry> ReadKnownHostEntries(InputStream inStream, bool okToClose) {
		using (Reader reader = new InputStreamReader(NoCloseInputStream.ResolveInputStream(inStream, okToClose), StandardCharsets.UTF_8))
		{
			return ReadKnownHostEntries(reader, true);
		}
	}

	public static List<KnownHostEntry> ReadKnownHostEntries(Reader rdr, bool okToClose) {
		using (BufferedReader buf = new BufferedReader(NoCloseReader.ResolveReader(rdr, okToClose)))
		{
			return ReadKnownHostEntries(buf);
		}
	}

	/// <summary>Reads configuration entries</summary>
	/// <param name="rdr">The <c>BufferedReader</c> to use</param>
	/// <returns>The <c>List</c> of read <see cref="KnownHostEntry"/>-ies</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the read configuration</exception>
	public static List<KnownHostEntry> ReadKnownHostEntries(BufferedReader rdr) {
		List<KnownHostEntry> entries = null;
		int lineNumber = 1;
		for (string line = rdr.ReadLine(); line != null; line = rdr.ReadLine(), lineNumber++) {
			line = GenericUtils.TrimToEmpty(line);
			if (GenericUtils.IsEmpty(Strings.Chars(line))) {
				continue;
			}
			int pos = line.IndexOfOrdinal(PublicKeyEntry.CommentChar);
			if (pos == 0) {
				continue;
			}
			if (pos > 0) {
				line = line.SubstringTo(0, pos);
				line = line.TrimAscii();
			}
			try {
				KnownHostEntry entry = ParseKnownHostEntry(line);
				if (entry == null) {
					continue;
				}
				if (entries == null) {
					entries = new ArrayList<KnownHostEntry>();
				}
				entries.Add(entry);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				// TODO consider consulting a user callback
				Log.Warn("Invalid known_hosts line #" + lineNumber + " '" + line + "': " + e.Message);
			}
		}
		if (entries == null) {
			return Collections.EmptyList<KnownHostEntry>();
		}
		else {
			return entries;
		}
	}

	public static KnownHostEntry ParseKnownHostEntry(string line) {
		return GenericUtils.IsEmpty(Strings.Chars(line)) ? null : ParseKnownHostEntry<KnownHostEntry>(new KnownHostEntry(), line);
	}

	public static E ParseKnownHostEntry<E>(E entry, string data) where E : KnownHostEntry {
		if (data == null) {
			return default;
		}
		string line = GenericUtils.ReplaceWhitespaceAndTrim(data);
		if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == PublicKeyEntry.CommentChar)) {
			return default;
		}
		entry.ConfigLine = line;
		if (line[0] == MarkerIndicator) {
			int pos = line.IndexOfOrdinal(' ');
			ValidateUtils.CheckTrue(pos > 0, "Missing marker name end delimiter in line=%s", data);
			ValidateUtils.CheckTrue(pos > 1, "No marker name after indicator in line=%s", data);
			entry.Marker = line.SubstringTo(1, pos);
			line = line.Substring(pos + 1).TrimAscii();
		}
		else {
			entry.Marker = null;
		}
		int pos_1 = line.IndexOfOrdinal(' ');
		ValidateUtils.CheckTrue(pos_1 > 0, "Missing host patterns end delimiter in line=%s", data);
		string hostPattern = line.SubstringTo(0, pos_1);
		line = line.Substring(pos_1 + 1).TrimAscii();
		if (hostPattern[0] == KnownHostHashValue.HashedHostDelimiter) {
			KnownHostHashValue hash = ValidateUtils.CheckNotNull<KnownHostHashValue>(KnownHostHashValue.Parse(hostPattern), "Failed to extract host hash value from line=%s", data);
			entry.HashedEntry = hash;
			entry.Patterns = null;
		}
		else {
			entry.HashedEntry = null;
			entry.Patterns = HostPatternsHolder.ParsePatterns(GenericUtils.Split(hostPattern, ','));
		}
		AuthorizedKeyEntry key = PublicKeyEntry.ParsePublicKeyEntry<AuthorizedKeyEntry>(new AuthorizedKeyEntry(), ValidateUtils.CheckNotNullAndNotEmpty(line, "No valid key entry recovered from line=%s", data));
		if (key == null) {
			return default;
		}
		entry.KeyEntry = key;
		return entry;
	}
}
