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
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/// <summary>
/// Commands are executed on the server side when an &quot;exec&quot; channel is requested by the SSH client.
/// </summary>
[Sharpen.JavaName("CommandFactory")]
public interface ICommandFactory {
	/// <summary>
	/// Create a command with the given name. If the command is not known, a dummy command should be returned to allow
	/// the display output to be sent back to the client.
	/// </summary>
	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <param name="command">The command that will be run</param>
	/// <returns>a non <c>null</c> <see cref="ICommand"/> instance</returns>
	/// <exception cref="System.IO.IOException">if failed to create the instance</exception>
	ICommand CreateCommand(ChannelSession channel, string command);

	/// <param name="command">The raw command - ignored if <c>null</c>/empty</param>
	/// <returns>The parsed command elements while stripping quoted arguments</returns>
	public static List<string> Split(string command) {
		int len = GenericUtils.Length(Strings.Chars(command));
		if (len <= 0) {
			return Collections.EmptyList<string>();
		}
		int curPos = command.IndexOfOrdinal(' ');
		if (curPos < 0) {
			return Collections.SingletonList<string>(command);
		}
		int lastPos = 0;
		List<string> elements = new ArrayList<string>();
		for (curPos = 0; curPos < len; curPos++) {
			char ch = command[curPos];
			// delimited element ?
			if (((ch == '\'') || (ch == '"')) && (curPos < (len - 1)) && ((curPos == 0) || (command[curPos - 1] == ' '))) {
				// find matching delimiter
				int nextPos = command.IndexOfOrdinal(ch, curPos + 1);
				if (nextPos <= curPos) {
					continue;
					// if not found assume unquoted
				}
				string elem = command.SubstringTo(curPos + 1, nextPos);
				elements.Add(elem);
				curPos = nextPos;
			}
			else if (ch != ' ') {
				continue;
			}
			else {
				if (lastPos < curPos) {
					string elem = command.SubstringTo(lastPos, curPos);
					elements.Add(elem);
				}
			}
			// skip space and any sequence of them
			for (curPos++; curPos < len; curPos++) {
				ch = command[curPos];
				if (ch != ' ') {
					break;
				}
			}
			lastPos = curPos;
			curPos--;
			// compensate for loop auto-increment
		}
		// any trailing element ?
		if (lastPos < len) {
			string elem = command.Substring(lastPos);
			elements.Add(elem);
		}
		return elements;
	}
}

public sealed class CommandFactoryLambda(System.Func<ChannelSession, string, ICommand> body) : ICommandFactory {
	public ICommand CreateCommand(ChannelSession a0, string a1) {
		return body(a0, a1);
	}
}
