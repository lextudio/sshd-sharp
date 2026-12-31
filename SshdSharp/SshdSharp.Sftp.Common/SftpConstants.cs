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

public sealed class SftpConstants {
	[Sharpen.JavaName("SFTP_SUBSYSTEM_NAME")] public const string SftpSubsystemName = "sftp";

	[Sharpen.JavaName("SSH_FXP_INIT")] public const int SshFxpInit = 1;

	[Sharpen.JavaName("SSH_FXP_VERSION")] public const int SshFxpVersion = 2;

	[Sharpen.JavaName("SSH_FXP_OPEN")] public const int SshFxpOpen = 3;

	[Sharpen.JavaName("SSH_FXP_CLOSE")] public const int SshFxpClose = 4;

	[Sharpen.JavaName("SSH_FXP_READ")] public const int SshFxpRead = 5;

	[Sharpen.JavaName("SSH_FXP_WRITE")] public const int SshFxpWrite = 6;

	[Sharpen.JavaName("SSH_FXP_LSTAT")] public const int SshFxpLstat = 7;

	[Sharpen.JavaName("SSH_FXP_FSTAT")] public const int SshFxpFstat = 8;

	[Sharpen.JavaName("SSH_FXP_SETSTAT")] public const int SshFxpSetstat = 9;

	[Sharpen.JavaName("SSH_FXP_FSETSTAT")] public const int SshFxpFsetstat = 10;

	[Sharpen.JavaName("SSH_FXP_OPENDIR")] public const int SshFxpOpendir = 11;

	[Sharpen.JavaName("SSH_FXP_READDIR")] public const int SshFxpReaddir = 12;

	[Sharpen.JavaName("SSH_FXP_REMOVE")] public const int SshFxpRemove = 13;

	[Sharpen.JavaName("SSH_FXP_MKDIR")] public const int SshFxpMkdir = 14;

	[Sharpen.JavaName("SSH_FXP_RMDIR")] public const int SshFxpRmdir = 15;

	[Sharpen.JavaName("SSH_FXP_REALPATH")] public const int SshFxpRealpath = 16;

	[Sharpen.JavaName("SSH_FXP_STAT")] public const int SshFxpStat = 17;

	[Sharpen.JavaName("SSH_FXP_RENAME")] public const int SshFxpRename = 18;

	[Sharpen.JavaName("SSH_FXP_READLINK")] public const int SshFxpReadlink = 19;

	[Sharpen.JavaName("SSH_FXP_SYMLINK")] public const int SshFxpSymlink = 20;

	// v3 -> v5
	[Sharpen.JavaName("SSH_FXP_LINK")] public const int SshFxpLink = 21;

	// v6
	[Sharpen.JavaName("SSH_FXP_BLOCK")] public const int SshFxpBlock = 22;

	// v6
	[Sharpen.JavaName("SSH_FXP_UNBLOCK")] public const int SshFxpUnblock = 23;

	// v6
	[Sharpen.JavaName("SSH_FXP_STATUS")] public const int SshFxpStatus = 101;

	[Sharpen.JavaName("SSH_FXP_HANDLE")] public const int SshFxpHandle = 102;

	[Sharpen.JavaName("SSH_FXP_DATA")] public const int SshFxpData = 103;

	[Sharpen.JavaName("SSH_FXP_NAME")] public const int SshFxpName = 104;

	[Sharpen.JavaName("SSH_FXP_ATTRS")] public const int SshFxpAttrs = 105;

	[Sharpen.JavaName("SSH_FXP_EXTENDED")] public const int SshFxpExtended = 200;

	[Sharpen.JavaName("SSH_FXP_EXTENDED_REPLY")] public const int SshFxpExtendedReply = 201;

	[Sharpen.JavaName("SSH_FX_OK")] public const int SshFxOk = 0;

	[Sharpen.JavaName("SSH_FX_EOF")] public const int SshFxEof = 1;

	[Sharpen.JavaName("SSH_FX_NO_SUCH_FILE")] public const int SshFxNoSuchFile = 2;

	[Sharpen.JavaName("SSH_FX_PERMISSION_DENIED")] public const int SshFxPermissionDenied = 3;

