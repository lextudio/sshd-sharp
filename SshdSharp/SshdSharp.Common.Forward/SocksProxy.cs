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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IIoHandler = SshdSharp.Common.Io.IIoHandler;
using IIoOutputStream = SshdSharp.Common.Io.IIoOutputStream;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IReadable = SshdSharp.Common.Util.IReadable;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/// <summary>SOCKS proxy server, supporting simple socks4/5 protocols.</summary>
public class SocksProxy : AbstractCloseable, IIoHandler {
	private readonly IConnectionService service;

	private readonly Map<IIoSession, SocksProxy.Proxy> proxies = new ConcurrentHashMap<IIoSession, SocksProxy.Proxy>();

	public SocksProxy(IConnectionService service) {
		this.service = service;
	}

	public virtual void SessionCreated(IIoSession session) {
		if (IsClosing) {
			throw new SshException("SocksProxy is closing or closed: " + state);
		}
	}

	public virtual void SessionClosed(IIoSession session) {
		SocksProxy.Proxy proxy = proxies.Remove(session);
		if (proxy != null) {
			proxy.Close();
		}
	}

	public virtual void MessageReceived(IIoSession session, IReadable message) {
		Buffer buffer = new ByteArrayBuffer(message.Available() + Long.SIZE, false);
		buffer.PutBuffer(message);
		SocksProxy.Proxy proxy = proxies.Get(session);
		if (proxy == null) {
			int version = buffer.GetUByte();
			if (version == 0x04) {
				proxy = new SocksProxy.Socks4(this, session);
			}
			else if (version == 0x05) {
				proxy = new SocksProxy.Socks5(this, session);
			}
			else {
				throw new System.InvalidOperationException("Unsupported version: " + version);
			}
			proxy.OnMessage(buffer);
			proxies.Put(session, proxy);
		}
		else {
			proxy.OnMessage(buffer);
		}
	}

	public virtual void ExceptionCaught(IIoSession session, System.Exception cause) {
		log.Warn("Exception caught, closing socks proxy", cause);
		session.Close(false);
	}

	public abstract class Proxy : Closeable {
		protected internal IIoSession session;

		protected internal TcpipClientChannel channel;

		protected internal Proxy(IIoSession session) {
			this.session = session;
		}

		protected internal virtual void OnMessage(Buffer buffer) {
			session.SuspendRead();
			ThreadUtils.RunAsInternal<IIoOutputStream, IIoWriteFuture>(channel.AsyncIn, new global::SshdSharp.Common.Util.Io.Functors.IOFunctionLambda<IIoOutputStream, IIoWriteFuture>((@out) => @out.WriteBuffer(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => session.ResumeRead()))));
		}

		public virtual void Close() {
			if (channel != null) {
				channel.Close(false);
			}
		}

		protected internal virtual int GetUByte(Buffer buffer) {
			return buffer.GetUByte();
		}

