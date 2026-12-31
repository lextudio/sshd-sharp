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
namespace SshdSharp.Server.Forward;

using Sharpen;
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using AbstractServerChannel = SshdSharp.Server.Channel.AbstractServerChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelToPortHandler = SshdSharp.Common.Forward.ChannelToPortHandler;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IExecutorServiceCarrier = SshdSharp.Common.Util.Threads.IExecutorServiceCarrier;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IForwarder = SshdSharp.Common.Forward.IForwarder;
using IForwardingTunnelEndpointsProvider = SshdSharp.Common.Forward.IForwardingTunnelEndpointsProvider;
using IIoConnectFuture = SshdSharp.Common.Io.IIoConnectFuture;
using IIoConnector = SshdSharp.Common.Io.IIoConnector;
using IIoHandler = SshdSharp.Common.Io.IIoHandler;
using IIoServiceFactory = SshdSharp.Common.Io.IIoServiceFactory;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IReadable = SshdSharp.Common.Util.IReadable;
using ISession = SshdSharp.Common.Session.ISession;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/// <summary>TODO Add javadoc</summary>
public class TcpipServerChannel : AbstractServerChannel, IForwardingTunnelEndpointsProvider {
	public abstract class TcpipFactory : IChannelFactory, IExecutorServiceCarrier {
		internal readonly ITcpForwardingFilter.Type type;

		protected internal TcpipFactory(ITcpForwardingFilter.Type type) {
			this.type = type;
		}

		public ITcpForwardingFilter.Type Type => type;

		public string Name => type.Name;

		public virtual ICloseableExecutorService ExecutorService => null;

		public virtual IChannel CreateChannel(ISession session) {
			return new TcpipServerChannel(Type, ThreadUtils.NoClose(ExecutorService));
		}
	}

	private readonly ITcpForwardingFilter.Type type;

	private IIoConnector connector;

	private volatile ChannelToPortHandler port;

	private ChannelAsyncOutputStream @out;

	private SshdSocketAddress tunnelEntrance;

	private SshdSocketAddress tunnelExit;

	private SshdSocketAddress originatorAddress;

	private SocketAddress localAddress;

	public TcpipServerChannel(ITcpForwardingFilter.Type type, ICloseableExecutorService executor) : base("", Collections.EmptyList<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>>(), executor) {
		this.type = Objects.RequireNonNull<ITcpForwardingFilter.Type>(type, "No channel type specified");
	}

	public virtual ITcpForwardingFilter.Type TcpipChannelType => type;

	public virtual SocketAddress LocalAddress {
		get {
			return localAddress;
		}
		set {
			this.localAddress = value;
		}
	}

	public virtual SshdSocketAddress TunnelEntrance => tunnelEntrance;

	public virtual SshdSocketAddress TunnelExit => tunnelExit;

	public virtual SshdSocketAddress OriginatorAddress => originatorAddress;

