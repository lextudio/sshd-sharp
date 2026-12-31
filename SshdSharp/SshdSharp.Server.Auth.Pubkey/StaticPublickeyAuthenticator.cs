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
namespace SshdSharp.Server.Auth.Pubkey;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

/// <summary>Returns the same constant result <c>true/false</c> regardless</summary>
public abstract class StaticPublickeyAuthenticator : AbstractLoggingBean, IPublickeyAuthenticator {
	private readonly bool acceptance;

	protected internal StaticPublickeyAuthenticator(bool acceptance) {
		this.acceptance = acceptance;
	}

	public bool IsAccepted => acceptance;

	public bool Authenticate(string username, PublicKey key, IServerSession session) {
		bool accepted = IsAccepted;
		if (accepted) {
			HandleAcceptance(username, key, session);
		}
		return accepted;
	}

	protected internal virtual void HandleAcceptance(string username, PublicKey key, IServerSession session) {
		// accepting without really checking is dangerous, thus the warning
		log.Warn("authenticate({}[{}][{}][{}]: accepted without checking", username, session, (key == null) ? "null" : key.GetAlgorithm(), KeyUtils.GetFingerPrint(key));
	}

	protected internal virtual void HandleRejection(string username, PublicKey key, IServerSession session) {
		if (log.IsDebugEnabled()) {
			log.Debug("authenticate({}[{}][{}][{}]: rejected", username, session, (key == null) ? "null" : key.GetAlgorithm(), KeyUtils.GetFingerPrint(key));
		}
	}
}
