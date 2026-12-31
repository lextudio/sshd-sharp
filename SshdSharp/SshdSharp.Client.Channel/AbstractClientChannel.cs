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
using AbstractChannel = SshdSharp.Common.Channel.AbstractChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ExitSignalChannelRequestHandler = SshdSharp.Client.Channel.Exit.ExitSignalChannelRequestHandler;
using ExitStatusChannelRequestHandler = SshdSharp.Client.Channel.Exit.ExitStatusChannelRequestHandler;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoInputStream = SshdSharp.Common.Io.IIoInputStream;
using IIoOutputStream = SshdSharp.Common.Io.IIoOutputStream;
using IIoReadFuture = SshdSharp.Common.Io.IIoReadFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using ISession = SshdSharp.Common.Session.ISession;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>TODO Add javadoc</summary>
public abstract class AbstractClientChannel : AbstractChannel, IClientChannel {
	internal sealed class InputStream_1 : InputStream {
		internal InputStream_1() {
		}

		public override int Read() {
			return -1;
		}
	}

	[Sharpen.JavaName("NULL_INPUT_STREAM")] private static readonly InputStream NullInputStream = new InputStream_1();

	protected internal readonly AtomicBoolean opened = new AtomicBoolean();

	protected internal IStreamingChannel.Streaming streaming;

	protected internal ChannelAsyncOutputStream asyncIn;

	protected internal ChannelAsyncInputStream asyncOut;

	protected internal ChannelAsyncInputStream asyncErr;

	protected internal InputStream @in;

	protected internal OutputStream invertedIn;

	protected internal OutputStream @out;

	protected internal InputStream invertedOut;

	protected internal OutputStream err;

	protected internal InputStream invertedErr;

	protected internal bool redirectErrorStream;

	protected internal readonly AtomicReference<int?> exitStatusHolder = new AtomicReference<int?>(null);

	protected internal readonly AtomicReference<string> exitSignalHolder = new AtomicReference<string>(null);

	protected internal int openFailureReason;

	protected internal string openFailureMsg;

	protected internal string openFailureLang;

	protected internal IOpenFuture openFuture;

	private readonly string channelType;

	protected internal AbstractClientChannel(string type) : this(type, Collections.EmptyList<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>>()) {
	}

	protected internal AbstractClientChannel(string type, Collection<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>> handlers) : base(true, handlers) {
		this.channelType = ValidateUtils.CheckNotNullAndNotEmpty(type, "No channel type specified");
		this.streaming = IStreamingChannel.Streaming.Sync;
		AddChannelSignalRequestHandlers(new global::SshdSharp.Common.Util.EventNotifierLambda<string>((@event) => {
			if (log.IsDebugEnabled()) {
				log.Debug("notifyEvent({}): {}", this, @event);
			}
			NotifyStateChanged(@event);
		}));
	}

	protected internal virtual void AddChannelSignalRequestHandlers(global::SshdSharp.Common.Util.IEventNotifier<string> notifier) {
		AddRequestHandler(new ExitStatusChannelRequestHandler(exitStatusHolder, notifier));
		AddRequestHandler(new ExitSignalChannelRequestHandler(exitSignalHolder, notifier));
	}

	public virtual string ChannelType => channelType;

	public virtual IStreamingChannel.Streaming GetStreaming() {
		return streaming;
	}

	public virtual void SetStreaming(IStreamingChannel.Streaming streaming) {
		this.streaming = streaming;
	}

	public virtual IIoOutputStream AsyncIn => asyncIn;

	public virtual IIoInputStream AsyncOut => asyncOut;

	public virtual IIoInputStream AsyncErr {
		get {
			if (asyncErr == asyncOut) {
				return AbstractClientChannel.NullIoInputStream.Instance;
			}
			return asyncErr;
		}
	}

	public virtual OutputStream InvertedIn => invertedIn;

	public virtual InputStream In => @in;

	public virtual void SetIn(InputStream @in) {
		this.@in = @in;
	}

	public virtual InputStream InvertedOut => invertedOut;

	public virtual OutputStream Out => @out;

	public virtual void SetOut(OutputStream @out) {
		this.@out = @out;
	}

	public virtual InputStream InvertedErr {
		get {
			if (invertedErr == invertedOut) {
				return NullInputStream;
			}
			return invertedErr;
		}
	}

	public virtual OutputStream Err => err;

	public virtual void SetErr(OutputStream err) {
		this.err = err;
	}

	public virtual bool IsRedirectErrorStream => redirectErrorStream;

	public virtual void SetRedirectErrorStream(bool redirectErrorStream) {
		this.redirectErrorStream = redirectErrorStream;
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().When<IOpenFuture>(openFuture).Run(ToString(), new RunnableLambda(() => {
			// If the channel has not been opened yet,
			// skip the SSH_MSG_CHANNEL_CLOSE exchange
			if (openFuture == null) {
				gracefulFuture.SetClosed();
			}
			IoUtils.CloseQuietly(@in, @out, err);
			IoUtils.CloseQuietly(invertedIn);
			// Don't close invertedOut and invertedErr; it's the application's business to do so!
		})).Parallel(asyncIn, asyncOut, asyncErr).Close(base.GetInnerCloseable()).Build();
	}

