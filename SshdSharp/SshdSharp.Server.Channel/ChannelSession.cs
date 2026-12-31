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
namespace SshdSharp.Server.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using ExitCallbackLambda = SshdSharp.Server.ExitCallbackLambda;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAgentForwardSupport = SshdSharp.Agent.Common.IAgentForwardSupport;
using IAgentForwardingFilter = SshdSharp.Server.Forward.IAgentForwardingFilter;
using IAsyncCommandInputStreamAware = SshdSharp.Server.Command.IAsyncCommandInputStreamAware;
using IAsyncCommandStreamsAware = SshdSharp.Server.Command.IAsyncCommandStreamsAware;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelRequestHandler = SshdSharp.Common.Channel.IChannelRequestHandler;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICommand = SshdSharp.Server.Command.ICommand;
using ICommandDirectInputStreamAware = SshdSharp.Server.Command.ICommandDirectInputStreamAware;
using ICommandFactory = SshdSharp.Server.Command.ICommandFactory;
using IEnvironment = SshdSharp.Server.IEnvironment;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFileSystemAware = SshdSharp.Common.File.IFileSystemAware;
using IFileSystemFactory = SshdSharp.Common.File.IFileSystemFactory;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IServerFactoryManager = SshdSharp.Server.IServerFactoryManager;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IServerSessionAware = SshdSharp.Server.Session.IServerSessionAware;
using ISession = SshdSharp.Common.Session.ISession;
using IShellFactory = SshdSharp.Server.Shell.IShellFactory;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using ISshAgentFactory = SshdSharp.Agent.ISshAgentFactory;
using ISubsystemFactory = SshdSharp.Server.Subsystem.ISubsystemFactory;
using IX11ForwardSupport = SshdSharp.Server.X11.IX11ForwardSupport;
using IX11ForwardingFilter = SshdSharp.Server.Forward.IX11ForwardingFilter;
using IoBaseCloseable = SshdSharp.Common.Util.Closeable.IoBaseCloseable;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using LoggingFilterOutputStream = SshdSharp.Common.Util.Io.Output.LoggingFilterOutputStream;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Signal = SshdSharp.Server.Signal;
using SshConstants = SshdSharp.Common.SshConstants;
using StandardEnvironment = SshdSharp.Server.StandardEnvironment;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Server side channel session</summary>
public class ChannelSession : AbstractServerChannel {
	[Sharpen.JavaName("DEFAULT_HANDLERS")] public static readonly List<IChannelRequestHandler> DefaultHandlers = Collections.SingletonList<IChannelRequestHandler>(PuttyRequestHandler.Instance);

	protected internal string type;

	protected internal ChannelAsyncOutputStream asyncOut;

	protected internal ChannelAsyncOutputStream asyncErr;

	protected internal OutputStream @out;

	protected internal OutputStream err;

	protected internal ICommand commandInstance;

	protected internal IChannelDataReceiver receiver;

	protected internal IChannelDataReceiver extendedDataWriter;

	protected internal Buffer receiverBuffer;

	protected internal Buffer extendedDataBuffer;

	protected internal readonly AtomicBoolean commandStarted = new AtomicBoolean(false);

	protected internal readonly StandardEnvironment env = new StandardEnvironment();

	protected internal readonly ICloseFuture commandExitFuture;

	public ChannelSession() : this(Collections.ListOf<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>>(DefaultHandlers)) {
	}

	public ChannelSession(Collection<global::SshdSharp.Common.Channel.IRequestHandler<IChannel>> handlers) : base("", handlers, null) {
		commandExitFuture = new DefaultCloseFuture(this.GetType().GetSimpleName(), futureLock);
	}

	public override IServerSession Session => (IServerSession)base.Session;

	public override void HandleWindowAdjust(Buffer buffer) {
		base.HandleWindowAdjust(buffer);
		if (asyncOut != null) {
			asyncOut.OnWindowExpanded();
		}
	}

	protected internal override bool MayWrite() {
		if (asyncOut == null) {
			return base.MayWrite();
		}
		// We need to allow writing while closing in order to be able to flush the ChannelAsyncOutputStream.
		return !IsClosed;
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Close(new ChannelSession.CommandCloseable(this)).Parallel(asyncOut, asyncErr).Close(base.GetInnerCloseable()).Run(ToString(), new RunnableLambda(() => this.CloseImmediately0())).Build();
	}

