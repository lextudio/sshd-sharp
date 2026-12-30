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
namespace SshdSharp.Sftp.Common;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class SftpConstants {
	public const string SFTP_SUBSYSTEM_NAME = "sftp";

	public const int SSH_FXP_INIT = 1;

	public const int SSH_FXP_VERSION = 2;

	public const int SSH_FXP_OPEN = 3;

	public const int SSH_FXP_CLOSE = 4;

	public const int SSH_FXP_READ = 5;

	public const int SSH_FXP_WRITE = 6;

	public const int SSH_FXP_LSTAT = 7;

	public const int SSH_FXP_FSTAT = 8;

	public const int SSH_FXP_SETSTAT = 9;

	public const int SSH_FXP_FSETSTAT = 10;

	public const int SSH_FXP_OPENDIR = 11;

	public const int SSH_FXP_READDIR = 12;

	public const int SSH_FXP_REMOVE = 13;

	public const int SSH_FXP_MKDIR = 14;

	public const int SSH_FXP_RMDIR = 15;

	public const int SSH_FXP_REALPATH = 16;

	public const int SSH_FXP_STAT = 17;

	public const int SSH_FXP_RENAME = 18;

	public const int SSH_FXP_READLINK = 19;

	public const int SSH_FXP_SYMLINK = 20;

	// v3 -> v5
	public const int SSH_FXP_LINK = 21;

	// v6
	public const int SSH_FXP_BLOCK = 22;

	// v6
	public const int SSH_FXP_UNBLOCK = 23;

	// v6
	public const int SSH_FXP_STATUS = 101;

	public const int SSH_FXP_HANDLE = 102;

	public const int SSH_FXP_DATA = 103;

	public const int SSH_FXP_NAME = 104;

	public const int SSH_FXP_ATTRS = 105;

	public const int SSH_FXP_EXTENDED = 200;

	public const int SSH_FXP_EXTENDED_REPLY = 201;

	public const int SSH_FX_OK = 0;

	public const int SSH_FX_EOF = 1;

	public const int SSH_FX_NO_SUCH_FILE = 2;

	public const int SSH_FX_PERMISSION_DENIED = 3;

	public const int SSH_FX_FAILURE = 4;

	public const int SSH_FX_BAD_MESSAGE = 5;

	public const int SSH_FX_NO_CONNECTION = 6;

	public const int SSH_FX_CONNECTION_LOST = 7;

	public const int SSH_FX_OP_UNSUPPORTED = 8;

	public const int SSH_FX_INVALID_HANDLE = 9;

	public const int SSH_FX_NO_SUCH_PATH = 10;

	public const int SSH_FX_FILE_ALREADY_EXISTS = 11;

	public const int SSH_FX_WRITE_PROTECT = 12;

	public const int SSH_FX_NO_MEDIA = 13;

	public const int SSH_FX_NO_SPACE_ON_FILESYSTEM = 14;

	public const int SSH_FX_QUOTA_EXCEEDED = 15;

	public const int SSH_FX_UNKNOWN_PRINCIPAL = 16;

	public const int SSH_FX_LOCK_CONFLICT = 17;

	public const int SSH_FX_DIR_NOT_EMPTY = 18;

	public const int SSH_FX_NOT_A_DIRECTORY = 19;

	public const int SSH_FX_INVALID_FILENAME = 20;

	public const int SSH_FX_LINK_LOOP = 21;

	public const int SSH_FX_CANNOT_DELETE = 22;

	public const int SSH_FX_INVALID_PARAMETER = 23;

	public const int SSH_FX_FILE_IS_A_DIRECTORY = 24;

	public const int SSH_FX_BYTE_RANGE_LOCK_CONFLICT = 25;

	public const int SSH_FX_BYTE_RANGE_LOCK_REFUSED = 26;

	public const int SSH_FX_DELETE_PENDING = 27;

	public const int SSH_FX_FILE_CORRUPT = 28;

	public const int SSH_FX_OWNER_INVALID = 29;

	public const int SSH_FX_GROUP_INVALID = 30;

	public const int SSH_FX_NO_MATCHING_BYTE_RANGE_LOCK = 31;

	public const int SSH_FILEXFER_ATTR_SIZE = 0x00000001;

	public const int SSH_FILEXFER_ATTR_UIDGID = 0x00000002;

	public const int SSH_FILEXFER_ATTR_PERMISSIONS = 0x00000004;

	public const int SSH_FILEXFER_ATTR_ACMODTIME = 0x00000008;

