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
namespace SshdSharp.Sftp.Client.Impl;

using Sharpen;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SshException = SshdSharp.Common.SshException;

/// <summary>A representation of an SFTP response to a request.</summary>
public sealed class SftpResponse {
	private readonly int cmd;

	private readonly int id;

	private readonly int type;

	private readonly int length;

	private readonly global::SshdSharp.Common.Util.Buffer.Buffer buffer;

	private SftpResponse(int cmd, int id, int type, int length, global::SshdSharp.Common.Util.Buffer.Buffer buffer) {
		this.cmd = cmd;
		this.id = id;
		this.type = type;
		this.length = length;
		this.buffer = buffer;
	}

	public int Cmd => cmd;

	public int Id => id;

	public int Type => type;

	public int Length => length;

	public global::SshdSharp.Common.Util.Buffer.Buffer Buffer => buffer;

	public static SftpResponse Parse(int cmd, global::SshdSharp.Common.Util.Buffer.Buffer buffer) {
		int length = buffer.GetInt();
		int type = buffer.GetUByte();
		int id = buffer.GetInt();
		// No need to validate the length here: the way we assemble these buffers guarantees that
		// the length is reasonable and does not exceed buffer.available().
		return new SftpResponse(cmd, id, type, length, buffer);
	}

	public static void ValidateIncomingResponse(int cmd, int id, int type, int length, global::SshdSharp.Common.Util.Buffer.Buffer buffer) {
		int remaining = buffer.Available();
		if ((length < 0) || (length > (remaining + 5))) {
			throw new SshException("Bad length (" + length + ") for remaining data (" + remaining + ")" + " in response to " + SftpConstants.GetCommandMessageName(cmd) + ": type=" + SftpConstants.GetCommandMessageName(type) + ", id=" + id);
		}
	}
}
