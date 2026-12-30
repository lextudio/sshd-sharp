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

/*
 * Provider for key pairs. This provider is used on the server side to provide the host key, or on the client side to
 * provide the user key.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KeyPairProvider : KeyIdentityProvider {
	/*
	 * SSH identifier for RSA keys
	 */
	public const string SSH_RSA = "ssh-rsa";

	/*
	 * SSH identifier for DSA keys
	 */
	public const string SSH_DSS = "ssh-dss";

	/*
	 * SSH identifier for ED25519 elliptic curve keys
	 */
	public const string SSH_ED25519 = "ssh-ed25519";

	/*
	 * SSH identifier for EC keys in NIST curve P-256
	 */
	public static readonly string ECDSA_SHA2_NISTP256 = ECCurves.nistp256.GetKeyType();

	/*
	 * SSH identifier for EC keys in NIST curve P-384
	 */
	public static readonly string ECDSA_SHA2_NISTP384 = ECCurves.nistp384.GetKeyType();

	/*
	 * SSH identifier for EC keys in NIST curve P-521
	 */
	public static readonly string ECDSA_SHA2_NISTP521 = ECCurves.nistp521.GetKeyType();

	/*
	 * SSH identifier for openssh cert keys
	 */
	public const string SSH_RSA_CERT = "ssh-rsa-cert-v01@openssh.com";

	public const string SSH_DSS_CERT = "ssh-dss-cert-v01@openssh.com";

	public const string SSH_ED25519_CERT = "ssh-ed25519-cert-v01@openssh.com";

	public const string SSH_ECDSA_SHA2_NISTP256_CERT = "ecdsa-sha2-nistp256-cert-v01@openssh.com";

	public const string SSH_ECDSA_SHA2_NISTP384_CERT = "ecdsa-sha2-nistp384-cert-v01@openssh.com";

	public const string SSH_ECDSA_SHA2_NISTP521_CERT = "ecdsa-sha2-nistp521-cert-v01@openssh.com";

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

	/*
	 * A {@link KeyPairProvider} that has no keys
	 */
	public static readonly KeyPairProvider EMPTY_KEYPAIR_PROVIDER = new KeyPairProvider_1();

	/*
	 * Load a key of the specified type which can be &quot;ssh-rsa&quot;, &quot;ssh-dss&quot;, or
	 * &quot;ecdsa-sha2-nistp{256,384,521}&quot;. If there is no key of this type, return {@code null}
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @param  type                     the type of key to load
	 * @return                          a valid key pair or {@code null} if this type of key is not available
	 * @throws IOException              If failed to read/parse the keys data
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	KeyPair LoadKey(SessionContext session, string type) {
		ValidateUtils.CheckNotNullAndNotEmpty(type, "No key type to load");
		return GenericUtils.Stream<KeyPair>(LoadKeys(session)).Filter(new PredicateLambda<KeyPair>((key) => type.Equals(KeyUtils.GetKeyType(key)))).FindFirst().OrElse(null);
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @return                          The available {@link Iterable} key types - never {@code null}
	 * @throws IOException              If failed to read/parse the keys data
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	Iterable<string> GetKeyTypes(SessionContext session) {
		return GenericUtils.Stream<KeyPair>(LoadKeys(session)).Map<string>(new FunctionLambda<KeyPair, string>((a0_) => KeyUtils.GetKeyType(a0_))).Filter(new PredicateLambda<string>((a0_) => GenericUtils.IsNotEmpty(Strings.Chars(a0_)))).Collect<Set<string>, object>(Collectors.ToSet<string>());
	}

	/*
	 * Wrap the provided {@link KeyPair}s into a {@link KeyPairProvider}
	 *
	 * @param  pairs The available pairs - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_KEYPAIR_PROVIDER})
	 * @return       The provider wrapper
	 * @see          #wrap(Iterable)
	 */
	public static KeyPairProvider Wrap(params KeyPair[] pairs) {
		return GenericUtils.IsEmpty<KeyPair>(pairs) ? KeyPairProvider.EMPTY_KEYPAIR_PROVIDER : KeyPairProvider.Wrap(Arrays.AsList<KeyPair>(pairs));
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

	/*
	 * Wrap the provided {@link KeyPair}s into a {@link KeyPairProvider}
	 *
	 * @param  pairs The available pairs {@link Iterable} - ignored if {@code null} (i.e., returns
	 *               {@link #EMPTY_KEYPAIR_PROVIDER})
	 * @return       The provider wrapper
	 */
	public static KeyPairProvider Wrap(Iterable<KeyPair> pairs) {
		return (pairs == null) ? KeyPairProvider.EMPTY_KEYPAIR_PROVIDER : new KeyPairProvider_2(pairs);
	}
}

public sealed class KeyPairProviderLambda(System.Func<SessionContext, Iterable<KeyPair>> body) : KeyPairProvider {
	public Iterable<KeyPair> LoadKeys(SessionContext a0) {
		return body(a0);
	}
}
