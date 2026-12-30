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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ClientSessionHolder = SshdSharp.Client.Session.ClientSessionHolder;

/*
 * @param  <I> Type of {@link PublicKeyIdentity} being iterated
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractKeyPairIterator<I> : Iterator<I>, global::SshdSharp.Common.Session.SessionHolder<ClientSession>, ClientSessionHolder where I : PublicKeyIdentity {
	internal readonly ClientSession session;

	protected internal AbstractKeyPairIterator(ClientSession session) {
		this.session = Objects.RequireNonNull<ClientSession>(session, "No session");
	}

	public ClientSession GetClientSession() {
		return session;
	}

	public ClientSession GetSession() {
		return GetClientSession();
	}

	public virtual void Remove() {
		throw new System.NotSupportedException("No removal allowed");
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetClientSession() + "]";
	}

	public abstract bool HasNext();

	public abstract I Next();
}
