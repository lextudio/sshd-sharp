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
using OpenSSHPosixRenameExtension = SshdSharp.Sftp.Client.Extensions.Openssh.OpenSSHPosixRenameExtension;
using PosixRenameExtensionParser = SshdSharp.Sftp.Common.Extensions.Openssh.PosixRenameExtensionParser;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;

/*
 * @author <a href="mailto:chr.joedal@gmail.com">Christian Schou Jødal</a>
 */
public class OpenSSHPosixRenameExtensionImpl : AbstractSftpClientExtension, OpenSSHPosixRenameExtension {
	public OpenSSHPosixRenameExtensionImpl(SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions) : base(PosixRenameExtensionParser.NAME, client, raw, extensions) {
	}

	public virtual void PosixRename(string oldPath, string newPath) {
		Buffer buffer = GetCommandBuffer(Integer.BYTES + oldPath.Length + newPath.Length);
		PutTarget(buffer, oldPath);
		PutTarget(buffer, newPath);
		CheckExtendedReplyBuffer(Receive(SendExtendedCommand(buffer)));
	}
}
