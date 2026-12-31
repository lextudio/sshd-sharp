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

[Sharpen.JavaName("CheckFileHandleExtension")]
public interface ICheckFileHandleExtension : ISftpClientExtension {
	/// <param name="handle">Remote file <see cref="ISftpClient.Handle"/> - must be a file and opened for read</param>
	/// <param name="algorithms">Hash algorithms in preferred order</param>
	/// <param name="startOffset">Start offset of the hash</param>
	/// <param name="length">Length of data to hash - if zero then till EOF</param>
	/// <param name="blockSize">
	/// Input block size to calculate individual hashes - if zero the one hash of all
	///                     the data
	/// </param>
	/// <returns>
	/// An immutable <c>java.util.Map.Entry</c> where key=hash algorithm name, value=the
	///                     calculated hashes.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to execute the command</exception>
	Map.Entry<string, Collection<byte[]>> CheckFileHandle(ISftpClient.Handle handle, Collection<string> algorithms, long startOffset, long length, int blockSize);
}
