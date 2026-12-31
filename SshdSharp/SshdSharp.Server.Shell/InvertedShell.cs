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
using CommandLifecycle = SshdSharp.Server.Command.CommandLifecycle;
using ServerChannelSessionHolder = SshdSharp.Server.Channel.ServerChannelSessionHolder;
using ServerSessionAware = SshdSharp.Server.Session.ServerSessionAware;
using ServerSessionHolder = SshdSharp.Server.Session.ServerSessionHolder;

/// <summary>
/// This shell have inverted streams, such as the one obtained when launching a new <c>Process</c> from java. This
/// interface is meant to be used with <see cref="InvertedShellWrapper"/> class as an implementation of
/// <see cref="global::SshdSharp.Common.Factory{T}"/>.
/// </summary>
public interface InvertedShell : global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Server.Session.ServerSession>, ServerSessionHolder, ServerChannelSessionHolder, CommandLifecycle, ServerSessionAware {
	global::SshdSharp.Server.Session.ServerSession Session => ServerSession;

	/// <summary>
	/// Returns the output stream used to feed the shell. This method is called after the shell has been started.
	/// </summary>
	/// <value>The <c>OutputStream</c> used to feed the shell</value>
	global::Sharpen.OutputStream InputStream { get; }

	/// <summary>The <c>InputStream</c> representing the output stream of the shell</summary>
	/// <value>The <c>InputStream</c> representing the output stream of the shell</value>
	global::Sharpen.InputStream OutputStream { get; }

	/// <summary>The <c>InputStream</c> representing the error stream of the shell</summary>
	/// <value>The <c>InputStream</c> representing the error stream of the shell</value>
	global::Sharpen.InputStream ErrorStream { get; }

	/// <summary>Check if the underlying shell is still alive</summary>
	/// <value><c>true</c> if alive</value>
	bool IsAlive { get; }

	/// <summary>
	/// Retrieve the exit value of the shell. This method must only be called when the shell is not alive anymore.
	/// </summary>
	/// <returns>the exit value of the shell</returns>
	int ExitValue();

	global::SshdSharp.Server.Session.ServerSession global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Server.Session.ServerSession>.Session => Session;
}
