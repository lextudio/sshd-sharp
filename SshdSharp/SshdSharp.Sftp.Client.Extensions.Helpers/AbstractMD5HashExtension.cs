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
namespace SshdSharp.Sftp.Client.Extensions.Helpers;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractMD5HashExtension : AbstractSftpClientExtension {
	protected internal AbstractMD5HashExtension(string name, SftpClient client, RawSftpClient raw, Collection<string> extras) : base(name, client, raw, extras) {
	}

	protected internal virtual byte[] DoGetHash(object target, long offset, long length, byte[] quickHash) {
		Buffer buffer = GetCommandBuffer(target, Long.SIZE + 2 * Long.BYTES + Integer.BYTES + NumberUtils.Length(quickHash));
		string opcode = GetName();
		PutTarget(buffer, target);
		buffer.PutLong(offset);
		buffer.PutLong(length);
		buffer.PutBytes((quickHash == null) ? GenericUtils.EMPTY_BYTE_ARRAY : quickHash);
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("doGetHash({})[{}] - offset={}, length={}, quick-hash={}", opcode, (target is CharSequence) ? target : BufferUtils.ToHex(BufferUtils.EMPTY_HEX_SEPARATOR, (byte[])target), offset, length, BufferUtils.ToHex(':', quickHash));
		}
		buffer = CheckExtendedReplyBuffer(Receive(SendExtendedCommand(buffer)));
		if (buffer == null) {
			throw new StreamCorruptedException("Missing extended reply data");
		}
		string targetType = buffer.GetString();
		if (Strings.CASE_INSENSITIVE_ORDER.Compare(targetType, opcode) != 0) {
			throw new StreamCorruptedException("Mismatched reply target type: expected=" + opcode + ", actual=" + targetType);
		}
		byte[] hashValue = buffer.GetBytes();
		if (debugEnabled) {
			log.Debug("doGetHash({})[{}] - offset={}, length={}, quick-hash={} - result={}", opcode, target, offset, length, BufferUtils.ToHex(':', quickHash), BufferUtils.ToHex(':', hashValue));
		}
		return hashValue;
	}
}
