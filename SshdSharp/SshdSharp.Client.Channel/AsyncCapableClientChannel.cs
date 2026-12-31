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
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using ChannelPipedInputStream = SshdSharp.Common.Channel.ChannelPipedInputStream;
using ChannelPipedOutputStream = SshdSharp.Common.Channel.ChannelPipedOutputStream;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IIoInputStream = SshdSharp.Common.Io.IIoInputStream;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using ISession = SshdSharp.Common.Session.ISession;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using SshConstants = SshdSharp.Common.SshConstants;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Channel that sets up asynchronous streams, and that pumps an input stream if set via <see cref="AbstractClientChannel.SetIn"/>.
/// </summary>
public abstract class AsyncCapableClientChannel : AbstractClientChannel {
	protected internal readonly bool withErrorStream;

	protected internal ICloseableExecutorService pumperService;

	protected internal Future<object> pumper;

	protected internal AsyncCapableClientChannel(string type, bool withErrorStream) : base(type) {
		this.withErrorStream = withErrorStream;
	}

	private T Unsupported<T>(Supplier<T> err) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(ChannelType + " has no error stream");
		}
		return err.Get();
	}

	public override OutputStream Err => Unsupported<OutputStream>(new SupplierLambda<OutputStream>(() => base.Err));

	public override IIoInputStream AsyncErr => Unsupported<IIoInputStream>(new SupplierLambda<IIoInputStream>(() => base.AsyncErr));

	public override InputStream InvertedErr => Unsupported<InputStream>(new SupplierLambda<InputStream>(() => base.InvertedErr));

	public override void SetErr(OutputStream err) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(ChannelType + " does not support an error stream");
		}
		base.SetErr(err);
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		if (!withErrorStream) {
			throw new System.NotSupportedException(ChannelType + " does not support extended data");
		}
		base.DoWriteExtendedData(data, off, len);
	}

	internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
		internal ChannelAsyncOutputStream_1(AsyncCapableClientChannel outer_, IChannel base0_, byte base1_) : base(base0_, base1_) {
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

		internal readonly AsyncCapableClientChannel outer_;
	}

	protected internal override void DoOpen() {
		if (IStreamingChannel.Streaming.Async.Equals(streaming)) {
			asyncIn = new ChannelAsyncOutputStream_1(this, this, SshConstants.SshMsgChannelData);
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
			invertedIn = new ChannelOutputStream(this, RemoteWindow, log, SshConstants.SshMsgChannelData, true);
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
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
				ICloseableExecutorService service = ExecutorService;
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

	protected internal override ICloseable GetInnerCloseable() {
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
			ISession session = Session;
			global::SshdSharp.Common.Channel.RemoteWindow wRemote = RemoteWindow;
			long packetSize = wRemote.PacketSize;
			ValidateUtils.CheckTrue((packetSize > 0) && (packetSize < Integer.MAX_VALUE), "Invalid remote packet size int boundary: %d", packetSize);
			byte[] buffer = new byte[(int)packetSize];
			int maxChunkSize = CoreModuleProperties.InputStreamPumpChunkSize.GetRequired(session).Value;
			maxChunkSize = JavaMath.Max(maxChunkSize, CoreModuleProperties.InputStreamPumpChunkSize.RequiredDefault.Value);
			while (!closeFuture.IsClosed) {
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
			if (!IsClosing) {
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
