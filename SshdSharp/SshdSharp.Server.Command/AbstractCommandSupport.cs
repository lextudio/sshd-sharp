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
namespace SshdSharp.Server.Command;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using Environment = SshdSharp.Server.Environment;
using ExecutorServiceCarrier = SshdSharp.Common.Util.Threads.ExecutorServiceCarrier;
using ExitCallback = SshdSharp.Server.ExitCallback;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using ServerSessionAware = SshdSharp.Server.Session.ServerSessionAware;
using ServerSessionHolder = SshdSharp.Server.Session.ServerSessionHolder;
using Session = SshdSharp.Common.Session.Session;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/*
 * Provides a basic useful skeleton for {@link Command} executions
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractCommandSupport : AbstractLoggingBean, Command, Runnable, ExecutorServiceCarrier, ServerSessionAware, global::SshdSharp.Common.Session.SessionHolder<ServerSession>, ServerSessionHolder {
	protected internal volatile Thread cmdRunner;

	protected internal CloseableExecutorService executorService;

	protected internal bool cbCalled;

	private readonly string command;

	private InputStream @in;

	private OutputStream @out;

	private OutputStream err;

	private ExitCallback callback;

	private Environment environment;

	private Future<object> cmdFuture;

	private ServerSession serverSession;

	protected internal AbstractCommandSupport(string command, CloseableExecutorService executorService) {
		this.command = command;
		if (executorService == null) {
			string poolName = GenericUtils.IsEmpty(Strings.Chars(command)) ? this.GetType().GetSimpleName() : command.Replace(' ', '_').Replace('/', ':');
			this.executorService = ThreadUtils.NewSingleThreadExecutor(poolName + "-" + JavaMath.Abs(JavaSystem.NanoTime() & 0xFFFF));
		}
		else {
			this.executorService = executorService;
		}
	}

	public virtual string GetCommand() {
		return command;
	}

	public virtual ServerSession GetSession() {
		return GetServerSession();
	}

	public virtual ServerSession GetServerSession() {
		return serverSession;
	}

	public virtual void SetSession(ServerSession session) {
		serverSession = session;
	}

	public virtual CloseableExecutorService GetExecutorService() {
		return executorService;
	}

	public virtual InputStream GetInputStream() {
		return @in;
	}

	public virtual void SetInputStream(InputStream @in) {
		this.@in = @in;
	}

	public virtual OutputStream GetOutputStream() {
		return @out;
	}

	public virtual void SetOutputStream(OutputStream @out) {
		this.@out = @out;
	}

	public virtual OutputStream GetErrorStream() {
		return err;
	}

	public virtual void SetErrorStream(OutputStream err) {
		this.err = err;
	}

	public virtual ExitCallback GetExitCallback() {
		return callback;
	}

	public virtual void SetExitCallback(ExitCallback callback) {
		this.callback = callback;
	}

	public virtual Environment GetEnvironment() {
		return environment;
	}

	protected internal virtual Future<object> GetStartedCommandFuture() {
		return cmdFuture;
	}

	public virtual void Start(ChannelSession channel, Environment env) {
		environment = env;
		string cmd = GetCommand();
		try {
			if (log.IsDebugEnabled()) {
				log.Debug("start({}) starting runner for command={}", channel, cmd);
			}
			CloseableExecutorService executors = GetExecutorService();
			cmdFuture = executors.Submit(new RunnableLambda(() => {
				cmdRunner = Thread.CurrentThread();
				this.Run();
			}));
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			// e.g., RejectedExecutionException
			throw new System.IO.IOException("start(" + channel + ") failed to start command " + cmd, e);
		}
	}

	public virtual void Destroy(ChannelSession channel) {
		// if thread has not completed, cancel it
		bool debugEnabled = log.IsDebugEnabled();
		if ((cmdFuture != null) && (!cmdFuture.IsDone()) && (cmdRunner != Thread.CurrentThread())) {
			bool result = cmdFuture.Cancel(true);
			// TODO consider waiting some reasonable (?) amount of time for cancellation
			if (debugEnabled) {
				log.Debug("destroy({})[{}] - cancel pending future={}", channel, this, result);
			}
		}
		cmdFuture = null;
		CloseableExecutorService executors = GetExecutorService();
		if ((executors != null) && (!executors.IsShutdown())) {
			Collection<Runnable> runners = executors.ShutdownNow();
			if (debugEnabled) {
				log.Debug("destroy({})[{}] - shutdown executor service - runners count={}", channel, this, runners.Size());
			}
		}
		this.executorService = null;
	}

	protected internal virtual void OnExit(int exitValue) {
		OnExit(exitValue, "");
	}

	protected internal virtual void OnExit(int exitValue, string exitMessage) {
		Session session = GetSession();
		if (cbCalled) {
			if (log.IsTraceEnabled()) {
				log.Trace("onExit({})[{}] ignore exitValue={}, message={} - already called", session, this, exitValue, exitMessage);
			}
			return;
		}
		ExitCallback cb = GetExitCallback();
		try {
			if (log.IsDebugEnabled()) {
				log.Debug("onExit({})[{}] exiting - value={}, message={}", session, this, exitValue, exitMessage);
			}
			cb.OnExit(exitValue, exitMessage);
		}
		finally {
			cbCalled = true;
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetCommand() + "]";
	}

	public abstract void Run();
}
