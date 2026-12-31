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
using IKeyPairResourceLoader = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceLoader;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <typeparam name="PUB">Type of <c>PublicKey</c></typeparam>
/// <typeparam name="PRV">Type of <c>PrivateKey</c></typeparam>
[Sharpen.JavaName("PrivateKeyEntryDecoder")]
public interface IPrivateKeyEntryDecoder<out PUB, out PRV> : IKeyEntryResolver<PUB, PRV>, IPrivateKeyEntryResolver where PUB : PublicKey where PRV : PrivateKey {
	PrivateKey Resolve(ISessionContext session, string keyType, byte[] keyData) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Collection<string> supported = SupportedKeyTypes;
		if ((GenericUtils.Size(supported) > 0) && supported.Contains(keyType)) {
			return DecodePrivateKey(session, IFilePasswordProvider.Empty, keyData);
		}
		throw new InvalidKeySpecException("resolve(" + keyType + ") not in listed supported types: " + supported);
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="passwordProvider">
	/// The <see cref="IFilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted data is expected
	/// </param>
	/// <param name="keyData">
	/// The key data bytes in <c>OpenSSH</c> format (after BASE64 decoding) - ignored
	///                                  if <c>null</c>/empty
	/// </param>
	/// <returns>The decoded <c>PrivateKey</c> - or <c>null</c> if no data</returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PRV DecodePrivateKey(ISessionContext session, IFilePasswordProvider passwordProvider, params byte[] keyData) {
		return DecodePrivateKey(session, passwordProvider, keyData, 0, NumberUtils.Length(keyData));
	}

	PRV DecodePrivateKey(ISessionContext session, IFilePasswordProvider passwordProvider, byte[] keyData, int offset, int length) {
		if (length <= 0) {
			return default;
		}
		using (InputStream stream = new ByteArrayInputStream(keyData, offset, length))
		{
			return DecodePrivateKey(session, passwordProvider, stream);
		}
	}

	PRV DecodePrivateKey(ISessionContext session, IFilePasswordProvider passwordProvider, InputStream keyData) {
		// the actual data is preceded by a string that repeats the key type
		string type = IKeyEntryResolver.DecodeString(keyData, IKeyPairResourceLoader.MaxKeyTypeNameLength);
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			throw new StreamCorruptedException("Missing key type string");
		}
		Collection<string> supported = SupportedKeyTypes;
		if (GenericUtils.IsEmpty(supported) || (!supported.Contains(type))) {
			throw new InvalidKeySpecException("Reported key type (" + type + ") not in supported list: " + supported);
		}
		return DecodePrivateKey(session, type, passwordProvider, keyData);
	}

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="keyType">The reported / encode key type</param>
	/// <param name="passwordProvider">
	/// The <see cref="IFilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted data is expected
	/// </param>
	/// <param name="keyData">
	/// The key data bytes stream positioned after the key type decoding and making sure
	///                                  it is one of the supported types
	/// </param>
	/// <returns>The decoded <c>PrivateKey</c></returns>
	/// <exception cref="System.IO.IOException">If failed to read from the data stream</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PRV DecodePrivateKey(ISessionContext session, string keyType, IFilePasswordProvider passwordProvider, InputStream keyData);

	/// <summary>
	/// Encodes the <c>PrivateKey</c> using the <c>OpenSSH</c> format - same one used by the <c>decodePublicKey</c>
	/// method(s)
	/// </summary>
	/// <param name="s">The <see cref="SecureByteArrayOutputStream"/> to write the data to.</param>
	/// <param name="key">The <c>PrivateKey</c> - may not be <c>null</c></param>
	/// <param name="pubKey">
	/// The <c>PublicKey</c> belonging to the private key - must be non-<c>null</c> if
	///                     <see cref="IPrivateKeyEntryDecoder{PUB,PRV}.IsPublicKeyRecoverySupported">public key recovery</see> is not supported
	/// </param>
	/// <returns>
	/// The key type value - one of the <see cref="IKeyTypeNamesSupport.SupportedKeyTypes"/> or <c>null</c> if encoding
	///                     not supported
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to generate the encoding</exception>
	string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key, PublicKey pubKey) {
		Objects.RequireNonNull<PrivateKey>(key, "No private key provided");
		return null;
	}

	bool IsPublicKeyRecoverySupported => false;

	/// <summary>Attempts to recover the public key given the private one</summary>
	/// <param name="prvKey">The <c>PrivateKey</c></param>
	/// <returns>The recovered <c>PublicKey</c> - <c>null</c> if cannot recover it</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the public key</remarks>
	PUB RecoverPublicKey(PrivateKey prvKey) {
		return default;
	}

	PrivateKey IPrivateKeyEntryResolver.Resolve(ISessionContext a0, string a1, byte[] a2) {
		return Resolve(a0, a1, a2);
	}
}
