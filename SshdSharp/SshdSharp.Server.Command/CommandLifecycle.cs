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
using IEnvironment = SshdSharp.Server.IEnvironment;

[Sharpen.JavaName("CommandLifecycle")]
public interface ICommandLifecycle {
	/// <summary>
	/// Starts the command execution. All streams must have been set before calling this method. The command
	/// should implement <c>java.lang.Runnable</c>, and this method should spawn a new thread like:
	/// </summary>
	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <param name="env">The <see cref="IEnvironment"/></param>
	/// <exception cref="System.IO.IOException">If failed to start</exception>
	/// <remarks>
	/// <code>
	/// Thread(this).start();
	/// </code>
	/// </remarks>
	void Start(ChannelSession channel, IEnvironment env);

	/// <summary>
	/// This method is called by the SSH server to destroy the command because the client has disconnected somehow.
	/// </summary>
	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <exception cref="System.Exception">if failed to destroy</exception>
	void Destroy(ChannelSession channel);
}
