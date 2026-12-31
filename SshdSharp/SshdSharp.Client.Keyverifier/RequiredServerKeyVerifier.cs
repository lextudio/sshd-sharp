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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

/// <summary>A ServerKeyVerifier that accepts one server key (specified in the constructor)</summary>
public class RequiredServerKeyVerifier : AbstractLoggingBean, IServerKeyVerifier {
	private readonly PublicKey requiredKey;

	public RequiredServerKeyVerifier(PublicKey requiredKey) {
		this.requiredKey = requiredKey;
	}

	public PublicKey RequiredKey => requiredKey;

	public virtual bool VerifyServerKey(IClientSession sshClientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		bool sameKey = KeyUtils.CompareKeys(requiredKey, serverKey);
		if (!sameKey) {
			PublicKey req = (requiredKey is IOpenSshCertificate) ? ((IOpenSshCertificate)requiredKey).CaPubKey : requiredKey;
			PublicKey srv = (serverKey is IOpenSshCertificate) ? ((IOpenSshCertificate)serverKey).CaPubKey : serverKey;
			sameKey = KeyUtils.CompareKeys(req, srv);
		}
		if (sameKey) {
			if (log.IsDebugEnabled()) {
				log.Debug("Server at {} presented expected key: {}", remoteAddress, BufferUtils.ToHex(serverKey.GetEncoded()));
			}
			return true;
		}
		else {
			log.Error("Server at {} presented wrong key: {}", remoteAddress, BufferUtils.ToHex(serverKey.GetEncoded()));
			return false;
		}
	}
}
