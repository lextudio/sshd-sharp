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

[Sharpen.JavaName("MD5HandleExtension")]
public interface IMD5HandleExtension : ISftpClientExtension {
	/// <param name="handle">The (remote) file <c>Handle</c></param>
	/// <param name="offset">The offset to start calculating the hash</param>
	/// <param name="length">
	/// The number of data bytes to calculate the hash on - if greater than available, then up to
	///                     whatever is available
	/// </param>
	/// <param name="quickHash">A quick-hash of the 1st 2048 bytes - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The hash value if the quick hash matches (or <c>null</c>/empty), or <c>null</c>/empty if
	///                     the quick hash is provided and it does not match
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to calculate the hash</exception>
	byte[] GetHash(ISftpClient.Handle handle, long offset, long length, byte[] quickHash);
}
