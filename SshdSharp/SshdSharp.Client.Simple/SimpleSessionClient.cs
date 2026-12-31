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
namespace SshdSharp.Client.Simple;

using Sharpen;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A simplified synchronous API for creating client sessions</summary>
[Sharpen.JavaName("SimpleSessionClient")]
public interface ISimpleSessionClient : ISimpleClientConfigurator, Channel {
	/// <summary>Creates a session on the default port and logs in using the provided credentials</summary>
	/// <param name="host">The target host name or address</param>
	/// <param name="username">Username</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string host, string username, string password) {
		return SessionLogin(host, ISimpleClientConfigurator.DefaultPort, username, password);
	}

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="host">The target host name or address</param>
	/// <param name="port">The target port</param>
	/// <param name="username">Username</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string host, int port, string username, string password) {
		return SessionLogin(InetAddress.GetByName(ValidateUtils.CheckNotNullAndNotEmpty(host, "No host")), port, username, password);
	}

	/// <summary>Creates a session on the default port and logs in using the provided credentials</summary>
	/// <param name="host">The target host name or address</param>
	/// <param name="username">Username</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string host, string username, KeyPair identity) {
		return SessionLogin(host, ISimpleClientConfigurator.DefaultPort, username, identity);
	}

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="host">The target host name or address</param>
	/// <param name="port">The target port</param>
	/// <param name="username">Username</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string host, int port, string username, KeyPair identity) {
		return SessionLogin(InetAddress.GetByName(ValidateUtils.CheckNotNullAndNotEmpty(host, "No host")), port, username, identity);
	}

	/// <summary>Creates a session on the default port and logs in using the provided credentials</summary>
	/// <param name="host">The target host <c>InetAddress</c></param>
	/// <param name="username">Username</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(InetAddress host, string username, string password) {
		return SessionLogin(host, ISimpleClientConfigurator.DefaultPort, username, password);
	}

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="host">The target host <c>InetAddress</c></param>
	/// <param name="port">The target port</param>
	/// <param name="username">Username</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(InetAddress host, int port, string username, string password) {
		return SessionLogin(new InetSocketAddress(Objects.RequireNonNull<InetAddress>(host, "No host address"), port), username, password);
	}

	/// <summary>Creates a session on the default port and logs in using the provided credentials</summary>
	/// <param name="host">The target host <c>InetAddress</c></param>
	/// <param name="username">Username</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(InetAddress host, string username, KeyPair identity) {
		return SessionLogin(host, ISimpleClientConfigurator.DefaultPort, username, identity);
	}

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="host">The target host <c>InetAddress</c></param>
	/// <param name="port">The target port</param>
	/// <param name="username">Username</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(InetAddress host, int port, string username, KeyPair identity) {
		return SessionLogin(new InetSocketAddress(Objects.RequireNonNull<InetAddress>(host, "No host address"), port), username, identity);
	}

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="target">The target <c>SocketAddress</c></param>
	/// <param name="username">Username</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(SocketAddress target, string username, string password);

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="target">The target <c>SocketAddress</c></param>
	/// <param name="username">Username</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(SocketAddress target, string username, KeyPair identity);

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="uri">The target uri</param>
	/// <param name="password">Password</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string uri, string password);

	/// <summary>Creates a session and logs in using the provided credentials</summary>
	/// <param name="uri">The target uri</param>
	/// <param name="identity">The <c>KeyPair</c> identity</param>
	/// <returns>Created <see cref="IClientSession"/></returns>
	/// <exception cref="System.IO.IOException">If failed to login or authenticate</exception>
	IClientSession SessionLogin(string uri, KeyPair identity);
}
