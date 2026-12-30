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
using CopyFileExtension = SshdSharp.Sftp.Client.Extensions.CopyFileExtension;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Implements the &quot;copy-file&quot; extension
 *
 * @see    <A HREF="http://tools.ietf.org/id/draft-ietf-secsh-filexfer-extensions-00.txt">DRFAT 00 - section 6</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CopyFileExtensionImpl : AbstractSftpClientExtension, CopyFileExtension {
	public CopyFileExtensionImpl(SftpClient client, RawSftpClient raw, Collection<string> extra) : base(SftpConstants.EXT_COPY_FILE, client, raw, extra) {
	}

	public virtual void CopyFile(string src, string dst, bool overwriteDestination) {
		Buffer buffer = GetCommandBuffer(Integer.BYTES + GenericUtils.Length(Strings.Chars(src)) + Integer.BYTES + GenericUtils.Length(Strings.Chars(dst)) + 1);
		buffer.PutString(src);
		buffer.PutString(dst);
		buffer.PutBoolean(overwriteDestination);
		SendAndCheckExtendedCommandStatus(buffer);
	}
}
