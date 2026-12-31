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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;

/// <summary>Checks against a <c>Collection</c> of <c>PublicKey</c>s</summary>
public class KeySetPublickeyAuthenticator : AbstractLoggingBean, IPublickeyAuthenticator {
	private readonly Collection<PublicKey> keySet;

	private readonly object id;

	public KeySetPublickeyAuthenticator(object id, Collection<PublicKey> keySet) {
		this.id = id;
		this.keySet = (keySet == null) ? Collections.EmptyList<PublicKey>() : keySet;
	}

	/// <summary>Some kind of mnemonic identifier for the authenticator - used also in <c>toString()</c></summary>
	/// <value>Some kind of mnemonic identifier for the authenticator - used also in <c>toString()</c></value>
	public virtual object Id => id;

	public Collection<PublicKey> KeySet => keySet;

	public virtual bool Authenticate(string username, PublicKey key, IServerSession session) {
		return Authenticate(username, key, session, KeySet);
	}

	public virtual bool Authenticate<T0_>(string username, PublicKey key, IServerSession session, Collection<T0_> keys) where T0_ : class, PublicKey {
		if (GenericUtils.IsEmpty(keys)) {
			if (log.IsDebugEnabled()) {
				log.Debug("authenticate({})[{}] no keys", username, session);
			}
			return false;
		}
		PublicKey matchKey = KeyUtils.FindMatchingKey(key, keys);
		bool matchFound = matchKey != null;
		if (log.IsDebugEnabled()) {
			log.Debug("authenticate({})[{}] match found={}", username, session, matchFound);
		}
		return matchFound;
	}

	public override string ToString() {
		return Objects.ToString(Id);
	}
}
