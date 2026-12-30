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
using NamedResource = SshdSharp.Common.NamedResource;
using SftpClientExtension = SshdSharp.Sftp.Client.Extensions.SftpClientExtension;
using SftpClientExtensionFactory = SshdSharp.Sftp.Client.Extensions.SftpClientExtensionFactory;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpHelper = SshdSharp.Sftp.Common.SftpHelper;
using SubsystemClient = SshdSharp.Client.Subsystem.SubsystemClient;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="http://mina.apache.org">Apache MINA Project</a>
 */
public interface SftpClient : SubsystemClient {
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

		/*
		 * The {@link Set} of {@link OpenOption}-s supported by {@link #fromOpenOptions(Collection)}
		 */
		public static readonly Set<OpenOption> SUPPORTED_OPTIONS = Collections.UnmodifiableSet<OpenOption>(new HashSet<OpenOption>(Arrays.AsList<OpenOption>(StandardOpenOption.READ, StandardOpenOption.APPEND, StandardOpenOption.CREATE, StandardOpenOption.TRUNCATE_EXISTING, StandardOpenOption.WRITE, StandardOpenOption.CREATE_NEW, StandardOpenOption.SPARSE)));

		/*
		 * Converts {@link StandardOpenOption}-s into {@link OpenMode}-s
		 *
		 * @param  options                  The original options - ignored if {@code null}/empty
		 * @return                          A modifiable {@link Set} of the equivalent modes
		 * @throws IllegalArgumentException If an unsupported option is requested
		 * @see                             #SUPPORTED_OPTIONS
		 */
		public static Set<SftpClient.OpenMode> FromOpenOptions<T0_>(Collection<T0_> options) where T0_ : class, OpenOption {
			if (GenericUtils.IsEmpty(options)) {
				return EnumSet.NoneOf<SftpClient.OpenMode>(typeof(SftpClient.OpenMode));
			}
			Set<SftpClient.OpenMode> modes = EnumSet.NoneOf<SftpClient.OpenMode>(typeof(SftpClient.OpenMode));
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

		/*
		 * @return The remote path represented by this handle
		 */
		public virtual string GetPath() {
			return path;
		}

		public virtual int Length() {
			return id.Length;
		}

		/*
		 * @return A <U>cloned</U> instance of the identifier in order to avoid inadvertent modifications to the handle
		 *         contents
		 */
		public virtual byte[] GetIdentifier() {
			return ((byte[])id.Clone());
		}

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
			if (!(obj is SftpClient.Handle)) {
				return false;
			}
			return Arrays.Equals(id, ((SftpClient.Handle)obj).id);
		}

