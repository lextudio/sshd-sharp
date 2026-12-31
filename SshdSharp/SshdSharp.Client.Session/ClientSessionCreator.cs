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
namespace SshdSharp.Client.Session;

using Sharpen;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using ConnectFuture = SshdSharp.Client.Future.ConnectFuture;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

public interface ClientSessionCreator {
	[Sharpen.JavaName("TARGET_SERVER")] public static readonly AttributeRepository.AttributeKey<SshdSocketAddress> TargetServer = new AttributeRepository.AttributeKey<SshdSocketAddress>();

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="uri">The server uri to connect to</param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	/// <seealso cref="ClientSessionCreator.Connect"/>
	ConnectFuture Connect(string uri);

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="host">The target host name/address - never <c>null</c>/empty</param>
	/// <param name="port">The target port</param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	/// <seealso cref="ClientSessionCreator.Connect"/>
	ConnectFuture Connect(string username, string host, int port) {
		return Connect(username, host, port, (AttributeRepository)(null));
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="host">The target host name/address - never <c>null</c>/empty</param>
	/// <param name="port">The target port</param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                     connected
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	ConnectFuture Connect(string username, string host, int port, AttributeRepository context) {
		return Connect(username, host, port, context, null);
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="host">The target host name/address - never <c>null</c>/empty</param>
	/// <param name="port">The target port</param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                      used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	/// <seealso cref="ClientSessionCreator.Connect"/>
	ConnectFuture Connect(string username, string host, int port, SocketAddress localAddress) {
		return Connect(username, host, port, null, localAddress);
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="host">The target host name/address - never <c>null</c>/empty</param>
	/// <param name="port">The target port</param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                      connected
	/// </param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                      used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	ConnectFuture Connect(string username, string host, int port, AttributeRepository context, SocketAddress localAddress);

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="address">
	/// The intended <c>SocketAddress</c> - never <c>null</c>. If this is an
	///                     <c>java.net.InetSocketAddress</c> then the effective <see cref="HostConfigEntry"/> is
	///                     resolved and used.
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	/// <seealso cref="ClientSessionCreator.Connect"/>
	ConnectFuture Connect(string username, SocketAddress address) {
		return Connect(username, address, (AttributeRepository)(null));
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="address">
	/// The intended <c>SocketAddress</c> - never <c>null</c>. If this is an
	///                     <c>java.net.InetSocketAddress</c> then the effective <see cref="HostConfigEntry"/> is
	///                     resolved and used.
	/// </param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                     connected
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	ConnectFuture Connect(string username, SocketAddress address, AttributeRepository context) {
		return Connect(username, address, context, null);
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="targetAddress">
	/// The intended target <c>SocketAddress</c> - never <c>null</c>. If this is an
	///                       <c>java.net.InetSocketAddress</c> then the effective <see cref="HostConfigEntry"/> is
	///                       resolved and used.
	/// </param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                       used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	/// <seealso cref="ClientSessionCreator.Connect"/>
	ConnectFuture Connect(string username, SocketAddress targetAddress, SocketAddress localAddress) {
		return Connect(username, targetAddress, null, localAddress);
	}

	/// <summary>Resolves the effective <see cref="HostConfigEntry"/> and connects to it</summary>
	/// <param name="username">The intended username</param>
	/// <param name="targetAddress">
	/// The intended target <c>SocketAddress</c> - never <c>null</c>. If this is an
	///                       <c>java.net.InetSocketAddress</c> then the effective <see cref="HostConfigEntry"/> is
	///                       resolved and used.
	/// </param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                       connected
	/// </param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                       used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the effective target or connect to it</exception>
	ConnectFuture Connect(string username, SocketAddress targetAddress, AttributeRepository context, SocketAddress localAddress);

	/// <param name="hostConfig">The effective <see cref="HostConfigEntry"/> to connect to - never <c>null</c></param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the connection future</exception>
	ConnectFuture Connect(HostConfigEntry hostConfig) {
		return Connect(hostConfig, (AttributeRepository)(null));
	}

	/// <param name="hostConfig">The effective <see cref="HostConfigEntry"/> to connect to - never <c>null</c></param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                     connected
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the connection future</exception>
	ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context) {
		return Connect(hostConfig, context, null);
	}

	/// <param name="hostConfig">The effective <see cref="HostConfigEntry"/> to connect to - never <c>null</c></param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                      used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the connection future</exception>
	ConnectFuture Connect(HostConfigEntry hostConfig, SocketAddress localAddress) {
		return Connect(hostConfig, null, localAddress);
	}

	/// <param name="hostConfig">The effective <see cref="HostConfigEntry"/> to connect to - never <c>null</c></param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                      connected
	/// </param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                      used
	/// </param>
	/// <returns>A <see cref="ConnectFuture"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the connection future</exception>
	ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context, SocketAddress localAddress);
}
