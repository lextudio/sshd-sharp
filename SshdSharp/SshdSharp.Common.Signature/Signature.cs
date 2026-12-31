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
using IAlgorithmNameProvider = SshdSharp.Common.IAlgorithmNameProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <summary>
/// Signature interface for SSH used to sign or verify packets. Usually wraps a <c>javax.crypto.Signature</c> object.
/// The reported algorithm name refers to the signature type being applied.
/// </summary>
[Sharpen.JavaName("Signature")]
public interface ISignature : IAlgorithmNameProvider {
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="key">The <c>PublicKey</c> to be used for verifying signatures</param>
	/// <exception cref="System.Exception">If failed to initialize</exception>
	void InitVerifier(ISessionContext session, PublicKey key);

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="key">The <c>PrivateKey</c> to be used for signing</param>
	/// <exception cref="System.Exception">If failed to initialize</exception>
	void InitSigner(ISessionContext session, PrivateKey key);

	/// <summary>Update the computed signature with the given data</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="hash">The hash data buffer</param>
	/// <exception cref="System.Exception">If failed to update</exception>
	/// <seealso cref="ISignature.Update"/>
	void Update(ISessionContext session, byte[] hash) {
		Update(session, hash, 0, NumberUtils.Length(hash));
	}

	/// <summary>Update the computed signature with the given data</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="hash">The hash data buffer</param>
	/// <param name="off">Offset of hash data in buffer</param>
	/// <param name="len">Length of hash data</param>
	/// <exception cref="System.Exception">If failed to update</exception>
	void Update(ISessionContext session, byte[] hash, int off, int len);

	/// <summary>Verify against the given signature</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <param name="sig">The signed data</param>
	/// <returns><c>true</c> if signature is valid</returns>
	/// <exception cref="System.Exception">If failed to extract signed data for validation</exception>
	bool Verify(ISessionContext session, byte[] sig);

	/// <summary>Compute the signature</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for calling this method - may be <c>null</c> if not called within a
	///                   session context
	/// </param>
	/// <returns>The signature value</returns>
	/// <exception cref="System.Exception">If failed to calculate the signature</exception>
	byte[] Sign(ISessionContext session);

	/// <param name="algo">- the negotiated value</param>
	/// <returns>The original ssh name of the signature algorithm</returns>
	string GetSshAlgorithmName(string algo) {
		return algo;
	}
}
