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
namespace SshdSharp.Common.Session;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ConnectionServiceRequestHandler : global::SshdSharp.Common.Channel.RequestHandler<ConnectionService> {
	// required because of generics issues
	public static readonly Function<ConnectionServiceRequestHandler, global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> SVC2HNDLR = GenericUtils.Downcast<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>, ConnectionServiceRequestHandler>();
}

public sealed class ConnectionServiceRequestHandlerLambda(System.Func<ConnectionService, string, bool, Buffer, global::SshdSharp.Common.Channel.RequestHandler.Result> body) : ConnectionServiceRequestHandler {
	public global::SshdSharp.Common.Channel.RequestHandler.Result Process(ConnectionService a0, string a1, bool a2, Buffer a3) {
		return body(a0, a1, a2, a3);
	}
}
