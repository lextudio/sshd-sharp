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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class HostPatternsHolder {
	/*
	 * Used in a host pattern to denote zero or more consecutive characters
	 */
	public const char WILDCARD_PATTERN = '*';

	public static readonly string ALL_HOSTS_PATTERN = Strings.ValueOf(WILDCARD_PATTERN);

	/*
	 * Used in a host pattern to denote any <U>one</U> character
	 */
	public const char SINGLE_CHAR_PATTERN = '?';

	/*
	 * Used to negate a host pattern
	 */
	public const char NEGATION_CHAR_PATTERN = '!';

	/*
	 * The available pattern characters
	 */
	public static readonly string PATTERN_CHARS = Strings.New(new char[] { WILDCARD_PATTERN, SINGLE_CHAR_PATTERN, NEGATION_CHAR_PATTERN });

	/* Port value separator if non-standard port pattern used */
	public const char PORT_VALUE_DELIMITER = ':';

	/* Non-standard port specification host pattern enclosure start delimiter */
	public const char NON_STANDARD_PORT_PATTERN_ENCLOSURE_START_DELIM = '[';

	/* Non-standard port specification host pattern enclosure end delimiter */
	public const char NON_STANDARD_PORT_PATTERN_ENCLOSURE_END_DELIM = ']';

	private Collection<HostPatternValue> patterns = new LinkedList<HostPatternValue>();

	protected internal HostPatternsHolder() {
	}

	public virtual Collection<HostPatternValue> GetPatterns() {
		return patterns;
	}

	public virtual void SetPatterns(Collection<HostPatternValue> patterns) {
		this.patterns = patterns;
	}

	/*
	 * Checks if a given host name / address matches the entry's host pattern(s)
	 *
	 * @param  host The host name / address - ignored if {@code null}/empty
	 * @param  port The connection port
	 * @return      {@code true} if the name / address matches the pattern(s)
	 * @see         #isHostMatch(String, Pattern)
	 */
	public virtual bool IsHostMatch(string host, int port) {
		return IsHostMatch(host, port, GetPatterns());
	}

	/*
	 * @param  pattern The pattern to check - ignored if {@code null}/empty
	 * @return         {@code true} if the pattern is not empty and contains no wildcard characters
	 * @see            #WILDCARD_PATTERN
	 * @see            #SINGLE_CHAR_PATTERN
	 * @see            #SINGLE_CHAR_PATTERN
	 */
	public static bool IsSpecificHostPattern(string pattern) {
		if (GenericUtils.IsEmpty(Strings.Chars(pattern))) {
			return false;
		}
		for (int index = 0; index < PATTERN_CHARS.Length; index++) {
			char ch = PATTERN_CHARS[index];
			if (pattern.IndexOfOrdinal(ch) >= 0) {
				return false;
			}
		}
		return true;
	}

	public static bool IsHostMatch(string host, int port, Collection<HostPatternValue> patterns) {
		if (GenericUtils.IsEmpty(patterns)) {
			return false;
		}
		bool matchFound = false;
		foreach (HostPatternValue pv in patterns) {
			bool negated = pv.IsNegated();
			/*
			 * If already found a match we are interested only in negations
			 */
			if (matchFound && (!negated)) {
				continue;
			}
			if (!IsHostMatch(host, pv.GetPattern())) {
				continue;
			}
			if (!IsPortMatch(port, pv.GetPort())) {
				continue;
			}
			/*
			 * According to https://www.freebsd.org/cgi/man.cgi?query=ssh_config&sektion=5:
			 *
			 * If a negated entry is matched, then the Host entry is ignored, regardless of whether any other patterns
			 * on the line match.
			 */
			if (negated) {
				return false;
			}
			matchFound = true;
		}
		return matchFound;
	}

	/*
	 * @param  port1 1st port value - if non-positive then assumed to be {@link SshConstants#DEFAULT_PORT DEFAULT_PORT}
	 * @param  port2 2nd port value - if non-positive then assumed to be {@link SshConstants#DEFAULT_PORT DEFAULT_PORT}
	 * @return       {@code true} if ports are effectively equal
	 */
	public static bool IsPortMatch(int port1, int port2) {
		return SshConstants.TO_EFFECTIVE_PORT.ApplyAsInt(port1) == SshConstants.TO_EFFECTIVE_PORT.ApplyAsInt(port2);
	}

	/*
	 * Checks if a given host name / address matches a host pattern
	 *
	 * @param  host    The host name / address - ignored if {@code null}/empty
	 * @param  pattern The host {@link Pattern} - ignored if {@code null}
	 * @return         {@code true} if the name / address matches the pattern
	 */
	public static bool IsHostMatch(string host, Pattern pattern) {
		if (GenericUtils.IsEmpty(Strings.Chars(host)) || (pattern == null)) {
			return false;
		}
		Matcher m = pattern.Matcher(Strings.Chars(host));
		return m.Matches();
	}

	public static List<HostPatternValue> ParsePatterns(params string[] patterns) {
		return ParsePatterns(GenericUtils.IsEmpty<string>(patterns) ? Collections.EmptyList<string>() : Arrays.AsList<string>(patterns));
	}

	public static List<HostPatternValue> ParsePatterns(Collection<string> patterns) {
		if (GenericUtils.IsEmpty(patterns)) {
			return Collections.EmptyList<HostPatternValue>();
		}
		List<HostPatternValue> result = new ArrayList<HostPatternValue>(patterns.Size());
		foreach (string p in patterns) {
			result.Add(ValidateUtils.CheckNotNull<HostPatternValue>(ToPattern(Strings.Chars(p)), "No pattern for %s", p));
		}
		return result;
	}

	/*
	 * Converts a host pattern string to a regular expression matcher. <B>Note:</B> pattern matching is <U>case
	 * insensitive</U>
	 *
	 * @param  patternString The original pattern string - ignored if {@code null}/empty
	 * @return               The regular expression matcher {@link Pattern} and the indication whether it is a negating
	 *                       pattern or not - {@code null} if no original string
	 * @see                  #NON_STANDARD_PORT_PATTERN_ENCLOSURE_START_DELIM
	 * @see                  #NON_STANDARD_PORT_PATTERN_ENCLOSURE_END_DELIM
	 * @see                  #WILDCARD_PATTERN
	 * @see                  #SINGLE_CHAR_PATTERN
	 * @see                  #NEGATION_CHAR_PATTERN
	 */
	public static HostPatternValue ToPattern(CharSequence patternString) {
		string pattern = GenericUtils.ReplaceWhitespaceAndTrim(Objects.ToString(patternString, null));
		if (GenericUtils.IsEmpty(Strings.Chars(pattern))) {
			return null;
		}
		int patternLen = pattern.Length;
		int port = 0;
		// Check if non-standard port value used
		StringBuilder sb = new StringBuilder(patternLen);
		if (pattern[0] == NON_STANDARD_PORT_PATTERN_ENCLOSURE_START_DELIM) {
			int pos = GenericUtils.LastIndexOf(Strings.Chars(pattern), PORT_VALUE_DELIMITER);
			ValidateUtils.CheckTrue(pos > 0, "Missing non-standard port value delimiter in %s", pattern);
			ValidateUtils.CheckTrue(pos < (patternLen - 1), "Missing non-standard port value number in %s", pattern);
			ValidateUtils.CheckTrue(pattern[pos - 1] == NON_STANDARD_PORT_PATTERN_ENCLOSURE_END_DELIM, "Invalid non-standard port value host pattern enclosure delimiters in %s", pattern);
			string csPort = pattern.SubstringTo(pos + 1, patternLen);
			port = Integer.ParseInt(csPort);
			ValidateUtils.CheckTrue((port > 0) && (port <= 0xFFFF), "Invalid non-start port value (%d) in %s", port, pattern);
			pattern = pattern.SubstringTo(1, pos - 1);
			patternLen = pattern.Length;
		}
		bool negated = false;
		for (int curPos = 0; curPos < patternLen; curPos++) {
			char ch = pattern[curPos];
			ValidateUtils.CheckTrue(IsValidPatternChar(ch), "Invalid host pattern char in %s", pattern);
			switch (ch) {
			case '.':
				// need to escape it
				sb.Append('\\').Append(ch);
				break;
			case SINGLE_CHAR_PATTERN:
				sb.Append('.');
				break;
			case WILDCARD_PATTERN:
				sb.Append(".*");
				break;
			case NEGATION_CHAR_PATTERN:
				ValidateUtils.CheckTrue(!negated, "Double negation in %s", pattern);
				ValidateUtils.CheckTrue(curPos == 0, "Negation must be 1st char: %s", pattern);
				negated = true;
				break;
			default:
				sb.Append(ch);
				break;
			}
		}
		return new HostPatternValue(Pattern.Compile(sb.ToString(), Pattern.CASE_INSENSITIVE), port, negated);
	}

	/*
	 * Checks if the given character is valid for a host pattern. Valid characters are:
	 * <UL>
	 * <LI>A-Z</LI>
	 * <LI>a-z</LI>
	 * <LI>0-9</LI>
	 * <LI>Underscore (_)</LI>
	 * <LI>Hyphen (-)</LI>
	 * <LI>Dot (.)</LI>
	 * <LI>Colon (:)</LI>
	 * <LI>Percent (%) for scoped ipv6</LI>
	 * <LI>The {@link #WILDCARD_PATTERN}</LI>
	 * <LI>The {@link #SINGLE_CHAR_PATTERN}</LI>
	 * </UL>
	 *
	 * @param  ch The character to validate
	 * @return    {@code true} if valid pattern character
	 */
	public static bool IsValidPatternChar(char ch) {
		if ((ch <= ' ') || (ch >= 0x7E)) {
			return false;
		}
		if ((ch >= 'a') && (ch <= 'z')) {
			return true;
		}
		if ((ch >= 'A') && (ch <= 'Z')) {
			return true;
		}
		if ((ch >= '0') && (ch <= '9')) {
			return true;
		}
		if ("-_.:%".IndexOfOrdinal(ch) >= 0) {
			return true;
		}
		return PATTERN_CHARS.IndexOfOrdinal(ch) >= 0;
	}
}