		public override string ToString() {
			return GetPath() + ": " + BufferUtils.ToHex(BufferUtils.EMPTY_HEX_SEPARATOR, id);
		}
	}

	// CHECKSTYLE:OFF
	public abstract class CloseableHandle : SftpClient.Handle, Channel {
		protected internal CloseableHandle(string path, byte[] id) : base(path, id) {
		}

		public abstract void Close();

		public abstract bool IsOpen();
	}

	// CHECKSTYLE:ON
	public class Attributes {
		internal Set<SftpClient.Attribute> flags = EnumSet.NoneOf<SftpClient.Attribute>(typeof(SftpClient.Attribute));

		internal int type = SftpConstants.SSH_FILEXFER_TYPE_UNKNOWN;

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

		public virtual Set<SftpClient.Attribute> GetFlags() {
			return flags;
		}

		public virtual SftpClient.Attributes AddFlag(SftpClient.Attribute flag) {
			flags.Add(flag);
			return this;
		}

		public virtual SftpClient.Attributes RemoveFlag(SftpClient.Attribute flag) {
			flags.Remove(flag);
			return this;
		}

		public virtual int GetType() {
			return type;
		}

		public virtual void SetType(int type) {
			this.type = type;
		}

		public virtual long GetSize() {
			return size;
		}

		public virtual SftpClient.Attributes Size(long size) {
			SetSize(size);
			return this;
		}

		public virtual void SetSize(long size) {
			this.size = size;
			AddFlag(SftpClient.Attribute.Size);
		}

		public virtual string GetOwner() {
			return owner;
		}

		public virtual SftpClient.Attributes Owner(string owner) {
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
				RemoveFlag(SftpClient.Attribute.OwnerGroup);
			}
			else {
				AddFlag(SftpClient.Attribute.OwnerGroup);
			}
		}

		public virtual string GetGroup() {
			return group;
		}

		public virtual SftpClient.Attributes Group(string group) {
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
				RemoveFlag(SftpClient.Attribute.OwnerGroup);
			}
			else {
				AddFlag(SftpClient.Attribute.OwnerGroup);
			}
		}

		public virtual int GetUserId() {
			return uid;
		}

		public virtual int GetGroupId() {
			return gid;
		}

		public virtual SftpClient.Attributes Owner(int uid, int gid) {
			this.uid = uid;
			this.gid = gid;
			AddFlag(SftpClient.Attribute.UidGid);
			return this;
		}

		public virtual int GetPermissions() {
			return perms;
		}

		public virtual SftpClient.Attributes Perms(int perms) {
			SetPermissions(perms);
			return this;
		}

		public virtual void SetPermissions(int perms) {
			this.perms = perms;
			AddFlag(SftpClient.Attribute.Perms);
		}

		public virtual FileTime GetAccessTime() {
			return accessTime;
		}

		public virtual SftpClient.Attributes AccessTime(long atime) {
			return AccessTime(atime, TimeUnit.SECONDS);
		}

		public virtual SftpClient.Attributes AccessTime(long atime, TimeUnit unit) {
			return AccessTime(FileTime.From(atime, unit));
		}

		public virtual SftpClient.Attributes AccessTime(FileTime atime) {
			SetAccessTime(atime);
			return this;
		}

		public virtual void SetAccessTime(FileTime atime) {
			accessTime = Objects.RequireNonNull<FileTime>(atime, "No access time");
			AddFlag(SftpClient.Attribute.AccessTime);
		}

		public virtual FileTime GetCreateTime() {
			return createTime;
		}

		public virtual SftpClient.Attributes CreateTime(long ctime) {
			return CreateTime(ctime, TimeUnit.SECONDS);
		}

		public virtual SftpClient.Attributes CreateTime(long ctime, TimeUnit unit) {
			return CreateTime(FileTime.From(ctime, unit));
		}

		public virtual SftpClient.Attributes CreateTime(FileTime ctime) {
			SetCreateTime(ctime);
			return this;
		}

		public virtual void SetCreateTime(FileTime ctime) {
			createTime = Objects.RequireNonNull<FileTime>(ctime, "No create time");
			AddFlag(SftpClient.Attribute.CreateTime);
		}

		public virtual FileTime GetModifyTime() {
			return modifyTime;
		}

		public virtual SftpClient.Attributes ModifyTime(long mtime) {
			return ModifyTime(mtime, TimeUnit.SECONDS);
		}

		public virtual SftpClient.Attributes ModifyTime(long mtime, TimeUnit unit) {
			return ModifyTime(FileTime.From(mtime, unit));
		}

		public virtual SftpClient.Attributes ModifyTime(FileTime mtime) {
			SetModifyTime(mtime);
			return this;
		}

		public virtual void SetModifyTime(FileTime mtime) {
			modifyTime = Objects.RequireNonNull<FileTime>(mtime, "No modify time");
			AddFlag(SftpClient.Attribute.ModifyTime);
		}

		public virtual List<AclEntry> GetAcl() {
			return acl;
		}

		public virtual SftpClient.Attributes Acl(List<AclEntry> acl) {
			SetAcl(acl);
			return this;
		}

		public virtual void SetAcl(List<AclEntry> acl) {
			this.acl = Objects.RequireNonNull<List<AclEntry>>(acl, "No ACLs");
			AddFlag(SftpClient.Attribute.Acl);
		}

		public virtual Map<string, byte[]> GetExtensions() {
			return extensions;
		}

		public virtual SftpClient.Attributes Extensions(Map<string, byte[]> extensions) {
			SetExtensions(extensions);
			return this;
		}

		public virtual void SetStringExtensions(Map<string, string> extensions) {
			SetExtensions(SftpHelper.ToBinaryExtensions(extensions));
		}

		public virtual void SetExtensions(Map<string, byte[]> extensions) {
			this.extensions = Objects.RequireNonNull<Map<string, byte[]>>(extensions, "No extensions");
			AddFlag(SftpClient.Attribute.Extensions);
		}

		public virtual bool IsRegularFile() {
			return (GetPermissions() & SftpConstants.S_IFMT) == SftpConstants.S_IFREG;
		}

		public virtual bool IsDirectory() {
			return (GetPermissions() & SftpConstants.S_IFMT) == SftpConstants.S_IFDIR;
		}

		public virtual bool IsSymbolicLink() {
			return (GetPermissions() & SftpConstants.S_IFMT) == SftpConstants.S_IFLNK;
		}

		public virtual bool IsOther() {
			return !IsRegularFile() && !IsDirectory() && !IsSymbolicLink();
		}

		public virtual string LongName() {
			return longName;
		}

		public virtual void SetLongName(string longName) {
			this.longName = longName;
		}

		public override string ToString() {
			return "type=" + GetType() + ";size=" + GetSize() + ";uid=" + GetUserId() + ";gid=" + GetGroupId() + ";perms=0x" + Integer.ToHexString(GetPermissions()) + ";flags=" + GetFlags() + ";owner=" + GetOwner() + ";group=" + GetGroup() + ";aTime=" + GetAccessTime() + ";cTime=" + GetCreateTime() + ";mTime=" + GetModifyTime() + ";longName=" + longName + ";extensions=" + GetExtensions().KeySet();
		}
	}

	public class DirEntry {
		public static readonly Comparator<SftpClient.DirEntry> BY_CASE_SENSITIVE_FILENAME = new ComparatorLambda<SftpClient.DirEntry>((e1, e2) => {
			if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<SftpClient.DirEntry>(e1, e2)) {
				return 0;
			}
			else if (e1 == null) {
				return 1;
			}
			else if (e2 == null) {
				return -1;
			}
			else {
				return GenericUtils.SafeCompare(e1.GetFilename(), e2.GetFilename(), true);
			}
		});

		public static readonly Comparator<SftpClient.DirEntry> BY_CASE_INSENSITIVE_FILENAME = new ComparatorLambda<SftpClient.DirEntry>((e1, e2) => {
			if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<SftpClient.DirEntry>(e1, e2)) {
				return 0;
			}
			else if (e1 == null) {
				return 1;
			}
			else if (e2 == null) {
				return -1;
			}
			else {
				return GenericUtils.SafeCompare(e1.GetFilename(), e2.GetFilename(), false);
			}
		});

		internal readonly string filename;

		internal readonly string longFilename;

		internal readonly SftpClient.Attributes attributes;

		public DirEntry(SftpClient.DirEntry other) : this(other.GetFilename(), other.GetLongFilename(), other.GetAttributes()) {
		}

		public DirEntry(string filename, string longFilename, SftpClient.Attributes attributes) {
			this.filename = filename;
			this.longFilename = longFilename;
			this.attributes = attributes;
		}

		public virtual string GetFilename() {
			return filename;
		}

		public virtual string GetLongFilename() {
			return longFilename;
		}

		public virtual SftpClient.Attributes GetAttributes() {
			return attributes;
		}

		public override string ToString() {
			return GetFilename() + "[" + GetLongFilename() + "]: " + GetAttributes();
		}
	}

	public static readonly SftpClient.DirEntry[] EMPTY_DIR_ENTRIES = new SftpClient.DirEntry[0];

	// default values used if none specified
	public const int MIN_BUFFER_SIZE = 256;

	public const int MIN_READ_BUFFER_SIZE = SftpClient.MIN_BUFFER_SIZE;

	public const int MIN_WRITE_BUFFER_SIZE = SftpClient.MIN_BUFFER_SIZE;

	public const int IO_BUFFER_SIZE = 32 * 1024;

	/*
	 * Default modes for opening a channel if no specific modes specified
	 */
	public static readonly Set<SftpClient.OpenMode> DEFAULT_CHANNEL_MODES = Collections.UnmodifiableSet<SftpClient.OpenMode>(EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Read, SftpClient.OpenMode.Write));

	/*
	 * @return The negotiated SFTP protocol version
	 */
	int GetVersion();

	string GetName() {
		return SftpConstants.SFTP_SUBSYSTEM_NAME;
	}

	/*
	 * @return The (never {@code null}) {@link Charset} used to decode referenced files/folders names
	 * @see    SftpModuleProperties#NAME_DECODING_CHARSET
	 */
	Charset GetNameDecodingCharset();

	void SetNameDecodingCharset(Charset cs);

	/*
	 * @return An (unmodifiable) {@link NavigableMap} of the reported server extensions. where key=extension name (case
	 *         <U>insensitive</U>)
	 */
	NavigableMap<string, byte[]> GetServerExtensions();

	bool IsClosing();

	//
	// Low level API
	//
	/*
	 * Opens a remote file for read
	 *
	 * @param  path        The remote path
	 * @return             The file's {@link CloseableHandle}
	 * @throws IOException If failed to open the remote file
	 * @see                #open(String, Collection)
	 */
	SftpClient.CloseableHandle Open(string path) {
		return Open(path, Collections.EmptySet<SftpClient.OpenMode>());
	}

	/*
	 * Opens a remote file with the specified mode(s)
	 *
	 * @param  path        The remote path
	 * @param  options     The desired mode - if none specified then {@link OpenMode#Read} is assumed
	 * @return             The file's {@link CloseableHandle}
	 * @throws IOException If failed to open the remote file
	 * @see                #open(String, Collection)
	 */
	SftpClient.CloseableHandle Open(string path, params SftpClient.OpenMode[] options) {
		return Open(path, GenericUtils.Of<SftpClient.OpenMode>(options));
	}

	/*
	 * Opens a remote file with the specified mode(s)
	 *
	 * @param  path        The remote path
	 * @param  options     The desired mode - if none specified then {@link OpenMode#Read} is assumed
	 * @return             The file's {@link CloseableHandle}
	 * @throws IOException If failed to open the remote file
	 */
	SftpClient.CloseableHandle Open(string path, Collection<SftpClient.OpenMode> options);

	/*
	 * Close the handle obtained from one of the {@code open} methods
	 *
	 * @param  handle      The {@code Handle} to close
	 * @throws IOException If failed to execute
	 */
	void Close(SftpClient.Handle handle);

	/*
	 * @param  path        The remote path to remove
	 * @throws IOException If failed to execute
	 */
	void Remove(string path);

	void Rename(string oldPath, string newPath) {
		Rename(oldPath, newPath, Collections.EmptySet<SftpClient.CopyMode>());
	}

	void Rename(string oldPath, string newPath, params SftpClient.CopyMode[] options) {
		Rename(oldPath, newPath, GenericUtils.Of<SftpClient.CopyMode>(options));
	}

	void Rename(string oldPath, string newPath, Collection<SftpClient.CopyMode> options);

	/*
	 * Reads data from the open (file) handle
	 *
	 * @param  handle      The file {@link Handle} to read from
	 * @param  fileOffset  The file offset to read from
	 * @param  dst         The destination buffer
	 * @return             Number of read bytes - {@code -1} if EOF reached
	 * @throws IOException If failed to read the data
	 * @see                #read(Handle, long, byte[], int, int)
	 */
	int Read(SftpClient.Handle handle, long fileOffset, byte[] dst) {
		return Read(handle, fileOffset, dst, null);
	}

	/*
	 * Reads data from the open (file) handle
	 *
	 * @param  handle       The file {@link Handle} to read from
	 * @param  fileOffset   The file offset to read from
	 * @param  dst          The destination buffer
	 * @param  eofSignalled If not {@code null} then upon return holds a value indicating whether EOF was reached due to
	 *                      the read. If {@code null} indicator value then this indication is not available
	 * @return              Number of read bytes - {@code -1} if EOF reached
	 * @throws IOException  If failed to read the data
	 * @see                 #read(Handle, long, byte[], int, int, AtomicReference)
	 * @see                 <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#section-9.3">SFTP v6 -
	 *                      section 9.3</A>
	 */
	int Read(SftpClient.Handle handle, long fileOffset, byte[] dst, AtomicReference<bool?> eofSignalled) {
		return Read(handle, fileOffset, dst, 0, dst.Length, eofSignalled);
	}

	int Read(SftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len) {
		return Read(handle, fileOffset, dst, dstOffset, len, null);
	}

	/*
	 * Reads data from the open (file) handle
	 *
	 * @param  handle       The file {@link Handle} to read from
	 * @param  fileOffset   The file offset to read from
	 * @param  dst          The destination buffer
	 * @param  dstOffset    Offset in destination buffer to place the read data
	 * @param  len          Available destination buffer size to read
	 * @param  eofSignalled If not {@code null} then upon return holds a value indicating whether EOF was reached due to
	 *                      the read. If {@code null} indicator value then this indication is not available
	 * @return              Number of read bytes - {@code -1} if EOF reached
	 * @throws IOException  If failed to read the data
	 * @see                 <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#section-9.3">SFTP v6 -
	 *                      section 9.3</A>
	 */
	int Read(SftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len, AtomicReference<bool?> eofSignalled);

	void Write(SftpClient.Handle handle, long fileOffset, byte[] src) {
		Write(handle, fileOffset, src, 0, src.Length);
	}

	/*
	 * Write data to (open) file handle
	 *
	 * @param  handle      The file {@link Handle}
	 * @param  fileOffset  Zero-based offset to write in file
	 * @param  src         Data buffer
	 * @param  srcOffset   Offset of valid data in buffer
	 * @param  len         Number of bytes to write
	 * @throws IOException If failed to write the data
	 */
	void Write(SftpClient.Handle handle, long fileOffset, byte[] src, int srcOffset, int len);

	/*
	 * Create remote directory
	 *
	 * @param  path        Remote directory path
	 * @throws IOException If failed to execute
	 */
	void Mkdir(string path);

	/*
	 * Remove remote directory
	 *
	 * @param  path        Remote directory path
	 * @throws IOException If failed to execute
	 */
	void Rmdir(string path);

	/*
	 * Obtain a handle for a directory
	 *
	 * @param  path        Remote directory path
	 * @return             The associated directory {@link Handle}
	 * @throws IOException If failed to execute
	 */
	SftpClient.CloseableHandle OpenDir(string path);

	/*
	 * @param  handle      Directory {@link Handle} to read from
	 * @return             A {@link List} of entries - {@code null} to indicate no more entries <B>Note:</B> the list
	 *                     may be <U>incomplete</U> since the client and server have some internal imposed limit on the
	 *                     number of entries they can process. Therefore several calls to this method may be required
	 *                     (until {@code null}). In order to iterate over all the entries use {@link #readDir(String)}
	 * @throws IOException If failed to access the remote site
	 */
	List<SftpClient.DirEntry> ReadDir(SftpClient.Handle handle) {
		return ReadDir(handle, null);
	}

	/*
	 * @param  handle       Directory {@link Handle} to read from
	 * @return              A {@link List} of entries - {@code null} to indicate no more entries
	 * @param  eolIndicator An indicator that can be used to get information whether end of list has been reached -
	 *                      ignored if {@code null}. Upon return, set value indicates whether all entries have been
	 *                      exhausted - a {@code null} value means that this information cannot be provided and another
	 *                      call to {@code readDir} is necessary in order to verify that no more entries are pending
	 * @throws IOException  If failed to access the remote site
	 * @see                 <A HREF="https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#section-9.4">SFTP v6 -
	 *                      section 9.4</A>
	 */
	List<SftpClient.DirEntry> ReadDir(SftpClient.Handle handle, AtomicReference<bool?> eolIndicator);

	/*
	 * @param  handle      A directory {@link Handle}
	 * @return             An {@link Iterable} that can be used to iterate over all the directory entries (like
	 *                     {@link #readDir(String)}). <B>Note:</B> the iterable instance is not re-usable - i.e., files
	 *                     can be iterated only <U>once</U>
	 * @throws IOException If failed to access the directory
	 */
	Iterable<SftpClient.DirEntry> ListDir(SftpClient.Handle handle);

	/*
	 * The effective &quot;normalized&quot; remote path
	 *
	 * @param  path        The requested path - may be relative, and/or contain dots - e.g., &quot;.&quot;,
	 *                     &quot;..&quot;, &quot;./foo&quot;, &quot;../bar&quot;
	 *
	 * @return             The effective &quot;normalized&quot; remote path
	 * @throws IOException If failed to execute
	 */
	string CanonicalPath(string path);

	/*
	 * Retrieve remote path meta-data - follow symbolic links if encountered
	 *
	 * @param  path        The remote path
	 * @return             The associated {@link Attributes}
	 * @throws IOException If failed to execute
	 */
	SftpClient.Attributes Stat(string path);

	/*
	 * Retrieve remote path meta-data - do <B>not</B> follow symbolic links
	 *
	 * @param  path        The remote path
	 * @return             The associated {@link Attributes}
	 * @throws IOException If failed to execute
	 */
	SftpClient.Attributes Lstat(string path);

	/*
	 * Retrieve file/directory handle meta-data
	 *
	 * @param  handle      The {@link Handle} obtained via one of the {@code open} calls
	 * @return             The associated {@link Attributes}
	 * @throws IOException If failed to execute
	 */
	SftpClient.Attributes Stat(SftpClient.Handle handle);

	/*
	 * Update remote node meta-data
	 *
	 * @param  path        The remote path
	 * @param  attributes  The {@link Attributes} to update
	 * @throws IOException If failed to execute
	 */
	void SetStat(string path, SftpClient.Attributes attributes);

	/*
	 * Update remote node meta-data
	 *
	 * @param  handle      The {@link Handle} obtained via one of the {@code open} calls
	 * @param  attributes  The {@link Attributes} to update
	 * @throws IOException If failed to execute
	 */
	void SetStat(SftpClient.Handle handle, SftpClient.Attributes attributes);

	/*
	 * Retrieve target of a link
	 *
	 * @param  path        Remote path that represents a link
	 * @return             The link target
	 * @throws IOException If failed to execute
	 */
	string ReadLink(string path);

	/*
	 * Create symbolic link
	 *
	 * @param  linkPath    The link location
	 * @param  targetPath  The referenced target by the link
	 * @throws IOException If failed to execute
	 * @see                #link(String, String, boolean)
	 */
	void SymLink(string linkPath, string targetPath) {
		Link(linkPath, targetPath, true);
	}

	/*
	 * Create a link
	 *
	 * @param  linkPath    The link location
	 * @param  targetPath  The referenced target by the link
	 * @param  symbolic    If {@code true} then make this a symbolic link, otherwise a hard one
	 * @throws IOException If failed to execute
	 */
	void Link(string linkPath, string targetPath, bool symbolic);

	// see SSH_FXP_BLOCK / SSH_FXP_UNBLOCK for byte range locks
	void Lock(SftpClient.Handle handle, long offset, long length, int mask);

	void Unlock(SftpClient.Handle handle, long offset, long length);

	/*
	 * @param  path        The remote directory path
	 * @return             An {@link Iterable} that can be used to iterate over all the directory entries (unlike
	 *                     {@link #readDir(Handle)})
	 * @throws IOException If failed to access the remote site
	 * @see                #readDir(Handle)
	 */
	Iterable<SftpClient.DirEntry> ReadDir(string path);

	/*
	 * Reads all entries available for a directory
	 *
	 * @param  path        Remote directory path
	 * @return             A {@link Collection} of all the entries in the remote directory
	 * @throws IOException If failed to retrieve the entries
	 * @see                #readDir(String)
	 */
	Collection<SftpClient.DirEntry> ReadEntries(string path) {
		Iterable<SftpClient.DirEntry> iter = ReadDir(path);
		Collection<SftpClient.DirEntry> entries = new LinkedList<SftpClient.DirEntry>();
		foreach (SftpClient.DirEntry d in iter) {
			entries.Add(d);
		}
		return entries;
	}

	InputStream Read(string path) {
		return Read(path, 0);
	}

	InputStream Read(string path, int bufferSize) {
		return Read(path, bufferSize, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Read));
	}

	InputStream Read(string path, params SftpClient.OpenMode[] mode) {
		return Read(path, 0, mode);
	}

	InputStream Read(string path, int bufferSize, params SftpClient.OpenMode[] mode) {
		return Read(path, bufferSize, GenericUtils.Of<SftpClient.OpenMode>(mode));
	}

	InputStream Read(string path, Collection<SftpClient.OpenMode> mode) {
		return Read(path, 0, mode);
	}

	/*
	 * Read a remote file's data via an input stream
	 *
	 * @param  path        The remote file path
	 * @param  bufferSize  The internal read buffer size
	 * @param  mode        The remote file {@link OpenMode}s
	 * @return             An {@link InputStream} for reading the remote file data
	 * @throws IOException If failed to execute
	 */
	InputStream Read(string path, int bufferSize, Collection<SftpClient.OpenMode> mode);

	OutputStream Write(string path) {
		return Write(path, 0);
	}

	OutputStream Write(string path, int bufferSize) {
		return Write(path, bufferSize, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Write, SftpClient.OpenMode.Create, SftpClient.OpenMode.Truncate));
	}

	OutputStream Write(string path, params SftpClient.OpenMode[] mode) {
		return Write(path, 0, mode);
	}

	OutputStream Write(string path, int bufferSize, params SftpClient.OpenMode[] mode) {
		return Write(path, bufferSize, GenericUtils.Of<SftpClient.OpenMode>(mode));
	}

	OutputStream Write(string path, Collection<SftpClient.OpenMode> mode) {
		return Write(path, 0, mode);
	}

	/*
	 * Write to a remote file via an output stream
	 *
	 * @param  path        The remote file path
	 * @param  bufferSize  The internal write buffer size
	 * @param  mode        The remote file {@link OpenMode}s
	 * @return             An {@link OutputStream} for writing the data
	 * @throws IOException If failed to execute
	 */
	OutputStream Write(string path, int bufferSize, Collection<SftpClient.OpenMode> mode);

	void Put(Path localFile, string path) {
		Put(localFile, 0, path, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Write, SftpClient.OpenMode.Create, SftpClient.OpenMode.Truncate));
	}

	void Put(InputStream stream, string path) {
		Put(stream, 0, path, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Write, SftpClient.OpenMode.Create, SftpClient.OpenMode.Truncate));
	}

	void Put(Path localFile, int bufferSize, string path) {
		Put(localFile, bufferSize, path, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Write, SftpClient.OpenMode.Create, SftpClient.OpenMode.Truncate));
	}

	void Put(InputStream stream, int bufferSize, string path) {
		Put(stream, bufferSize, path, EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Write, SftpClient.OpenMode.Create, SftpClient.OpenMode.Truncate));
	}

	void Put(Path localFile, string path, params SftpClient.OpenMode[] modes) {
		Put(localFile, 0, path, GenericUtils.Of<SftpClient.OpenMode>(modes));
	}

	void Put(InputStream stream, string path, params SftpClient.OpenMode[] modes) {
		Put(stream, 0, path, GenericUtils.Of<SftpClient.OpenMode>(modes));
	}

	void Put(Path localFile, int bufferSize, string path, params SftpClient.OpenMode[] modes) {
		Put(localFile, bufferSize, path, GenericUtils.Of<SftpClient.OpenMode>(modes));
	}

	void Put(InputStream stream, int bufferSize, string path, params SftpClient.OpenMode[] modes) {
		Put(stream, bufferSize, path, GenericUtils.Of<SftpClient.OpenMode>(modes));
	}

	void Put(Path localFile, string path, Collection<SftpClient.OpenMode> modes) {
		Put(localFile, 0, path, modes);
	}

	void Put(InputStream stream, string path, Collection<SftpClient.OpenMode> modes) {
		Put(stream, 0, path, modes);
	}

	/*
	 * Uploads a local file to a remote file.
	 *
	 * @param  localFile   {@link Path} of the local file to upload
	 * @param  bufferSize  SFTP packet size; i.e., amount of data to send in a single SFTP request. Most servers have a
	 *                     limit of 256kB. If zero, a default buffer size is chosen depending on the peer's channel
	 *                     packet size; so typically about 32kB.
	 * @param  path        The remote file path
	 * @param  modes       The remote file {@link OpenMode}s
	 * @throws IOException if data cannot be read, or cannot be written
	 */
	void Put(Path localFile, int bufferSize, string path, Collection<SftpClient.OpenMode> modes) {
		using (InputStream @in = Files.NewInputStream(localFile))
		{
			Put(@in, bufferSize, path, modes);
		}
	}

	/*
	 * Write data from an {@link InputStream} to a remote file.
	 *
	 * @param  stream      {@link InputStream} to read from
	 * @param  bufferSize  SFTP packet size; i.e., amount of data to send in a single SFTP request. Most servers have a
	 *                     limit of 256kB. If zero, a default buffer size is chosen depending on the peer's channel
	 *                     packet size; so typically about 32kB.
	 * @param  path        The remote file path
	 * @param  modes       The remote file {@link OpenMode}s
	 * @throws IOException if data cannot be read, or cannot be written
	 */
	void Put(InputStream stream, int bufferSize, string path, Collection<SftpClient.OpenMode> modes);

	/*
	 * @param  <E>           The generic extension type
	 * @param  extensionType The extension type
	 * @return               The extension instance - <B>Note:</B> it is up to the caller to invoke
	 *                       {@link SftpClientExtension#isSupported()} - {@code null} if this extension type is not
	 *                       implemented by the client
	 * @see                  #getServerExtensions()
	 */
	E GetExtension<E>(System.Type extensionType) where E : SftpClientExtension {
		object instance = GetExtension(BuiltinSftpClientExtensions.FromType(extensionType));
		if (instance == null) {
			return default;
		}
		else {
			return ((E)extensionType.Cast(instance));
		}
	}

	/*
	 * @param  extensionName The extension name
	 * @return               The extension instance - <B>Note:</B> it is up to the caller to invoke
	 *                       {@link SftpClientExtension#isSupported()} - {@code null} if this extension type is not
	 *                       implemented by the client
	 * @see                  #getServerExtensions()
	 */
	SftpClientExtension GetExtension(string extensionName) {
		return GetExtension(BuiltinSftpClientExtensions.FromName(extensionName));
	}

	/*
	 *
	 * @param  factory The {@link SftpClientExtensionFactory} instance to use - ignored if {@code null}
	 * @return         The extension instance - <B>Note:</B> it is up to the caller to invoke
	 *                 {@link SftpClientExtension#isSupported()} - {@code null} if this extension type is not
	 *                 implemented by the client
	 */
	SftpClientExtension GetExtension(SftpClientExtensionFactory factory);

	string NamedResource.GetName() {
		return GetName();
	}
}
