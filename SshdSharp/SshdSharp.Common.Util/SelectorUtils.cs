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
namespace SshdSharp.Common.Util;

using Sharpen;

/// <summary>
/// This is a utility class used by selectors and DirectoryScanner. The functionality more properly belongs just to
/// selectors, but unfortunately DirectoryScanner exposed these as protected methods. Thus we have to support any
/// subclasses of DirectoryScanner that may access these methods.
/// </summary>
/// <remarks>This is a Singleton.</remarks>
public sealed class SelectorUtils {
	[Sharpen.JavaName("PATTERN_HANDLER_PREFIX")] public const string PatternHandlerPrefix = "[";

	[Sharpen.JavaName("PATTERN_HANDLER_SUFFIX")] public const string PatternHandlerSuffix = "]";

	[Sharpen.JavaName("REGEX_HANDLER_PREFIX")] public const string RegexHandlerPrefix = "%regex[";

	[Sharpen.JavaName("ANT_HANDLER_PREFIX")] public const string AntHandlerPrefix = "%ant[";

	/// <summary>Private Constructor</summary>
	private SelectorUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <summary>Tests whether or not a given path matches the start of a given pattern up to the first "**".</summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The path to match, as a String. Must not be <c>null</c>.</param>
	/// <returns>whether or not a given path matches the start of a given pattern up to the first "**".</returns>
	/// <remarks>
	/// This is not a general purpose test and should only be used if you can live with false positives. For example,
	/// <c>pattern=**\a</c> and <c>str=b</c> will yield <c>true</c>.
	/// </remarks>
	public static bool MatchPatternStart(string pattern, string str) {
		return MatchPatternStart(pattern, str, true);
	}

	/// <summary>Tests whether or not a given path matches the start of a given pattern up to the first "**".</summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The path to match, as a String. Must not be <c>null</c>.</param>
	/// <param name="isCaseSensitive">Whether or not matching should be performed case sensitively.</param>
	/// <returns>
	/// whether or not a given path matches the start of a given pattern up to the first
	///                         &quot;**&quot;.
	/// </returns>
	/// <remarks>
	/// This is not a general purpose test and should only be used if you can live with false positives. For example,
	/// <c>pattern=**\a</c> and <c>str=b</c> will yield <c>true</c>.
	/// </remarks>
	public static bool MatchPatternStart(string pattern, string str, bool isCaseSensitive) {
		return MatchPath(pattern, str, File.separator, isCaseSensitive);
	}

	public static bool MatchPatternStart(string pattern, string str, string separator, bool isCaseSensitive) {
		if ((pattern.Length > (RegexHandlerPrefix.Length + PatternHandlerSuffix.Length + 1)) && pattern.StartsWithOrdinal(RegexHandlerPrefix) && pattern.EndsWithOrdinal(PatternHandlerSuffix)) {
			// FIXME: ICK! But we can't do partial matches for regex, so we have to reserve judgement until we have
			// a file to deal with, or we can definitely say this is an exclusion...
			return true;
		}
		else {
			if ((pattern.Length > (AntHandlerPrefix.Length + PatternHandlerSuffix.Length + 1)) && pattern.StartsWithOrdinal(AntHandlerPrefix) && pattern.EndsWithOrdinal(PatternHandlerSuffix)) {
				pattern = pattern.SubstringTo(AntHandlerPrefix.Length, pattern.Length - PatternHandlerSuffix.Length);
			}
			if (MatchAntPathPatternStart(pattern, str, separator, isCaseSensitive)) {
				return true;
			}
			return MatchAntPathPatternStart(pattern, str.Replace('\\', '/'), "/", isCaseSensitive);
		}
	}

