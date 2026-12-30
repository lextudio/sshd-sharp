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
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Represents an entry in the user's {@code authorized_keys} file according to the
 * <A HREF="http://en.wikibooks.org/wiki/OpenSSH/Client_Configuration_Files#.7E.2F.ssh.2Fauthorized_keys">OpenSSH
 * format</A>. <B>Note:</B> {@code equals/hashCode} check only the key type and data - the comment and/or login options
 * are not considered part of equality
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="http://man.openbsd.org/sshd.8#AUTHORIZED_KEYS_FILE_FORMAT">sshd(8) - AUTHORIZED_KEYS_FILE_FORMAT</A>
 */
public class AuthorizedKeyEntry : PublicKeyEntry {
	public const char BOOLEAN_OPTION_NEGATION_INDICATOR = '!';

	private string comment;

	// for options that have no value, "true" is used
	private Map<string, string> loginOptions = Collections.EmptyMap<string, string>();

	public AuthorizedKeyEntry() {
	}

	public virtual string GetComment() {
		return comment;
	}

	public virtual void SetComment(string value) {
		this.comment = value;
	}

	public virtual Map<string, string> GetLoginOptions() {
		return loginOptions;
	}

	public virtual void SetLoginOptions(Map<string, string> value) {
		if (value == null) {
			this.loginOptions = Collections.EmptyMap<string, string>();
		}
		else {
			this.loginOptions = value;
		}
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  fallbackResolver         The {@link PublicKeyEntryResolver} to consult if none of the built-in ones can
	 *                                  be used. If {@code null} and no built-in resolver can be used then an
	 *                                  {@link InvalidKeySpecException} is thrown.
	 * @return                          The resolved {@link PublicKey} - or {@code null} if could not be resolved.
	 *                                  <B>Note:</B> may be called only after key type and data bytes have been set or
	 *                                  exception(s) may be thrown
	 * @throws IOException              If failed to decode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 * @see                             PublicKeyEntry#resolvePublicKey(SessionContext, Map, PublicKeyEntryResolver)
	 */
	public virtual PublicKey ResolvePublicKey(SessionContext session, PublicKeyEntryResolver fallbackResolver) {
		return ResolvePublicKey(session, GetLoginOptions(), fallbackResolver);
	}

	public override PublicKey AppendPublicKey(SessionContext session, Appendable sb, PublicKeyEntryResolver fallbackResolver) {
		Map<string, string> options = GetLoginOptions();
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
		string kc = GetComment();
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
		string kc = GetComment();
		Map<string, string> ko = GetLoginOptions();
		return (MapEntryUtils.IsEmpty(ko) ? "" : ko.ToString() + " ") + entry + (GenericUtils.IsEmpty(Strings.Chars(kc)) ? "" : " " + kc);
	}

	/*
	 * Reads read the contents of an {@code authorized_keys} file
	 *
	 * @param  url         The {@link URL} to read from
	 * @return             A {@link List} of all the {@link AuthorizedKeyEntry}-ies found there
	 * @throws IOException If failed to read or parse the entries
	 * @see                #readAuthorizedKeys(InputStream, boolean)
	 */
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(URL url) {
		using (InputStream @in = url.OpenStream())
		{
			return ReadAuthorizedKeys(@in, true);
		}
	}

	/*
	 * Reads read the contents of an {@code authorized_keys} file
	 *
	 * @param  path        {@link Path} to read from
	 * @param  options     The {@link OpenOption}s to use - if unspecified then appropriate defaults assumed
	 * @return             A {@link List} of all the {@link AuthorizedKeyEntry}-ies found there
	 * @throws IOException If failed to read or parse the entries
	 * @see                #readAuthorizedKeys(InputStream, boolean)
	 * @see                Files#newInputStream(Path, OpenOption...)
	 */
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(Path path, params OpenOption[] options) {
		using (InputStream @in = Files.NewInputStream(path, options))
		{
			return ReadAuthorizedKeys(@in, true);
		}
	}

	/*
	 * Reads read the contents of an {@code authorized_keys} file
	 *
	 * @param  in          The {@link InputStream} to use to read the contents of an {@code authorized_keys} file
	 * @param  okToClose   {@code true} if method may close the input regardless success or failure
	 * @return             A {@link List} of all the {@link AuthorizedKeyEntry}-ies found there
	 * @throws IOException If failed to read or parse the entries
	 * @see                #readAuthorizedKeys(Reader, boolean)
	 */
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(InputStream @in, bool okToClose) {
		using (Reader rdr = new InputStreamReader(NoCloseInputStream.ResolveInputStream(@in, okToClose), StandardCharsets.UTF_8))
		{
			return ReadAuthorizedKeys(rdr, true);
		}
	}

	/*
	 * Reads read the contents of an {@code authorized_keys} file
	 *
	 * @param  rdr         The {@link Reader} to use to read the contents of an {@code authorized_keys} file
	 * @param  okToClose   {@code true} if method may close the input regardless success or failure
	 * @return             A {@link List} of all the {@link AuthorizedKeyEntry}-ies found there
	 * @throws IOException If failed to read or parse the entries
	 * @see                #readAuthorizedKeys(BufferedReader)
	 */
	public static List<AuthorizedKeyEntry> ReadAuthorizedKeys(Reader rdr, bool okToClose) {
		using (BufferedReader buf = new BufferedReader(NoCloseReader.ResolveReader(rdr, okToClose)))
		{
			return ReadAuthorizedKeys(buf);
		}
	}

	/*
	 * @param  rdr         The {@link BufferedReader} to use to read the contents of an {@code authorized_keys} file
	 * @return             A {@link List} of all the {@link AuthorizedKeyEntry}-ies found there
	 * @throws IOException If failed to read or parse the entries
	 * @see                #parseAuthorizedKeyEntry(String)
	 */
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

	/*
	 * @param  value                    Original line from an {@code authorized_keys} file
	 * @return                          {@link AuthorizedKeyEntry} or {@code null} if the line is {@code null}/empty or
	 *                                  a comment line
	 * @throws IllegalArgumentException If failed to parse/decode the line
	 * @see                             #parseAuthorizedKeyEntry(String, PublicKeyEntryDataResolver)
	 */
	public static AuthorizedKeyEntry ParseAuthorizedKeyEntry(string value) {
		return ParseAuthorizedKeyEntry(value, null);
	}

	/*
	 * @param  value                    Original line from an {@code authorized_keys} file
	 * @param  resolver                 The {@link PublicKeyEntryDataResolver} to use - if {@code null} one will be
	 *                                  automatically resolved from the key type
	 * @return                          {@link AuthorizedKeyEntry} or {@code null} if the line is {@code null}/empty or
	 *                                  a comment line
	 * @throws IllegalArgumentException If failed to parse/decode the line
	 */
	public static AuthorizedKeyEntry ParseAuthorizedKeyEntry(string value, PublicKeyEntryDataResolver resolver) {
		string line = GenericUtils.ReplaceWhitespaceAndTrim(value);
		if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == PublicKeyEntry.COMMENT_CHAR)) {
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
				entry.SetLoginOptions(ParseLoginOptions(options));
			}
		}
		if (entry == null) {
			string encData = (endPos < (line.Length - 1)) ? line.SubstringTo(0, endPos).TrimAscii() : line;
			string comment = (endPos < (line.Length - 1)) ? line.Substring(endPos + 1).TrimAscii() : null;
			entry = PublicKeyEntry.ParsePublicKeyEntry<AuthorizedKeyEntry>(new AuthorizedKeyEntry(), encData, resolver);
			entry.SetComment(comment);
		}
		return entry;
	}

	/*
	 * Parses a single line from an {@code authorized_keys} file that is <U>known</U> to contain login options and
	 * separates it to the options and the rest of the line.
	 *
	 * @param  entryLine The line to be parsed
	 * @return           A {@link SimpleImmutableEntry} representing the parsed data where key=login options part and
	 *                   value=rest of the data - {@code null} if no data in line or line starts with comment character
	 * @see              <A HREF="http://man.openbsd.org/sshd.8#AUTHORIZED_KEYS_FILE_FORMAT">sshd(8) -
	 *                   AUTHORIZED_KEYS_FILE_FORMAT</A>
	 */
	public static AbstractMap.SimpleImmutableEntry<string, string> ResolveEntryComponents(string entryLine) {
		string line = GenericUtils.ReplaceWhitespaceAndTrim(entryLine);
		if (GenericUtils.IsEmpty(Strings.Chars(line)) || (line[0] == PublicKeyEntry.COMMENT_CHAR)) {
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

	/*
	 * <P>
	 * Parses login options line according to
	 * <A HREF="http://man.openbsd.org/sshd.8#AUTHORIZED_KEYS_FILE_FORMAT">sshd(8) - AUTHORIZED_KEYS_FILE_FORMAT</A>
	 * guidelines. <B>Note:</B>
	 * </P>
	 *
	 * <UL>
	 * <P>
	 * <LI>Options that have a value are automatically stripped of any surrounding double quotes./</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>Options that have no value are marked as {@code true/false} - according to the
	 * {@link #BOOLEAN_OPTION_NEGATION_INDICATOR}.</LI>
	 * </P>
	 *
	 * <P>
	 * <LI>Options that appear multiple times are simply concatenated using comma as separator.</LI>
	 * </P>
	 * </UL>
	 *
	 * @param  options The options line to parse - ignored if {@code null}/empty/blank
	 * @return         A {@link NavigableMap} where key=case <U>insensitive</U> option name and value=the parsed value.
	 * @see            #addLoginOption(Map, String) addLoginOption
	 */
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

	/*
	 * Parses and adds a new option to the options map. If a valued option is re-specified then its value(s) are
	 * concatenated using comma as separator.
	 *
	 * @param  optsMap               Options map to add to
	 * @param  option                The option data to parse - ignored if {@code null}/empty/blank
	 * @return                       The updated entry - {@code null} if no option updated in the map
	 * @throws IllegalStateException If a boolean option is re-specified
	 */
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
			value = Strings.Chars(Boolean.ToString(name[0] != BOOLEAN_OPTION_NEGATION_INDICATOR));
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
