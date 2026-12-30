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
using IoSession = SshdSharp.Common.Io.IoSession;
using ServerFactoryManager = SshdSharp.Server.ServerFactoryManager;

/*
 * A factory of server sessions. This class can be used as a way to customize the creation of server sessions.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    org.apache.sshd.server.SshServer#setSessionFactory(SessionFactory)
 */
public class SessionFactory : global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<ServerFactoryManager, ServerSessionImpl> {
	public SessionFactory(ServerFactoryManager server) : base(server) {
	}

	public ServerFactoryManager GetServer() {
		return GetFactoryManager();
	}

	protected internal override ServerSessionImpl DoCreateSession(IoSession ioSession) {
		return new ServerSessionImpl(GetServer(), ioSession);
	}
}
