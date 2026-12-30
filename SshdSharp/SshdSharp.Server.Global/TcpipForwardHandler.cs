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
using Forwarder = SshdSharp.Common.Forward.Forwarder;
using Int2IntFunction = SshdSharp.Common.Util.Functors.Int2IntFunction;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/*
 * Handler for &quot;tcpip-forward&quot; global request.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc4254#section-7">RFC4254 section 7</A>
 */
public class TcpipForwardHandler : AbstractConnectionServiceRequestHandler {
	public const string REQUEST = "tcpip-forward";

	/*
	 * Default growth factor function used to resize response buffers
	 */
	public static readonly IntUnaryOperator RESPONSE_BUFFER_GROWTH_FACTOR = Int2IntFunction.Add(Byte.SIZE);

	public static readonly TcpipForwardHandler INSTANCE = new TcpipForwardHandler();

	public TcpipForwardHandler() {
	}

	public override global::SshdSharp.Common.Channel.RequestHandler.Result Process(ConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		if (!REQUEST.Equals(request)) {
			return base.Process(connectionService, request, wantReply, buffer);
		}
		string address = buffer.GetString();
		int port = buffer.GetInt();
		SshdSocketAddress socketAddress = new SshdSocketAddress(address, port);
		Forwarder forwarder = Objects.RequireNonNull<Forwarder>(connectionService.GetForwarder(), "No TCP/IP forwarder");
		SshdSocketAddress bound = forwarder.LocalPortForwardingRequested(socketAddress);
		if (log.IsDebugEnabled()) {
			log.Debug("process({})[{}][want-reply-{}] {} => {}", connectionService, request, wantReply, socketAddress, bound);
		}
		if (bound == null) {
			return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
		}
		port = bound.GetPort();
		if (wantReply) {
			Session session = connectionService.GetSession();
			buffer = session.CreateBuffer(SshConstants.SSH_MSG_REQUEST_SUCCESS, Integer.BYTES);
			buffer.PutUInt(port);
			session.WritePacket(buffer);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Replied;
	}
}