	public static bool MatchAntPathPatternStart(string pattern, string str, string separator, bool isCaseSensitive) {
		// When str starts with a File.separator, pattern has to start with a
		// File.separator.
		// When pattern starts with a File.separator, str has to start with a
		// File.separator.
		if (str.StartsWithOrdinal(separator) != pattern.StartsWithOrdinal(separator)) {
			return false;
		}
		List<string> patDirs = TokenizePath(pattern, separator);
		List<string> strDirs = TokenizePath(str, separator);
		int patIdxStart = 0;
		int patIdxEnd = patDirs.Size() - 1;
		int strIdxStart = 0;
		int strIdxEnd = strDirs.Size() - 1;
		// up to first '**'
		while (patIdxStart <= patIdxEnd && strIdxStart <= strIdxEnd) {
			string patDir = patDirs.Get(patIdxStart);
			if (patDir.Equals("**")) {
				break;
			}
			if (!Match(patDir, strDirs.Get(strIdxStart), isCaseSensitive)) {
				return false;
			}
			patIdxStart++;
			strIdxStart++;
		}
		// CHECKSTYLE:OFF
		if (strIdxStart > strIdxEnd) {
			// String is exhausted
			return true;
		}
		else {
			return patIdxStart <= patIdxEnd;
		}
		// CHECKSTYLE:ON
	}

	/// <summary>Tests whether or not a given path matches a given pattern.</summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The path to match, as a String. Must not be <c>null</c>.</param>
	/// <returns><c>true</c> if the pattern matches against the string, or <c>false</c> otherwise.</returns>
	public static bool MatchPath(string pattern, string str) {
		return MatchPath(pattern, str, true);
	}

	/// <summary>Tests whether or not a given path matches a given pattern.</summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The path to match, as a String. Must not be <c>null</c>.</param>
	/// <param name="isCaseSensitive">Whether or not matching should be performed case sensitively.</param>
	/// <returns>
	/// <c>true</c> if the pattern matches against the string, or <c>false</c>
	///                         otherwise.
	/// </returns>
	public static bool MatchPath(string pattern, string str, bool isCaseSensitive) {
		return MatchPath(pattern, str, File.separator, isCaseSensitive);
	}

	public static bool MatchPath(string pattern, string str, string separator, bool isCaseSensitive) {
		if ((pattern.Length > (RegexHandlerPrefix.Length + PatternHandlerSuffix.Length + 1)) && pattern.StartsWithOrdinal(RegexHandlerPrefix) && pattern.EndsWithOrdinal(PatternHandlerSuffix)) {
			pattern = pattern.SubstringTo(RegexHandlerPrefix.Length, pattern.Length - PatternHandlerSuffix.Length);
			return str.Matches(pattern);
		}
		else {
			if ((pattern.Length > (AntHandlerPrefix.Length + PatternHandlerSuffix.Length + 1)) && pattern.StartsWithOrdinal(AntHandlerPrefix) && pattern.EndsWithOrdinal(PatternHandlerSuffix)) {
				pattern = pattern.SubstringTo(AntHandlerPrefix.Length, pattern.Length - PatternHandlerSuffix.Length);
			}
			return MatchAntPathPattern(pattern, str, separator, isCaseSensitive);
		}
	}

	public static bool MatchAntPathPattern(string pattern, string str, bool isCaseSensitive) {
		return MatchAntPathPattern(pattern, str, File.separator, isCaseSensitive);
	}

