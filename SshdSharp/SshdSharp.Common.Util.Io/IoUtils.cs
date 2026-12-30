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

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class IoUtils {
	public static readonly OpenOption[] EMPTY_OPEN_OPTIONS = new OpenOption[0];

	public static readonly CopyOption[] EMPTY_COPY_OPTIONS = new CopyOption[0];

	public static readonly LinkOption[] EMPTY_LINK_OPTIONS = new LinkOption[0];

	public static readonly FileAttribute<object>[] EMPTY_FILE_ATTRIBUTES = new FileAttribute<object>[0];

	public static readonly List<string> WINDOWS_EXECUTABLE_EXTENSIONS = Collections.UnmodifiableList<string>(Arrays.AsList<string>(".bat", ".exe", ".cmd"));

	/* File view attributes names */
	public const string REGFILE_VIEW_ATTR = "isRegularFile";

	public const string DIRECTORY_VIEW_ATTR = "isDirectory";

	public const string SYMLINK_VIEW_ATTR = "isSymbolicLink";

	public const string NUMLINKS_VIEW_ATTR = "nlink";

	public const string OTHERFILE_VIEW_ATTR = "isOther";

	public const string EXECUTABLE_VIEW_ATTR = "isExecutable";

	public const string SIZE_VIEW_ATTR = "size";

	public const string OWNER_VIEW_ATTR = "owner";

	public const string GROUP_VIEW_ATTR = "group";

	public const string USERID_VIEW_ATTR = "uid";

	public const string GROUPID_VIEW_ATTR = "gid";

	public const string PERMISSIONS_VIEW_ATTR = "permissions";

	public const string ACL_VIEW_ATTR = "acl";

	public const string FILEKEY_VIEW_ATTR = "fileKey";

	public const string CREATE_TIME_VIEW_ATTR = "creationTime";

	public const string LASTMOD_TIME_VIEW_ATTR = "lastModifiedTime";

	public const string LASTACC_TIME_VIEW_ATTR = "lastAccessTime";

	public const string EXTENDED_VIEW_ATTR = "extended";

	/*
	 * Size of preferred work buffer when reading / writing data to / from streams
	 */
	public const int DEFAULT_COPY_SIZE = 8192;

	/*
	 * The local O/S line separator
	 */
	public static readonly string EOL = JavaSystem.LineSeparator();

	/*
	 * A {@link Set} of {@link StandardOpenOption}-s that indicate an intent to create/modify a file
	 */
	public static readonly Set<StandardOpenOption> WRITEABLE_OPEN_OPTIONS = Collections.UnmodifiableSet<StandardOpenOption>(EnumSet.Of<StandardOpenOption>(StandardOpenOption.APPEND, StandardOpenOption.CREATE, StandardOpenOption.CREATE_NEW, StandardOpenOption.DELETE_ON_CLOSE, StandardOpenOption.DSYNC, StandardOpenOption.SYNC, StandardOpenOption.TRUNCATE_EXISTING, StandardOpenOption.WRITE));

	private static readonly byte[] EOL_BYTES = EOL.GetBytes(StandardCharsets.UTF_8);

	private static readonly LinkOption[] NO_FOLLOW_OPTIONS = new LinkOption[] { LinkOption.NOFOLLOW_LINKS };

	/*
	 * Private Constructor
	 */
	private IoUtils() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * @return The local platform line separator bytes as UTF-8. <B>Note:</B> each call returns a <U>new</U> instance in
	 *         order to avoid inadvertent changes in shared objects
	 * @see    #EOL
	 */
	public static byte[] GetEOLBytes() {
		return ((byte[])EOL_BYTES.Clone());
	}

	public static LinkOption[] GetLinkOptions(bool followLinks) {
		if (followLinks) {
			return EMPTY_LINK_OPTIONS;
		}
		else {
			// return a clone that modifications to the array will not affect others
			return ((LinkOption[])NO_FOLLOW_OPTIONS.Clone());
		}
	}

	public static long Copy(InputStream source, OutputStream sink) {
		return Copy(source, sink, DEFAULT_COPY_SIZE);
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

	/*
	 * Closes a bunch of resources suppressing any {@link IOException}s their {@link Closeable#close()} method may have
	 * thrown
	 *
	 * @param  closeables The {@link Closeable}s to close
	 * @return            The <U>first</U> {@link IOException} that occurred during closing of a resource - {@code null}
	 *                    if not exception. If more than one exception occurred, they are added as suppressed exceptions
	 *                    to the first one
	 * @see               Throwable#getSuppressed()
	 */
	public static System.IO.IOException CloseQuietly(params Closeable[] closeables) {
		return CloseQuietly(GenericUtils.IsEmpty<Closeable>(closeables) ? Collections.EmptyList<Closeable>() : Arrays.AsList<Closeable>(closeables));
	}

	/*
	 * Closes the specified {@link Closeable} resource
	 *
	 * @param  c The resource to close - ignored if {@code null}
	 * @return   The thrown {@link IOException} when {@code close()} was called - {@code null} if no exception was
	 *           thrown (or no resource to close to begin with)
	 */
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

	/*
	 * Closes a bunch of resources suppressing any {@link IOException}s their {@link Closeable#close()} method may have
	 * thrown
	 *
	 * @param  closeables The {@link Closeable}s to close
	 * @return            The <U>first</U> {@link IOException} that occurred during closing of a resource - {@code null}
	 *                    if not exception. If more than one exception occurred, they are added as suppressed exceptions
	 *                    to the first one
	 * @see               Throwable#getSuppressed()
	 */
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

	/*
	 * @param  fileName The file name to be evaluated - ignored if {@code null}/empty
	 * @return          {@code true} if the file ends in one of the {@link #WINDOWS_EXECUTABLE_EXTENSIONS}
	 */
	public static bool IsWindowsExecutable(string fileName) {
		if ((fileName == null) || (fileName.Length <= 0)) {
			return false;
		}
		foreach (string suffix in WINDOWS_EXECUTABLE_EXTENSIONS) {
			if (fileName.EndsWithOrdinal(suffix)) {
				return true;
			}
		}
		return false;
	}

	/*
	 * If the &quot;posix&quot; view is supported, then it returns
	 * {@link Files#getPosixFilePermissions(Path, LinkOption...)}, otherwise uses the
	 * {@link #getPermissionsFromFile(File)} method
	 *
	 * @param  path        The {@link Path}
	 * @param  options     The {@link LinkOption}s to use when querying the permissions
	 * @return             A {@link Set} of {@link PosixFilePermission}
	 * @throws IOException If failed to access the file system in order to retrieve the permissions
	 */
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

	/*
	 * @param  f The {@link File} to be checked
	 * @return   A {@link Set} of {@link PosixFilePermission}s based on whether the file is
	 *           readable/writable/executable. If so, then <U>all</U> the relevant permissions are set (i.e., owner,
	 *           group and others)
	 */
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

	/*
	 * If the &quot;posix&quot; view is supported, then it invokes {@link Files#setPosixFilePermissions(Path, Set)},
	 * otherwise uses the {@link #setPermissionsToFile(File, Collection)} method
	 *
	 * @param  path        The {@link Path}
	 * @param  perms       The {@link Set} of {@link PosixFilePermission}s
	 * @throws IOException If failed to access the file system
	 */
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

	/*
	 * @param f     The {@link File}
	 * @param perms A {@link Collection} of {@link PosixFilePermission}s to set on it. <B>Note:</B> the file is set to
	 *              readable/writable/executable not only by the owner if <U>any</U> of relevant the owner/group/others
	 *              permission is set
	 */
	public static void SetPermissionsToFile(File f, Collection<PosixFilePermission> perms) {
		bool havePermissions = GenericUtils.IsNotEmpty(perms);
		bool readable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_READ) || perms.Contains(PosixFilePermission.GROUP_READ) || perms.Contains(PosixFilePermission.OTHERS_READ));
		f.SetReadable(readable, false);
		bool writable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_WRITE) || perms.Contains(PosixFilePermission.GROUP_WRITE) || perms.Contains(PosixFilePermission.OTHERS_WRITE));
		f.SetWritable(writable, false);
		bool executable = havePermissions && (perms.Contains(PosixFilePermission.OWNER_EXECUTE) || perms.Contains(PosixFilePermission.GROUP_EXECUTE) || perms.Contains(PosixFilePermission.OTHERS_EXECUTE));
		f.SetExecutable(executable, false);
	}

	/*
	 * <P>
	 * Get file owner.
	 * </P>
	 *
	 * @param  path        The {@link Path}
	 * @param  options     The {@link LinkOption}s to use when querying the owner
	 * @return             Owner of the file or null if unsupported. <B>Note:</B> for <I>Windows</I> it strips any
	 *                     prepended domain or group name
	 * @throws IOException If failed to access the file system
	 * @see                Files#getOwner(Path, LinkOption...)
	 */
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

	/*
	 * <P>
	 * Checks if a file exists - <B>Note:</B> according to the
	 * <A HREF="http://docs.oracle.com/javase/tutorial/essential/io/check.html">Java tutorial - Checking a File or
	 * Directory</A>:
	 * </P>
	 *
	 * <PRE>
	 * The methods in the Path class are syntactic, meaning that they operate
	 * on the Path instance. But eventually you must access the file system
	 * to verify that a particular Path exists, or does not exist. You can do
	 * so with the exists(Path, LinkOption...) and the notExists(Path, LinkOption...)
	 * methods. Note that !Files.exists(path) is not equivalent to Files.notExists(path).
	 * When you are testing a file's existence, three results are possible:
	 *
	 * - The file is verified to exist.
	 * - The file is verified to not exist.
	 * - The file's status is unknown.
	 *
	 * This result can occur when the program does not have access to the file.
	 * If both exists and notExists return false, the existence of the file cannot
	 * be verified.
	 * </PRE>
	 *
	 * @param  path    The {@link Path} to be tested
	 * @param  options The {@link LinkOption}s to use
	 * @return         {@link Boolean#TRUE}/{@link Boolean#FALSE} or {@code null} according to the file status as
	 *                 explained above
	 */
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

	/*
	 * Checks that a file exists with or without following any symlinks.
	 *
	 * @param  path                the path to check
	 * @param  neverFollowSymlinks whether to follow symlinks
	 * @return                     true if the file exists with the symlink semantics, false if it doesn't exist, null
	 *                             if symlinks were found, or it is unknown if whether the file exists
	 */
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

	/*
	 * Extracts the first n parts of the path. For example <br>
	 * ("/home/test/test12", 1) returns "/home", <br>
	 * ("/home/test", 1) returns "/home/test" <br>
	 * etc.
	 *
	 * @param  path           the path to extract parts of
	 * @param  partsToExtract the number of parts to extract
	 * @return                the extracted path
	 */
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

	/*
	 * Read the requested number of bytes or fail if there are not enough left.
	 *
	 * @param  input        where to read input from
	 * @param  buffer       destination
	 * @throws IOException  if there is a problem reading the file
	 * @throws EOFException if the number of bytes read was incorrect
	 */
	public static void ReadFully(InputStream input, byte[] buffer) {
		ReadFully(input, buffer, 0, buffer.Length);
	}

	/*
	 * Read the requested number of bytes or fail if there are not enough left.
	 *
	 * @param  input        where to read input from
	 * @param  buffer       destination
	 * @param  offset       initial offset into buffer
	 * @param  length       length to read, must be &ge; 0
	 * @throws IOException  if there is a problem reading the file
	 * @throws EOFException if the number of bytes read was incorrect
	 */
	public static void ReadFully(InputStream input, byte[] buffer, int offset, int length) {
		int actual = Read(input, buffer, offset, length);
		if (actual != length) {
			throw new System.IO.EndOfStreamException("Premature EOF - expected=" + length + ", actual=" + actual);
		}
	}

	/*
	 * Read as many bytes as possible until EOF or achieved required length
	 *
	 * @param  input       where to read input from
	 * @param  buffer      destination
	 * @return             actual length read; may be less than requested if EOF was reached
	 * @throws IOException if a read error occurs
	 */
	public static int Read(InputStream input, byte[] buffer) {
		return Read(input, buffer, 0, buffer.Length);
	}

	/*
	 * Read as many bytes as possible until EOF or achieved required length
	 *
	 * @param  input       where to read input from
	 * @param  buffer      destination
	 * @param  offset      initial offset into buffer
	 * @param  length      length to read - ignored if non-positive
	 * @return             actual length read; may be less than requested if EOF was reached
	 * @throws IOException if a read error occurs
	 */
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

	/*
	 * @param  perms    The current {@link PosixFilePermission}s - ignored if {@code null}/empty
	 * @param  excluded The permissions <U>not</U> allowed to exist - ignored if {@code null}/empty
	 * @return          The violating {@link PosixFilePermission} - {@code null} if no violating permission found
	 */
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

	/*
	 * @param  path                          The {@link Path} to check
	 * @param  options                       The {@link LinkOption}s to use when checking if path is a directory
	 * @return                               The same input path if it is a directory
	 * @throws UnsupportedOperationException if input path not a directory
	 */
	public static Path EnsureDirectory(Path path, params LinkOption[] options) {
		if (!Files.IsDirectory(path, options)) {
			throw new System.NotSupportedException("Not a directory: " + path);
		}
		return path;
	}

	/*
	 * @param  options The {@link LinkOption}s - OK if {@code null}/empty
	 * @return         {@code true} if the link options are {@code null}/empty or do not contain
	 *                 {@link LinkOption#NOFOLLOW_LINKS}, {@code false} otherwise (i.e., the array is not empty and
	 *                 contains the special value)
	 */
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
		using (ByteArrayOutputStream baos = new ByteArrayOutputStream(DEFAULT_COPY_SIZE))
		{
			Copy(inStream, baos);
			return baos.ToByteArray();
		}
	}

	/*
	 * Reads all lines until no more available
	 *
	 * @param  url         The {@link URL} to read from
	 * @return             The {@link List} of lines in the same <U>order</U> as it was read
	 * @throws IOException If failed to read the lines
	 * @see                #readAllLines(InputStream)
	 */
	public static List<string> ReadAllLines(URL url) {
		using (InputStream stream = Objects.RequireNonNull<URL>(url, "No URL").OpenStream())
		{
			return ReadAllLines(stream);
		}
	}

	/*
	 * Reads all lines until no more available
	 *
	 * @param  stream      The {@link InputStream} - <B>Note:</B> assumed to contain {@code UTF-8} encoded data
	 * @return             The {@link List} of lines in the same <U>order</U> as it was read
	 * @throws IOException If failed to read the lines
	 * @see                #readAllLines(Reader)
	 */
	public static List<string> ReadAllLines(InputStream stream) {
		using (Reader reader = new InputStreamReader(Objects.RequireNonNull<InputStream>(stream, "No stream instance"), StandardCharsets.UTF_8))
		{
			return ReadAllLines(reader);
		}
	}

	public static List<string> ReadAllLines(Reader reader) {
		using (BufferedReader br = new BufferedReader(Objects.RequireNonNull<Reader>(reader, "No reader instance"), DEFAULT_COPY_SIZE))
		{
			return ReadAllLines(br);
		}
	}

	/*
	 * Reads all lines until no more available
	 *
	 * @param  reader      The {@link BufferedReader} to read all lines
	 * @return             The {@link List} of lines in the same <U>order</U> as it was read
	 * @throws IOException If failed to read the lines
	 * @see                #readAllLines(BufferedReader, int)
	 */
	public static List<string> ReadAllLines(BufferedReader reader) {
		return ReadAllLines(reader, -1);
	}

	/*
	 * Reads all lines until no more available
	 *
	 * @param  reader        The {@link BufferedReader} to read all lines
	 * @param  lineCountHint A hint as to the expected number of lines - non-positive means unknown - in which case some
	 *                       initial default value will be used to initialize the list used to accumulate the lines.
	 * @return               The {@link List} of lines in the same <U>order</U> as it was read
	 * @throws IOException   If failed to read the lines
	 */
	public static List<string> ReadAllLines(BufferedReader reader, int lineCountHint) {
		List<string> result = new ArrayList<string>(JavaMath.Max(lineCountHint, Short.SIZE));
		for (string line = reader.ReadLine(); line != null; line = reader.ReadLine()) {
			result.Add(line);
		}
		return result;
	}

	/*
	 * Chroot a path under the new root
	 *
	 * @param  newRoot    the new root
	 * @param  toSanitize the path to sanitize and chroot
	 * @return            the chrooted path under the newRoot filesystem
	 */
	public static Path Chroot(Path newRoot, Path toSanitize) {
		Objects.RequireNonNull<Path>(newRoot);
		Objects.RequireNonNull<Path>(toSanitize);
		List<string> sanitized = RemoveExtraCdUps(toSanitize);
		return BuildPath(newRoot, newRoot.GetFileSystem(), sanitized);
	}

	/*
	 * Remove any extra directory ups from the Path
	 *
	 * @param  toSanitize the path to sanitize
	 * @return            the sanitized path
	 */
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

	/*
	 * Build a path from the list of path parts
	 *
	 * @param  root      the root path
	 * @param  fs        the filesystem
	 * @param  namesList the parts of the path to build
	 * @return           the built path
	 */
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

	/*
	 * Build a relative path on the filesystem fs from the path parts in the namesList
	 *
	 * @param  fs        the filesystem for the path
	 * @param  namesList the names list
	 * @return           the built path
	 */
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
