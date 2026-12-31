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
using ICheckFileNameExtension = SshdSharp.Sftp.Client.Extensions.ICheckFileNameExtension;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;

/// <summary>Implements &quot;check-file-name&quot; extension</summary>
public class CheckFileNameExtensionImpl : AbstractCheckFileExtension, ICheckFileNameExtension {
	public CheckFileNameExtensionImpl(ISftpClient client, IRawSftpClient raw, Collection<string> extras) : base(SftpConstants.ExtCheckFileName, client, raw, extras) {
	}

	public virtual AbstractMap.SimpleImmutableEntry<string, Collection<byte[]>> CheckFileName(string name, Collection<string> algorithms, long startOffset, long length, int blockSize) {
		return DoGetHash(name, algorithms, startOffset, length, blockSize);
	}

	Map.Entry<string, Collection<byte[]>> ICheckFileNameExtension.CheckFileName(string a0, Collection<string> a1, long a2, long a3, int a4) {
		return CheckFileName(a0, a1, a2, a3, a4);
	}
}
