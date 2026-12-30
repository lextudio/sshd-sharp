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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using ConnectionServiceRequestHandler = SshdSharp.Common.Session.ConnectionServiceRequestHandler;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractConnectionServiceRequestHandler : AbstractLoggingBean, ConnectionServiceRequestHandler {
	protected internal AbstractConnectionServiceRequestHandler() {
	}

	public virtual global::SshdSharp.Common.Channel.RequestHandler.Result Process(ConnectionService connectionService, string request, bool wantReply, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("process({}) request={}, want-reply={}", connectionService, request, wantReply);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Unsupported;
	}
}
