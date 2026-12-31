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
namespace SshdSharp.Client.Keyverifier;

using Sharpen;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using KnownHostEntry = SshdSharp.Client.Config.Hosts.KnownHostEntry;

[Sharpen.JavaName("ModifiedServerKeyAcceptor")]
public interface IModifiedServerKeyAcceptor {
	/// <summary>Invoked when a matching known host key was found but it does not match the presented one.</summary>
	/// <param name="clientSession">The <see cref="IClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="entry">Any original <see cref="KnownHostEntry"/> whose key did not match</param>
	/// <param name="expected">Any expected server <c>PublicKey</c></param>
	/// <param name="actual">The presented server <c>PublicKey</c></param>
	/// <returns><c>true</c> if accept the server key anyway</returns>
	/// <exception cref="System.Exception">if cannot process the request - equivalent to <c>false</c> return value</exception>
	bool AcceptModifiedServerKey(IClientSession clientSession, SocketAddress remoteAddress, KnownHostEntry entry, PublicKey expected, PublicKey actual);
}

public sealed class ModifiedServerKeyAcceptorLambda(System.Func<IClientSession, SocketAddress, KnownHostEntry, PublicKey, PublicKey, bool> body) : IModifiedServerKeyAcceptor {
	public bool AcceptModifiedServerKey(IClientSession a0, SocketAddress a1, KnownHostEntry a2, PublicKey a3, PublicKey a4) {
		return body(a0, a1, a2, a3, a4);
	}
}
