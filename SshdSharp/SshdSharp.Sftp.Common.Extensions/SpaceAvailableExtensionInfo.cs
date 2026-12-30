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
namespace SshdSharp.Sftp.Common.Extensions;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="http://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-09.txt">DRAFT 09
 *         section 9.2</A>
 */
public class SpaceAvailableExtensionInfo {
	// CHECKSTYLE:OFF
	public long bytesOnDevice;

	public long unusedBytesOnDevice;

	public long bytesAvailableToUser;

	public long unusedBytesAvailableToUser;

	public int bytesPerAllocationUnit;

	// CHECKSTYLE:ON
	public SpaceAvailableExtensionInfo() {
	}

	public SpaceAvailableExtensionInfo(Buffer buffer) {
		Decode(buffer, this);
	}

	public SpaceAvailableExtensionInfo(FileStore store) {
		bytesOnDevice = store.GetTotalSpace();
		long unallocated = store.GetUnallocatedSpace();
		long usable = store.GetUsableSpace();
		unusedBytesOnDevice = JavaMath.Max(unallocated, usable);
		// the rest are intentionally left zero indicating "UNKNOWN"
	}

	public override int GetHashCode() {
		return NumberUtils.HashCode(bytesOnDevice, unusedBytesOnDevice, bytesAvailableToUser, unusedBytesAvailableToUser, bytesPerAllocationUnit);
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
		SpaceAvailableExtensionInfo other = (SpaceAvailableExtensionInfo)obj;
		return this.bytesOnDevice == other.bytesOnDevice && this.unusedBytesOnDevice == other.unusedBytesOnDevice && this.bytesAvailableToUser == other.bytesAvailableToUser && this.unusedBytesAvailableToUser == other.unusedBytesAvailableToUser && this.bytesPerAllocationUnit == other.bytesPerAllocationUnit;
	}

	public virtual SpaceAvailableExtensionInfo Clone() {
		try {
			return ((SpaceAvailableExtensionInfo)this.GetType().Cast(MemberwiseClone()));
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Failed to close " + ToString() + ": " + e.Message);
		}
	}

	public override string ToString() {
		return "bytesOnDevice=" + bytesOnDevice + ",unusedBytesOnDevice=" + unusedBytesOnDevice + ",bytesAvailableToUser=" + bytesAvailableToUser + ",unusedBytesAvailableToUser=" + unusedBytesAvailableToUser + ",bytesPerAllocationUnit=" + bytesPerAllocationUnit;
	}

	public static SpaceAvailableExtensionInfo Decode(Buffer buffer) {
		SpaceAvailableExtensionInfo info = new SpaceAvailableExtensionInfo();
		Decode(buffer, info);
		return info;
	}

	public static void Decode(Buffer buffer, SpaceAvailableExtensionInfo info) {
		info.bytesOnDevice = buffer.GetLong();
		info.unusedBytesOnDevice = buffer.GetLong();
		info.bytesAvailableToUser = buffer.GetLong();
		info.unusedBytesAvailableToUser = buffer.GetLong();
		info.bytesPerAllocationUnit = buffer.GetInt();
	}

	public static void Encode(Buffer buffer, SpaceAvailableExtensionInfo info) {
		buffer.PutLong(info.bytesOnDevice);
		buffer.PutLong(info.unusedBytesOnDevice);
		buffer.PutLong(info.bytesAvailableToUser);
		buffer.PutLong(info.unusedBytesAvailableToUser);
		buffer.PutUInt(info.bytesPerAllocationUnit & 0xFFFFFFFFL);
	}
}
