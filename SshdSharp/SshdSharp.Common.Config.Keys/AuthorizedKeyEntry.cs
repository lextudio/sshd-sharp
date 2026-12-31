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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Represents an entry in the user's <c>authorized_keys</c> file according to the
/// OpenSSH
/// format. Note: <c>equals/hashCode</c> check only the key type and data - the comment and/or login options
/// are not considered part of equality
/// </summary>
public class AuthorizedKeyEntry : PublicKeyEntry {
	[Sharpen.JavaName("BOOLEAN_OPTION_NEGATION_INDICATOR")] public const char BooleanOptionNegationIndicator = '!';

	private string comment;

	// for options that have no value, "true" is used
	private Map<string, string> loginOptions = Collections.EmptyMap<string, string>();

	public AuthorizedKeyEntry() {
	}

	public virtual string Comment {
		get {
			return comment;
		}
		set {
			this.comment = value;
		}
	}

	public virtual Map<string, string> LoginOptions {
		get {
			return loginOptions;
		}
		set {
			if (value == null) {
				this.loginOptions = Collections.EmptyMap<string, string>();
			}
			else {
				this.loginOptions = value;
			}
		}
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="fallbackResolver">
	/// The <see cref="IPublicKeyEntryResolver"/> to consult if none of the built-in ones can
	///                                  be used. If <c>null</c> and no built-in resolver can be used then an
	///                                  <c>InvalidKeySpecException</c> is thrown.
	/// </param>
	/// <returns>
	/// The resolved <c>PublicKey</c> - or <c>null</c> if could not be resolved.
	///                                  Note: may be called only after key type and data bytes have been set or
	///                                  exception(s) may be thrown
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key</exception>
	/// <seealso cref="PublicKeyEntry.ResolvePublicKey"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	public virtual PublicKey ResolvePublicKey(ISessionContext session, IPublicKeyEntryResolver fallbackResolver) {
		return ResolvePublicKey(session, LoginOptions, fallbackResolver);
	}

	public override PublicKey AppendPublicKey(ISessionContext session, Appendable sb, IPublicKeyEntryResolver fallbackResolver) {
		Map<string, string> options = LoginOptions;
		if (MapEntryUtils.IsNotEmpty(options)) {
			int index = 0;
			// Cannot use forEach because the index value is not effectively final
			foreach (Map.Entry<string, string> oe in options.EntrySet()) {
				string key = oe.GetKey();
				string value = oe.GetValue();
				if (index > 0) {
					sb.Append(',');
				}
				sb.Append(Strings.Chars(key));
				// TODO figure out a way to remember which options where quoted
				// TODO figure out a way to remember which options had no value
				if (!"true".Equals(value)) {
					sb.Append('=').Append(Strings.Chars(value));
				}
				index++;
			}
			if (index > 0) {
				sb.Append(' ');
			}
		}
		PublicKey key_1 = base.AppendPublicKey(session, sb, fallbackResolver);
		string kc = Comment;
		if (!GenericUtils.IsEmpty(Strings.Chars(kc))) {
			sb.Append(' ').Append(Strings.Chars(kc));
		}
		return key_1;
	}

	// to avoid Findbugs[EQ_DOESNT_OVERRIDE_EQUALS]
	public override int GetHashCode() {
		return base.GetHashCode();
	}

	// to avoid Findbugs[EQ_DOESNT_OVERRIDE_EQUALS]
	public override bool Equals(object obj) {
		return base.Equals(obj);
	}

	public override string ToString() {
		string entry = base.ToString();
		string kc = Comment;
		Map<string, string> ko = LoginOptions;
		return (MapEntryUtils.IsEmpty(ko) ? "" : ko.ToString() + " ") + entry + (GenericUtils.IsEmpty(Strings.Chars(kc)) ? "" : " " + kc);
	}

	/// <summary>Reads read the contents of an <c>authorized_keys</c> file</summary>
	/// <param name="url">The <c>URL</c> to read from</param>
	/// <returns>A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there</returns>
	/// <exception cref="System.IO.IOException">If failed to read or parse the entries</exception>
	/// <seealso cref="AuthorizedKeyEntry.ReadAuthorizedKeys"/>
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(URL url) {
		using (InputStream @in = url.OpenStream())
		{
			return ReadAuthorizedKeys(@in, true);
		}
	}

