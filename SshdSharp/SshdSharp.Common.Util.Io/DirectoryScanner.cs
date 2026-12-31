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

/// <summary>Class for scanning a directory for files/directories which match certain criteria.</summary>
/// <remarks>
/// <para>
/// These criteria consist of selectors and patterns which have been specified. With the selectors you can select which
/// files you want to have included. Files which are not selected are excluded. With patterns you can include or exclude
/// files based on their filename.
/// </para>
///
/// <para>
/// The idea is simple. A given directory is recursively scanned for all files and directories. Each file/directory is
/// matched against a set of selectors, including special support for matching against filenames with include and and
/// exclude patterns. Only files/directories which match at least one pattern of the include pattern list or other file
/// selector, and don't match any pattern of the exclude pattern list or fail to match against a required selector will
/// be placed in the list of files/directories found.
/// </para>
///
/// <para>
/// When no list of include patterns is supplied, "**" will be used, which means that everything will be matched. When no
/// list of exclude patterns is supplied, an empty list is used, such that nothing will be excluded. When no selectors
/// are supplied, none are applied.
/// </para>
///
/// <para>
/// The filename pattern matching is done as follows: The name to be matched is split up in path segments. A path segment
/// is the name of a directory or file, which is bounded by <c>File.separator</c> ('/' under UNIX, '\' under
/// Windows). For example, "abc/def/ghi/xyz.java" is split up in the segments "abc", "def","ghi" and "xyz.java". The same
/// is done for the pattern against which should be matched.
/// </para>
///
/// <para>
/// The segments of the name and the pattern are then matched against each other. When '**' is used for a path segment in
/// the pattern, it matches zero or more path segments of the name.
/// </para>
///
/// <para>
/// There is a special case regarding the use of <c>File.separator</c>s at the beginning of the pattern and the
/// string to match:
/// When a pattern starts with a <c>File.separator</c>, the string to match must also start with a
/// <c>File.separator</c>. When a pattern does not start with a <c>File.separator</c>, the string to match
/// may not start with a <c>File.separator</c>. When one of these rules is not obeyed, the string will not match.
/// </para>
///
/// <para>
/// When a name path segment is matched against a pattern path segment, the following special characters can be used:
/// '*' matches zero or more characters
/// '?' matches one character.
/// </para>
///
/// <para>
/// Examples:
/// <c>"**\*.class"</c> matches all <c>.class</c> files/dirs in a directory tree.
/// <c>"test\a??.java"</c> matches all files/dirs which start with an 'a', then two more characters and then
/// <c>".java"</c>, in a directory called test.
/// <c>"**"</c> matches everything in a directory tree.
/// <c>"**\test\**\XYZ*"</c> matches all files/dirs which start with <c>"XYZ"</c> and where there is a parent
/// directory called test (e.g. <c>"abc\test\def\ghi\XYZ123"</c>).
/// </para>
///
/// <para>
/// Case sensitivity may be turned off if necessary. By default, it is turned on.
/// </para>
///
/// <para>
/// Example of usage:
/// </para>
///
/// <code>
/// String[] includes = { "**\\*.class" };
/// String[] excludes = { "modules\\*\\**" };
/// ds.setIncludes(includes);
/// ds.setExcludes(excludes);
/// ds.setBasedir(new File("test"));
/// ds.setCaseSensitive(true);
/// ds.scan();
///
/// System.out.println("FILES:");
/// String[] files = ds.getIncludedFiles();
/// for (int i = 0; i &lt; files.length; i++) {
///     System.out.println(files[i]);
/// }
/// </code>
/// <para>
/// This will scan a directory called test for .class files, but excludes all files in all proper subdirectories of a
/// directory called "modules".
/// </para>
/// </remarks>
public class DirectoryScanner : PathScanningMatcher {
	/// <summary>The base directory to be scanned.</summary>
	protected internal Path basedir;

	private bool filesOnly = true;

	public DirectoryScanner() {
	}

	public DirectoryScanner(Path dir) : this(dir, Collections.EmptyList<string>()) {
	}

	public DirectoryScanner(Path dir, params string[] includes) : this(dir, GenericUtils.IsEmpty<string>(includes) ? Collections.EmptyList<string>() : Arrays.AsList<string>(includes)) {
	}

