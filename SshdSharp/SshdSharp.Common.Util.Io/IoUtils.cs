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
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;

/// <summary>TODO Add javadoc</summary>
public sealed class IoUtils {
	[Sharpen.JavaName("EMPTY_OPEN_OPTIONS")] public static readonly OpenOption[] EmptyOpenOptions = new OpenOption[0];

	[Sharpen.JavaName("EMPTY_COPY_OPTIONS")] public static readonly CopyOption[] EmptyCopyOptions = new CopyOption[0];

	[Sharpen.JavaName("EMPTY_LINK_OPTIONS")] public static readonly LinkOption[] EmptyLinkOptions = new LinkOption[0];

	[Sharpen.JavaName("EMPTY_FILE_ATTRIBUTES")] public static readonly FileAttribute<object>[] EmptyFileAttributes = new FileAttribute<object>[0];

	[Sharpen.JavaName("WINDOWS_EXECUTABLE_EXTENSIONS")] public static readonly List<string> WindowsExecutableExtensions = Collections.UnmodifiableList<string>(Arrays.AsList<string>(".bat", ".exe", ".cmd"));

	/* File view attributes names */
	[Sharpen.JavaName("REGFILE_VIEW_ATTR")] public const string RegfileViewAttr = "isRegularFile";

	[Sharpen.JavaName("DIRECTORY_VIEW_ATTR")] public const string DirectoryViewAttr = "isDirectory";

	[Sharpen.JavaName("SYMLINK_VIEW_ATTR")] public const string SymlinkViewAttr = "isSymbolicLink";

	[Sharpen.JavaName("NUMLINKS_VIEW_ATTR")] public const string NumlinksViewAttr = "nlink";

	[Sharpen.JavaName("OTHERFILE_VIEW_ATTR")] public const string OtherfileViewAttr = "isOther";

	[Sharpen.JavaName("EXECUTABLE_VIEW_ATTR")] public const string ExecutableViewAttr = "isExecutable";

	[Sharpen.JavaName("SIZE_VIEW_ATTR")] public const string SizeViewAttr = "size";

	[Sharpen.JavaName("OWNER_VIEW_ATTR")] public const string OwnerViewAttr = "owner";

	[Sharpen.JavaName("GROUP_VIEW_ATTR")] public const string GroupViewAttr = "group";

	[Sharpen.JavaName("USERID_VIEW_ATTR")] public const string UseridViewAttr = "uid";

	[Sharpen.JavaName("GROUPID_VIEW_ATTR")] public const string GroupidViewAttr = "gid";

	[Sharpen.JavaName("PERMISSIONS_VIEW_ATTR")] public const string PermissionsViewAttr = "permissions";

	[Sharpen.JavaName("ACL_VIEW_ATTR")] public const string AclViewAttr = "acl";

	[Sharpen.JavaName("FILEKEY_VIEW_ATTR")] public const string FilekeyViewAttr = "fileKey";

	[Sharpen.JavaName("CREATE_TIME_VIEW_ATTR")] public const string CreateTimeViewAttr = "creationTime";

	[Sharpen.JavaName("LASTMOD_TIME_VIEW_ATTR")] public const string LastmodTimeViewAttr = "lastModifiedTime";

	[Sharpen.JavaName("LASTACC_TIME_VIEW_ATTR")] public const string LastaccTimeViewAttr = "lastAccessTime";

	[Sharpen.JavaName("EXTENDED_VIEW_ATTR")] public const string ExtendedViewAttr = "extended";

	/// <summary>Size of preferred work buffer when reading / writing data to / from streams</summary>
	[Sharpen.JavaName("DEFAULT_COPY_SIZE")] public const int DefaultCopySize = 8192;

	/// <summary>The local O/S line separator</summary>
	[Sharpen.JavaName("EOL")] public static readonly string Eol = JavaSystem.LineSeparator();

