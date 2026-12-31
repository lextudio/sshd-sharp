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
using AgentForwardSupport = SshdSharp.Agent.Common.AgentForwardSupport;
using AgentForwardingFilter = SshdSharp.Server.Forward.AgentForwardingFilter;
using AsyncCommandInputStreamAware = SshdSharp.Server.Command.AsyncCommandInputStreamAware;
using AsyncCommandStreamsAware = SshdSharp.Server.Command.AsyncCommandStreamsAware;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using ChannelRequestHandler = SshdSharp.Common.Channel.ChannelRequestHandler;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using Command = SshdSharp.Server.Command.Command;
using CommandDirectInputStreamAware = SshdSharp.Server.Command.CommandDirectInputStreamAware;
using CommandFactory = SshdSharp.Server.Command.CommandFactory;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using ExitCallbackLambda = SshdSharp.Server.ExitCallbackLambda;
using FactoryManager = SshdSharp.Common.FactoryManager;
using FileSystemAware = SshdSharp.Common.File.FileSystemAware;
using FileSystemFactory = SshdSharp.Common.File.FileSystemFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoBaseCloseable = SshdSharp.Common.Util.Closeable.IoBaseCloseable;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using LoggingFilterOutputStream = SshdSharp.Common.Util.Io.Output.LoggingFilterOutputStream;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;
using ServerSessionAware = SshdSharp.Server.Session.ServerSessionAware;
using ShellFactory = SshdSharp.Server.Shell.ShellFactory;
using Signal = SshdSharp.Server.Signal;
using SshAgent = SshdSharp.Agent.SshAgent;
using SshAgentFactory = SshdSharp.Agent.SshAgentFactory;
using SshConstants = SshdSharp.Common.SshConstants;
using StandardEnvironment = SshdSharp.Server.StandardEnvironment;
using SubsystemFactory = SshdSharp.Server.Subsystem.SubsystemFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using X11ForwardSupport = SshdSharp.Server.X11.X11ForwardSupport;
using X11ForwardingFilter = SshdSharp.Server.Forward.X11ForwardingFilter;

/// <summary>Server side channel session</summary>
public class ChannelSession : AbstractServerChannel {
	[Sharpen.JavaName("DEFAULT_HANDLERS")] public static readonly List<ChannelRequestHandler> DefaultHandlers = Collections.SingletonList<ChannelRequestHandler>(PuttyRequestHandler.Instance);

	protected internal string type;

	protected internal ChannelAsyncOutputStream asyncOut;

	protected internal ChannelAsyncOutputStream asyncErr;

	protected internal OutputStream @out;

	protected internal OutputStream err;

	protected internal Command commandInstance;

	protected internal ChannelDataReceiver receiver;

	protected internal ChannelDataReceiver extendedDataWriter;

	protected internal Buffer receiverBuffer;

	protected internal Buffer extendedDataBuffer;

	protected internal readonly AtomicBoolean commandStarted = new AtomicBoolean(false);

	protected internal readonly StandardEnvironment env = new StandardEnvironment();

	protected internal readonly CloseFuture commandExitFuture;

	public ChannelSession() : this(Collections.ListOf<global::SshdSharp.Common.Channel.RequestHandler<Channel>>(DefaultHandlers)) {
	}

	public ChannelSession(Collection<global::SshdSharp.Common.Channel.RequestHandler<Channel>> handlers) : base("", handlers, null) {
		commandExitFuture = new DefaultCloseFuture(this.GetType().GetSimpleName(), futureLock);
	}

