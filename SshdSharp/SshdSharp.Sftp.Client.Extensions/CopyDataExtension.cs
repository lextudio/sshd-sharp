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
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;

/// <summary>Implements the &quot;copy-data&quot; extension</summary>
[Sharpen.JavaName("CopyDataExtension")]
public interface ICopyDataExtension : ISftpClientExtension {
	void CopyData(ISftpClient.Handle readHandle, long readOffset, long readLength, ISftpClient.Handle writeHandle, long writeOffset);
}
