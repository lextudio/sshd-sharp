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
namespace SshdSharp.Sftp.Client.Extensions;

using Sharpen;
using CheckFileHandleExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.CheckFileHandleExtensionImpl;
using CheckFileNameExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.CheckFileNameExtensionImpl;
using CopyDataExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.CopyDataExtensionImpl;
using CopyFileExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.CopyFileExtensionImpl;
using FstatVfsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.FstatVfsExtensionParser;
using FsyncExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.FsyncExtensionParser;
using LimitsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.LimitsExtensionParser;
using MD5FileExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.MD5FileExtensionImpl;
using MD5HandleExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.MD5HandleExtensionImpl;
using NamedResource = SshdSharp.Common.NamedResource;
using OpenSSHFsyncExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHFsyncExtension;
using OpenSSHFsyncExtensionImpl = SshdSharp.Sftp.Client.Extensions.Openssh.Helpers.OpenSSHFsyncExtensionImpl;
using OpenSSHLimitsExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHLimitsExtension;
using OpenSSHLimitsExtensionImpl = SshdSharp.Sftp.Client.Extensions.Openssh.Helpers.OpenSSHLimitsExtensionImpl;
using OpenSSHPosixRenameExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHPosixRenameExtension;
using OpenSSHPosixRenameExtensionImpl = SshdSharp.Sftp.Client.Extensions.Openssh.Helpers.OpenSSHPosixRenameExtensionImpl;
using OpenSSHStatHandleExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHStatHandleExtension;
using OpenSSHStatHandleExtensionImpl = SshdSharp.Sftp.Client.Extensions.Openssh.Helpers.OpenSSHStatHandleExtensionImpl;
using OpenSSHStatPathExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHStatPathExtension;
using OpenSSHStatPathExtensionImpl = SshdSharp.Sftp.Client.Extensions.Openssh.Helpers.OpenSSHStatPathExtensionImpl;
using ParserUtils = SshdSharp.Sftp.Common.Extensions.ParserUtils;
using PosixRenameExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.PosixRenameExtensionParser;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SpaceAvailableExtensionImpl = SshdSharp.Sftp.Client.Extensions.Helpers.SpaceAvailableExtensionImpl;
using StatVfsExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.StatVfsExtensionParser;

public abstract class BuiltinSftpClientExtensions : Sharpen.Enum, SftpClientExtensionFactory {
	internal sealed class BuiltinSftpClientExtensions_1 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_1(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override CopyFileExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new CopyFileExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("COPY_FILE")] public static readonly BuiltinSftpClientExtensions CopyFile = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_1(SftpConstants.ExtCopyFile, typeof(CopyFileExtension)).Init("COPY_FILE", 0);

	internal sealed class BuiltinSftpClientExtensions_2 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_2(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override CopyDataExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new CopyDataExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("COPY_DATA")] public static readonly BuiltinSftpClientExtensions CopyData = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_2(SftpConstants.ExtCopyData, typeof(CopyDataExtension)).Init("COPY_DATA", 1);

	internal sealed class BuiltinSftpClientExtensions_3 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_3(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override MD5FileExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new MD5FileExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("MD5_FILE")] public static readonly BuiltinSftpClientExtensions Md5File = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_3(SftpConstants.ExtMd5Hash, typeof(MD5FileExtension)).Init("MD5_FILE", 2);

	internal sealed class BuiltinSftpClientExtensions_4 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_4(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override MD5HandleExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new MD5HandleExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("MD5_HANDLE")] public static readonly BuiltinSftpClientExtensions Md5Handle = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_4(SftpConstants.ExtMd5HashHandle, typeof(MD5HandleExtension)).Init("MD5_HANDLE", 3);

	internal sealed class BuiltinSftpClientExtensions_5 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_5(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override CheckFileNameExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new CheckFileNameExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("CHECK_FILE_NAME")] public static readonly BuiltinSftpClientExtensions CheckFileName = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_5(SftpConstants.ExtCheckFileName, typeof(CheckFileNameExtension)).Init("CHECK_FILE_NAME", 4);

	internal sealed class BuiltinSftpClientExtensions_6 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_6(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override CheckFileHandleExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new CheckFileHandleExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("CHECK_FILE_HANDLE")] public static readonly BuiltinSftpClientExtensions CheckFileHandle = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_6(SftpConstants.ExtCheckFileHandle, typeof(CheckFileHandleExtension)).Init("CHECK_FILE_HANDLE", 5);

