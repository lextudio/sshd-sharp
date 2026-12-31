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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Provider for key pairs. This provider is used on the server side to provide the host key, or on the client side to
/// provide the user key.
/// </summary>
public interface KeyPairProvider : KeyIdentityProvider {
	/// <summary>SSH identifier for RSA keys</summary>
	[Sharpen.JavaName("SSH_RSA")] public const string SshRsa = "ssh-rsa";

	/// <summary>SSH identifier for DSA keys</summary>
	[Sharpen.JavaName("SSH_DSS")] public const string SshDss = "ssh-dss";

	/// <summary>SSH identifier for ED25519 elliptic curve keys</summary>
	[Sharpen.JavaName("SSH_ED25519")] public const string SshEd25519 = "ssh-ed25519";

	/// <summary>SSH identifier for EC keys in NIST curve P-256</summary>
	[Sharpen.JavaName("ECDSA_SHA2_NISTP256")] public static readonly string EcdsaSha2Nistp256 = ECCurves.nistp256.KeyType;

	/// <summary>SSH identifier for EC keys in NIST curve P-384</summary>
	[Sharpen.JavaName("ECDSA_SHA2_NISTP384")] public static readonly string EcdsaSha2Nistp384 = ECCurves.nistp384.KeyType;

	/// <summary>SSH identifier for EC keys in NIST curve P-521</summary>
	[Sharpen.JavaName("ECDSA_SHA2_NISTP521")] public static readonly string EcdsaSha2Nistp521 = ECCurves.nistp521.KeyType;

	/// <summary>SSH identifier for openssh cert keys</summary>
	[Sharpen.JavaName("SSH_RSA_CERT")] public const string SshRsaCert = "ssh-rsa-cert-v01@openssh.com";

	[Sharpen.JavaName("SSH_DSS_CERT")] public const string SshDssCert = "ssh-dss-cert-v01@openssh.com";

	[Sharpen.JavaName("SSH_ED25519_CERT")] public const string SshEd25519Cert = "ssh-ed25519-cert-v01@openssh.com";

	[Sharpen.JavaName("SSH_ECDSA_SHA2_NISTP256_CERT")] public const string SshEcdsaSha2Nistp256Cert = "ecdsa-sha2-nistp256-cert-v01@openssh.com";

	[Sharpen.JavaName("SSH_ECDSA_SHA2_NISTP384_CERT")] public const string SshEcdsaSha2Nistp384Cert = "ecdsa-sha2-nistp384-cert-v01@openssh.com";

	[Sharpen.JavaName("SSH_ECDSA_SHA2_NISTP521_CERT")] public const string SshEcdsaSha2Nistp521Cert = "ecdsa-sha2-nistp521-cert-v01@openssh.com";

	internal sealed class KeyPairProvider_1 : KeyPairProvider {
		internal KeyPairProvider_1() {
		}

		public KeyPair LoadKey(SessionContext session, string type) {
			return null;
		}

		public Iterable<string> GetKeyTypes(SessionContext session) {
			return Collections.EmptySet<string>();
		}

		public Iterable<KeyPair> LoadKeys(SessionContext session) {
			return Collections.EmptyList<KeyPair>();
		}

		public override string ToString() {
			return "EMPTY_KEYPAIR_PROVIDER";
		}
	}

	/// <summary>A <see cref="KeyPairProvider"/> that has no keys</summary>
	[Sharpen.JavaName("EMPTY_KEYPAIR_PROVIDER")] public static readonly KeyPairProvider EmptyKeypairProvider = new KeyPairProvider_1();

