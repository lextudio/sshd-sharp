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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using SessionContextHolder = SshdSharp.Common.Session.SessionContextHolder;

/*
 * Iterates over several {@link KeyIdentityProvider}-s exhausting their keys one by one (lazily).
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class MultiKeyIdentityIterator : Iterator<KeyPair>, SessionContextHolder {
	protected internal Iterator<KeyPair> currentProvider;

	protected internal bool finished;

	private readonly global::SshdSharp.Common.Session.SessionContext sessionContext;

	private readonly Iterator<KeyIdentityProvider> providers;

	public MultiKeyIdentityIterator(global::SshdSharp.Common.Session.SessionContext session, Iterable<KeyIdentityProvider> providers) {
		this.providers = (providers == null) ? null : providers.Iterator();
		this.sessionContext = session;
	}

	public virtual Iterator<KeyIdentityProvider> Providers => providers;

	public virtual global::SshdSharp.Common.Session.SessionContext SessionContext => sessionContext;

	public virtual bool HasNext() {
		if (finished) {
			return false;
		}
		Iterator<KeyIdentityProvider> provs = Providers;
		if (provs == null) {
			finished = true;
			return false;
		}
		if ((currentProvider != null) && currentProvider.HasNext()) {
			return true;
		}
		global::SshdSharp.Common.Session.SessionContext session = SessionContext;
		while (provs.HasNext()) {
			KeyIdentityProvider p = provs.Next();
			Iterable<KeyPair> keys;
			try {
				keys = (p == null) ? null : p.LoadKeys(session);
			}
			catch (System.IO.IOException e) {
				throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
			}
			catch (GeneralSecurityException e) {
				throw new System.ArgumentException("Unexpected " + e.GetType().GetSimpleName() + ")" + " keys loading exception: " + e.Message, e);
			}
			currentProvider = (keys == null) ? null : keys.Iterator();
			if ((currentProvider != null) && currentProvider.HasNext()) {
				return true;
			}
		}
		// exhausted all providers
		finished = false;
		return false;
	}

	public virtual KeyPair Next() {
		if (finished) {
			throw new NoSuchElementException("All identities have been exhausted");
		}
		if (currentProvider == null) {
			throw new System.InvalidOperationException("'next()' called without asking 'hasNext()'");
		}
		return currentProvider.Next();
	}
}
