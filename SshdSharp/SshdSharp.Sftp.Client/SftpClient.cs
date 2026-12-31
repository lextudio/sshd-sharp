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
namespace SshdSharp.Sftp.Client;

using Sharpen;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using BuiltinSftpClientExtensions = SshdSharp.Sftp.Client.Extensions.BuiltinSftpClientExtensions;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using INamedResource = SshdSharp.Common.INamedResource;
using IOptionalFeature = SshdSharp.Common.IOptionalFeature;
using ISftpClientExtension = SshdSharp.Sftp.Client.Extensions.ISftpClientExtension;
using ISftpClientExtensionFactory = SshdSharp.Sftp.Client.Extensions.ISftpClientExtensionFactory;
using ISubsystemClient = SshdSharp.Client.Subsystem.ISubsystemClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpHelper = SshdSharp.Sftp.Common.SftpHelper;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

[Sharpen.JavaName("SftpClient")]
public interface ISftpClient : ISubsystemClient {
	public class OpenMode : Sharpen.Enum {
		public static readonly OpenMode Read = (OpenMode)new OpenMode().Init("Read", 0);

		public static readonly OpenMode Write = (OpenMode)new OpenMode().Init("Write", 1);

		public static readonly OpenMode Append = (OpenMode)new OpenMode().Init("Append", 2);

		public static readonly OpenMode Create = (OpenMode)new OpenMode().Init("Create", 3);

		public static readonly OpenMode Truncate = (OpenMode)new OpenMode().Init("Truncate", 4);

		public static readonly OpenMode Exclusive = (OpenMode)new OpenMode().Init("Exclusive", 5);

		private static readonly OpenMode[] values_ = { Read, Write, Append, Create, Truncate, Exclusive };

		public static OpenMode[] Values() {
			return (OpenMode[])values_.Clone();
		}

		public static OpenMode ValueOf(string name) {
			return (OpenMode)Sharpen.Enum.ValueOf(typeof(OpenMode), name);
		}

		/// <summary>
		/// The <c>Set</c> of <c>OpenOption</c>-s supported by <see cref="ISftpClient.OpenMode.FromOpenOptions"/>
		/// </summary>
		[Sharpen.JavaName("SUPPORTED_OPTIONS")] public static readonly Set<OpenOption> SupportedOptions = Collections.UnmodifiableSet<OpenOption>(new HashSet<OpenOption>(Arrays.AsList<OpenOption>(StandardOpenOption.READ, StandardOpenOption.APPEND, StandardOpenOption.CREATE, StandardOpenOption.TRUNCATE_EXISTING, StandardOpenOption.WRITE, StandardOpenOption.CREATE_NEW, StandardOpenOption.SPARSE)));

		/// <summary>Converts <c>StandardOpenOption</c>-s into <see cref="ISftpClient.OpenMode"/>-s</summary>
		/// <param name="options">The original options - ignored if <c>null</c>/empty</param>
		/// <returns>A modifiable <c>Set</c> of the equivalent modes</returns>
		/// <exception cref="System.ArgumentException">If an unsupported option is requested</exception>
		/// <seealso cref="ISftpClient.OpenMode.SupportedOptions"/>
		public static Set<ISftpClient.OpenMode> FromOpenOptions<T0_>(Collection<T0_> options) where T0_ : class, OpenOption {
			if (GenericUtils.IsEmpty(options)) {
				return EnumSet.NoneOf<ISftpClient.OpenMode>(typeof(ISftpClient.OpenMode));
			}
			Set<ISftpClient.OpenMode> modes = EnumSet.NoneOf<ISftpClient.OpenMode>(typeof(ISftpClient.OpenMode));
			foreach (OpenOption option in options) {
				if ((object)option == (object)StandardOpenOption.READ) {
					modes.Add(Read);
				}
				else if ((object)option == (object)StandardOpenOption.APPEND) {
					modes.Add(Append);
				}
				else if ((object)option == (object)StandardOpenOption.CREATE) {
					modes.Add(Create);
				}
				else if ((object)option == (object)StandardOpenOption.TRUNCATE_EXISTING) {
					modes.Add(Truncate);
				}
				else if ((object)option == (object)StandardOpenOption.WRITE) {
					modes.Add(Write);
				}
				else if ((object)option == (object)StandardOpenOption.CREATE_NEW) {
					modes.Add(Create);
					modes.Add(Exclusive);
				}
				else if ((object)option == (object)StandardOpenOption.SPARSE) {
					/*
					 * As per the Javadoc:
					 *
					 * The option is ignored when the file system does not support the creation of sparse files
					 */
					continue;
				}
				else {
					throw new System.ArgumentException("Unsupported open option: " + option);
				}
			}
			return modes;
		}
	}

	public class CopyMode : Sharpen.Enum {
		public static readonly CopyMode Atomic = (CopyMode)new CopyMode().Init("Atomic", 0);

		public static readonly CopyMode Overwrite = (CopyMode)new CopyMode().Init("Overwrite", 1);

