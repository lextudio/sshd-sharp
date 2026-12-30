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
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * Response for the &quot;limits@openssh.com&quot; request
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH - section 4.8</A>
 */
public class OpenSSHLimitsExtensionInfo {
	// CHECKSTYLE:OFF
	/* The total number of bytes in a single SFTP packet. */
	public long maxPacketLength;

	/*
	 * The largest length in a SSH_FXP_READ packet. Even if the client requests a larger size,\
	 * servers will usually respond with a shorter SSH_FXP_DATA packet
	 */
	public long maxReadLength;

	/* The largest length in a SSH_FXP_WRITE packet the server will accept */
	public long maxWriteLength;

	/*
	 * The maximum number of active handles that the server allows (e.g. handles created
	 * by SSH_FXP_OPEN and SSH_FXP_OPENDIR packets). If the server doesn't enforce a
	 * specific limit, then the field may be set to 0. This implies the server relies on
	 * the OS to enforce limits (e.g. available memory or file handles), and such limits
	 * might be dynamic. The client SHOULD take care to not try to exceed reasonable limits.
	 */
	public long maxOpenHandles;

	// CHECKSTYLE:ON
	public OpenSSHLimitsExtensionInfo() {
	}

	public OpenSSHLimitsExtensionInfo(Buffer buffer) {
		Decode<OpenSSHLimitsExtensionInfo>(buffer, this);
	}

	public OpenSSHLimitsExtensionInfo(PropertyResolver resolver) {
		Fill<OpenSSHLimitsExtensionInfo>(resolver, this);
	}

	public virtual B Encode<B>(B buffer) where B : Buffer {
		return Encode<B>(buffer, this);
	}

	public override int GetHashCode() {
		return NumberUtils.HashCode(maxPacketLength, maxReadLength, maxWriteLength, maxOpenHandles);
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
		OpenSSHLimitsExtensionInfo other = (OpenSSHLimitsExtensionInfo)obj;
		return (this.maxPacketLength == other.maxPacketLength) && (this.maxReadLength == other.maxReadLength) && (this.maxWriteLength == other.maxWriteLength) && (this.maxOpenHandles == other.maxOpenHandles);
	}

	public virtual OpenSSHLimitsExtensionInfo Clone() {
		try {
			return ((OpenSSHLimitsExtensionInfo)this.GetType().Cast(MemberwiseClone()));
		}
		catch (System.NotSupportedException e) {
			throw new System.NotSupportedException("Failed to close " + ToString() + ": " + e.Message);
		}
	}

	public override string ToString() {
		return "maxPacketLength=" + maxPacketLength + ", maxReadLength=" + maxReadLength + ", maxWriteLength=" + maxWriteLength + ", maxOpenHandles=" + maxOpenHandles;
	}

	public static B Encode<B>(B buffer, OpenSSHLimitsExtensionInfo info) where B : Buffer {
		buffer.PutLong(info.maxPacketLength);
		buffer.PutLong(info.maxReadLength);
		buffer.PutLong(info.maxWriteLength);
		buffer.PutLong(info.maxOpenHandles);
		return buffer;
	}

	public static I Decode<I>(Buffer buffer, I info) where I : OpenSSHLimitsExtensionInfo {
		info.maxPacketLength = buffer.GetLong();
		info.maxReadLength = buffer.GetLong();
		info.maxWriteLength = buffer.GetLong();
		info.maxOpenHandles = buffer.GetLong();
		return info;
	}

	public static I Fill<I>(PropertyResolver resolver, I info) where I : OpenSSHLimitsExtensionInfo {
		info.maxReadLength = SftpModuleProperties.MAX_READDATA_PACKET_LENGTH.GetRequired(resolver).Value;
		info.maxWriteLength = SftpModuleProperties.MAX_WRITEDATA_PACKET_LENGTH.GetRequired(resolver).Value;
		info.maxPacketLength = JavaMath.Max(info.maxReadLength, info.maxWriteLength) + SshConstants.SSH_PACKET_HEADER_LEN + (3 * Integer.BYTES);
		info.maxOpenHandles = SftpModuleProperties.MAX_OPEN_HANDLES_PER_SESSION.GetRequired(resolver).Value;
		/*
		 * Quote:
		 *
		 *      If the server doesn't enforce a specific limit, then the field may be set to 0.
		 *      This implies the server relies on the OS to enforce limits.
		 */
		if (info.maxOpenHandles >= (Integer.MAX_VALUE - 1)) {
			info.maxOpenHandles = 0;
		}
		return info;
	}
}