	internal sealed class BuiltinSftpClientExtensions_7 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_7(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override SpaceAvailableExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new SpaceAvailableExtensionImpl(client, raw, ParserUtils.SupportedExtensions(parsed));
		}
	}

	[Sharpen.JavaName("SPACE_AVAILABLE")] public static readonly BuiltinSftpClientExtensions SpaceAvailable = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_7(SftpConstants.ExtSpaceAvailable, typeof(SpaceAvailableExtension)).Init("SPACE_AVAILABLE", 6);

	internal sealed class BuiltinSftpClientExtensions_8 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_8(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override OpenSSHFsyncExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new OpenSSHFsyncExtensionImpl(client, raw, extensions);
		}
	}

	[Sharpen.JavaName("OPENSSH_FSYNC")] public static readonly BuiltinSftpClientExtensions OpensshFsync = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_8(FsyncExtensionParser.NAME, typeof(OpenSSHFsyncExtension)).Init("OPENSSH_FSYNC", 7);

	internal sealed class BuiltinSftpClientExtensions_9 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_9(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override OpenSSHStatHandleExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new OpenSSHStatHandleExtensionImpl(client, raw, extensions);
		}
	}

	[Sharpen.JavaName("OPENSSH_STAT_HANDLE")] public static readonly BuiltinSftpClientExtensions OpensshStatHandle = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_9(FstatVfsExtensionParser.NAME, typeof(OpenSSHStatHandleExtension)).Init("OPENSSH_STAT_HANDLE", 8);

	internal sealed class BuiltinSftpClientExtensions_10 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_10(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override OpenSSHStatPathExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new OpenSSHStatPathExtensionImpl(client, raw, extensions);
		}
	}

	[Sharpen.JavaName("OPENSSH_STAT_PATH")] public static readonly BuiltinSftpClientExtensions OpensshStatPath = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_10(StatVfsExtensionParser.NAME, typeof(OpenSSHStatPathExtension)).Init("OPENSSH_STAT_PATH", 9);

	internal sealed class BuiltinSftpClientExtensions_11 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_11(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override OpenSSHPosixRenameExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new OpenSSHPosixRenameExtensionImpl(client, raw, extensions);
		}
	}

	[Sharpen.JavaName("OPENSSH_POSIX_RENAME")] public static readonly BuiltinSftpClientExtensions OpensshPosixRename = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_11(PosixRenameExtensionParser.NAME, typeof(OpenSSHPosixRenameExtension)).Init("OPENSSH_POSIX_RENAME", 10);

	internal sealed class BuiltinSftpClientExtensions_12 : BuiltinSftpClientExtensions {
		internal BuiltinSftpClientExtensions_12(string base0_, System.Type base1_) : base(base0_, base1_) {
		}

		// co-variant return
		public override OpenSSHLimitsExtension Create(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed) {
			return new OpenSSHLimitsExtensionImpl(client, raw, extensions);
		}
	}

	[Sharpen.JavaName("OPENSSH_LIMITS")] public static readonly BuiltinSftpClientExtensions OpensshLimits = (BuiltinSftpClientExtensions)new BuiltinSftpClientExtensions_12(LimitsExtensionParser.NAME, typeof(OpenSSHLimitsExtension)).Init("OPENSSH_LIMITS", 11);

	private static readonly BuiltinSftpClientExtensions[] values_ = { CopyFile, CopyData, Md5File, Md5Handle, CheckFileName, CheckFileHandle, SpaceAvailable, OpensshFsync, OpensshStatHandle, OpensshStatPath, OpensshPosixRename, OpensshLimits };

	public static BuiltinSftpClientExtensions[] Values() {
		return (BuiltinSftpClientExtensions[])values_.Clone();
	}

	public static BuiltinSftpClientExtensions ValueOf(string name) {
		return (BuiltinSftpClientExtensions)Sharpen.Enum.ValueOf(typeof(BuiltinSftpClientExtensions), name);
	}

	public static readonly Set<BuiltinSftpClientExtensions> VALUES = Collections.UnmodifiableSet<BuiltinSftpClientExtensions>(EnumSet.AllOf<BuiltinSftpClientExtensions>(typeof(BuiltinSftpClientExtensions)));

	private readonly string name;

	private readonly System.Type type;

	internal BuiltinSftpClientExtensions(string name, System.Type type) {
		this.name = name;
		this.type = type;
	}

	public string Name => name;

	public System.Type Type => type;

	public static BuiltinSftpClientExtensions FromName(string n) {
		return NamedResource.FindByName<BuiltinSftpClientExtensions>(n, Strings.CASE_INSENSITIVE_ORDER, VALUES);
	}

	public static BuiltinSftpClientExtensions FromInstance(object o) {
		return FromType((o == null) ? null : o.GetType());
	}

	public static BuiltinSftpClientExtensions FromType(System.Type type) {
		if ((type == null) || (!(typeof(SftpClientExtension)).IsAssignableFrom(type))) {
			return null;
		}
		// the base class is assignable to everybody so we cannot distinguish between the enum(s)
		if (typeof(SftpClientExtension) == type) {
			return null;
		}
		foreach (BuiltinSftpClientExtensions v in VALUES) {
			System.Type vt = v.Type;
			if (vt.IsAssignableFrom(type)) {
				return v;
			}
		}
		return null;
	}

	public abstract SftpClientExtension Create(SftpClient a0, RawSftpClient a1, Map<string, byte[]> a2, Map<string, object> a3);
}