		private static readonly CopyMode[] values_ = { Atomic, Overwrite };

		public static CopyMode[] Values() {
			return (CopyMode[])values_.Clone();
		}

		public static CopyMode ValueOf(string name) {
			return (CopyMode)Sharpen.Enum.ValueOf(typeof(CopyMode), name);
		}
	}

	public class Attribute : Sharpen.Enum {
		public static readonly Attribute Size = (Attribute)new Attribute().Init("Size", 0);

		public static readonly Attribute UidGid = (Attribute)new Attribute().Init("UidGid", 1);

		public static readonly Attribute Perms = (Attribute)new Attribute().Init("Perms", 2);

		public static readonly Attribute OwnerGroup = (Attribute)new Attribute().Init("OwnerGroup", 3);

		public static readonly Attribute AccessTime = (Attribute)new Attribute().Init("AccessTime", 4);

		public static readonly Attribute ModifyTime = (Attribute)new Attribute().Init("ModifyTime", 5);

		public static readonly Attribute CreateTime = (Attribute)new Attribute().Init("CreateTime", 6);

		public static readonly Attribute Acl = (Attribute)new Attribute().Init("Acl", 7);

		public static readonly Attribute Extensions = (Attribute)new Attribute().Init("Extensions", 8);

		private static readonly Attribute[] values_ = { Size, UidGid, Perms, OwnerGroup, AccessTime, ModifyTime, CreateTime, Acl, Extensions };

		public static Attribute[] Values() {
			return (Attribute[])values_.Clone();
		}

		public static Attribute ValueOf(string name) {
			return (Attribute)Sharpen.Enum.ValueOf(typeof(Attribute), name);
		}
	}

	public class Handle {
		internal readonly string path;

		internal readonly byte[] id;

		internal Handle(string path, byte[] id) {
			// clone the original so the handle is immutable
			this.path = ValidateUtils.HasContent(path, "No remote path");
			this.id = ((byte[])ValidateUtils.CheckNotNullAndNotEmpty(id, "No handle ID").Clone());
		}

		/// <summary>The remote path represented by this handle</summary>
		/// <value>The remote path represented by this handle</value>
		public virtual string Path => path;

		public virtual int Length() {
			return id.Length;
		}

		/// <summary>
		/// A cloned instance of the identifier in order to avoid inadvertent modifications to the handle
		///         contents
		/// </summary>
		/// <value>
		/// A cloned instance of the identifier in order to avoid inadvertent modifications to the handle
		///         contents
		/// </value>
		public virtual byte[] Identifier => ((byte[])id.Clone());

		public override int GetHashCode() {
			return Arrays.HashCode(id);
		}

		public override bool Equals(object obj) {
			if (obj == null) {
				return false;
			}
			if ((object)obj == (object)this) {
				return true;
			}
			// we do not ask getClass() == obj.getClass() in order to allow for derived classes equality
			if (!(obj is ISftpClient.Handle)) {
				return false;
			}
			return Arrays.Equals(id, ((ISftpClient.Handle)obj).id);
		}

		public override string ToString() {
			return Path + ": " + BufferUtils.ToHex(BufferUtils.EmptyHexSeparator, id);
		}
	}

	// CHECKSTYLE:OFF
	public abstract class CloseableHandle : ISftpClient.Handle, global::Sharpen.Channel {
		protected internal CloseableHandle(string path, byte[] id) : base(path, id) {
		}

		public abstract void Close();

		public abstract bool IsOpen();
	}

	// CHECKSTYLE:ON
	public class Attributes {
		internal Set<ISftpClient.Attribute> flags = EnumSet.NoneOf<ISftpClient.Attribute>(typeof(ISftpClient.Attribute));

		internal int type = SftpConstants.SshFilexferTypeUnknown;

		internal int perms;

		internal int uid;

		internal int gid;

		internal string owner;

		internal string group;

		internal long size;

		internal FileTime accessTime;

		internal FileTime createTime;

		internal FileTime modifyTime;

		internal List<AclEntry> acl;

		internal Map<string, byte[]> extensions = Collections.EmptyMap<string, byte[]>();

		internal string longName;

		public Attributes() {
		}

		public virtual Set<ISftpClient.Attribute> Flags => flags;

		public virtual ISftpClient.Attributes AddFlag(ISftpClient.Attribute flag) {
			flags.Add(flag);
			return this;
		}

		public virtual ISftpClient.Attributes RemoveFlag(ISftpClient.Attribute flag) {
			flags.Remove(flag);
			return this;
		}

		public virtual int Type {
			get {
				return type;
			}
			set {
				this.type = value;
			}
		}

		public virtual long GetSize() {
			return size;
		}

		public virtual ISftpClient.Attributes Size(long size) {
			SetSize(size);
			return this;
		}

		public virtual void SetSize(long size) {
			this.size = size;
			AddFlag(ISftpClient.Attribute.Size);
		}

		public virtual string GetOwner() {
			return owner;
		}

