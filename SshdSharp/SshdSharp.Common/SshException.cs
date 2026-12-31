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
namespace SshdSharp.Common;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>Represents an SSH related exception</summary>
public class SshException : System.IO.IOException {
	private readonly int disconnectCode;

	public SshException(string message) : this(message, null) {
	}

	public SshException(System.Exception cause) : this(Objects.RequireNonNull<System.Exception>(cause, "No cause").Message, cause) {
	}

	public SshException(string message, System.Exception cause) : this(0, message, cause) {
	}

	public SshException(int disconnectCode) : this(disconnectCode, SshConstants.GetDisconnectReasonName(disconnectCode)) {
	}

	public SshException(int disconnectCode, string message) : this(disconnectCode, message, null) {
	}

	public SshException(int disconnectCode, System.Exception cause) : this(disconnectCode, SshConstants.GetDisconnectReasonName(disconnectCode), cause) {
	}

	public SshException(int disconnectCode, string message, System.Exception cause) : base(GenericUtils.IsEmpty(Strings.Chars(message)) ? SshConstants.GetDisconnectReasonName(disconnectCode) : message) {
		this.disconnectCode = disconnectCode;
		if (cause != null) {
			this.InitCause(cause);
		}
	}

	public virtual int DisconnectCode => disconnectCode;

	/// <summary>As the constructor that takes the number.</summary>
	public SshException(SshDisconnectReason disconnectCode) : this((int)disconnectCode) { }

	/// <summary>As the constructor that takes the number.</summary>
	public SshException(SshDisconnectReason disconnectCode, string message) : this((int)disconnectCode, message) { }

	/// <summary>As the constructor that takes the number.</summary>
	public SshException(SshDisconnectReason disconnectCode, System.Exception cause) : this((int)disconnectCode, cause) { }

	/// <summary>As the constructor that takes the number.</summary>
	public SshException(SshDisconnectReason disconnectCode, string message, System.Exception cause) : this((int)disconnectCode, message, cause) { }
}
