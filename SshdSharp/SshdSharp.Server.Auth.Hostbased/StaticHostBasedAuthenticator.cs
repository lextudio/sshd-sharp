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
namespace SshdSharp.Server.Auth.Hostbased;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

public class StaticHostBasedAuthenticator : AbstractLoggingBean, IHostBasedAuthenticator {
	private readonly bool acceptance;

	public StaticHostBasedAuthenticator(bool acceptance) {
		this.acceptance = acceptance;
	}

	public bool IsAccepted => acceptance;

	public bool Authenticate(IServerSession session, string username, PublicKey clientHostKey, string clientHostName, string clientUsername, List<X509Certificate> certificates) {
		bool accepted = IsAccepted;
		if (accepted) {
			HandleAcceptance(session, username, clientHostKey, clientHostName, clientUsername, certificates);
		}
		else {
			HandleRejection(session, username, clientHostKey, clientHostName, clientUsername, certificates);
		}
		return accepted;
	}

	protected internal virtual void HandleAcceptance(IServerSession session, string username, PublicKey clientHostKey, string clientHostName, string clientUsername, List<X509Certificate> certificates) {
		// accepting without really checking is dangerous, thus the warning
		log.Warn("authenticate({}[{}]: accepted without checking {}@{} key={} fingerprint={}", username, session, clientUsername, clientHostName, KeyUtils.GetKeyType(clientHostKey), KeyUtils.GetFingerPrint(clientHostKey));
	}

	protected internal virtual void HandleRejection(IServerSession session, string username, PublicKey clientHostKey, string clientHostName, string clientUsername, List<X509Certificate> certificates) {
		if (log.IsDebugEnabled()) {
			log.Debug("authenticate({}[{}]: rejected {}@{} key={} fingerprint={}", username, session, clientUsername, clientHostName, KeyUtils.GetKeyType(clientHostKey), KeyUtils.GetFingerPrint(clientHostKey));
		}
	}
}