		public virtual ISftpClient.Attributes Owner(string owner) {
			SetOwner(owner);
			return this;
		}

		public virtual void SetOwner(string owner) {
			this.owner = owner;
			/*
			 * According to https://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-13.txt
			 * section 7.5
			 *
			 * If either the owner or group field is zero length, the field should be considered absent, and no change
			 * should be made to that specific field during a modification operation.
			 */
			if (GenericUtils.IsEmpty(Strings.Chars(owner))) {
				RemoveFlag(ISftpClient.Attribute.OwnerGroup);
			}
			else {
				AddFlag(ISftpClient.Attribute.OwnerGroup);
			}
		}

		public virtual string GetGroup() {
			return group;
		}

		public virtual ISftpClient.Attributes Group(string group) {
			SetGroup(group);
			return this;
		}

		public virtual void SetGroup(string group) {
			this.group = group;
			/*
			 * According to https://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-13.txt
			 * section 7.5
			 *
			 * If either the owner or group field is zero length, the field should be considered absent, and no change
			 * should be made to that specific field during a modification operation.
			 */
			if (GenericUtils.IsEmpty(Strings.Chars(group))) {
				RemoveFlag(ISftpClient.Attribute.OwnerGroup);
			}
			else {
				AddFlag(ISftpClient.Attribute.OwnerGroup);
			}
		}

		public virtual int UserId => uid;

		public virtual int GroupId => gid;

		public virtual ISftpClient.Attributes Owner(int uid, int gid) {
			this.uid = uid;
			this.gid = gid;
			AddFlag(ISftpClient.Attribute.UidGid);
			return this;
		}

		public virtual int Permissions {
			get {
				return perms;
			}
			set {
				this.perms = value;
				AddFlag(ISftpClient.Attribute.Perms);
			}
		}

		public virtual ISftpClient.Attributes Perms(int perms) {
			Permissions = perms;
			return this;
		}

		public virtual FileTime GetAccessTime() {
			return accessTime;
		}

		public virtual ISftpClient.Attributes AccessTime(long atime) {
			return AccessTime(atime, TimeUnit.SECONDS);
		}

		public virtual ISftpClient.Attributes AccessTime(long atime, TimeUnit unit) {
			return AccessTime(FileTime.From(atime, unit));
		}

		public virtual ISftpClient.Attributes AccessTime(FileTime atime) {
			SetAccessTime(atime);
			return this;
		}

		public virtual void SetAccessTime(FileTime atime) {
			accessTime = Objects.RequireNonNull<FileTime>(atime, "No access time");
			AddFlag(ISftpClient.Attribute.AccessTime);
		}

		public virtual FileTime GetCreateTime() {
			return createTime;
		}

		public virtual ISftpClient.Attributes CreateTime(long ctime) {
			return CreateTime(ctime, TimeUnit.SECONDS);
		}

		public virtual ISftpClient.Attributes CreateTime(long ctime, TimeUnit unit) {
			return CreateTime(FileTime.From(ctime, unit));
		}

		public virtual ISftpClient.Attributes CreateTime(FileTime ctime) {
			SetCreateTime(ctime);
			return this;
		}

		public virtual void SetCreateTime(FileTime ctime) {
			createTime = Objects.RequireNonNull<FileTime>(ctime, "No create time");
			AddFlag(ISftpClient.Attribute.CreateTime);
		}

		public virtual FileTime GetModifyTime() {
			return modifyTime;
		}

		public virtual ISftpClient.Attributes ModifyTime(long mtime) {
			return ModifyTime(mtime, TimeUnit.SECONDS);
		}

		public virtual ISftpClient.Attributes ModifyTime(long mtime, TimeUnit unit) {
			return ModifyTime(FileTime.From(mtime, unit));
		}

		public virtual ISftpClient.Attributes ModifyTime(FileTime mtime) {
			SetModifyTime(mtime);
			return this;
		}

		public virtual void SetModifyTime(FileTime mtime) {
			modifyTime = Objects.RequireNonNull<FileTime>(mtime, "No modify time");
			AddFlag(ISftpClient.Attribute.ModifyTime);
		}

		public virtual List<AclEntry> GetAcl() {
			return acl;
		}

		public virtual ISftpClient.Attributes Acl(List<AclEntry> acl) {
			SetAcl(acl);
			return this;
		}

		public virtual void SetAcl(List<AclEntry> acl) {
			this.acl = Objects.RequireNonNull<List<AclEntry>>(acl, "No ACLs");
			AddFlag(ISftpClient.Attribute.Acl);
		}

		public virtual Map<string, byte[]> GetExtensions() {
			return extensions;
		}

		public virtual ISftpClient.Attributes Extensions(Map<string, byte[]> extensions) {
			SetExtensions(extensions);
			return this;
		}

		public virtual void SetStringExtensions(Map<string, string> extensions) {
			SetExtensions(SftpHelper.ToBinaryExtensions(extensions));
		}

