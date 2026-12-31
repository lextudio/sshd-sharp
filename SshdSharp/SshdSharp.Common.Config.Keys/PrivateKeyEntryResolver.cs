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

public interface PrivateKeyEntryResolver {
	internal sealed class PrivateKeyEntryResolver_1 : PrivateKeyEntryResolver {
		internal PrivateKeyEntryResolver_1() {
		}

		public PrivateKey Resolve(SessionContext session, string keyType, byte[] keyData) {
			return null;
		}

		public override string ToString() {
			return "IGNORING";
		}
	}

	/// <summary>A resolver that ignores all input</summary>
	[Sharpen.JavaName("IGNORING")] public static readonly PrivateKeyEntryResolver Ignoring = new PrivateKeyEntryResolver_1();

	internal sealed class PrivateKeyEntryResolver_2 : PrivateKeyEntryResolver {
		internal PrivateKeyEntryResolver_2() {
		}

		public PrivateKey Resolve(SessionContext session, string keyType, byte[] keyData) {
			throw new InvalidKeySpecException("Failing resolver on key type=" + keyType);
		}

		public override string ToString() {
			return "FAILING";
		}
	}

	/// <summary>A resolver that fails on all input</summary>
	[Sharpen.JavaName("FAILING")] public static readonly PrivateKeyEntryResolver Failing = new PrivateKeyEntryResolver_2();

	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="keyType">The <c>OpenSSH</c> reported key type</param>
	/// <param name="keyData">The <c>OpenSSH</c> encoded key data</param>
	/// <returns>The extracted <c>PrivateKey</c> - ignored if <c>null</c></returns>
	/// <exception cref="System.IO.IOException">If failed to parse the key data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PrivateKey Resolve(SessionContext session, string keyType, byte[] keyData);
}

public sealed class PrivateKeyEntryResolverLambda(System.Func<SessionContext, string, byte[], PrivateKey> body) : PrivateKeyEntryResolver {
	public PrivateKey Resolve(SessionContext a0, string a1, byte[] a2) {
		return body(a0, a1, a2);
	}
}
