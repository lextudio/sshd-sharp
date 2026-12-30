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
namespace SshdSharp.Common.Util.Io;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using SelectorUtils = SshdSharp.Common.Util.SelectorUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class PathScanningMatcher {
	/*
	 * Whether or not the file system should be treated as a case sensitive one.
	 */
	protected internal bool caseSensitive = OsUtils.IsUNIX();

	/*
	 * The file separator to use to parse paths - default=local O/S separator
	 */
	protected internal string separator = File.separator;

	/*
	 * The patterns for the files to be included.
	 */
	protected internal List<string> includePatterns;

	protected internal PathScanningMatcher() {
	}

	/*
	 * <p>
	 * Sets the list of include patterns to use. All '/' and '\' characters are replaced by
	 * <code>File.separatorChar</code>, so the separator used need not match <code>File.separatorChar</code>.
	 * </p>
	 *
	 * <p>
	 * When a pattern ends with a '/' or '\', "**" is appended.
	 * </p>
	 *
	 * @param includes A list of include patterns. May be {@code null}, indicating that all files should be included. If
	 *                 a non-{@code null} list is given, all elements must be non-{@code null}.
	 */
	public virtual void SetIncludes(params string[] includes) {
		SetIncludes(GenericUtils.IsEmpty<string>(includes) ? Collections.EmptyList<string>() : Arrays.AsList<string>(includes));
	}

	/*
	 * @return Un-modifiable list of the inclusion patterns
	 */
	public virtual List<string> GetIncludes() {
		return includePatterns;
	}

	public virtual void SetIncludes(Collection<string> includes) {
		this.includePatterns = GenericUtils.IsEmpty(includes) ? Collections.EmptyList<string>() : Collections.UnmodifiableList<string>(includes.Stream().Map<string>(new FunctionLambda<string, string>((a0_) => NormalizePattern(a0_))).Collect<ArrayList<string>, object>(Collectors.ToCollection<string, ArrayList<string>>(new SupplierLambda<ArrayList<string>>(() => new ArrayList<string>(includes.Size())))));
	}

	/*
	 * @return Whether or not the file system should be treated as a case sensitive one.
	 */
	public virtual bool IsCaseSensitive() {
		return caseSensitive;
	}

	public virtual void SetCaseSensitive(bool caseSensitive) {
		this.caseSensitive = caseSensitive;
	}

	/*
	 * @return The file separator to use to parse paths - default=local O/S separator
	 */
	public virtual string GetSeparator() {
		return separator;
	}

	public virtual void SetSeparator(string separator) {
		this.separator = ValidateUtils.CheckNotNullAndNotEmpty(separator, "No separator provided");
	}

	/*
	 * Tests whether or not a name matches against at least one include pattern.
	 *
	 * @param  name The name to match. Must not be {@code null}.
	 * @return      <code>true</code> when the name matches against at least one include pattern, or <code>false</code>
	 *              otherwise.
	 */
	protected internal virtual bool IsIncluded(string name) {
		Collection<string> includes = GetIncludes();
		if (GenericUtils.IsEmpty(includes)) {
			return false;
		}
		bool cs = IsCaseSensitive();
		string sep = GetSeparator();
		foreach (string include in includes) {
			if (SelectorUtils.MatchPath(include, name, sep, cs)) {
				return true;
			}
		}
		return false;
	}

	/*
	 * Tests whether or not a name matches the start of at least one include pattern.
	 *
	 * @param  name The name to match. Must not be {@code null}.
	 * @return      <code>true</code> when the name matches against the start of at least one include pattern, or
	 *              <code>false</code> otherwise.
	 */
	protected internal virtual bool CouldHoldIncluded(string name) {
		Collection<string> includes = GetIncludes();
		if (GenericUtils.IsEmpty(includes)) {
			return false;
		}
		bool cs = IsCaseSensitive();
		string sep = GetSeparator();
		foreach (string include in includes) {
			if (SelectorUtils.MatchPatternStart(include, name, sep, cs)) {
				return true;
			}
		}
		return false;
	}

	/*
	 * Normalizes the pattern, e.g. converts forward and backward slashes to the platform-specific file separator.
	 *
	 * @param  pattern The pattern to normalize, must not be {@code null}.
	 * @return         The normalized pattern, never {@code null}.
	 */
	public static string NormalizePattern(string pattern) {
		pattern = pattern.TrimAscii();
		if (pattern.StartsWithOrdinal(SelectorUtils.REGEX_HANDLER_PREFIX)) {
			if (File.separatorChar == '\\') {
				pattern = GenericUtils.Replace(pattern, "/", "\\\\", -1);
			}
			else {
				pattern = GenericUtils.Replace(pattern, "\\\\", "/", -1);
			}
		}
		else {
			pattern = pattern.Replace(File.separatorChar == '/' ? '\\' : '/', File.separatorChar);
			if (pattern.EndsWithOrdinal(File.separator)) {
				pattern += "**";
			}
		}
		return pattern;
	}
}
