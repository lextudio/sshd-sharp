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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Implements forwarding messages received from a channel to a port in TCP/IP port forwarding.</summary>
public class ChannelToPortHandler : AbstractLoggingBean {
	private readonly IIoSession port;

	private readonly IChannel channel;

	public ChannelToPortHandler(IIoSession port, IChannel channel) {
		this.port = Objects.RequireNonNull<IIoSession>(port, "No port IoSession");
		this.channel = Objects.RequireNonNull<IChannel>(channel, "No Channel");
	}

	/// <summary>Retrieves the <see cref="IIoSession"/> for the port connection.</summary>
	/// <value>the <see cref="IIoSession"/>, never <c>null</c></value>
	public virtual IIoSession PortSession => port;

	/// <summary>
	/// Perform appropriate actions on the port session when the channel received an SSH_MSG_CHANNEL_EOF message.
	/// </summary>
	/// <exception cref="System.IO.IOException"></exception>
	public virtual void HandleEof() {
		// Forward the EOF out to whatever is connected to the port by shutting down the output stream.
		port.ShutdownOutputStream();
	}

	/// <summary>Write data to the port directly without adjusting the channel window.</summary>
	/// <param name="buffer">data to write to the port</param>
	/// <returns>an <see cref="IIoWriteFuture"/> fulfilled once the data has been written</returns>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual IIoWriteFuture SendToPort(Buffer buffer) {
		return port.WriteBuffer(buffer);
	}

	/// <summary>
	/// Forwards data received on the SSH channel to the port and adjust the channel window once the data has been
	/// written.
	/// </summary>
	/// <param name="cmd">the SSH command, typically @link SshConstants#SSH_MSG_CHANNEL_DATA}, used for logging only</param>
	/// <param name="data">to forward</param>
	/// <param name="off">offset in <c>data</c> of the start of the data to forward</param>
	/// <param name="len">number of bytes to forward</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void SendToPort(byte cmd, byte[] data, int off, long len) {
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
		Buffer buf = ByteArrayBuffer.GetCompactClone(data, off, (int)len);
		SendToPort(buf).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((future) => {
			if (future.IsWritten) {
				HandleWriteDataSuccess(cmd, buf.Array(), 0, (int)len);
			}
			else {
				HandleWriteDataFailure(cmd, buf.Array(), 0, (int)len, future.Exception);
			}
		}));
	}

	protected internal virtual void HandleWriteDataSuccess(byte cmd, byte[] data, int off, int len) {
		CheckWindow(cmd, len);
	}

	protected internal virtual void HandleWriteDataFailure(byte cmd, byte[] data, int off, int len, System.Exception t) {
		Debug("handleWriteDataFailure({}, {})[{}] failed ({}) to write len={}: {}", channel, port, SshConstants.GetCommandMessageName(cmd & 0xFF), t.GetType().GetSimpleName(), len, t.Message, t);
		if (port.IsOpen()) {
			// SSHD-795 IOException (Broken pipe) on a socket local forwarding channel causes SSH client-server
			// connection down
			if (log.IsDebugEnabled()) {
				log.Debug("handleWriteDataFailure({})[{}] closing session={}", channel, SshConstants.GetCommandMessageName(cmd & 0xFF), port);
			}
			CheckWindow(cmd, len);
			channel.Close(false);
		}
		else {
			// In case remote entity has closed the socket, data coming from the SSH channel should be
			// simply discarded
			if (log.IsDebugEnabled()) {
				log.Debug("handleWriteDataFailure({})[{}] ignoring writeDataFailure {} because ioSession {} is already closing ", channel, SshConstants.GetCommandMessageName(cmd & 0xFF), t, port);
			}
			CheckWindow(cmd, len);
		}
	}

	private void CheckWindow(byte cmd, long len) {
		try {
			LocalWindow wLocal = channel.LocalWindow;
			if (wLocal.IsOpen) {
				wLocal.Release(len);
			}
		}
		catch (System.Exception e) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleWriteDataSuccess({})[{}] failed ({}) to check local window: {}", channel, SshConstants.GetCommandMessageName(cmd & 0xFF), e.GetType().GetSimpleName(), e.Message);
			}
			channel.Session.ExceptionCaught(e);
		}
	}
}
