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
namespace SshdSharp.Server.Global;

using Sharpen;
using AbstractConnectionServiceRequestHandler = SshdSharp.Common.Session.Helpers.AbstractConnectionServiceRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;

/*
 * Handler for &quot;no-more-sessions@xxx&quot; global request.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH protocol section 2.2</A>
 */
public class NoMoreSessionsHandler : AbstractConnectionServiceRequestHandler {
	public static readonly NoMoreSessionsHandler INSTANCE = new NoMoreSessionsHandler();

	public NoMoreSessionsHandler() {
	}

	public override global::SshdSharp.Common.Channel.RequestHandler.Result Process(ConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		if (request.StartsWithOrdinal("no-more-sessions@")) {
			connectionService.SetAllowMoreSessions(false);
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		else {
			return base.Process(connectionService, request, wantReply, buffer);
		}
	}
}
