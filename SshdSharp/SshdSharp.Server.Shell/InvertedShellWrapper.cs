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
namespace SshdSharp.Server.Shell;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICommand = SshdSharp.Server.Command.ICommand;
using IEnvironment = SshdSharp.Server.IEnvironment;
using IExitCallback = SshdSharp.Server.IExitCallback;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IServerSessionAware = SshdSharp.Server.Session.IServerSessionAware;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// A shell implementation that wraps an instance of <see cref="IInvertedShell"/> as a <see cref="ICommand"/>. This is useful when
/// using external processes. When starting the shell, this wrapper will also create a thread used to pump the streams
/// and also to check if the shell is alive.
/// </summary>
public class InvertedShellWrapper : AbstractLoggingBean, ICommand, IServerSessionAware {
	private readonly IInvertedShell shell;

	private readonly Executor executor;

	private int bufferSize;

	private Duration pumpSleepTime;

	private InputStream @in;

	private OutputStream @out;

	private OutputStream err;

	private OutputStream shellIn;

	private InputStream shellOut;

	private InputStream shellErr;

	private IExitCallback callback;

	private bool shutdownExecutor;

	/// <summary>
	/// Auto-allocates an <c>Executor</c> in order to create the streams pump thread and uses the default
	/// <see cref="CoreModuleProperties.BufferSize"/>
	/// </summary>
	/// <param name="shell">The <see cref="IInvertedShell"/></param>
	/// <seealso cref="InvertedShellWrapper"/>
	public InvertedShellWrapper(IInvertedShell shell) : this(shell, CoreModuleProperties.BufferSize.RequiredDefault.Value) {
	}

	/// <summary>Auto-allocates an <c>Executor</c> in order to create the streams pump thread</summary>
	/// <param name="shell">The <see cref="IInvertedShell"/></param>
	/// <param name="bufferSize">Buffer size to use - must be above min. size (<c>Byte.SIZE</c>)</param>
	/// <seealso cref="InvertedShellWrapper"/>
	public InvertedShellWrapper(IInvertedShell shell, int bufferSize) : this(shell, null, true, bufferSize) {
	}

	/// <param name="shell">The <see cref="IInvertedShell"/></param>
	/// <param name="executor">
	/// The <c>Executor</c> to use in order to create the streams pump thread. If <c>null</c>
	///                         one is auto-allocated and shutdown when wrapper is <c>destroy()</c>-ed.
	/// </param>
	/// <param name="shutdownExecutor">
	/// If <c>true</c> the executor is shut down when shell wrapper is <c>destroy()</c>-ed.
	///                         Ignored if executor service auto-allocated
	/// </param>
	/// <param name="bufferSize">Buffer size to use - must be above min. size (<c>Byte.SIZE</c>)</param>
	public InvertedShellWrapper(IInvertedShell shell, Executor executor, bool shutdownExecutor, int bufferSize) {
		this.shell = Objects.RequireNonNull<IInvertedShell>(shell, "No shell");
		this.executor = (executor == null) ? ThreadUtils.NewSingleThreadExecutor("shell[0x" + Integer.ToHexString(shell.GetHashCode()) + "]") : executor;
		ValidateUtils.CheckTrue(bufferSize > Byte.SIZE, "Copy buffer size too small: %d", bufferSize);
		this.bufferSize = bufferSize;
		this.pumpSleepTime = CoreModuleProperties.PumpSleepTime.RequiredDefault;
		this.shutdownExecutor = (executor == null) || shutdownExecutor;
	}

	public virtual void SetInputStream(InputStream @in) {
		this.@in = @in;
	}

	public virtual void SetOutputStream(OutputStream @out) {
		this.@out = @out;
	}

	public virtual void SetErrorStream(OutputStream err) {
		this.err = err;
	}

	public virtual void SetExitCallback(IExitCallback callback) {
		this.callback = callback;
	}

	public virtual void SetSession(IServerSession session) {
		bufferSize = CoreModuleProperties.BufferSize.GetRequired(session).Value;
		pumpSleepTime = CoreModuleProperties.PumpSleepTime.GetRequired(session);
		ValidateUtils.CheckTrue(GenericUtils.IsPositive(pumpSleepTime), "Invalid " + CoreModuleProperties.PumpSleepTime + ": %d", pumpSleepTime);
		shell.SetSession(session);
	}

	public virtual void Start(ChannelSession channel, IEnvironment env) {
		lock (this) {
			// TODO propagate the Environment itself and support signal sending.
			shell.Start(channel, env);
			shellIn = shell.InputStream;
			shellOut = shell.OutputStream;
			shellErr = shell.ErrorStream;
			executor.Execute(new RunnableLambda(() => this.PumpStreams()));
		}
	}

	public virtual void Destroy(ChannelSession channel) {
		lock (this) {
			System.Exception err = null;
			try {
				shell.Destroy(channel);
			}
			catch (System.Exception e) {
				Warn("destroy({}) failed ({}) to destroy shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
				err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
			}
			if (shutdownExecutor && (executor is ExecutorService)) {
				try {
					((ExecutorService)executor).Shutdown();
				}
				catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
					Warn("destroy({}) failed ({}) to shut down executor: {}", this, e.GetType().GetSimpleName(), e.Message, e);
					err = ExceptionUtils.AccumulateException<System.Exception>(err, e);
				}
			}
			if (err != null) {
				if (err is System.Exception) {
					throw (System.Exception)err;
				}
				else {
					throw new RuntimeSshException(err);
				}
			}
		}
	}

	protected internal virtual void PumpStreams() {
		try {
			// Use a single thread to correctly sequence the output and error streams.
			// If any bytes are available from the output stream, send them first, then
			// check the error stream, or wait until more data is available.
			for (byte[] buffer = new byte[bufferSize]; ; ) {
				if (PumpStream(@in, shellIn, buffer)) {
					continue;
				}
				if (PumpStream(shellOut, @out, buffer)) {
					continue;
				}
				if (PumpStream(shellErr, err, buffer)) {
					continue;
				}
				/*
				 * Make sure we exhausted all data - the shell might be dead but some data may still be in transit via
				 * pumping
				 */
				if ((!shell.IsAlive) && (@in.Available() <= 0) && (shellOut.Available() <= 0) && (shellErr.Available() <= 0)) {
					callback.OnExit(shell.ExitValue());
					return;
				}
				// Sleep a bit. This is not very good, as it consumes CPU, but the
				// input streams are not selectable for nio, and any other blocking
				// method would consume at least two threads
				Thread.Sleep(pumpSleepTime.ToMillis());
			}
		}
		catch (System.Exception e) {
			bool debugEnabled = log.IsDebugEnabled();
			try {
				shell.Destroy(shell.ServerChannelSession);
			}
			catch (System.Exception err) {
				Warn("pumpStreams({}) failed ({}) to destroy shell: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			}
			int exitValue = shell.ExitValue();
			if (debugEnabled) {
				log.Debug(e.GetType().GetSimpleName() + " while pumping the streams (exit=" + exitValue + "): " + e.Message, e);
			}
			callback.OnExit(exitValue, e.GetType().GetSimpleName());
		}
	}

	protected internal virtual bool PumpStream(InputStream @in, OutputStream @out, byte[] buffer) {
		int available = @in.Available();
		if (available > 0) {
			int len = @in.Read(buffer);
			if (len > 0) {
				@out.Write(buffer, 0, len);
				@out.Flush();
				return true;
			}
		}
		else if (available == -1) {
			@out.Close();
		}
		return false;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + ": " + shell;
	}
}
