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
using OsUtils = SshdSharp.Common.Util.OsUtils;

/*
 * A simplistic interactive shell factory.
 * <p>
 * <b>Caveat:</b> Apache MINA SSHD does <em>not</em> provide privilege separation, and SSH users are by default
 * <em>not</em> tied to OS users. The OS shell will run as the same OS user the process using Apache MINA SSHD runs. The
 * shell will have the same access rights as the Apache MINA SSHD server process itself.
 * </p>
 * <p>
 * It is in general <em>not</em> recommended to use this class as is in a production server.
 * </p>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class InteractiveProcessShellFactory : ProcessShellFactory {
	public static readonly InteractiveProcessShellFactory INSTANCE = new InteractiveProcessShellFactory();

	public InteractiveProcessShellFactory() : base(OsUtils.ResolveDefaultInteractiveShellCommand(), OsUtils.ResolveDefaultInteractiveCommandElements()) {
	}

	protected internal override List<string> ResolveEffectiveCommand(ChannelSession channel, string rawCommand, List<string> parsedElements) {
		return parsedElements;
	}
}
