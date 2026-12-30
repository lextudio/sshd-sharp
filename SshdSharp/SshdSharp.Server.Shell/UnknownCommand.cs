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
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using Command = SshdSharp.Server.Command.Command;
using Environment = SshdSharp.Server.Environment;
using ExitCallback = SshdSharp.Server.ExitCallback;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Implementation of an unknown command that can be returned by <code>CommandFactory</code> when the command is not
 * known, as it is supposed to always return a valid <code>Command</code> object.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UnknownCommand : Command, Runnable {
	private readonly string command;

	private readonly string message;

	private InputStream @in;

	private OutputStream @out;

	private OutputStream err;

	private ExitCallback callback;

	public UnknownCommand(string command) {
		this.command = ValidateUtils.CheckNotNullAndNotEmpty(command, "No command");
		this.message = "Unknown command: " + command;
	}

	public virtual string GetCommand() {
		return command;
	}

	public virtual string GetMessage() {
		return message;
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

	public virtual void SetExitCallback(ExitCallback callback) {
		this.callback = callback;
	}

	public virtual void Run() {
		string errorMessage = GetMessage();
		try {
			try {
				err.Write(errorMessage.GetBytes(StandardCharsets.UTF_8));
				err.Write('\n');
			}
			finally {
				err.Flush();
			}
		}
		catch (System.IO.IOException e) {
			// ignored
		}
		if (callback != null) {
			callback.OnExit(1, errorMessage);
		}
	}

	public virtual void Start(ChannelSession channel, Environment env) {
		Thread thread = new Thread(this);
		thread.SetDaemon(true);
		thread.Start();
	}

	public virtual void Destroy(ChannelSession channel) {
		// ignored
	}

	public override int GetHashCode() {
		return Objects.HashCode(GetCommand());
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)obj == (object)this) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		return Objects.Equals(this.GetCommand(), ((UnknownCommand)obj).GetCommand());
	}

	public override string ToString() {
		return GetMessage();
	}
}
