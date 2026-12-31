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

/// <summary>
/// Watches over changes for a file and re-loads them if file has changed - including if file is deleted or (re-)created
/// </summary>
public class ModifiableFileWatcher : AbstractLoggingBean {
	/// <summary>
	/// The <c>Set</c> of <c>PosixFilePermission</c> not allowed if strict permissions are enforced on key files
	/// </summary>
	[Sharpen.JavaName("STRICTLY_PROHIBITED_FILE_PERMISSION")] public static readonly Set<PosixFilePermission> StrictlyProhibitedFilePermission = Collections.UnmodifiableSet<PosixFilePermission>(EnumSet.Of<PosixFilePermission>(PosixFilePermission.GROUP_WRITE, PosixFilePermission.OTHERS_WRITE));

	protected internal readonly LinkOption[] options;

	private readonly global::Sharpen.Path file;

	private readonly AtomicReference<FileSnapshot> metadata = new AtomicReference<FileSnapshot>();

	public ModifiableFileWatcher(global::Sharpen.Path file) : this(file, IoUtils.GetLinkOptions(true)) {
	}

	public ModifiableFileWatcher(global::Sharpen.Path file, params LinkOption[] options) {
		this.file = Objects.RequireNonNull<global::Sharpen.Path>(file, "No path to watch");
		// use a clone to avoid being sensitive to changes in the passed array
		this.options = (options == null) ? IoUtils.EmptyLinkOptions : ((LinkOption[])options.Clone());
	}

	/// <summary>The watched <c>Path</c></summary>
	/// <value>The watched <c>Path</c></value>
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

	/// <returns><c>true</c> if the watched file has probably been changed</returns>
	/// <exception cref="System.IO.IOException">If failed to query file data</exception>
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

	/// <summary>
	/// Resets the state attributes used to detect changes to the initial construction values - i.e., file assumed not to
	/// exist and no known size of modify time
	/// </summary>
	public virtual void ResetReloadAttributes() {
		metadata.Set(FileSnapshot.NoFile);
	}

	/// <summary>
	/// May be called to refresh the state attributes used to detect changes e.g., file existence, size and last-modified
	/// time once re-loading is successfully completed. If the file does not exist then the attributes are reset to an
	/// &quot;unknown&quot; state.
	/// </summary>
	/// <exception cref="System.IO.IOException">If failed to access the file (if exists)</exception>
	/// <seealso cref="ModifiableFileWatcher.ResetReloadAttributes"/>
	public virtual void UpdateReloadAttributes() {
		if (Exists()) {
			metadata.CompareAndSet(null, FileSnapshot.Save(file, options));
		}
		else {
			ResetReloadAttributes();
		}
	}

	public virtual PathResource ToPathResource() {
		return ToPathResource(IoUtils.EmptyOpenOptions);
	}

	public virtual PathResource ToPathResource(params OpenOption[] options) {
		return new PathResource(Path, options);
	}

	public override string ToString() {
		return Objects.ToString(Path);
	}

	/// <summary>Checks if a path has strict permissions</summary>
	/// <param name="path">The <c>Path</c> to be checked - ignored if <c>null</c> or does not exist</param>
	/// <param name="options">The <c>LinkOption</c>s to use to query the file's permissions</param>
	/// <returns>
	/// The violated permission as <c>SimpleImmutableEntry</c> where key is a loggable message and
	///                     value is the offending object - e.g., <c>PosixFilePermission</c> or <c>String</c> for
	///                     owner. Return value is <c>null</c> if no violations detected
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to retrieve the permissions</exception>
	/// <seealso cref="ModifiableFileWatcher.StrictlyProhibitedFilePermission"/>
	/// <remarks>
	/// <list type="bullet">
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) The path may not have group or others write permissions
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// The path must be owned by current user.
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) The path may be owned by root.
	/// </para>
	/// </description></item>
	///
	/// </list>
	/// </remarks>
	public static AbstractMap.SimpleImmutableEntry<string, object> ValidateStrictConfigFilePermissions(global::Sharpen.Path path, params LinkOption[] options) {
		if ((path == null) || (!Files.Exists(path, options))) {
			return null;
		}
		Collection<PosixFilePermission> perms = IoUtils.GetPermissions(path, options);
		if (GenericUtils.IsEmpty(perms)) {
			return null;
		}
		if (OsUtils.IsUNIX()) {
			PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, StrictlyProhibitedFilePermission);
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
			expected.Add(OsUtils.RootUser);
		}
		if (!expected.Contains(owner)) {
			return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Owner violation (%s)", owner), owner);
		}
		return null;
	}
}