	/// <summary>A <c>Set</c> of <c>StandardOpenOption</c>-s that indicate an intent to create/modify a file</summary>
	[Sharpen.JavaName("WRITEABLE_OPEN_OPTIONS")] public static readonly Set<StandardOpenOption> WriteableOpenOptions = Collections.UnmodifiableSet<StandardOpenOption>(EnumSet.Of<StandardOpenOption>(StandardOpenOption.APPEND, StandardOpenOption.CREATE, StandardOpenOption.CREATE_NEW, StandardOpenOption.DELETE_ON_CLOSE, StandardOpenOption.DSYNC, StandardOpenOption.SYNC, StandardOpenOption.TRUNCATE_EXISTING, StandardOpenOption.WRITE));

	[Sharpen.JavaName("EOL_BYTES")] private static readonly byte[] EolBytes = Eol.GetBytes(StandardCharsets.UTF_8);

	[Sharpen.JavaName("NO_FOLLOW_OPTIONS")] private static readonly LinkOption[] NoFollowOptions = new LinkOption[] { LinkOption.NOFOLLOW_LINKS };

	/// <summary>Private Constructor</summary>
	private IoUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <returns>
	/// The local platform line separator bytes as UTF-8. Note: each call returns a new instance in
	///         order to avoid inadvertent changes in shared objects
	/// </returns>
	/// <seealso cref="IoUtils.Eol"/>
	public static byte[] GetEOLBytes() {
		return ((byte[])EolBytes.Clone());
	}

	public static LinkOption[] GetLinkOptions(bool followLinks) {
		if (followLinks) {
			return EmptyLinkOptions;
		}
		else {
			// return a clone that modifications to the array will not affect others
			return ((LinkOption[])NoFollowOptions.Clone());
		}
	}

	public static long Copy(InputStream source, OutputStream sink) {
		return Copy(source, sink, DefaultCopySize);
	}

	public static long Copy(InputStream source, OutputStream sink, int bufferSize) {
		long nread = 0L;
		byte[] buf = new byte[bufferSize];
		for (int n = source.Read(buf); n > 0; n = source.Read(buf)) {
			sink.Write(buf, 0, n);
			nread += n;
		}
		return nread;
	}

	/// <summary>
	/// Closes a bunch of resources suppressing any <see cref="System.IO.IOException"/>s their <c>Closeable.close()</c> method may have
	/// thrown
	/// </summary>
	/// <param name="closeables">The <c>Closeable</c>s to close</param>
	/// <returns>
	/// The first <see cref="System.IO.IOException"/> that occurred during closing of a resource - <c>null</c>
	///                    if not exception. If more than one exception occurred, they are added as suppressed exceptions
	///                    to the first one
	/// </returns>
	public static System.IO.IOException CloseQuietly(params Closeable[] closeables) {
		return CloseQuietly(GenericUtils.IsEmpty<Closeable>(closeables) ? Collections.EmptyList<Closeable>() : Arrays.AsList<Closeable>(closeables));
	}

	/// <summary>Closes the specified <c>Closeable</c> resource</summary>
	/// <param name="c">The resource to close - ignored if <c>null</c></param>
	/// <returns>
	/// The thrown <see cref="System.IO.IOException"/> when <c>close()</c> was called - <c>null</c> if no exception was
	///           thrown (or no resource to close to begin with)
	/// </returns>
	public static System.IO.IOException CloseQuietly(Closeable c) {
		if (c != null) {
			try {
				c.Close();
			}
			catch (System.IO.IOException e) {
				return e;
			}
		}
		return null;
	}

	/// <summary>
	/// Closes a bunch of resources suppressing any <see cref="System.IO.IOException"/>s their <c>Closeable.close()</c> method may have
	/// thrown
	/// </summary>
	/// <param name="closeables">The <c>Closeable</c>s to close</param>
	/// <returns>
	/// The first <see cref="System.IO.IOException"/> that occurred during closing of a resource - <c>null</c>
	///                    if not exception. If more than one exception occurred, they are added as suppressed exceptions
	///                    to the first one
	/// </returns>
	public static System.IO.IOException CloseQuietly<T0_>(Collection<T0_> closeables) where T0_ : class, Closeable {
		if (GenericUtils.IsEmpty(closeables)) {
			return null;
		}
		System.IO.IOException err = null;
		foreach (Closeable c in closeables) {
			try {
				if (c != null) {
					c.Close();
				}
			}
			catch (System.IO.IOException e) {
				err = ExceptionUtils.AccumulateException<System.IO.IOException>(err, e);
			}
		}
		return err;
	}

