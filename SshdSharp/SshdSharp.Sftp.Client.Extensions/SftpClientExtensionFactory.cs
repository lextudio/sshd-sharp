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
namespace SshdSharp.Sftp.Client.Extensions;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ParserUtils = SshdSharp.Sftp.Common.Extensions.ParserUtils;

[Sharpen.JavaName("SftpClientExtensionFactory")]
public interface ISftpClientExtensionFactory : INamedResource {
	ISftpClientExtension Create(ISftpClient client, IRawSftpClient raw) {
		Map<string, byte[]> extensions = client.ServerExtensions;
		return Create(client, raw, extensions, ParserUtils.Parse(extensions));
	}

	ISftpClientExtension Create(ISftpClient client, IRawSftpClient raw, Map<string, byte[]> extensions, Map<string, object> parsed);
}