	public DirectoryScanner(Path dir, Collection<string> includes) {
		Basedir = dir;
		SetIncludes(includes);
	}

	/// <summary>Tells whether the scanner is set to return only files (the default).</summary>
	/// <value>
	/// <c>true</c> if items that are not regular files or subdirectories shall be omitted; <c>false</c>
	///         otherwise
	/// </value>
	public virtual bool IsFilesOnly {
		get {
			return filesOnly;
		}
		set {
			this.filesOnly = value;
		}
	}

	/// <summary>
	/// Returns the base directory to be scanned. This is the directory which is scanned recursively.
	/// </summary>
	/// <value>the base directory to be scanned</value>
	public virtual Path Basedir {
		get {
			return basedir;
		}
		set {
			this.basedir = Objects.RequireNonNull<Path>(value, "No base directory provided");
		}
	}

	/// <summary>
	/// Scans the base directory for files which match at least one include pattern and don't match any exclude patterns.
	/// If there are selectors then the files must pass muster there, as well.
	/// </summary>
	/// <returns>the matching files</returns>
	/// <exception cref="System.InvalidOperationException">
	/// if the base directory was set incorrectly (i.e. if it is <c>null</c>, doesn't
	///                               exist, or isn't a directory).
	/// </exception>
	/// <exception cref="System.IO.IOException">if failed to scan the directory (e.g., access denied)</exception>
	public virtual Collection<Path> Scan() {
		return Scan<LinkedList<Path>>(new SupplierLambda<LinkedList<Path>>(() => new LinkedList<Path>()));
	}

	public virtual C Scan<C>(Supplier<C> factory) where C : Collection<Path> {
		Path dir = Basedir;
		if (dir == null) {
			throw new System.InvalidOperationException("No basedir set");
		}
		if (!Files.Exists(dir)) {
			throw new System.InvalidOperationException("basedir " + dir + " does not exist");
		}
		if (!Files.IsDirectory(dir)) {
			throw new System.InvalidOperationException("basedir " + dir + " is not a directory");
		}
		if (GenericUtils.IsEmpty(Includes)) {
			throw new System.InvalidOperationException("No includes set for " + dir);
		}
		FileSystem fs = dir.GetFileSystem();
		string fsSep = fs.GetSeparator();
		string curSep = Separator;
		if (!Objects.Equals(fsSep, curSep)) {
			throw new System.InvalidOperationException("Mismatched separator - expected=" + curSep + ", actual=" + fsSep);
		}
		return Scandir<C>(dir, dir, factory.Get());
	}

	/// <summary>
	/// Scans the given directory for files and directories. Found files and directories are placed in their respective
	/// collections, based on the matching of includes, excludes, and the selectors. When a directory is found, it is
	/// scanned recursively.
	/// </summary>
	/// <typeparam name="C">Target matches collection type</typeparam>
	/// <param name="rootDir">The directory to scan. Must not be <c>null</c>.</param>
	/// <param name="dir">
	/// The path relative to the root directory (needed to prevent problems with an absolute path
	///                     when using <c>dir</c>). Must not be <c>null</c>.
	/// </param>
	/// <param name="filesList">Target <c>Collection</c> to accumulate the relative path matches</param>
	/// <returns>Updated files list</returns>
	/// <exception cref="System.IO.IOException">if failed to scan the directory</exception>
	protected internal virtual C Scandir<C>(Path rootDir, Path dir, C filesList) where C : Collection<Path> {
		using (DirectoryStream<Path> ds = Files.NewDirectoryStream(dir))
		{
			foreach (Path p in ds) {
				Path rel = rootDir.Relativize(p);
				string name = rel.ToString();
				if (Files.IsDirectory(p)) {
					if (IsIncluded(name)) {
						filesList.Add(p);
						Scandir<C>(rootDir, p, filesList);
					}
					else if (CouldHoldIncluded(name)) {
						Scandir<C>(rootDir, p, filesList);
					}
				}
				else if (!filesOnly || Files.IsRegularFile(p)) {
					if (IsIncluded(name)) {
						filesList.Add(p);
					}
				}
			}
		}
		return filesList;
	}
}
