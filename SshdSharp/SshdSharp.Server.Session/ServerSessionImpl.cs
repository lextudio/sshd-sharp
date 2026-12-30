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
namespace SshdSharp.Server.Session;

using Sharpen;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoSession = SshdSharp.Common.Io.IoSession;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;

/*
 * The default implementation for a {@link ServerSession}
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ServerSessionImpl : AbstractServerSession {
	public ServerSessionImpl(ServerFactoryManager server, IoSession ioSession) : base(server, ioSession) {
	}

	public override void Start() {
		string headerConfig = CoreModuleProperties.SERVER_EXTRA_IDENTIFICATION_LINES.GetOrNull(this);
		string[] headers = GenericUtils.Split(headerConfig, CoreModuleProperties.SERVER_EXTRA_IDENT_LINES_SEPARATOR);
		// We intentionally create a modifiable array so as to allow users to
		// modify it via SessionListener or ReservedSessionMessagesHandler
		List<string> extraLines = GenericUtils.IsEmpty<string>(headers) ? new ArrayList<string>() : new ArrayList<string>(Arrays.AsList<string>(headers));
		SendServerIdentification(extraLines);
	}
}
