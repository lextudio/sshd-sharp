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
namespace SshdSharp.Sftp.Client.Extensions.Openssh.Helpers;

using Sharpen;
using AbstractSftpClientExtension = SshdSharp.Sftp.Client.Extensions.Helpers.AbstractSftpClientExtension;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using OpenSSHStatExtensionInfo = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHStatExtensionInfo;

public abstract class AbstractOpenSSHStatCommandExtension : AbstractSftpClientExtension {
	protected internal AbstractOpenSSHStatCommandExtension(string name, ISftpClient client, IRawSftpClient raw, Map<string, byte[]> extensions) : base(name, client, raw, extensions) {
	}

	protected internal virtual OpenSSHStatExtensionInfo DoGetStat(object target) {
		Buffer buffer = GetCommandBuffer(target);
		PutTarget(buffer, target);
		if (log.IsDebugEnabled()) {
			log.Debug("doGetStat({})[{}]", Name, (target is CharSequence) ? target : BufferUtils.ToHex(BufferUtils.EmptyHexSeparator, (byte[])target));
		}
		buffer = CheckExtendedReplyBuffer(Receive(SendExtendedCommand(buffer)));
		if (buffer == null) {
			throw new StreamCorruptedException("Missing extended reply data");
		}
		return new OpenSSHStatExtensionInfo(buffer);
	}
}
