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
using ExecutorServiceCarrier = SshdSharp.Common.Util.Threads.ExecutorServiceCarrier;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ServerSessionAware = SshdSharp.Server.Session.ServerSessionAware;
using ServerSessionHolder = SshdSharp.Server.Session.ServerSessionHolder;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/*
 * Provides a basic useful skeleton for {@link Command} executions
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractCommandSupport : AbstractLoggingBean, global::SshdSharp.Server.Command.Command, Runnable, ExecutorServiceCarrier, ServerSessionAware, global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Server.Session.ServerSession>, ServerSessionHolder {
	protected internal volatile Thread cmdRunner;

	protected internal CloseableExecutorService executorService;

	protected internal bool cbCalled;

	private readonly string command;

	private global::Sharpen.InputStream @in;

	private global::Sharpen.OutputStream @out;

	private global::Sharpen.OutputStream err;

	private global::SshdSharp.Server.ExitCallback callback;

	private global::SshdSharp.Server.Environment environment;

	private Future<object> cmdFuture;

	private global::SshdSharp.Server.Session.ServerSession serverSession;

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

	public virtual string Command => command;

	public virtual global::SshdSharp.Server.Session.ServerSession Session => ServerSession;

	public virtual global::SshdSharp.Server.Session.ServerSession ServerSession => serverSession;

	public virtual void SetSession(global::SshdSharp.Server.Session.ServerSession session) {
		serverSession = session;
	}

	public virtual CloseableExecutorService ExecutorService => executorService;

	public virtual global::Sharpen.InputStream InputStream => @in;

	public virtual void SetInputStream(global::Sharpen.InputStream @in) {
		this.@in = @in;
	}

	public virtual global::Sharpen.OutputStream OutputStream => @out;

	public virtual void SetOutputStream(global::Sharpen.OutputStream @out) {
		this.@out = @out;
	}

	public virtual global::Sharpen.OutputStream ErrorStream => err;

	public virtual void SetErrorStream(global::Sharpen.OutputStream err) {
		this.err = err;
	}

	public virtual global::SshdSharp.Server.ExitCallback ExitCallback => callback;

	public virtual void SetExitCallback(global::SshdSharp.Server.ExitCallback callback) {
		this.callback = callback;
	}

	public virtual global::SshdSharp.Server.Environment Environment => environment;

	protected internal virtual Future<object> StartedCommandFuture => cmdFuture;

	public virtual void Start(ChannelSession channel, global::SshdSharp.Server.Environment env) {
		environment = env;
		string cmd = Command;
		try {
			if (log.IsDebugEnabled()) {
				log.Debug("start({}) starting runner for command={}", channel, cmd);
			}
			CloseableExecutorService executors = ExecutorService;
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
		CloseableExecutorService executors = ExecutorService;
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
		global::SshdSharp.Common.Session.Session session = Session;
		if (cbCalled) {
			if (log.IsTraceEnabled()) {
				log.Trace("onExit({})[{}] ignore exitValue={}, message={} - already called", session, this, exitValue, exitMessage);
			}
			return;
		}
		global::SshdSharp.Server.ExitCallback cb = ExitCallback;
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
		return this.GetType().GetSimpleName() + "[" + Command + "]";
	}

	public abstract void Run();
}
