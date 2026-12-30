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
using Environment = SshdSharp.Server.Environment;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using PuttyRequestHandler = SshdSharp.Server.Channel.PuttyRequestHandler;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Bridges the I/O streams between the SSH command and the process that executes it
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ProcessShell : AbstractLoggingBean, InvertedShell {
	private readonly List<string> command;

	private string cmdValue;

	private ServerSession session;

	private ChannelSession channelSession;

	private Process process;

	private TtyFilterOutputStream @in;

	private TtyFilterInputStream @out;

	private TtyFilterInputStream err;

	/*
	 * @param command The command components which when joined (with space separator) create the full command to be
	 *                executed by the shell
	 */
	public ProcessShell(params string[] command) : this(GenericUtils.IsEmpty<string>(command) ? Collections.EmptyList<string>() : Arrays.AsList<string>(command)) {
	}

	public ProcessShell(Collection<string> command) {
		// we copy the original list so as not to change it
		this.command = new ArrayList<string>(ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(command, "No process shell command(s)"));
		this.cmdValue = GenericUtils.Join<string>(command, ' ');
	}

	public virtual ServerSession GetServerSession() {
		return session;
	}

	public virtual void SetSession(ServerSession session) {
		this.session = Objects.RequireNonNull<ServerSession>(session, "No server session");
		ValidateUtils.CheckTrue(process == null, "Session set after process started");
	}

	public virtual ChannelSession GetServerChannelSession() {
		return channelSession;
	}

	public virtual void Start(ChannelSession channel, Environment env) {
		this.channelSession = channel;
		Map<string, string> varsMap = ResolveShellEnvironment(env.GetEnv());
		for (int i = 0; i < command.Size(); i++) {
			string cmd = command.Get(i);
			if ("$USER".Equals(cmd)) {
				cmd = varsMap.Get("USER");
				command.Set(i, cmd);
				cmdValue = GenericUtils.Join<string>(command, ' ');
			}
		}
		ProcessBuilder builder = new ProcessBuilder(command);
		if (MapEntryUtils.Size(varsMap) > 0) {
			try {
				Map<string, string> procEnv = builder.Environment();
				procEnv.PutAll(varsMap);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Warn("start({}) - Failed ({}) to set environment for command={}: {}", channel, e.GetType().GetSimpleName(), cmdValue, e.Message, e);
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("start({}): command='{}', env={}", channel, builder.Command(), builder.Environment());
		}
		process = builder.Start();
		Map<PtyMode, int?> modes = ResolveShellTtyOptions(env.GetPtyModes());
		@out = new TtyFilterInputStream(process.GetInputStream(), modes);
		err = new TtyFilterInputStream(process.GetErrorStream(), modes);
		@in = new TtyFilterOutputStream(process.GetOutputStream(), modes);
	}

	protected internal virtual Map<string, string> ResolveShellEnvironment(Map<string, string> env) {
		return env;
	}

	// for some reason these modes provide best results BOTH with Linux SSH client and PUTTY
	protected internal virtual Map<PtyMode, int?> ResolveShellTtyOptions(Map<PtyMode, int?> modes) {
		if (PuttyRequestHandler.IsPuttyClient(GetServerSession())) {
			return PuttyRequestHandler.ResolveShellTtyOptions(modes);
		}
		else {
			return modes;
		}
	}

	public virtual OutputStream GetInputStream() {
		return @in;
	}

	public virtual InputStream GetOutputStream() {
		return @out;
	}

	public virtual InputStream GetErrorStream() {
		return err;
	}

	public virtual bool IsAlive() {
		return process.IsAlive();
	}

	public virtual int ExitValue() {
		if (IsAlive()) {
			try {
				return process.WaitFor();
			}
			catch (System.Threading.ThreadInterruptedException e) {
				throw new System.InvalidOperationException(Throwables.TextOf(e), e);
			}
		}
		return process.ExitValue();
	}

	public virtual void Destroy(ChannelSession channel) {
		// NOTE !!! DO NOT NULL-IFY THE PROCESS SINCE "exitValue" is called subsequently
		bool debugEnabled = log.IsDebugEnabled();
		if (process != null) {
			if (debugEnabled) {
				log.Debug("destroy({}) Destroy process for '{}'", channel, cmdValue);
			}
			process.Destroy();
		}
		System.IO.IOException e = IoUtils.CloseQuietly(GetInputStream(), GetOutputStream(), GetErrorStream());
		if (e != null) {
			Debug("destroy({}) {} while destroy streams of '{}': {}", channel, e.GetType().GetSimpleName(), this, e.Message, e);
		}
	}

	public override string ToString() {
		return GenericUtils.IsEmpty(Strings.Chars(cmdValue)) ? base.ToString() : cmdValue;
	}
}
