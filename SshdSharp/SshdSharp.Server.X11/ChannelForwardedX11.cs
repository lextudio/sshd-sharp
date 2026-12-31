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
namespace SshdSharp.Server.X11;

using Sharpen;
using AbstractClientChannel = SshdSharp.Client.Channel.AbstractClientChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using ISession = SshdSharp.Common.Session.ISession;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class ChannelForwardedX11 : AbstractClientChannel {
	private readonly IIoSession serverSession;

	public ChannelForwardedX11(IIoSession serverSession) : base("x11") {
		this.serverSession = serverSession;
	}

	public override IOpenFuture Open() {
		lock (this) {
			InetSocketAddress remote = (InetSocketAddress)serverSession.RemoteAddress;
			if (closeFuture.IsClosed) {
				throw new SshException("Session has been closed");
			}
			openFuture = new DefaultOpenFuture(remote, futureLock);
			ISession session = Session;
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) SSH_MSG_CHANNEL_OPEN", this);
			}
			InetAddress remoteAddress = remote.GetAddress();
			string remoteHost = remoteAddress.GetHostAddress();
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
			string type = ChannelType;
			Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelOpen, remoteHost.Length + type.Length + Integer.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(ChannelId);
			buffer.PutUInt(wLocal.Size);
			buffer.PutUInt(wLocal.PacketSize);
			buffer.PutString(remoteHost);
			buffer.PutUInt(remote.GetPort());
			WritePacket(buffer);
			return openFuture;
		}
	}

	protected internal override void DoOpen() {
		lock (this) {
			if (IStreamingChannel.Streaming.Async.Equals(streaming)) {
				throw new System.ArgumentException("Asynchronous streaming isn't supported yet on this channel");
			}
			@out = new ChannelOutputStream(this, RemoteWindow, log, SshConstants.SshMsgChannelData, true);
			invertedIn = @out;
		}
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Sequential(serverSession, base.GetInnerCloseable()).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		lock (this) {
			ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
			wLocal.Release(len);
			// use a clone in case data buffer is re-used
			Buffer packet = ByteArrayBuffer.GetCompactClone(data, off, (int)len);
			serverSession.WriteBuffer(packet);
		}
	}

	public override void HandleEof() {
		base.HandleEof();
		serverSession.Close(false);
	}
}
