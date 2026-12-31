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
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IForwarder = SshdSharp.Common.Forward.IForwarder;
using ISession = SshdSharp.Common.Session.ISession;
using Int2IntFunction = SshdSharp.Common.Util.Functors.Int2IntFunction;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>Handler for &quot;cancel-tcpip-forward&quot; global request.</summary>
public class CancelTcpipForwardHandler : AbstractConnectionServiceRequestHandler {
	[Sharpen.JavaName("REQUEST")] public const string Request = "cancel-tcpip-forward";

	/// <summary>Default growth factor function used to resize response buffers</summary>
	[Sharpen.JavaName("RESPONSE_BUFFER_GROWTH_FACTOR")] public static readonly IntUnaryOperator ResponseBufferGrowthFactor = Int2IntFunction.Add(Byte.SIZE);

	[Sharpen.JavaName("INSTANCE")] public static readonly CancelTcpipForwardHandler Instance = new CancelTcpipForwardHandler();

	public CancelTcpipForwardHandler() {
	}

	public override global::SshdSharp.Common.Channel.IRequestHandler.Result Process(IConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		if (!Request.Equals(request)) {
			return base.Process(connectionService, request, wantReply, buffer);
		}
		string address = buffer.GetString();
		int port = buffer.GetInt();
		SshdSocketAddress socketAddress = new SshdSocketAddress(address, port);
		if (log.IsDebugEnabled()) {
			log.Debug("process({})[{}] {} reply={}", connectionService, request, socketAddress, wantReply);
		}
		IForwarder forwarder = Objects.RequireNonNull<IForwarder>(connectionService.Forwarder, "No TCP/IP forwarder");
		forwarder.LocalPortForwardingCancelled(socketAddress);
		if (wantReply) {
			ISession session = connectionService.Session;
			buffer = session.CreateBuffer(SshConstants.SshMsgRequestSuccess, Integer.BYTES);
			buffer.PutUInt(port);
			session.WritePacket(buffer);
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied;
	}
}
