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
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>
/// Aggregates several <see cref="IKeyIdentityProvider"/>-s into a single logical one that (lazily) exposes the keys from each
/// aggregated provider
/// </summary>
public class MultiKeyIdentityProvider : IKeyIdentityProvider {
	protected internal readonly Iterable<IKeyIdentityProvider> providers;

	public MultiKeyIdentityProvider(Iterable<IKeyIdentityProvider> providers) {
		this.providers = providers;
	}

	public virtual Iterable<IKeyIdentityProvider> Providers => providers == null ? new IterableLambda<IKeyIdentityProvider>(() => Collections.EmptyIterator<IKeyIdentityProvider>()) : providers;

	internal sealed class Iterable_1 : Iterable<KeyPair> {
		internal Iterable_1(MultiKeyIdentityProvider outer_, ISessionContext val_session) {
			this.outer_ = outer_;
			this.val_session = val_session;
		}

		public global::Sharpen.Iterator<KeyPair> Iterator() {
			return (outer_.providers == null) ? Collections.EmptyIterator<KeyPair>() : new MultiKeyIdentityIterator(val_session, outer_.providers);
		}

		public override string ToString() {
			return (typeof(Iterable<object>)).GetSimpleName() + "[" + (typeof(MultiKeyIdentityProvider)).GetSimpleName() + "]";
		}

		internal readonly ISessionContext val_session;

		internal readonly MultiKeyIdentityProvider outer_;
	}

	public virtual Iterable<KeyPair> LoadKeys(ISessionContext session) {
		return new Iterable_1(this, session);
	}
}
