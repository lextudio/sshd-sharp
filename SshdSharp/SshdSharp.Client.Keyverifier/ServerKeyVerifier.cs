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
using ClientSession = SshdSharp.Client.Session.ClientSession;

/*
 * The <code>ServerKeyVerifier</code> is used on the client side to authenticate the key provided by the server.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ServerKeyVerifier {
	/*
	 * Verify that the server key provided is really the one of the host.
	 *
	 * @param  clientSession the current {@link ClientSession}
	 * @param  remoteAddress the host's {@link SocketAddress}
	 * @param  serverKey     the presented server {@link PublicKey}
	 * @return               <code>true</code> if the key is accepted for the host
	 */
	bool VerifyServerKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey);
}

public sealed class ServerKeyVerifierLambda(System.Func<ClientSession, SocketAddress, PublicKey, bool> body) : ServerKeyVerifier {
	public bool VerifyServerKey(ClientSession a0, SocketAddress a1, PublicKey a2) {
		return body(a0, a1, a2);
	}
}