	// v3 naming convention
	public const int SSH_FILEXFER_ATTR_ACCESSTIME = 0x00000008;

	// v4
	public const int SSH_FILEXFER_ATTR_CREATETIME = 0x00000010;

	// v4
	public const int SSH_FILEXFER_ATTR_MODIFYTIME = 0x00000020;

	// v4
	public const int SSH_FILEXFER_ATTR_ACL = 0x00000040;

	// v4
	public const int SSH_FILEXFER_ATTR_OWNERGROUP = 0x00000080;

	// v4
	public const int SSH_FILEXFER_ATTR_SUBSECOND_TIMES = 0x00000100;

	// v5
	public const int SSH_FILEXFER_ATTR_BITS = 0x00000200;

	// v5
	public const int SSH_FILEXFER_ATTR_ALLOCATION_SIZE = 0x00000400;

	// v6
	public const int SSH_FILEXFER_ATTR_TEXT_HINT = 0x00000800;

	// v6
	public const int SSH_FILEXFER_ATTR_MIME_TYPE = 0x00001000;

	// v6
	public const int SSH_FILEXFER_ATTR_LINK_COUNT = 0x00002000;

	// v6
	public const int SSH_FILEXFER_ATTR_UNTRANSLATED_NAME = 0x00004000;

	// v6
	public const int SSH_FILEXFER_ATTR_CTIME = 0x00008000;

	// v6
	public const int SSH_FILEXFER_ATTR_EXTENDED = unchecked((int)0x80000000);

	public const int SSH_FILEXFER_ATTR_ALL = 0x0000FFFF;

	// All attributes
	public const int SSH_FILEXFER_ATTR_FLAGS_READONLY = 0x00000001;

	public const int SSH_FILEXFER_ATTR_FLAGS_SYSTEM = 0x00000002;

	public const int SSH_FILEXFER_ATTR_FLAGS_HIDDEN = 0x00000004;

	public const int SSH_FILEXFER_ATTR_FLAGS_CASE_INSENSITIVE = 0x00000008;

	public const int SSH_FILEXFER_ATTR_FLAGS_ARCHIVE = 0x00000010;

	public const int SSH_FILEXFER_ATTR_FLAGS_ENCRYPTED = 0x00000020;

	public const int SSH_FILEXFER_ATTR_FLAGS_COMPRESSED = 0x00000040;

	public const int SSH_FILEXFER_ATTR_FLAGS_SPARSE = 0x00000080;

	public const int SSH_FILEXFER_ATTR_FLAGS_APPEND_ONLY = 0x00000100;

	public const int SSH_FILEXFER_ATTR_FLAGS_IMMUTABLE = 0x00000200;

	public const int SSH_FILEXFER_ATTR_FLAGS_SYNC = 0x00000400;

	public const int SSH_FILEXFER_TYPE_REGULAR = 1;

	public const int SSH_FILEXFER_TYPE_DIRECTORY = 2;

	public const int SSH_FILEXFER_TYPE_SYMLINK = 3;

	public const int SSH_FILEXFER_TYPE_SPECIAL = 4;

	public const int SSH_FILEXFER_TYPE_UNKNOWN = 5;

	public const int SSH_FILEXFER_TYPE_SOCKET = 6;

	// v5
	public const int SSH_FILEXFER_TYPE_CHAR_DEVICE = 7;

	// v5
	public const int SSH_FILEXFER_TYPE_BLOCK_DEVICE = 8;

	// v5
	public const int SSH_FILEXFER_TYPE_FIFO = 9;

	// v5
	public const int SSH_FXF_READ = 0x00000001;

	public const int SSH_FXF_WRITE = 0x00000002;

	public const int SSH_FXF_APPEND = 0x00000004;

	public const int SSH_FXF_CREAT = 0x00000008;

	public const int SSH_FXF_TRUNC = 0x00000010;

	public const int SSH_FXF_EXCL = 0x00000020;

	public const int SSH_FXF_TEXT = 0x00000040;

	public const int SSH_FXF_ACCESS_DISPOSITION = 0x00000007;

	public const int SSH_FXF_CREATE_NEW = 0x00000000;

	public const int SSH_FXF_CREATE_TRUNCATE = 0x00000001;

	public const int SSH_FXF_OPEN_EXISTING = 0x00000002;

	public const int SSH_FXF_OPEN_OR_CREATE = 0x00000003;

	public const int SSH_FXF_TRUNCATE_EXISTING = 0x00000004;

	public const int SSH_FXF_APPEND_DATA = 0x00000008;

