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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class PathUtils {
	/// <summary>Compares 2 <c>Path</c>-s by their case insensitive <c>filename</c></summary>
	[Sharpen.JavaName("BY_CASE_INSENSITIVE_FILENAME")] public static readonly Comparator<Path> ByCaseInsensitiveFilename = new ComparatorLambda<Path>((p1, p2) => SafeCompareFilename(p1, p2, false));

	[Sharpen.JavaName("EQ_CASE_INSENSITIVE_FILENAME")] public static readonly global::SshdSharp.Common.Util.Functors.IUnaryEquator<Path> EqCaseInsensitiveFilename = new global::SshdSharp.Common.Util.Functors.UnaryEquatorLambda<Path>((p1, p2) => ByCaseInsensitiveFilename.Compare(p1, p2) == 0);

	/// <summary>Compares 2 <c>Path</c>-s by their case sensitive <c>filename</c></summary>
	[Sharpen.JavaName("BY_CASE_SENSITIVE_FILENAME")] public static readonly Comparator<Path> ByCaseSensitiveFilename = new ComparatorLambda<Path>((p1, p2) => SafeCompareFilename(p1, p2, true));

	[Sharpen.JavaName("EQ_CASE_SENSITIVE_FILENAME")] public static readonly global::SshdSharp.Common.Util.Functors.IUnaryEquator<Path> EqCaseSensitiveFilename = new global::SshdSharp.Common.Util.Functors.UnaryEquatorLambda<Path>((p1, p2) => ByCaseSensitiveFilename.Compare(p1, p2) == 0);

	[Sharpen.JavaName("HOME_TILDE_CHAR")] public const char HomeTildeChar = '~';

	[Sharpen.JavaName("USER_HOME_RESOLVER_HOLDER")] private static readonly AtomicReference<Supplier<Path>> UserHomeResolverHolder = new AtomicReference<Supplier<Path>>();

	internal sealed class LazyDefaultUserHomeFolderHolder {
		[Sharpen.JavaName("PATH")] internal static readonly global::Sharpen.Path Path;

		internal LazyDefaultUserHomeFolderHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}

		static LazyDefaultUserHomeFolderHolder() {
			{
				string exceptionMessage = OsUtils.IsAndroid() ? "No user home folder available. You should call " + "org.apache.sshd.common.util.io.PathUtils.setUserHomeFolderResolver() " + "method to set user home folder as there is no home folder on Android" : "No user home folder available";
				Path = Paths.Get(ValidateUtils.CheckNotNullAndNotEmpty(JavaSystem.GetProperty("user.home"), exceptionMessage)).ToAbsolutePath().Normalize();
			}
		}
	}

	/// <summary>Private Constructor</summary>
	private PathUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <summary>
	/// Compares 2 <c>Path</c>-s by their <c>filename</c> while allowing for one or both to be
	/// <c>null</c>.
	/// </summary>
	/// <param name="p1">1st <c>Path</c></param>
	/// <param name="p2">2nd <c>Path</c></param>
	/// <param name="caseSensitive">Whether comparison is case sensitive</param>
	/// <returns>
	/// Comparison results - <c>null</c>-s are considered &quot;greater&quot; than
	///                       non-<c>null</c>-s
	/// </returns>
	public static int SafeCompareFilename(Path p1, Path p2, bool caseSensitive) {
		if (global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<Path>(p1, p2)) {
			return 0;
		}
		else if (p1 == null) {
			return 1;
		}
		else if (p2 == null) {
			return -1;
		}
		string n1 = Objects.ToString(p1.GetFileName(), null);
		string n2 = Objects.ToString(p2.GetFileName(), null);
		return GenericUtils.SafeCompare(n1, n2, caseSensitive);
	}

	/// <summary>
	/// <list type="bullet">
	/// <item><description>Replaces leading '~' with user's HOME directory</description></item>
	/// <item><description>Replaces any forward slashes with the O/S directory separator</description></item>
	/// </list>
	/// </summary>
	/// <param name="path">Input path - ignored if <c>null</c>/empty/blank</param>
	/// <returns>Adjusted path</returns>
	public static string NormalizePath(string path) {
		if (GenericUtils.IsBlank(Strings.Chars(path))) {
			return path;
		}
		if (path[0] == HomeTildeChar) {
			Path homeDir = Objects.RequireNonNull<Path>(GetUserHomeFolder(), "No user home folder available");
			if (path.Length > 1) {
				path = homeDir + path.Substring(1);
			}
			else {
				path = homeDir.ToString();
			}
		}
		return path.Replace('/', File.separatorChar);
	}

	/// <returns>The <c>Path</c> to the currently running user home</returns>
	/// <seealso cref="PathUtils.SetUserHomeFolderResolver"/>
	public static Path GetUserHomeFolder() {
		Supplier<Path> resolver;
		lock (UserHomeResolverHolder) {
			resolver = UserHomeResolverHolder.Get();
		}
		return (resolver == null) ? PathUtils.LazyDefaultUserHomeFolderHolder.Path : resolver.Get();
	}

	/// <summary>Set the reported value from <see cref="PathUtils.GetUserHomeFolder"/></summary>
	/// <param name="resolver">
	/// The <c>Path</c> provider to report - if <c>null</c> then &quot;user.home&quot; system property
	///                 will be used
	/// </param>
	public static void SetUserHomeFolderResolver(Supplier<Path> resolver) {
		lock (UserHomeResolverHolder) {
			UserHomeResolverHolder.Set(resolver);
		}
	}

	public static StringBuilder AppendUserHome(StringBuilder sb) {
		return AppendUserHome(sb, GetUserHomeFolder());
	}

	public static StringBuilder AppendUserHome(StringBuilder sb, Path userHome) {
		return AppendUserHome(sb, Objects.RequireNonNull<Path>(userHome, "No user home folder").ToString());
	}

	public static StringBuilder AppendUserHome(StringBuilder sb, string userHome) {
		if (GenericUtils.IsEmpty(Strings.Chars(userHome))) {
			return sb;
		}
		sb.Append(userHome);
		// strip any ending separator since we add our own
		int len = sb.Length();
		if (sb.CharAt(len - 1) == File.separatorChar) {
			sb.SetLength(len - 1);
		}
		return sb;
	}
}
