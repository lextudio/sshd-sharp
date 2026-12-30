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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AuthFuture = SshdSharp.Client.Future.AuthFuture;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ClientSessionCreator = SshdSharp.Client.Session.ClientSessionCreator;
using ConnectFuture = SshdSharp.Client.Future.ConnectFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSimpleClientSessionCreator : AbstractSimpleClient, ClientSessionCreator {
	private long connectTimeout;

	private long authenticateTimeout;

	protected internal AbstractSimpleClientSessionCreator() : this(SimpleClientConfigurator.DEFAULT_CONNECT_TIMEOUT, SimpleClientConfigurator.DEFAULT_AUTHENTICATION_TIMEOUT) {
	}

	protected internal AbstractSimpleClientSessionCreator(long connTimeout, long authTimeout) {
		SetConnectTimeout(connTimeout);
		SetAuthenticationTimeout(authTimeout);
	}

	public override long GetConnectTimeout() {
		return connectTimeout;
	}

	public override void SetConnectTimeout(long timeout) {
		ValidateUtils.CheckTrue(timeout > 0, "Non-positive connect timeout: %d", timeout);
		connectTimeout = timeout;
	}

	public override long GetAuthenticationTimeout() {
		return authenticateTimeout;
	}

	public override void SetAuthenticationTimeout(long timeout) {
		ValidateUtils.CheckTrue(timeout > 0, "Non-positive authentication timeout: %d", timeout);
		authenticateTimeout = timeout;
	}

	public override ClientSession SessionLogin(SocketAddress target, string username, string password) {
		return LoginSession(((ClientSessionCreator)this).Connect(username, target), password);
	}

	public override ClientSession SessionLogin(SocketAddress target, string username, KeyPair identity) {
		return LoginSession(((ClientSessionCreator)this).Connect(username, target), identity);
	}

	public override ClientSession SessionLogin(string uri, string password) {
		return LoginSession(Connect(uri), password);
	}

	public override ClientSession SessionLogin(string uri, KeyPair identity) {
		return LoginSession(Connect(uri), identity);
	}

	protected internal virtual ClientSession LoginSession(ConnectFuture future, string password) {
		return AuthSession(future.Verify(GetConnectTimeout()), password);
	}

	protected internal virtual ClientSession LoginSession(ConnectFuture future, KeyPair identity) {
		return AuthSession(future.Verify(GetConnectTimeout()), identity);
	}

	protected internal virtual ClientSession AuthSession(ConnectFuture future, string password) {
		ClientSession session = future.GetSession();
		session.AddPasswordIdentity(password);
		return AuthSession(session);
	}

	protected internal virtual ClientSession AuthSession(ConnectFuture future, KeyPair identity) {
		ClientSession session = future.GetSession();
		session.AddPublicKeyIdentity(identity);
		return AuthSession(session);
	}

	protected internal virtual ClientSession AuthSession(ClientSession clientSession) {
		ClientSession session = clientSession;
		System.IO.IOException err = null;
		try {
			AuthFuture auth = session.Auth();
			auth.Verify(GetAuthenticationTimeout());
			session = null;
			// disable auto-close
		}
		catch (System.IO.IOException e) {
			err = ExceptionUtils.AccumulateException<System.IO.IOException>(err, e);
		}
		finally {
			if (session != null) {
				try {
					session.Close();
				}
				catch (System.IO.IOException e) {
					err = ExceptionUtils.AccumulateException<System.IO.IOException>(err, e);
				}
			}
		}
		if (err != null) {
			throw err;
		}
		return clientSession;
	}

	internal sealed class AbstractSimpleClientSessionCreator_1 : AbstractSimpleClientSessionCreator, ClientSessionCreator {
		internal AbstractSimpleClientSessionCreator_1(ClientSessionCreator val_creator, Channel val_channel) {
			this.val_creator = val_creator;
			this.val_channel = val_channel;
		}

		public override ConnectFuture Connect(string uri) {
			return val_creator.Connect(uri);
		}

		public ConnectFuture Connect(string username, string host, int port) {
			return val_creator.Connect(username, host, port);
		}

		public ConnectFuture Connect(string username, string host, int port, SocketAddress localAddress) {
			return val_creator.Connect(username, host, port, localAddress);
		}

		public ConnectFuture Connect(string username, SocketAddress address) {
			return val_creator.Connect(username, address);
		}

		public ConnectFuture Connect(string username, SocketAddress targetAddress, SocketAddress localAddress) {
			return val_creator.Connect(username, targetAddress, localAddress);
		}

		public ConnectFuture Connect(HostConfigEntry hostConfig) {
			return val_creator.Connect(hostConfig);
		}

		public ConnectFuture Connect(HostConfigEntry hostConfig, SocketAddress localAddress) {
			return val_creator.Connect(hostConfig, localAddress);
		}

		public override ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(hostConfig, context, localAddress);
		}

		public override ConnectFuture Connect(string username, SocketAddress targetAddress, AttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(username, targetAddress, context, localAddress);
		}

		public override ConnectFuture Connect(string username, string host, int port, AttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(username, host, port, context, localAddress);
		}

		public ConnectFuture Connect(HostConfigEntry hostConfig, AttributeRepository context) {
			return val_creator.Connect(hostConfig, context);
		}

		public ConnectFuture Connect(string username, SocketAddress address, AttributeRepository context) {
			return val_creator.Connect(username, address, context);
		}

		public ConnectFuture Connect(string username, string host, int port, AttributeRepository context) {
			return val_creator.Connect(username, host, port, context);
		}

		public override bool IsOpen() {
			return val_channel.IsOpen();
		}

		public override void Close() {
			val_channel.Close();
		}

		public override string ToString() {
			return (typeof(SimpleClient)).GetSimpleName() + "[" + val_channel + "]";
		}

		internal readonly ClientSessionCreator val_creator;

		internal readonly Channel val_channel;
	}

	/*
	 * Wraps an existing {@link ClientSessionCreator} into a {@link SimpleClient}
	 *
	 * @param  creator The {@link ClientSessionCreator} - never {@code null}
	 * @param  channel The {@link Channel} representing the creator for relaying {@link #isOpen()} and {@link #close()}
	 *                 calls
	 * @return         The {@link SimpleClient} wrapper. <B>Note:</B> closing the wrapper also closes the underlying
	 *                 sessions creator.
	 */
	public static SimpleClient Wrap(ClientSessionCreator creator, Channel channel) {
		Objects.RequireNonNull<ClientSessionCreator>(creator, "No sessions creator");
		Objects.RequireNonNull<Channel>(channel, "No channel");
		return new AbstractSimpleClientSessionCreator_1(creator, channel);
	}

	public abstract ConnectFuture Connect(string a0);

	public abstract ConnectFuture Connect(string a0, string a1, int a2, AttributeRepository a3, SocketAddress a4);

	public abstract ConnectFuture Connect(string a0, SocketAddress a1, AttributeRepository a2, SocketAddress a3);

	public abstract ConnectFuture Connect(HostConfigEntry a0, AttributeRepository a1, SocketAddress a2);
}