		protected internal virtual int GetUShort(Buffer buffer) {
			return (GetUByte(buffer) << Byte.SIZE) + GetUByte(buffer);
		}
	}

	public class Socks4 : SocksProxy.Proxy {
		public Socks4(SocksProxy outer_, IIoSession session) : base(session) {
			this.outer_ = outer_;
		}

		protected internal override void OnMessage(Buffer buffer) {
			if (channel == null) {
				int cmd = buffer.GetUByte();
				if (cmd != 1) {
					throw new System.InvalidOperationException("Unsupported socks command: " + cmd);
				}
				int port = GetUShort(buffer);
				string host = Integer.ToString(GetUByte(buffer)) + "." + Integer.ToString(GetUByte(buffer)) + "." + Integer.ToString(GetUByte(buffer)) + "." + Integer.ToString(GetUByte(buffer));
				string userId = GetNTString(buffer);
				// Socks4a
				if (host.StartsWithOrdinal("0.0.0.")) {
					host = GetNTString(buffer);
				}
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("Received socks4 connection request for {} to {}:{}", userId, host, port);
				}
				SshdSocketAddress remote = new SshdSocketAddress(host, port);
				channel = new TcpipClientChannel(TcpipClientChannel.Type.Direct, session, remote);
				channel.SetStreaming(IStreamingChannel.Streaming.Async);
				session.SuspendRead();
				outer_.service.RegisterChannel(channel);
				channel.Open().AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IOpenFuture>((a0_) => this.OnChannelOpened(a0_)));
			}
			else {
				base.OnMessage(buffer);
			}
		}

		protected internal virtual void OnChannelOpened(IOpenFuture future) {
			session.ResumeRead();
			Buffer buffer = new ByteArrayBuffer(Long.SIZE, false);
			buffer.PutByte(unchecked((byte)(0x00)));
			System.Exception t = future.Exception;
			if (t != null) {
				outer_.service.UnregisterChannel(channel);
				channel.Close(true);
				buffer.PutByte(unchecked((byte)(0x5b)));
			}
			else {
				buffer.PutByte(unchecked((byte)(0x5a)));
			}
			buffer.PutByte(unchecked((byte)(0x00)));
			buffer.PutByte(unchecked((byte)(0x00)));
			buffer.PutByte(unchecked((byte)(0x00)));
			buffer.PutByte(unchecked((byte)(0x00)));
			buffer.PutByte(unchecked((byte)(0x00)));
			buffer.PutByte(unchecked((byte)(0x00)));
			try {
				session.WriteBuffer(buffer);
			}
			catch (System.IO.IOException e) {
				// TODO Auto-generated catch block
				outer_.log.Error("Failed ({}) to send channel open packet for {}: {}", e.GetType().GetSimpleName(), channel, e.Message);
				throw new System.InvalidOperationException("Failed to send packet", e);
			}
		}

		protected internal virtual string GetNTString(Buffer buffer) {
			StringBuilder sb = new StringBuilder();
			for (char c = (char)GetUByte(buffer); c != '\u0000'; c = (char)GetUByte(buffer)) {
				sb.Append(c);
			}
			return sb.ToString();
		}

		internal readonly SocksProxy outer_;
	}

	internal class Socks5State : Sharpen.Enum {
		[Sharpen.JavaName("GREETING")] public static readonly Socks5State Greeting = (Socks5State)new Socks5State().Init("GREETING", 0);

		[Sharpen.JavaName("CONNECT_REQUEST")] public static readonly Socks5State ConnectRequest = (Socks5State)new Socks5State().Init("CONNECT_REQUEST", 1);

		[Sharpen.JavaName("OPENING_CHANNEL")] public static readonly Socks5State OpeningChannel = (Socks5State)new Socks5State().Init("OPENING_CHANNEL", 2);

		[Sharpen.JavaName("FORWARDING")] public static readonly Socks5State Forwarding = (Socks5State)new Socks5State().Init("FORWARDING", 3);

		[Sharpen.JavaName("CLOSED")] public static readonly Socks5State Closed = (Socks5State)new Socks5State().Init("CLOSED", 4);

		private static readonly Socks5State[] values_ = { Greeting, ConnectRequest, OpeningChannel, Forwarding, Closed };

		public static Socks5State[] Values() {
			return (Socks5State[])values_.Clone();
		}

		public static Socks5State ValueOf(string name) {
			return (Socks5State)Sharpen.Enum.ValueOf(typeof(Socks5State), name);
		}
	}

	public class Socks5 : SocksProxy.Proxy {
		internal SocksProxy.Socks5State state = SocksProxy.Socks5State.Greeting;

		internal Buffer pending = new ByteArrayBuffer();

		public Socks5(SocksProxy outer_, IIoSession session) : base(session) {
			this.outer_ = outer_;
		}

		protected internal override void OnMessage(Buffer buffer) {
			lock (this) {
				if (state == SocksProxy.Socks5State.Forwarding && pending.Available() == 0) {
					base.OnMessage(buffer);
					return;
				}
				pending.PutBuffer(buffer);
				ProcessPending();
			}
		}

		protected internal virtual void ProcessPending() {
			if (state == SocksProxy.Socks5State.OpeningChannel || state == SocksProxy.Socks5State.Closed) {
				return;
			}
			if (state == SocksProxy.Socks5State.Forwarding) {
				ForwardPending();
				return;
			}
			if (state == SocksProxy.Socks5State.Greeting) {
				if (pending.Available() < 1) {
					return;
				}
				int authMethodsCount = pending.RawByte(pending.Rpos()) & 0xFF;
				if (pending.Available() < authMethodsCount + 1) {
					return;
				}
				pending.GetUByte();
				bool foundNoAuth = false;
				for (int index = 0; index < authMethodsCount; index++) {
					foundNoAuth |= pending.GetUByte() == 0;
				}
				pending.Compact();
				Buffer response = new ByteArrayBuffer(2, false);
				response.PutByte(unchecked((byte)(0x05)));
				response.PutByte((byte)(foundNoAuth ? 0x00 : 0xFF));
				session.WriteBuffer(response);
				if (!foundNoAuth) {
					throw new System.InvalidOperationException("Received socks5 greeting without NoAuth method");
				}
				else if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("Received socks5 greeting");
				}
				state = SocksProxy.Socks5State.ConnectRequest;
			}
			if (state == SocksProxy.Socks5State.ConnectRequest) {
				if (pending.Available() < 4) {
					return;
				}
				int offset = pending.Rpos();
				int version = pending.RawByte(offset) & 0xFF;
				if (version != 0x05) {
					throw new System.InvalidOperationException("Unexpected version: " + version);
				}
				int cmd = pending.RawByte(offset + 1) & 0xFF;
				if (cmd != 1) {
					// establish a TCP/IP stream connection
					throw new System.InvalidOperationException("Unsupported socks command: " + cmd);
				}
				int res = pending.RawByte(offset + 2) & 0xFF;
				if (res != 0) {
					if (outer_.log.IsDebugEnabled()) {
						outer_.log.Debug("No zero reserved value: {}", res);
					}
				}
				int type = pending.RawByte(offset + 3) & 0xFF;
				int addressLength;
				if (type == 0x01) {
					addressLength = 4;
				}
				else if (type == 0x03) {
					if (pending.Available() < 5) {
						return;
					}
					addressLength = pending.RawByte(offset + 4) & 0xFF;
				}
				else if (type == 0x04) {
					addressLength = 16;
				}
				else {
					throw new System.InvalidOperationException("Unsupported address type: " + type);
				}
				int requestLength = 4 + (type == 0x03 ? 1 : 0) + addressLength + 2;
				if (pending.Available() < requestLength) {
					return;
				}
				GetUByte(pending);
				// version already checked above
				GetUByte(pending);
				// command already checked above
				GetUByte(pending);
				// reserved byte
				GetUByte(pending);
				// address type
				string host;
				if (type == 0x01) {
					host = Integer.ToString(GetUByte(pending)) + "." + Integer.ToString(GetUByte(pending)) + "." + Integer.ToString(GetUByte(pending)) + "." + Integer.ToString(GetUByte(pending));
				}
				else if (type == 0x03) {
					host = GetBLString(pending);
				}
				else {
					StringBuilder address = new StringBuilder();
					for (int index = 0; index < 8; index++) {
						if (index > 0) {
							address.Append(':');
						}
						address.Append(Integer.ToHexString(GetUShort(pending)));
					}
					host = address.ToString();
				}
				int port = GetUShort(pending);
				pending.Compact();
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("Received socks5 connection request to {}:{}", host, port);
				}
				SshdSocketAddress remote = new SshdSocketAddress(host, port);
				channel = new TcpipClientChannel(TcpipClientChannel.Type.Direct, session, remote);
				channel.SetStreaming(IStreamingChannel.Streaming.Async);
				session.SuspendRead();
				outer_.service.RegisterChannel(channel);
				state = SocksProxy.Socks5State.OpeningChannel;
				channel.Open().AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IOpenFuture>((a0_) => this.OnChannelOpened(a0_)));
			}
		}

		protected internal virtual void OnChannelOpened(IOpenFuture future) {
			lock (this) {
				System.Exception t = future.Exception;
				if (t != null) {
					outer_.service.UnregisterChannel(channel);
					channel.Close(true);
					pending.Clear(true);
					state = SocksProxy.Socks5State.Closed;
					SendReply(unchecked((byte)(0x01)), new RunnableLambda(() => session.Close(false)));
					return;
				}
				state = SocksProxy.Socks5State.Forwarding;
				SendReply(unchecked((byte)(0x00)), new RunnableLambda(() => this.ForwardPending()));
			}
		}

		protected internal virtual void SendReply(byte status, Runnable completion) {
			Buffer response = new ByteArrayBuffer(10, false);
			// VER, REP, RSV, ATYP=IPv4, BND.ADDR=0.0.0.0, BND.PORT=0
			response.PutRawBytes(new byte[] { 0x05, status, 0x00, 0x01, 0, 0, 0, 0, 0, 0 });
			try {
				session.WriteBuffer(response).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((future) => {
					if (future.IsWritten) {
						completion.Run();
					}
					else {
						session.Close(true);
					}
				}));
			}
			catch (System.IO.IOException e) {
				outer_.log.Error("Failed ({}) to send channel open response for {}: {}", e.GetType().GetSimpleName(), channel, e.Message);
				session.Close(true);
			}
		}

		protected internal virtual void ForwardPending() {
			lock (this) {
				if (state != SocksProxy.Socks5State.Forwarding) {
					return;
				}
				Buffer payload = pending;
				pending = new ByteArrayBuffer();
				if (payload.Available() == 0) {
					session.ResumeRead();
					return;
				}
				int payloadSize = payload.Available();
				session.SuspendRead();
				try {
					ThreadUtils.RunAsInternal<IIoOutputStream, IIoWriteFuture>(channel.AsyncIn, new global::SshdSharp.Common.Util.Io.Functors.IOFunctionLambda<IIoOutputStream, IIoWriteFuture>((@out) => @out.WriteBuffer(payload).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((future) => {
						if (future.Exception == null) {
							if (outer_.log.IsDebugEnabled()) {
								outer_.log.Debug("Forwarded {} queued socks5 bytes", payloadSize);
							}
							session.ResumeRead();
						}
						else {
							session.Close(true);
						}
					}))));
				}
				catch (System.IO.IOException e) {
					outer_.log.Error("Failed ({}) to forward {} queued bytes for {}: {}", e.GetType().GetSimpleName(), payloadSize, channel, e.Message);
					session.Close(true);
				}
			}
		}

		protected internal virtual string GetBLString(Buffer buffer) {
			int length = GetUByte(buffer);
			StringBuilder sb = new StringBuilder(length);
			for (int i = 0; i < length; i++) {
				sb.Append((char)GetUByte(buffer));
			}
			return sb.ToString();
		}

		internal readonly SocksProxy outer_;
	}
}
