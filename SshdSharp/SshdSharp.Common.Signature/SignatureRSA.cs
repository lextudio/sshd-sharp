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
namespace SshdSharp.Common.Signature;

using Sharpen;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * RSA <code>Signature</code>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc4253#section-6.6">RFC4253 section 6.6</A>
 */
public abstract class SignatureRSA : AbstractSignature {
	public static readonly NavigableSet<string> SUPPORTED_KEY_TYPES = Collections.UnmodifiableNavigableSet<string>(Stream.Of<string>(KeyPairProvider.SSH_RSA, KeyUtils.RSA_SHA256_KEY_TYPE_ALIAS, KeyUtils.RSA_SHA512_KEY_TYPE_ALIAS).Collect<TreeSet<string>, object>(Collectors.ToCollection<string, TreeSet<string>>(new SupplierLambda<TreeSet<string>>(() => new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER)))));

	private int verifierSignatureSize = -1;

	protected internal SignatureRSA(string algorithm, string sshAlgorithmName) : base(algorithm, sshAlgorithmName) {
	}

	/*
	 * @return The expected number of bytes in the signature - non-positive if not initialized or not intended to be
	 *         used for verification
	 */
	protected internal virtual int GetVerifierSignatureSize() {
		return verifierSignatureSize;
	}

	public override void InitVerifier(SessionContext session, PublicKey key) {
		base.InitVerifier(session, key);
		RSAKey rsaKey = ValidateUtils.CheckInstanceOf<RSAKey>(key, typeof(RSAKey), "Not an RSA key");
		verifierSignatureSize = GetVerifierSignatureSize(rsaKey);
	}

	public static int GetVerifierSignatureSize(RSAKey key) {
		BigInteger modulus = key.GetModulus();
		return (modulus.BitLength() + Byte.SIZE - 1) / Byte.SIZE;
	}

	public override bool Verify(SessionContext session, byte[] sig) {
		byte[] data = sig;
		Map.Entry<string, byte[]> encoding = ExtractEncodedSignature(data, SUPPORTED_KEY_TYPES);
		if (encoding != null) {
			string keyType = encoding.GetKey();
			/*
			 * According to https://tools.ietf.org/html/rfc8332#section-3.2:
			 *
			 * OpenSSH 7.2 (but not 7.2p2) incorrectly encodes the algorithm in the signature as "ssh-rsa" when the
			 * algorithm in SSH_MSG_USERAUTH_REQUEST is "rsa-sha2-256" or "rsa-sha2-512". In this case, the signature
			 * does actually use either SHA-256 or SHA-512. A server MAY, but is not required to, accept this variant or
			 * another variant that corresponds to a good-faith implementation and is considered safe to accept.
			 */
			string canonicalName = KeyUtils.GetCanonicalKeyType(keyType);
			ValidateUtils.CheckTrue(SUPPORTED_KEY_TYPES.Contains(canonicalName), "Mismatched key type: %s", keyType);
			data = encoding.GetValue();
		}
		int expectedSize = GetVerifierSignatureSize();
		ValidateUtils.CheckTrue(expectedSize > 0, "Signature verification size has not been initialized");
		// Pad with zero if value is trimmed
		if (data.Length < expectedSize) {
			byte[] pad = new byte[expectedSize];
			JavaSystem.Arraycopy(data, 0, pad, pad.Length - data.Length, data.Length);
			data = pad;
		}
		return DoVerify(data);
	}
}
