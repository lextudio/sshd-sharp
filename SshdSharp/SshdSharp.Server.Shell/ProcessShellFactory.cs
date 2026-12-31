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
using Command = SshdSharp.Server.Command.Command;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// A <see cref="global::SshdSharp.Common.Factory{T}"/> of <see cref="Command"/> that will create a new process executing the given command in an OS shell.
/// </summary>
/// <remarks>
/// <para>
/// Caveat: Apache MINA SSHD does not provide privilege separation, and SSH users are by default
/// not tied to OS users. The OS shell will run as the same OS user the process using Apache MINA SSHD runs. The
/// shell will have the same access rights as the Apache MINA SSHD server process itself.
/// </para>
/// <para>
/// It is in general not recommended to use this class as is in a production server.
/// </para>
/// </remarks>
public class ProcessShellFactory : AbstractLoggingBean, ShellFactory {
	private string command;

	private List<string> elements;

	public ProcessShellFactory() {
		command = "";
		elements = Collections.EmptyList<string>();
	}

	public ProcessShellFactory(string command, params string[] elements) : this(command, GenericUtils.IsEmpty<string>(elements) ? Collections.EmptyList<string>() : Arrays.AsList<string>(elements)) {
	}

	public ProcessShellFactory(string command, List<string> elements) {
		this.command = ValidateUtils.CheckNotNullAndNotEmpty(command, "No command");
		this.elements = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(elements, "No parsed elements");
	}

	/// <summary>The original unparsed raw command</summary>
	/// <value>The original unparsed raw command</value>
	public virtual string Command => command;

	/// <summary>The parsed command elements</summary>
	/// <value>The parsed command elements</value>
	public virtual List<string> Elements => elements;

	public virtual void SetCommand(string command, params string[] elements) {
		SetCommand(command, GenericUtils.IsEmpty<string>(elements) ? Collections.EmptyList<string>() : Arrays.AsList<string>(elements));
	}

	public virtual void SetCommand(string command, List<string> elements) {
		this.command = ValidateUtils.CheckNotNullAndNotEmpty(command, "No command");
		this.elements = ValidateUtils.CheckNotNullAndNotEmpty<string, List<string>>(elements, "No parsed elements");
	}

	public virtual global::SshdSharp.Server.Command.Command CreateShell(ChannelSession channel) {
		InvertedShell shell = CreateInvertedShell(channel);
		return new InvertedShellWrapper(shell);
	}

	protected internal virtual InvertedShell CreateInvertedShell(ChannelSession channel) {
		return new ProcessShell(ResolveEffectiveCommand(channel, Command, Elements));
	}

	/// <summary>
	/// Determines the shell command to run. On Windows <c>cmd.exe /C</c> is used; on other systems <c>/bin/sh -c</c>.
	/// </summary>
	/// <param name="channel"><see cref="ChannelSession"/> the shell will be executed in</param>
	/// <param name="rawCommand">the shell command passed</param>
	/// <param name="parsedElements">legacy; unused</param>
	/// <returns>a list containing the full command to run to execute the given <c>rawCommand</c></returns>
	protected internal virtual List<string> ResolveEffectiveCommand(ChannelSession channel, string rawCommand, List<string> parsedElements) {
		ValidateUtils.CheckNotNullAndNotEmpty(rawCommand, "No command");
		if (OsUtils.IsWin32()) {
			return Arrays.AsList<string>(OsUtils.WINDOWS_SHELL_COMMAND_NAME, "/C", rawCommand);
		}
		return Arrays.AsList<string>(OsUtils.LINUX_SHELL_COMMAND_NAME, "-c", rawCommand);
	}
}
