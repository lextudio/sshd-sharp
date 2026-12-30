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
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * A simplified <U>synchronous</U> API for creating client sessions
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SimpleSessionClient : SimpleClientConfigurator, Channel {
	/*
	 * Creates a session on the default port and logs in using the provided credentials
	 *
	 * @param  host        The target host name or address
	 * @param  username    Username
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string host, string username, string password) {
		return SessionLogin(host, SimpleClientConfigurator.DEFAULT_PORT, username, password);
	}

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  host        The target host name or address
	 * @param  port        The target port
	 * @param  username    Username
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string host, int port, string username, string password) {
		return SessionLogin(InetAddress.GetByName(ValidateUtils.CheckNotNullAndNotEmpty(host, "No host")), port, username, password);
	}

	/*
	 * Creates a session on the default port and logs in using the provided credentials
	 *
	 * @param  host        The target host name or address
	 * @param  username    Username
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string host, string username, KeyPair identity) {
		return SessionLogin(host, SimpleClientConfigurator.DEFAULT_PORT, username, identity);
	}

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  host        The target host name or address
	 * @param  port        The target port
	 * @param  username    Username
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string host, int port, string username, KeyPair identity) {
		return SessionLogin(InetAddress.GetByName(ValidateUtils.CheckNotNullAndNotEmpty(host, "No host")), port, username, identity);
	}

	/*
	 * Creates a session on the default port and logs in using the provided credentials
	 *
	 * @param  host        The target host {@link InetAddress}
	 * @param  username    Username
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(InetAddress host, string username, string password) {
		return SessionLogin(host, SimpleClientConfigurator.DEFAULT_PORT, username, password);
	}

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  host        The target host {@link InetAddress}
	 * @param  port        The target port
	 * @param  username    Username
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(InetAddress host, int port, string username, string password) {
		return SessionLogin(new InetSocketAddress(Objects.RequireNonNull<InetAddress>(host, "No host address"), port), username, password);
	}

	/*
	 * Creates a session on the default port and logs in using the provided credentials
	 *
	 * @param  host        The target host {@link InetAddress}
	 * @param  username    Username
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(InetAddress host, string username, KeyPair identity) {
		return SessionLogin(host, SimpleClientConfigurator.DEFAULT_PORT, username, identity);
	}

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  host        The target host {@link InetAddress}
	 * @param  port        The target port
	 * @param  username    Username
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(InetAddress host, int port, string username, KeyPair identity) {
		return SessionLogin(new InetSocketAddress(Objects.RequireNonNull<InetAddress>(host, "No host address"), port), username, identity);
	}

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  target      The target {@link SocketAddress}
	 * @param  username    Username
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(SocketAddress target, string username, string password);

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  target      The target {@link SocketAddress}
	 * @param  username    Username
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(SocketAddress target, string username, KeyPair identity);

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  uri         The target uri
	 * @param  password    Password
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string uri, string password);

	/*
	 * Creates a session and logs in using the provided credentials
	 *
	 * @param  uri         The target uri
	 * @param  identity    The {@link KeyPair} identity
	 * @return             Created {@link ClientSession}
	 * @throws IOException If failed to login or authenticate
	 */
	ClientSession SessionLogin(string uri, KeyPair identity);
}