	public class CommandCloseable : IoBaseCloseable {
		public CommandCloseable(ChannelSession outer_) {
			this.outer_ = outer_;
		}

		public override bool IsClosed => outer_.commandExitFuture.IsClosed;

		public override bool IsClosing => IsClosed;

		public override void AddCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			outer_.commandExitFuture.AddListener(listener);
		}

		public override void RemoveCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			outer_.commandExitFuture.RemoveListener(listener);
		}

		internal sealed class TimerTask_1 : TimerTask {
			internal TimerTask_1(ChannelSession.CommandCloseable outer_) {
				this.outer_ = outer_;
			}

			public override void Run() {
				outer_.outer_.commandExitFuture.SetClosed();
			}

			internal readonly ChannelSession.CommandCloseable outer_;
		}

		public override ICloseFuture Close(bool immediately) {
			if (immediately || (outer_.commandInstance == null)) {
				outer_.commandExitFuture.SetClosed();
			}
			else if (!outer_.commandExitFuture.IsClosed) {
				System.IO.IOException e = IoUtils.CloseQuietly(outer_.receiver, outer_.extendedDataWriter);
				bool debugEnabled = log.IsDebugEnabled();
				if (e != null) {
					if (debugEnabled) {
						log.Debug("close({})[immediately={}] failed ({}) to close receiver(s): {}", this, immediately, e.GetType().GetSimpleName(), e.Message);
					}
				}
				TimerTask task = new TimerTask_1(this);
				ChannelSession channel = this.outer_;
				Duration timeout = CoreModuleProperties.CommandExitTimeout.GetRequired(channel);
				if (debugEnabled) {
					log.Debug("Wait {} ms for shell to exit cleanly on {}", timeout, channel);
				}
				ISession s = channel.Session;
				IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(s.FactoryManager, "No factory manager");
				ScheduledExecutorService scheduler = Objects.RequireNonNull<ScheduledExecutorService>(manager.ScheduledExecutorService, "No scheduling service");
				scheduler.Schedule(task, timeout.ToMillis(), TimeUnit.MILLISECONDS);
				outer_.commandExitFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((future) => task.Cancel()));
			}
			return outer_.commandExitFuture;
		}

		internal readonly ChannelSession outer_;
	}

	protected internal virtual void CloseImmediately0() {
		if (commandInstance != null) {
			try {
				commandInstance.Destroy(this);
			}
			catch (System.Exception e) {
				Warn("doCloseImmediately({}) failed ({}) to destroy command: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			}
			finally {
				commandInstance = null;
			}
		}
		System.IO.IOException e_1 = IoUtils.CloseQuietly(RemoteWindow, @out, err, receiver, extendedDataWriter);
		if (e_1 != null) {
			Debug("doCloseImmediately({}) failed ({}) to close resources: {}", this, e_1.GetType().GetSimpleName(), e_1.Message, e_1);
		}
	}

	public override void HandleEof() {
		base.HandleEof();
		System.IO.IOException e = IoUtils.CloseQuietly(receiver, extendedDataWriter);
		if (e != null) {
			Debug("handleEof({}) failed ({}) to close receiver(s): {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			return;
		}
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
		int reqLen = (int)len;
		if (receiver != null) {
			int r = receiver.Data(this, data, off, reqLen);
			if (r > 0) {
				global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
				wLocal.Release(r);
			}
		}
		else {
			ValidateUtils.CheckTrue(len <= (Integer.MAX_VALUE - Long.SIZE), "Temporary data length exceeds int boundaries: %d", len);
			if (receiverBuffer == null) {
				receiverBuffer = new ByteArrayBuffer(reqLen + Long.SIZE, false);
			}
			receiverBuffer.PutRawBytes(data, off, reqLen);
		}
	}

	protected internal override void DoWriteExtendedData(byte[] data, int off, long len) {
		ValidateUtils.CheckTrue(len <= (Integer.MAX_VALUE - Long.SIZE), "Extended data length exceeds int boundaries: %d", len);
		if (extendedDataWriter != null) {
			extendedDataWriter.Data(this, data, off, (int)len);
			return;
		}
		int reqSize = (int)len;
		int maxBufSize = CoreModuleProperties.MaxExtdataBufsize.GetRequired(this).Value;
		int curBufSize = (extendedDataBuffer == null) ? 0 : extendedDataBuffer.Available();
		int totalSize = curBufSize + reqSize;
		if (totalSize > maxBufSize) {
			if ((curBufSize <= 0) && (maxBufSize <= 0)) {
				throw new System.NotSupportedException("Session channel does not support extended data");
			}
			throw new System.IndexOutOfRangeException("Extended data buffer size (" + maxBufSize + ") exceeded");
		}
		if (extendedDataBuffer == null) {
			extendedDataBuffer = new ByteArrayBuffer(totalSize + Long.SIZE, false);
		}
		extendedDataBuffer.PutRawBytes(data, off, reqSize);
	}

	protected internal override global::SshdSharp.Common.Channel.IRequestHandler.Result HandleInternalRequest(string requestType, bool wantReply, Buffer buffer) {
		switch (requestType) {
		case "env":
			return HandleEnv(buffer, wantReply);
		case "pty-req":
			return HandlePtyReq(buffer, wantReply);
		case "window-change":
			return HandleWindowChange(buffer, wantReply);
		case "signal":
			return HandleSignal(buffer, wantReply);
		case "break":
			return HandleBreak(buffer, wantReply);
		case IChannel.ChannelShell:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.IRequestHandler.Result r = HandleShell(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
			}
		case IChannel.ChannelExec:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.IRequestHandler.Result r = HandleExec(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
			}
		case IChannel.ChannelSubsystem:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.IRequestHandler.Result r = HandleSubsystem(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
			}
		case "auth-agent-req":
		// see https://tools.ietf.org/html/draft-ietf-secsh-agent-02
		case "auth-agent-req@openssh.com":
			return HandleAgentForwarding(requestType, buffer, wantReply);
		case "x11-req":
			return HandleX11Forwarding(requestType, buffer, wantReply);
		default:
			return base.HandleInternalRequest(requestType, wantReply, buffer);
		}
	}

	protected internal override IIoWriteFuture SendResponse(Buffer buffer, string req, global::SshdSharp.Common.Channel.IRequestHandler.Result result, bool wantReply) {
		IIoWriteFuture future = base.SendResponse(buffer, req, result, wantReply);
		if (!global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess.Equals(result)) {
			return future;
		}
		if (commandInstance == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendResponse({}) request={} no pending command", this, req);
			}
			return future;
			// no pending command to activate
		}
		if (!Objects.Equals(this.type, req)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendResponse({}) request={} mismatched channel type: {}", this, req, this.type);
			}
			return future;
			// request does not match the current channel type
		}
		if (commandStarted.GetAndSet(true)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendResponse({}) request={} pending command already started", this, req);
			}
			return future;
		}
		/*
		 * TODO - consider if (Channel.CHANNEL_SHELL.equals(req) || Channel.CHANNEL_EXEC.equals(req) ||
		 * Channel.CHANNEL_SUBSYSTEM.equals(req)) {
		 */
		if (log.IsDebugEnabled()) {
			log.Debug("sendResponse({}) request={} activate command", this, req);
		}
		commandInstance.Start(this, Environment);
		return future;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleEnv(Buffer buffer, bool wantReply) {
		string name = buffer.GetString();
		string value = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleEnv({}): {} = {}", this, name, value);
		}
		return HandleEnvParsed(name, value);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleEnvParsed(string name, string value) {
		AddEnvVariable(name, value);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandlePtyReq(Buffer buffer, bool wantReply) {
		string term = buffer.GetString();
		int tColumns = buffer.GetInt();
		int tRows = buffer.GetInt();
		int tWidth = buffer.GetInt();
		int tHeight = buffer.GetInt();
		byte[] modes = buffer.GetBytes();
		Map<PtyMode, int?> ptyModes = new HashMap<PtyMode, int?>();
		for (int i = 0; (i < modes.Length) && (modes[i] != PtyMode.TtyOpEnd); ) {
			int opcode = modes[i++] & 0x00FF;
			/*
			 * According to https://tools.ietf.org/html/rfc4254#section-8:
			 *
			 * Opcodes 160 to 255 are not yet defined, and cause parsing to stop
			 */
			if ((opcode >= 160) && (opcode <= 255)) {
				log.Warn("handlePtyReq({}) unknown reserved pty opcode value: {}", this, opcode);
				break;
			}
			int val = (((sbyte)modes[i++] << 24) & unchecked((int)0xff000000)) | (((sbyte)modes[i++] << 16) & 0x00ff0000) | (((sbyte)modes[i++] << 8) & 0x0000ff00) | ((modes[i++]) & 0x000000ff);
			PtyMode mode = PtyMode.FromInt(opcode);
			if (mode == null) {
				log.Warn("handlePtyReq({}) unsupported pty opcode value: {}={}", this, opcode, val);
			}
			else {
				ptyModes.Put(mode, val);
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("handlePtyReq({}): term={}, size=({} - {}), pixels=({}, {}), modes=[{}]", this, term, tColumns, tRows, tWidth, tHeight, ptyModes);
		}
		return HandlePtyReqParsed(term, tColumns, tRows, tWidth, tHeight, ptyModes);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandlePtyReqParsed(string term, int tColumns, int tRows, int tWidth, int tHeight, Map<PtyMode, int?> ptyModes) {
		IEnvironment environment = Environment;
		environment.PtyModes.PutAll(ptyModes);
		AddEnvVariable(IEnvironment.EnvTerm, term);
		AddEnvVariable(IEnvironment.EnvColumns, Integer.ToString(tColumns));
		AddEnvVariable(IEnvironment.EnvLines, Integer.ToString(tRows));
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleWindowChange(Buffer buffer, bool wantReply) {
		int tColumns = buffer.GetInt();
		int tRows = buffer.GetInt();
		int tWidth = buffer.GetInt();
		int tHeight = buffer.GetInt();
		if (log.IsDebugEnabled()) {
			log.Debug("handleWindowChange({}): ({} - {}), ({}, {})", this, tColumns, tRows, tWidth, tHeight);
		}
		return HandleWindowChangeParsed(tColumns, tRows, tWidth, tHeight);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleWindowChangeParsed(int tColumns, int tRows, int tWidth, int tHeight) {
		StandardEnvironment e = Environment;
		e.Set(IEnvironment.EnvColumns, Integer.ToString(tColumns));
		e.Set(IEnvironment.EnvLines, Integer.ToString(tRows));
		e.Signal(this, Signal.Winch);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	// see RFC4254 section 6.10
	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleSignal(Buffer buffer, bool wantReply) {
		string name = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleSignal({}): {}", this, name);
		}
		return HandleSignalParsed(name);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleSignalParsed(string name) {
		Signal signal = Signal.Get(name);
		if (signal != null) {
			StandardEnvironment environ = Environment;
			environ.Signal(this, signal);
		}
		else {
			log.Warn("handleSignal({}) unknown signal received: {}", this, name);
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	// see rfc4335
	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleBreak(Buffer buffer, bool wantReply) {
		long breakLength = buffer.GetUInt();
		if (log.IsDebugEnabled()) {
			log.Debug("handleBreak({}) length={}", this, breakLength);
		}
		return HandleBreakParsed(breakLength);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleBreakParsed(long breakLength) {
		StandardEnvironment environ = Environment;
		environ.Signal(this, Signal.Int);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleShell(string request, Buffer buffer, bool wantReply) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - closing", this);
			}
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		return HandleShellParsed(request);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleShellParsed(string request) {
		IServerSession shellSession = Objects.RequireNonNull<IServerSession>(((IServerChannel)this).ServerSession, "No server session");
		IServerFactoryManager manager = Objects.RequireNonNull<IServerFactoryManager>(shellSession.FactoryManager, "No server factory manager");
		IShellFactory factory = manager.ShellFactory;
		if (factory == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - no shell factory", this);
			}
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		try {
			commandInstance = factory.CreateShell(this);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.IO.IOException e) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - no shell command", this);
			}
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleExec(string request, Buffer buffer, bool wantReply) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		string commandLine = buffer.GetString();
		return HandleExecParsed(request, commandLine);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleExecParsed(string request, string commandLine) {
		IServerSession cmdSession = Objects.RequireNonNull<IServerSession>(((IServerChannel)this).ServerSession, "No server session");
		IServerFactoryManager manager = Objects.RequireNonNull<IServerFactoryManager>(cmdSession.FactoryManager, "No server factory manager");
		ICommandFactory factory = manager.CommandFactory;
		if (factory == null) {
			log.Warn("handleExec({}) No command factory for command: {}", this, commandLine);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleExec({}) Executing command: {}", this, commandLine);
		}
		try {
			commandInstance = factory.CreateCommand(this, commandLine);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleExec({}) Failed ({}) to create command for {}: {}", this, e.GetType().GetSimpleName(), commandLine, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.IO.IOException e) {
			Warn("handleExec({}) Failed ({}) to create command for {}: {}", this, e.GetType().GetSimpleName(), commandLine, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleExec({}) Failed ({}) to create command for {}: {}", this, e.GetType().GetSimpleName(), commandLine, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			log.Warn("handleExec({}) Unsupported command: {}", this, commandLine);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleSubsystem(string request, Buffer buffer, bool wantReply) {
		string subsystem = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleSubsystem({})[want-reply={}] subsystem={}", this, wantReply, subsystem);
		}
		return HandleSubsystemParsed(request, subsystem);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleSubsystemParsed(string request, string subsystem) {
		IServerFactoryManager manager = Objects.RequireNonNull<IServerSession>(((IServerChannel)this).ServerSession, "No server session").FactoryManager;
		Collection<ISubsystemFactory> factories = Objects.RequireNonNull<IServerFactoryManager>(manager, "No server factory manager").SubsystemFactories;
		if (GenericUtils.IsEmpty(factories)) {
			log.Warn("handleSubsystem({}) No factories for subsystem: {}", this, subsystem);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		try {
			commandInstance = ISubsystemFactory.CreateSubsystem(this, factories, subsystem);
		}
		catch (System.IO.IOException e) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			log.Warn("handleSubsystem({}) Unsupported subsystem: {}", this, subsystem);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result PrepareChannelCommand(string request, ICommand cmd) {
		ICommand command = PrepareCommand(request, cmd);
		if (command == null) {
			log.Warn("prepareChannelCommand({})[{}] no command prepared", this, request);
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (command != cmd) {
			if (debugEnabled) {
				log.Debug("prepareChannelCommand({})[{}] replaced original command", this, request);
			}
			commandInstance = command;
		}
		if (debugEnabled) {
			log.Debug("prepareChannelCommand({})[{}] prepared command", this, request);
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	/// <summary>
	/// For <see cref="ICommand"/> to install <see cref="IChannelDataReceiver"/>. When you do this,
	/// <see cref="ICommandDirectInputStreamAware.SetInputStream"/> or
	/// <see cref="IAsyncCommandInputStreamAware.SetIoInputStream"/>
	/// will no longer be invoked. If you call this method from <c>Command#start(ChannelSession, Environment)</c>, the
	/// input stream you received in <see cref="ICommandDirectInputStreamAware.SetInputStream"/> will not read any data.
	/// </summary>
	/// <param name="receiver">The <see cref="IChannelDataReceiver"/> instance</param>
	public virtual void SetDataReceiver(IChannelDataReceiver receiver) {
		this.receiver = receiver;
	}

	/// <summary>
	/// A special <see cref="IChannelDataReceiver"/> that can be used to receive data sent as &quot;extended&quot; - usually
	/// STDERR. Note: by default any such data sent to the channel session causes an exception, but specific
	/// implementations may choose to register such a receiver (e.g., for custom usage of the STDERR stream). A good
	/// place in the code to register such a writer would be in commands that also implement <c>ChannelSessionAware</c>.
	/// </summary>
	/// <param name="extendedDataWriter">The <see cref="IChannelDataReceiver"/>.</param>
	public virtual void SetExtendedDataWriter(IChannelDataReceiver extendedDataWriter) {
		this.extendedDataWriter = extendedDataWriter;
	}

	/// <summary>
	/// Called by <see cref="ChannelSession.PrepareChannelCommand"/> in order to set up the command's streams, session,
	/// file-system, exit callback, etc..
	/// </summary>
	/// <param name="requestType">The request that caused the command to be created</param>
	/// <param name="command">The created <see cref="ICommand"/> - may be <c>null</c></param>
	/// <returns>
	/// The updated command instance - if <c>null</c> then the request that initially caused the
	///                     creation of the command is failed and the original command (if any) destroyed (eventually).
	///                     Note: if a different command instance than the input one is returned, then it is up to
	///                     the implementor to take care of the wrapping or destruction of the original command instance.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to prepare the command</exception>
	protected internal virtual ICommand PrepareCommand(string requestType, ICommand command) {
		if (command == null) {
			return null;
		}
		// Add the user
		ISession session = Session;
		AddEnvVariable(IEnvironment.EnvUser, session.Username);
		// If the shell wants to be aware of the session, let's do that
		if (command is IServerSessionAware) {
			((IServerSessionAware)command).SetSession((IServerSession)session);
		}
		if (command is IChannelSessionAware) {
			((IChannelSessionAware)command).SetChannelSession(this);
		}
		// If the shell wants to be aware of the file system, let's do that too
		if (command is IFileSystemAware) {
			IServerFactoryManager manager = ((IServerSession)session).FactoryManager;
			IFileSystemFactory factory = manager.FileSystemFactory;
			((IFileSystemAware)command).SetFileSystemFactory(factory, session);
		}
		// If the shell wants to use non-blocking io
		if (command is IAsyncCommandStreamsAware) {
			asyncOut = new ChannelAsyncOutputStream(this, SshConstants.SshMsgChannelData);
			asyncErr = new ChannelAsyncOutputStream(this, SshConstants.SshMsgChannelExtendedData);
			((IAsyncCommandStreamsAware)command).SetIoOutputStream(asyncOut);
			((IAsyncCommandStreamsAware)command).SetIoErrorStream(asyncErr);
		}
		else {
			global::SshdSharp.Common.Channel.RemoteWindow wRemote = RemoteWindow;
			@out = new ChannelOutputStream(this, wRemote, log, SshConstants.SshMsgChannelData, false);
			err = new ChannelOutputStream(this, wRemote, log, SshConstants.SshMsgChannelExtendedData, false);
			if (log.IsTraceEnabled()) {
				// Wrap in logging filters
				@out = new LoggingFilterOutputStream(@out, "OUT(" + this + ")", log, this);
				err = new LoggingFilterOutputStream(err, "ERR(" + this + ")", log, this);
			}
			command.SetOutputStream(@out);
			command.SetErrorStream(err);
		}
		if (this.receiver == null) {
			// if the command hasn't installed any ChannelDataReceiver, install the default
			// and give the command an InputStream
			if (command is IAsyncCommandInputStreamAware) {
				AsyncDataReceiver recv = new AsyncDataReceiver(this);
				SetDataReceiver(recv);
				((IAsyncCommandInputStreamAware)command).SetIoInputStream(recv.In);
			}
			else {
				PipeDataReceiver recv = new PipeDataReceiver(this, LocalWindow);
				SetDataReceiver(recv);
				command.SetInputStream(recv.In);
			}
		}
		if (receiverBuffer != null) {
			Buffer buffer = receiverBuffer;
			receiverBuffer = null;
			DoWriteData(buffer.Array(), buffer.Rpos(), buffer.Available());
		}
		if (extendedDataBuffer != null) {
			if (extendedDataWriter == null) {
				throw new System.NotSupportedException("No extended data writer available though " + extendedDataBuffer.Available() + " bytes accumulated");
			}
			Buffer buffer = extendedDataBuffer;
			extendedDataBuffer = null;
			DoWriteExtendedData(buffer.Array(), buffer.Rpos(), buffer.Available());
		}
		command.SetExitCallback(new ExitCallbackLambda((exitValue, exitMessage, closeImmediately) => {
			try {
				CloseShell(exitValue, closeImmediately);
				if (log.IsDebugEnabled()) {
					log.Debug("onExit({}) code={} message='{}' shell closed", this, exitValue, exitMessage);
				}
			}
			catch (System.IO.IOException e) {
				log.Warn("onExit({}) code={} message='{}' {} closing shell: {}", this, exitValue, exitMessage, e.GetType().GetSimpleName(), e.Message);
			}
		}));
		return command;
	}

	protected internal virtual int GetPtyModeValue(PtyMode mode) {
		object v = Environment.PtyModes.Get(mode);
		return v != null ? Number.IntValue(v) : 0;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleAgentForwarding(string requestType, Buffer buffer, bool wantReply) {
		return HandleAgentForwardingParsed(requestType);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleAgentForwardingParsed(string requestType) {
		IServerSession session = ((IServerChannel)this).ServerSession;
		PropertyResolverUtils.UpdateProperty(session, CoreModuleProperties.AgentForwardingType, requestType);
		IFactoryManager manager = Objects.RequireNonNull<IServerFactoryManager>(session.FactoryManager, "No session factory manager");
		IAgentForwardingFilter filter = manager.AgentForwardingFilter;
		ISshAgentFactory factory = manager.AgentFactory;
		bool debugEnabled = log.IsDebugEnabled();
		try {
			if ((factory == null) || (filter == null) || (!filter.CanForwardAgent(session, requestType))) {
				if (debugEnabled) {
					log.Debug("handleAgentForwarding({})[haveFactory={},haveFilter={}] filtered out request={}", this, factory != null, filter != null, requestType);
				}
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleAgentForwarding({}) failed ({}) to consult forwarding filter for '{}': {}", this, e.GetType().GetSimpleName(), requestType, e.Message, e);
			throw new RuntimeSshException(e);
		}
		IAgentForwardSupport agentForward = service.AgentForwardSupport;
		if (agentForward == null) {
			if (debugEnabled) {
				log.Debug("handleAgentForwarding({}) no agent forward support", this);
			}
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		string authSocket = agentForward.Initialize();
		AddEnvVariable(ISshAgent.SshAuthsocketEnvName, authSocket);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleX11Forwarding(string requestType, Buffer buffer, bool wantReply) {
		IServerSession session = ((IServerChannel)this).ServerSession;
		bool singleConnection = buffer.GetBoolean();
		string authProtocol = buffer.GetString();
		string authCookie = buffer.GetString();
		int screenId = buffer.GetInt();
		// Validate X11 auth protocol and cookie -- must not contain metacharacters.
		// See CVE-2016-3115 xauth injection https://www.openssh.com/txt/x11fwd.adv
		// See https://seclists.org/fulldisclosure/2016/Mar/46
		if (!IsValidXauth(authProtocol) || !IsValidXauth(authCookie)) {
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		return HandleX11ForwardingParsed(requestType, session, singleConnection, authProtocol, authCookie, screenId);
	}

	protected internal virtual global::SshdSharp.Common.Channel.IRequestHandler.Result HandleX11ForwardingParsed(string requestType, IServerSession session, bool singleConnection, string authProtocol, string authCookie, int screenId) {
		IFactoryManager manager = Objects.RequireNonNull<IServerFactoryManager>(session.FactoryManager, "No factory manager");
		IX11ForwardingFilter filter = manager.X11ForwardingFilter;
		bool debugEnabled = log.IsDebugEnabled();
		try {
			if ((filter == null) || (!filter.CanForwardX11(session, requestType))) {
				if (debugEnabled) {
					log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={}, filter={}: filtered request={}", this, singleConnection, authProtocol, authCookie, screenId, filter, requestType);
				}
				return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleX11Forwarding({}) failed ({}) to consult forwarding filter for '{}': {}", this, e.GetType().GetSimpleName(), requestType, e.Message, e);
			throw new RuntimeSshException(e);
		}
		IX11ForwardSupport x11Forward = service.X11ForwardSupport;
		if (x11Forward == null) {
			if (debugEnabled) {
				log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={} - no forwarder'", this, singleConnection, authProtocol, authCookie, screenId);
			}
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		string display = x11Forward.CreateDisplay(singleConnection, authProtocol, authCookie, screenId);
		if (debugEnabled) {
			log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={} - display='{}'", this, singleConnection, authProtocol, authCookie, screenId, display);
		}
		if (GenericUtils.IsEmpty(Strings.Chars(display))) {
			return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
		}
		AddEnvVariable(IX11ForwardSupport.EnvDisplay, display);
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess;
	}

	protected internal virtual bool IsValidXauth(string auth) {
		// Alphanumeric (US-ASCII), plus '.', ':', '/', '-', and '_'.
		int length = auth.Length;
		for (int i = 0; i < length; i++) {
			int c = auth[i];
			if ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c == '.' || c == ':' || c == '/' || c == '-' || c == '_')) {
				continue;
			}
			return false;
		}
		return true;
	}

	protected internal virtual void AddEnvVariable(string name, string value) {
		StandardEnvironment e = Environment;
		e.Set(name, value);
	}

	public virtual StandardEnvironment Environment => env;

	protected internal virtual void CloseShell(int exitValue, bool closeImmediately) {
		if (log.IsDebugEnabled()) {
			log.Debug("closeShell({}) exit code={}, immediate={}", this, exitValue, closeImmediately);
		}
		if (!IsClosing) {
			if (@out != null) {
				@out.Close();
			}
			SendEof();
			SendExitStatus(exitValue);
			commandExitFuture.SetClosed();
			Close(closeImmediately);
		}
		else {
			commandExitFuture.SetClosed();
		}
	}
}