	[Sharpen.JavaName("SSH_FX_FAILURE")] public const int SshFxFailure = 4;

	[Sharpen.JavaName("SSH_FX_BAD_MESSAGE")] public const int SshFxBadMessage = 5;

	[Sharpen.JavaName("SSH_FX_NO_CONNECTION")] public const int SshFxNoConnection = 6;

	[Sharpen.JavaName("SSH_FX_CONNECTION_LOST")] public const int SshFxConnectionLost = 7;

	[Sharpen.JavaName("SSH_FX_OP_UNSUPPORTED")] public const int SshFxOpUnsupported = 8;

	[Sharpen.JavaName("SSH_FX_INVALID_HANDLE")] public const int SshFxInvalidHandle = 9;

	[Sharpen.JavaName("SSH_FX_NO_SUCH_PATH")] public const int SshFxNoSuchPath = 10;

	[Sharpen.JavaName("SSH_FX_FILE_ALREADY_EXISTS")] public const int SshFxFileAlreadyExists = 11;

	[Sharpen.JavaName("SSH_FX_WRITE_PROTECT")] public const int SshFxWriteProtect = 12;

	[Sharpen.JavaName("SSH_FX_NO_MEDIA")] public const int SshFxNoMedia = 13;

	[Sharpen.JavaName("SSH_FX_NO_SPACE_ON_FILESYSTEM")] public const int SshFxNoSpaceOnFilesystem = 14;

	[Sharpen.JavaName("SSH_FX_QUOTA_EXCEEDED")] public const int SshFxQuotaExceeded = 15;

	[Sharpen.JavaName("SSH_FX_UNKNOWN_PRINCIPAL")] public const int SshFxUnknownPrincipal = 16;

	[Sharpen.JavaName("SSH_FX_LOCK_CONFLICT")] public const int SshFxLockConflict = 17;

	[Sharpen.JavaName("SSH_FX_DIR_NOT_EMPTY")] public const int SshFxDirNotEmpty = 18;

	[Sharpen.JavaName("SSH_FX_NOT_A_DIRECTORY")] public const int SshFxNotADirectory = 19;

	[Sharpen.JavaName("SSH_FX_INVALID_FILENAME")] public const int SshFxInvalidFilename = 20;

	[Sharpen.JavaName("SSH_FX_LINK_LOOP")] public const int SshFxLinkLoop = 21;

	[Sharpen.JavaName("SSH_FX_CANNOT_DELETE")] public const int SshFxCannotDelete = 22;

	[Sharpen.JavaName("SSH_FX_INVALID_PARAMETER")] public const int SshFxInvalidParameter = 23;

	[Sharpen.JavaName("SSH_FX_FILE_IS_A_DIRECTORY")] public const int SshFxFileIsADirectory = 24;

	[Sharpen.JavaName("SSH_FX_BYTE_RANGE_LOCK_CONFLICT")] public const int SshFxByteRangeLockConflict = 25;

	[Sharpen.JavaName("SSH_FX_BYTE_RANGE_LOCK_REFUSED")] public const int SshFxByteRangeLockRefused = 26;

	[Sharpen.JavaName("SSH_FX_DELETE_PENDING")] public const int SshFxDeletePending = 27;

	[Sharpen.JavaName("SSH_FX_FILE_CORRUPT")] public const int SshFxFileCorrupt = 28;

	[Sharpen.JavaName("SSH_FX_OWNER_INVALID")] public const int SshFxOwnerInvalid = 29;

	[Sharpen.JavaName("SSH_FX_GROUP_INVALID")] public const int SshFxGroupInvalid = 30;