		public virtual void SetExtensions(Map<string, byte[]> extensions) {
			this.extensions = Objects.RequireNonNull<Map<string, byte[]>>(extensions, "No extensions");
			AddFlag(ISftpClient.Attribute.Extensions);
		}

		public virtual bool IsRegularFile => (Permissions & SftpConstants.SIfmt) == SftpConstants.SIfreg;

		public virtual bool IsDirectory => (Permissions & SftpConstants.SIfmt) == SftpConstants.SIfdir;

		public virtual bool IsSymbolicLink => (Permissions & SftpConstants.SIfmt) == SftpConstants.SIflnk;

		public virtual bool IsOther => !IsRegularFile && !IsDirectory && !IsSymbolicLink;

		public virtual string LongName() {
			return longName;
		}

		public virtual void SetLongName(string longName) {
			this.longName = longName;
		}

		public override string ToString() {
			return "type=" + Type + ";size=" + GetSize() + ";uid=" + UserId + ";gid=" + GroupId + ";perms=0x" + Integer.ToHexString(Permissions) + ";flags=" + Flags + ";owner=" + GetOwner() + ";group=" + GetGroup() + ";aTime=" + GetAccessTime() + ";cTime=" + GetCreateTime() + ";mTime=" + GetModifyTime() + ";longName=" + longName + ";extensions=" + GetExtensions().KeySet();
		}
	}

	public class DirEntry {
		[Sharpen.JavaName("BY_CASE_SENSITIVE_FILENAME")] public static readonly Comparator<ISftpClient.DirEntry> ByCaseSensitiveFilename = new ComparatorLambda<ISftpClient.DirEntry>((e1, e2) => {
			if (global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<ISftpClient.DirEntry>(e1, e2)) {
				return 0;
			}
			else if (e1 == null) {
				return 1;
			}
			else if (e2 == null) {
				return -1;
			}
			else {
				return GenericUtils.SafeCompare(e1.Filename, e2.Filename, true);
			}
		});

		[Sharpen.JavaName("BY_CASE_INSENSITIVE_FILENAME")] public static readonly Comparator<ISftpClient.DirEntry> ByCaseInsensitiveFilename = new ComparatorLambda<ISftpClient.DirEntry>((e1, e2) => {
			if (global::SshdSharp.Common.Util.Functors.IUnaryEquator.IsSameReference<ISftpClient.DirEntry>(e1, e2)) {
				return 0;
			}
			else if (e1 == null) {
				return 1;
			}
			else if (e2 == null) {
				return -1;
			}
			else {
				return GenericUtils.SafeCompare(e1.Filename, e2.Filename, false);
			}
		});

		internal readonly string filename;

		internal readonly string longFilename;

		internal readonly ISftpClient.Attributes attributes;

		public DirEntry(ISftpClient.DirEntry other) : this(other.Filename, other.LongFilename, other.Attributes) {
		}

		public DirEntry(string filename, string longFilename, ISftpClient.Attributes attributes) {
			this.filename = filename;
			this.longFilename = longFilename;
			this.attributes = attributes;
		}

		public virtual string Filename => filename;

		public virtual string LongFilename => longFilename;

		public virtual ISftpClient.Attributes Attributes => attributes;

		public override string ToString() {
			return Filename + "[" + LongFilename + "]: " + Attributes;
		}
	}

	[Sharpen.JavaName("EMPTY_DIR_ENTRIES")] public static readonly ISftpClient.DirEntry[] EmptyDirEntries = new ISftpClient.DirEntry[0];

	// default values used if none specified
	[Sharpen.JavaName("MIN_BUFFER_SIZE")] public const int MinBufferSize = 256;

	[Sharpen.JavaName("MIN_READ_BUFFER_SIZE")] public const int MinReadBufferSize = ISftpClient.MinBufferSize;

	[Sharpen.JavaName("MIN_WRITE_BUFFER_SIZE")] public const int MinWriteBufferSize = ISftpClient.MinBufferSize;

	[Sharpen.JavaName("IO_BUFFER_SIZE")] public const int IoBufferSize = 32 * 1024;

