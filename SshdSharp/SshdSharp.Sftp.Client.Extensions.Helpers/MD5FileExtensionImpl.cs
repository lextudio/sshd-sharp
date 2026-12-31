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
using IMD5FileExtension = SshdSharp.Sftp.Client.Extensions.IMD5FileExtension;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/// <summary>Implements &quot;md5-hash&quot; extension</summary>
public class MD5FileExtensionImpl : AbstractMD5HashExtension, IMD5FileExtension {
	public MD5FileExtensionImpl(ISftpClient client, IRawSftpClient raw, Collection<string> extra) : base(SftpConstants.ExtMd5Hash, client, raw, extra) {
	}

	public virtual byte[] GetHash(string path, long offset, long length, byte[] quickHash) {
		return DoGetHash(path, offset, length, quickHash);
	}
}
