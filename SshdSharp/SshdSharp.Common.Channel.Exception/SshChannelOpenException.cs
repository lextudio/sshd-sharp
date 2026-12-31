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
namespace SshdSharp.Common.Channel.Exception;

using Sharpen;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>Documents failure of a channel to open as expected.</summary>
public class SshChannelOpenException : SshChannelException {
	private readonly int code;

	public SshChannelOpenException(long channelId, int code, string message) : this(channelId, code, message, null) {
	}

	public SshChannelOpenException(long channelId, int code, string message, System.Exception cause) : base(channelId, message, cause) {
		this.code = code;
	}

	/// <summary>The reason code as specified by RFC 4254.</summary>
	/// <value>reason code; 0 if no standardized reason code is given.</value>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description><see cref="SshConstants.SSH_OPEN_ADMINISTRATIVELY_PROHIBITED"/>
	/// </description></item><item><description><see cref="SshConstants.SSH_OPEN_CONNECT_FAILED"/>
	/// </description></item><item><description><see cref="SshConstants.SSH_OPEN_UNKNOWN_CHANNEL_TYPE"/>
	/// </description></item><item><description><see cref="SshConstants.SSH_OPEN_RESOURCE_SHORTAGE"/>
	/// </description></item></list>
	/// </remarks>
	public virtual int ReasonCode => code;
}