	public virtual Set<ClientChannelEvent> WaitFor(Collection<ClientChannelEvent> mask, long timeout) {
		Objects.RequireNonNull<Collection<ClientChannelEvent>>(mask, "No mask specified");
		bool debugEnabled = log.IsDebugEnabled();
		bool traceEnabled = log.IsTraceEnabled();
		long startTime = JavaSystem.CurrentTimeMillis();
		/*
		 * NOTE !!! we must use the futureLock since some of the events that we wait on are related to open/close
		 * future(s)
		 */
		lock (futureLock) {
			long remWait = timeout;
			for (Set<ClientChannelEvent> cond = EnumSet.NoneOf<ClientChannelEvent>(typeof(ClientChannelEvent)); ; cond.Clear()) {
				UpdateCurrentChannelState<Set<ClientChannelEvent>>(cond);
				if (debugEnabled) {
					if (cond.Contains(ClientChannelEvent.ExitStatus)) {
						log.Debug("waitFor({}) mask={} - exit status={}", this, mask, exitStatusHolder);
					}
					if (cond.Contains(ClientChannelEvent.ExitSignal)) {
						log.Debug("waitFor({}) mask={} - exit signal={}", this, mask, exitSignalHolder);
					}
				}
				bool nothingInCommon = Collections.Disjoint(mask, cond);
				if (!nothingInCommon) {
					if (traceEnabled) {
						log.Trace("waitFor({}) call returning mask={}, cond={}", this, mask, cond);
					}
					return cond;
				}
				if (timeout > 0L) {
					long now = JavaSystem.CurrentTimeMillis();
					long usedTime = now - startTime;
					remWait = timeout - usedTime;
					if ((usedTime >= timeout) || (remWait <= 0L)) {
						if (traceEnabled) {
							log.Trace("waitFor({}) call timeout {}/{} for mask={}: {}", this, usedTime, timeout, mask, cond);
						}
						cond.Add(ClientChannelEvent.Timeout);
						return cond;
					}
				}
				if (traceEnabled) {
					log.Trace("waitFor({}) waiting {} millis for lock - mask={}, cond={}", this, remWait, mask, cond);
				}
				long nanoStart = JavaSystem.NanoTime();
				try {
					if (timeout > 0L) {
						Sharpen.Monitors.Wait(futureLock, remWait);
					}
					else {
						Sharpen.Monitors.Wait(futureLock);
					}
					long nanoEnd = JavaSystem.NanoTime();
					long nanoDuration = nanoEnd - nanoStart;
					if (traceEnabled) {
						log.Trace("waitFor({}) lock notified on channel after {} nanos", this, nanoDuration);
					}
				}
				catch (System.Threading.ThreadInterruptedException e) {
					long nanoEnd = JavaSystem.NanoTime();
					long nanoDuration = nanoEnd - nanoStart;
					if (traceEnabled) {
						log.Trace("waitFor({}) mask={} - ignoring interrupted exception after {} nanos", this, mask, nanoDuration);
					}
				}
			}
		}
	}

	public virtual Set<ClientChannelEvent> ChannelState {
		get {
			Set<ClientChannelEvent> cond = EnumSet.NoneOf<ClientChannelEvent>(typeof(ClientChannelEvent));
			lock (futureLock) {
				return UpdateCurrentChannelState<Set<ClientChannelEvent>>(cond);
			}
		}
	}

	// NOTE: assumed to be called under lock
	protected internal virtual C UpdateCurrentChannelState<C>(C state) where C : Collection<ClientChannelEvent> {
		if ((openFuture != null) && openFuture.IsOpened) {
			state.Add(ClientChannelEvent.Opened);
		}
		if (closeFuture.IsClosed || unregisterSignaled.Get() || IsClosed) {
			state.Add(ClientChannelEvent.Closed);
		}
		if (IsEofSignalled) {
			state.Add(ClientChannelEvent.Eof);
		}
		if (exitStatusHolder.Get() != null) {
			state.Add(ClientChannelEvent.ExitStatus);
		}
		if (exitSignalHolder.Get() != null) {
			state.Add(ClientChannelEvent.ExitSignal);
		}
		return state;
	}

