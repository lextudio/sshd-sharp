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
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PublicKeyEntryResolver {
	internal sealed class PublicKeyEntryResolver_1 : PublicKeyEntryResolver {
		internal PublicKeyEntryResolver_1() {
		}

		public PublicKey Resolve(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			return null;
		}

		public override string ToString() {
			return "IGNORING";
		}
	}

	/*
	 * A resolver that ignores all input
	 */
	public static readonly PublicKeyEntryResolver IGNORING = new PublicKeyEntryResolver_1();

	internal sealed class PublicKeyEntryResolver_2 : PublicKeyEntryResolver {
		internal PublicKeyEntryResolver_2() {
		}

		public PublicKey Resolve(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			throw new InvalidKeySpecException("Failing resolver on key type=" + keyType);
		}

		public override string ToString() {
			return "FAILING";
		}
	}

	/*
	 * A resolver that fails on all input
	 */
	public static readonly PublicKeyEntryResolver FAILING = new PublicKeyEntryResolver_2();

	internal sealed class PublicKeyEntryResolver_3 : PublicKeyEntryResolver {
		internal PublicKeyEntryResolver_3() {
		}

		public PublicKey Resolve(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			return new UnsupportedSshPublicKey(keyType, keyData);
		}

		public override string ToString() {
			return "UNSUPPORTED";
		}
	}

	/*
	 * A resolver that returns an {@link UnsupportedSshPublicKey} for any input.
	 */
	public static readonly PublicKeyEntryResolver UNSUPPORTED = new PublicKeyEntryResolver_3();

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  keyType                  The {@code OpenSSH} reported key type
	 * @param  keyData                  The {@code OpenSSH} encoded key data
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The extracted {@link PublicKey} - ignored if {@code null}
	 * @throws IOException              If failed to parse the key data
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PublicKey Resolve(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers);
}

public sealed class PublicKeyEntryResolverLambda(System.Func<SessionContext, string, byte[], Map<string, string>, PublicKey> body) : PublicKeyEntryResolver {
	public PublicKey Resolve(SessionContext a0, string a1, byte[] a2, Map<string, string> a3) {
		return body(a0, a1, a2, a3);
	}
}
