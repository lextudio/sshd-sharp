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
namespace SshdSharp.Common.Config.Keys.Writer;

using Sharpen;
using PrivateKeyEncryptionContext = SshdSharp.Common.Config.Keys.Loader.PrivateKeyEncryptionContext;

/// <summary>A <c>KeyPairResourceWriter</c> can serialize keys to an external representation.</summary>
/// <typeparam name="OPTIONS">
/// The type of <see cref="PrivateKeyEncryptionContext"/> to use with this <c>KeyPairResourceWriter</c>.
/// </typeparam>
[Sharpen.JavaName("KeyPairResourceWriter")]
public interface IKeyPairResourceWriter<OPTIONS> where OPTIONS : PrivateKeyEncryptionContext {
	/// <summary>
	/// Writes a serialization of a private key from a given <c>KeyPair</c> to a given <c>OutputStream</c>.
	/// </summary>
	/// <param name="key">to write the private key of</param>
	/// <param name="comment">to write with the private key</param>
	/// <param name="options">
	/// for writing the key; may be <c>null</c> if no encryption is wanted. The caller
	///                                  is responsible for clearing the options when no longer needed. If the passphrase
	///                                  obtained from the context is <c>null</c> or an empty/blank string (length zero
	///                                  or containing only whitespace), the key is written unencrypted.
	/// </param>
	/// <param name="out">
	/// The <c>OutputStream</c> to write to - recommend using a
	///                                  <c>SecureByteArrayOutputStream</c> in order to reduce sensitive data exposure
	///                                  in memory
	/// </param>
	/// <exception cref="System.IO.IOException">if the key cannot be written</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> if the key is inconsistent or unknown, or the encryption specified cannot be
	///                                  applied
	/// </remarks>
	void WritePrivateKey(KeyPair key, string comment, OPTIONS options, OutputStream @out);

	/// <summary>
	/// Writes a serialization of a public key from a given <c>KeyPair</c> to a given <c>OutputStream</c>.
	/// </summary>
	/// <param name="key">to write the public key of</param>
	/// <param name="comment">to write with the public key</param>
	/// <param name="out">
	/// The <c>OutputStream</c> to write to - recommend using a
	///                                  <c>SecureByteArrayOutputStream</c> in order to reduce sensitive data exposure
	///                                  in memory
	/// </param>
	/// <exception cref="System.IO.IOException">if the key cannot be written</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> if the key is unknown</remarks>
	void WritePublicKey(KeyPair key, string comment, OutputStream @out) {
		WritePublicKey(key.GetPublic(), comment, @out);
	}

	/// <summary>Writes a serialization of a <c>PublicKey</c> to a given <c>OutputStream</c>.</summary>
	/// <param name="key">to write</param>
	/// <param name="comment">to write with the key</param>
	/// <param name="out">
	/// The <c>OutputStream</c> to write to - recommend using a
	///                                  <c>SecureByteArrayOutputStream</c> in order to reduce sensitive data exposure
	///                                  in memory
	/// </param>
	/// <exception cref="System.IO.IOException">if the key cannot be written</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> if the key is unknown</remarks>
	void WritePublicKey(PublicKey key, string comment, OutputStream @out);
}