	public virtual IOpenFuture Open() {
		lock (this) {
			if (IsClosing) {
				throw new SshException("Session has been closed: " + state);
			}
			openFuture = new DefaultOpenFuture(this.ToString(), futureLock);
			string type = ChannelType;
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) Send SSH_MSG_CHANNEL_OPEN - type={}", this, type);
			}
			ISession session = Session;
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
			Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelOpen, type.Length + Integer.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(ChannelId);
			buffer.PutUInt(wLocal.Size);
			buffer.PutUInt(wLocal.PacketSize);
			WritePacket(buffer);
			return openFuture;
		}
	}

	public override IOpenFuture Open(long recipient, long rwSize, long packetSize, Buffer buffer) {
		throw new System.NotSupportedException("open(" + recipient + "," + rwSize + "," + packetSize + ") N/A");
	}

	public override void HandleOpenSuccess(long recipient, long rwSize, long packetSize, Buffer buffer) {
		SetRecipient(recipient);
		ISession session = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		global::SshdSharp.Common.Channel.RemoteWindow wRemote = RemoteWindow;
		wRemote.Init(rwSize, packetSize, manager);
		string changeEvent = "SSH_MSG_CHANNEL_OPEN_CONFIRMATION";
		try {
			DoOpen();
			SignalChannelOpenSuccess();
			this.opened.Set(true);
			IOpenFuture opened = this.openFuture;
			opened.SetOpened();
			if (opened.IsCanceled) {
				Close(false).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((f) => {
					opened.Cancellation.SetCanceled();
				}));
			}
		}
		catch (System.Exception t) {
			System.Exception e = ExceptionUtils.PeelException(t);
			changeEvent = e.GetType().GetName();
			SignalChannelOpenFailure(e);
			this.openFuture.SetException(e);
			this.closeFuture.SetClosed();
			this.DoCloseImmediately();
		}
		finally {
			NotifyStateChanged(changeEvent);
		}
	}

	protected internal abstract void DoOpen();

	public override void HandleOpenFailure(Buffer buffer) {
		int reason = buffer.GetInt();
		string msg = buffer.GetString();
		string lang = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleOpenFailure({}) reason={}, lang={}, msg={}", this, SshConstants.GetOpenErrorCodeName(reason), lang, msg);
		}
		this.openFailureReason = reason;
		this.openFailureMsg = msg;
		this.openFailureLang = lang;
		this.openFuture.SetException(new SshChannelOpenException(ChannelId, reason, msg));
		this.closeFuture.SetClosed();
		this.DoCloseImmediately();
		NotifyStateChanged("SSH_MSG_CHANNEL_OPEN_FAILURE");
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			if (log.IsDebugEnabled()) {
				log.Debug("doWriteData({}) ignored (len={}) channel state={}", this, len, state);
			}
			return;
		}
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
		if (asyncOut != null) {
			asyncOut.Write(new ByteArrayBuffer(data, off, (int)len));
		}
		else if (@out != null) {
			try {
				@out.Write(data, off, (int)len);
				@out.Flush();
			}
			finally {
				if (invertedOut == null) {
					global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
					wLocal.Release(len);
				}
			}
		}
		else {
			throw new System.InvalidOperationException("No output stream for channel");
		}
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			return;
		}
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Extended data length exceeds int boundaries: %d", len);
		if (asyncErr != null) {
			asyncErr.Write(new ByteArrayBuffer(data, off, (int)len));
		}
		else if (err != null) {
			try {
				err.Write(data, off, (int)len);
				err.Flush();
			}
			finally {
				if (invertedErr == null) {
					global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
					wLocal.Release(len);
				}
			}
		}
		else {
			throw new System.InvalidOperationException("No error stream for channel");
		}
	}

	public override void HandleWindowAdjust(Buffer buffer) {
		base.HandleWindowAdjust(buffer);
		if (asyncIn != null) {
			asyncIn.OnWindowExpanded();
		}
	}

	protected internal override bool MayWrite() {
		if (asyncIn == null || !IStreamingChannel.Streaming.Async.Equals(streaming)) {
			return base.MayWrite();
		}
		// We need to allow writing while closing in order to be able to flush the ChannelAsyncOutputStream.
		return !IsClosed;
	}

	public virtual int? ExitStatus => exitStatusHolder.Get();

	public virtual string ExitSignal => exitSignalHolder.Get();

	internal class NullIoInputStream : Sharpen.Enum, IIoInputStream {
		[Sharpen.JavaName("INSTANCE")] public static readonly NullIoInputStream Instance = (NullIoInputStream)new NullIoInputStream().Init("INSTANCE", 0);

		private static readonly NullIoInputStream[] values_ = { Instance };

		public static NullIoInputStream[] Values() {
			return (NullIoInputStream[])values_.Clone();
		}

		public static NullIoInputStream ValueOf(string name) {
			return (NullIoInputStream)Sharpen.Enum.ValueOf(typeof(NullIoInputStream), name);
		}

		internal readonly ICloseFuture closing = new DefaultCloseFuture("", null);

		internal NullIoInputStream() {
			closing.SetClosed();
		}

		public virtual ICloseFuture Close(bool immediately) {
			return closing;
		}

		public virtual void AddCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			closing.AddListener(listener);
		}

		public virtual void RemoveCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			closing.RemoveListener(listener);
		}

		public virtual bool IsClosed => true;

		public virtual bool IsClosing => true;

		public virtual IIoReadFuture Read(Buffer buffer) {
			ChannelAsyncInputStream.IoReadFutureImpl future = new ChannelAsyncInputStream.IoReadFutureImpl("", buffer);
			future.Value = new System.IO.EndOfStreamException("Closed");
			return future;
		}
	}
}
