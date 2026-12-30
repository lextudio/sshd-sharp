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
namespace SshdSharp.Sftp.Client.Extensions.Openssh;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/*
 * Response for the &quot;statvfs@openssh.com&quot; and &quot;fstatvfs@openssh.com&quot; extension commands.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH - section 4.4</A>
 */
public class OpenSSHStatExtensionInfo {
	// The values of the f_flag bitmask
	public const long SSH_FXE_STATVFS_ST_RDONLY = 0x1;

	/* read-only */
	public const long SSH_FXE_STATVFS_ST_NOSUID = 0x2;

	/* no setuid */
	// CHECKSTYLE:OFF
	public long f_bsize;

	/* file system block size */
	public long f_frsize;

	/* fundamental fs block size */
	public long f_blocks;

	/* number of blocks (unit f_frsize) */
	public long f_bfree;

	/* free blocks in file system */
	public long f_bavail;

	/* free blocks for non-root */
	public long f_files;

	/* total file inodes */
	public long f_ffree;

	/* free file inodes */
	public long f_favail;

	/* free file inodes for to non-root */
	public long f_fsid;

	/* file system id */
	public long f_flag;

	/* bit mask of f_flag values */
	public long f_namemax;

	/* maximum filename length */
	// CHECKSTYLE:ON
	public OpenSSHStatExtensionInfo() {
	}

	public OpenSSHStatExtensionInfo(Buffer buffer) {
		Decode<OpenSSHStatExtensionInfo>(buffer, this);
	}

	public virtual B Encode<B>(B buffer) where B : Buffer {
		return Encode<B>(buffer, this);
	}

	public override int GetHashCode() {
		return NumberUtils.HashCode(this.f_bsize, this.f_frsize, this.f_blocks, this.f_bfree, this.f_bavail, this.f_files, this.f_ffree, this.f_favail, this.f_fsid, this.f_flag, this.f_namemax);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		OpenSSHStatExtensionInfo other = (OpenSSHStatExtensionInfo)obj;
		// debug breakpoint
		return this.f_bsize == other.f_bsize && this.f_frsize == other.f_frsize && this.f_blocks == other.f_blocks && this.f_bfree == other.f_bfree && this.f_bavail == other.f_bavail && this.f_files == other.f_files && this.f_ffree == other.f_ffree && this.f_favail == other.f_favail && this.f_fsid == other.f_fsid && this.f_flag == other.f_flag && this.f_namemax == other.f_namemax;
	}

	public virtual OpenSSHStatExtensionInfo Clone() {
		try {
			return ((OpenSSHStatExtensionInfo)this.GetType().Cast(MemberwiseClone()));
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Failed to close " + ToString() + ": " + e.Message);
		}
	}

	public override string ToString() {
		return "f_bsize=" + f_bsize + ",f_frsize=" + f_frsize + ",f_blocks=" + f_blocks + ",f_bfree=" + f_bfree + ",f_bavail=" + f_bavail + ",f_files=" + f_files + ",f_ffree=" + f_ffree + ",f_favail=" + f_favail + ",f_fsid=" + f_fsid + ",f_flag=0x" + Long.ToHexString(f_flag) + ",f_namemax=" + f_namemax;
	}

	public static B Encode<B>(B buffer, OpenSSHStatExtensionInfo info) where B : Buffer {
		buffer.PutLong(info.f_bsize);
		buffer.PutLong(info.f_frsize);
		buffer.PutLong(info.f_blocks);
		buffer.PutLong(info.f_bfree);
		buffer.PutLong(info.f_bavail);
		buffer.PutLong(info.f_files);
		buffer.PutLong(info.f_ffree);
		buffer.PutLong(info.f_favail);
		buffer.PutLong(info.f_fsid);
		buffer.PutLong(info.f_flag);
		buffer.PutLong(info.f_namemax);
		return buffer;
	}

	public static OpenSSHStatExtensionInfo Decode(Buffer buffer) {
		return Decode<OpenSSHStatExtensionInfo>(buffer, new OpenSSHStatExtensionInfo());
	}

	public static I Decode<I>(Buffer buffer, I info) where I : OpenSSHStatExtensionInfo {
		info.f_bsize = buffer.GetLong();
		info.f_frsize = buffer.GetLong();
		info.f_blocks = buffer.GetLong();
		info.f_bfree = buffer.GetLong();
		info.f_bavail = buffer.GetLong();
		info.f_files = buffer.GetLong();
		info.f_ffree = buffer.GetLong();
		info.f_favail = buffer.GetLong();
		info.f_fsid = buffer.GetLong();
		info.f_flag = buffer.GetLong();
		info.f_namemax = buffer.GetLong();
		return info;
	}
}