	/// <summary>
	/// Load a key of the specified type which can be &quot;ssh-rsa&quot;, &quot;ssh-dss&quot;, or
	/// &quot;ecdsa-sha2-nistp{256,384,521}&quot;. If there is no key of this type, return <c>null</c>
	/// </summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <param name="type">the type of key to load</param>
	/// <returns>a valid key pair or <c>null</c> if this type of key is not available</returns>
	/// <exception cref="System.IO.IOException">If failed to read/parse the keys data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	KeyPair LoadKey(SessionContext session, string type) {
		ValidateUtils.CheckNotNullAndNotEmpty(type, "No key type to load");
		return GenericUtils.Stream<KeyPair>(LoadKeys(session)).Filter(new PredicateLambda<KeyPair>((key) => type.Equals(KeyUtils.GetKeyType(key)))).FindFirst().OrElse(null);
	}

	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <returns>The available <c>Iterable</c> key types - never <c>null</c></returns>
	/// <exception cref="System.IO.IOException">If failed to read/parse the keys data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	Iterable<string> GetKeyTypes(SessionContext session) {
		return GenericUtils.Stream<KeyPair>(LoadKeys(session)).Map<string>(new FunctionLambda<KeyPair, string>((a0_) => KeyUtils.GetKeyType(a0_))).Filter(new PredicateLambda<string>((a0_) => GenericUtils.IsNotEmpty(Strings.Chars(a0_)))).Collect<Set<string>, object>(Collectors.ToSet<string>());
	}

	/// <summary>Wrap the provided <c>KeyPair</c>s into a <see cref="KeyPairProvider"/></summary>
	/// <param name="pairs">
	/// The available pairs - ignored if <c>null</c>/empty (i.e., returns <see cref="KeyPairProvider.EmptyKeypairProvider"/>)
	/// </param>
	/// <returns>The provider wrapper</returns>
	/// <seealso cref="KeyPairProvider.Wrap"/>
	public static KeyPairProvider Wrap(params KeyPair[] pairs) {
		return GenericUtils.IsEmpty<KeyPair>(pairs) ? KeyPairProvider.EmptyKeypairProvider : KeyPairProvider.Wrap(Arrays.AsList<KeyPair>(pairs));
	}

	internal sealed class KeyPairProvider_2 : KeyPairProvider {
		internal KeyPairProvider_2(Iterable<KeyPair> val_pairs) {
			this.val_pairs = val_pairs;
		}

		public Iterable<KeyPair> LoadKeys(SessionContext session) {
			return val_pairs;
		}

		public KeyPair LoadKey(SessionContext session, string type) {
			foreach (KeyPair kp in val_pairs) {
				string t = KeyUtils.GetKeyType(kp);
				if (Objects.Equals(type, t)) {
					return kp;
				}
			}
			return null;
		}

		public Iterable<string> GetKeyTypes(SessionContext session) {
			// use a LinkedHashSet so as to preserve the order but avoid duplicates
			Collection<string> types = new LinkedHashSet<string>();
			foreach (KeyPair kp in val_pairs) {
				string t = KeyUtils.GetKeyType(kp);
				if (GenericUtils.IsEmpty(Strings.Chars(t))) {
					continue;
					// avoid unknown key types
				}
				if (!types.Add(t)) {
					continue;
					// debug breakpoint
				}
			}
			return types;
		}

		internal readonly Iterable<KeyPair> val_pairs;
	}

	/// <summary>Wrap the provided <c>KeyPair</c>s into a <see cref="KeyPairProvider"/></summary>
	/// <param name="pairs">
	/// The available pairs <c>Iterable</c> - ignored if <c>null</c> (i.e., returns
	///               <see cref="KeyPairProvider.EmptyKeypairProvider"/>)
	/// </param>
	/// <returns>The provider wrapper</returns>
	public static KeyPairProvider Wrap(Iterable<KeyPair> pairs) {
		return (pairs == null) ? KeyPairProvider.EmptyKeypairProvider : new KeyPairProvider_2(pairs);
	}
}

public sealed class KeyPairProviderLambda(System.Func<SessionContext, Iterable<KeyPair>> body) : KeyPairProvider {
	public Iterable<KeyPair> LoadKeys(SessionContext a0) {
		return body(a0);
	}
}
