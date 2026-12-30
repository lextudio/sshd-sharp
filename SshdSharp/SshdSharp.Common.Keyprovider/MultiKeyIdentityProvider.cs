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
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Aggregates several {@link KeyIdentityProvider}-s into a single logical one that (lazily) exposes the keys from each
 * aggregated provider
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class MultiKeyIdentityProvider : KeyIdentityProvider {
	protected internal readonly Iterable<KeyIdentityProvider> providers;

	public MultiKeyIdentityProvider(Iterable<KeyIdentityProvider> providers) {
		this.providers = providers;
	}

	public virtual Iterable<KeyIdentityProvider> GetProviders() {
		return providers == null ? new IterableLambda<KeyIdentityProvider>(() => Collections.EmptyIterator<KeyIdentityProvider>()) : providers;
	}

	internal sealed class Iterable_1 : Iterable<KeyPair> {
		internal Iterable_1(MultiKeyIdentityProvider outer_, SessionContext val_session) {
			this.outer_ = outer_;
			this.val_session = val_session;
		}

		public global::Sharpen.Iterator<KeyPair> Iterator() {
			return (outer_.providers == null) ? Collections.EmptyIterator<KeyPair>() : new MultiKeyIdentityIterator(val_session, outer_.providers);
		}

		public override string ToString() {
			return (typeof(Iterable<object>)).GetSimpleName() + "[" + (typeof(MultiKeyIdentityProvider)).GetSimpleName() + "]";
		}

		internal readonly SessionContext val_session;

		internal readonly MultiKeyIdentityProvider outer_;
	}

	public virtual Iterable<KeyPair> LoadKeys(SessionContext session) {
		return new Iterable_1(this, session);
	}
}
