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
namespace SshdSharp.Server.Auth;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IServerSessionHolder = SshdSharp.Server.Session.IServerSessionHolder;
using IUsernameHolder = SshdSharp.Common.Auth.IUsernameHolder;

/// <summary>Server side authentication mechanism.</summary>
[Sharpen.JavaName("UserAuth")]
public interface IUserAuth : IServerSessionHolder, global::SshdSharp.Common.Auth.IUserAuthInstance<IServerSession>, IUsernameHolder {
	/// <summary>
	/// Try to authenticate the user. This methods should return a non <c>null</c> value indicating if the
	/// authentication succeeded. If the authentication is still ongoing, a <c>null</c> value should be returned.
	/// </summary>
	/// <param name="session">the current <see cref="IServerSession"/> session</param>
	/// <param name="username">the user trying to log in</param>
	/// <param name="service">the requested service name</param>
	/// <param name="buffer">the request buffer containing parameters specific to this request</param>
	/// <returns>
	/// <c>true</c> if the authentication succeeded, <c>false</c> if the
	///                            authentication failed and <c>null</c> if not finished yet
	/// </returns>
	/// <exception cref="AsyncAuthException">if the service is willing to perform an asynchronous authentication</exception>
	/// <exception cref="System.Exception">if the authentication fails</exception>
	bool? Auth(IServerSession session, string username, string service, Buffer buffer);

	/// <summary>Handle another step in the authentication process.</summary>
	/// <param name="buffer">the request buffer containing parameters specific to this request</param>
	/// <returns>
	/// <c>true</c> if the authentication succeeded, <c>false</c> if the
	///                            authentication failed and <c>null</c> if not finished yet
	/// </returns>
	/// <exception cref="AsyncAuthException">if the service is willing to perform an asynchronous authentication</exception>
	/// <exception cref="System.Exception">if the authentication fails</exception>
	bool? Next(Buffer buffer);

	/// <summary>Free any system resources used by the module.</summary>
	void Destroy();
}
