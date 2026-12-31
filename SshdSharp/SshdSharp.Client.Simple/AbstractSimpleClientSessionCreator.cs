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
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IAuthFuture = SshdSharp.Client.Future.IAuthFuture;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IClientSessionCreator = SshdSharp.Client.Session.IClientSessionCreator;
using IConnectFuture = SshdSharp.Client.Future.IConnectFuture;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractSimpleClientSessionCreator : AbstractSimpleClient, IClientSessionCreator {
	private long connectTimeout;

	private long authenticateTimeout;

	protected internal AbstractSimpleClientSessionCreator() : this(ISimpleClientConfigurator.DefaultConnectTimeout, ISimpleClientConfigurator.DefaultAuthenticationTimeout) {
	}

	protected internal AbstractSimpleClientSessionCreator(long connTimeout, long authTimeout) {
		ConnectTimeout = connTimeout;
		AuthenticationTimeout = authTimeout;
	}

	public override long ConnectTimeout {
		get {
			return connectTimeout;
		}
		set {
			ValidateUtils.CheckTrue(value > 0, "Non-positive connect timeout: %d", value);
			connectTimeout = value;
		}
	}

	public override long AuthenticationTimeout {
		get {
			return authenticateTimeout;
		}
		set {
			ValidateUtils.CheckTrue(value > 0, "Non-positive authentication timeout: %d", value);
			authenticateTimeout = value;
		}
	}

	public override IClientSession SessionLogin(SocketAddress target, string username, string password) {
		return LoginSession(((IClientSessionCreator)this).Connect(username, target), password);
	}

	public override IClientSession SessionLogin(SocketAddress target, string username, KeyPair identity) {
		return LoginSession(((IClientSessionCreator)this).Connect(username, target), identity);
	}

	public override IClientSession SessionLogin(string uri, string password) {
		return LoginSession(Connect(uri), password);
	}

	public override IClientSession SessionLogin(string uri, KeyPair identity) {
		return LoginSession(Connect(uri), identity);
	}

	protected internal virtual IClientSession LoginSession(IConnectFuture future, string password) {
		return AuthSession(future.Verify(ConnectTimeout), password);
	}

	protected internal virtual IClientSession LoginSession(IConnectFuture future, KeyPair identity) {
		return AuthSession(future.Verify(ConnectTimeout), identity);
	}

	protected internal virtual IClientSession AuthSession(IConnectFuture future, string password) {
		IClientSession session = future.Session;
		session.AddPasswordIdentity(password);
		return AuthSession(session);
	}

	protected internal virtual IClientSession AuthSession(IConnectFuture future, KeyPair identity) {
		IClientSession session = future.Session;
		session.AddPublicKeyIdentity(identity);
		return AuthSession(session);
	}

	protected internal virtual IClientSession AuthSession(IClientSession clientSession) {
		IClientSession session = clientSession;
		System.IO.IOException err = null;
		try {
			IAuthFuture auth = session.Auth();
			auth.Verify(AuthenticationTimeout);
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

	internal sealed class AbstractSimpleClientSessionCreator_1 : AbstractSimpleClientSessionCreator, IClientSessionCreator {
		internal AbstractSimpleClientSessionCreator_1(IClientSessionCreator val_creator, Channel val_channel) {
			this.val_creator = val_creator;
			this.val_channel = val_channel;
		}

		public override IConnectFuture Connect(string uri) {
			return val_creator.Connect(uri);
		}

		public IConnectFuture Connect(string username, string host, int port) {
			return val_creator.Connect(username, host, port);
		}

		public IConnectFuture Connect(string username, string host, int port, SocketAddress localAddress) {
			return val_creator.Connect(username, host, port, localAddress);
		}

		public IConnectFuture Connect(string username, SocketAddress address) {
			return val_creator.Connect(username, address);
		}

		public IConnectFuture Connect(string username, SocketAddress targetAddress, SocketAddress localAddress) {
			return val_creator.Connect(username, targetAddress, localAddress);
		}

		public IConnectFuture Connect(HostConfigEntry hostConfig) {
			return val_creator.Connect(hostConfig);
		}

		public IConnectFuture Connect(HostConfigEntry hostConfig, SocketAddress localAddress) {
			return val_creator.Connect(hostConfig, localAddress);
		}

		public override IConnectFuture Connect(HostConfigEntry hostConfig, IAttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(hostConfig, context, localAddress);
		}

		public override IConnectFuture Connect(string username, SocketAddress targetAddress, IAttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(username, targetAddress, context, localAddress);
		}

		public override IConnectFuture Connect(string username, string host, int port, IAttributeRepository context, SocketAddress localAddress) {
			return val_creator.Connect(username, host, port, context, localAddress);
		}

		public IConnectFuture Connect(HostConfigEntry hostConfig, IAttributeRepository context) {
			return val_creator.Connect(hostConfig, context);
		}

		public IConnectFuture Connect(string username, SocketAddress address, IAttributeRepository context) {
			return val_creator.Connect(username, address, context);
		}

		public IConnectFuture Connect(string username, string host, int port, IAttributeRepository context) {
			return val_creator.Connect(username, host, port, context);
		}

		public override bool IsOpen() {
			return val_channel.IsOpen();
		}

		public override void Close() {
			val_channel.Close();
		}

		public override string ToString() {
			return (typeof(ISimpleClient)).GetSimpleName() + "[" + val_channel + "]";
		}

		internal readonly IClientSessionCreator val_creator;

		internal readonly Channel val_channel;
	}

	/// <summary>Wraps an existing <see cref="IClientSessionCreator"/> into a <see cref="ISimpleClient"/></summary>
	/// <param name="creator">The <see cref="IClientSessionCreator"/> - never <c>null</c></param>
	/// <param name="channel">
	/// The <c>Channel</c> representing the creator for relaying <c>isOpen()</c> and <c>close()</c>
	///                 calls
	/// </param>
	/// <returns>
	/// The <see cref="ISimpleClient"/> wrapper. Note: closing the wrapper also closes the underlying
	///                 sessions creator.
	/// </returns>
	public static ISimpleClient Wrap(IClientSessionCreator creator, Channel channel) {
		Objects.RequireNonNull<IClientSessionCreator>(creator, "No sessions creator");
		Objects.RequireNonNull<Channel>(channel, "No channel");
		return new AbstractSimpleClientSessionCreator_1(creator, channel);
	}

	public abstract IConnectFuture Connect(string a0);

	public abstract IConnectFuture Connect(string a0, string a1, int a2, IAttributeRepository a3, SocketAddress a4);

	public abstract IConnectFuture Connect(string a0, SocketAddress a1, IAttributeRepository a2, SocketAddress a3);

	public abstract IConnectFuture Connect(HostConfigEntry a0, IAttributeRepository a1, SocketAddress a2);
}