	[Sharpen.JavaName("SSH_FX_NO_MATCHING_BYTE_RANGE_LOCK")] public const int SshFxNoMatchingByteRangeLock = 31;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_SIZE")] public const int SshFilexferAttrSize = 0x00000001;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_UIDGID")] public const int SshFilexferAttrUidgid = 0x00000002;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_PERMISSIONS")] public const int SshFilexferAttrPermissions = 0x00000004;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_ACMODTIME")] public const int SshFilexferAttrAcmodtime = 0x00000008;

	// v3 naming convention
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_ACCESSTIME")] public const int SshFilexferAttrAccesstime = 0x00000008;

	// v4
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_CREATETIME")] public const int SshFilexferAttrCreatetime = 0x00000010;

	// v4
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_MODIFYTIME")] public const int SshFilexferAttrModifytime = 0x00000020;

	// v4
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_ACL")] public const int SshFilexferAttrAcl = 0x00000040;

	// v4
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_OWNERGROUP")] public const int SshFilexferAttrOwnergroup = 0x00000080;

	// v4
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_SUBSECOND_TIMES")] public const int SshFilexferAttrSubsecondTimes = 0x00000100;

	// v5
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_BITS")] public const int SshFilexferAttrBits = 0x00000200;

	// v5
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_ALLOCATION_SIZE")] public const int SshFilexferAttrAllocationSize = 0x00000400;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_TEXT_HINT")] public const int SshFilexferAttrTextHint = 0x00000800;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_MIME_TYPE")] public const int SshFilexferAttrMimeType = 0x00001000;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_LINK_COUNT")] public const int SshFilexferAttrLinkCount = 0x00002000;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_UNTRANSLATED_NAME")] public const int SshFilexferAttrUntranslatedName = 0x00004000;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_CTIME")] public const int SshFilexferAttrCtime = 0x00008000;

	// v6
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_EXTENDED")] public const int SshFilexferAttrExtended = unchecked((int)0x80000000);

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_ALL")] public const int SshFilexferAttrAll = 0x0000FFFF;

	// All attributes
	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_READONLY")] public const int SshFilexferAttrFlagsReadonly = 0x00000001;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_SYSTEM")] public const int SshFilexferAttrFlagsSystem = 0x00000002;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_HIDDEN")] public const int SshFilexferAttrFlagsHidden = 0x00000004;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_CASE_INSENSITIVE")] public const int SshFilexferAttrFlagsCaseInsensitive = 0x00000008;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_ARCHIVE")] public const int SshFilexferAttrFlagsArchive = 0x00000010;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_ENCRYPTED")] public const int SshFilexferAttrFlagsEncrypted = 0x00000020;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_COMPRESSED")] public const int SshFilexferAttrFlagsCompressed = 0x00000040;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_SPARSE")] public const int SshFilexferAttrFlagsSparse = 0x00000080;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_APPEND_ONLY")] public const int SshFilexferAttrFlagsAppendOnly = 0x00000100;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_IMMUTABLE")] public const int SshFilexferAttrFlagsImmutable = 0x00000200;

	[Sharpen.JavaName("SSH_FILEXFER_ATTR_FLAGS_SYNC")] public const int SshFilexferAttrFlagsSync = 0x00000400;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_REGULAR")] public const int SshFilexferTypeRegular = 1;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_DIRECTORY")] public const int SshFilexferTypeDirectory = 2;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_SYMLINK")] public const int SshFilexferTypeSymlink = 3;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_SPECIAL")] public const int SshFilexferTypeSpecial = 4;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_UNKNOWN")] public const int SshFilexferTypeUnknown = 5;

	[Sharpen.JavaName("SSH_FILEXFER_TYPE_SOCKET")] public const int SshFilexferTypeSocket = 6;

	// v5
	[Sharpen.JavaName("SSH_FILEXFER_TYPE_CHAR_DEVICE")] public const int SshFilexferTypeCharDevice = 7;

	// v5
	[Sharpen.JavaName("SSH_FILEXFER_TYPE_BLOCK_DEVICE")] public const int SshFilexferTypeBlockDevice = 8;

	// v5
	[Sharpen.JavaName("SSH_FILEXFER_TYPE_FIFO")] public const int SshFilexferTypeFifo = 9;

	// v5
	[Sharpen.JavaName("SSH_FXF_READ")] public const int SshFxfRead = 0x00000001;

	[Sharpen.JavaName("SSH_FXF_WRITE")] public const int SshFxfWrite = 0x00000002;

	[Sharpen.JavaName("SSH_FXF_APPEND")] public const int SshFxfAppend = 0x00000004;

	[Sharpen.JavaName("SSH_FXF_CREAT")] public const int SshFxfCreat = 0x00000008;

	[Sharpen.JavaName("SSH_FXF_TRUNC")] public const int SshFxfTrunc = 0x00000010;

	[Sharpen.JavaName("SSH_FXF_EXCL")] public const int SshFxfExcl = 0x00000020;

	[Sharpen.JavaName("SSH_FXF_TEXT")] public const int SshFxfText = 0x00000040;

	[Sharpen.JavaName("SSH_FXF_ACCESS_DISPOSITION")] public const int SshFxfAccessDisposition = 0x00000007;

	[Sharpen.JavaName("SSH_FXF_CREATE_NEW")] public const int SshFxfCreateNew = 0x00000000;

	[Sharpen.JavaName("SSH_FXF_CREATE_TRUNCATE")] public const int SshFxfCreateTruncate = 0x00000001;

	[Sharpen.JavaName("SSH_FXF_OPEN_EXISTING")] public const int SshFxfOpenExisting = 0x00000002;

	[Sharpen.JavaName("SSH_FXF_OPEN_OR_CREATE")] public const int SshFxfOpenOrCreate = 0x00000003;

	[Sharpen.JavaName("SSH_FXF_TRUNCATE_EXISTING")] public const int SshFxfTruncateExisting = 0x00000004;

	[Sharpen.JavaName("SSH_FXF_APPEND_DATA")] public const int SshFxfAppendData = 0x00000008;

	[Sharpen.JavaName("SSH_FXF_APPEND_DATA_ATOMIC")] public const int SshFxfAppendDataAtomic = 0x00000010;

	[Sharpen.JavaName("SSH_FXF_TEXT_MODE")] public const int SshFxfTextMode = 0x00000020;

	[Sharpen.JavaName("SSH_FXF_READ_LOCK")] public const int SshFxfReadLock = 0x00000040;

	[Sharpen.JavaName("SSH_FXF_WRITE_LOCK")] public const int SshFxfWriteLock = 0x00000080;

	[Sharpen.JavaName("SSH_FXF_DELETE_LOCK")] public const int SshFxfDeleteLock = 0x00000100;

	[Sharpen.JavaName("SSH_FXF_BLOCK_ADVISORY")] public const int SshFxfBlockAdvisory = 0x00000200;

	[Sharpen.JavaName("SSH_FXF_NOFOLLOW")] public const int SshFxfNofollow = 0x00000400;

	[Sharpen.JavaName("SSH_FXF_DELETE_ON_CLOSE")] public const int SshFxfDeleteOnClose = 0x00000800;

	[Sharpen.JavaName("SSH_FXF_ACCESS_AUDIT_ALARM_INFO")] public const int SshFxfAccessAuditAlarmInfo = 0x00001000;

	[Sharpen.JavaName("SSH_FXF_ACCESS_BACKUP")] public const int SshFxfAccessBackup = 0x00002000;

	[Sharpen.JavaName("SSH_FXF_BACKUP_STREAM")] public const int SshFxfBackupStream = 0x00004000;

	[Sharpen.JavaName("SSH_FXF_OVERRIDE_OWNER")] public const int SshFxfOverrideOwner = 0x00008000;

	[Sharpen.JavaName("SSH_FXP_RENAME_OVERWRITE")] public const int SshFxpRenameOverwrite = 0x00000001;

	[Sharpen.JavaName("SSH_FXP_RENAME_ATOMIC")] public const int SshFxpRenameAtomic = 0x00000002;

	[Sharpen.JavaName("SSH_FXP_RENAME_NATIVE")] public const int SshFxpRenameNative = 0x00000004;

	[Sharpen.JavaName("SSH_FXP_REALPATH_NO_CHECK")] public const int SshFxpRealpathNoCheck = 0x00000001;

	[Sharpen.JavaName("SSH_FXP_REALPATH_STAT_IF")] public const int SshFxpRealpathStatIf = 0x00000002;

	[Sharpen.JavaName("SSH_FXP_REALPATH_STAT_ALWAYS")] public const int SshFxpRealpathStatAlways = 0x00000003;

	[Sharpen.JavaName("SSH_FXF_RENAME_OVERWRITE")] public const int SshFxfRenameOverwrite = 0x00000001;

	[Sharpen.JavaName("SSH_FXF_RENAME_ATOMIC")] public const int SshFxfRenameAtomic = 0x00000002;

	[Sharpen.JavaName("SSH_FXF_RENAME_NATIVE")] public const int SshFxfRenameNative = 0x00000004;

	[Sharpen.JavaName("SFX_ACL_CONTROL_INCLUDED")] public const int SfxAclControlIncluded = 0x00000001;

	[Sharpen.JavaName("SFX_ACL_CONTROL_PRESENT")] public const int SfxAclControlPresent = 0x00000002;

	[Sharpen.JavaName("SFX_ACL_CONTROL_INHERITED")] public const int SfxAclControlInherited = 0x00000004;

	[Sharpen.JavaName("SFX_ACL_AUDIT_ALARM_INCLUDED")] public const int SfxAclAuditAlarmIncluded = 0x00000010;

	[Sharpen.JavaName("SFX_ACL_AUDIT_ALARM_INHERITED")] public const int SfxAclAuditAlarmInherited = 0x00000020;

	[Sharpen.JavaName("ACE4_ACCESS_ALLOWED_ACE_TYPE")] public const int Ace4AccessAllowedAceType = 0x00000000;

	[Sharpen.JavaName("ACE4_ACCESS_DENIED_ACE_TYPE")] public const int Ace4AccessDeniedAceType = 0x00000001;

	[Sharpen.JavaName("ACE4_SYSTEM_AUDIT_ACE_TYPE")] public const int Ace4SystemAuditAceType = 0x00000002;

	[Sharpen.JavaName("ACE4_SYSTEM_ALARM_ACE_TYPE")] public const int Ace4SystemAlarmAceType = 0x00000003;

	[Sharpen.JavaName("ACE4_FILE_INHERIT_ACE")] public const int Ace4FileInheritAce = 0x00000001;

	[Sharpen.JavaName("ACE4_DIRECTORY_INHERIT_ACE")] public const int Ace4DirectoryInheritAce = 0x00000002;

	[Sharpen.JavaName("ACE4_NO_PROPAGATE_INHERIT_ACE")] public const int Ace4NoPropagateInheritAce = 0x00000004;

	[Sharpen.JavaName("ACE4_INHERIT_ONLY_ACE")] public const int Ace4InheritOnlyAce = 0x00000008;

	[Sharpen.JavaName("ACE4_SUCCESSFUL_ACCESS_ACE_FLAG")] public const int Ace4SuccessfulAccessAceFlag = 0x00000010;

	[Sharpen.JavaName("ACE4_FAILED_ACCESS_ACE_FLAG")] public const int Ace4FailedAccessAceFlag = 0x00000020;

	[Sharpen.JavaName("ACE4_IDENTIFIER_GROUP")] public const int Ace4IdentifierGroup = 0x00000040;

	[Sharpen.JavaName("ACE4_READ_DATA")] public const int Ace4ReadData = 0x00000001;

	[Sharpen.JavaName("ACE4_LIST_DIRECTORY")] public const int Ace4ListDirectory = 0x00000001;

	[Sharpen.JavaName("ACE4_WRITE_DATA")] public const int Ace4WriteData = 0x00000002;

	[Sharpen.JavaName("ACE4_ADD_FILE")] public const int Ace4AddFile = 0x00000002;

	[Sharpen.JavaName("ACE4_APPEND_DATA")] public const int Ace4AppendData = 0x00000004;

	[Sharpen.JavaName("ACE4_ADD_SUBDIRECTORY")] public const int Ace4AddSubdirectory = 0x00000004;

	[Sharpen.JavaName("ACE4_READ_NAMED_ATTRS")] public const int Ace4ReadNamedAttrs = 0x00000008;

	[Sharpen.JavaName("ACE4_WRITE_NAMED_ATTRS")] public const int Ace4WriteNamedAttrs = 0x00000010;

	[Sharpen.JavaName("ACE4_EXECUTE")] public const int Ace4Execute = 0x00000020;

	[Sharpen.JavaName("ACE4_DELETE_CHILD")] public const int Ace4DeleteChild = 0x00000040;

	[Sharpen.JavaName("ACE4_READ_ATTRIBUTES")] public const int Ace4ReadAttributes = 0x00000080;

	[Sharpen.JavaName("ACE4_WRITE_ATTRIBUTES")] public const int Ace4WriteAttributes = 0x00000100;

	[Sharpen.JavaName("ACE4_DELETE")] public const int Ace4Delete = 0x00010000;

	[Sharpen.JavaName("ACE4_READ_ACL")] public const int Ace4ReadAcl = 0x00020000;

	[Sharpen.JavaName("ACE4_WRITE_ACL")] public const int Ace4WriteAcl = 0x00040000;

	[Sharpen.JavaName("ACE4_WRITE_OWNER")] public const int Ace4WriteOwner = 0x00080000;

	[Sharpen.JavaName("ACE4_SYNCHRONIZE")] public const int Ace4Synchronize = 0x00100000;

	[Sharpen.JavaName("S_IFMT")] public const int SIfmt = 61440;

	// bitmask for the file type bitfields
	[Sharpen.JavaName("S_IFSOCK")] public const int SIfsock = 49152;

	// socket
	[Sharpen.JavaName("S_IFLNK")] public const int SIflnk = 40960;

	// symbolic link
	[Sharpen.JavaName("S_IFREG")] public const int SIfreg = 32768;

	// regular file
	[Sharpen.JavaName("S_IFBLK")] public const int SIfblk = 24576;

	// block device
	[Sharpen.JavaName("S_IFDIR")] public const int SIfdir = 16384;

	// directory
	[Sharpen.JavaName("S_IFCHR")] public const int SIfchr = 8192;

	// character device
	[Sharpen.JavaName("S_IFIFO")] public const int SIfifo = 4096;

	// fifo
	[Sharpen.JavaName("S_ISUID")] public const int SIsuid = 2048;

	// set UID bit
	[Sharpen.JavaName("S_ISGID")] public const int SIsgid = 1024;

	// set GID bit
	[Sharpen.JavaName("S_ISVTX")] public const int SIsvtx = 512;

	// sticky bit
	[Sharpen.JavaName("S_IRUSR")] public const int SIrusr = 256;

	[Sharpen.JavaName("S_IWUSR")] public const int SIwusr = 128;

	[Sharpen.JavaName("S_IXUSR")] public const int SIxusr = 64;

	[Sharpen.JavaName("S_IRGRP")] public const int SIrgrp = 32;

	[Sharpen.JavaName("S_IWGRP")] public const int SIwgrp = 16;

	[Sharpen.JavaName("S_IXGRP")] public const int SIxgrp = 8;

	[Sharpen.JavaName("S_IROTH")] public const int SIroth = 4;

	[Sharpen.JavaName("S_IWOTH")] public const int SIwoth = 2;

	[Sharpen.JavaName("S_IXOTH")] public const int SIxoth = 1;

	[Sharpen.JavaName("SFTP_V3")] public const int SftpV3 = 3;

	[Sharpen.JavaName("SFTP_V4")] public const int SftpV4 = 4;

	[Sharpen.JavaName("SFTP_V5")] public const int SftpV5 = 5;

	[Sharpen.JavaName("SFTP_V6")] public const int SftpV6 = 6;

	// (Some) names of known extensions
	[Sharpen.JavaName("EXT_VERSIONS")] public const string ExtVersions = "versions";

	[Sharpen.JavaName("EXT_NEWLINE")] public const string ExtNewline = "newline";

	[Sharpen.JavaName("EXT_VENDOR_ID")] public const string ExtVendorId = "vendor-id";

	[Sharpen.JavaName("EXT_SUPPORTED")] public const string ExtSupported = "supported";

	[Sharpen.JavaName("EXT_SUPPORTED2")] public const string ExtSupported2 = "supported2";

	[Sharpen.JavaName("EXT_TEXT_SEEK")] public const string ExtTextSeek = "text-seek";

	[Sharpen.JavaName("EXT_VERSION_SELECT")] public const string ExtVersionSelect = "version-select";

	[Sharpen.JavaName("EXT_COPY_FILE")] public const string ExtCopyFile = "copy-file";

	[Sharpen.JavaName("EXT_FILENAME_CHARSET")] public const string ExtFilenameCharset = "filename-charset";

	[Sharpen.JavaName("EXT_FILENAME_XLATE_CONTROL")] public const string ExtFilenameXlateControl = "filename-translation-control";

	[Sharpen.JavaName("EXT_MD5_HASH")] public const string ExtMd5Hash = "md5-hash";

	[Sharpen.JavaName("EXT_MD5_HASH_HANDLE")] public const string ExtMd5HashHandle = "md5-hash-handle";

	[Sharpen.JavaName("MD5_QUICK_HASH_SIZE")] public const int Md5QuickHashSize = 2048;

	[Sharpen.JavaName("EXT_CHECK_FILE_HANDLE")] public const string ExtCheckFileHandle = "check-file-handle";

	[Sharpen.JavaName("EXT_CHECK_FILE_NAME")] public const string ExtCheckFileName = "check-file-name";

	[Sharpen.JavaName("MIN_CHKFILE_BLOCKSIZE")] public const int MinChkfileBlocksize = 256;

	[Sharpen.JavaName("EXT_CHECK_FILE")] public const string ExtCheckFile = "check-file";

	[Sharpen.JavaName("EXT_COPY_DATA")] public const string ExtCopyData = "copy-data";

	[Sharpen.JavaName("EXT_SPACE_AVAILABLE")] public const string ExtSpaceAvailable = "space-available";

	// see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-11 section 5.4
	[Sharpen.JavaName("EXT_ACL_SUPPORTED")] public const string ExtAclSupported = "acl-supported";

	[Sharpen.JavaName("SSH_ACL_CAP_ALLOW")] public const int SshAclCapAllow = 0x00000001;

	[Sharpen.JavaName("SSH_ACL_CAP_DENY")] public const int SshAclCapDeny = 0x00000002;

	[Sharpen.JavaName("SSH_ACL_CAP_AUDIT")] public const int SshAclCapAudit = 0x00000004;

	[Sharpen.JavaName("SSH_ACL_CAP_ALARM")] public const int SshAclCapAlarm = 0x00000008;

	[Sharpen.JavaName("SSH_ACL_CAP_INHERIT_ACCESS")] public const int SshAclCapInheritAccess = 0x00000010;

	[Sharpen.JavaName("SSH_ACL_CAP_INHERIT_AUDIT_ALARM")] public const int SshAclCapInheritAuditAlarm = 0x00000020;

	[Sharpen.JavaName("MAX_SFTP_MESSAGE_LENGTH")] public const int MaxSftpMessageLength = 8 * SshConstants.SshRequiredPayloadPacketLengthSupport;

	// 256kB
	private SftpConstants() {
		throw new System.NotSupportedException("No instance");
	}

	internal sealed class LazyCommandNameHolder {
		[Sharpen.JavaName("NAMES_MAP")] internal static readonly Map<int?, string> NamesMap = Collections.UnmodifiableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SftpConstants), new PredicateLambda<Field>((f) => {
			string name = f.GetName();
			return name.StartsWithOrdinal("SSH_FXP_") && (!name.StartsWithOrdinal("SSH_FXP_RENAME_")) && (!name.StartsWithOrdinal("SSH_FXP_REALPATH_"));
		})));

		internal LazyCommandNameHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts a command value to a user-friendly name</summary>
	/// <param name="cmd">The command value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH_FXP_XXX</c> values then returns the string
	///             representation of the command's value
	/// </returns>
	public static string GetCommandMessageName(int cmd) {
		string name = SftpConstants.LazyCommandNameHolder.NamesMap.Get(cmd);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(cmd);
		}
		else {
			return name;
		}
	}

	internal sealed class LazyStatusNameHolder {
		[Sharpen.JavaName("STATUS_MAP")] internal static readonly Map<int?, string> StatusMap = Collections.UnmodifiableMap<int?, string>(LoggingUtils.GenerateMnemonicMap(typeof(SftpConstants), "SSH_FX_"));

		internal LazyStatusNameHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	/// <summary>Converts a return status value to a user-friendly name</summary>
	/// <param name="status">The status value</param>
	/// <returns>
	/// The user-friendly name - if not one of the defined <c>SSH_FX_XXX</c> values then returns the
	///                string representation of the status value
	/// </returns>
	public static string GetStatusName(int status) {
		string name = SftpConstants.LazyStatusNameHolder.StatusMap.Get(status);
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return Integer.ToString(status);
		}
		else {
			return name;
		}
	}
}

