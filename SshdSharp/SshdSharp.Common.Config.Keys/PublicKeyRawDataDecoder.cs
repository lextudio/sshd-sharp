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
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @param  <PUB> Generic {@link PublicKey} type
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PublicKeyRawDataDecoder<out PUB> where PUB : PublicKey {
	/*
	 * @param  session                  The {@link SessionContext} for invoking this command - may be {@code null} if
	 *                                  not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  keyType                  The {@code OpenSSH} reported key type
	 * @param  keyData                  The key data bytes in {@code OpenSSH} format (after BASE64 decoding) - ignored
	 *                                  if {@code null}/empty
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The decoded {@link PublicKey} - or {@code null} if no data
	 * @throws IOException              If failed to decode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PUB DecodePublicKey(SessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
		return DecodePublicKey(session, keyType, keyData, 0, NumberUtils.Length(keyData), headers);
	}

	PUB DecodePublicKey(SessionContext session, string keyType, byte[] keyData, int offset, int length, Map<string, string> headers) {
		if (length <= 0) {
			return default;
		}
		using (InputStream stream = new ByteArrayInputStream(keyData, offset, length))
		{
			return DecodePublicKeyByType(session, keyType, stream, headers);
		}
	}

	PUB DecodePublicKeyByType(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers);

	/*
	 * @param  session                  The {@link SessionContext} for invoking this command - may be {@code null} if
	 *                                  not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  keyType                  The reported / encode key type
	 * @param  keyData                  The key data bytes stream positioned after the key type decoding and making sure
	 *                                  it is one of the supported types
	 * @param  headers                  Any headers that may have been available when data was read
	 * @return                          The decoded {@link PublicKey}
	 * @throws IOException              If failed to read from the data stream
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PUB DecodePublicKey(SessionContext session, string keyType, InputStream keyData, Map<string, string> headers);
}
