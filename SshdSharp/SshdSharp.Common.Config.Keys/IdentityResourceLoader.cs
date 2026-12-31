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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;

/*
 * @param  <PUB> Type of {@link PublicKey}
 * @param  <PRV> Type of {@link PrivateKey}
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface IdentityResourceLoader<out PUB, out PRV> : KeyTypeNamesSupport where PUB : PublicKey where PRV : PrivateKey {
	/*
	 * @return The {@link Class} of the {@link PublicKey} that is the result of decoding
	 */
	System.Type PublicKeyType { get; }

	/*
	 * @return The {@link Class} of the {@link PrivateKey} that matches the public one
	 */
	System.Type PrivateKeyType { get; }
}

public static class IdentityResourceLoader {
	/*
	 * A reasonable max. number of octets used for a {@link BigInteger} in the context of keys based on such numbers
	 */
	public const int MAX_BIGINT_OCTETS_COUNT = Short.MAX_VALUE;
}
