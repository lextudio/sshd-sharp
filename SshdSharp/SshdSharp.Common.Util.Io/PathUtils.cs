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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class PathUtils {
	/* Compares 2 {@link Path}-s by their case insensitive {@link Path#getFileName() filename} */
	public static readonly Comparator<Path> BY_CASE_INSENSITIVE_FILENAME = new ComparatorLambda<Path>((p1, p2) => SafeCompareFilename(p1, p2, false));

	public static readonly global::SshdSharp.Common.Util.Functors.UnaryEquator<Path> EQ_CASE_INSENSITIVE_FILENAME = new global::SshdSharp.Common.Util.Functors.UnaryEquatorLambda<Path>((p1, p2) => BY_CASE_INSENSITIVE_FILENAME.Compare(p1, p2) == 0);

	/* Compares 2 {@link Path}-s by their case sensitive {@link Path#getFileName() filename} */
	public static readonly Comparator<Path> BY_CASE_SENSITIVE_FILENAME = new ComparatorLambda<Path>((p1, p2) => SafeCompareFilename(p1, p2, true));

	public static readonly global::SshdSharp.Common.Util.Functors.UnaryEquator<Path> EQ_CASE_SENSITIVE_FILENAME = new global::SshdSharp.Common.Util.Functors.UnaryEquatorLambda<Path>((p1, p2) => BY_CASE_SENSITIVE_FILENAME.Compare(p1, p2) == 0);

	public const char HOME_TILDE_CHAR = '~';

	private static readonly AtomicReference<Supplier<Path>> USER_HOME_RESOLVER_HOLDER = new AtomicReference<Supplier<Path>>();

	internal sealed class LazyDefaultUserHomeFolderHolder {
		internal static readonly Path PATH;

		internal LazyDefaultUserHomeFolderHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}

		static LazyDefaultUserHomeFolderHolder() {
			{
				string exceptionMessage = OsUtils.IsAndroid() ? "No user home folder available. You should call " + "org.apache.sshd.common.util.io.PathUtils.setUserHomeFolderResolver() " + "method to set user home folder as there is no home folder on Android" : "No user home folder available";
				PATH = Paths.Get(ValidateUtils.CheckNotNullAndNotEmpty(JavaSystem.GetProperty("user.home"), exceptionMessage)).ToAbsolutePath().Normalize();
			}
		}
	}

	/*
	 * Private Constructor
	 */
	private PathUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * Compares 2 {@link Path}-s by their {@link Path#getFileName() filename} while allowing for one or both to be
	 * {@code null}.
	 *
	 * @param  p1            1st {@link Path}
	 * @param  p2            2nd {@link Path}
	 * @param  caseSensitive Whether comparison is case sensitive
	 * @return               Comparison results - {@code null}-s are considered &quot;greater&quot; than
	 *                       non-{@code null}-s
	 */
	public static int SafeCompareFilename(Path p1, Path p2, bool caseSensitive) {
		if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<Path>(p1, p2)) {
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

	/*
	 * <UL>
	 * <LI>Replaces <U>leading</U> '~' with user's HOME directory</LI>
	 * <LI>Replaces any forward slashes with the O/S directory separator</LI>
	 * </UL>
	 *
	 * @param  path Input path - ignored if {@code null}/empty/blank
	 * @return      Adjusted path
	 */
	public static string NormalizePath(string path) {
		if (GenericUtils.IsBlank(Strings.Chars(path))) {
			return path;
		}
		if (path[0] == HOME_TILDE_CHAR) {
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

	/*
	 * @return The {@link Path} to the currently running user home
	 * @see    #setUserHomeFolderResolver(Supplier)
	 */
	public static Path GetUserHomeFolder() {
		Supplier<Path> resolver;
		lock (USER_HOME_RESOLVER_HOLDER) {
			resolver = USER_HOME_RESOLVER_HOLDER.Get();
		}
		return (resolver == null) ? PathUtils.LazyDefaultUserHomeFolderHolder.PATH : resolver.Get();
	}

	/*
	 * Set the reported value from {@link #getUserHomeFolder()}
	 *
	 * @param resolver The {@link Path} provider to report - if {@code null} then &quot;user.home&quot; system property
	 *                 will be used
	 */
	public static void SetUserHomeFolderResolver(Supplier<Path> resolver) {
		lock (USER_HOME_RESOLVER_HOLDER) {
			USER_HOME_RESOLVER_HOLDER.Set(resolver);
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
