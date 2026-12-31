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

/*
 * This shell have inverted streams, such as the one obtained when launching a new {@link Process} from java. This
 * interface is meant to be used with {@link InvertedShellWrapper} class as an implementation of
 * {@link org.apache.sshd.common.Factory}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface InvertedShell : global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Server.Session.ServerSession>, ServerSessionHolder, ServerChannelSessionHolder, CommandLifecycle, ServerSessionAware {
	global::SshdSharp.Server.Session.ServerSession Session => ServerSession;

	/*
	 * Returns the output stream used to feed the shell. This method is called after the shell has been started.
	 *
	 * @return The {@link OutputStream} used to feed the shell
	 */
	global::Sharpen.OutputStream InputStream { get; }

	/*
	 * @return The {@link InputStream} representing the output stream of the shell
	 */
	global::Sharpen.InputStream OutputStream { get; }

	/*
	 * @return The {@link InputStream} representing the error stream of the shell
	 */
	global::Sharpen.InputStream ErrorStream { get; }

	/*
	 * Check if the underlying shell is still alive
	 *
	 * @return {@code true} if alive
	 */
	bool IsAlive { get; }

	/*
	 * Retrieve the exit value of the shell. This method must only be called when the shell is not alive anymore.
	 *
	 * @return the exit value of the shell
	 */
	int ExitValue();

	global::SshdSharp.Server.Session.ServerSession global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Server.Session.ServerSession>.Session => Session;
}
