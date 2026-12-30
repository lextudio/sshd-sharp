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
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface HostKeyIdentityProvider {
	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @return                          The host keys as a {@link java.util.Map.Entry} of key + certificates (which can
	 *                                  be {@code null}/empty)
	 * @throws IOException              If failed to load the keys
	 * @throws GeneralSecurityException If failed to parse the keys
	 */
	Iterable<Map.Entry<KeyPair, List<X509Certificate>>> LoadHostKeys(SessionContext session);

	public static Iterator<Map.Entry<KeyPair, List<X509Certificate>>> IteratorOf(SessionContext session, HostKeyIdentityProvider provider) {
		return GenericUtils.IteratorOf<Map.Entry<KeyPair, List<X509Certificate>>>((provider == null) ? null : provider.LoadHostKeys(session));
	}

	public static HostKeyIdentityProvider Wrap(params KeyPair[] pairs) {
		return HostKeyIdentityProvider.Wrap(GenericUtils.AsList<KeyPair>(pairs));
	}

	public static HostKeyIdentityProvider Wrap(Iterable<KeyPair> pairs) {
		return new HostKeyIdentityProviderLambda((session) => GenericUtils.WrapIterable<KeyPair, AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>>(pairs, new FunctionLambda<KeyPair, AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>>((kp) => new AbstractMap.SimpleImmutableEntry<KeyPair, List<X509Certificate>>(kp, Collections.EmptyList<X509Certificate>()))));
	}
}

public sealed class HostKeyIdentityProviderLambda(System.Func<SessionContext, Iterable<Map.Entry<KeyPair, List<X509Certificate>>>> body) : HostKeyIdentityProvider {
	public Iterable<Map.Entry<KeyPair, List<X509Certificate>>> LoadHostKeys(SessionContext a0) {
		return body(a0);
	}
}
