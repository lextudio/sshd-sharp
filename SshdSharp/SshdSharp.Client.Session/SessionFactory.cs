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
namespace SshdSharp.Client.Session;

using Sharpen;
using ClientFactoryManager = SshdSharp.Client.ClientFactoryManager;
using IoSession = SshdSharp.Common.Io.IoSession;

/*
 * A factory of client sessions. This class can be used as a way to customize the creation of client sessions.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    org.apache.sshd.client.SshClient#setSessionFactory(SessionFactory)
 */
public class SessionFactory : global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<ClientFactoryManager, ClientSessionImpl> {
	public SessionFactory(ClientFactoryManager client) : base(client) {
	}

	public ClientFactoryManager GetClient() {
		return GetFactoryManager();
	}

	protected internal override ClientSessionImpl DoCreateSession(IoSession ioSession) {
		return new ClientSessionImpl(GetClient(), ioSession);
	}
}
