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
namespace SshdSharp.Common.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ChannelStreamWriter = SshdSharp.Common.Channel.Throttle.ChannelStreamWriter;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using LoggingUtils = SshdSharp.Common.Util.Logging.LoggingUtils;
using Session = SshdSharp.Common.Session.Session;
using SshChannelClosedException = SshdSharp.Common.Channel.Exception.SshChannelClosedException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class ChannelOutputStream : OutputStream, global::Sharpen.Channel, ChannelHolder {
	protected internal class WriteState : Sharpen.Enum {
		[Sharpen.JavaName("BUFFERED")] public static readonly WriteState Buffered = (WriteState)new WriteState().Init("BUFFERED", 0);

		[Sharpen.JavaName("NEED_FLUSH")] public static readonly WriteState NeedFlush = (WriteState)new WriteState().Init("NEED_FLUSH", 1);

		[Sharpen.JavaName("NEED_SPACE")] public static readonly WriteState NeedSpace = (WriteState)new WriteState().Init("NEED_SPACE", 2);

		private static readonly WriteState[] values_ = { Buffered, NeedFlush, NeedSpace };

		public static WriteState[] Values() {
			return (WriteState[])values_.Clone();
		}

		public static WriteState ValueOf(string name) {
			return (WriteState)Sharpen.Enum.ValueOf(typeof(WriteState), name);
		}
	}

	protected internal class OpenState : Sharpen.Enum {
		[Sharpen.JavaName("OPEN")] public static readonly OpenState Open = (OpenState)new OpenState().Init("OPEN", 0);

		[Sharpen.JavaName("CLOSING")] public static readonly OpenState Closing = (OpenState)new OpenState().Init("CLOSING", 1);

		[Sharpen.JavaName("CLOSED")] public static readonly OpenState Closed = (OpenState)new OpenState().Init("CLOSED", 2);

		private static readonly OpenState[] values_ = { Open, Closing, Closed };

		public static OpenState[] Values() {
			return (OpenState[])values_.Clone();
		}

		public static OpenState ValueOf(string name) {
			return (OpenState)Sharpen.Enum.ValueOf(typeof(OpenState), name);
		}
	}

	protected internal readonly AtomicReference<ChannelOutputStream.OpenState> openState = new AtomicReference<ChannelOutputStream.OpenState>(ChannelOutputStream.OpenState.Open);

	protected internal readonly Logger log;

	private readonly AbstractChannel channelInstance;

	private readonly ChannelStreamWriter packetWriter;

	private readonly RemoteWindow remoteWindow;

	private readonly Duration maxWaitTimeout;

	private readonly byte cmd;

	private readonly bool eofOnClose;

	private readonly AtomicBoolean noDelay = new AtomicBoolean();

	private readonly object bufferLock = new object();

	private Buffer buffer;

	private int bufferLength;

	private int lastSize;

	private bool isFlushing;

	public ChannelOutputStream(AbstractChannel channel, RemoteWindow remoteWindow, Logger log, byte cmd, bool eofOnClose) : this(channel, remoteWindow, CoreModuleProperties.WaitForSpaceTimeout.GetRequired(channel), log, cmd, eofOnClose) {
	}

	public ChannelOutputStream(AbstractChannel channel, RemoteWindow remoteWindow, long maxWaitTimeout, Logger log, byte cmd, bool eofOnClose) : this(channel, remoteWindow, Duration.OfMillis(maxWaitTimeout), log, cmd, eofOnClose) {
	}

	public ChannelOutputStream(AbstractChannel channel, RemoteWindow remoteWindow, Duration maxWaitTimeout, Logger log, byte cmd, bool eofOnClose) {
		this.channelInstance = Objects.RequireNonNull<AbstractChannel>(channel, "No channel");
		this.packetWriter = ((ChannelStreamWriterResolverManager)channelInstance).ResolveChannelStreamWriter(channel, cmd);
		this.remoteWindow = Objects.RequireNonNull<RemoteWindow>(remoteWindow, "No remote window");
		Objects.RequireNonNull<Duration>(maxWaitTimeout, "No maxWaitTimeout");
		ValidateUtils.CheckTrue(GenericUtils.IsPositive(maxWaitTimeout), "Non-positive max. wait time: %s", maxWaitTimeout);
		this.maxWaitTimeout = maxWaitTimeout;
		this.log = Objects.RequireNonNull<Logger>(log, "No logger");
		this.cmd = cmd;
		this.eofOnClose = eofOnClose;
		buffer = NewBuffer(0);
	}

	// co-variant return
	public virtual AbstractChannel Channel => channelInstance;

	/// <summary>
	/// Either <see cref="SshConstants.SshMsgChannelData">SSH_MSG_CHANNEL_DATA</see> or
	///         <see cref="SshConstants.SshMsgChannelExtendedData">SSH_MSG_CHANNEL_EXTENDED_DATA</see> indicating the output
	///         stream type
	/// </summary>
	/// <value>
	/// Either <see cref="SshConstants.SshMsgChannelData">SSH_MSG_CHANNEL_DATA</see> or
	///         <see cref="SshConstants.SshMsgChannelExtendedData">SSH_MSG_CHANNEL_EXTENDED_DATA</see> indicating the output
	///         stream type
	/// </value>
	public virtual byte CommandType => cmd;

	public virtual bool IsEofOnClose => eofOnClose;

	public virtual bool IsNoDelay {
		get {
			return noDelay.Get();
		}
		set {
			this.noDelay.Set(value);
		}
	}

	public virtual bool IsOpen() {
		return ChannelOutputStream.OpenState.Open == openState.Get();
	}

	public override void Write(int w) {
		Write(new byte[] { (byte)w }, 0, 1);
	}

	public override void Write(byte[] buf, int s, int l) {
		lock (this) {
			// This is the only use of this instance's monitor; it's used exclusively to synchronize concurrent writes.
			global::SshdSharp.Common.Channel.Channel channel = Channel;
			if (!IsOpen()) {
				throw new SshChannelClosedException(channel.ChannelId, "write(" + this + ") len=" + l + " - channel already closed");
			}
			Session session = channel.Session;
			bool debugEnabled = log.IsDebugEnabled();
			bool traceEnabled = log.IsTraceEnabled();
			bool flushed = false;
			ChannelOutputStream.WriteState state;
			int nanos = maxWaitTimeout.GetNano();
			long millisInSecond = TimeUnit.NANOSECONDS.ToMillis(nanos);
			long millis = TimeUnit.SECONDS.ToMillis(maxWaitTimeout.GetSeconds()) + millisInSecond;
			nanos = unchecked((int)(nanos - (TimeUnit.MILLISECONDS.ToNanos(millisInSecond))));
			while (l > 0) {
				flushed = false;
				state = ChannelOutputStream.WriteState.Buffered;
				lock (bufferLock) {
					while (isFlushing) {
						try {
							Sharpen.Monitors.Wait(bufferLock, millis, nanos);
						}
						catch (System.Threading.ThreadInterruptedException e) {
							InterruptedIOException interrupted = new InterruptedIOException(channel.ChannelId + ": write interrupted waiting for flush()");
							interrupted.InitCause(e);
							Thread.CurrentThread().Interrupt();
							throw interrupted;
						}
					}
					while (l > 0) {
						// The maximum amount we should admit without flushing again
						// is enough to make up one full packet within our allowed
						// window size. We give ourselves a credit equal to the last
						// packet we sent to allow the producer to race ahead and fill
						// out the next packet before we block and wait for space to
						// become available again.
						long minReqLen = JavaMath.Min(remoteWindow.Size + lastSize, remoteWindow.PacketSize);
						long l2 = JavaMath.Min(l, minReqLen - bufferLength);
						if (l2 <= 0) {
							if (bufferLength > 0) {
								state = ChannelOutputStream.WriteState.NeedFlush;
							}
							else {
								state = ChannelOutputStream.WriteState.NeedSpace;
							}
							session.ResetIdleTimeout();
							break;
						}
						ValidateUtils.CheckTrue(l2 <= Integer.MAX_VALUE, "Accumulated bytes length exceeds int boundary: %d", l2);
						buffer.PutRawBytes(buf, s, (int)l2);
						bufferLength = unchecked((int)(bufferLength + (l2)));
						s = unchecked((int)(s + (l2)));
						l = unchecked((int)(l - (l2)));
					}
				}
				switch (state.Ordinal()) {
				case 1 /* NEED_FLUSH */:
					Flush();
					flushed = true;
					session.ResetIdleTimeout();
					break;
				case 2 /* NEED_SPACE */:
					try {
						long available = remoteWindow.WaitForSpace(maxWaitTimeout);
						if (traceEnabled) {
							log.Trace("write({}) len={} - available={}", this, l, available);
						}
					}
					catch (System.IO.IOException e) {
						LoggingUtils.Debug(log, "write({}) failed ({}) to wait for space of len={}: {}", this, e.GetType().GetSimpleName(), l, e.Message, e);
						if ((e is WindowClosedException) && (ChannelOutputStream.OpenState.Open == openState.GetAndSet(ChannelOutputStream.OpenState.Closed))) {
							if (debugEnabled) {
								log.Debug("write({})[len={}] closing due to window closed", this, l);
							}
						}
						throw e;
					}
					catch (System.Threading.ThreadInterruptedException e) {
						throw (System.IO.IOException)(new InterruptedIOException("Interrupted while waiting for remote space on write len=" + l + " to " + this)).InitCause(e);
					}
					session.ResetIdleTimeout();
					break;
				default:
					// BUFFERED implies l == 0; outer loop will terminate
					break;
				}
			}
			if (IsNoDelay && !flushed) {
				Flush();
			}
			else {
				session.ResetIdleTimeout();
			}
		}
	}

	public override void Flush() {
		// Concurrent flushes are OK. We choose the simple way: if a flush is already going on, the second flush is
		// simply a no-op.
		//
		// The framework may flush concurrently when it closes the stream if there is an exception at an inopportune
		// moment, for instance during KEX.
		global::SshdSharp.Common.Channel.Channel channel = Channel;
		if (ChannelOutputStream.OpenState.Closed.Equals(openState.Get())) {
			throw new SshChannelClosedException(channel.ChannelId, "flush(" + this + ") length=" + bufferLength + " - stream is already closed");
		}
		Session session = channel.Session;
		bool traceEnabled = log.IsTraceEnabled();
		Buffer buf;
		int remaining;
		lock (bufferLock) {
			remaining = bufferLength;
			if (isFlushing) {
				return;
			}
			if (remaining == 0) {
				Sharpen.Monitors.NotifyAll(bufferLock);
				return;
			}
			isFlushing = true;
			buf = buffer;
		}
		try {
			while (remaining > 0) {
				session.ResetIdleTimeout();
				long total = remaining;
				long available;
				try {
					available = remoteWindow.WaitForSpace(maxWaitTimeout);
					if (traceEnabled) {
						log.Trace("flush({}) len={}, available={}", this, total, available);
					}
				}
				catch (System.IO.IOException e) {
					LoggingUtils.Debug(log, "flush({}) failed ({}) to wait for space of len={}: {}", this, e.GetType().GetSimpleName(), total, e.Message, e);
					throw e;
				}
				long lenToSend = JavaMath.Min(available, total);
				long length = JavaMath.Min(lenToSend, remoteWindow.PacketSize);
				if (length > Integer.MAX_VALUE) {
					throw new StreamCorruptedException("Accumulated " + SshConstants.GetCommandMessageName((sbyte)cmd) + " command bytes size (" + length + ") exceeds int boundaries");
				}
				int pos = buf.Wpos();
				buf.Wpos((cmd == SshConstants.SshMsgChannelExtendedData) ? 14 : 10);
				buf.PutUInt(length);
				buf.Wpos(buf.Wpos() + (int)length);
				Buffer freshBuffer;
				if (total == length) {
					freshBuffer = NewBuffer((int)length);
					remaining = 0;
				}
				else {
					long leftover = total - length;
					freshBuffer = NewBuffer((int)JavaMath.Max(leftover, length));
					freshBuffer.PutRawBytes(buf.Array(), pos - (int)leftover, (int)leftover);
					remaining = (int)leftover;
				}
				lock (bufferLock) {
					buffer = freshBuffer;
					bufferLength = remaining;
					lastSize = (int)length;
				}
				session.ResetIdleTimeout();
				remoteWindow.WaitAndConsume(length, maxWaitTimeout);
				if (traceEnabled) {
					log.Trace("flush({}) send {} len={}", channel, SshConstants.GetCommandMessageName((sbyte)cmd), length);
				}
				packetWriter.WriteData(buf);
				buf = freshBuffer;
			}
		}
		catch (WindowClosedException e) {
			if (ChannelOutputStream.OpenState.Open == openState.GetAndSet(ChannelOutputStream.OpenState.Closed)) {
				if (log.IsDebugEnabled()) {
					log.Debug("flush({}) closing due to window closed", this);
				}
			}
			throw e;
		}
		catch (System.Threading.ThreadInterruptedException e) {
			throw (System.IO.IOException)(new InterruptedIOException("Interrupted while waiting for remote space flush len=" + bufferLength + " to " + this)).InitCause(e);
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			throw new SshException(e);
		}
		finally {
			lock (bufferLock) {
				isFlushing = false;
				Sharpen.Monitors.NotifyAll(bufferLock);
			}
		}
	}

	public override void Close() {
		if (!openState.CompareAndSet(ChannelOutputStream.OpenState.Open, ChannelOutputStream.OpenState.Closing)) {
			return;
		}
		if (log.IsTraceEnabled()) {
			log.Trace("close({}) closing", this);
		}
		try {
			Flush();
			if (IsEofOnClose) {
				AbstractChannel channel = Channel;
				channel.SendEof();
			}
		}
		finally {
			try {
				if (!(packetWriter is global::SshdSharp.Common.Channel.Channel)) {
					packetWriter.Close();
				}
			}
			finally {
				openState.Set(ChannelOutputStream.OpenState.Closed);
			}
		}
	}

	protected internal virtual Buffer NewBuffer(int size) {
		global::SshdSharp.Common.Channel.Channel channel = Channel;
		Session session = channel.Session;
		Buffer buf = session.CreateBuffer(cmd, size <= 0 ? 12 : 12 + size);
		buf.PutUInt(channel.Recipient);
		if (cmd == SshConstants.SshMsgChannelExtendedData) {
			buf.PutUInt(SshConstants.SshExtendedDataStderr);
		}
		buf.PutUInt(0L);
		return buf;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Channel + "] " + SshConstants.GetCommandMessageName(cmd & 0xFF);
	}

	global::SshdSharp.Common.Channel.Channel ChannelHolder.Channel => Channel;
}