	/// <summary>Default modes for opening a channel if no specific modes specified</summary>
	[Sharpen.JavaName("DEFAULT_CHANNEL_MODES")] public static readonly Set<ISftpClient.OpenMode> DefaultChannelModes = Collections.UnmodifiableSet<ISftpClient.OpenMode>(EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Read, ISftpClient.OpenMode.Write));

	/// <summary>The negotiated SFTP protocol version</summary>
	/// <value>The negotiated SFTP protocol version</value>
	int Version { get; }

	string Name => SftpConstants.SftpSubsystemName;

	/// <summary>The (never <c>null</c>) <c>Charset</c> used to decode referenced files/folders names</summary>
	/// <value>The (never <c>null</c>) <c>Charset</c> used to decode referenced files/folders names</value>
	/// <seealso cref="SftpModuleProperties.NameDecodingCharset"/>
	Charset NameDecodingCharset { get; set; }

	/// <summary>
	/// An (unmodifiable) <c>NavigableMap</c> of the reported server extensions. where key=extension name (case
	///         insensitive)
	/// </summary>
	/// <value>
	/// An (unmodifiable) <c>NavigableMap</c> of the reported server extensions. where key=extension name (case
	///         insensitive)
	/// </value>
	NavigableMap<string, byte[]> ServerExtensions { get; }

	bool IsClosing { get; }

	//
	// Low level API
	//
	/// <summary>Opens a remote file for read</summary>
	/// <param name="path">The remote path</param>
	/// <returns>The file's <see cref="ISftpClient.CloseableHandle"/></returns>
	/// <exception cref="System.IO.IOException">If failed to open the remote file</exception>
	/// <seealso cref="ISftpClient.Open"/>
	ISftpClient.CloseableHandle Open(string path) {
		return Open(path, Collections.EmptySet<ISftpClient.OpenMode>());
	}

	/// <summary>Opens a remote file with the specified mode(s)</summary>
	/// <param name="path">The remote path</param>
	/// <param name="options">The desired mode - if none specified then <see cref="ISftpClient.OpenMode.Read"/> is assumed</param>
	/// <returns>The file's <see cref="ISftpClient.CloseableHandle"/></returns>
	/// <exception cref="System.IO.IOException">If failed to open the remote file</exception>
	/// <seealso cref="ISftpClient.Open"/>
	ISftpClient.CloseableHandle Open(string path, params ISftpClient.OpenMode[] options) {
		return Open(path, GenericUtils.Of<ISftpClient.OpenMode>(options));
	}

	/// <summary>Opens a remote file with the specified mode(s)</summary>
	/// <param name="path">The remote path</param>
	/// <param name="options">The desired mode - if none specified then <see cref="ISftpClient.OpenMode.Read"/> is assumed</param>
	/// <returns>The file's <see cref="ISftpClient.CloseableHandle"/></returns>
	/// <exception cref="System.IO.IOException">If failed to open the remote file</exception>
	ISftpClient.CloseableHandle Open(string path, Collection<ISftpClient.OpenMode> options);

	/// <summary>Close the handle obtained from one of the <c>open</c> methods</summary>
	/// <param name="handle">The <c>Handle</c> to close</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void Close(ISftpClient.Handle handle);

	/// <param name="path">The remote path to remove</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void Remove(string path);

	void Rename(string oldPath, string newPath) {
		Rename(oldPath, newPath, Collections.EmptySet<ISftpClient.CopyMode>());
	}

	void Rename(string oldPath, string newPath, params ISftpClient.CopyMode[] options) {
		Rename(oldPath, newPath, GenericUtils.Of<ISftpClient.CopyMode>(options));
	}

	void Rename(string oldPath, string newPath, Collection<ISftpClient.CopyMode> options);

	/// <summary>Reads data from the open (file) handle</summary>
	/// <param name="handle">The file <see cref="ISftpClient.Handle"/> to read from</param>
	/// <param name="fileOffset">The file offset to read from</param>
	/// <param name="dst">The destination buffer</param>
	/// <returns>Number of read bytes - <c>-1</c> if EOF reached</returns>
	/// <exception cref="System.IO.IOException">If failed to read the data</exception>
	/// <seealso cref="ISftpClient.Read"/>
	int Read(ISftpClient.Handle handle, long fileOffset, byte[] dst) {
		return Read(handle, fileOffset, dst, null);
	}

	/// <summary>Reads data from the open (file) handle</summary>
	/// <param name="handle">The file <see cref="ISftpClient.Handle"/> to read from</param>
	/// <param name="fileOffset">The file offset to read from</param>
	/// <param name="dst">The destination buffer</param>
	/// <param name="eofSignalled">
	/// If not <c>null</c> then upon return holds a value indicating whether EOF was reached due to
	///                      the read. If <c>null</c> indicator value then this indication is not available
	/// </param>
	/// <returns>Number of read bytes - <c>-1</c> if EOF reached</returns>
	/// <exception cref="System.IO.IOException">If failed to read the data</exception>
	/// <seealso cref="ISftpClient.Read"/>
	int Read(ISftpClient.Handle handle, long fileOffset, byte[] dst, AtomicReference<bool?> eofSignalled) {
		return Read(handle, fileOffset, dst, 0, dst.Length, eofSignalled);
	}

	int Read(ISftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len) {
		return Read(handle, fileOffset, dst, dstOffset, len, null);
	}

	/// <summary>Reads data from the open (file) handle</summary>
	/// <param name="handle">The file <see cref="ISftpClient.Handle"/> to read from</param>
	/// <param name="fileOffset">The file offset to read from</param>
	/// <param name="dst">The destination buffer</param>
	/// <param name="dstOffset">Offset in destination buffer to place the read data</param>
	/// <param name="len">Available destination buffer size to read</param>
	/// <param name="eofSignalled">
	/// If not <c>null</c> then upon return holds a value indicating whether EOF was reached due to
	///                      the read. If <c>null</c> indicator value then this indication is not available
	/// </param>
	/// <returns>Number of read bytes - <c>-1</c> if EOF reached</returns>
	/// <exception cref="System.IO.IOException">If failed to read the data</exception>
	int Read(ISftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len, AtomicReference<bool?> eofSignalled);

	void Write(ISftpClient.Handle handle, long fileOffset, byte[] src) {
		Write(handle, fileOffset, src, 0, src.Length);
	}

	/// <summary>Write data to (open) file handle</summary>
	/// <param name="handle">The file <see cref="ISftpClient.Handle"/></param>
	/// <param name="fileOffset">Zero-based offset to write in file</param>
	/// <param name="src">Data buffer</param>
	/// <param name="srcOffset">Offset of valid data in buffer</param>
	/// <param name="len">Number of bytes to write</param>
	/// <exception cref="System.IO.IOException">If failed to write the data</exception>
	void Write(ISftpClient.Handle handle, long fileOffset, byte[] src, int srcOffset, int len);

	/// <summary>Create remote directory</summary>
	/// <param name="path">Remote directory path</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void Mkdir(string path);

	/// <summary>Remove remote directory</summary>
	/// <param name="path">Remote directory path</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void Rmdir(string path);

	/// <summary>Obtain a handle for a directory</summary>
	/// <param name="path">Remote directory path</param>
	/// <returns>The associated directory <see cref="ISftpClient.Handle"/></returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	ISftpClient.CloseableHandle OpenDir(string path);

	/// <param name="handle">Directory <see cref="ISftpClient.Handle"/> to read from</param>
	/// <returns>
	/// A <c>List</c> of entries - <c>null</c> to indicate no more entries Note: the list
	///                     may be incomplete since the client and server have some internal imposed limit on the
	///                     number of entries they can process. Therefore several calls to this method may be required
	///                     (until <c>null</c>). In order to iterate over all the entries use <see cref="ISftpClient.ReadDir"/>
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the remote site</exception>
	List<ISftpClient.DirEntry> ReadDir(ISftpClient.Handle handle) {
		return ReadDir(handle, null);
	}

	/// <param name="handle">Directory <see cref="ISftpClient.Handle"/> to read from</param>
	/// <returns>A <c>List</c> of entries - <c>null</c> to indicate no more entries</returns>
	/// <param name="eolIndicator">
	/// An indicator that can be used to get information whether end of list has been reached -
	///                      ignored if <c>null</c>. Upon return, set value indicates whether all entries have been
	///                      exhausted - a <c>null</c> value means that this information cannot be provided and another
	///                      call to <c>readDir</c> is necessary in order to verify that no more entries are pending
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to access the remote site</exception>
	List<ISftpClient.DirEntry> ReadDir(ISftpClient.Handle handle, AtomicReference<bool?> eolIndicator);

	/// <param name="handle">A directory <see cref="ISftpClient.Handle"/></param>
	/// <returns>
	/// An <c>Iterable</c> that can be used to iterate over all the directory entries (like
	///                     <see cref="ISftpClient.ReadDir"/>). Note: the iterable instance is not re-usable - i.e., files
	///                     can be iterated only once
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the directory</exception>
	Iterable<ISftpClient.DirEntry> ListDir(ISftpClient.Handle handle);

	/// <summary>The effective &quot;normalized&quot; remote path</summary>
	/// <param name="path">
	/// The requested path - may be relative, and/or contain dots - e.g., &quot;.&quot;,
	///                     &quot;..&quot;, &quot;./foo&quot;, &quot;../bar&quot;
	/// </param>
	/// <returns>The effective &quot;normalized&quot; remote path</returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	string CanonicalPath(string path);

	/// <summary>Retrieve remote path meta-data - follow symbolic links if encountered</summary>
	/// <param name="path">The remote path</param>
	/// <returns>The associated <see cref="ISftpClient.Attributes"/></returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	ISftpClient.Attributes Stat(string path);

	/// <summary>Retrieve remote path meta-data - do not follow symbolic links</summary>
	/// <param name="path">The remote path</param>
	/// <returns>The associated <see cref="ISftpClient.Attributes"/></returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	ISftpClient.Attributes Lstat(string path);

	/// <summary>Retrieve file/directory handle meta-data</summary>
	/// <param name="handle">The <see cref="ISftpClient.Handle"/> obtained via one of the <c>open</c> calls</param>
	/// <returns>The associated <see cref="ISftpClient.Attributes"/></returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	ISftpClient.Attributes Stat(ISftpClient.Handle handle);

	/// <summary>Update remote node meta-data</summary>
	/// <param name="path">The remote path</param>
	/// <param name="attributes">The <see cref="ISftpClient.Attributes"/> to update</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void SetStat(string path, ISftpClient.Attributes attributes);

	/// <summary>Update remote node meta-data</summary>
	/// <param name="handle">The <see cref="ISftpClient.Handle"/> obtained via one of the <c>open</c> calls</param>
	/// <param name="attributes">The <see cref="ISftpClient.Attributes"/> to update</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void SetStat(ISftpClient.Handle handle, ISftpClient.Attributes attributes);

	/// <summary>Retrieve target of a link</summary>
	/// <param name="path">Remote path that represents a link</param>
	/// <returns>The link target</returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	string ReadLink(string path);

	/// <summary>Create symbolic link</summary>
	/// <param name="linkPath">The link location</param>
	/// <param name="targetPath">The referenced target by the link</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	/// <seealso cref="ISftpClient.Link"/>
	void SymLink(string linkPath, string targetPath) {
		Link(linkPath, targetPath, true);
	}

	/// <summary>Create a link</summary>
	/// <param name="linkPath">The link location</param>
	/// <param name="targetPath">The referenced target by the link</param>
	/// <param name="symbolic">If <c>true</c> then make this a symbolic link, otherwise a hard one</param>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	void Link(string linkPath, string targetPath, bool symbolic);

	// see SSH_FXP_BLOCK / SSH_FXP_UNBLOCK for byte range locks
	void Lock(ISftpClient.Handle handle, long offset, long length, int mask);

	void Unlock(ISftpClient.Handle handle, long offset, long length);

	/// <param name="path">The remote directory path</param>
	/// <returns>
	/// An <c>Iterable</c> that can be used to iterate over all the directory entries (unlike
	///                     <see cref="ISftpClient.ReadDir"/>)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the remote site</exception>
	/// <seealso cref="ISftpClient.ReadDir"/>
	Iterable<ISftpClient.DirEntry> ReadDir(string path);

	/// <summary>Reads all entries available for a directory</summary>
	/// <param name="path">Remote directory path</param>
	/// <returns>A <c>Collection</c> of all the entries in the remote directory</returns>
	/// <exception cref="System.IO.IOException">If failed to retrieve the entries</exception>
	/// <seealso cref="ISftpClient.ReadDir"/>
	Collection<ISftpClient.DirEntry> ReadEntries(string path) {
		Iterable<ISftpClient.DirEntry> iter = ReadDir(path);
		Collection<ISftpClient.DirEntry> entries = new LinkedList<ISftpClient.DirEntry>();
		foreach (ISftpClient.DirEntry d in iter) {
			entries.Add(d);
		}
		return entries;
	}

	InputStream Read(string path) {
		return Read(path, 0);
	}

	InputStream Read(string path, int bufferSize) {
		return Read(path, bufferSize, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Read));
	}

	InputStream Read(string path, params ISftpClient.OpenMode[] mode) {
		return Read(path, 0, mode);
	}

	InputStream Read(string path, int bufferSize, params ISftpClient.OpenMode[] mode) {
		return Read(path, bufferSize, GenericUtils.Of<ISftpClient.OpenMode>(mode));
	}

	InputStream Read(string path, Collection<ISftpClient.OpenMode> mode) {
		return Read(path, 0, mode);
	}

	/// <summary>Read a remote file's data via an input stream</summary>
	/// <param name="path">The remote file path</param>
	/// <param name="bufferSize">The internal read buffer size</param>
	/// <param name="mode">The remote file <see cref="ISftpClient.OpenMode"/>s</param>
	/// <returns>An <c>InputStream</c> for reading the remote file data</returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	InputStream Read(string path, int bufferSize, Collection<ISftpClient.OpenMode> mode);

	OutputStream Write(string path) {
		return Write(path, 0);
	}

	OutputStream Write(string path, int bufferSize) {
		return Write(path, bufferSize, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Write, ISftpClient.OpenMode.Create, ISftpClient.OpenMode.Truncate));
	}

	OutputStream Write(string path, params ISftpClient.OpenMode[] mode) {
		return Write(path, 0, mode);
	}

	OutputStream Write(string path, int bufferSize, params ISftpClient.OpenMode[] mode) {
		return Write(path, bufferSize, GenericUtils.Of<ISftpClient.OpenMode>(mode));
	}

	OutputStream Write(string path, Collection<ISftpClient.OpenMode> mode) {
		return Write(path, 0, mode);
	}

	/// <summary>Write to a remote file via an output stream</summary>
	/// <param name="path">The remote file path</param>
	/// <param name="bufferSize">The internal write buffer size</param>
	/// <param name="mode">The remote file <see cref="ISftpClient.OpenMode"/>s</param>
	/// <returns>An <c>OutputStream</c> for writing the data</returns>
	/// <exception cref="System.IO.IOException">If failed to execute</exception>
	OutputStream Write(string path, int bufferSize, Collection<ISftpClient.OpenMode> mode);

	void Put(Path localFile, string path) {
		Put(localFile, 0, path, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Write, ISftpClient.OpenMode.Create, ISftpClient.OpenMode.Truncate));
	}

	void Put(InputStream stream, string path) {
		Put(stream, 0, path, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Write, ISftpClient.OpenMode.Create, ISftpClient.OpenMode.Truncate));
	}

	void Put(Path localFile, int bufferSize, string path) {
		Put(localFile, bufferSize, path, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Write, ISftpClient.OpenMode.Create, ISftpClient.OpenMode.Truncate));
	}

	void Put(InputStream stream, int bufferSize, string path) {
		Put(stream, bufferSize, path, EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Write, ISftpClient.OpenMode.Create, ISftpClient.OpenMode.Truncate));
	}

	void Put(Path localFile, string path, params ISftpClient.OpenMode[] modes) {
		Put(localFile, 0, path, GenericUtils.Of<ISftpClient.OpenMode>(modes));
	}

	void Put(InputStream stream, string path, params ISftpClient.OpenMode[] modes) {
		Put(stream, 0, path, GenericUtils.Of<ISftpClient.OpenMode>(modes));
	}

	void Put(Path localFile, int bufferSize, string path, params ISftpClient.OpenMode[] modes) {
		Put(localFile, bufferSize, path, GenericUtils.Of<ISftpClient.OpenMode>(modes));
	}

	void Put(InputStream stream, int bufferSize, string path, params ISftpClient.OpenMode[] modes) {
		Put(stream, bufferSize, path, GenericUtils.Of<ISftpClient.OpenMode>(modes));
	}

	void Put(Path localFile, string path, Collection<ISftpClient.OpenMode> modes) {
		Put(localFile, 0, path, modes);
	}

	void Put(InputStream stream, string path, Collection<ISftpClient.OpenMode> modes) {
		Put(stream, 0, path, modes);
	}

	/// <summary>Uploads a local file to a remote file.</summary>
	/// <param name="localFile"><c>Path</c> of the local file to upload</param>
	/// <param name="bufferSize">
	/// SFTP packet size; i.e., amount of data to send in a single SFTP request. Most servers have a
	///                     limit of 256kB. If zero, a default buffer size is chosen depending on the peer's channel
	///                     packet size; so typically about 32kB.
	/// </param>
	/// <param name="path">The remote file path</param>
	/// <param name="modes">The remote file <see cref="ISftpClient.OpenMode"/>s</param>
	/// <exception cref="System.IO.IOException">if data cannot be read, or cannot be written</exception>
	void Put(Path localFile, int bufferSize, string path, Collection<ISftpClient.OpenMode> modes) {
		using (InputStream @in = Files.NewInputStream(localFile))
		{
			Put(@in, bufferSize, path, modes);
		}
	}

	/// <summary>Write data from an <c>InputStream</c> to a remote file.</summary>
	/// <param name="stream"><c>InputStream</c> to read from</param>
	/// <param name="bufferSize">
	/// SFTP packet size; i.e., amount of data to send in a single SFTP request. Most servers have a
	///                     limit of 256kB. If zero, a default buffer size is chosen depending on the peer's channel
	///                     packet size; so typically about 32kB.
	/// </param>
	/// <param name="path">The remote file path</param>
	/// <param name="modes">The remote file <see cref="ISftpClient.OpenMode"/>s</param>
	/// <exception cref="System.IO.IOException">if data cannot be read, or cannot be written</exception>
	void Put(InputStream stream, int bufferSize, string path, Collection<ISftpClient.OpenMode> modes);

	/// <typeparam name="E">The generic extension type</typeparam>
	/// <param name="extensionType">The extension type</param>
	/// <returns>
	/// The extension instance - Note: it is up to the caller to invoke
	///                       <see cref="IOptionalFeature.IsSupported"/> - <c>null</c> if this extension type is not
	///                       implemented by the client
	/// </returns>
	/// <seealso cref="ISftpClient.ServerExtensions"/>
	E GetExtension<E>(System.Type extensionType) where E : ISftpClientExtension {
		object instance = GetExtension(BuiltinSftpClientExtensions.FromType(extensionType));
		if (instance == null) {
			return default;
		}
		else {
			return ((E)extensionType.Cast(instance));
		}
	}

	/// <param name="extensionName">The extension name</param>
	/// <returns>
	/// The extension instance - Note: it is up to the caller to invoke
	///                       <see cref="IOptionalFeature.IsSupported"/> - <c>null</c> if this extension type is not
	///                       implemented by the client
	/// </returns>
	/// <seealso cref="ISftpClient.ServerExtensions"/>
	ISftpClientExtension GetExtension(string extensionName) {
		return GetExtension(BuiltinSftpClientExtensions.FromName(extensionName));
	}

	/// <param name="factory">The <see cref="ISftpClientExtensionFactory"/> instance to use - ignored if <c>null</c></param>
	/// <returns>
	/// The extension instance - Note: it is up to the caller to invoke
	///                 <see cref="IOptionalFeature.IsSupported"/> - <c>null</c> if this extension type is not
	///                 implemented by the client
	/// </returns>
	ISftpClientExtension GetExtension(ISftpClientExtensionFactory factory);

	string INamedResource.Name => Name;
}
