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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;

/*
 * Watches over changes for a file and re-loads them if file has changed - including if file is deleted or (re-)created
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ModifiableFileWatcher : AbstractLoggingBean {
	/*
	 * The {@link Set} of {@link PosixFilePermission} <U>not</U> allowed if strict permissions are enforced on key files
	 */
	public static readonly Set<PosixFilePermission> STRICTLY_PROHIBITED_FILE_PERMISSION = Collections.UnmodifiableSet<PosixFilePermission>(EnumSet.Of<PosixFilePermission>(PosixFilePermission.GROUP_WRITE, PosixFilePermission.OTHERS_WRITE));

	protected internal readonly LinkOption[] options;

	private readonly global::Sharpen.Path file;

	private readonly AtomicReference<FileSnapshot> metadata = new AtomicReference<FileSnapshot>();

	public ModifiableFileWatcher(global::Sharpen.Path file) : this(file, IoUtils.GetLinkOptions(true)) {
	}

	public ModifiableFileWatcher(global::Sharpen.Path file, params LinkOption[] options) {
		this.file = Objects.RequireNonNull<global::Sharpen.Path>(file, "No path to watch");
		// use a clone to avoid being sensitive to changes in the passed array
		this.options = (options == null) ? IoUtils.EMPTY_LINK_OPTIONS : ((LinkOption[])options.Clone());
	}

	/*
	 * @return The watched {@link Path}
	 */
	public global::Sharpen.Path Path => file;

	public bool Exists() {
		return Files.Exists(Path, options);
	}

	public long Size() {
		if (Exists()) {
			return Files.Size(Path);
		}
		else {
			return -1L;
		}
	}

	public FileTime LastModified() {
		if (Exists()) {
			BasicFileAttributes attrs = Files.ReadAttributes<BasicFileAttributes>(Path, typeof(BasicFileAttributes), options);
			return attrs.LastModifiedTime();
		}
		else {
			return null;
		}
	}

	/*
	 * @return             {@code true} if the watched file has probably been changed
	 * @throws IOException If failed to query file data
	 */
	public virtual bool CheckReloadRequired() {
		FileSnapshot old = metadata.Get();
		if (old == null) {
			metadata.Set(FileSnapshot.Save(file, options));
			return true;
		}
		FileSnapshot current = old.Reload(file, options);
		metadata.Set(current);
		return old != current;
	}

	/*
	 * Resets the state attributes used to detect changes to the initial construction values - i.e., file assumed not to
	 * exist and no known size of modify time
	 */
	public virtual void ResetReloadAttributes() {
		metadata.Set(FileSnapshot.NO_FILE);
	}

	/*
	 * May be called to refresh the state attributes used to detect changes e.g., file existence, size and last-modified
	 * time once re-loading is successfully completed. If the file does not exist then the attributes are reset to an
	 * &quot;unknown&quot; state.
	 *
	 * @throws IOException If failed to access the file (if exists)
	 * @see                #resetReloadAttributes()
	 */
	public virtual void UpdateReloadAttributes() {
		if (Exists()) {
			metadata.CompareAndSet(null, FileSnapshot.Save(file, options));
		}
		else {
			ResetReloadAttributes();
		}
	}

	public virtual PathResource ToPathResource() {
		return ToPathResource(IoUtils.EMPTY_OPEN_OPTIONS);
	}

	public virtual PathResource ToPathResource(params OpenOption[] options) {
		return new PathResource(Path, options);
	}

	public override string ToString() {
		return Objects.ToString(Path);
	}

	/*
	 * <P>
	 * Checks if a path has strict permissions
	 * </P>
	 * <UL>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) The path may not have group or others write permissions
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * The path must be owned by current user.
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) The path may be owned by root.
	 * </P>
	 * </LI>
	 *
	 * </UL>
	 *
	 * @param  path        The {@link Path} to be checked - ignored if {@code null} or does not exist
	 * @param  options     The {@link LinkOption}s to use to query the file's permissions
	 * @return             The violated permission as {@link SimpleImmutableEntry} where key is a loggable message and
	 *                     value is the offending object - e.g., {@link PosixFilePermission} or {@link String} for
	 *                     owner. Return value is {@code null} if no violations detected
	 * @throws IOException If failed to retrieve the permissions
	 * @see                #STRICTLY_PROHIBITED_FILE_PERMISSION
	 */
	public static AbstractMap.SimpleImmutableEntry<string, object> ValidateStrictConfigFilePermissions(global::Sharpen.Path path, params LinkOption[] options) {
		if ((path == null) || (!Files.Exists(path, options))) {
			return null;
		}
		Collection<PosixFilePermission> perms = IoUtils.GetPermissions(path, options);
		if (GenericUtils.IsEmpty(perms)) {
			return null;
		}
		if (OsUtils.IsUNIX()) {
			PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, STRICTLY_PROHIBITED_FILE_PERMISSION);
			if (p != null) {
				return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Permissions violation (%s)", p), p);
			}
		}
		string owner = IoUtils.GetFileOwner(path, options);
		if (GenericUtils.IsEmpty(Strings.Chars(owner))) {
			// we cannot get owner
			// general issue: jvm does not support permissions
			// security issue: specific filesystem does not support permissions
			return null;
		}
		string current = OsUtils.GetCurrentUser();
		Set<string> expected = new HashSet<string>();
		expected.Add(current);
		if (OsUtils.IsUNIX()) {
			// Windows "Administrator" was considered however in Windows most likely a group is used.
			expected.Add(OsUtils.ROOT_USER);
		}
		if (!expected.Contains(owner)) {
			return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Owner violation (%s)", owner), owner);
		}
		return null;
	}
}