	/// <summary>Reads read the contents of an <c>authorized_keys</c> file</summary>
	/// <param name="path"><c>Path</c> to read from</param>
	/// <param name="options">The <c>OpenOption</c>s to use - if unspecified then appropriate defaults assumed</param>
	/// <returns>A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there</returns>
	/// <exception cref="System.IO.IOException">If failed to read or parse the entries</exception>
	/// <seealso cref="AuthorizedKeyEntry.ReadAuthorizedKeys"/>
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(Path path, params OpenOption[] options) {
		using (InputStream @in = Files.NewInputStream(path, options))
		{
			return ReadAuthorizedKeys(@in, true);
		}
	}

	/// <summary>Reads read the contents of an <c>authorized_keys</c> file</summary>
	/// <param name="in">The <c>InputStream</c> to use to read the contents of an <c>authorized_keys</c> file</param>
	/// <param name="okToClose"><c>true</c> if method may close the input regardless success or failure</param>
	/// <returns>A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there</returns>
	/// <exception cref="System.IO.IOException">If failed to read or parse the entries</exception>
	/// <seealso cref="AuthorizedKeyEntry.ReadAuthorizedKeys"/>
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(InputStream @in, bool okToClose) {
		using (Reader rdr = new InputStreamReader(NoCloseInputStream.ResolveInputStream(@in, okToClose), StandardCharsets.UTF_8))
		{
			return ReadAuthorizedKeys(rdr, true);
		}
	}

	/// <summary>Reads read the contents of an <c>authorized_keys</c> file</summary>
	/// <param name="rdr">The <c>Reader</c> to use to read the contents of an <c>authorized_keys</c> file</param>
	/// <param name="okToClose"><c>true</c> if method may close the input regardless success or failure</param>
	/// <returns>A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there</returns>
	/// <exception cref="System.IO.IOException">If failed to read or parse the entries</exception>
	/// <seealso cref="AuthorizedKeyEntry.ReadAuthorizedKeys"/>
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(Reader rdr, bool okToClose) {
		using (BufferedReader buf = new BufferedReader(NoCloseReader.ResolveReader(rdr, okToClose)))
		{
			return ReadAuthorizedKeys(buf);
		}
	}

	/// <param name="rdr">The <c>BufferedReader</c> to use to read the contents of an <c>authorized_keys</c> file</param>
	/// <returns>A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there</returns>
	/// <exception cref="System.IO.IOException">If failed to read or parse the entries</exception>
	/// <seealso cref="AuthorizedKeyEntry.ParseAuthorizedKeyEntry"/>
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(BufferedReader rdr) {
		List<AuthorizedKeyEntry> entries = null;
		for (string line = rdr.ReadLine(); line != null; line = rdr.ReadLine()) {
			AuthorizedKeyEntry entry;
			try {
				entry = ParseAuthorizedKeyEntry(line);
				if (entry == null) {
					continue;
					// null, empty or comment line
				}
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to parse key entry=" + line + ": " + e.Message);
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				throw new StreamCorruptedException("Failed (" + e.GetType().GetSimpleName() + ")" + " to parse key entry=" + line + ": " + e.Message);
			}
			if (entries == null) {
				entries = new ArrayList<AuthorizedKeyEntry>();
			}
			entries.Add(entry);
		}
		if (entries == null) {
			return Collections.EmptyList<AuthorizedKeyEntry>();
		}
		else {
			return entries;
		}
	}

	/// <param name="value">Original line from an <c>authorized_keys</c> file</param>
	/// <returns>
	/// <see cref="AuthorizedKeyEntry"/> or <c>null</c> if the line is <c>null</c>/empty or
	///                                  a comment line
	/// </returns>
	/// <exception cref="System.ArgumentException">If failed to parse/decode the line</exception>
	/// <seealso cref="AuthorizedKeyEntry.ParseAuthorizedKeyEntry"/>
	public static AuthorizedKeyEntry ParseAuthorizedKeyEntry(string value) {
		return ParseAuthorizedKeyEntry(value, null);
	}

