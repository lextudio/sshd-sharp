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
using FsyncExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.FsyncExtensionParser;
using IOpenSSHFsyncExtension = SshdSharp.Sftp.Client.Extensions.Openssh.IOpenSSHFsyncExtension;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

public class OpenSSHFsyncExtensionImpl : AbstractSftpClientExtension, IOpenSSHFsyncExtension {
	public OpenSSHFsyncExtensionImpl(ISftpClient client, IRawSftpClient raw, Map<string, byte[]> extensions) : base(FsyncExtensionParser.NAME, client, raw, extensions) {
	}

	public virtual void Fsync(ISftpClient.Handle fileHandle) {
		byte[] handle = fileHandle.Identifier;
		Buffer buffer = GetCommandBuffer(Integer.BYTES + NumberUtils.Length(handle));
		buffer.PutBytes(handle);
		SendAndCheckExtendedCommandStatus(buffer);
	}
}
