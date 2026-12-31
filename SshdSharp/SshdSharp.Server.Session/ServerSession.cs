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
namespace SshdSharp.Server.Session;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFactoryManagerHolder = SshdSharp.Common.IFactoryManagerHolder;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IServerAuthenticationManager = SshdSharp.Server.IServerAuthenticationManager;
using IServerFactoryManager = SshdSharp.Server.IServerFactoryManager;
using ISession = SshdSharp.Common.Session.ISession;

[Sharpen.JavaName("ServerSession")]
public interface IServerSession : ISession, IServerProxyAcceptorHolder, IServerAuthenticationManager {
	/// <summary>The <see cref="IServerFactoryManager"/> for this session</summary>
	/// <value>The <see cref="IServerFactoryManager"/> for this session</value>
	IServerFactoryManager FactoryManager { get; }

	/// <summary>
	/// The <c>SocketAddress</c> of the remote client. If no proxy wrapping was used then this is the same as
	///         the <c>IoSession#getRemoteAddress()</c>. Otherwise, it indicates the real client's address that was
	///         somehow transmitted via the proxy meta-data
	/// </summary>
	/// <value>
	/// The <c>SocketAddress</c> of the remote client. If no proxy wrapping was used then this is the same as
	///         the <c>IoSession#getRemoteAddress()</c>. Otherwise, it indicates the real client's address that was
	///         somehow transmitted via the proxy meta-data
	/// </value>
	SocketAddress ClientAddress { get; }

	/// <summary>
	/// The <c>KeyPair</c> representing the current session's used keys on KEX - <c>null</c> if not negotiated
	///         yet
	/// </summary>
	/// <value>
	/// The <c>KeyPair</c> representing the current session's used keys on KEX - <c>null</c> if not negotiated
	///         yet
	/// </value>
	KeyPair HostKey { get; }

	/// <summary>Retrieves the name of the currently active service.</summary>
	/// <value>the service name, or <c>null</c> if no service is active</value>
	string CurrentServiceName { get; }

	/// <summary>Retrieve the current number of sessions active for a given username.</summary>
	/// <param name="userName">The name of the user - ignored if <c>null</c>/empty</param>
	/// <returns>The current number of live <c>SshSession</c> objects associated with the user</returns>
	int GetActiveSessionCountForUser(string userName);

	/// <summary>
	/// <list type="bullet">
	/// </list>
	/// </summary>
	/// <param name="username">The authenticated username</param>
	/// <param name="authService">The service to start</param>
	/// <param name="buffer">Any extra data received to use to start the service</param>
	/// <returns>
	/// An <see cref="IIoWriteFuture"/> that can be used to wait for the <c>SSH_MSG_USERAUTH_SUCCESS</c>
	///                     message send result
	/// </returns>
	/// <exception cref="System.Exception">if cannot handle the request</exception>
	/// <remarks>
	/// <para>
	/// Marks the session as authenticated.
	/// </para>
	///
	/// <para>
	/// Starts the specified service.
	/// </para>
	///
	/// <para>
	/// Sends the <c>SSH_MSG_USERAUTH_SUCCESS</c> message.
	/// </para>
	/// </remarks>
	IIoWriteFuture SignalAuthenticationSuccess(string username, string authService, Buffer buffer);

	IFactoryManager IFactoryManagerHolder.FactoryManager => FactoryManager;
}