/// <summary>The constants SSH_FX_* of Java.</summary>
public enum SftpStatus {
	/// <summary>SSH_FX_OK</summary>
	Ok = 0,
	/// <summary>SSH_FX_EOF</summary>
	Eof = 1,
	/// <summary>SSH_FX_NO_SUCH_FILE</summary>
	NoSuchFile = 2,
	/// <summary>SSH_FX_PERMISSION_DENIED</summary>
	PermissionDenied = 3,
	/// <summary>SSH_FX_FAILURE</summary>
	Failure = 4,
	/// <summary>SSH_FX_BAD_MESSAGE</summary>
	BadMessage = 5,
	/// <summary>SSH_FX_NO_CONNECTION</summary>
	NoConnection = 6,
	/// <summary>SSH_FX_CONNECTION_LOST</summary>
	ConnectionLost = 7,
	/// <summary>SSH_FX_OP_UNSUPPORTED</summary>
	OpUnsupported = 8,
	/// <summary>SSH_FX_INVALID_HANDLE</summary>
	InvalidHandle = 9,
	/// <summary>SSH_FX_NO_SUCH_PATH</summary>
	NoSuchPath = 10,
	/// <summary>SSH_FX_FILE_ALREADY_EXISTS</summary>
	FileAlreadyExists = 11,
	/// <summary>SSH_FX_WRITE_PROTECT</summary>
	WriteProtect = 12,
	/// <summary>SSH_FX_NO_MEDIA</summary>
	NoMedia = 13,
	/// <summary>SSH_FX_NO_SPACE_ON_FILESYSTEM</summary>
	NoSpaceOnFilesystem = 14,
	/// <summary>SSH_FX_QUOTA_EXCEEDED</summary>
	QuotaExceeded = 15,
	/// <summary>SSH_FX_UNKNOWN_PRINCIPAL</summary>
	UnknownPrincipal = 16,
	/// <summary>SSH_FX_LOCK_CONFLICT</summary>
	LockConflict = 17,
	/// <summary>SSH_FX_DIR_NOT_EMPTY</summary>
	DirNotEmpty = 18,
	/// <summary>SSH_FX_NOT_A_DIRECTORY</summary>
	NotADirectory = 19,
	/// <summary>SSH_FX_INVALID_FILENAME</summary>
	InvalidFilename = 20,
	/// <summary>SSH_FX_LINK_LOOP</summary>
	LinkLoop = 21,
	/// <summary>SSH_FX_CANNOT_DELETE</summary>
	CannotDelete = 22,
	/// <summary>SSH_FX_INVALID_PARAMETER</summary>
	InvalidParameter = 23,
	/// <summary>SSH_FX_FILE_IS_A_DIRECTORY</summary>
	FileIsADirectory = 24,
	/// <summary>SSH_FX_BYTE_RANGE_LOCK_CONFLICT</summary>
	ByteRangeLockConflict = 25,
	/// <summary>SSH_FX_BYTE_RANGE_LOCK_REFUSED</summary>
	ByteRangeLockRefused = 26,
	/// <summary>SSH_FX_DELETE_PENDING</summary>
	DeletePending = 27,
	/// <summary>SSH_FX_FILE_CORRUPT</summary>
	FileCorrupt = 28,
	/// <summary>SSH_FX_OWNER_INVALID</summary>
	OwnerInvalid = 29,
	/// <summary>SSH_FX_GROUP_INVALID</summary>
	GroupInvalid = 30,
	/// <summary>SSH_FX_NO_MATCHING_BYTE_RANGE_LOCK</summary>
	NoMatchingByteRangeLock = 31,
}
