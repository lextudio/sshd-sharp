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

public abstract class HostPatternsHolder {
	/// <summary>Used in a host pattern to denote zero or more consecutive characters</summary>
	[Sharpen.JavaName("WILDCARD_PATTERN")] public const char WildcardPattern = '*';

	[Sharpen.JavaName("ALL_HOSTS_PATTERN")] public static readonly string AllHostsPattern = Strings.ValueOf(WildcardPattern);

	/// <summary>Used in a host pattern to denote any one character</summary>
	[Sharpen.JavaName("SINGLE_CHAR_PATTERN")] public const char SingleCharPattern = '?';

	/// <summary>Used to negate a host pattern</summary>
	[Sharpen.JavaName("NEGATION_CHAR_PATTERN")] public const char NegationCharPattern = '!';

	/// <summary>The available pattern characters</summary>
	[Sharpen.JavaName("PATTERN_CHARS")] public static readonly string PatternChars = Strings.New(new char[] { WildcardPattern, SingleCharPattern, NegationCharPattern });

	/// <summary>Port value separator if non-standard port pattern used</summary>
	[Sharpen.JavaName("PORT_VALUE_DELIMITER")] public const char PortValueDelimiter = ':';

	/// <summary>Non-standard port specification host pattern enclosure start delimiter</summary>
	[Sharpen.JavaName("NON_STANDARD_PORT_PATTERN_ENCLOSURE_START_DELIM")] public const char NonStandardPortPatternEnclosureStartDelim = '[';

	/// <summary>Non-standard port specification host pattern enclosure end delimiter</summary>
	[Sharpen.JavaName("NON_STANDARD_PORT_PATTERN_ENCLOSURE_END_DELIM")] public const char NonStandardPortPatternEnclosureEndDelim = ']';

	private Collection<HostPatternValue> patterns = new LinkedList<HostPatternValue>();

	protected internal HostPatternsHolder() {
	}

	public virtual Collection<HostPatternValue> Patterns {
		get {
			return patterns;
		}
		set {
			this.patterns = value;
		}
	}

	/// <summary>Checks if a given host name / address matches the entry's host pattern(s)</summary>
	/// <param name="host">The host name / address - ignored if <c>null</c>/empty</param>
	/// <param name="port">The connection port</param>
	/// <returns><c>true</c> if the name / address matches the pattern(s)</returns>
	/// <seealso cref="HostPatternsHolder.IsHostMatch"/>
	public virtual bool IsHostMatch(string host, int port) {
		return IsHostMatch(host, port, Patterns);
	}

	/// <param name="pattern">The pattern to check - ignored if <c>null</c>/empty</param>
	/// <returns><c>true</c> if the pattern is not empty and contains no wildcard characters</returns>
	/// <seealso cref="HostPatternsHolder.WildcardPattern"/>
	/// <seealso cref="HostPatternsHolder.SingleCharPattern"/>
	/// <seealso cref="HostPatternsHolder.SingleCharPattern"/>
	public static bool IsSpecificHostPattern(string pattern) {
		if (GenericUtils.IsEmpty(Strings.Chars(pattern))) {
			return false;
		}
		for (int index = 0; index < PatternChars.Length; index++) {
			char ch = PatternChars[index];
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
			bool negated = pv.IsNegated;
			/*
			 * If already found a match we are interested only in negations
			 */
			if (matchFound && (!negated)) {
				continue;
			}
			if (!IsHostMatch(host, pv.Pattern)) {
				continue;
			}
			if (!IsPortMatch(port, pv.Port)) {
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

	/// <param name="port1">
	/// 1st port value - if non-positive then assumed to be <see cref="SshConstants.DefaultPort">DEFAULT_PORT</see>
	/// </param>
	/// <param name="port2">
	/// 2nd port value - if non-positive then assumed to be <see cref="SshConstants.DefaultPort">DEFAULT_PORT</see>
	/// </param>
	/// <returns><c>true</c> if ports are effectively equal</returns>
	public static bool IsPortMatch(int port1, int port2) {
		return SshConstants.ToEffectivePort.ApplyAsInt(port1) == SshConstants.ToEffectivePort.ApplyAsInt(port2);
	}

	/// <summary>Checks if a given host name / address matches a host pattern</summary>
	/// <param name="host">The host name / address - ignored if <c>null</c>/empty</param>
	/// <param name="pattern">The host <c>Pattern</c> - ignored if <c>null</c></param>
	/// <returns><c>true</c> if the name / address matches the pattern</returns>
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

	/// <summary>
	/// Converts a host pattern string to a regular expression matcher. Note: pattern matching is case
	/// insensitive
	/// </summary>
	/// <param name="patternString">The original pattern string - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The regular expression matcher <c>Pattern</c> and the indication whether it is a negating
	///                       pattern or not - <c>null</c> if no original string
	/// </returns>
	/// <seealso cref="HostPatternsHolder.NonStandardPortPatternEnclosureStartDelim"/>
	/// <seealso cref="HostPatternsHolder.NonStandardPortPatternEnclosureEndDelim"/>
	/// <seealso cref="HostPatternsHolder.WildcardPattern"/>
	/// <seealso cref="HostPatternsHolder.SingleCharPattern"/>
	/// <seealso cref="HostPatternsHolder.NegationCharPattern"/>
	public static HostPatternValue ToPattern(CharSequence patternString) {
		string pattern = GenericUtils.ReplaceWhitespaceAndTrim(Objects.ToString(patternString, null));
		if (GenericUtils.IsEmpty(Strings.Chars(pattern))) {
			return null;
		}
		int patternLen = pattern.Length;
		int port = 0;
		// Check if non-standard port value used
		StringBuilder sb = new StringBuilder(patternLen);
		if (pattern[0] == NonStandardPortPatternEnclosureStartDelim) {
			int pos = GenericUtils.LastIndexOf(Strings.Chars(pattern), PortValueDelimiter);
			ValidateUtils.CheckTrue(pos > 0, "Missing non-standard port value delimiter in %s", pattern);
			ValidateUtils.CheckTrue(pos < (patternLen - 1), "Missing non-standard port value number in %s", pattern);
			ValidateUtils.CheckTrue(pattern[pos - 1] == NonStandardPortPatternEnclosureEndDelim, "Invalid non-standard port value host pattern enclosure delimiters in %s", pattern);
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
			case SingleCharPattern:
				sb.Append('.');
				break;
			case WildcardPattern:
				sb.Append(".*");
				break;
			case NegationCharPattern:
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

	/// <summary>Checks if the given character is valid for a host pattern. Valid characters are:</summary>
	/// <param name="ch">The character to validate</param>
	/// <returns><c>true</c> if valid pattern character</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>A-Z</description></item>
	/// <item><description>a-z</description></item>
	/// <item><description>0-9</description></item>
	/// <item><description>Underscore (_)</description></item>
	/// <item><description>Hyphen (-)</description></item>
	/// <item><description>Dot (.)</description></item>
	/// <item><description>Colon (:)</description></item>
	/// <item><description>Percent (%) for scoped ipv6</description></item>
	/// <item><description>The <see cref="HostPatternsHolder.WildcardPattern"/></description></item>
	/// <item><description>The <see cref="HostPatternsHolder.SingleCharPattern"/></description></item>
	/// </list>
	/// </remarks>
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
		return PatternChars.IndexOfOrdinal(ch) >= 0;
	}
}
