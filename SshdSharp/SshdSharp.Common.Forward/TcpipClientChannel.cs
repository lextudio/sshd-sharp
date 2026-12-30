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
namespace SshdSharp.Common.Forward;

using Sharpen;
using AbstractClientChannel = SshdSharp.Client.Channel.AbstractClientChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using NamedResource = SshdSharp.Common.NamedResource;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class TcpipClientChannel : AbstractClientChannel, ForwardingTunnelEndpointsProvider {
	/*
	 * Type of channel being created. The type's {@link #getName()} method returns the SSH request type
	 */
	public class Type : Sharpen.Enum, NamedResource {
		public static readonly Type Direct = (Type)new Type("direct-tcpip").Init("Direct", 0);

		public static readonly Type Forwarded = (Type)new Type("forwarded-tcpip").Init("Forwarded", 1);

		private static readonly Type[] values_ = { Direct, Forwarded };

		public static Type[] Values() {
			return (Type[])values_.Clone();
		}

		public static Type ValueOf(string name) {
			return (Type)Sharpen.Enum.ValueOf(typeof(Type), name);
		}

		public static readonly Set<TcpipClientChannel.Type> VALUES = Collections.UnmodifiableSet<TcpipClientChannel.Type>(EnumSet.AllOf<TcpipClientChannel.Type>(typeof(TcpipClientChannel.Type)));

		internal readonly string channelType;

		internal Type(string channelType) {
			this.channelType = channelType;
		}

		public virtual string GetName() {
			return channelType;
		}
	}

	protected internal readonly SshdSocketAddress remote;

	protected internal readonly ChannelToPortHandler port;

	protected internal SshdSocketAddress localEntry;

	private readonly TcpipClientChannel.Type typeEnum;

	private SshdSocketAddress tunnelEntrance;

	private SshdSocketAddress tunnelExit;

	public TcpipClientChannel(TcpipClientChannel.Type type, IoSession serverSession, SshdSocketAddress remote) : base(Objects.RequireNonNull<TcpipClientChannel.Type>(type, "No type specified").GetName()) {
		this.typeEnum = type;
		this.port = CreateChannelToPortHandler(Objects.RequireNonNull<IoSession>(serverSession, "No server session provided"));
		this.localEntry = new SshdSocketAddress((InetSocketAddress)serverSession.GetLocalAddress());
		this.remote = remote;
	}

	protected internal virtual ChannelToPortHandler CreateChannelToPortHandler(IoSession session) {
		return new ChannelToPortHandler(session, this);
	}

	public virtual TcpipClientChannel.Type GetTcpipChannelType() {
		return typeEnum;
	}

	public virtual void UpdateLocalForwardingEntry(LocalForwardingEntry entry) {
		Objects.RequireNonNull<LocalForwardingEntry>(entry, "No local forwarding entry provided");
		// OpenSSH requires the host string it passed in the tcpip-forward global request: it compares both host and
		// port and refuses the forwarding request when it doesn't match in the forwarded-tcpip request.
		//
		// Note: Apache MINA sshd is currently more lenient in that respect and compares only the port. RFC 4254
		// states that "Implementations MUST reject these messages unless they have previously requested a remote TCP/IP
		// port forwarding with the given port number"; it does not require the host name to be checked.
		localEntry = new SshdSocketAddress(entry.GetLocalAddress().GetHostName(), entry.GetBoundAddress().GetPort());
	}

	public override OpenFuture Open() {
		lock (this) {
			InetSocketAddress src;
			SshdSocketAddress dst;
			IoSession portSession = port.GetPortSession();
			InetSocketAddress loc = (InetSocketAddress)portSession.GetLocalAddress();
			TcpipClientChannel.Type openType = GetTcpipChannelType();
			switch (openType.Ordinal()) {
			case 0 /* Direct */:
				src = (InetSocketAddress)portSession.GetRemoteAddress();
				dst = this.remote;
				tunnelEntrance = new SshdSocketAddress(loc.GetHostString(), loc.GetPort());
				tunnelExit = new SshdSocketAddress(dst.GetHostName(), dst.GetPort());
				break;
			case 1 /* Forwarded */:
				src = (InetSocketAddress)portSession.GetRemoteAddress();
				dst = localEntry;
				tunnelEntrance = new SshdSocketAddress(src.GetHostString(), src.GetPort());
				tunnelExit = new SshdSocketAddress(loc.GetHostString(), loc.GetPort());
				break;
			default:
				throw new SshException("Unknown client channel type: " + openType);
			}
			if (closeFuture.IsClosed()) {
				throw new SshException("Session has been closed");
			}
			openFuture = new DefaultOpenFuture(src, futureLock);
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) send SSH_MSG_CHANNEL_OPEN", this);
			}
			Session session = GetSession();
			string srcHost = src.GetHostString();
			string dstHost = dst.GetHostName();
			LocalWindow wLocal = GetLocalWindow();
			string type = GetChannelType();
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN, type.Length + srcHost.Length + dstHost.Length + Long.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(GetChannelId());
			buffer.PutUInt(wLocal.GetSize());
			buffer.PutUInt(wLocal.GetPacketSize());
			buffer.PutString(dstHost);
			buffer.PutUInt(dst.GetPort());
			buffer.PutString(srcHost);
			buffer.PutUInt(src.GetPort());
			WritePacket(buffer);
			return openFuture;
		}
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(TcpipClientChannel outer_, Channel base0_, byte base1_) : base(base0_, base1_) {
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

		internal readonly TcpipClientChannel outer_;
	}

	protected internal override void DoOpen() {
		lock (this) {
			if (streaming == StreamingChannel.Streaming.Async) {
				asyncIn = new ChannelAsyncOutputStream_1(this, this, SshConstants.SSH_MSG_CHANNEL_DATA);
				asyncOut = new ChannelAsyncInputStream(this);
			}
			else {
				@out = new ChannelOutputStream(this, GetRemoteWindow(), log, SshConstants.SSH_MSG_CHANNEL_DATA, true);
				invertedIn = @out;
			}
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Sequential(port.GetPortSession(), base.GetInnerCloseable()).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		port.SendToPort(SshConstants.SSH_MSG_CHANNEL_DATA, data, off, len);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		throw new System.NotSupportedException(GetChannelType() + " Tcpip channel does not support extended data");
	}

	public override void HandleEof() {
		base.HandleEof();
		port.HandleEof();
	}

	public virtual SshdSocketAddress GetTunnelEntrance() {
		return tunnelEntrance;
	}

	public virtual SshdSocketAddress GetTunnelExit() {
		return tunnelExit;
	}
}
