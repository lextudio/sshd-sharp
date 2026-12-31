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

/// <summary>Callback for any error stream data sent by the server</summary>
[Sharpen.JavaName("SftpErrorDataHandler")]
public interface ISftpErrorDataHandler {
	[Sharpen.JavaName("EMPTY")] public static readonly ISftpErrorDataHandler Empty = new SftpErrorDataHandlerLambda((buf, start, len) => {
		/* ignored */
	});

	/// <summary>Receive binary data from server error stream</summary>
	/// <param name="buf">The buffer of the incoming data</param>
	/// <param name="start">Offset in buffer to read the data</param>
	/// <param name="len">Available data in buffer</param>
	/// <exception cref="System.IO.IOException">If failed to receive incoming data</exception>
	void ErrorData(byte[] buf, int start, int len);
}

public sealed class SftpErrorDataHandlerLambda(System.Action<byte[], int, int> body) : ISftpErrorDataHandler {
	public void ErrorData(byte[] a0, int a1, int a2) {
		body(a0, a1, a2);
	}
}
