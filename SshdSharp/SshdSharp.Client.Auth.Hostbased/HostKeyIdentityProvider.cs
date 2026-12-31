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
namespace SshdSharp.Client.Auth.Hostbased;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("HostKeyIdentityProvider")]
public interface IHostKeyIdentityProvider {
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <returns>
	/// The host keys as a <c>java.util.Map.Entry</c> of key + certificates (which can
	///                                  be <c>null</c>/empty)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to load the keys</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to parse the keys</remarks>
	Iterable<Map.Entry<KeyPair, List<X509Certificate>>> LoadHostKeys(ISessionContext session);

	public static Iterator<Map.Entry<KeyPair, List<X509Certificate>>> IteratorOf(ISessionContext session, IHostKeyIdentityProvider provider) {
		return GenericUtils.IteratorOf<Map.Entry<KeyPair, List<X509Certificate>>>((provider == null) ? null : provider.LoadHostKeys(session));
	}

	public static IHostKeyIdentityProvider Wrap(params KeyPair[] pairs) {
		return IHostKeyIdentityProvider.Wrap(GenericUtils.AsList<KeyPair>(pairs));
	}

	public static IHostKeyIdentityProvider Wrap(Iterable<KeyPair> pairs) {
		return new HostKeyIdentityProviderLambda((session) => GenericUtils.WrapIterable<KeyPair, AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>>(pairs, new FunctionLambda<KeyPair, AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>>((kp) => new AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>(kp, Collections.EmptyList<X509Certificate>()))));
	}
}

public sealed class HostKeyIdentityProviderLambda(System.Func<ISessionContext, Iterable<Map.Entry<KeyPair, List<X509Certificate>>>> body) : IHostKeyIdentityProvider {
	public Iterable<Map.Entry<KeyPair, List<X509Certificate>>> LoadHostKeys(ISessionContext a0) {
		return body(a0);
	}
}
