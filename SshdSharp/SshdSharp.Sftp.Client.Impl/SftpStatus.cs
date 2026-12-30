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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpException = SshdSharp.Sftp.Common.SftpException;

/*
 * A representation of a SSH_FXP_STATUS record.
 */
public sealed class SftpStatus {
	private readonly int statusCode;

	private readonly string language;

	private readonly string message;

	private SftpStatus(int statusCode, string message, string language) {
		this.statusCode = statusCode;
		this.message = message;
		this.language = language;
	}

	public int GetStatusCode() {
		return statusCode;
	}

	public string GetLanguage() {
		return language;
	}

	public string GetMessage() {
		return message;
	}

	public bool IsOk() {
		return statusCode == SftpConstants.SSH_FX_OK;
	}

	public override string ToString() {
		return "SSH_FXP_STATUS[" + SftpConstants.GetStatusName(statusCode) + ", language=" + language + ", message=" + message + ']';
	}

	internal static SftpStatus Parse(Buffer buffer) {
		int code = buffer.GetInt();
		// Treat the message and language tag as optional. These fields did not exist in SFTP v0-2, and there are
		// apparently SFTP v3 servers that sometimes send SSH_FXP_STATUS without them.
		string message = buffer.Available() > 0 ? buffer.GetString() : null;
		string language = buffer.Available() > 0 ? buffer.GetString() : null;
		return new SftpStatus(code, message, language);
	}

	public static SftpStatus Parse(SftpResponse response) {
		if (response.GetType() != SftpConstants.SSH_FXP_STATUS) {
			throw new SftpException(SftpConstants.SSH_FX_BAD_MESSAGE, "Unexpected SFTP response: expected SSH_FXP_STATUS but got " + SftpConstants.GetCommandMessageName(response.GetType()));
		}
		return Parse(response.GetBuffer());
	}
}
