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
namespace SshdSharp.Server.Auth.Password;

using Sharpen;
using AsyncAuthException = SshdSharp.Server.Auth.AsyncAuthException;
using IServerSession = SshdSharp.Server.Session.IServerSession;

/// <summary>Used to authenticate users based on a password.</summary>
[Sharpen.JavaName("PasswordAuthenticator")]
public interface IPasswordAuthenticator {
	/// <summary>Check the validity of a password.</summary>
	/// <param name="username">The username credential</param>
	/// <param name="password">The provided password</param>
	/// <param name="session">The <see cref="IServerSession"/> attempting the authentication</param>
	/// <returns><c>true</c> indicating if authentication succeeded</returns>
	/// <exception cref="PasswordChangeRequiredException">
	/// If the password is expired or not strong enough to suit the server's
	///                                         policy
	/// </exception>
	/// <exception cref="AsyncAuthException">If the authentication is performed asynchronously</exception>
	bool Authenticate(string username, string password, IServerSession session);

	/// <summary>
	/// Invoked when the client sends a <c>SSH_MSG_USERAUTH_REQUEST</c> indicating a password change. This can happen if
	/// the <c>authenticate</c> method threw <see cref="PasswordChangeRequiredException"/> thus telling the client that it
	/// needs to provide a new password. Throws <see cref="System.NotSupportedException"/> by default.
	/// </summary>
	/// <param name="session">The <see cref="IServerSession"/> attempting the authentication</param>
	/// <param name="username">The username credential</param>
	/// <param name="oldPassword">The old password</param>
	/// <param name="newPassword">The new password</param>
	/// <returns><c>true</c> if password change accepted</returns>
	bool HandleClientPasswordChangeRequest(IServerSession session, string username, string oldPassword, string newPassword) {
		throw new System.NotSupportedException("Password change not supported");
	}
}

public sealed class PasswordAuthenticatorLambda(System.Func<string, string, IServerSession, bool> body) : IPasswordAuthenticator {
	public bool Authenticate(string a0, string a1, IServerSession a2) {
		return body(a0, a1, a2);
	}
}
