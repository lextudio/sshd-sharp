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
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("PublicKeyEntryResolver")]
public interface IPublicKeyEntryResolver {
	internal sealed class PublicKeyEntryResolver_1 : IPublicKeyEntryResolver {
		internal PublicKeyEntryResolver_1() {
		}

		public PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			return null;
		}

		public override string ToString() {
			return "IGNORING";
		}
	}

	/// <summary>A resolver that ignores all input</summary>
	[Sharpen.JavaName("IGNORING")] public static readonly IPublicKeyEntryResolver Ignoring = new PublicKeyEntryResolver_1();

	internal sealed class PublicKeyEntryResolver_2 : IPublicKeyEntryResolver {
		internal PublicKeyEntryResolver_2() {
		}

		public PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			throw new InvalidKeySpecException("Failing resolver on key type=" + keyType);
		}

		public override string ToString() {
			return "FAILING";
		}
	}

	/// <summary>A resolver that fails on all input</summary>
	[Sharpen.JavaName("FAILING")] public static readonly IPublicKeyEntryResolver Failing = new PublicKeyEntryResolver_2();

	internal sealed class PublicKeyEntryResolver_3 : IPublicKeyEntryResolver {
		internal PublicKeyEntryResolver_3() {
		}

		public PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
			return new UnsupportedSshPublicKey(keyType, keyData);
		}

		public override string ToString() {
			return "UNSUPPORTED";
		}
	}

	/// <summary>A resolver that returns an <see cref="UnsupportedSshPublicKey"/> for any input.</summary>
	[Sharpen.JavaName("UNSUPPORTED")] public static readonly IPublicKeyEntryResolver Unsupported = new PublicKeyEntryResolver_3();

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="keyType">The <c>OpenSSH</c> reported key type</param>
	/// <param name="keyData">The <c>OpenSSH</c> encoded key data</param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The extracted <c>PublicKey</c> - ignored if <c>null</c></returns>
	/// <exception cref="System.IO.IOException">If failed to parse the key data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers);
}

public sealed class PublicKeyEntryResolverLambda(System.Func<ISessionContext, string, byte[], Map<string, string>, PublicKey> body) : IPublicKeyEntryResolver {
	public PublicKey Resolve(ISessionContext a0, string a1, byte[] a2, Map<string, string> a3) {
		return body(a0, a1, a2, a3);
	}
}
