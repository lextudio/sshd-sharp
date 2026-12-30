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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyPairResourceLoader = SshdSharp.Common.Config.Keys.Loader.KeyPairResourceLoader;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @param  <PUB> Type of {@link PublicKey}
 * @param  <PRV> Type of {@link PrivateKey}
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PrivateKeyEntryDecoder<out PUB, out PRV> : KeyEntryResolver<PUB, PRV>, PrivateKeyEntryResolver where PUB : PublicKey where PRV : PrivateKey {
	PrivateKey Resolve(SessionContext session, string keyType, byte[] keyData) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Collection<string> supported = GetSupportedKeyTypes();
		if ((GenericUtils.Size(supported) > 0) && supported.Contains(keyType)) {
			return DecodePrivateKey(session, FilePasswordProvider.EMPTY, keyData);
		}
		throw new InvalidKeySpecException("resolve(" + keyType + ") not in listed supported types: " + supported);
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted data is expected
	 * @param  keyData                  The key data bytes in {@code OpenSSH} format (after BASE64 decoding) - ignored
	 *                                  if {@code null}/empty
	 * @return                          The decoded {@link PrivateKey} - or {@code null} if no data
	 * @throws IOException              If failed to decode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PRV DecodePrivateKey(SessionContext session, FilePasswordProvider passwordProvider, params byte[] keyData) {
		return DecodePrivateKey(session, passwordProvider, keyData, 0, NumberUtils.Length(keyData));
	}

	PRV DecodePrivateKey(SessionContext session, FilePasswordProvider passwordProvider, byte[] keyData, int offset, int length) {
		if (length <= 0) {
			return default;
		}
		using (InputStream stream = new ByteArrayInputStream(keyData, offset, length))
		{
			return DecodePrivateKey(session, passwordProvider, stream);
		}
	}

	PRV DecodePrivateKey(SessionContext session, FilePasswordProvider passwordProvider, InputStream keyData) {
		// the actual data is preceded by a string that repeats the key type
		string type = KeyEntryResolver.DecodeString(keyData, KeyPairResourceLoader.MAX_KEY_TYPE_NAME_LENGTH);
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			throw new StreamCorruptedException("Missing key type string");
		}
		Collection<string> supported = GetSupportedKeyTypes();
		if (GenericUtils.IsEmpty(supported) || (!supported.Contains(type))) {
			throw new InvalidKeySpecException("Reported key type (" + type + ") not in supported list: " + supported);
		}
		return DecodePrivateKey(session, type, passwordProvider, keyData);
	}

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  keyType                  The reported / encode key type
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted data is expected
	 * @param  keyData                  The key data bytes stream positioned after the key type decoding and making sure
	 *                                  it is one of the supported types
	 * @return                          The decoded {@link PrivateKey}
	 * @throws IOException              If failed to read from the data stream
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PRV DecodePrivateKey(SessionContext session, string keyType, FilePasswordProvider passwordProvider, InputStream keyData);

	/*
	 * Encodes the {@link PrivateKey} using the {@code OpenSSH} format - same one used by the {@code decodePublicKey}
	 * method(s)
	 *
	 * @param  s           The {@link SecureByteArrayOutputStream} to write the data to.
	 * @param  key         The {@link PrivateKey} - may not be {@code null}
	 * @param  pubKey      The {@link PublicKey} belonging to the private key - must be non-{@code null} if
	 *                     {@link #isPublicKeyRecoverySupported() public key recovery} is not supported
	 * @return             The key type value - one of the {@link #getSupportedKeyTypes()} or {@code null} if encoding
	 *                     not supported
	 * @throws IOException If failed to generate the encoding
	 */
	string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key, PublicKey pubKey) {
		Objects.RequireNonNull<PrivateKey>(key, "No private key provided");
		return null;
	}

	bool IsPublicKeyRecoverySupported() {
		return false;
	}

	/*
	 * Attempts to recover the public key given the private one
	 *
	 * @param  prvKey                   The {@link PrivateKey}
	 * @return                          The recovered {@link PublicKey} - {@code null} if cannot recover it
	 * @throws GeneralSecurityException If failed to generate the public key
	 */
	PUB RecoverPublicKey(PrivateKey prvKey) {
		return default;
	}

	PrivateKey PrivateKeyEntryResolver.Resolve(SessionContext a0, string a1, byte[] a2) {
		return Resolve(a0, a1, a2);
	}
}