	public override global::SshdSharp.Server.Session.ServerSession Session => (global::SshdSharp.Server.Session.ServerSession)base.Session;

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

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Close(new ChannelSession.CommandCloseable(this)).Parallel(asyncOut, asyncErr).Close(base.GetInnerCloseable()).Run(ToString(), new RunnableLambda(() => this.CloseImmediately0())).Build();
	}

	public class CommandCloseable : IoBaseCloseable {
		public CommandCloseable(ChannelSession outer_) {
			this.outer_ = outer_;
		}

		public override bool IsClosed => outer_.commandExitFuture.IsClosed;

		public override bool IsClosing => IsClosed;

		public override void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
			outer_.commandExitFuture.AddListener(listener);
		}

		public override void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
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

		public override CloseFuture Close(bool immediately) {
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
				global::SshdSharp.Common.Session.Session s = channel.Session;
				FactoryManager manager = Objects.RequireNonNull<FactoryManager>(s.FactoryManager, "No factory manager");
				ScheduledExecutorService scheduler = Objects.RequireNonNull<ScheduledExecutorService>(manager.ScheduledExecutorService, "No scheduling service");
				scheduler.Schedule(task, timeout.ToMillis(), TimeUnit.MILLISECONDS);
				outer_.commandExitFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((future) => task.Cancel()));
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

	protected internal override global::SshdSharp.Common.Channel.RequestHandler.Result HandleInternalRequest(string requestType, bool wantReply, Buffer buffer) {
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
		case Channel.ChannelShell:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.RequestHandler.Result r = HandleShell(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.RequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
			}
		case Channel.ChannelExec:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.RequestHandler.Result r = HandleExec(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.RequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
			}
		case Channel.ChannelSubsystem:
			if (this.type == null) {
				global::SshdSharp.Common.Channel.RequestHandler.Result r = HandleSubsystem(requestType, buffer, wantReply);
				if (global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess.Equals(r) || global::SshdSharp.Common.Channel.RequestHandler.Result.Replied.Equals(r)) {
					this.type = requestType;
				}
				return r;
			}
			else {
				if (log.IsDebugEnabled()) {
					log.Debug("handleInternalRequest({})[want-reply={}] type already set for request={}: {}", this, wantReply, requestType, this.type);
				}
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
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

	protected internal override IoWriteFuture SendResponse(Buffer buffer, string req, global::SshdSharp.Common.Channel.RequestHandler.Result result, bool wantReply) {
		IoWriteFuture future = base.SendResponse(buffer, req, result, wantReply);
		if (!global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess.Equals(result)) {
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

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleEnv(Buffer buffer, bool wantReply) {
		string name = buffer.GetString();
		string value = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleEnv({}): {} = {}", this, name, value);
		}
		return HandleEnvParsed(name, value);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleEnvParsed(string name, string value) {
		AddEnvVariable(name, value);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandlePtyReq(Buffer buffer, bool wantReply) {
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

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandlePtyReqParsed(string term, int tColumns, int tRows, int tWidth, int tHeight, Map<PtyMode, int?> ptyModes) {
		global::SshdSharp.Server.Environment environment = Environment;
		environment.PtyModes.PutAll(ptyModes);
		AddEnvVariable(global::SshdSharp.Server.Environment.EnvTerm, term);
		AddEnvVariable(global::SshdSharp.Server.Environment.EnvColumns, Integer.ToString(tColumns));
		AddEnvVariable(global::SshdSharp.Server.Environment.EnvLines, Integer.ToString(tRows));
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleWindowChange(Buffer buffer, bool wantReply) {
		int tColumns = buffer.GetInt();
		int tRows = buffer.GetInt();
		int tWidth = buffer.GetInt();
		int tHeight = buffer.GetInt();
		if (log.IsDebugEnabled()) {
			log.Debug("handleWindowChange({}): ({} - {}), ({}, {})", this, tColumns, tRows, tWidth, tHeight);
		}
		return HandleWindowChangeParsed(tColumns, tRows, tWidth, tHeight);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleWindowChangeParsed(int tColumns, int tRows, int tWidth, int tHeight) {
		StandardEnvironment e = Environment;
		e.Set(global::SshdSharp.Server.Environment.EnvColumns, Integer.ToString(tColumns));
		e.Set(global::SshdSharp.Server.Environment.EnvLines, Integer.ToString(tRows));
		e.Signal(this, Signal.Winch);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	// see RFC4254 section 6.10
	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleSignal(Buffer buffer, bool wantReply) {
		string name = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleSignal({}): {}", this, name);
		}
		return HandleSignalParsed(name);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleSignalParsed(string name) {
		Signal signal = Signal.Get(name);
		if (signal != null) {
			StandardEnvironment environ = Environment;
			environ.Signal(this, signal);
		}
		else {
			log.Warn("handleSignal({}) unknown signal received: {}", this, name);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	// see rfc4335
	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleBreak(Buffer buffer, bool wantReply) {
		long breakLength = buffer.GetUInt();
		if (log.IsDebugEnabled()) {
			log.Debug("handleBreak({}) length={}", this, breakLength);
		}
		return HandleBreakParsed(breakLength);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleBreakParsed(long breakLength) {
		StandardEnvironment environ = Environment;
		environ.Signal(this, Signal.Int);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleShell(string request, Buffer buffer, bool wantReply) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - closing", this);
			}
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		return HandleShellParsed(request);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleShellParsed(string request) {
		global::SshdSharp.Server.Session.ServerSession shellSession = Objects.RequireNonNull<global::SshdSharp.Server.Session.ServerSession>(((ServerChannel)this).ServerSession, "No server session");
		ServerFactoryManager manager = Objects.RequireNonNull<ServerFactoryManager>(shellSession.FactoryManager, "No server factory manager");
		ShellFactory factory = manager.ShellFactory;
		if (factory == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - no shell factory", this);
			}
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		try {
			commandInstance = factory.CreateShell(this);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.IO.IOException e) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleShell({}) Failed ({}) to create shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleShell({}) - no shell command", this);
			}
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleExec(string request, Buffer buffer, bool wantReply) {
		// If we're already closing, ignore incoming data
		if (IsClosing) {
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		string commandLine = buffer.GetString();
		return HandleExecParsed(request, commandLine);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleExecParsed(string request, string commandLine) {
		global::SshdSharp.Server.Session.ServerSession cmdSession = Objects.RequireNonNull<global::SshdSharp.Server.Session.ServerSession>(((ServerChannel)this).ServerSession, "No server session");
		ServerFactoryManager manager = Objects.RequireNonNull<ServerFactoryManager>(cmdSession.FactoryManager, "No server factory manager");
		CommandFactory factory = manager.CommandFactory;
		if (factory == null) {
			log.Warn("handleExec({}) No command factory for command: {}", this, commandLine);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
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
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.IO.IOException e) {
			Warn("handleExec({}) Failed ({}) to create command for {}: {}", this, e.GetType().GetSimpleName(), commandLine, e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleExec({}) Failed ({}) to create command for {}: {}", this, e.GetType().GetSimpleName(), commandLine, e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			log.Warn("handleExec({}) Unsupported command: {}", this, commandLine);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleSubsystem(string request, Buffer buffer, bool wantReply) {
		string subsystem = buffer.GetString();
		if (log.IsDebugEnabled()) {
			log.Debug("handleSubsystem({})[want-reply={}] subsystem={}", this, wantReply, subsystem);
		}
		return HandleSubsystemParsed(request, subsystem);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleSubsystemParsed(string request, string subsystem) {
		ServerFactoryManager manager = Objects.RequireNonNull<global::SshdSharp.Server.Session.ServerSession>(((ServerChannel)this).ServerSession, "No server session").FactoryManager;
		Collection<SubsystemFactory> factories = Objects.RequireNonNull<ServerFactoryManager>(manager, "No server factory manager").SubsystemFactories;
		if (GenericUtils.IsEmpty(factories)) {
			log.Warn("handleSubsystem({}) No factories for subsystem: {}", this, subsystem);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		try {
			commandInstance = SubsystemFactory.CreateSubsystem(this, factories, subsystem);
		}
		catch (System.IO.IOException e) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleSubsystem({}) Failed ({}) to create command for subsystem={}: {}", this, e.GetType().GetSimpleName(), subsystem, e.Message, e);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		if (commandInstance == null) {
			log.Warn("handleSubsystem({}) Unsupported subsystem: {}", this, subsystem);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		return PrepareChannelCommand(request, commandInstance);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result PrepareChannelCommand(string request, Command cmd) {
		Command command = PrepareCommand(request, cmd);
		if (command == null) {
			log.Warn("prepareChannelCommand({})[{}] no command prepared", this, request);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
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
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	/// <summary>
	/// For <see cref="Command"/> to install <see cref="ChannelDataReceiver"/>. When you do this,
	/// <see cref="CommandDirectInputStreamAware.SetInputStream"/> or
	/// <see cref="AsyncCommandInputStreamAware.SetIoInputStream"/>
	/// will no longer be invoked. If you call this method from <c>Command#start(ChannelSession, Environment)</c>, the
	/// input stream you received in <see cref="CommandDirectInputStreamAware.SetInputStream"/> will not read any data.
	/// </summary>
	/// <param name="receiver">The <see cref="ChannelDataReceiver"/> instance</param>
	public virtual void SetDataReceiver(ChannelDataReceiver receiver) {
		this.receiver = receiver;
	}

	/// <summary>
	/// A special <see cref="ChannelDataReceiver"/> that can be used to receive data sent as &quot;extended&quot; - usually
	/// STDERR. Note: by default any such data sent to the channel session causes an exception, but specific
	/// implementations may choose to register such a receiver (e.g., for custom usage of the STDERR stream). A good
	/// place in the code to register such a writer would be in commands that also implement <c>ChannelSessionAware</c>.
	/// </summary>
	/// <param name="extendedDataWriter">The <see cref="ChannelDataReceiver"/>.</param>
	public virtual void SetExtendedDataWriter(ChannelDataReceiver extendedDataWriter) {
		this.extendedDataWriter = extendedDataWriter;
	}

	/// <summary>
	/// Called by <see cref="ChannelSession.PrepareChannelCommand"/> in order to set up the command's streams, session,
	/// file-system, exit callback, etc..
	/// </summary>
	/// <param name="requestType">The request that caused the command to be created</param>
	/// <param name="command">The created <see cref="Command"/> - may be <c>null</c></param>
	/// <returns>
	/// The updated command instance - if <c>null</c> then the request that initially caused the
	///                     creation of the command is failed and the original command (if any) destroyed (eventually).
	///                     Note: if a different command instance than the input one is returned, then it is up to
	///                     the implementor to take care of the wrapping or destruction of the original command instance.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to prepare the command</exception>
	protected internal virtual Command PrepareCommand(string requestType, Command command) {
		if (command == null) {
			return null;
		}
		// Add the user
		global::SshdSharp.Common.Session.Session session = Session;
		AddEnvVariable(global::SshdSharp.Server.Environment.EnvUser, session.Username);
		// If the shell wants to be aware of the session, let's do that
		if (command is ServerSessionAware) {
			((ServerSessionAware)command).SetSession((global::SshdSharp.Server.Session.ServerSession)session);
		}
		if (command is ChannelSessionAware) {
			((ChannelSessionAware)command).SetChannelSession(this);
		}
		// If the shell wants to be aware of the file system, let's do that too
		if (command is FileSystemAware) {
			ServerFactoryManager manager = ((global::SshdSharp.Server.Session.ServerSession)session).FactoryManager;
			FileSystemFactory factory = manager.FileSystemFactory;
			((FileSystemAware)command).SetFileSystemFactory(factory, session);
		}
		// If the shell wants to use non-blocking io
		if (command is AsyncCommandStreamsAware) {
			asyncOut = new ChannelAsyncOutputStream(this, SshConstants.SshMsgChannelData);
			asyncErr = new ChannelAsyncOutputStream(this, SshConstants.SshMsgChannelExtendedData);
			((AsyncCommandStreamsAware)command).SetIoOutputStream(asyncOut);
			((AsyncCommandStreamsAware)command).SetIoErrorStream(asyncErr);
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
			if (command is AsyncCommandInputStreamAware) {
				AsyncDataReceiver recv = new AsyncDataReceiver(this);
				SetDataReceiver(recv);
				((AsyncCommandInputStreamAware)command).SetIoInputStream(recv.In);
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

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleAgentForwarding(string requestType, Buffer buffer, bool wantReply) {
		return HandleAgentForwardingParsed(requestType);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleAgentForwardingParsed(string requestType) {
		global::SshdSharp.Server.Session.ServerSession session = ((ServerChannel)this).ServerSession;
		PropertyResolverUtils.UpdateProperty(session, CoreModuleProperties.AgentForwardingType, requestType);
		FactoryManager manager = Objects.RequireNonNull<ServerFactoryManager>(session.FactoryManager, "No session factory manager");
		AgentForwardingFilter filter = manager.AgentForwardingFilter;
		SshAgentFactory factory = manager.AgentFactory;
		bool debugEnabled = log.IsDebugEnabled();
		try {
			if ((factory == null) || (filter == null) || (!filter.CanForwardAgent(session, requestType))) {
				if (debugEnabled) {
					log.Debug("handleAgentForwarding({})[haveFactory={},haveFilter={}] filtered out request={}", this, factory != null, filter != null, requestType);
				}
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleAgentForwarding({}) failed ({}) to consult forwarding filter for '{}': {}", this, e.GetType().GetSimpleName(), requestType, e.Message, e);
			throw new RuntimeSshException(e);
		}
		AgentForwardSupport agentForward = service.AgentForwardSupport;
		if (agentForward == null) {
			if (debugEnabled) {
				log.Debug("handleAgentForwarding({}) no agent forward support", this);
			}
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		string authSocket = agentForward.Initialize();
		AddEnvVariable(SshAgent.SshAuthsocketEnvName, authSocket);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleX11Forwarding(string requestType, Buffer buffer, bool wantReply) {
		global::SshdSharp.Server.Session.ServerSession session = ((ServerChannel)this).ServerSession;
		bool singleConnection = buffer.GetBoolean();
		string authProtocol = buffer.GetString();
		string authCookie = buffer.GetString();
		int screenId = buffer.GetInt();
		// Validate X11 auth protocol and cookie -- must not contain metacharacters.
		// See CVE-2016-3115 xauth injection https://www.openssh.com/txt/x11fwd.adv
		// See https://seclists.org/fulldisclosure/2016/Mar/46
		if (!IsValidXauth(authProtocol) || !IsValidXauth(authCookie)) {
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		return HandleX11ForwardingParsed(requestType, session, singleConnection, authProtocol, authCookie, screenId);
	}

	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleX11ForwardingParsed(string requestType, global::SshdSharp.Server.Session.ServerSession session, bool singleConnection, string authProtocol, string authCookie, int screenId) {
		FactoryManager manager = Objects.RequireNonNull<ServerFactoryManager>(session.FactoryManager, "No factory manager");
		X11ForwardingFilter filter = manager.X11ForwardingFilter;
		bool debugEnabled = log.IsDebugEnabled();
		try {
			if ((filter == null) || (!filter.CanForwardX11(session, requestType))) {
				if (debugEnabled) {
					log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={}, filter={}: filtered request={}", this, singleConnection, authProtocol, authCookie, screenId, filter, requestType);
				}
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
			}
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("handleX11Forwarding({}) failed ({}) to consult forwarding filter for '{}': {}", this, e.GetType().GetSimpleName(), requestType, e.Message, e);
			throw new RuntimeSshException(e);
		}
		X11ForwardSupport x11Forward = service.X11ForwardSupport;
		if (x11Forward == null) {
			if (debugEnabled) {
				log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={} - no forwarder'", this, singleConnection, authProtocol, authCookie, screenId);
			}
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		string display = x11Forward.CreateDisplay(singleConnection, authProtocol, authCookie, screenId);
		if (debugEnabled) {
			log.Debug("handleX11Forwarding({}) single={}, protocol={}, cookie={}, screen={} - display='{}'", this, singleConnection, authProtocol, authCookie, screenId, display);
		}
		if (GenericUtils.IsEmpty(Strings.Chars(display))) {
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		AddEnvVariable(X11ForwardSupport.EnvDisplay, display);
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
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
