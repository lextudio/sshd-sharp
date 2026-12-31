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
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <typeparam name="PUB">Generic <c>PublicKey</c> type</typeparam>
[Sharpen.JavaName("PublicKeyRawDataDecoder")]
public interface IPublicKeyRawDataDecoder<out PUB> where PUB : PublicKey {
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this command - may be <c>null</c> if
	///                                  not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="keyType">The <c>OpenSSH</c> reported key type</param>
	/// <param name="keyData">
	/// The key data bytes in <c>OpenSSH</c> format (after BASE64 decoding) - ignored
	///                                  if <c>null</c>/empty
	/// </param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The decoded <c>PublicKey</c> - or <c>null</c> if no data</returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PUB DecodePublicKey(ISessionContext session, string keyType, byte[] keyData, Map<string, string> headers) {
		return DecodePublicKey(session, keyType, keyData, 0, NumberUtils.Length(keyData), headers);
	}

	PUB DecodePublicKey(ISessionContext session, string keyType, byte[] keyData, int offset, int length, Map<string, string> headers) {
		if (length <= 0) {
			return default;
		}
		using (InputStream stream = new ByteArrayInputStream(keyData, offset, length))
		{
			return DecodePublicKeyByType(session, keyType, stream, headers);
		}
	}

	PUB DecodePublicKeyByType(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers);

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this command - may be <c>null</c> if
	///                                  not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="keyType">The reported / encode key type</param>
	/// <param name="keyData">
	/// The key data bytes stream positioned after the key type decoding and making sure
	///                                  it is one of the supported types
	/// </param>
	/// <param name="headers">Any headers that may have been available when data was read</param>
	/// <returns>The decoded <c>PublicKey</c></returns>
	/// <exception cref="System.IO.IOException">If failed to read from the data stream</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PUB DecodePublicKey(ISessionContext session, string keyType, InputStream keyData, Map<string, string> headers);
}
