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
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ServerSession = SshdSharp.Server.Session.ServerSession;

/*
 * Caches the result per session - compensates for {@code OpenSSH} behavior where it sends 2 requests with the same key
 * (see {@code SSHD-300}).
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class CachingPublicKeyAuthenticator : AbstractLoggingBean, PublickeyAuthenticator {
	/*
	 * The {@link org.apache.sshd.common.AttributeRepository.AttributeKey AttributeKey} used to store the cached
	 * authentication results on the session instance
	 */
	public static readonly AttributeRepository.AttributeKey<Map<PublicKey, bool?>> CACHE_ATTRIBUTE = new AttributeRepository.AttributeKey<Map<PublicKey, bool?>>();

	protected internal readonly PublickeyAuthenticator authenticator;

	public CachingPublicKeyAuthenticator(PublickeyAuthenticator authenticator) {
		this.authenticator = Objects.RequireNonNull<PublickeyAuthenticator>(authenticator, "No delegate authenticator");
	}

	public virtual bool Authenticate(string username, PublicKey key, ServerSession session) {
		if (key is OpenSshCertificate) {
			return QueryDelegate(username, key, session);
		}
		Map<PublicKey, bool?> map = ResolveCachedResults(username, key, session);
		PublicKey mapKey = new CachingPublicKeyAuthenticator.PublicKeyWithUser(username, key);
		bool? result = map.Get(mapKey);
		if (result == null) {
			result = QueryDelegate(username, key, session);
			if (log.IsDebugEnabled()) {
				log.Debug("authenticate({}@{}) cache result={} for {} key={}", username, session, result, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
			}
			map.Put(mapKey, result);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug("authenticate({}@{}) use cached result={} for {} key={}", username, session, result, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
		}
		return result.Value;
	}

	protected internal virtual bool QueryDelegate(string username, PublicKey key, ServerSession session) {
		try {
			return authenticator.Authenticate(username, key, session);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("authenticate({}@{}) failed ({}) to consult delegate for {} key={}: {}", username, session, e.GetType().GetSimpleName(), KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key), e.Message, e);
			throw new RuntimeSshException(e);
		}
	}

	protected internal virtual Map<PublicKey, bool?> ResolveCachedResults(string username, PublicKey key, ServerSession session) {
		return session.ComputeAttributeIfAbsent<Map<PublicKey, bool?>>(CACHE_ATTRIBUTE, new FunctionLambda<AttributeRepository.AttributeKey<Map<PublicKey, bool?>>, Map<PublicKey, bool?>>((attr) => new ConcurrentHashMap<PublicKey, bool?>()));
	}

	internal class PublicKeyWithUser : PublicKey {
		internal readonly string username;

		internal readonly PublicKey key;

		internal PublicKeyWithUser(string username, PublicKey key) {
			this.username = username;
			this.key = key;
		}

		public virtual string GetAlgorithm() {
			return key.GetAlgorithm();
		}

		public virtual string GetFormat() {
			return key.GetFormat();
		}

		public virtual byte[] GetEncoded() {
			return key.GetEncoded();
		}

		public override int GetHashCode() {
			return Objects.Hash(key, username);
		}

		public override bool Equals(object obj) {
			if ((object)this == (object)obj) {
				return true;
			}
			if (obj == null || this.GetType() != obj.GetType()) {
				return false;
			}
			CachingPublicKeyAuthenticator.PublicKeyWithUser other = (CachingPublicKeyAuthenticator.PublicKeyWithUser)obj;
			return Objects.Equals(username, other.username) && KeyUtils.CompareKeys(key, other.key);
		}
	}
}
