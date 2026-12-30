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
using Closeable = SshdSharp.Common.Closeable;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using IoSession = SshdSharp.Common.Io.IoSession;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelForwardedX11 : AbstractClientChannel {
	private readonly IoSession serverSession;

	public ChannelForwardedX11(IoSession serverSession) : base("x11") {
		this.serverSession = serverSession;
	}

	public override OpenFuture Open() {
		lock (this) {
			InetSocketAddress remote = (InetSocketAddress)serverSession.GetRemoteAddress();
			if (closeFuture.IsClosed()) {
				throw new SshException("Session has been closed");
			}
			openFuture = new DefaultOpenFuture(remote, futureLock);
			Session session = GetSession();
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) SSH_MSG_CHANNEL_OPEN", this);
			}
			InetAddress remoteAddress = remote.GetAddress();
			string remoteHost = remoteAddress.GetHostAddress();
			LocalWindow wLocal = GetLocalWindow();
			string type = GetChannelType();
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN, remoteHost.Length + type.Length + Integer.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(GetChannelId());
			buffer.PutUInt(wLocal.GetSize());
			buffer.PutUInt(wLocal.GetPacketSize());
			buffer.PutString(remoteHost);
			buffer.PutUInt(remote.GetPort());
			WritePacket(buffer);
			return openFuture;
		}
	}

	protected internal override void DoOpen() {
		lock (this) {
			if (StreamingChannel.Streaming.Async.Equals(streaming)) {
				throw new System.ArgumentException("Asynchronous streaming isn't supported yet on this channel");
			}
			@out = new ChannelOutputStream(this, GetRemoteWindow(), log, SshConstants.SSH_MSG_CHANNEL_DATA, true);
			invertedIn = @out;
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Sequential(serverSession, base.GetInnerCloseable()).Build();
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		lock (this) {
			ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
			LocalWindow wLocal = GetLocalWindow();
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
