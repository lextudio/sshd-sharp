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
namespace SshdSharp.Sftp.Client;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

[Sharpen.JavaName("RawSftpClient")]
public interface IRawSftpClient {
	/// <param name="cmd">Command to send - Note: only lower 8-bits are used</param>
	/// <param name="buffer">The <see cref="Buffer"/> containing the command data</param>
	/// <returns>The assigned request id</returns>
	/// <exception cref="System.IO.IOException">if failed to send command</exception>
	int Send(int cmd, Buffer buffer);

	SftpMessage Write(int cmd, Buffer buffer);

	/// <param name="id">The expected request id</param>
	/// <returns>The received response <see cref="Buffer"/> containing the request id</returns>
	/// <exception cref="System.IO.IOException">If connection closed or interrupted</exception>
	Buffer Receive(int id);

	/// <param name="id">The expected request id</param>
	/// <param name="timeout">The amount of time to wait for the response</param>
	/// <returns>The received response <see cref="Buffer"/> containing the request id</returns>
	/// <exception cref="System.IO.IOException">If connection closed or interrupted</exception>
	Buffer Receive(int id, long timeout);

	/// <param name="id">The expected request id</param>
	/// <param name="timeout">The amount of time to wait for the response</param>
	/// <returns>The received response <see cref="Buffer"/> containing the request id</returns>
	/// <exception cref="System.IO.IOException">If connection closed or interrupted</exception>
	Buffer Receive(int id, Duration timeout);
}