	public const int SSH_FXF_APPEND_DATA_ATOMIC = 0x00000010;

	public const int SSH_FXF_TEXT_MODE = 0x00000020;

	public const int SSH_FXF_READ_LOCK = 0x00000040;

	public const int SSH_FXF_WRITE_LOCK = 0x00000080;

	public const int SSH_FXF_DELETE_LOCK = 0x00000100;

	public const int SSH_FXF_BLOCK_ADVISORY = 0x00000200;

	public const int SSH_FXF_NOFOLLOW = 0x00000400;

	public const int SSH_FXF_DELETE_ON_CLOSE = 0x00000800;

	public const int SSH_FXF_ACCESS_AUDIT_ALARM_INFO = 0x00001000;

	public const int SSH_FXF_ACCESS_BACKUP = 0x00002000;

	public const int SSH_FXF_BACKUP_STREAM = 0x00004000;

	public const int SSH_FXF_OVERRIDE_OWNER = 0x00008000;

	public const int SSH_FXP_RENAME_OVERWRITE = 0x00000001;

	public const int SSH_FXP_RENAME_ATOMIC = 0x00000002;

	public const int SSH_FXP_RENAME_NATIVE = 0x00000004;

	public const int SSH_FXP_REALPATH_NO_CHECK = 0x00000001;

	public const int SSH_FXP_REALPATH_STAT_IF = 0x00000002;

	public const int SSH_FXP_REALPATH_STAT_ALWAYS = 0x00000003;

	public const int SSH_FXF_RENAME_OVERWRITE = 0x00000001;

	public const int SSH_FXF_RENAME_ATOMIC = 0x00000002;

	public const int SSH_FXF_RENAME_NATIVE = 0x00000004;

	public const int SFX_ACL_CONTROL_INCLUDED = 0x00000001;

	public const int SFX_ACL_CONTROL_PRESENT = 0x00000002;

	public const int SFX_ACL_CONTROL_INHERITED = 0x00000004;

	public const int SFX_ACL_AUDIT_ALARM_INCLUDED = 0x00000010;

	public const int SFX_ACL_AUDIT_ALARM_INHERITED = 0x00000020;

	public const int ACE4_ACCESS_ALLOWED_ACE_TYPE = 0x00000000;

	public const int ACE4_ACCESS_DENIED_ACE_TYPE = 0x00000001;

	public const int ACE4_SYSTEM_AUDIT_ACE_TYPE = 0x00000002;

	public const int ACE4_SYSTEM_ALARM_ACE_TYPE = 0x00000003;

	public const int ACE4_FILE_INHERIT_ACE = 0x00000001;

	public const int ACE4_DIRECTORY_INHERIT_ACE = 0x00000002;

	public const int ACE4_NO_PROPAGATE_INHERIT_ACE = 0x00000004;

	public const int ACE4_INHERIT_ONLY_ACE = 0x00000008;

	public const int ACE4_SUCCESSFUL_ACCESS_ACE_FLAG = 0x00000010;

	public const int ACE4_FAILED_ACCESS_ACE_FLAG = 0x00000020;

	public const int ACE4_IDENTIFIER_GROUP = 0x00000040;

	public const int ACE4_READ_DATA = 0x00000001;

	public const int ACE4_LIST_DIRECTORY = 0x00000001;

	public const int ACE4_WRITE_DATA = 0x00000002;

	public const int ACE4_ADD_FILE = 0x00000002;

	public const int ACE4_APPEND_DATA = 0x00000004;

	public const int ACE4_ADD_SUBDIRECTORY = 0x00000004;

	public const int ACE4_READ_NAMED_ATTRS = 0x00000008;

	public const int ACE4_WRITE_NAMED_ATTRS = 0x00000010;

	public const int ACE4_EXECUTE = 0x00000020;

	public const int ACE4_DELETE_CHILD = 0x00000040;

	public const int ACE4_READ_ATTRIBUTES = 0x00000080;

	public const int ACE4_WRITE_ATTRIBUTES = 0x00000100;

	public const int ACE4_DELETE = 0x00010000;

	public const int ACE4_READ_ACL = 0x00020000;

	public const int ACE4_WRITE_ACL = 0x00040000;

	public const int ACE4_WRITE_OWNER = 0x00080000;

	public const int ACE4_SYNCHRONIZE = 0x00100000;

	public const int S_IFMT = 61440;

	// bitmask for the file type bitfields
	public const int S_IFSOCK = 49152;

	// socket
	public const int S_IFLNK = 40960;

