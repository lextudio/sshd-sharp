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
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISpaceAvailableExtension = SshdSharp.Sftp.Client.Extensions.ISpaceAvailableExtension;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SpaceAvailableExtensionInfo = SshdSharp.Sftp.Common.Extensions.SpaceAvailableExtensionInfo;

/// <summary>Implements &quot;space-available&quot; extension</summary>
public class SpaceAvailableExtensionImpl : AbstractSftpClientExtension, ISpaceAvailableExtension {
	public SpaceAvailableExtensionImpl(ISftpClient client, IRawSftpClient raw, Collection<string> extra) : base(SftpConstants.ExtSpaceAvailable, client, raw, extra) {
	}

	public virtual SpaceAvailableExtensionInfo Available(string path) {
		Buffer buffer = GetCommandBuffer(path);
		buffer.PutString(path);
		buffer = CheckExtendedReplyBuffer(Receive(SendExtendedCommand(buffer)));
		if (buffer == null) {
			throw new StreamCorruptedException("Missing extended reply data");
		}
		return new SpaceAvailableExtensionInfo(buffer);
	}
}
