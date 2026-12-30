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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientSessionCreator {
	public static readonly AttributeRepository.AttributeKey<SshdSocketAddress> TARGET_SERVER = new AttributeRepository.AttributeKey<SshdSocketAddress>();

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  uri         The server uri to connect to
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to resolve the effective target or connect to it
	 * @see                #connect(HostConfigEntry)
	 */
	ConnectFuture Connect(string uri);

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username    The intended username
	 * @param  host        The target host name/address - never {@code null}/empty
	 * @param  port        The target port
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to resolve the effective target or connect to it
	 * @see                #connect(HostConfigEntry)
	 */
	ConnectFuture Connect(string username, string host, int port) {
		return Connect(username, host, port, (AttributeRepository)(null));
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username    The intended username
	 * @param  host        The target host name/address - never {@code null}/empty
	 * @param  port        The target port
	 * @param  context     An optional &quot;context&quot; to be attached to the established session if successfully
	 *                     connected
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to resolve the effective target or connect to it
	 */
	ConnectFuture Connect(string username, string host, int port, AttributeRepository context) {
		return Connect(username, host, port, context, null);
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username     The intended username
	 * @param  host         The target host name/address - never {@code null}/empty
	 * @param  port         The target port
	 * @param  localAddress The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                      used
	 * @return              A {@link ConnectFuture}
	 * @throws IOException  If failed to resolve the effective target or connect to it
	 * @see                 #connect(HostConfigEntry)
	 */
	ConnectFuture Connect(string username, string host, int port, SocketAddress localAddress) {
		return Connect(username, host, port, null, localAddress);
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username     The intended username
	 * @param  host         The target host name/address - never {@code null}/empty
	 * @param  port         The target port
	 * @param  context      An optional &quot;context&quot; to be attached to the established session if successfully
	 *                      connected
	 * @param  localAddress The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                      used
	 * @return              A {@link ConnectFuture}
	 * @throws IOException  If failed to resolve the effective target or connect to it
	 */
	ConnectFuture Connect(string username, string host, int port, AttributeRepository context, SocketAddress localAddress);

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username    The intended username
	 * @param  address     The intended {@link SocketAddress} - never {@code null}. If this is an
	 *                     {@link java.net.InetSocketAddress} then the <U>effective</U> {@link HostConfigEntry} is
	 *                     resolved and used.
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to resolve the effective target or connect to it
	 * @see                #connect(HostConfigEntry)
	 */
	ConnectFuture Connect(string username, SocketAddress address) {
		return Connect(username, address, (AttributeRepository)(null));
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username    The intended username
	 * @param  address     The intended {@link SocketAddress} - never {@code null}. If this is an
	 *                     {@link java.net.InetSocketAddress} then the <U>effective</U> {@link HostConfigEntry} is
	 *                     resolved and used.
	 * @param  context     An optional &quot;context&quot; to be attached to the established session if successfully
	 *                     connected
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to resolve the effective target or connect to it
	 */
	ConnectFuture Connect(string username, SocketAddress address, AttributeRepository context) {
		return Connect(username, address, context, null);
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username      The intended username
	 * @param  targetAddress The intended target {@link SocketAddress} - never {@code null}. If this is an
	 *                       {@link java.net.InetSocketAddress} then the <U>effective</U> {@link HostConfigEntry} is
	 *                       resolved and used.
	 * @param  localAddress  The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                       used
	 * @return               A {@link ConnectFuture}
	 * @throws IOException   If failed to resolve the effective target or connect to it
	 * @see                  #connect(HostConfigEntry)
	 */
	ConnectFuture Connect(string username, SocketAddress targetAddress, SocketAddress localAddress) {
		return Connect(username, targetAddress, null, localAddress);
	}

	/*
	 * Resolves the <U>effective</U> {@link HostConfigEntry} and connects to it
	 *
	 * @param  username      The intended username
	 * @param  targetAddress The intended target {@link SocketAddress} - never {@code null}. If this is an
	 *                       {@link java.net.InetSocketAddress} then the <U>effective</U> {@link HostConfigEntry} is
	 *                       resolved and used.
	 * @param  context       An optional &quot;context&quot; to be attached to the established session if successfully
	 *                       connected
	 * @param  localAddress  The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                       used
	 * @return               A {@link ConnectFuture}
	 * @throws IOException   If failed to resolve the effective target or connect to it
	 */
	ConnectFuture Connect(string username, SocketAddress targetAddress, AttributeRepository context, SocketAddress localAddress);

	/*
	 * @param  hostConfig  The effective {@link HostConfigEntry} to connect to - never {@code null}
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to create the connection future
	 */
	ConnectFuture Connect(HostConfigEntry hostConfig) {
		return Connect(hostConfig, (AttributeRepository)(null));
	}

	/*
	 * @param  hostConfig  The effective {@link HostConfigEntry} to connect to - never {@code null}
	 * @param  context     An optional &quot;context&quot; to be attached to the established session if successfully
	 *                     connected
	 * @return             A {@link ConnectFuture}
	 * @throws IOException If failed to create the connection future
	 */
	ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context) {
		return Connect(hostConfig, context, null);
	}

	/*
	 * @param  hostConfig   The effective {@link HostConfigEntry} to connect to - never {@code null}
	 * @param  localAddress The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                      used
	 * @return              A {@link ConnectFuture}
	 * @throws IOException  If failed to create the connection future
	 */
	ConnectFuture Connect(HostConfigEntry hostConfig, SocketAddress localAddress) {
		return Connect(hostConfig, null, localAddress);
	}

	/*
	 * @param  hostConfig   The effective {@link HostConfigEntry} to connect to - never {@code null}
	 * @param  context      An optional &quot;context&quot; to be attached to the established session if successfully
	 *                      connected
	 * @param  localAddress The local address to use - if {@code null} an automatic ephemeral port and bind address is
	 *                      used
	 * @return              A {@link ConnectFuture}
	 * @throws IOException  If failed to create the connection future
	 */
	ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context, SocketAddress localAddress);
}
