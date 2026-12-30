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
using CopyDataExtension = SshdSharp.Sftp.Client.Extensions.CopyDataExtension;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Implements the &quot;copy-data&quot; extension
 *
 * @see    <A HREF="http://tools.ietf.org/id/draft-ietf-secsh-filexfer-extensions-00.txt">DRFAT 00 - section 7</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CopyDataExtensionImpl : AbstractSftpClientExtension, CopyDataExtension {
	public CopyDataExtensionImpl(SftpClient client, RawSftpClient raw, Collection<string> extra) : base(SftpConstants.EXT_COPY_DATA, client, raw, extra) {
	}

	public virtual void CopyData(SftpClient.Handle readHandle, long readOffset, long readLength, SftpClient.Handle writeHandle, long writeOffset) {
		byte[] srcId = readHandle.GetIdentifier();
		byte[] dstId = writeHandle.GetIdentifier();
		Buffer buffer = GetCommandBuffer(Integer.BYTES + NumberUtils.Length(srcId) + Integer.BYTES + NumberUtils.Length(dstId) + (3 * (Long.SIZE + Integer.BYTES)));
		buffer.PutBytes(srcId);
		buffer.PutLong(readOffset);
		buffer.PutLong(readLength);
		buffer.PutBytes(dstId);
		buffer.PutLong(writeOffset);
		SendAndCheckExtendedCommandStatus(buffer);
	}
}
