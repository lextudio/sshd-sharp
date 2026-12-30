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
namespace SshdSharp.Client.Channel;

using Sharpen;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using ChannelPipedInputStream = SshdSharp.Common.Channel.ChannelPipedInputStream;
using ChannelPipedOutputStream = SshdSharp.Common.Channel.ChannelPipedOutputStream;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using IoInputStream = SshdSharp.Common.Io.IoInputStream;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using RemoteWindow = SshdSharp.Common.Channel.RemoteWindow;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Channel that sets up asynchronous streams, and that pumps an input stream if set via {@link #setIn(InputStream)}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AsyncCapableClientChannel : AbstractClientChannel {
	protected internal readonly bool withErrorStream;

	protected internal CloseableExecutorService pumperService;

	protected internal Future<object> pumper;

	protected internal AsyncCapableClientChannel(string type, bool withErrorStream) : base(type) {
		this.withErrorStream = withErrorStream;
	}

	private T Unsupported<T>(Supplier<T> err) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(GetChannelType() + " has no error stream");
		}
		return err.Get();
	}

	public override OutputStream GetErr() {
		return Unsupported<OutputStream>(new SupplierLambda<OutputStream>(() => base.GetErr()));
	}

	public override IoInputStream GetAsyncErr() {
		return Unsupported<IoInputStream>(new SupplierLambda<IoInputStream>(() => base.GetAsyncErr()));
	}

	public override InputStream GetInvertedErr() {
		return Unsupported<InputStream>(new SupplierLambda<InputStream>(() => base.GetInvertedErr()));
	}

	public override void SetErr(OutputStream err) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(GetChannelType() + " does not support an error stream");
		}
		base.SetErr(err);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(GetChannelType() + " does not support extended data");
		}
		base.DoWriteExtendedData(data, off, len);
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(AsyncCapableClientChannel outer_, Channel base0_, byte base1_) : base(base0_, base1_) {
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

		internal readonly AsyncCapableClientChannel outer_;
	}

	protected internal override void DoOpen() {
		if (StreamingChannel.Streaming.Async.Equals(streaming)) {
			asyncIn = new ChannelAsyncOutputStream_1(this, this, SshConstants.SSH_MSG_CHANNEL_DATA);
			asyncOut = new ChannelAsyncInputStream(this);
			if (withErrorStream) {
				if (redirectErrorStream) {
					asyncErr = asyncOut;
				}
				else {
					asyncErr = new ChannelAsyncInputStream(this);
				}
			}
		}
		else {
			invertedIn = new ChannelOutputStream(this, GetRemoteWindow(), log, SshConstants.SSH_MSG_CHANNEL_DATA, true);
			LocalWindow wLocal = GetLocalWindow();
			if (@out == null) {
				ChannelPipedInputStream pis = new ChannelPipedInputStream(this, wLocal);
				ChannelPipedOutputStream pos = new ChannelPipedOutputStream(pis);
				@out = pos;
				invertedOut = pis;
			}
			if (err == null && withErrorStream) {
				if (redirectErrorStream) {
					err = @out;
					invertedErr = invertedOut;
				}
				else {
					ChannelPipedInputStream pis = new ChannelPipedInputStream(this, wLocal);
					ChannelPipedOutputStream pos = new ChannelPipedOutputStream(pis);
					err = pos;
					invertedErr = pis;
				}
			}
			if (@in != null) {
				// allocate a temporary executor service if none provided
				CloseableExecutorService service = GetExecutorService();
				if (service == null) {
					pumperService = ThreadUtils.NewSingleThreadExecutor("ClientInputStreamPump[" + JavaMath.Abs(JavaSystem.NanoTime() & 0xFFFF) + "]");
				}
				else {
					pumperService = ThreadUtils.NoClose(service);
				}
				// Interrupt does not really work and the thread will only exit when
				// the call to read() will return. So ensure this thread is a daemon
				// to avoid blocking the whole app
				pumper = pumperService.Submit(new RunnableLambda(() => this.PumpInputStream()));
			}
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Close(base.GetInnerCloseable()).Run(ToString(), new RunnableLambda(() => this.CloseImmediately0())).Build();
	}

	protected internal virtual void CloseImmediately0() {
		if ((pumper != null) && (pumperService != null) && (!pumperService.IsShutdown())) {
			try {
				if (!pumper.IsDone()) {
					pumper.Cancel(true);
				}
				pumperService.ShutdownNow();
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				// we log it as WARN since it is relatively harmless
				Warn("doCloseImmediately({}) failed {} to shutdown stream pumper: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			}
			finally {
				pumper = null;
				pumperService = null;
			}
		}
	}

	protected internal virtual void PumpInputStream() {
		bool debugEnabled = log.IsDebugEnabled();
		try {
			Session session = GetSession();
			RemoteWindow wRemote = GetRemoteWindow();
			long packetSize = wRemote.GetPacketSize();
			ValidateUtils.CheckTrue((packetSize > 0) && (packetSize < Integer.MAX_VALUE), "Invalid remote packet size int boundary: %d", packetSize);
			byte[] buffer = new byte[(int)packetSize];
			int maxChunkSize = CoreModuleProperties.INPUT_STREAM_PUMP_CHUNK_SIZE.GetRequired(session).Value;
			maxChunkSize = JavaMath.Max(maxChunkSize, CoreModuleProperties.INPUT_STREAM_PUMP_CHUNK_SIZE.GetRequiredDefault().Value);
			while (!closeFuture.IsClosed()) {
				int len = SecuredRead(@in, maxChunkSize, buffer, 0, buffer.Length);
				if (len < 0) {
					if (debugEnabled) {
						log.Debug("pumpInputStream({}) EOF signalled", this);
					}
					SendEof();
					return;
				}
				session.ResetIdleTimeout();
				if (len > 0) {
					invertedIn.Write(buffer, 0, len);
					invertedIn.Flush();
				}
			}
			if (debugEnabled) {
				log.Debug("pumpInputStream({}) close future closed", this);
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			if (!IsClosing()) {
				Error("pumpInputStream({}) Caught {} : {}", this, e.GetType().GetSimpleName(), e.Message, e);
				Close(false);
			}
		}
	}

	protected internal virtual int SecuredRead(InputStream @in, int maxChunkSize, byte[] buf, int off, int len) {
		for (int n = 0; ; ) {
			int nread = @in.Read(buf, off + n, JavaMath.Min(maxChunkSize, len - n));
			if (nread <= 0) {
				return (n == 0) ? nread : n;
			}
			n += nread;
			if (n >= len) {
				return n;
			}
			// if not closed but no bytes available, return
			int availLen = @in.Available();
			if (availLen <= 0) {
				return n;
			}
		}
	}
}
