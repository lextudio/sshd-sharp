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
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Represents a decoder of an {@code OpenSSH} encoded key data
 *
 * @param  <PUB> Type of {@link PublicKey}
 * @param  <PRV> Type of {@link PrivateKey}
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PublicKeyEntryDecoder<out PUB, out PRV> : KeyEntryResolver<PUB, PRV>, PublicKeyRawDataDecoder<PUB>, PublicKeyEntryResolver where PUB : PublicKey where PRV : PrivateKey {
	PublicKey Resolve(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type provided");
		Collection<string> supported = GetSupportedKeyTypes();
		if ((GenericUtils.Size(supported) > 0) && supported.Contains(keyType)) {
			return DecodePublicKey(session, keyType, keyData, headers);
		}
		throw new InvalidKeySpecException("resolve(" + keyType + ") not in listed supported types: " + supported);
	}

	PUB DecodePublicKeyByType(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers) {
		// the actual data is preceded by a string that repeats the key type
		string type = KeyEntryResolver.DecodeString(keyData, KeyPairResourceLoader.MAX_KEY_TYPE_NAME_LENGTH);
		if (GenericUtils.IsEmpty(Strings.Chars(type))) {
			throw new StreamCorruptedException("Missing key type string");
		}
		Collection<string> supported = GetSupportedKeyTypes();
		if (GenericUtils.IsEmpty(supported) || (!supported.Contains(type))) {
			throw new InvalidKeySpecException("Reported key type (" + type + ") not in supported list: " + supported);
		}
		return DecodePublicKey(session, type, keyData, headers);
	}

	/*
	 * Encodes the {@link PublicKey} using the {@code OpenSSH} format - same one used by the {@code decodePublicKey}
	 * method(s)
	 *
	 * @param  s           The {@link OutputStream} to write the data to
	 * @param  key         The {@link PublicKey} - may not be {@code null}
	 * @return             The key type value - one of the {@link #getSupportedKeyTypes()}
	 * @throws IOException If failed to generate the encoding
	 */
	string EncodePublicKey(OutputStream s, PublicKey key);

	PUB PublicKeyRawDataDecoder<PUB>.DecodePublicKeyByType(SessionContext a0, string a1, InputStream a2, Map<string, string> a3) {
		return DecodePublicKeyByType(a0, a1, a2, a3);
	}

	PublicKey PublicKeyEntryResolver.Resolve(SessionContext a0, string a1, byte[] a2, Map<string, string> a3) {
		return Resolve(a0, a1, a2, a3);
	}
}
