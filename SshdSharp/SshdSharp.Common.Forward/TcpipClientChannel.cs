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
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using INamedResource = SshdSharp.Common.INamedResource;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using ISession = SshdSharp.Common.Session.ISession;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>TODO Add javadoc</summary>
public class TcpipClientChannel : AbstractClientChannel, IForwardingTunnelEndpointsProvider {
	/// <summary>
	/// Type of channel being created. The type's <see cref="TcpipClientChannel.Type.Name"/> method returns the SSH request type
	/// </summary>
	public class Type : Sharpen.Enum, INamedResource {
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

		public virtual string Name => channelType;
	}

	protected internal readonly SshdSocketAddress remote;

	protected internal readonly ChannelToPortHandler port;

	protected internal SshdSocketAddress localEntry;

	private readonly TcpipClientChannel.Type typeEnum;

	private SshdSocketAddress tunnelEntrance;

	private SshdSocketAddress tunnelExit;

	public TcpipClientChannel(TcpipClientChannel.Type type, IIoSession serverSession, SshdSocketAddress remote) : base(Objects.RequireNonNull<TcpipClientChannel.Type>(type, "No type specified").Name) {
		this.typeEnum = type;
		this.port = CreateChannelToPortHandler(Objects.RequireNonNull<IIoSession>(serverSession, "No server session provided"));
		this.localEntry = new SshdSocketAddress((InetSocketAddress)serverSession.LocalAddress);
		this.remote = remote;
	}

	protected internal virtual ChannelToPortHandler CreateChannelToPortHandler(IIoSession session) {
		return new ChannelToPortHandler(session, this);
	}

	public virtual TcpipClientChannel.Type TcpipChannelType => typeEnum;

	public virtual void UpdateLocalForwardingEntry(LocalForwardingEntry entry) {
		Objects.RequireNonNull<LocalForwardingEntry>(entry, "No local forwarding entry provided");
		// OpenSSH requires the host string it passed in the tcpip-forward global request: it compares both host and
		// port and refuses the forwarding request when it doesn't match in the forwarded-tcpip request.
		//
		// Note: Apache MINA sshd is currently more lenient in that respect and compares only the port. RFC 4254
		// states that "Implementations MUST reject these messages unless they have previously requested a remote TCP/IP
		// port forwarding with the given port number"; it does not require the host name to be checked.
		localEntry = new SshdSocketAddress(entry.LocalAddress.HostName, entry.BoundAddress.Port);
	}

	public override IOpenFuture Open() {
		lock (this) {
			InetSocketAddress src;
			SshdSocketAddress dst;
			IIoSession portSession = port.PortSession;
			InetSocketAddress loc = (InetSocketAddress)portSession.LocalAddress;
			TcpipClientChannel.Type openType = TcpipChannelType;
			switch (openType.Ordinal()) {
			case 0 /* Direct */:
				src = (InetSocketAddress)portSession.RemoteAddress;
				dst = this.remote;
				tunnelEntrance = new SshdSocketAddress(loc.GetHostString(), loc.GetPort());
				tunnelExit = new SshdSocketAddress(dst.HostName, dst.Port);
				break;
			case 1 /* Forwarded */:
				src = (InetSocketAddress)portSession.RemoteAddress;
				dst = localEntry;
				tunnelEntrance = new SshdSocketAddress(src.GetHostString(), src.GetPort());
				tunnelExit = new SshdSocketAddress(loc.GetHostString(), loc.GetPort());
				break;
			default:
				throw new SshException("Unknown client channel type: " + openType);
			}
			if (closeFuture.IsClosed) {
				throw new SshException("Session has been closed");
			}
			openFuture = new DefaultOpenFuture(src, futureLock);
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) send SSH_MSG_CHANNEL_OPEN", this);
			}
			ISession session = Session;
			string srcHost = src.GetHostString();
			string dstHost = dst.HostName;
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
			string type = ChannelType;
			Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelOpen, type.Length + srcHost.Length + dstHost.Length + Long.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(ChannelId);
			buffer.PutUInt(wLocal.Size);
			buffer.PutUInt(wLocal.PacketSize);
			buffer.PutString(dstHost);
			buffer.PutUInt(dst.Port);
			buffer.PutString(srcHost);
			buffer.PutUInt(src.GetPort());
			WritePacket(buffer);
			return openFuture;
		}
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(TcpipClientChannel outer_, IChannel base0_, byte base1_) : base(base0_, base1_) {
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

		internal readonly TcpipClientChannel outer_;
	}

	protected internal override void DoOpen() {
		lock (this) {
			if (streaming == IStreamingChannel.Streaming.Async) {
				asyncIn = new ChannelAsyncOutputStream_1(this, this, SshConstants.SshMsgChannelData);
				asyncOut = new ChannelAsyncInputStream(this);
			}
			else {
				@out = new ChannelOutputStream(this, RemoteWindow, log, SshConstants.SshMsgChannelData, true);
				invertedIn = @out;
			}
		}
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Sequential(port.PortSession, base.GetInnerCloseable()).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		port.SendToPort(SshConstants.SshMsgChannelData, data, off, len);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		throw new System.NotSupportedException(ChannelType + " Tcpip channel does not support extended data");
	}

	public override void HandleEof() {
		base.HandleEof();
		port.HandleEof();
	}

	public virtual SshdSocketAddress TunnelEntrance => tunnelEntrance;

	public virtual SshdSocketAddress TunnelExit => tunnelExit;
}