	// symbolic link
	public const int S_IFREG = 32768;

	// regular file
	public const int S_IFBLK = 24576;

	// block device
	public const int S_IFDIR = 16384;

	// directory
	public const int S_IFCHR = 8192;

	// character device
	public const int S_IFIFO = 4096;

	// fifo
	public const int S_ISUID = 2048;

	// set UID bit
	public const int S_ISGID = 1024;

	// set GID bit
	public const int S_ISVTX = 512;

	// sticky bit
	public const int S_IRUSR = 256;

	public const int S_IWUSR = 128;

	public const int S_IXUSR = 64;

	public const int S_IRGRP = 32;

	public const int S_IWGRP = 16;

	public const int S_IXGRP = 8;

	public const int S_IROTH = 4;

	public const int S_IWOTH = 2;

	public const int S_IXOTH = 1;

	public const int SFTP_V3 = 3;

	public const int SFTP_V4 = 4;

	public const int SFTP_V5 = 5;

	public const int SFTP_V6 = 6;

	// (Some) names of known extensions
	public const string EXT_VERSIONS = "versions";

	public const string EXT_NEWLINE = "newline";

	public const string EXT_VENDOR_ID = "vendor-id";

	public const string EXT_SUPPORTED = "supported";

	public const string EXT_SUPPORTED2 = "supported2";

	public const string EXT_TEXT_SEEK = "text-seek";

	public const string EXT_VERSION_SELECT = "version-select";

	public const string EXT_COPY_FILE = "copy-file";

	public const string EXT_FILENAME_CHARSET = "filename-charset";

	public const string EXT_FILENAME_XLATE_CONTROL = "filename-translation-control";

	public const string EXT_MD5_HASH = "md5-hash";

	public const string EXT_MD5_HASH_HANDLE = "md5-hash-handle";

	public const int MD5_QUICK_HASH_SIZE = 2048;

	public const string EXT_CHECK_FILE_HANDLE = "check-file-handle";

	public const string EXT_CHECK_FILE_NAME = "check-file-name";

	public const int MIN_CHKFILE_BLOCKSIZE = 256;

	public const string EXT_CHECK_FILE = "check-file";

	public const string EXT_COPY_DATA = "copy-data";

	public const string EXT_SPACE_AVAILABLE = "space-available";

	// see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-11 section 5.4
	public const string EXT_ACL_SUPPORTED = "acl-supported";

	public const int SSH_ACL_CAP_ALLOW = 0x00000001;

	public const int SSH_ACL_CAP_DENY = 0x00000002;

	public const int SSH_ACL_CAP_AUDIT = 0x00000004;

	public const int SSH_ACL_CAP_ALARM = 0x00000008;

	public const int SSH_ACL_CAP_INHERIT_ACCESS = 0x00000010;

	public const int SSH_ACL_CAP_INHERIT_AUDIT_ALARM = 0x00000020;

	public const int MAX_SFTP_MESSAGE_LENGTH = 8 * SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT;

	// 256kB
	private SftpConstants() {
		throw new System.NotSupportedException("No instance");
	}

	internal sealed class LazyCommandNameHolder {
		internal static readonly Map<int?, string> NAMES_MAP = Collections.UnmodifiableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SftpConstants), new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return name.StartsWithOrdinal("SSH_FXP_") && (!name.StartsWithOrdinal("SSH_FXP_RENAME_")) && (!name.StartsWithOrdinal("SSH_FXP_REALPATH_"));
		})));

		internal LazyCommandNameHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/*
	 * Converts a command value to a user-friendly name
	 *
	 * @param  cmd The command value
	 * @return     The user-friendly name - if not one of the defined {@code SSH_FXP_XXX} values then returns the string
	 *             representation of the command's value
	 */
	public static string GetCommandMessageName(int cmd) {
		string name = SftpConstants.LazyCommandNameHolder.NAMES_MAP.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyStatusNameHolder {
		internal static readonly Map<int?, string> STATUS_MAP = Collections.UnmodifiableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SftpConstants), "SSH_FX_"));

		internal LazyStatusNameHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/*
	 * Converts a return status value to a user-friendly name
	 *
	 * @param  status The status value
	 * @return        The user-friendly name - if not one of the defined {@code SSH_FX_XXX} values then returns the
	 *                string representation of the status value
	 */
	public static string GetStatusName(int status) {
		string name = SftpConstants.LazyStatusNameHolder.STATUS_MAP.Get(status);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(status);
		}
		else {
			return name;
		}
	}
}
