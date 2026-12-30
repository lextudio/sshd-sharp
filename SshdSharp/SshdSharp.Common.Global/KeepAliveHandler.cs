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
namespace SshdSharp.Common.Global;

using Sharpen;
using AbstractConnectionServiceRequestHandler = SshdSharp.Common.Session.Helpers.AbstractConnectionServiceRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * Handler for &quot;keepalive@xxx&quot; global request.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KeepAliveHandler : AbstractConnectionServiceRequestHandler {
	public static readonly KeepAliveHandler INSTANCE = new KeepAliveHandler();

	public KeepAliveHandler() {
	}

	public override global::SshdSharp.Common.Channel.RequestHandler.Result Process(ConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		// some clients use different strings - e.g., keep-alive@bitvise.com, keepalive@putty.projects.tartarus.org
		if ((!request.StartsWithOrdinal("keepalive@")) && (!request.StartsWithOrdinal("keep-alive@"))) {
			return base.Process(connectionService, request, wantReply, buffer);
		}
		if (wantReply) {
			Session session = connectionService.GetSession();
			buffer = session.CreateBuffer(SshConstants.SSH_MSG_REQUEST_SUCCESS, Integer.BYTES);
			session.WritePacket(buffer);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Replied;
	}
}
