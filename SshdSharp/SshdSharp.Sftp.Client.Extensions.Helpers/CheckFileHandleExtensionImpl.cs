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
using CheckFileHandleExtension = SshdSharp.Sftp.Client.Extensions.CheckFileHandleExtension;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/*
 * Implements &quot;check-file-handle&quot; extension
 *
 * @see    <A HREF="http://tools.ietf.org/wg/secsh/draft-ietf-secsh-filexfer/draft-ietf-secsh-filexfer-09.txt">DRAFT 09
 *         - section 9.1.2</A>
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CheckFileHandleExtensionImpl : AbstractCheckFileExtension, CheckFileHandleExtension {
	public CheckFileHandleExtensionImpl(SftpClient client, RawSftpClient raw, Collection<string> extras) : base(SftpConstants.EXT_CHECK_FILE_HANDLE, client, raw, extras) {
	}

	public virtual AbstractMap.SimpleImmutableEntry<string, Collection<byte[]>> CheckFileHandle(SftpClient.Handle handle, Collection<string> algorithms, long startOffset, long length, int blockSize) {
		return DoGetHash(handle.GetIdentifier(), algorithms, startOffset, length, blockSize);
	}

	Map.Entry<string, Collection<byte[]>> CheckFileHandleExtension.CheckFileHandle(SftpClient.Handle a0, Collection<string> a1, long a2, long a3, int a4) {
		return CheckFileHandle(a0, a1, a2, a3, a4);
	}
}