	public static bool MatchAntPathPattern(string pattern, string str, string separator, bool isCaseSensitive) {
		// When str starts with a file separator, pattern has to start with a
		// file separator.
		// When pattern starts with a file separator, str has to start with a
		// file separator.
		if (str.StartsWithOrdinal(separator) != pattern.StartsWithOrdinal(separator)) {
			return false;
		}
		List<string> patDirs = TokenizePath(pattern, separator);
		List<string> strDirs = TokenizePath(str, separator);
		int patIdxStart = 0;
		int patIdxEnd = patDirs.Size() - 1;
		int strIdxStart = 0;
		int strIdxEnd = strDirs.Size() - 1;
		// up to first '**'
		while (patIdxStart <= patIdxEnd && strIdxStart <= strIdxEnd) {
			string patDir = patDirs.Get(patIdxStart);
			if (patDir.Equals("**")) {
				break;
			}
			string subDir = strDirs.Get(strIdxStart);
			if (!Match(patDir, subDir, isCaseSensitive)) {
				return false;
			}
			patIdxStart++;
			strIdxStart++;
		}
		if (strIdxStart > strIdxEnd) {
			// String is exhausted
			for (int i = patIdxStart; i <= patIdxEnd; i++) {
				string subPat = patDirs.Get(i);
				if (!subPat.Equals("**")) {
					return false;
				}
			}
			return true;
		}
		else {
			if (patIdxStart > patIdxEnd) {
				// String not exhausted, but pattern is. Failure.
				return false;
			}
		}
		// up to last '**'
		while (patIdxStart <= patIdxEnd && strIdxStart <= strIdxEnd) {
			string patDir = patDirs.Get(patIdxEnd);
			if (patDir.Equals("**")) {
				break;
			}
			string subDir = strDirs.Get(strIdxEnd);
			if (!Match(patDir, subDir, isCaseSensitive)) {
				return false;
			}
			patIdxEnd--;
			strIdxEnd--;
		}
		if (strIdxStart > strIdxEnd) {
			// String is exhausted
			for (int i = patIdxStart; i <= patIdxEnd; i++) {
				string subPat = patDirs.Get(i);
				if (!subPat.Equals("**")) {
					return false;
				}
			}
			return true;
		}
		while (patIdxStart != patIdxEnd && strIdxStart <= strIdxEnd) {
			int patIdxTmp = -1;
			for (int i = patIdxStart + 1; i <= patIdxEnd; i++) {
				string subPat = patDirs.Get(i);
				if (subPat.Equals("**")) {
					patIdxTmp = i;
					break;
				}
			}
			if (patIdxTmp == patIdxStart + 1) {
				// '**/**' situation, so skip one
				patIdxStart++;
				continue;
			}
			// Find the pattern between padIdxStart & padIdxTmp in str between
			// strIdxStart & strIdxEnd
			int patLength = patIdxTmp - patIdxStart - 1;
			int strLength = strIdxEnd - strIdxStart + 1;
			int foundIdx = -1;
			for (int i = 0; i <= strLength - patLength; i++) {
				for (int j = 0; j < patLength; j++) {
					string subPat = patDirs.Get(patIdxStart + j + 1);
					string subStr = strDirs.Get(strIdxStart + i + j);
					if (!Match(subPat, subStr, isCaseSensitive)) {
						goto strLoop_continue;
					}
				}
				foundIdx = strIdxStart + i;
				break;
				strLoop_continue: ;
			}
			if (foundIdx == -1) {
				return false;
			}
			patIdxStart = patIdxTmp;
			strIdxStart = foundIdx + patLength;
		}
		for (int i = patIdxStart; i <= patIdxEnd; i++) {
			string subPat = patDirs.Get(i);
			if (!subPat.Equals("**")) {
				return false;
			}
		}
		return true;
	}

	/// <summary>
	/// Tests whether or not a string matches against a pattern. The pattern may contain two special characters:
	/// '*' means zero or more characters
	/// '?' means one and only one character
	/// </summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The string which must be matched against the pattern. Must not be <c>null</c>.</param>
	/// <returns><c>true</c> if the string matches against the pattern, or <c>false</c> otherwise.</returns>
	public static bool Match(string pattern, string str) {
		return Match(pattern, str, true);
	}

