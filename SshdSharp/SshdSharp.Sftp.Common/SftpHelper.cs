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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using DefaultGroupPrincipal = SshdSharp.Sftp.Server.DefaultGroupPrincipal;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using InvalidHandleException = SshdSharp.Sftp.Server.InvalidHandleException;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using SshConstants = SshdSharp.Common.SshConstants;
using UnixDateFormat = SshdSharp.Sftp.Server.UnixDateFormat;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public sealed class SftpHelper {
	[Sharpen.JavaName("DEFAULT_SUBSTATUS_MESSAGE")] public static readonly Map<int?, string> DefaultSubstatusMessage;

	// Regular expression for a plausibility check in isUnixPermissions. It requires at least two "rwx" triples,
	// but the "x" position may actually be any character (could be s, S, t, T, or any vendor-specific extension.
	//
	// Moreover, Win32-OpenSSH uses '*' for permissions not applicable on Windows.
	[Sharpen.JavaName("UNIX_PERMISSIONS_START")] private static readonly Pattern UnixPermissionsStart;

	private SftpHelper() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <summary>
	/// Retrieves the end-of-file indicator for <c>SSH_FXP_DATA</c> responses, provided the version is at least 6, and
	/// the buffer has enough available data
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to retrieve the data from</param>
	/// <param name="version">The SFTP version being used</param>
	/// <returns>The indicator value - <c>null</c> if none retrieved</returns>
	public static bool? GetEndOfFileIndicatorValue(Buffer buffer, int version) {
		return (version < SftpConstants.SftpV6) || (buffer.Available() < 1) ? null : buffer.GetBoolean();
	}

	/// <summary>
	/// Retrieves the end-of-list indicator for <c>SSH_FXP_NAME</c> responses, provided the version is at least 6, and
	/// the buffer has enough available data
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to retrieve the data from</param>
	/// <param name="version">The SFTP version being used</param>
	/// <returns>The indicator value - <c>null</c> if none retrieved</returns>
	/// <seealso cref="SftpHelper.IndicateEndOfNamesList"/>
	public static bool? GetEndOfListIndicatorValue(Buffer buffer, int version) {
		return (version < SftpConstants.SftpV6) || (buffer.Available() < 1) ? null : buffer.GetBoolean();
	}

	/// <summary>
	/// Appends the end-of-list=<c>TRUE</c> indicator for <c>SSH_FXP_NAME</c> responses, provided the version is at
	/// least 6 and the feature is enabled
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to append the indicator</param>
	/// <param name="version">The SFTP version being used</param>
	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query whether to enable the feature</param>
	/// <returns>The actual indicator value used - <c>null</c> if none appended</returns>
	/// <seealso cref="SftpHelper.IndicateEndOfNamesList"/>
	public static bool? IndicateEndOfNamesList(Buffer buffer, int version, IPropertyResolver resolver) {
		return IndicateEndOfNamesList(buffer, version, resolver, true);
	}

	/// <summary>
	/// Appends the end-of-list indicator for <c>SSH_FXP_NAME</c> responses, provided the version is at least 6, the
	/// feature is enabled and the indicator value is not <c>null</c>
	/// </summary>
	/// <param name="buffer">The <see cref="Buffer"/> to append the indicator</param>
	/// <param name="version">The SFTP version being used</param>
	/// <param name="resolver">The <see cref="IPropertyResolver"/> to query whether to enable the feature</param>
	/// <param name="indicatorValue">The indicator value - <c>null</c> means don't append the indicator</param>
	/// <returns>The actual indicator value used - <c>null</c> if none appended</returns>
	/// <seealso cref="SftpModuleProperties.AppendEndOfListIndicator"/>
	public static bool? IndicateEndOfNamesList(Buffer buffer, int version, IPropertyResolver resolver, bool indicatorValue) {
		if (version < SftpConstants.SftpV6) {
			return null;
		}
		if (!SftpModuleProperties.AppendEndOfListIndicator.GetRequired(resolver).Value) {
			return null;
		}
		buffer.PutBoolean(indicatorValue);
		return indicatorValue;
	}

	/// <summary>Writes a file / folder's attributes to a buffer</summary>
	/// <typeparam name="B">Type of <see cref="Buffer"/> being updated</typeparam>
	/// <param name="buffer">The target buffer instance</param>
	/// <param name="version">The output encoding version</param>
	/// <param name="attributes">The <c>Map</c> of attributes</param>
	/// <returns>The updated buffer</returns>
	/// <seealso cref="SftpHelper.WriteAttrsV3"/>
	/// <seealso cref="SftpHelper.WriteAttrsV4"/>
	public static B WriteAttrs<B>(B buffer, int version, Map<string, object> attributes) where B : Buffer {
		if (version == SftpConstants.SftpV3) {
			return WriteAttrsV3<B>(buffer, version, attributes);
		}
		else if (version >= SftpConstants.SftpV4) {
			return WriteAttrsV4<B>(buffer, version, attributes);
		}
		else {
			throw new System.InvalidOperationException("Unsupported SFTP version: " + version);
		}
	}

	/// <summary>Writes the retrieved file / directory attributes in V3 format</summary>
	/// <typeparam name="B">Type of <see cref="Buffer"/> being updated</typeparam>
	/// <param name="buffer">The target buffer instance</param>
	/// <param name="version">The actual version - must be <see cref="SftpConstants.SftpV3"/></param>
	/// <param name="attributes">The <c>Map</c> of attributes</param>
	/// <returns>The updated buffer</returns>
	public static B WriteAttrsV3<B>(B buffer, int version, Map<string, object> attributes) where B : Buffer {
		ValidateUtils.CheckTrue(version == SftpConstants.SftpV3, "Illegal version: %d", version);
		bool isReg = GetBool((bool?)attributes.Get(IoUtils.RegfileViewAttr));
		bool isDir = GetBool((bool?)attributes.Get(IoUtils.DirectoryViewAttr));
		bool isLnk = GetBool((bool?)attributes.Get(IoUtils.SymlinkViewAttr));
		Collection<PosixFilePermission> perms = (Collection<PosixFilePermission>)(object)attributes.Get(IoUtils.PermissionsViewAttr);
		object size = (object)attributes.Get(IoUtils.SizeViewAttr);
		FileTime lastModifiedTime = (FileTime)attributes.Get(IoUtils.LastmodTimeViewAttr);
		FileTime lastAccessTime = (FileTime)attributes.Get(IoUtils.LastaccTimeViewAttr);
		Map<string, byte[]> extensions = (Map<string, byte[]>)(object)attributes.Get(IoUtils.ExtendedViewAttr);
		int flags = (size != null ? SftpConstants.SshFilexferAttrSize : 0) | (attributes.ContainsKey(IoUtils.UseridViewAttr) && attributes.ContainsKey(IoUtils.GroupidViewAttr) ? SftpConstants.SshFilexferAttrUidgid : 0) | ((perms != null) ? SftpConstants.SshFilexferAttrPermissions : 0) | (((lastModifiedTime != null) && (lastAccessTime != null)) ? SftpConstants.SshFilexferAttrAcmodtime : 0) | ((extensions != null) ? SftpConstants.SshFilexferAttrExtended : 0);
		buffer.PutInt(flags);
		if ((flags & SftpConstants.SshFilexferAttrSize) != 0) {
			buffer.PutLong(Number.LongValue(size));
		}
		if ((flags & SftpConstants.SshFilexferAttrUidgid) != 0) {
			buffer.PutInt(Number.IntValue(((object)attributes.Get(IoUtils.UseridViewAttr))));
			buffer.PutInt(Number.IntValue(((object)attributes.Get(IoUtils.GroupidViewAttr))));
		}
		if ((flags & SftpConstants.SshFilexferAttrPermissions) != 0) {
			buffer.PutInt(AttributesToPermissions(isReg, isDir, isLnk, perms));
		}
		if ((flags & SftpConstants.SshFilexferAttrAcmodtime) != 0) {
			buffer = WriteTime<B>(buffer, version, flags, lastAccessTime);
			buffer = WriteTime<B>(buffer, version, flags, lastModifiedTime);
		}
		if ((flags & SftpConstants.SshFilexferAttrExtended) != 0) {
			buffer = WriteExtensions(buffer, extensions);
		}
		return buffer;
	}

	/// <summary>Writes the retrieved file / directory attributes in V4+ format</summary>
	/// <typeparam name="B">Type of <see cref="Buffer"/> being updated</typeparam>
	/// <param name="buffer">The target buffer instance</param>
	/// <param name="version">The actual version - must be at least <see cref="SftpConstants.SftpV4"/></param>
	/// <param name="attributes">The <c>Map</c> of attributes</param>
	/// <returns>The updated buffer</returns>
	public static B WriteAttrsV4<B>(B buffer, int version, Map<string, object> attributes) where B : Buffer {
		ValidateUtils.CheckTrue(version >= SftpConstants.SftpV4, "Illegal version: %d", version);
		bool isReg = GetBool((bool?)attributes.Get(IoUtils.RegfileViewAttr));
		bool isDir = GetBool((bool?)attributes.Get(IoUtils.DirectoryViewAttr));
		bool isLnk = GetBool((bool?)attributes.Get(IoUtils.SymlinkViewAttr));
		Collection<PosixFilePermission> perms = (Collection<PosixFilePermission>)(object)attributes.Get(IoUtils.PermissionsViewAttr);
		object size = (object)attributes.Get(IoUtils.SizeViewAttr);
		FileTime lastModifiedTime = (FileTime)attributes.Get(IoUtils.LastmodTimeViewAttr);
		FileTime lastAccessTime = (FileTime)attributes.Get(IoUtils.LastaccTimeViewAttr);
		FileTime creationTime = (FileTime)attributes.Get(IoUtils.CreateTimeViewAttr);
		Collection<AclEntry> acl = (Collection<AclEntry>)(object)attributes.Get(IoUtils.AclViewAttr);
		Map<string, byte[]> extensions = (Map<string, byte[]>)(object)attributes.Get(IoUtils.ExtendedViewAttr);
		int flags = (((isReg || isLnk) && (size != null)) ? SftpConstants.SshFilexferAttrSize : 0) | ((attributes.ContainsKey(IoUtils.OwnerViewAttr) && attributes.ContainsKey(IoUtils.GroupViewAttr)) ? SftpConstants.SshFilexferAttrOwnergroup : 0) | ((perms != null) ? SftpConstants.SshFilexferAttrPermissions : 0) | ((lastModifiedTime != null) ? SftpConstants.SshFilexferAttrModifytime : 0) | ((creationTime != null) ? SftpConstants.SshFilexferAttrCreatetime : 0) | ((lastAccessTime != null) ? SftpConstants.SshFilexferAttrAccesstime : 0) | ((acl != null) ? SftpConstants.SshFilexferAttrAcl : 0) | ((extensions != null) ? SftpConstants.SshFilexferAttrExtended : 0);
		buffer.PutInt(flags);
		buffer.PutByte((byte)(isReg ? SftpConstants.SshFilexferTypeRegular : isDir ? SftpConstants.SshFilexferTypeDirectory : isLnk ? SftpConstants.SshFilexferTypeSymlink : SftpConstants.SshFilexferTypeUnknown));
		if ((flags & SftpConstants.SshFilexferAttrSize) != 0) {
			buffer.PutLong(Number.LongValue(size));
		}
		if ((flags & SftpConstants.SshFilexferAttrOwnergroup) != 0) {
			buffer.PutString(Objects.ToString(attributes.Get(IoUtils.OwnerViewAttr), SftpUniversalOwnerAndGroup.Owner.Name));
			buffer.PutString(Objects.ToString(attributes.Get(IoUtils.GroupViewAttr), SftpUniversalOwnerAndGroup.Group.Name));
		}
		if ((flags & SftpConstants.SshFilexferAttrPermissions) != 0) {
			buffer.PutInt(AttributesToPermissions(isReg, isDir, isLnk, perms));
		}
		if ((flags & SftpConstants.SshFilexferAttrAccesstime) != 0) {
			buffer = WriteTime<B>(buffer, version, flags, lastAccessTime);
		}
		if ((flags & SftpConstants.SshFilexferAttrCreatetime) != 0) {
			buffer = WriteTime<B>(buffer, version, flags, creationTime);
		}
		if ((flags & SftpConstants.SshFilexferAttrModifytime) != 0) {
			buffer = WriteTime<B>(buffer, version, flags, lastModifiedTime);
		}
		if ((flags & SftpConstants.SshFilexferAttrAcl) != 0) {
			buffer = WriteACLs<B>(buffer, version, acl);
		}
		// TODO: ctime
		// TODO: bits
		if ((flags & SftpConstants.SshFilexferAttrExtended) != 0) {
			buffer = WriteExtensions(buffer, extensions);
		}
		return buffer;
	}

	public static B WriteAttributes<B>(B buffer, ISftpClient.Attributes attributes, int sftpVersion) where B : Buffer {
		int flagsMask = 0;
		Collection<ISftpClient.Attribute> flags = Objects.RequireNonNull<ISftpClient.Attributes>(attributes, "No attributes").Flags;
		if (sftpVersion == SftpConstants.SftpV3) {
			foreach (ISftpClient.Attribute a in flags) {
				switch (a.Ordinal()) {
				case 0 /* Size */:
					flagsMask |= SftpConstants.SshFilexferAttrSize;
					break;
				case 1 /* UidGid */:
					flagsMask |= SftpConstants.SshFilexferAttrUidgid;
					break;
				case 2 /* Perms */:
					flagsMask |= SftpConstants.SshFilexferAttrPermissions;
					break;
				case 4 /* AccessTime */:
					if (flags.Contains(ISftpClient.Attribute.ModifyTime)) {
						flagsMask |= SftpConstants.SshFilexferAttrAcmodtime;
					}
					break;
				case 5 /* ModifyTime */:
					if (flags.Contains(ISftpClient.Attribute.AccessTime)) {
						flagsMask |= SftpConstants.SshFilexferAttrAcmodtime;
					}
					break;
				case 8 /* Extensions */:
					flagsMask |= SftpConstants.SshFilexferAttrExtended;
					break;
				default:
					break;
					// do nothing
				}
			}
			buffer.PutInt(flagsMask);
			if ((flagsMask & SftpConstants.SshFilexferAttrSize) != 0) {
				buffer.PutLong(attributes.GetSize());
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrUidgid) != 0) {
				buffer.PutInt(attributes.UserId);
				buffer.PutInt(attributes.GroupId);
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrPermissions) != 0) {
				buffer.PutInt(attributes.Permissions);
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrAcmodtime) != 0) {
				buffer = WriteTime<B>(buffer, sftpVersion, flagsMask, attributes.GetAccessTime());
				buffer = WriteTime<B>(buffer, sftpVersion, flagsMask, attributes.GetModifyTime());
			}
		}
		else if (sftpVersion >= SftpConstants.SftpV4) {
			foreach (ISftpClient.Attribute a in flags) {
				switch (a.Ordinal()) {
				case 0 /* Size */:
					flagsMask |= SftpConstants.SshFilexferAttrSize;
					break;
				case 3 /* OwnerGroup */:
					{
						/*
						 * According to
						 * https://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-13.txt
						 * section 7.5
						 *
						 * If either the owner or group field is zero length, the field should be considered absent, and no
						 * change should be made to that specific field during a modification operation.
						 */
						string owner = attributes.GetOwner();
						string group = attributes.GetGroup();
						if (GenericUtils.IsNotEmpty(Strings.Chars(owner)) && GenericUtils.IsNotEmpty(Strings.Chars(group))) {
							flagsMask |= SftpConstants.SshFilexferAttrOwnergroup;
						}
						break;
					}
				case 2 /* Perms */:
					flagsMask |= SftpConstants.SshFilexferAttrPermissions;
					break;
				case 4 /* AccessTime */:
					flagsMask |= SftpConstants.SshFilexferAttrAccesstime;
					break;
				case 5 /* ModifyTime */:
					flagsMask |= SftpConstants.SshFilexferAttrModifytime;
					break;
				case 6 /* CreateTime */:
					flagsMask |= SftpConstants.SshFilexferAttrCreatetime;
					break;
				case 7 /* Acl */:
					flagsMask |= SftpConstants.SshFilexferAttrAcl;
					break;
				case 8 /* Extensions */:
					flagsMask |= SftpConstants.SshFilexferAttrExtended;
					break;
				default:
					break;
					// do nothing
				}
			}
			buffer.PutInt(flagsMask);
			buffer.PutByte((byte)attributes.Type);
			if ((flagsMask & SftpConstants.SshFilexferAttrSize) != 0) {
				buffer.PutLong(attributes.GetSize());
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrOwnergroup) != 0) {
				string owner = attributes.GetOwner();
				buffer.PutString(owner);
				string group = attributes.GetGroup();
				buffer.PutString(group);
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrPermissions) != 0) {
				buffer.PutInt(attributes.Permissions);
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrAccesstime) != 0) {
				buffer = WriteTime<B>(buffer, sftpVersion, flagsMask, attributes.GetAccessTime());
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrCreatetime) != 0) {
				buffer = WriteTime<B>(buffer, sftpVersion, flagsMask, attributes.GetCreateTime());
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrModifytime) != 0) {
				buffer = WriteTime<B>(buffer, sftpVersion, flagsMask, attributes.GetModifyTime());
			}
			if ((flagsMask & SftpConstants.SshFilexferAttrAcl) != 0) {
				buffer = WriteACLs<B>(buffer, sftpVersion, attributes.GetAcl());
			}
			// TODO: for v5 ? 6? add CTIME (see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-16 - v6)
		}
		else {
			throw new System.NotSupportedException("writeAttributes(" + attributes + ") unsupported version: " + sftpVersion);
		}
		if ((flagsMask & SftpConstants.SshFilexferAttrExtended) != 0) {
			buffer = WriteExtensions(buffer, attributes.GetExtensions());
		}
		return buffer;
	}

	/// <param name="bool">The <c>Boolean</c> value</param>
	/// <returns>
	/// <c>true</c> it the argument is non-<c>null</c> and its <c>Boolean.booleanValue()</c> is
	///              <c>true</c>
	/// </returns>
	public static bool GetBool(bool? @bool) {
		return @bool != null && @bool.Value;
	}

	/// <summary>Converts a file / folder's attributes into a mask</summary>
	/// <param name="isReg"><c>true</c> if this is a normal file</param>
	/// <param name="isDir"><c>true</c> if this is a directory</param>
	/// <param name="isLnk"><c>true</c> if this is a symbolic link</param>
	/// <param name="perms">The file / folder's access <c>PosixFilePermission</c>s</param>
	/// <returns>A mask encoding the file / folder's attributes</returns>
	public static int AttributesToPermissions(bool isReg, bool isDir, bool isLnk, Collection<PosixFilePermission> perms) {
		int pf = 0;
		if (perms != null) {
			foreach (PosixFilePermission p in perms) {
				switch (p.Ordinal()) {
				case 0 /* OWNER_READ */:
					pf |= SftpConstants.SIrusr;
					break;
				case 1 /* OWNER_WRITE */:
					pf |= SftpConstants.SIwusr;
					break;
				case 2 /* OWNER_EXECUTE */:
					pf |= SftpConstants.SIxusr;
					break;
				case 3 /* GROUP_READ */:
					pf |= SftpConstants.SIrgrp;
					break;
				case 4 /* GROUP_WRITE */:
					pf |= SftpConstants.SIwgrp;
					break;
				case 5 /* GROUP_EXECUTE */:
					pf |= SftpConstants.SIxgrp;
					break;
				case 6 /* OTHERS_READ */:
					pf |= SftpConstants.SIroth;
					break;
				case 7 /* OTHERS_WRITE */:
					pf |= SftpConstants.SIwoth;
					break;
				case 8 /* OTHERS_EXECUTE */:
					pf |= SftpConstants.SIxoth;
					break;
				default:
					break;
					// ignored
				}
			}
		}
		pf |= isReg ? SftpConstants.SIfreg : 0;
		pf |= isDir ? SftpConstants.SIfdir : 0;
		pf |= isLnk ? SftpConstants.SIflnk : 0;
		return pf;
	}

	/// <summary>Converts a POSIX permissions mask to a file type value</summary>
	/// <param name="perms">The POSIX permissions mask</param>
	/// <returns>The file type - see <c>SSH_FILEXFER_TYPE_xxx</c> values</returns>
	public static int PermissionsToFileType(int perms) {
		switch (perms & SftpConstants.SIfmt) {
		case SftpConstants.SIflnk:
			return SftpConstants.SshFilexferTypeSymlink;
		case SftpConstants.SIfreg:
			return SftpConstants.SshFilexferTypeRegular;
		case SftpConstants.SIfdir:
			return SftpConstants.SshFilexferTypeDirectory;
		case SftpConstants.SIfsock:
			return SftpConstants.SshFilexferTypeSocket;
		case SftpConstants.SIfblk:
			return SftpConstants.SshFilexferTypeBlockDevice;
		case SftpConstants.SIfchr:
			return SftpConstants.SshFilexferTypeCharDevice;
		case SftpConstants.SIfifo:
			return SftpConstants.SshFilexferTypeFifo;
		default:
			return SftpConstants.SshFilexferTypeUnknown;
		}
	}

	/// <summary>Converts a file type into a POSIX permission mask value</summary>
	/// <param name="type">File type - see <c>SSH_FILEXFER_TYPE_xxx</c> values</param>
	/// <returns>The matching POSIX permission mask value</returns>
	public static int FileTypeToPermission(int type) {
		switch (type) {
		case SftpConstants.SshFilexferTypeRegular:
			return SftpConstants.SIfreg;
		case SftpConstants.SshFilexferTypeDirectory:
			return SftpConstants.SIfdir;
		case SftpConstants.SshFilexferTypeSymlink:
			return SftpConstants.SIflnk;
		case SftpConstants.SshFilexferTypeSocket:
			return SftpConstants.SIfsock;
		case SftpConstants.SshFilexferTypeBlockDevice:
			return SftpConstants.SIfblk;
		case SftpConstants.SshFilexferTypeCharDevice:
			return SftpConstants.SIfchr;
		case SftpConstants.SshFilexferTypeFifo:
			return SftpConstants.SIfifo;
		default:
			return 0;
		}
	}

	/// <summary>Converts a POSIX/Linux file type indicator (as if obtained by "ls -l") to a file type.</summary>
	/// <param name="ch">character to convert</param>
	/// <returns>the file type</returns>
	public static int FileTypeFromChar(char ch) {
		switch (ch) {
		case '-':
			return SftpConstants.SshFilexferTypeRegular;
		case 'd':
			return SftpConstants.SshFilexferTypeDirectory;
		case 'l':
			return SftpConstants.SshFilexferTypeSymlink;
		case 's':
			return SftpConstants.SshFilexferTypeSocket;
		case 'b':
			return SftpConstants.SshFilexferTypeBlockDevice;
		case 'c':
			return SftpConstants.SshFilexferTypeCharDevice;
		case 'p':
			return SftpConstants.SshFilexferTypeFifo;
		default:
			return SftpConstants.SshFilexferTypeUnknown;
		}
	}

	/// <summary>
	/// Fills in missing information in the attributes if an SFTP v3 long name is available. If missing information
	/// cannot be extracted from the long name, it is not filled in, but no error or exception is generated.
	/// </summary>
	/// <param name="attrs"><see cref="ISftpClient.Attributes"/> to complete, if necessary</param>
	/// <param name="longName">to use to find missing information, may be <c>null</c> or empty.</param>
	/// <returns><c>attrs</c></returns>
	/// <remarks>
	/// The SFTP draft RFC discourages parsing a long name to extract information and states the attributes should be
	/// used instead. But some SFTP v3 servers do not send all information in the attributes... for instance the
	/// SolarWinds SFTP server on Windows does not include the file type flags in the permissions. The only way to
	/// determine the file type is then to look at the permissions string in the long name.
	/// </remarks>
	public static ISftpClient.Attributes Complete(ISftpClient.Attributes attrs, string longName) {
		if (!GenericUtils.IsEmpty(Strings.Chars(longName))) {
			if (attrs.Type == SftpConstants.SshFilexferTypeUnknown && (attrs.Permissions & SftpConstants.SIfmt) == 0 && IsUnixPermissions(longName)) {
				// Some SFTP v3 servers do not send the file type flags in the permissions. The draft RFC does not
				// explicitly say they should be included... The first character determines the file type.
				int type = FileTypeFromChar(longName[0]);
				if (type != SftpConstants.SshFilexferTypeUnknown) {
					attrs.Type = type;
					attrs.Permissions = attrs.Permissions | FileTypeToPermission(type);
				}
			}
			attrs.SetLongName(longName);
		}
		return attrs;
	}

	private static bool IsUnixPermissions(string longName) {
		// Some plausibility checks. The SFTP draft RFC only gives a recommended format for "longname",
		// not all SFTP servers might follow it.
		int i = longName.IndexOfOrdinal(' ');
		if (i < 6 || i > 11) {
			// POSIX permissions should be 10 characters. However, sometimes there may be an additional character,
			// like '@' on OS X to indicate extended permissions. So we allow 11. We also don't require the full
			// 9 characters for user-group-others; at least the SolarWind SFTP server for Windows has a bug an omits
			// the executable flag for 'others'. So be generous and require at least 7 characters (one file type,
			// and at least two triplets).
			return false;
		}
		return UnixPermissionsStart.Matcher(Strings.Chars(longName.SubstringTo(0, i))).Matches();
	}

	/// <summary>Translates a mask of permissions into its enumeration values equivalents</summary>
	/// <param name="perms">The permissions mask</param>
	/// <returns>A <c>Set</c> of the equivalent <c>PosixFilePermission</c>s</returns>
	public static Set<PosixFilePermission> PermissionsToAttributes(int perms) {
		Set<PosixFilePermission> p = EnumSet.NoneOf<PosixFilePermission>(typeof(PosixFilePermission));
		if ((perms & SftpConstants.SIrusr) != 0) {
			p.Add(PosixFilePermission.OWNER_READ);
		}
		if ((perms & SftpConstants.SIwusr) != 0) {
			p.Add(PosixFilePermission.OWNER_WRITE);
		}
		if ((perms & SftpConstants.SIxusr) != 0) {
			p.Add(PosixFilePermission.OWNER_EXECUTE);
		}
		if ((perms & SftpConstants.SIrgrp) != 0) {
			p.Add(PosixFilePermission.GROUP_READ);
		}
		if ((perms & SftpConstants.SIwgrp) != 0) {
			p.Add(PosixFilePermission.GROUP_WRITE);
		}
		if ((perms & SftpConstants.SIxgrp) != 0) {
			p.Add(PosixFilePermission.GROUP_EXECUTE);
		}
		if ((perms & SftpConstants.SIroth) != 0) {
			p.Add(PosixFilePermission.OTHERS_READ);
		}
		if ((perms & SftpConstants.SIwoth) != 0) {
			p.Add(PosixFilePermission.OTHERS_WRITE);
		}
		if ((perms & SftpConstants.SIxoth) != 0) {
			p.Add(PosixFilePermission.OTHERS_EXECUTE);
		}
		return p;
	}

	/// <summary>Returns the most adequate sub-status for the provided exception</summary>
	/// <param name="t">The thrown <c>Throwable</c></param>
	/// <returns>The matching sub-status</returns>
	public static int ResolveSubstatus(System.Exception t) {
		if ((t is NoSuchFileException) || (t is System.IO.FileNotFoundException)) {
			return SftpConstants.SshFxNoSuchFile;
		}
		else if (t is InvalidHandleException) {
			return SftpConstants.SshFxInvalidHandle;
		}
		else if (t is FileAlreadyExistsException) {
			return SftpConstants.SshFxFileAlreadyExists;
		}
		else if (t is DirectoryNotEmptyException) {
			return SftpConstants.SshFxDirNotEmpty;
		}
		else if (t is NotDirectoryException) {
			return SftpConstants.SshFxNotADirectory;
		}
		else if (t is AccessDeniedException) {
			return SftpConstants.SshFxPermissionDenied;
		}
		else if (t is System.IO.EndOfStreamException) {
			return SftpConstants.SshFxEof;
		}
		else if (t is OverlappingFileLockException) {
			return SftpConstants.SshFxLockConflict;
		}
		else if ((t is System.NotSupportedException) || (t is UnknownServiceException)) {
			return SftpConstants.SshFxOpUnsupported;
		}
		else if (t is InvalidPathException) {
			return SftpConstants.SshFxInvalidFilename;
		}
		else if (t is System.ArgumentException) {
			return SftpConstants.SshFxInvalidParameter;
		}
		else if (t is UserPrincipalNotFoundException) {
			return SftpConstants.SshFxUnknownPrincipal;
		}
		else if (t is FileSystemLoopException) {
			return SftpConstants.SshFxLinkLoop;
		}
		else if (t is SftpException) {
			return ((SftpException)t).Status;
		}
		else {
			return SftpConstants.SshFxFailure;
		}
	}

	public static string ResolveStatusMessage(int subStatus) {
		string message = DefaultSubstatusMessage.Get(subStatus);
		return GenericUtils.IsEmpty(Strings.Chars(message)) ? ("Unknown error: " + subStatus) : message;
	}

	public static NavigableMap<string, object> ReadAttrs(Buffer buffer, int version) {
		NavigableMap<string, object> attrs = new TreeMap<string, object>(Strings.CASE_INSENSITIVE_ORDER);
		int flags = buffer.GetInt();
		if (version >= SftpConstants.SftpV4) {
			int type = buffer.GetUByte();
			switch (type) {
			case SftpConstants.SshFilexferTypeRegular:
				attrs.Put(IoUtils.RegfileViewAttr, Boolean.TRUE);
				break;
			case SftpConstants.SshFilexferTypeDirectory:
				attrs.Put(IoUtils.DirectoryViewAttr, Boolean.TRUE);
				break;
			case SftpConstants.SshFilexferTypeSymlink:
				attrs.Put(IoUtils.SymlinkViewAttr, Boolean.TRUE);
				break;
			case SftpConstants.SshFilexferTypeSocket:
			case SftpConstants.SshFilexferTypeCharDevice:
			case SftpConstants.SshFilexferTypeBlockDevice:
			case SftpConstants.SshFilexferTypeFifo:
				attrs.Put(IoUtils.OtherfileViewAttr, Boolean.TRUE);
				break;
			default:
				break;
				// ignored
			}
		}
		if ((flags & SftpConstants.SshFilexferAttrSize) != 0) {
			attrs.Put(IoUtils.SizeViewAttr, buffer.GetLong());
		}
		if (version == SftpConstants.SftpV3) {
			if ((flags & SftpConstants.SshFilexferAttrUidgid) != 0) {
				attrs.Put(IoUtils.UseridViewAttr, buffer.GetInt());
				attrs.Put(IoUtils.GroupidViewAttr, buffer.GetInt());
			}
		}
		else {
			if ((version >= SftpConstants.SftpV6) && ((flags & SftpConstants.SshFilexferAttrAllocationSize) != 0)) {
				long allocSize = buffer.GetLong();
				// TODO handle allocation size
			}
			if ((flags & SftpConstants.SshFilexferAttrOwnergroup) != 0) {
				attrs.Put(IoUtils.OwnerViewAttr, new DefaultGroupPrincipal(buffer.GetString()));
				attrs.Put(IoUtils.GroupViewAttr, new DefaultGroupPrincipal(buffer.GetString()));
			}
		}
		if ((flags & SftpConstants.SshFilexferAttrPermissions) != 0) {
			attrs.Put(IoUtils.PermissionsViewAttr, PermissionsToAttributes(buffer.GetInt()));
		}
		if (version == SftpConstants.SftpV3) {
			if ((flags & SftpConstants.SshFilexferAttrAcmodtime) != 0) {
				attrs.Put(IoUtils.LastaccTimeViewAttr, ReadTime(buffer, version, flags));
				attrs.Put(IoUtils.LastmodTimeViewAttr, ReadTime(buffer, version, flags));
			}
		}
		else if (version >= SftpConstants.SftpV4) {
			if ((flags & SftpConstants.SshFilexferAttrAccesstime) != 0) {
				attrs.Put(IoUtils.LastaccTimeViewAttr, ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SshFilexferAttrCreatetime) != 0) {
				attrs.Put(IoUtils.CreateTimeViewAttr, ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SshFilexferAttrModifytime) != 0) {
				attrs.Put(IoUtils.LastmodTimeViewAttr, ReadTime(buffer, version, flags));
			}
			// modification time sub-seconds
			if ((version >= SftpConstants.SftpV6) && (flags & SftpConstants.SshFilexferAttrCtime) != 0) {
				attrs.Put("ctime", ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SshFilexferAttrAcl) != 0) {
				attrs.Put(IoUtils.AclViewAttr, ReadACLs(buffer, version));
			}
			if ((flags & SftpConstants.SshFilexferAttrBits) != 0) {
				int bits = buffer.GetInt();
				int valid = unchecked((int)0xffffffff);
				if (version >= SftpConstants.SftpV6) {
					valid = buffer.GetInt();
				}
				// TODO: handle attrib bits
			}
			if (version >= SftpConstants.SftpV6) {
				if ((flags & SftpConstants.SshFilexferAttrTextHint) != 0) {
					bool text = buffer.GetBoolean();
					// TODO: handle text
				}
				if ((flags & SftpConstants.SshFilexferAttrMimeType) != 0) {
					string mimeType = buffer.GetString();
					// TODO: handle mime-type
				}
				if ((flags & SftpConstants.SshFilexferAttrLinkCount) != 0) {
					int nlink = buffer.GetInt();
					// TODO: handle link-count
				}
				if ((flags & SftpConstants.SshFilexferAttrUntranslatedName) != 0) {
					string untranslated = buffer.GetString();
					// TODO: handle untranslated-name
				}
			}
		}
		if ((flags & SftpConstants.SshFilexferAttrExtended) != 0) {
			attrs.Put(IoUtils.ExtendedViewAttr, ReadExtensions(buffer));
		}
		return attrs;
	}

	public static NavigableMap<string, byte[]> ReadExtensions(Buffer buffer) {
		int count = buffer.GetInt();
		// Protect against malicious or malformed packets
		if ((count < 0) || (count > SshConstants.SshRequiredPayloadPacketLengthSupport)) {
			throw new System.IndexOutOfRangeException("Illogical extensions count: " + count);
		}
		// NOTE
		NavigableMap<string, byte[]> extended = new TreeMap<string, byte[]>(Strings.CASE_INSENSITIVE_ORDER);
		for (int i = 1; i <= count; i++) {
			string key = buffer.GetString();
			byte[] val = buffer.GetBytes();
			byte[] prev = extended.Put(key, val);
			ValidateUtils.CheckTrue(prev == null, "Duplicate values for extended key=%s", key);
		}
		return extended;
	}

	public static B WriteExtensions<B, T0_, T1_>(B buffer, Map<T0_, T1_> extensions) where B : Buffer {
		int numExtensions = MapEntryUtils.Size(extensions);
		buffer.PutUInt(numExtensions);
		if (numExtensions <= 0) {
			return buffer;
		}
		foreach (var ee in extensions.EntrySet()) {
			object key = Objects.RequireNonNull<object>(ee.GetKey(), "No extension type");
			object value = Objects.RequireNonNull<object>(ee.GetValue(), "No extension value");
			buffer.PutString(key.ToString());
			if (value is byte[]) {
				buffer.PutBytes((byte[])value);
			}
			else {
				buffer.PutString(value.ToString());
			}
		}
		return buffer;
	}

	public static NavigableMap<string, string> ToStringExtensions(Map<string, object> extensions) {
		if (MapEntryUtils.IsEmpty(extensions)) {
			return Collections.EmptyNavigableMap<string, string>();
		}
		// NOTE: even though extensions are probably case sensitive we do not allow duplicate name that differs only in
		// case
		NavigableMap<string, string> map = new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER);
		foreach (var ee in extensions.EntrySet()) {
			object key = Objects.RequireNonNull<object>(ee.GetKey(), "No extension type");
			object value = ValidateUtils.CheckNotNull<object>(ee.GetValue(), "No value for extension=%s", key);
			string prev = map.Put(key.ToString(), (value is byte[]) ? Strings.New((byte[])value, StandardCharsets.UTF_8) : value.ToString());
			ValidateUtils.CheckTrue(prev == null, "Multiple values for extension=%s", key);
		}
		return map;
	}

	public static NavigableMap<string, byte[]> ToBinaryExtensions(Map<string, string> extensions) {
		if (MapEntryUtils.IsEmpty(extensions)) {
			return Collections.EmptyNavigableMap<string, byte[]>();
		}
		// NOTE: even though extensions are probably case sensitive we do not allow duplicate name that differs only in
		// case
		NavigableMap<string, byte[]> map = new TreeMap<string, byte[]>(Strings.CASE_INSENSITIVE_ORDER);
		extensions.ForEach(new BiConsumerLambda<string, string>((key, value) => {
			ValidateUtils.CheckNotNull<string>(value, "No value for extension=%s", key);
			byte[] prev = map.Put(key, value.GetBytes(StandardCharsets.UTF_8));
			ValidateUtils.CheckTrue(prev == null, "Multiple values for extension=%s", key);
		}));
		return map;
	}

	// for v4,5 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-05#page-15
	// for v6 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-21
	public static List<AclEntry> ReadACLs(Buffer buffer, int version) {
		int aclSize = buffer.GetInt();
		// Protect against malicious or malformed packets
		if ((aclSize < 0) || (aclSize > (2 * SshConstants.SshRequiredPayloadPacketLengthSupport))) {
			throw new System.IndexOutOfRangeException("Illogical ACL entries size: " + aclSize);
		}
		int startPos = buffer.Rpos();
		Buffer aclBuffer = new ByteArrayBuffer(buffer.Array(), startPos, aclSize, true);
		List<AclEntry> acl = DecodeACLs(aclBuffer, version);
		buffer.Rpos(startPos + aclSize);
		return acl;
	}

	public static List<AclEntry> DecodeACLs(Buffer buffer, int version) {
		int aclFlags = 0;
		// TODO handle ACL flags
		if (version >= SftpConstants.SftpV6) {
			aclFlags = buffer.GetInt();
		}
		int count = buffer.GetInt();
		/*
		 * NOTE: although the value is defined as UINT32 we do not expected a count greater than several hundreds +
		 * protect against malicious or corrupted packets
		 */
		if ((count < 0) || (count > SshConstants.SshRequiredPayloadPacketLengthSupport)) {
			throw new System.IndexOutOfRangeException("Illogical ACL entries count: " + count);
		}
		ValidateUtils.CheckTrue(count >= 0, "Invalid ACL entries count: %d", count);
		if (count == 0) {
			return Collections.EmptyList<AclEntry>();
		}
		List<AclEntry> acls = new ArrayList<AclEntry>(count);
		for (int i = 1; i <= count; i++) {
			int aclType = buffer.GetInt();
			int aclFlag = buffer.GetInt();
			int aclMask = buffer.GetInt();
			string aclWho = buffer.GetString();
			acls.Add(BuildAclEntry(aclType, aclFlag, aclMask, aclWho));
		}
		return acls;
	}

	public static AclEntry BuildAclEntry(int aclType, int aclFlag, int aclMask, string aclWho) {
		UserPrincipal who = new DefaultGroupPrincipal(aclWho);
		return AclEntry.NewBuilder().SetType(ValidateUtils.CheckNotNull<AclEntryType>(DecodeAclEntryType(aclType), "Unknown ACL type: %d", aclType)).SetFlags(DecodeAclFlags(aclFlag)).SetPermissions(DecodeAclMask(aclMask)).SetPrincipal(who).Build();
	}

	/// <param name="aclType">The <c>ACE4_ACCESS_xxx_ACE_TYPE</c> value</param>
	/// <returns>The matching <c>AclEntryType</c> or <c>null</c> if unknown value</returns>
	public static AclEntryType DecodeAclEntryType(int aclType) {
		switch (aclType) {
		case SftpConstants.Ace4AccessAllowedAceType:
			return AclEntryType.ALLOW;
		case SftpConstants.Ace4AccessDeniedAceType:
			return AclEntryType.DENY;
		case SftpConstants.Ace4SystemAuditAceType:
			return AclEntryType.AUDIT;
		case SftpConstants.Ace4SystemAlarmAceType:
			return AclEntryType.ALARM;
		default:
			return null;
		}
	}

	public static Set<AclEntryFlag> DecodeAclFlags(int aclFlag) {
		Set<AclEntryFlag> flags = EnumSet.NoneOf<AclEntryFlag>(typeof(AclEntryFlag));
		if ((aclFlag & SftpConstants.Ace4FileInheritAce) != 0) {
			flags.Add(AclEntryFlag.FILE_INHERIT);
		}
		if ((aclFlag & SftpConstants.Ace4DirectoryInheritAce) != 0) {
			flags.Add(AclEntryFlag.DIRECTORY_INHERIT);
		}
		if ((aclFlag & SftpConstants.Ace4NoPropagateInheritAce) != 0) {
			flags.Add(AclEntryFlag.NO_PROPAGATE_INHERIT);
		}
		if ((aclFlag & SftpConstants.Ace4InheritOnlyAce) != 0) {
			flags.Add(AclEntryFlag.INHERIT_ONLY);
		}
		return flags;
	}

	public static Set<AclEntryPermission> DecodeAclMask(int aclMask) {
		Set<AclEntryPermission> mask = EnumSet.NoneOf<AclEntryPermission>(typeof(AclEntryPermission));
		if ((aclMask & SftpConstants.Ace4ReadData) != 0) {
			mask.Add(AclEntryPermission.READ_DATA);
		}
		if ((aclMask & SftpConstants.Ace4ListDirectory) != 0) {
			mask.Add(AclEntryPermission.LIST_DIRECTORY);
		}
		if ((aclMask & SftpConstants.Ace4WriteData) != 0) {
			mask.Add(AclEntryPermission.WRITE_DATA);
		}
		if ((aclMask & SftpConstants.Ace4AddFile) != 0) {
			mask.Add(AclEntryPermission.ADD_FILE);
		}
		if ((aclMask & SftpConstants.Ace4AppendData) != 0) {
			mask.Add(AclEntryPermission.APPEND_DATA);
		}
		if ((aclMask & SftpConstants.Ace4AddSubdirectory) != 0) {
			mask.Add(AclEntryPermission.ADD_SUBDIRECTORY);
		}
		if ((aclMask & SftpConstants.Ace4ReadNamedAttrs) != 0) {
			mask.Add(AclEntryPermission.READ_NAMED_ATTRS);
		}
		if ((aclMask & SftpConstants.Ace4WriteNamedAttrs) != 0) {
			mask.Add(AclEntryPermission.WRITE_NAMED_ATTRS);
		}
		if ((aclMask & SftpConstants.Ace4Execute) != 0) {
			mask.Add(AclEntryPermission.EXECUTE);
		}
		if ((aclMask & SftpConstants.Ace4DeleteChild) != 0) {
			mask.Add(AclEntryPermission.DELETE_CHILD);
		}
		if ((aclMask & SftpConstants.Ace4ReadAttributes) != 0) {
			mask.Add(AclEntryPermission.READ_ATTRIBUTES);
		}
		if ((aclMask & SftpConstants.Ace4WriteAttributes) != 0) {
			mask.Add(AclEntryPermission.WRITE_ATTRIBUTES);
		}
		if ((aclMask & SftpConstants.Ace4Delete) != 0) {
			mask.Add(AclEntryPermission.DELETE);
		}
		if ((aclMask & SftpConstants.Ace4ReadAcl) != 0) {
			mask.Add(AclEntryPermission.READ_ACL);
		}
		if ((aclMask & SftpConstants.Ace4WriteAcl) != 0) {
			mask.Add(AclEntryPermission.WRITE_ACL);
		}
		if ((aclMask & SftpConstants.Ace4WriteOwner) != 0) {
			mask.Add(AclEntryPermission.WRITE_OWNER);
		}
		if ((aclMask & SftpConstants.Ace4Synchronize) != 0) {
			mask.Add(AclEntryPermission.SYNCHRONIZE);
		}
		return mask;
	}

	public static B WriteACLs<B>(B buffer, int version, Collection<AclEntry> acl) where B : Buffer {
		int lenPos = buffer.Wpos();
		buffer.PutUInt(0L);
		// length placeholder
		EncodeACLs<B>(buffer, version, acl);
		BufferUtils.UpdateLengthPlaceholder(buffer, lenPos);
		return buffer;
	}

	public static B EncodeACLs<B>(B buffer, int version, Collection<AclEntry> acl) where B : Buffer {
		Objects.RequireNonNull<Collection<AclEntry>>(acl, "No ACL");
		if (version >= SftpConstants.SftpV6) {
			buffer.PutUInt(0L);
			// TODO handle ACL flags
		}
		int numEntries = GenericUtils.Size(acl);
		buffer.PutInt(numEntries);
		if (numEntries > 0) {
			foreach (AclEntry e in acl) {
				WriteAclEntry<B>(buffer, e);
			}
		}
		return buffer;
	}

	public static B WriteAclEntry<B>(B buffer, AclEntry acl) where B : Buffer {
		Objects.RequireNonNull<AclEntry>(acl, "No ACL");
		AclEntryType type = acl.Type();
		int aclType = EncodeAclEntryType(type);
		ValidateUtils.CheckTrue(aclType >= 0, "Unknown ACL type: %s", type);
		buffer.PutInt(aclType);
		buffer.PutInt(EncodeAclFlags(acl.Flags()));
		buffer.PutInt(EncodeAclMask(acl.Permissions()));
		Principal user = acl.Principal();
		buffer.PutString(user.GetName());
		return buffer;
	}

	/// <summary>Returns the equivalent SFTP value for the ACL type</summary>
	/// <param name="type">The <c>AclEntryType</c></param>
	/// <returns>The equivalent <c>ACE_SYSTEM_xxx_TYPE</c> or negative if <c>null</c> or unknown type</returns>
	public static int EncodeAclEntryType(AclEntryType type) {
		if (type == null) {
			return Integer.MIN_VALUE;
		}
		switch (type.Ordinal()) {
		case 3 /* ALARM */:
			return SftpConstants.Ace4SystemAlarmAceType;
		case 0 /* ALLOW */:
			return SftpConstants.Ace4AccessAllowedAceType;
		case 2 /* AUDIT */:
			return SftpConstants.Ace4SystemAuditAceType;
		case 1 /* DENY */:
			return SftpConstants.Ace4AccessDeniedAceType;
		default:
			return -1;
		}
	}

	public static long EncodeAclFlags(Collection<AclEntryFlag> flags) {
		if (GenericUtils.IsEmpty(flags)) {
			return 0L;
		}
		long aclFlag = 0L;
		if (flags.Contains(AclEntryFlag.FILE_INHERIT)) {
			aclFlag |= SftpConstants.Ace4FileInheritAce;
		}
		if (flags.Contains(AclEntryFlag.DIRECTORY_INHERIT)) {
			aclFlag |= SftpConstants.Ace4DirectoryInheritAce;
		}
		if (flags.Contains(AclEntryFlag.NO_PROPAGATE_INHERIT)) {
			aclFlag |= SftpConstants.Ace4NoPropagateInheritAce;
		}
		if (flags.Contains(AclEntryFlag.INHERIT_ONLY)) {
			aclFlag |= SftpConstants.Ace4InheritOnlyAce;
		}
		return aclFlag;
	}

	public static long EncodeAclMask(Collection<AclEntryPermission> mask) {
		if (GenericUtils.IsEmpty(mask)) {
			return 0L;
		}
		long aclMask = 0L;
		if (mask.Contains(AclEntryPermission.READ_DATA)) {
			aclMask |= SftpConstants.Ace4ReadData;
		}
		if (mask.Contains(AclEntryPermission.LIST_DIRECTORY)) {
			aclMask |= SftpConstants.Ace4ListDirectory;
		}
		if (mask.Contains(AclEntryPermission.WRITE_DATA)) {
			aclMask |= SftpConstants.Ace4WriteData;
		}
		if (mask.Contains(AclEntryPermission.ADD_FILE)) {
			aclMask |= SftpConstants.Ace4AddFile;
		}
		if (mask.Contains(AclEntryPermission.APPEND_DATA)) {
			aclMask |= SftpConstants.Ace4AppendData;
		}
		if (mask.Contains(AclEntryPermission.ADD_SUBDIRECTORY)) {
			aclMask |= SftpConstants.Ace4AddSubdirectory;
		}
		if (mask.Contains(AclEntryPermission.READ_NAMED_ATTRS)) {
			aclMask |= SftpConstants.Ace4ReadNamedAttrs;
		}
		if (mask.Contains(AclEntryPermission.WRITE_NAMED_ATTRS)) {
			aclMask |= SftpConstants.Ace4WriteNamedAttrs;
		}
		if (mask.Contains(AclEntryPermission.EXECUTE)) {
			aclMask |= SftpConstants.Ace4Execute;
		}
		if (mask.Contains(AclEntryPermission.DELETE_CHILD)) {
			aclMask |= SftpConstants.Ace4DeleteChild;
		}
		if (mask.Contains(AclEntryPermission.READ_ATTRIBUTES)) {
			aclMask |= SftpConstants.Ace4ReadAttributes;
		}
		if (mask.Contains(AclEntryPermission.WRITE_ATTRIBUTES)) {
			aclMask |= SftpConstants.Ace4WriteAttributes;
		}
		if (mask.Contains(AclEntryPermission.DELETE)) {
			aclMask |= SftpConstants.Ace4Delete;
		}
		if (mask.Contains(AclEntryPermission.READ_ACL)) {
			aclMask |= SftpConstants.Ace4ReadAcl;
		}
		if (mask.Contains(AclEntryPermission.WRITE_ACL)) {
			aclMask |= SftpConstants.Ace4WriteAcl;
		}
		if (mask.Contains(AclEntryPermission.WRITE_OWNER)) {
			aclMask |= SftpConstants.Ace4WriteOwner;
		}
		if (mask.Contains(AclEntryPermission.SYNCHRONIZE)) {
			aclMask |= SftpConstants.Ace4Synchronize;
		}
		return aclMask;
	}

	/// <summary>Encodes a <c>FileTime</c> value into a buffer</summary>
	/// <typeparam name="B">Type of <see cref="Buffer"/> being updated</typeparam>
	/// <param name="buffer">The target buffer instance</param>
	/// <param name="version">The encoding version</param>
	/// <param name="flags">The encoding flags</param>
	/// <param name="time">The value to encode</param>
	/// <returns>The updated buffer</returns>
	public static B WriteTime<B>(B buffer, int version, int flags, FileTime time) where B : Buffer {
		// for v3 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-02#page-8
		// for v6 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-16
		if (version >= SftpConstants.SftpV4) {
			buffer.PutLong(time.To(TimeUnit.SECONDS));
			if ((flags & SftpConstants.SshFilexferAttrSubsecondTimes) != 0) {
				buffer.PutInt(time.ToInstant().GetNano());
			}
		}
		else {
			buffer.PutInt(time.To(TimeUnit.SECONDS));
		}
		return buffer;
	}

	/// <summary>Decodes a <c>FileTime</c> value from a buffer</summary>
	/// <param name="buffer">The source <see cref="Buffer"/></param>
	/// <param name="version">The encoding version</param>
	/// <param name="flags">The encoding flags</param>
	/// <returns>The decoded value</returns>
	public static FileTime ReadTime(Buffer buffer, int version, int flags) {
		// for v3 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-02#page-8
		// for v6 see https://tools.ietf.org/html/draft-ietf-secsh-filexfer-13#page-16
		long secs;
		if (version >= SftpConstants.SftpV4) {
			secs = buffer.GetLong();
			if ((flags & SftpConstants.SshFilexferAttrSubsecondTimes) != 0) {
				long nanos = buffer.GetUInt();
				if (nanos != 0) {
					try {
						return FileTime.From(Instant.OfEpochSecond(secs, nanos));
					}
					catch (DateTimeException e) {
						// Beyond Instant range; drop nanos
					}
					catch (System.ArithmeticException e) {
						// Beyond Instant range; drop nanos
					}
				}
			}
		}
		else {
			secs = buffer.GetUInt();
		}
		return FileTime.From(secs, TimeUnit.SECONDS);
	}

	/// <summary>Creates an &quot;ls -l&quot; compatible long name string</summary>
	/// <param name="shortName">The short file name - can also be &quot;.&quot; or &quot;..&quot;</param>
	/// <param name="attributes">The file's attributes - e.g., size, owner, permissions, etc.</param>
	/// <returns>
	/// A <c>String</c> representing the &quot;long&quot; file name as per
	///                    SFTP version 3 - section
	///                    7
	/// </returns>
	public static string GetLongName(string shortName, Map<string, object> attributes) {
		string owner = Objects.ToString(attributes.Get(IoUtils.OwnerViewAttr), null);
		string username = OsUtils.GetCanonicalUser(owner);
		if (GenericUtils.IsEmpty(Strings.Chars(username))) {
			username = SftpUniversalOwnerAndGroup.Owner.Name;
		}
		string group = Objects.ToString(attributes.Get(IoUtils.GroupViewAttr), null);
		group = OsUtils.ResolveCanonicalGroup(group, owner);
		if (GenericUtils.IsEmpty(Strings.Chars(group))) {
			group = SftpUniversalOwnerAndGroup.Group.Name;
		}
		object length = (object)attributes.Get(IoUtils.SizeViewAttr);
		if (length == null) {
			length = 0L;
		}
		string lengthString = Strings.Format("%1$8s", length);
		string linkCount = Objects.ToString(attributes.Get(IoUtils.NumlinksViewAttr), null);
		if (GenericUtils.IsEmpty(Strings.Chars(linkCount))) {
			linkCount = "1";
		}
		bool? isDirectory = (bool?)attributes.Get(IoUtils.DirectoryViewAttr);
		bool? isLink = (bool?)attributes.Get(IoUtils.SymlinkViewAttr);
		Set<PosixFilePermission> perms = (Set<PosixFilePermission>)(object)attributes.Get(IoUtils.PermissionsViewAttr);
		if (perms == null) {
			perms = EnumSet.NoneOf<PosixFilePermission>(typeof(PosixFilePermission));
		}
		string permsString = PosixFilePermissions.ToString(perms);
		string timeStamp = UnixDateFormat.GetUnixDate((FileTime)attributes.Get(IoUtils.LastmodTimeViewAttr));
		StringBuilder sb = new StringBuilder(GenericUtils.Length(Strings.Chars(linkCount)) + GenericUtils.Length(Strings.Chars(username)) + GenericUtils.Length(Strings.Chars(group)) + GenericUtils.Length(Strings.Chars(timeStamp)) + GenericUtils.Length(Strings.Chars(lengthString)) + GenericUtils.Length(Strings.Chars(permsString)) + GenericUtils.Length(Strings.Chars(shortName)) + Integer.SIZE);
		sb.Append(GetBool(isDirectory) ? 'd' : (GetBool(isLink) ? 'l' : '-')).Append(permsString);
		sb.Append(' ');
		for (int index = linkCount.Length; index < 3; index++) {
			sb.Append(' ');
		}
		sb.Append(linkCount);
		sb.Append(' ').Append(username);
		for (int index = username.Length; index < 8; index++) {
			sb.Append(' ');
		}
		sb.Append(' ').Append(group);
		for (int index = group.Length; index < 8; index++) {
			sb.Append(' ');
		}
		sb.Append(' ').Append(lengthString).Append(' ').Append(timeStamp).Append(' ').Append(shortName);
		return sb.ToString();
	}

	static SftpHelper() {
		{
			Map<int?, string> map = new TreeMap<int?, string>(Comparator.NaturalOrder<int?>());
			map.Put(SftpConstants.SshFxOk, "Success");
			map.Put(SftpConstants.SshFxEof, "End of file");
			map.Put(SftpConstants.SshFxNoSuchFile, "No such file or directory");
			map.Put(SftpConstants.SshFxPermissionDenied, "Permission denied");
			map.Put(SftpConstants.SshFxFailure, "General failure");
			map.Put(SftpConstants.SshFxBadMessage, "Bad message data");
			map.Put(SftpConstants.SshFxNoConnection, "No connection to server");
			map.Put(SftpConstants.SshFxConnectionLost, "Connection lost");
			map.Put(SftpConstants.SshFxOpUnsupported, "Unsupported operation requested");
			map.Put(SftpConstants.SshFxInvalidHandle, "Invalid handle value");
			map.Put(SftpConstants.SshFxNoSuchPath, "No such path");
			map.Put(SftpConstants.SshFxFileAlreadyExists, "File/Directory already exists");
			map.Put(SftpConstants.SshFxWriteProtect, "File/Directory is write-protected");
			map.Put(SftpConstants.SshFxNoMedia, "No such meadia");
			map.Put(SftpConstants.SshFxNoSpaceOnFilesystem, "No space left on device");
			map.Put(SftpConstants.SshFxQuotaExceeded, "Quota exceeded");
			map.Put(SftpConstants.SshFxUnknownPrincipal, "Unknown user/group");
			map.Put(SftpConstants.SshFxLockConflict, "Lock conflict");
			map.Put(SftpConstants.SshFxDirNotEmpty, "Directory not empty");
			map.Put(SftpConstants.SshFxNotADirectory, "Accessed location is not a directory");
			map.Put(SftpConstants.SshFxInvalidFilename, "Invalid filename");
			map.Put(SftpConstants.SshFxLinkLoop, "Link loop");
			map.Put(SftpConstants.SshFxCannotDelete, "Cannot remove");
			map.Put(SftpConstants.SshFxInvalidParameter, "Invalid parameter");
			map.Put(SftpConstants.SshFxFileIsADirectory, "Accessed location is a directory");
			map.Put(SftpConstants.SshFxByteRangeLockConflict, "Range lock conflict");
			map.Put(SftpConstants.SshFxByteRangeLockRefused, "Range lock refused");
			map.Put(SftpConstants.SshFxDeletePending, "Delete pending");
			map.Put(SftpConstants.SshFxFileCorrupt, "Corrupted file/directory");
			map.Put(SftpConstants.SshFxOwnerInvalid, "Invalid file/directory owner");
			map.Put(SftpConstants.SshFxGroupInvalid, "Invalid file/directory group");
			map.Put(SftpConstants.SshFxNoMatchingByteRangeLock, "No matching byte range lock");
			DefaultSubstatusMessage = Collections.UnmodifiableMap<int?, string>(map);
		}
		UnixPermissionsStart = Pattern.Compile("[-dlcbps][-r][-w][-a-zA-Z*][-r*][-w*][-a-zA-Z*].*");
	}
}
