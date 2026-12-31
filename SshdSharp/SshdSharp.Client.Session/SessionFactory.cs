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
using IClientFactoryManager = SshdSharp.Client.IClientFactoryManager;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using SshClient = SshdSharp.Client.SshClient;

/// <summary>
/// A factory of client sessions. This class can be used as a way to customize the creation of client sessions.
/// </summary>
/// <seealso cref="SshClient.SessionFactory"/>
public class SessionFactory : global::SshdSharp.Common.Session.Helpers.AbstractSessionFactory<IClientFactoryManager, ClientSessionImpl> {
	public SessionFactory(IClientFactoryManager client) : base(client) {
	}

	public IClientFactoryManager Client => FactoryManager;

	protected internal override ClientSessionImpl DoCreateSession(IIoSession ioSession) {
		return new ClientSessionImpl(Client, ioSession);
	}
}
