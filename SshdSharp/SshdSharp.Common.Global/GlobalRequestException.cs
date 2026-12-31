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
namespace SshdSharp.Common.Global;

using Sharpen;
using GlobalRequestFuture = SshdSharp.Common.Future.GlobalRequestFuture;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>
/// An exception that can be set on a <see cref="GlobalRequestFuture"/> to indicate that the
/// server sent back a failure reply.
/// </summary>
public class GlobalRequestException : System.Exception {
	private readonly int code;

	/// <summary>Creates a new <see cref="GlobalRequestException"/> with the given SSH message code.</summary>
	/// <param name="code">
	/// SSH message code to set; normally <see cref="SshConstants.SSH_MSG_UNIMPLEMENTED"/> or
	///             <see cref="SshConstants.SSH_MSG_REQUEST_FAILURE"/>
	/// </param>
	public GlobalRequestException(int code) : base(SshConstants.GetCommandMessageName(code)) {
		this.code = code;
	}

	/// <summary>Retrieves the SSH message code.</summary>
	/// <value>
	/// the code, normally <see cref="SshConstants.SSH_MSG_UNIMPLEMENTED"/> or
	///         <see cref="SshConstants.SSH_MSG_REQUEST_FAILURE"/>
	/// </value>
	public virtual int Code => code;
}