	/// <param name="fileName">The file name to be evaluated - ignored if <c>null</c>/empty</param>
	/// <returns><c>true</c> if the file ends in one of the <see cref="IoUtils.WindowsExecutableExtensions"/></returns>
	public static bool IsWindowsExecutable(string fileName) {
		if ((fileName == null) || (fileName.Length <= 0)) {
			return false;
		}
		foreach (string suffix in WindowsExecutableExtensions) {
			if (fileName.EndsWithOrdinal(suffix)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// If the &quot;posix&quot; view is supported, then it returns
	/// <c>Files.getPosixFilePermissions(Path, LinkOption...)</c>, otherwise uses the
	/// <see cref="IoUtils.GetPermissionsFromFile"/> method
	/// </summary>
	/// <param name="path">The <c>Path</c></param>
	/// <param name="options">The <c>LinkOption</c>s to use when querying the permissions</param>
	/// <returns>A <c>Set</c> of <c>PosixFilePermission</c></returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system in order to retrieve the permissions</exception>
	public static Set<PosixFilePermission> GetPermissions(Path path, params LinkOption[] options) {
		FileSystem fs = path.GetFileSystem();
		Collection<string> views = fs.SupportedFileAttributeViews();
		if (views.Contains("posix")) {
			return Files.GetPosixFilePermissions(path, options);
		}
		else {
			return GetPermissionsFromFile(path.ToFile());
		}
	}

	/// <param name="f">The <c>File</c> to be checked</param>
	/// <returns>
	/// A <c>Set</c> of <c>PosixFilePermission</c>s based on whether the file is
	///           readable/writable/executable. If so, then all the relevant permissions are set (i.e., owner,
	///           group and others)
	/// </returns>
	public static Set<PosixFilePermission> GetPermissionsFromFile(File f) {
		Set<PosixFilePermission> perms = EnumSet.NoneOf<PosixFilePermission>(typeof(PosixFilePermission));
		if (f.CanRead()) {
			perms.Add(PosixFilePermission.OWNER_READ);
			perms.Add(PosixFilePermission.GROUP_READ);
			perms.Add(PosixFilePermission.OTHERS_READ);
		}
		if (f.CanWrite()) {
			perms.Add(PosixFilePermission.OWNER_WRITE);
			perms.Add(PosixFilePermission.GROUP_WRITE);
			perms.Add(PosixFilePermission.OTHERS_WRITE);
		}
		if (IsExecutable(f)) {
			perms.Add(PosixFilePermission.OWNER_EXECUTE);
			perms.Add(PosixFilePermission.GROUP_EXECUTE);
			perms.Add(PosixFilePermission.OTHERS_EXECUTE);
		}
		return perms;
	}

	public static bool IsExecutable(File f) {
		if (f == null) {
			return false;
		}
		if (OsUtils.IsWin32()) {
			return IsWindowsExecutable(f.GetName());
		}
		else {
			return f.CanExecute();
		}
	}

	/// <summary>
	/// If the &quot;posix&quot; view is supported, then it invokes <c>Files.setPosixFilePermissions(Path, Set)</c>,
	/// otherwise uses the <see cref="IoUtils.SetPermissionsToFile"/> method
	/// </summary>
	/// <param name="path">The <c>Path</c></param>
	/// <param name="perms">The <c>Set</c> of <c>PosixFilePermission</c>s</param>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	public static void SetPermissions(Path path, Set<PosixFilePermission> perms) {
		FileSystem fs = path.GetFileSystem();
		Collection<string> views = fs.SupportedFileAttributeViews();
		if (views.Contains("posix")) {
			Files.SetPosixFilePermissions(path, perms);
		}
		else {
			SetPermissionsToFile(path.ToFile(), perms);
		}
	}

	/// <param name="f">The <c>File</c></param>
	/// <param name="perms">
	/// A <c>Collection</c> of <c>PosixFilePermission</c>s to set on it. Note: the file is set to
	///              readable/writable/executable not only by the owner if any of relevant the owner/group/others
	///              permission is set
	/// </param>
	public static void SetPermissionsToFile(File f, Collection<PosixFilePermission> perms) {
		bool havePermissions = GenericUtils.IsNotEmpty(perms);
		bool readable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_READ) || perms.Contains(PosixFilePermission.GROUP_READ) || perms.Contains(PosixFilePermission.OTHERS_READ));
		f.SetReadable(readable, false);
		bool writable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_WRITE) || perms.Contains(PosixFilePermission.GROUP_WRITE) || perms.Contains(PosixFilePermission.OTHERS_WRITE));
		f.SetWritable(writable, false);
		bool executable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_EXECUTE) || perms.Contains(PosixFilePermission.GROUP_EXECUTE) || perms.Contains(PosixFilePermission.OTHERS_EXECUTE));
		f.SetExecutable(executable, false);
	}

	/// <summary>Get file owner.</summary>
	/// <param name="path">The <c>Path</c></param>
	/// <param name="options">The <c>LinkOption</c>s to use when querying the owner</param>
	/// <returns>
	/// Owner of the file or null if unsupported. Note: for Windows it strips any
	///                     prepended domain or group name
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	public static string GetFileOwner(Path path, params LinkOption[] options) {
		try {
			UserPrincipal principal = Files.GetOwner(path, options);
			string owner = (principal == null) ? null : principal.GetName();
			return OsUtils.GetCanonicalUser(owner);
		}
		catch (System.NotSupportedException e) {
			return null;
		}
	}

	/// <summary>
	/// Checks if a file exists - Note: according to the
	/// Java tutorial - Checking a File or
	/// Directory:
	/// </summary>
	/// <param name="path">The <c>Path</c> to be tested</param>
	/// <param name="options">The <c>LinkOption</c>s to use</param>
	/// <returns>
	/// <c>Boolean.TRUE</c>/<c>Boolean.FALSE</c> or <c>null</c> according to the file status as
	///                 explained above
	/// </returns>
	/// <remarks>
	/// <code>
	/// The methods in the Path class are syntactic, meaning that they operate
	/// on the Path instance. But eventually you must access the file system
	/// to verify that a particular Path exists, or does not exist. You can do
	/// so with the exists(Path, LinkOption...) and the notExists(Path, LinkOption...)
	/// methods. Note that !Files.exists(path) is not equivalent to Files.notExists(path).
	/// When you are testing a file's existence, three results are possible:
	///
	/// - The file is verified to exist.
	/// - The file is verified to not exist.
	/// - The file's status is unknown.
	///
	/// This result can occur when the program does not have access to the file.
	/// If both exists and notExists return false, the existence of the file cannot
	/// be verified.
	/// </code>
	/// </remarks>
	public static bool? CheckFileExists(Path path, params LinkOption[] options) {
		bool followLinks = FollowLinks(options);
		try {
			if (followLinks) {
				path.GetFileSystem().Provider().CheckAccess(path);
			}
			else {
				Files.ReadAttributes<BasicFileAttributes>(path, typeof(BasicFileAttributes), options);
			}
			return Boolean.TRUE;
		}
		catch (NoSuchFileException e) {
			return Boolean.FALSE;
		}
		catch (System.IO.IOException e) {
			return null;
		}
	}

	/// <summary>Checks that a file exists with or without following any symlinks.</summary>
	/// <param name="path">the path to check</param>
	/// <param name="neverFollowSymlinks">whether to follow symlinks</param>
	/// <returns>
	/// true if the file exists with the symlink semantics, false if it doesn't exist, null
	///                             if symlinks were found, or it is unknown if whether the file exists
	/// </returns>
	public static bool? CheckFileExistsAnySymlinks(Path path, bool neverFollowSymlinks) {
		try {
			if (!neverFollowSymlinks) {
				path.GetFileSystem().Provider().CheckAccess(path);
			}
			else {
				// this is a bad fix because this leaves a nasty race condition - the directory may turn into a symlink
				// between this check and the call to open()
				for (int i = 1; i <= path.GetNameCount(); i++) {
					Path checkForSymLink = GetFirstPartsOfPath(path, i);
					BasicFileAttributes basicFileAttributes = Files.ReadAttributes<BasicFileAttributes>(checkForSymLink, typeof(BasicFileAttributes), LinkOption.NOFOLLOW_LINKS);
					if (basicFileAttributes.IsSymbolicLink()) {
						return false;
					}
				}
			}
			return true;
		}
		catch (NoSuchFileException e) {
			return false;
		}
		catch (System.IO.IOException e) {
			return null;
		}
	}

	/// <summary>
	/// Extracts the first n parts of the path. For example
	/// ("/home/test/test12", 1) returns "/home",
	/// ("/home/test", 1) returns "/home/test"
	/// etc.
	/// </summary>
	/// <param name="path">the path to extract parts of</param>
	/// <param name="partsToExtract">the number of parts to extract</param>
	/// <returns>the extracted path</returns>
	public static Path GetFirstPartsOfPath(Path path, int partsToExtract) {
		string firstName = path.GetName(0).ToString();
		string[] names = new string[partsToExtract - 1];
		for (int j = 1; j < partsToExtract; j++) {
			names[j - 1] = path.GetName(j).ToString();
		}
		Path checkForSymLink = path.GetFileSystem().GetPath(firstName, names);
		// the root is not counted as a directory part so we must resolve the result relative to it.
		Path root = path.GetRoot();
		if (root != null) {
			checkForSymLink = root.Resolve(checkForSymLink);
		}
		return checkForSymLink;
	}

	/// <summary>Read the requested number of bytes or fail if there are not enough left.</summary>
	/// <param name="input">where to read input from</param>
	/// <param name="buffer">destination</param>
	/// <exception cref="System.IO.IOException">if there is a problem reading the file</exception>
	/// <exception cref="System.IO.EndOfStreamException">if the number of bytes read was incorrect</exception>
	public static void ReadFully(InputStream input, byte[] buffer) {
		ReadFully(input, buffer, 0, buffer.Length);
	}

	/// <summary>Read the requested number of bytes or fail if there are not enough left.</summary>
	/// <param name="input">where to read input from</param>
	/// <param name="buffer">destination</param>
	/// <param name="offset">initial offset into buffer</param>
	/// <param name="length">length to read, must be &amp;ge; 0</param>
	/// <exception cref="System.IO.IOException">if there is a problem reading the file</exception>
	/// <exception cref="System.IO.EndOfStreamException">if the number of bytes read was incorrect</exception>
	public static void ReadFully(InputStream input, byte[] buffer, int offset, int length) {
		int actual = Read(input, buffer, offset, length);
		if (actual != length) {
			throw new System.IO.EndOfStreamException("Premature EOF - expected=" + length + ", actual=" + actual);
		}
	}

	/// <summary>Read as many bytes as possible until EOF or achieved required length</summary>
	/// <param name="input">where to read input from</param>
	/// <param name="buffer">destination</param>
	/// <returns>actual length read; may be less than requested if EOF was reached</returns>
	/// <exception cref="System.IO.IOException">if a read error occurs</exception>
	public static int Read(InputStream input, byte[] buffer) {
		return Read(input, buffer, 0, buffer.Length);
	}

	/// <summary>Read as many bytes as possible until EOF or achieved required length</summary>
	/// <param name="input">where to read input from</param>
	/// <param name="buffer">destination</param>
	/// <param name="offset">initial offset into buffer</param>
	/// <param name="length">length to read - ignored if non-positive</param>
	/// <returns>actual length read; may be less than requested if EOF was reached</returns>
	/// <exception cref="System.IO.IOException">if a read error occurs</exception>
	public static int Read(InputStream input, byte[] buffer, int offset, int length) {
		for (int remaining = length, curOffset = offset; remaining > 0; ) {
			int count = input.Read(buffer, curOffset, remaining);
			if (count == -1) {
				// EOF before achieved required length
				return curOffset - offset;
			}
			remaining -= count;
			curOffset += count;
		}
		return length;
	}

	/// <param name="perms">The current <c>PosixFilePermission</c>s - ignored if <c>null</c>/empty</param>
	/// <param name="excluded">The permissions not allowed to exist - ignored if <c>null</c>/empty</param>
	/// <returns>The violating <c>PosixFilePermission</c> - <c>null</c> if no violating permission found</returns>
	public static PosixFilePermission ValidateExcludedPermissions(Collection<PosixFilePermission> perms, Collection<PosixFilePermission> excluded) {
		if (GenericUtils.IsEmpty(perms) || GenericUtils.IsEmpty(excluded)) {
			return null;
		}
		foreach (PosixFilePermission p in excluded) {
			if (perms.Contains(p)) {
				return p;
			}
		}
		return null;
	}

	/// <param name="path">The <c>Path</c> to check</param>
	/// <param name="options">The <c>LinkOption</c>s to use when checking if path is a directory</param>
	/// <returns>The same input path if it is a directory</returns>
	/// <exception cref="System.NotSupportedException">if input path not a directory</exception>
	public static Path EnsureDirectory(Path path, params LinkOption[] options) {
		if (!Files.IsDirectory(path, options)) {
			throw new System.NotSupportedException("Not a directory: " + path);
		}
		return path;
	}

	/// <param name="options">The <c>LinkOption</c>s - OK if <c>null</c>/empty</param>
	/// <returns>
	/// <c>true</c> if the link options are <c>null</c>/empty or do not contain
	///                 <c>LinkOption.NOFOLLOW_LINKS</c>, <c>false</c> otherwise (i.e., the array is not empty and
	///                 contains the special value)
	/// </returns>
	public static bool FollowLinks(params LinkOption[] options) {
		if (GenericUtils.IsEmpty<LinkOption>(options)) {
			return true;
		}
		foreach (LinkOption localLinkOption in options) {
			if (localLinkOption == LinkOption.NOFOLLOW_LINKS) {
				return false;
			}
		}
		return true;
	}

	public static string AppendPathComponent(string prefix, string component) {
		if (GenericUtils.IsEmpty(Strings.Chars(prefix))) {
			return component;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(component))) {
			return prefix;
		}
		StringBuilder sb = (new StringBuilder(prefix.Length + component.Length + File.separator.Length)).Append(prefix);
		if (sb.CharAt(prefix.Length - 1) == File.separatorChar) {
			if (component[0] == File.separatorChar) {
				sb.Append(component.Substring(1));
			}
			else {
				sb.Append(component);
			}
		}
		else {
			if (component[0] != File.separatorChar) {
				sb.Append(File.separatorChar);
			}
			sb.Append(component);
		}
		return sb.ToString();
	}

	public static byte[] ToByteArray(InputStream inStream) {
		using (ByteArrayOutputStream baos = new ByteArrayOutputStream(DefaultCopySize))
		{
			Copy(inStream, baos);
			return baos.ToByteArray();
		}
	}

	/// <summary>Reads all lines until no more available</summary>
	/// <param name="url">The <c>URL</c> to read from</param>
	/// <returns>The <c>List</c> of lines in the same order as it was read</returns>
	/// <exception cref="System.IO.IOException">If failed to read the lines</exception>
	/// <seealso cref="IoUtils.ReadAllLines"/>
	public static List<string> ReadAllLines(URL url) {
		using (InputStream stream = Objects.RequireNonNull<URL>(url, "No URL").OpenStream())
		{
			return ReadAllLines(stream);
		}
	}

	/// <summary>Reads all lines until no more available</summary>
	/// <param name="stream">The <c>InputStream</c> - Note: assumed to contain <c>UTF-8</c> encoded data</param>
	/// <returns>The <c>List</c> of lines in the same order as it was read</returns>
	/// <exception cref="System.IO.IOException">If failed to read the lines</exception>
	/// <seealso cref="IoUtils.ReadAllLines"/>
	public static List<string> ReadAllLines(InputStream stream) {
		using (Reader reader = new InputStreamReader(Objects.RequireNonNull<InputStream>(stream, "No stream instance"), StandardCharsets.UTF_8))
		{
			return ReadAllLines(reader);
		}
	}

	public static List<string> ReadAllLines(Reader reader) {
		using (BufferedReader br = new BufferedReader(Objects.RequireNonNull<Reader>(reader, "No reader instance"), DefaultCopySize))
		{
			return ReadAllLines(br);
		}
	}

	/// <summary>Reads all lines until no more available</summary>
	/// <param name="reader">The <c>BufferedReader</c> to read all lines</param>
	/// <returns>The <c>List</c> of lines in the same order as it was read</returns>
	/// <exception cref="System.IO.IOException">If failed to read the lines</exception>
	/// <seealso cref="IoUtils.ReadAllLines"/>
	public static List<string> ReadAllLines(BufferedReader reader) {
		return ReadAllLines(reader, -1);
	}

	/// <summary>Reads all lines until no more available</summary>
	/// <param name="reader">The <c>BufferedReader</c> to read all lines</param>
	/// <param name="lineCountHint">
	/// A hint as to the expected number of lines - non-positive means unknown - in which case some
	///                       initial default value will be used to initialize the list used to accumulate the lines.
	/// </param>
	/// <returns>The <c>List</c> of lines in the same order as it was read</returns>
	/// <exception cref="System.IO.IOException">If failed to read the lines</exception>
	public static List<string> ReadAllLines(BufferedReader reader, int lineCountHint) {
		List<string> result = new ArrayList<string>(JavaMath.Max(lineCountHint, Short.SIZE));
		for (string line = reader.ReadLine(); line != null; line = reader.ReadLine()) {
			result.Add(line);
		}
		return result;
	}

	/// <summary>Chroot a path under the new root</summary>
	/// <param name="newRoot">the new root</param>
	/// <param name="toSanitize">the path to sanitize and chroot</param>
	/// <returns>the chrooted path under the newRoot filesystem</returns>
	public static Path Chroot(Path newRoot, Path toSanitize) {
		Objects.RequireNonNull<Path>(newRoot);
		Objects.RequireNonNull<Path>(toSanitize);
		List<string> sanitized = RemoveExtraCdUps(toSanitize);
		return BuildPath(newRoot, newRoot.GetFileSystem(), sanitized);
	}

	/// <summary>Remove any extra directory ups from the Path</summary>
	/// <param name="toSanitize">the path to sanitize</param>
	/// <returns>the sanitized path</returns>
	public static Path RemoveCdUpAboveRoot(Path toSanitize) {
		List<string> sanitized = RemoveExtraCdUps(toSanitize);
		return BuildPath(toSanitize.GetRoot(), toSanitize.GetFileSystem(), sanitized);
	}

	private static List<string> RemoveExtraCdUps(Path toResolve) {
		List<string> newNames = new ArrayList<string>(toResolve.GetNameCount());
		int numCdUps = 0;
		int numDirParts = 0;
		for (int i = 0; i < toResolve.GetNameCount(); i++) {
			string name = toResolve.GetName(i).ToString();
			if ("..".Equals(name)) {
				// If we have more cdups than dir parts, so we ignore the ".." to avoid jail escapes
				if (numDirParts > numCdUps) {
					++numCdUps;
					newNames.Add(name);
				}
			}
			else {
				// if the current directory is a part of the name, don't increment number of dir parts, as it doesn't
				// add to the number of ".."s that can be present before the root
				if (!".".Equals(name)) {
					++numDirParts;
				}
				newNames.Add(name);
			}
		}
		return newNames;
	}

	/// <summary>Build a path from the list of path parts</summary>
	/// <param name="root">the root path</param>
	/// <param name="fs">the filesystem</param>
	/// <param name="namesList">the parts of the path to build</param>
	/// <returns>the built path</returns>
	public static Path BuildPath(Path root, FileSystem fs, List<string> namesList) {
		Objects.RequireNonNull<FileSystem>(fs);
		if (namesList == null) {
			return null;
		}
		if (GenericUtils.IsEmpty(namesList)) {
			return root == null ? fs.GetPath(".") : root;
		}
		Path cleanedPathToResolve = BuildRelativePath(fs, namesList);
		return root == null ? cleanedPathToResolve : root.Resolve(cleanedPathToResolve);
	}

	/// <summary>Build a relative path on the filesystem fs from the path parts in the namesList</summary>
	/// <param name="fs">the filesystem for the path</param>
	/// <param name="namesList">the names list</param>
	/// <returns>the built path</returns>
	public static Path BuildRelativePath(FileSystem fs, List<string> namesList) {
		string[] names = new string[namesList.Size() - 1];
		Iterator<string> it = namesList.Iterator();
		string rootName = it.Next();
		for (int i = 0; it.HasNext(); i++) {
			names[i] = it.Next();
		}
		Path cleanedPathToResolve = fs.GetPath(rootName, names);
		return cleanedPathToResolve;
	}
}
