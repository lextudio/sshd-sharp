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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Represents a decoder of an <c>OpenSSH</c> encoded key data</summary>
/// <typeparam name="PUB">Type of <c>PublicKey</c></typeparam>
/// <typeparam name="PRV">Type of <c>PrivateKey</c></typeparam>
[Sharpen.JavaName("PublicKeyEntryDecoder")]
public interface IPublicKeyEntryDecoder<out PUB, out PRV> : IKeyEntryResolver<PUB, PRV>, IPublicKeyRawDataDecoder<PUB>, IPublicKeyEntryResolver where PUB : PublicKey where PRV : PrivateKey {
	PublicKey Resolve(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Collection<string> supported = SupportedKeyTypes;
		if ((GenericUtils.Size(supported) > 0) && supported.Contains(keyType)) {
			return DecodePublicKey(session, keyType, keyData, headers);
		}
		throw new InvalidKeySpecException("resolve(" + keyType + ") not in listed supported types: " + supported);
	}

	PUB DecodePublicKeyByType(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		// the actual data is preceded by a string that repeats the key type
		string type = IKeyEntryResolver.DecodeString(keyData, IKeyPairResourceLoader.MaxKeyTypeNameLength);
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			throw new StreamCorruptedException("Missing key type string");
		}
		Collection<string> supported = SupportedKeyTypes;
		if (GenericUtils.IsEmpty(supported) || (!supported.Contains(type))) {
			throw new InvalidKeySpecException("Reported key type (" + type + ") not in supported list: " + supported);
		}
		return DecodePublicKey(session, type, keyData, headers);
	}

	/// <summary>
	/// Encodes the <c>PublicKey</c> using the <c>OpenSSH</c> format - same one used by the <c>decodePublicKey</c>
	/// method(s)
	/// </summary>
	/// <param name="s">The <c>OutputStream</c> to write the data to</param>
	/// <param name="key">The <c>PublicKey</c> - may not be <c>null</c></param>
	/// <returns>The key type value - one of the <see cref="IKeyTypeNamesSupport.SupportedKeyTypes"/></returns>
	/// <exception cref="System.IO.IOException">If failed to generate the encoding</exception>
	string EncodePublicKey(OutputStream s, PublicKey key);

	PUB IPublicKeyRawDataDecoder<PUB>.DecodePublicKeyByType(ISessionContext a0, string a1, InputStream a2, Map<string, string> a3) {
		return DecodePublicKeyByType(a0, a1, a2, a3);
	}

	PublicKey IPublicKeyEntryResolver.Resolve(ISessionContext a0, string a1, byte[] a2, Map<string, string> a3) {
		return Resolve(a0, a1, a2, a3);
	}
}
