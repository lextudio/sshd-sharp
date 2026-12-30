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
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelAsyncInputStream = SshdSharp.Common.Channel.ChannelAsyncInputStream;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using DefaultOpenFuture = SshdSharp.Client.Future.DefaultOpenFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ExitSignalChannelRequestHandler = SshdSharp.Client.Channel.Exit.ExitSignalChannelRequestHandler;
using ExitStatusChannelRequestHandler = SshdSharp.Client.Channel.Exit.ExitStatusChannelRequestHandler;
using FactoryManager = SshdSharp.Common.FactoryManager;
using IoInputStream = SshdSharp.Common.Io.IoInputStream;
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;
using IoReadFuture = SshdSharp.Common.Io.IoReadFuture;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using RemoteWindow = SshdSharp.Common.Channel.RemoteWindow;
using Session = SshdSharp.Common.Session.Session;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractClientChannel : AbstractChannel, ClientChannel {
	internal sealed class InputStream_1 : InputStream {
		internal InputStream_1() {
		}

		public override int Read() {
			return -1;
		}
	}

	private static readonly InputStream NULL_INPUT_STREAM = new InputStream_1();

	protected internal readonly AtomicBoolean opened = new AtomicBoolean();

	protected internal StreamingChannel.Streaming streaming;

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

	protected internal OpenFuture openFuture;

	private readonly string channelType;

	protected internal AbstractClientChannel(string type) : this(type, Collections.EmptyList<global::SshdSharp.Common.Channel.RequestHandler<Channel>>()) {
	}

	protected internal AbstractClientChannel(string type, Collection<global::SshdSharp.Common.Channel.RequestHandler<Channel>> handlers) : base(true, handlers) {
		this.channelType = ValidateUtils.CheckNotNullAndNotEmpty(type, "No channel type specified");
		this.streaming = StreamingChannel.Streaming.Sync;
		AddChannelSignalRequestHandlers(new global::SshdSharp.Common.Util.EventNotifierLambda<string>((@event) => {
			if (log.IsDebugEnabled()) {
				log.Debug("notifyEvent({}): {}", this, @event);
			}
			NotifyStateChanged(@event);
		}));
	}

	protected internal virtual void AddChannelSignalRequestHandlers(global::SshdSharp.Common.Util.EventNotifier<string> notifier) {
		AddRequestHandler(new ExitStatusChannelRequestHandler(exitStatusHolder, notifier));
		AddRequestHandler(new ExitSignalChannelRequestHandler(exitSignalHolder, notifier));
	}

	public virtual string GetChannelType() {
		return channelType;
	}

	public virtual StreamingChannel.Streaming GetStreaming() {
		return streaming;
	}

	public virtual void SetStreaming(StreamingChannel.Streaming streaming) {
		this.streaming = streaming;
	}

	public virtual IoOutputStream GetAsyncIn() {
		return asyncIn;
	}

	public virtual IoInputStream GetAsyncOut() {
		return asyncOut;
	}

	public virtual IoInputStream GetAsyncErr() {
		if (asyncErr == asyncOut) {
			return AbstractClientChannel.NullIoInputStream.INSTANCE;
		}
		return asyncErr;
	}

	public virtual OutputStream GetInvertedIn() {
		return invertedIn;
	}

	public virtual InputStream GetIn() {
		return @in;
	}

	public virtual void SetIn(InputStream @in) {
		this.@in = @in;
	}

	public virtual InputStream GetInvertedOut() {
		return invertedOut;
	}

	public virtual OutputStream GetOut() {
		return @out;
	}

	public virtual void SetOut(OutputStream @out) {
		this.@out = @out;
	}

	public virtual InputStream GetInvertedErr() {
		if (invertedErr == invertedOut) {
			return NULL_INPUT_STREAM;
		}
		return invertedErr;
	}

	public virtual OutputStream GetErr() {
		return err;
	}

	public virtual void SetErr(OutputStream err) {
		this.err = err;
	}

	public virtual bool IsRedirectErrorStream() {
		return redirectErrorStream;
	}

	public virtual void SetRedirectErrorStream(bool redirectErrorStream) {
		this.redirectErrorStream = redirectErrorStream;
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().When<OpenFuture>(openFuture).Run(ToString(), new RunnableLambda(() => {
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
					if (cond.Contains(ClientChannelEvent.EXIT_STATUS)) {
						log.Debug("waitFor({}) mask={} - exit status={}", this, mask, exitStatusHolder);
					}
					if (cond.Contains(ClientChannelEvent.EXIT_SIGNAL)) {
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
						cond.Add(ClientChannelEvent.TIMEOUT);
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

	public virtual Set<ClientChannelEvent> GetChannelState() {
		Set<ClientChannelEvent> cond = EnumSet.NoneOf<ClientChannelEvent>(typeof(ClientChannelEvent));
		lock (futureLock) {
			return UpdateCurrentChannelState<Set<ClientChannelEvent>>(cond);
		}
	}

	// NOTE: assumed to be called under lock
	protected internal virtual C UpdateCurrentChannelState<C>(C state) where C : Collection<ClientChannelEvent> {
		if ((openFuture != null) && openFuture.IsOpened()) {
			state.Add(ClientChannelEvent.OPENED);
		}
		if (closeFuture.IsClosed() || unregisterSignaled.Get() || IsClosed()) {
			state.Add(ClientChannelEvent.CLOSED);
		}
		if (IsEofSignalled()) {
			state.Add(ClientChannelEvent.EOF);
		}
		if (exitStatusHolder.Get() != null) {
			state.Add(ClientChannelEvent.EXIT_STATUS);
		}
		if (exitSignalHolder.Get() != null) {
			state.Add(ClientChannelEvent.EXIT_SIGNAL);
		}
		return state;
	}

	public virtual OpenFuture Open() {
		lock (this) {
			if (IsClosing()) {
				throw new SshException("Session has been closed: " + state);
			}
			openFuture = new DefaultOpenFuture(this.ToString(), futureLock);
			string type = GetChannelType();
			if (log.IsDebugEnabled()) {
				log.Debug("open({}) Send SSH_MSG_CHANNEL_OPEN - type={}", this, type);
			}
			Session session = GetSession();
			LocalWindow wLocal = GetLocalWindow();
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN, type.Length + Integer.SIZE);
			buffer.PutString(type);
			buffer.PutUInt(GetChannelId());
			buffer.PutUInt(wLocal.GetSize());
			buffer.PutUInt(wLocal.GetPacketSize());
			WritePacket(buffer);
			return openFuture;
		}
	}

	public override OpenFuture Open(long recipient, long rwSize, long packetSize, Buffer buffer) {
		throw new System.NotSupportedException("open(" + recipient + "," + rwSize + "," + packetSize + ") N/A");
	}

	public override void HandleOpenSuccess(long recipient, long rwSize, long packetSize, Buffer buffer) {
		SetRecipient(recipient);
		Session session = GetSession();
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
		RemoteWindow wRemote = GetRemoteWindow();
		wRemote.Init(rwSize, packetSize, manager);
		string changeEvent = "SSH_MSG_CHANNEL_OPEN_CONFIRMATION";
		try {
			DoOpen();
			SignalChannelOpenSuccess();
			this.opened.Set(true);
			OpenFuture opened = this.openFuture;
			opened.SetOpened();
			if (opened.IsCanceled()) {
				Close(false).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((f) => {
					opened.GetCancellation().SetCanceled();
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
		this.openFuture.SetException(new SshChannelOpenException(GetChannelId(), reason, msg));
		this.closeFuture.SetClosed();
		this.DoCloseImmediately();
		NotifyStateChanged("SSH_MSG_CHANNEL_OPEN_FAILURE");
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		// If we're already closing, ignore incoming data
		if (IsClosing()) {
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
					LocalWindow wLocal = GetLocalWindow();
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
		if (IsClosing()) {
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
					LocalWindow wLocal = GetLocalWindow();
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
		if (asyncIn == null || !StreamingChannel.Streaming.Async.Equals(streaming)) {
			return base.MayWrite();
		}
		// We need to allow writing while closing in order to be able to flush the ChannelAsyncOutputStream.
		return !IsClosed();
	}

	public virtual int? GetExitStatus() {
		return exitStatusHolder.Get();
	}

	public virtual string GetExitSignal() {
		return exitSignalHolder.Get();
	}

	internal class NullIoInputStream : Sharpen.Enum, IoInputStream {
		public static readonly NullIoInputStream INSTANCE = (NullIoInputStream)new NullIoInputStream().Init("INSTANCE", 0);

		private static readonly NullIoInputStream[] values_ = { INSTANCE };

		public static NullIoInputStream[] Values() {
			return (NullIoInputStream[])values_.Clone();
		}

		public static NullIoInputStream ValueOf(string name) {
			return (NullIoInputStream)Sharpen.Enum.ValueOf(typeof(NullIoInputStream), name);
		}

		internal readonly CloseFuture closing = new DefaultCloseFuture("", null);

		internal NullIoInputStream() {
			closing.SetClosed();
		}

		public virtual CloseFuture Close(bool immediately) {
			return closing;
		}

		public virtual void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
			closing.AddListener(listener);
		}

		public virtual void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
			closing.RemoveListener(listener);
		}

		public virtual bool IsClosed() {
			return true;
		}

		public virtual bool IsClosing() {
			return true;
		}

		public virtual IoReadFuture Read(Buffer buffer) {
			ChannelAsyncInputStream.IoReadFutureImpl future = new ChannelAsyncInputStream.IoReadFutureImpl("", buffer);
			future.SetValue(new System.IO.EndOfStreamException("Closed"));
			return future;
		}
	}
}
