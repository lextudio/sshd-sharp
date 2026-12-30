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
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractCheckFileExtension : AbstractSftpClientExtension {
	protected internal AbstractCheckFileExtension(string name, SftpClient client, RawSftpClient raw, Collection<string> extras) : base(name, client, raw, extras) {
	}

	protected internal virtual AbstractMap.SimpleImmutableEntry<string, Collection<byte[]>> DoGetHash(object target, Collection<string> algorithms, long offset, long length, int blockSize) {
		Buffer buffer = GetCommandBuffer(target, (sbyte)Byte.MAX_VALUE);
		PutTarget(buffer, target);
		buffer.PutString(GenericUtils.Join<string>(algorithms, ','));
		buffer.PutLong(offset);
		buffer.PutLong(length);
		buffer.PutUInt(blockSize);
		if (log.IsDebugEnabled()) {
			log.Debug("doGetHash({})[{}] - offset={}, length={}, block-size={}", GetName(), (target is CharSequence) ? target : BufferUtils.ToHex(BufferUtils.EMPTY_HEX_SEPARATOR, (byte[])target), offset, length, blockSize);
		}
		buffer = CheckExtendedReplyBuffer(Receive(SendExtendedCommand(buffer)));
		if (buffer == null) {
			throw new StreamCorruptedException("Missing extended reply data");
		}
		string targetType = buffer.GetString();
		if (Strings.CASE_INSENSITIVE_ORDER.Compare(targetType, SftpConstants.EXT_CHECK_FILE) != 0) {
			throw new StreamCorruptedException("Mismatched reply type: expected=" + SftpConstants.EXT_CHECK_FILE + ", actual=" + targetType);
		}
		string algo = buffer.GetString();
		Collection<byte[]> hashes = new LinkedList<byte[]>();
		while (buffer.Available() > 0) {
			byte[] hashValue = buffer.GetBytes();
			hashes.Add(hashValue);
		}
		return new AbstractMap.SimpleImmutableEntry<string, Collection<byte[]>>(algo, hashes);
	}
}