	public override void HandleWindowAdjust(Buffer buffer) {
		base.HandleWindowAdjust(buffer);
		if (@out != null) {
			@out.OnWindowExpanded();
		}
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(TcpipServerChannel outer_, IChannel base0_, byte base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		protected internal override ICloseFuture DoCloseGracefully() {
			DefaultCloseFuture result = new DefaultCloseFuture(outer_.ChannelId, futureLock);
			ICloseFuture packetsWritten = base.DoCloseGracefully();
			packetsWritten.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((p) => {
				try {
					// The channel writes EOF directly through the SSH session
					IIoWriteFuture eofSent = outer_.SendEof();
					if (eofSent != null) {
						eofSent.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => result.SetClosed()));
						return;
					}
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					outer_.Session.ExceptionCaught(e);
				}
				result.SetClosed();
			}));
			return result;
		}

		internal readonly TcpipServerChannel outer_;
	}

	protected internal override IOpenFuture DoInit(Buffer buffer) {
		string hostToConnect = buffer.GetString();
		int portToConnect = buffer.GetInt();
		string originatorIpAddress = buffer.GetString();
		int originatorPort = buffer.GetInt();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("doInit({}) Receiving request for direct tcpip:" + " hostToConnect={}, portToConnect={}, originatorIpAddress={}, originatorPort={}", this, hostToConnect, portToConnect, originatorIpAddress, originatorPort);
		}
		SshdSocketAddress address;
		ITcpForwardingFilter.Type channelType = TcpipChannelType;
		switch (type.Ordinal()) {
		case 0 /* Direct */:
			address = new SshdSocketAddress(hostToConnect, portToConnect);
			break;
		case 1 /* Forwarded */:
			{
				IForwarder forwarder = service.Forwarder;
				address = forwarder.GetForwardedPort(portToConnect);
				break;
			}
		default:
			throw new System.InvalidOperationException("Unknown server channel type: " + channelType);
		}
		originatorAddress = new SshdSocketAddress(originatorIpAddress, originatorPort);
		tunnelEntrance = new SshdSocketAddress(hostToConnect, portToConnect);
		tunnelExit = address;
		ISession session = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		ITcpForwardingFilter filter = manager.TcpForwardingFilter;
		IOpenFuture f = new DefaultOpenFuture(this, this);
		try {
			if ((address == null) || (filter == null) || (!filter.CanConnect(channelType, address, session))) {
				if (debugEnabled) {
					log.Debug("doInit({})[{}][haveFilter={}] filtered out {}", this, type, filter != null, address);
				}
				try {
					f.SetException(new SshChannelOpenException(ChannelId, SshConstants.SshOpenAdministrativelyProhibited, "Connection denied"));
				}
				finally {
					base.Close(true);
				}
				return f;
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("doInit({})[{}] failed ({}) to consult forwarding filter: {}", session, channelType, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		@out = new ChannelAsyncOutputStream_1(this, this, SshConstants.SshMsgChannelData);
		IIoServiceFactory ioServiceFactory = manager.IoServiceFactory;
		connector = ioServiceFactory.CreateConnector(new TcpipServerChannel.PortIoHandler(this));
		IIoConnectFuture future = connector.Connect(address.ToInetSocketAddress(), null, LocalAddress);
		future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoConnectFuture>((future1) => HandleChannelConnectResult(f, future1)));
		return f;
	}

	/// <summary>
	/// Retrieves the <see cref="ChannelToPortHandler"/>. This is <c>null</c> when the forwarding connection is not open.
	/// </summary>
	/// <value>the port handler, if set, or <c>null</c> otherwise</value>
	public virtual ChannelToPortHandler Port => port;

	protected internal override bool MayWrite() {
		// We need to allow writing while closing in order to be able to flush the ChannelAsyncOutputStream.
		return !IsClosed;
	}

	protected internal virtual void HandleChannelConnectResult(IOpenFuture f, IIoConnectFuture future) {
		try {
			if (future.IsConnected) {
				HandleChannelOpenSuccess(f, future.Session);
				return;
			}
			System.Exception problem = ExceptionUtils.PeelException(future.Exception);
			if (problem != null) {
				HandleChannelOpenFailure(f, problem);
			}
		}
		catch (System.Exception t) when (Sharpen.Throwables.IsRuntime(t)) {
			System.Exception e = ExceptionUtils.PeelException(t);
			SignalChannelOpenFailure(e);
			try {
				f.SetException(e);
			}
			finally {
				NotifyStateChanged(e.GetType().GetSimpleName());
			}
		}
	}

	protected internal virtual void HandleChannelOpenSuccess(IOpenFuture f, IIoSession session) {
		port = CreateChannelToPortHandler(session);
		string changeEvent = session.ToString();
		try {
			SignalChannelOpenSuccess();
			f.SetOpened();
			if (f.IsCanceled) {
				Close(false).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((cf) => {
					f.Cancellation.SetCanceled();
				}));
			}
			else {
				// Now that we have sent the SSH_MSG_CHANNEL_OPEN_CONFIRMATION we may read from the port.
				session.ResumeRead();
			}
		}
		catch (System.Exception t) {
			System.Exception e = ExceptionUtils.PeelException(t);
			changeEvent = e.GetType().GetSimpleName();
			SignalChannelOpenFailure(e);
			f.SetException(e);
		}
		finally {
			NotifyStateChanged(changeEvent);
		}
	}

	protected internal virtual void HandleChannelOpenFailure(IOpenFuture f, System.Exception problem) {
		SignalChannelOpenFailure(problem);
		NotifyStateChanged(problem.GetType().GetSimpleName());
		try {
			if (problem is ConnectException) {
				f.SetException(new SshChannelOpenException(ChannelId, SshConstants.SshOpenConnectFailed, problem.Message, problem));
			}
			else {
				f.SetException(problem);
			}
		}
		finally {
			Close(true);
		}
	}

	public override void HandleEof() {
		base.HandleEof();
		if (port != null) {
			port.HandleEof();
		}
	}

	internal sealed class AbstractCloseable_2 : AbstractCloseable {
		internal AbstractCloseable_2(TcpipServerChannel outer_) {
			this.outer_ = outer_;
			Init_();
		}

		internal ICloseableExecutorService executor;

		protected internal override ICloseFuture DoCloseGracefully() {
			executor.Submit<ICloseFuture>(new CallableLambda<ICloseFuture>(() => outer_.connector.Close(false)));
			return null;
		}

		protected internal override void DoCloseImmediately() {
			executor.Submit<ICloseFuture>(new CallableLambda<ICloseFuture>(() => outer_.connector.Close(true).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((f) => executor.Close(true)))));
			outer_.port = null;
			base.DoCloseImmediately();
		}

		private void Init_() {
			executor = ThreadUtils.NewCachedThreadPool("TcpIpServerChannel-ConnectorCleanup[" + outer_.Session + "]");
		}

		internal readonly TcpipServerChannel outer_;
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Close(@out).Close(base.GetInnerCloseable()).Close(new AbstractCloseable_2(this)).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		port.SendToPort(SshConstants.SshMsgChannelData, data, off, len);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		throw new System.NotSupportedException(TcpipChannelType + " Tcpip channel does not support extended data");
	}

	protected internal virtual ChannelToPortHandler CreateChannelToPortHandler(IIoSession session) {
		return new ChannelToPortHandler(session, this);
	}

	internal class PortIoHandler : IIoHandler {
		internal PortIoHandler(TcpipServerChannel outer_) {
			this.outer_ = outer_;
		}

		public virtual void MessageReceived(IIoSession session, IReadable message) {
			if (outer_.IsClosing) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("messageReceived({}) Ignoring write to channel {} in CLOSING state", session, this.outer_);
				}
			}
			else {
				int length = message.Available();
				Buffer buffer = new ByteArrayBuffer(length, false);
				buffer.PutBuffer(message);
				session.SuspendRead();
				ThreadUtils.RunAsInternal<IIoWriteFuture>(new CallableLambda<IIoWriteFuture>(() => outer_.@out.WriteBuffer(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => {
					session.ResumeRead();
					System.Exception e = f.Exception;
					if (e != null) {
						outer_.log.Warn("messageReceived({}) channel={} signal close immediately=true due to {}[{}]", session, this.outer_, e.GetType().GetSimpleName(), e.Message);
						outer_.Close(true);
					}
					else if (outer_.log.IsTraceEnabled()) {
						outer_.log.Trace("messageReceived({}) channel={} message forwarded", session, this.outer_);
					}
				}))));
			}
		}

		public virtual void SessionCreated(IIoSession session) {
			// Delay reading until after the SSH_MSG_CHANNEL_OPEN_CONFIRMATION was sent. Otherwise we risk trying to
			// send channel data before having confirmed the channel opening.
			session.SuspendRead();
		}

		public virtual void SessionClosed(IIoSession session) {
			outer_.Close(false);
		}

		public virtual void ExceptionCaught(IIoSession session, System.Exception cause) {
			bool immediately = !session.IsOpen();
			if (outer_.log.IsDebugEnabled()) {
				outer_.log.Debug("exceptionCaught({}) signal close immediately={}", this.outer_, immediately, cause);
			}
			outer_.Close(immediately);
		}

		internal readonly TcpipServerChannel outer_;
	}
}