	/// <summary>
	/// Tests whether or not a string matches against a pattern. The pattern may contain two special characters:
	/// '*' means zero or more characters
	/// '?' means one and only one character
	/// </summary>
	/// <param name="pattern">The pattern to match against. Must not be <c>null</c>.</param>
	/// <param name="str">The string which must be matched against the pattern. Must not be <c>null</c>.</param>
	/// <param name="isCaseSensitive">Whether or not matching should be performed case sensitively.</param>
	/// <returns>
	/// <c>true</c> if the string matches against the pattern, or <c>false</c>
	///                         otherwise.
	/// </returns>
	public static bool Match(string pattern, string str, bool isCaseSensitive) {
		char[] patArr = pattern.ToCharArray();
		char[] strArr = str.ToCharArray();
		int patIdxStart = 0;
		int patIdxEnd = patArr.Length - 1;
		int strIdxStart = 0;
		int strIdxEnd = strArr.Length - 1;
		char ch;
		bool containsStar = false;
		foreach (char aPatArr in patArr) {
			if (aPatArr == '*') {
				containsStar = true;
				break;
			}
		}
		if (!containsStar) {
			// No '*'s, so we make a shortcut
			if (patIdxEnd != strIdxEnd) {
				return false;
				// Pattern and string do not have the same size
			}
			for (int i = 0; i <= patIdxEnd; i++) {
				ch = patArr[i];
				if ((ch != '?') && (!Equals(ch, strArr[i], isCaseSensitive))) {
					return false;
					// Character mismatch
				}
			}
			return true;
			// String matches against pattern
		}
		if (patIdxEnd == 0) {
			return true;
			// Pattern contains only '*', which matches anything
		}
		// Process characters before first star
		// CHECKSTYLE:OFF
		while (((ch = patArr[patIdxStart]) != '*') && (strIdxStart <= strIdxEnd)) {
			if ((ch != '?') && (!Equals(ch, strArr[strIdxStart], isCaseSensitive))) {
				return false;
				// Character mismatch
			}
			patIdxStart++;
			strIdxStart++;
		}
		// CHECKSTYLE:ON
		if (strIdxStart > strIdxEnd) {
			// All characters in the string are used. Check if only '*'s are
			// left in the pattern. If so, we succeeded. Otherwise failure.
			for (int i = patIdxStart; i <= patIdxEnd; i++) {
				if (patArr[i] != '*') {
					return false;
				}
			}
			return true;
		}
		// Process characters after last star
		// CHECKSTYLE:OFF
		while (((ch = patArr[patIdxEnd]) != '*') && (strIdxStart <= strIdxEnd)) {
			if ((ch != '?') && (!Equals(ch, strArr[strIdxEnd], isCaseSensitive))) {
				return false;
				// Character mismatch
			}
			patIdxEnd--;
			strIdxEnd--;
		}
		// CHECKSTYLE:ON
		if (strIdxStart > strIdxEnd) {
			// All characters in the string are used. Check if only '*'s are
			// left in the pattern. If so, we succeeded. Otherwise failure.
			for (int i = patIdxStart; i <= patIdxEnd; i++) {
				if (patArr[i] != '*') {
					return false;
				}
			}
			return true;
		}
		// process pattern between stars. padIdxStart and patIdxEnd point always to a '*'.
		while ((patIdxStart != patIdxEnd) && (strIdxStart <= strIdxEnd)) {
			int patIdxTmp = -1;
			for (int i = patIdxStart + 1; i <= patIdxEnd; i++) {
				if (patArr[i] == '*') {
					patIdxTmp = i;
					break;
				}
			}
			if (patIdxTmp == patIdxStart + 1) {
				// Two stars next to each other, skip the first one.
				patIdxStart++;
				continue;
			}
			// Find the pattern between padIdxStart & padIdxTmp in str between
			// strIdxStart & strIdxEnd
			int patLength = patIdxTmp - patIdxStart - 1;
			int strLength = strIdxEnd - strIdxStart + 1;
			int foundIdx = -1;
			for (int i = 0; i <= strLength - patLength; i++) {
				for (int j = 0; j < patLength; j++) {
					ch = patArr[patIdxStart + j + 1];
					if (ch != '?' && !Equals(ch, strArr[strIdxStart + i + j], isCaseSensitive)) {
						goto strLoop_continue;
					}
				}
				foundIdx = strIdxStart + i;
				break;
				strLoop_continue: ;
			}
			if (foundIdx == -1) {
				return false;
			}
			patIdxStart = patIdxTmp;
			strIdxStart = foundIdx + patLength;
		}
		// All characters in the string are used. Check if only '*'s are left
		// in the pattern. If so, we succeeded. Otherwise failure.
		for (int i = patIdxStart; i <= patIdxEnd; i++) {
			if (patArr[i] != '*') {
				return false;
			}
		}
		return true;
	}

