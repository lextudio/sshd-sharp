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
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelToPortHandler = SshdSharp.Common.Forward.ChannelToPortHandler;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ExecutorServiceCarrier = SshdSharp.Common.Util.Threads.ExecutorServiceCarrier;
using FactoryManager = SshdSharp.Common.FactoryManager;
using Forwarder = SshdSharp.Common.Forward.Forwarder;
using ForwardingTunnelEndpointsProvider = SshdSharp.Common.Forward.ForwardingTunnelEndpointsProvider;
using IoConnectFuture = SshdSharp.Common.Io.IoConnectFuture;
using IoConnector = SshdSharp.Common.Io.IoConnector;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using IoServiceFactory = SshdSharp.Common.Io.IoServiceFactory;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using Readable = SshdSharp.Common.Util.Readable;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Session = SshdSharp.Common.Session.Session;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class TcpipServerChannel : AbstractServerChannel, ForwardingTunnelEndpointsProvider {
	public abstract class TcpipFactory : ChannelFactory, ExecutorServiceCarrier {
		internal readonly TcpForwardingFilter.Type type;

		protected internal TcpipFactory(TcpForwardingFilter.Type type) {
			this.type = type;
		}

		public TcpForwardingFilter.Type GetType() {
			return type;
		}

		public string GetName() {
			return type.GetName();
		}

		public virtual CloseableExecutorService GetExecutorService() {
			return null;
		}

		public virtual Channel CreateChannel(Session session) {
			return new TcpipServerChannel(GetType(), ThreadUtils.NoClose(GetExecutorService()));
		}
	}

	private readonly TcpForwardingFilter.Type type;

	private IoConnector connector;

	private volatile ChannelToPortHandler port;

	private ChannelAsyncOutputStream @out;

	private SshdSocketAddress tunnelEntrance;

	private SshdSocketAddress tunnelExit;

	private SshdSocketAddress originatorAddress;

	private SocketAddress localAddress;

	public TcpipServerChannel(TcpForwardingFilter.Type type, CloseableExecutorService executor) : base("", Collections.EmptyList<global::SshdSharp.Common.Channel.RequestHandler<Channel>>(), executor) {
		this.type = Objects.RequireNonNull<TcpForwardingFilter.Type>(type, "No channel type specified");
	}

	public virtual TcpForwardingFilter.Type GetTcpipChannelType() {
		return type;
	}

	public virtual SocketAddress GetLocalAddress() {
		return localAddress;
	}

	public virtual void SetLocalAddress(SocketAddress localAddress) {
		this.localAddress = localAddress;
	}

	public virtual SshdSocketAddress GetTunnelEntrance() {
		return tunnelEntrance;
	}

	public virtual SshdSocketAddress GetTunnelExit() {
		return tunnelExit;
	}

	public virtual SshdSocketAddress GetOriginatorAddress() {
		return originatorAddress;
	}

	public override void HandleWindowAdjust(Buffer buffer) {
		base.HandleWindowAdjust(buffer);
		if (@out != null) {
			@out.OnWindowExpanded();
		}
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(TcpipServerChannel outer_, Channel base0_, byte base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		protected internal override CloseFuture DoCloseGracefully() {
			DefaultCloseFuture result = new DefaultCloseFuture(outer_.GetChannelId(), futureLock);
			CloseFuture packetsWritten = base.DoCloseGracefully();
			packetsWritten.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((p) => {
				try {
					// The channel writes EOF directly through the SSH session
					IoWriteFuture eofSent = outer_.SendEof();
					if (eofSent != null) {
						eofSent.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((f) => result.SetClosed()));
						return;
					}
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					outer_.GetSession().ExceptionCaught(e);
				}
				result.SetClosed();
			}));
			return result;
		}

		internal readonly TcpipServerChannel outer_;
	}

	protected internal override OpenFuture DoInit(Buffer buffer) {
		string hostToConnect = buffer.GetString();
		int portToConnect = buffer.GetInt();
		string originatorIpAddress = buffer.GetString();
		int originatorPort = buffer.GetInt();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("doInit({}) Receiving request for direct tcpip:" + " hostToConnect={}, portToConnect={}, originatorIpAddress={}, originatorPort={}", this, hostToConnect, portToConnect, originatorIpAddress, originatorPort);
		}
		SshdSocketAddress address;
		TcpForwardingFilter.Type channelType = GetTcpipChannelType();
		switch (type.Ordinal()) {
		case 0 /* Direct */:
			address = new SshdSocketAddress(hostToConnect, portToConnect);
			break;
		case 1 /* Forwarded */:
			{
				Forwarder forwarder = service.GetForwarder();
				address = forwarder.GetForwardedPort(portToConnect);
				break;
			}
		default:
			throw new System.InvalidOperationException("Unknown server channel type: " + channelType);
		}
		originatorAddress = new SshdSocketAddress(originatorIpAddress, originatorPort);
		tunnelEntrance = new SshdSocketAddress(hostToConnect, portToConnect);
		tunnelExit = address;
		Session session = GetSession();
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
		TcpForwardingFilter filter = manager.GetTcpForwardingFilter();
		OpenFuture f = new DefaultOpenFuture(this, this);
		try {
			if ((address == null) || (filter == null) || (!filter.CanConnect(channelType, address, session))) {
				if (debugEnabled) {
					log.Debug("doInit({})[{}][haveFilter={}] filtered out {}", this, type, filter != null, address);
				}
				try {
					f.SetException(new SshChannelOpenException(GetChannelId(), SshConstants.SSH_OPEN_ADMINISTRATIVELY_PROHIBITED, "Connection denied"));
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
		@out = new ChannelAsyncOutputStream_1(this, this, SshConstants.SSH_MSG_CHANNEL_DATA);
		IoServiceFactory ioServiceFactory = manager.GetIoServiceFactory();
		connector = ioServiceFactory.CreateConnector(new TcpipServerChannel.PortIoHandler(this));
		IoConnectFuture future = connector.Connect(address.ToInetSocketAddress(), null, GetLocalAddress());
		future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoConnectFuture>((future1) => HandleChannelConnectResult(f, future1)));
		return f;
	}

	/*
	 * Retrieves the {@link ChannelToPortHandler}. This is {@code null} when the forwarding connection is not open.
	 *
	 * @return the port handler, if set, or {@code null} otherwise
	 */
	public virtual ChannelToPortHandler GetPort() {
		return port;
	}

	protected internal override bool MayWrite() {
		// We need to allow writing while closing in order to be able to flush the ChannelAsyncOutputStream.
		return !IsClosed();
	}

	protected internal virtual void HandleChannelConnectResult(OpenFuture f, IoConnectFuture future) {
		try {
			if (future.IsConnected()) {
				HandleChannelOpenSuccess(f, future.GetSession());
				return;
			}
			System.Exception problem = ExceptionUtils.PeelException(future.GetException());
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

	protected internal virtual void HandleChannelOpenSuccess(OpenFuture f, IoSession session) {
		port = CreateChannelToPortHandler(session);
		string changeEvent = session.ToString();
		try {
			SignalChannelOpenSuccess();
			f.SetOpened();
			if (f.IsCanceled()) {
				Close(false).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((cf) => {
					f.GetCancellation().SetCanceled();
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

	protected internal virtual void HandleChannelOpenFailure(OpenFuture f, System.Exception problem) {
		SignalChannelOpenFailure(problem);
		NotifyStateChanged(problem.GetType().GetSimpleName());
		try {
			if (problem is ConnectException) {
				f.SetException(new SshChannelOpenException(GetChannelId(), SshConstants.SSH_OPEN_CONNECT_FAILED, problem.Message, problem));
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

		internal CloseableExecutorService executor;

		protected internal override CloseFuture DoCloseGracefully() {
			executor.Submit<CloseFuture>(new CallableLambda<CloseFuture>(() => outer_.connector.Close(false)));
			return null;
		}

		protected internal override void DoCloseImmediately() {
			executor.Submit<CloseFuture>(new CallableLambda<CloseFuture>(() => outer_.connector.Close(true).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((f) => executor.Close(true)))));
			outer_.port = null;
			base.DoCloseImmediately();
		}

		private void Init_() {
			executor = ThreadUtils.NewCachedThreadPool("TcpIpServerChannel-ConnectorCleanup[" + outer_.GetSession() + "]");
		}

		internal readonly TcpipServerChannel outer_;
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Close(@out).Close(base.GetInnerCloseable()).Close(new AbstractCloseable_2(this)).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		port.SendToPort(SshConstants.SSH_MSG_CHANNEL_DATA, data, off, len);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		throw new System.NotSupportedException(GetTcpipChannelType() + " Tcpip channel does not support extended data");
	}

	protected internal virtual ChannelToPortHandler CreateChannelToPortHandler(IoSession session) {
		return new ChannelToPortHandler(session, this);
	}

	internal class PortIoHandler : IoHandler {
		internal PortIoHandler(TcpipServerChannel outer_) {
			this.outer_ = outer_;
		}

		public virtual void MessageReceived(IoSession session, Readable message) {
			if (outer_.IsClosing()) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("messageReceived({}) Ignoring write to channel {} in CLOSING state", session, this.outer_);
				}
			}
			else {
				int length = message.Available();
				Buffer buffer = new ByteArrayBuffer(length, false);
				buffer.PutBuffer(message);
				session.SuspendRead();
				ThreadUtils.RunAsInternal<IoWriteFuture>(new CallableLambda<IoWriteFuture>(() => outer_.@out.WriteBuffer(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((f) => {
					session.ResumeRead();
					System.Exception e = f.GetException();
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

		public virtual void SessionCreated(IoSession session) {
			// Delay reading until after the SSH_MSG_CHANNEL_OPEN_CONFIRMATION was sent. Otherwise we risk trying to
			// send channel data before having confirmed the channel opening.
			session.SuspendRead();
		}

		public virtual void SessionClosed(IoSession session) {
			outer_.Close(false);
		}

		public virtual void ExceptionCaught(IoSession session, System.Exception cause) {
			bool immediately = !session.IsOpen();
			if (outer_.log.IsDebugEnabled()) {
				outer_.log.Debug("exceptionCaught({}) signal close immediately={}", this.outer_, immediately, cause);
			}
			outer_.Close(immediately);
		}

		internal readonly TcpipServerChannel outer_;
	}
}
