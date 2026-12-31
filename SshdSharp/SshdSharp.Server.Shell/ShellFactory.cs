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
using ICommand = SshdSharp.Server.Command.ICommand;

/// <summary>Shell(s) are executed on the server side when a &quot;shell&quot; channel is established</summary>
[Sharpen.JavaName("ShellFactory")]
public interface IShellFactory {
	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <returns>The <see cref="ICommand"/> representing the shell to be executed</returns>
	/// <exception cref="System.IO.IOException">If failed to create the shell</exception>
	ICommand CreateShell(ChannelSession channel);
}

public sealed class ShellFactoryLambda(System.Func<ChannelSession, ICommand> body) : IShellFactory {
	public ICommand CreateShell(ChannelSession a0) {
		return body(a0);
	}
}
