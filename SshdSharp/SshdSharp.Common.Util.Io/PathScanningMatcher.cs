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

public abstract class PathScanningMatcher {
	/// <summary>Whether or not the file system should be treated as a case sensitive one.</summary>
	protected internal bool caseSensitive = OsUtils.IsUNIX();

	/// <summary>The file separator to use to parse paths - default=local O/S separator</summary>
	protected internal string separator = File.separator;

	/// <summary>The patterns for the files to be included.</summary>
	protected internal List<string> includePatterns;

	protected internal PathScanningMatcher() {
	}

	/// <summary>
	/// Sets the list of include patterns to use. All '/' and '\' characters are replaced by
	/// <c>File.separatorChar</c>, so the separator used need not match <c>File.separatorChar</c>.
	/// </summary>
	/// <param name="includes">
	/// A list of include patterns. May be <c>null</c>, indicating that all files should be included. If
	///                 a non-<c>null</c> list is given, all elements must be non-<c>null</c>.
	/// </param>
	/// <remarks>When a pattern ends with a '/' or '\', "**" is appended.</remarks>
	public virtual void SetIncludes(params string[] includes) {
		SetIncludes(GenericUtils.IsEmpty<string>(includes) ? Collections.EmptyList<string>() : Arrays.AsList<string>(includes));
	}

	/// <summary>Un-modifiable list of the inclusion patterns</summary>
	/// <value>Un-modifiable list of the inclusion patterns</value>
	public virtual List<string> Includes => includePatterns;

	public virtual void SetIncludes(Collection<string> includes) {
		this.includePatterns = GenericUtils.IsEmpty(includes) ? Collections.EmptyList<string>() : Collections.UnmodifiableList<string>(includes.Stream().Map<string>(new FunctionLambda<string, string>((a0_) => NormalizePattern(a0_))).Collect<ArrayList<string>, object>(Collectors.ToCollection<string, ArrayList<string>>(new SupplierLambda<ArrayList<string>>(() => new ArrayList<string>(includes.Size())))));
	}

	/// <summary>Whether or not the file system should be treated as a case sensitive one.</summary>
	/// <value>Whether or not the file system should be treated as a case sensitive one.</value>
	public virtual bool IsCaseSensitive {
		get {
			return caseSensitive;
		}
		set {
			this.caseSensitive = value;
		}
	}

	/// <summary>The file separator to use to parse paths - default=local O/S separator</summary>
	/// <value>The file separator to use to parse paths - default=local O/S separator</value>
	public virtual string Separator {
		get {
			return separator;
		}
		set {
			this.separator = ValidateUtils.CheckNotNullAndNotEmpty(value, "No separator provided");
		}
	}

	/// <summary>Tests whether or not a name matches against at least one include pattern.</summary>
	/// <param name="name">The name to match. Must not be <c>null</c>.</param>
	/// <returns>
	/// <c>true</c> when the name matches against at least one include pattern, or <c>false</c>
	///              otherwise.
	/// </returns>
	protected internal virtual bool IsIncluded(string name) {
		Collection<string> includes = Includes;
		if (GenericUtils.IsEmpty(includes)) {
			return false;
		}
		bool cs = IsCaseSensitive;
		string sep = Separator;
		foreach (string include in includes) {
			if (SelectorUtils.MatchPath(include, name, sep, cs)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>Tests whether or not a name matches the start of at least one include pattern.</summary>
	/// <param name="name">The name to match. Must not be <c>null</c>.</param>
	/// <returns>
	/// <c>true</c> when the name matches against the start of at least one include pattern, or
	///              <c>false</c> otherwise.
	/// </returns>
	protected internal virtual bool CouldHoldIncluded(string name) {
		Collection<string> includes = Includes;
		if (GenericUtils.IsEmpty(includes)) {
			return false;
		}
		bool cs = IsCaseSensitive;
		string sep = Separator;
		foreach (string include in includes) {
			if (SelectorUtils.MatchPatternStart(include, name, sep, cs)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// Normalizes the pattern, e.g. converts forward and backward slashes to the platform-specific file separator.
	/// </summary>
	/// <param name="pattern">The pattern to normalize, must not be <c>null</c>.</param>
	/// <returns>The normalized pattern, never <c>null</c>.</returns>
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
