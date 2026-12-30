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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

/*
 * Returns the same constant answer {@code true/false} regardless
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class StaticServerKeyVerifier : AbstractLoggingBean, ServerKeyVerifier {
	private readonly bool acceptance;

	protected internal StaticServerKeyVerifier(bool acceptance) {
		this.acceptance = acceptance;
	}

	public bool IsAccepted() {
		return acceptance;
	}

	public bool VerifyServerKey(ClientSession sshClientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		bool accepted = IsAccepted();
		if (accepted) {
			HandleAcceptance(sshClientSession, remoteAddress, serverKey);
		}
		else {
			HandleRejection(sshClientSession, remoteAddress, serverKey);
		}
		return accepted;
	}

	protected internal virtual void HandleAcceptance(ClientSession sshClientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		// accepting without really checking is dangerous, thus the warning
		log.Warn("Server at {} presented unverified {} key: {}", remoteAddress, (serverKey == null) ? null : serverKey.GetAlgorithm(), KeyUtils.GetFingerPrint(serverKey));
	}

	protected internal virtual void HandleRejection(ClientSession sshClientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		if (log.IsDebugEnabled()) {
			log.Debug("Reject server {} unverified {} key: {}", remoteAddress, (serverKey == null) ? null : serverKey.GetAlgorithm(), KeyUtils.GetFingerPrint(serverKey));
		}
	}
}