	/// <summary>Tests whether two characters are equal.</summary>
	/// <param name="c1">1st character</param>
	/// <param name="c2">2nd character</param>
	/// <param name="isCaseSensitive">Whether to compare case sensitive</param>
	/// <returns><c>true</c> if equal characters</returns>
	public static bool Equals(char c1, char c2, bool isCaseSensitive) {
		if (c1 == c2) {
			return true;
		}
		if (!isCaseSensitive) {
			// NOTE: Try both upper case and lower case as done by String.equalsIgnoreCase()
			if (Character.ToUpperCase(c1) == Character.ToUpperCase(c2) || Character.ToLowerCase(c1) == Character.ToLowerCase(c2)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>Breaks a path up into a Vector of path elements, tokenizing on <c>File.separator</c>.</summary>
	/// <param name="path">Path to tokenize. Must not be <c>null</c>.</param>
	/// <returns>a List of path elements from the tokenized path</returns>
	public static List<string> TokenizePath(string path) {
		return TokenizePath(path, File.separator);
	}

	public static List<string> TokenizePath(string path, string separator) {
		List<string> ret = new ArrayList<string>();
		StringTokenizer st = new StringTokenizer(path, separator);
		while (st.HasMoreTokens()) {
			ret.Add(st.NextToken());
		}
		return ret;
	}

	/// <summary>
	/// /** Converts a path to one matching the target file system by applying the &quot;slashification&quot; rules,
	/// converting it to a local path and then translating its separator to the target file system one (if different than
	/// local one)
	/// </summary>
	/// <param name="path">The input path</param>
	/// <param name="pathSeparator">The separator used to build the input path</param>
	/// <param name="fs">The target <c>FileSystem</c> - may not be <c>null</c></param>
	/// <returns>The transformed path</returns>
	/// <seealso cref="SelectorUtils.TranslateToLocalFileSystemPath"/>
	public static string TranslateToLocalFileSystemPath(string path, char pathSeparator, FileSystem fs) {
		return TranslateToLocalFileSystemPath(path, pathSeparator, Objects.RequireNonNull<FileSystem>(fs, "No target file system").GetSeparator());
	}

	/// <summary>
	/// Converts a path to one matching the target file system by applying the &quot;slashification&quot; rules,
	/// converting it to a local path and then translating its separator to the target file system one (if different than
	/// local one)
	/// </summary>
	/// <param name="path">The input path</param>
	/// <param name="pathSeparator">The separator used to build the input path</param>
	/// <param name="fsSeparator">The target file system separator</param>
	/// <returns>The transformed path</returns>
	/// <seealso cref="SelectorUtils.ApplySlashifyRules"/>
	/// <seealso cref="SelectorUtils.TranslateToLocalPath"/>
	/// <seealso cref="SelectorUtils.TranslateToFileSystemPath"/>
	public static string TranslateToLocalFileSystemPath(string path, char pathSeparator, string fsSeparator) {
		// In case double slashes and other patterns are used
		string slashified = ApplySlashifyRules(path, pathSeparator);
		// In case we are running on Windows
		string localPath = TranslateToLocalPath(slashified);
		return TranslateToFileSystemPath(localPath, File.separator, fsSeparator);
	}

	/// <summary>
	/// Applies the &quot;slashification&quot; rules as specified in
	/// Single Unix
	/// Specification version 3, section 3.266 and
	/// section 4.11 -
	/// Pathname resolution
	/// </summary>
	/// <param name="path">The original path - ignored if <c>null</c>/empty or does not contain any slashes</param>
	/// <param name="sepChar">The &quot;slash&quot; character</param>
	/// <returns>The effective path - may be same as input if no changes required</returns>
	public static string ApplySlashifyRules(string path, char sepChar) {
		if (GenericUtils.IsEmpty(Strings.Chars(path))) {
			return path;
		}
		int curPos = path.IndexOfOrdinal(sepChar);
		if (curPos < 0) {
			return path;
			// no slashes to handle
		}
		int lastPos = 0;
		StringBuilder sb = null;
		while (curPos < path.Length) {
			curPos++;
			// skip the 1st '/'
			/*
			 * As per Single Unix Specification version 3, section 3.266:
			 *
			 * Multiple successive slashes are considered to be the same as one slash
			 */
			int nextPos = curPos;
			while ((nextPos < path.Length) && (path[nextPos] == sepChar)) {
				nextPos++;
			}
			/*
			 * At this stage, nextPos is the first non-slash character after a possibly 'seqLen' sequence of consecutive
			 * slashes.
			 */
			int seqLen = nextPos - curPos;
			if (seqLen > 0) {
				if (sb == null) {
					sb = new StringBuilder(path.Length - seqLen);
				}
				if (lastPos < curPos) {
					string clrText = path.SubstringTo(lastPos, curPos);
					sb.Append(clrText);
				}
				lastPos = nextPos;
			}
			if (nextPos >= path.Length) {
				break;
				// no more data
			}
			curPos = path.IndexOfOrdinal(sepChar, nextPos);
			if (curPos < nextPos) {
				break;
				// no more slashes
			}
		}
		// check if any leftovers for the modified path
		if (sb != null) {
			if (lastPos < path.Length) {
				string clrText = path.Substring(lastPos);
				sb.Append(clrText);
			}
			path = sb.ToString();
		}
		/*
		 * At this point we know for sure that 'path' contains only SINGLE slashes. According to section 4.11 - Pathname
		 * resolution
		 *
		 * A pathname that contains at least one non-slash character and that ends with one or more trailing slashes
		 * shall be resolved as if a single dot character ( '.' ) were appended to the pathname.
		 */
		if ((path.Length > 1) && (path[path.Length - 1] == sepChar)) {
			return path + ".";
		}
		else {
			return path;
		}
	}

	/// <summary>
	/// Converts a possibly '/' separated path to a local path. Note: takes special care of Windows drive paths -
	/// e.g., <c>C:</c> by converting them to &quot;C:\&quot;
	/// </summary>
	/// <param name="path">The original path - ignored if <c>null</c>/empty</param>
	/// <returns>The local path</returns>
	public static string TranslateToLocalPath(string path) {
		if (GenericUtils.IsEmpty(Strings.Chars(path)) || (File.separatorChar == '/')) {
			return path;
		}
		// This code is reached if we are running on Windows
		string localPath = path.Replace('/', File.separatorChar);
		// check if '/c:' prefix
		if ((localPath[0] == File.separatorChar) && IsWindowsDriveSpecified(Strings.Chars(localPath), 1, localPath.Length - 1)) {
			localPath = localPath.Substring(1);
		}
		if (!IsWindowsDriveSpecified(Strings.Chars(localPath))) {
			return localPath;
			// assume a relative path
		}
		/*
		 * Here we know that we have at least a "C:" string - make sure it is followed by the local file separator.
		 * Note: if all we have is just the drive, we will create a "C:\" path since this is the preferred Windows way
		 * to refer to root drives in the file system
		 */
		if (localPath.Length == 2) {
			return localPath + File.separator;
			// all we have is "C:"
		}
		else if (localPath[2] != File.separatorChar) {
			// be nice and add the missing file separator - C:foo => C:\foo
			return localPath.SubstringTo(0, 2) + File.separator + localPath.Substring(2);
		}
		else {
			return localPath;
		}
	}

	public static bool IsWindowsDriveSpecified(CharSequence cs) {
		return IsWindowsDriveSpecified(cs, 0, GenericUtils.Length(cs));
	}

	public static bool IsWindowsDriveSpecified(CharSequence cs, int offset, int len) {
		if ((len < 2) || (cs.CharAt(offset + 1) != ':')) {
			return false;
		}
		char drive = cs.CharAt(offset);
		return ((drive >= 'a') && (drive <= 'z')) || ((drive >= 'A') && (drive <= 'Z'));
	}

	/// <summary>Converts a path containing a specific separator to one using the specified file-system one</summary>
	/// <param name="path">The input path - ignored if <c>null</c>/empty</param>
	/// <param name="pathSeparator">The separator used to build the input path - may not be <c>null</c>/empty</param>
	/// <param name="fs">The target <c>FileSystem</c> - may not be <c>null</c></param>
	/// <returns>
	/// The path where the separator used to build it is replaced by the file-system one (if
	///                       different)
	/// </returns>
	/// <seealso cref="SelectorUtils.TranslateToFileSystemPath"/>
	public static string TranslateToFileSystemPath(string path, string pathSeparator, FileSystem fs) {
		return TranslateToFileSystemPath(path, pathSeparator, Objects.RequireNonNull<FileSystem>(fs, "No target file system").GetSeparator());
	}

	/// <summary>Converts a path containing a specific separator to one using the specified file-system one</summary>
	/// <param name="path">The input path - ignored if <c>null</c>/empty</param>
	/// <param name="pathSeparator">The separator used to build the input path - may not be <c>null</c>/empty</param>
	/// <param name="fsSeparator">The target file system separator - may not be <c>null</c>/empty</param>
	/// <returns>
	/// The path where the separator used to build it is replaced by the file-system one
	///                                  (if different)
	/// </returns>
	/// <exception cref="System.ArgumentException">
	/// if path or file-system separator are <c>null</c>/empty or if the separators are
	///                                  different and the path contains the target file-system separator as it would
	///                                  create an ambiguity
	/// </exception>
	public static string TranslateToFileSystemPath(string path, string pathSeparator, string fsSeparator) {
		ValidateUtils.CheckNotNullAndNotEmpty(pathSeparator, "Missing path separator");
		ValidateUtils.CheckNotNullAndNotEmpty(fsSeparator, "Missing file-system separator");
		if (GenericUtils.IsEmpty(Strings.Chars(path)) || Objects.Equals(pathSeparator, fsSeparator)) {
			return path;
		}
		// make sure path does not contain the target separator
		if (path.Contains(fsSeparator)) {
			ValidateUtils.ThrowIllegalArgumentException("File system replacement may yield ambiguous result for %s with separator=%s", path, fsSeparator);
		}
		// check most likely case
		if ((pathSeparator.Length == 1) && (fsSeparator.Length == 1)) {
			return path.Replace(pathSeparator[0], fsSeparator[0]);
		}
		else {
			return path.Replace(pathSeparator, fsSeparator);
		}
	}

	/// <summary>
	/// Creates a single path by concatenating 2 parts and taking care not to create FS separator duplication in the
	/// process
	/// </summary>
	/// <param name="p1">prefix part - ignored if <c>null</c>/empty</param>
	/// <param name="p2">suffix part - ignored if <c>null</c>/empty</param>
	/// <param name="fsSeparator">The expected file-system separator</param>
	/// <returns>Concatenation result</returns>
	public static string ConcatPaths(string p1, string p2, char fsSeparator) {
		if (GenericUtils.IsEmpty(Strings.Chars(p1))) {
			return p2;
		}
		else if (GenericUtils.IsEmpty(Strings.Chars(p2))) {
			return p1;
		}
		else if (p1[p1.Length - 1] == fsSeparator) {
			if (p2[0] == fsSeparator) {
				return (p2.Length == 1) ? p1 : p1 + p2.Substring(1);
				// a/b/c/  + /d/e/f
			}
			else {
				return p1 + p2;
				// a/b/c/ + d/e/f
			}
		}
		else if (p2[0] == fsSeparator) {
			return (p2.Length == 1) ? p1 : p1 + p2;
			// /a/b/c + /d/e/f
		}
		else {
			return p1 + Character.ToString(fsSeparator) + p2;
			// /a/b/c + d/e/f
		}
	}

	/// <summary>
	/// "Flattens" a string by removing all whitespace (space, tab, line-feed, carriage return, and form-feed). This uses
	/// StringTokenizer and the default set of tokens as documented in the single argument constructor.
	/// </summary>
	/// <param name="input">a String to remove all whitespace.</param>
	/// <returns>a String that has had all whitespace removed.</returns>
	public static string RemoveWhitespace(string input) {
		StringBuilder result = new StringBuilder();
		if (input != null) {
			StringTokenizer st = new StringTokenizer(input);
			while (st.HasMoreTokens()) {
				result.Append(st.NextToken());
			}
		}
		return result.ToString();
	}
}