	/// <param name="value">Original line from an <c>authorized_keys</c> file</param>
	/// <param name="resolver">
	/// The <see cref="IPublicKeyEntryDataResolver"/> to use - if <c>null</c> one will be
	///                                  automatically resolved from the key type
	/// </param>
	/// <returns>
	/// <see cref="AuthorizedKeyEntry"/> or <c>null</c> if the line is <c>null</c>/empty or
	///                                  a comment line
	/// </returns>
	/// <exception cref="System.ArgumentException">If failed to parse/decode the line</exception>
	public static AuthorizedKeyEntry ParseAuthorizedKeyEntry(string value, IPublicKeyEntryDataResolver resolver) {
		string line = GenericUtils.ReplaceWhitespaceAndTrim(value);
		if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == PublicKeyEntry.CommentChar)) {
			return null;
		}
		int startPos = line.IndexOfOrdinal(' ');
		if (startPos <= 0) {
			throw new System.ArgumentException("Bad format (no key data delimiter): " + line);
		}
		int endPos = line.IndexOfOrdinal(' ', startPos + 1);
		if (endPos <= startPos) {
			endPos = line.Length;
		}
		string keyType = line.SubstringTo(0, startPos);
		object decoder = PublicKeyEntry.GetKeyDataEntryResolver(keyType);
		if (decoder == null) {
			decoder = KeyUtils.GetPublicKeyEntryDecoder(keyType);
		}
		AuthorizedKeyEntry entry = null;
		// assume this is due to the fact that it starts with login options
		if (decoder == null) {
			Map.Entry<string, string> comps = ResolveEntryComponents(line);
			string keyData = comps.GetValue();
			string options = comps.GetKey();
			if (keyData.StartsWithOrdinal("AAAA")) {
				// OpenSSH known_hosts is defined to use base64, and the key data contains the binary encoded string for
				// the key type again. So the base64 data always starts off with the uint32 length of the key type, with
				// always starts with at least 3 zero bytes (assuming the key type has less than 256 characters). 3 zero
				// bytes yield 4 A's in base64.
				//
				// So here we know that resolveEntryComponents() read ahead one token too far. This may happen if we
				// don't support the key type (we have no decoder for it).
				int i = options.LastIndexOfOrdinal(' ');
				if (i < 0) {
					// options must be equal to keyType. Just handle the original line.
					keyData = null;
				}
				else {
					keyData = options.Substring(i + 1) + ' ' + keyData;
					options = options.SubstringTo(0, i);
				}
			}
			if (keyData != null) {
				entry = ParseAuthorizedKeyEntry(keyData, resolver);
				ValidateUtils.CheckTrue(entry != null, "Bad format (no key data after login options): %s", line);
				entry.LoginOptions = ParseLoginOptions(options);
			}
		}
		if (entry == null) {
			string encData = (endPos < (line.Length - 1)) ? line.SubstringTo(0, endPos).TrimAscii() : line;
			string comment = (endPos < (line.Length - 1)) ? line.Substring(endPos + 1).TrimAscii() : null;
			entry = PublicKeyEntry.ParsePublicKeyEntry<AuthorizedKeyEntry>(new AuthorizedKeyEntry(), encData, resolver);
			entry.Comment = comment;
		}
		return entry;
	}

	/// <summary>
	/// Parses a single line from an <c>authorized_keys</c> file that is known to contain login options and
	/// separates it to the options and the rest of the line.
	/// </summary>
	/// <param name="entryLine">The line to be parsed</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> representing the parsed data where key=login options part and
	///                   value=rest of the data - <c>null</c> if no data in line or line starts with comment character
	/// </returns>
	public static AbstractMap.SimpleImmutableEntry<string, string> ResolveEntryComponents(string entryLine) {
		string line = GenericUtils.ReplaceWhitespaceAndTrim(entryLine);
		if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == PublicKeyEntry.CommentChar)) {
			return null;
		}
		for (int lastPos = 0; lastPos < line.Length; ) {
			int startPos = line.IndexOfOrdinal(' ', lastPos);
			if (startPos < lastPos) {
				throw new System.ArgumentException("Bad format (no key data delimiter): " + line);
			}
			int quotePos = line.IndexOfOrdinal('"', startPos + 1);
			// If found quotes after the space then assume part of a login option
			if (quotePos > startPos) {
				lastPos = quotePos + 1;
				continue;
			}
			string loginOptions = line.SubstringTo(0, startPos).TrimAscii();
			string remainder = line.Substring(startPos + 1).TrimAscii();
			return new AbstractMap.SimpleImmutableEntry<string, string>(loginOptions, remainder);
		}
		throw new System.ArgumentException("Bad format (no key data contents): " + line);
	}

	/// <summary>
	/// Parses login options line according to
	/// sshd(8) - AUTHORIZED_KEYS_FILE_FORMAT
	/// guidelines. Note:
	/// </summary>
	/// <param name="options">The options line to parse - ignored if <c>null</c>/empty/blank</param>
	/// <returns>A <c>NavigableMap</c> where key=case insensitive option name and value=the parsed value.</returns>
	/// <seealso cref="AuthorizedKeyEntry.AddLoginOption"/>
	/// <remarks>
	/// <list type="bullet">
	/// <para>
	/// <item><description>Options that have a value are automatically stripped of any surrounding double quotes./</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Options that have no value are marked as <c>true/false</c> - according to the
	/// <see cref="AuthorizedKeyEntry.BooleanOptionNegationIndicator"/>.</description></item>
	/// </para>
	///
	/// <para>
	/// <item><description>Options that appear multiple times are simply concatenated using comma as separator.</description></item>
	/// </para>
	/// </list>
	/// </remarks>
	public static NavigableMap<string, string> ParseLoginOptions(string options) {
		string line = GenericUtils.ReplaceWhitespaceAndTrim(options);
		int len = GenericUtils.Length(Strings.Chars(line));
		if (len <= 0) {
			return Collections.EmptyNavigableMap<string, string>();
		}
		NavigableMap<string, string> optsMap = new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER);
		int lastPos = 0;
		for (int curPos = 0; curPos < len; curPos++) {
			int nextPos = line.IndexOfOrdinal(',', curPos);
			if (nextPos < curPos) {
				break;
			}
			// check if "true" comma or one inside quotes
			int quotePos = line.IndexOfOrdinal('"', curPos);
			if ((quotePos >= lastPos) && (quotePos < nextPos)) {
				nextPos = line.IndexOfOrdinal('"', quotePos + 1);
				if (nextPos <= quotePos) {
					throw new System.ArgumentException("Bad format (imbalanced quoted command): " + line);
				}
				// Make sure either comma or no more options follow the 2nd quote
				for (nextPos++; nextPos < len; nextPos++) {
					char ch = line[nextPos];
					if (ch == ',') {
						break;
					}
					if (ch != ' ') {
						throw new System.ArgumentException("Bad format (incorrect list format): " + line);
					}
				}
			}
			AddLoginOption(optsMap, line.SubstringTo(lastPos, nextPos));
			lastPos = nextPos + 1;
			curPos = lastPos;
		}
		// Any leftovers at end of line ?
		if (lastPos < len) {
			AddLoginOption(optsMap, line.Substring(lastPos));
		}
		return optsMap;
	}

	/// <summary>
	/// Parses and adds a new option to the options map. If a valued option is re-specified then its value(s) are
	/// concatenated using comma as separator.
	/// </summary>
	/// <param name="optsMap">Options map to add to</param>
	/// <param name="option">The option data to parse - ignored if <c>null</c>/empty/blank</param>
	/// <returns>The updated entry - <c>null</c> if no option updated in the map</returns>
	/// <exception cref="System.InvalidOperationException">If a boolean option is re-specified</exception>
	public static AbstractMap.SimpleImmutableEntry<string, string> AddLoginOption(Map<string, string> optsMap, string option) {
		string p = GenericUtils.TrimToEmpty(option);
		if (GenericUtils.IsEmpty(Strings.Chars(p))) {
			return null;
		}
		int pos = p.IndexOfOrdinal('=');
		string name = (pos < 0) ? p : GenericUtils.TrimToEmpty(p.SubstringTo(0, pos));
		CharSequence value = (pos < 0) ? null : Strings.Chars(GenericUtils.TrimToEmpty(p.Substring(pos + 1)));
		value = GenericUtils.StripQuotes(value);
		if (value == null) {
			value = Strings.Chars(Boolean.ToString(name[0] != BooleanOptionNegationIndicator));
		}
		AbstractMap.SimpleImmutableEntry<string, string> entry = new AbstractMap.SimpleImmutableEntry<string, string>(name, value.ToString());
		string prev = optsMap.Put(entry.GetKey(), entry.GetValue());
		if (prev != null) {
			if (pos < 0) {
				throw new System.InvalidOperationException("Bad format (boolean option (" + name + ") re-specified): " + p);
			}
			optsMap.Put(entry.GetKey(), prev + "," + entry.GetValue());
		}
		return entry;
	}
}
