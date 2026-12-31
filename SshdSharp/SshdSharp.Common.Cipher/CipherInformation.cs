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
namespace SshdSharp.Common.Cipher;

using Sharpen;
using IAlgorithmNameProvider = SshdSharp.Common.IAlgorithmNameProvider;
using IKeySizeIndicator = SshdSharp.Common.Keyprovider.IKeySizeIndicator;

/// <summary>
/// The reported algorithm name refers to the cipher base name - e.g., &quot;AES&quot;, &quot;ARCFOUR&quot;, etc.
/// </summary>
[Sharpen.JavaName("CipherInformation")]
public interface ICipherInformation : IAlgorithmNameProvider, IKeySizeIndicator {
	/// <summary>The actual transformation used - e.g., AES/CBC/NoPadding</summary>
	/// <value>The actual transformation used - e.g., AES/CBC/NoPadding</value>
	string Transformation { get; }

	/// <summary>Size of the initialization vector (in bytes)</summary>
	/// <value>Size of the initialization vector (in bytes)</value>
	int IVSize { get; }

	/// <summary>
	/// Size of the authentication tag (AT) in bytes or 0 if this cipher does not support authentication
	/// </summary>
	/// <value>
	/// Size of the authentication tag (AT) in bytes or 0 if this cipher does not support authentication
	/// </value>
	int AuthenticationTagSize { get; }

	/// <summary>
	/// Size of block data used by the cipher (in bytes). For stream ciphers this value is (currently) used to
	///         indicate some average work buffer size to be used for the automatic re-keying mechanism described in
	///         <see href="https://tools.ietf.org/html/rfc4253#section-9">RFC 4253 - Section 9</see>
	/// </summary>
	/// <value>
	/// Size of block data used by the cipher (in bytes). For stream ciphers this value is (currently) used to
	///         indicate some average work buffer size to be used for the automatic re-keying mechanism described in
	///         <see href="https://tools.ietf.org/html/rfc4253#section-9">RFC 4253 - Section 9</see>
	/// </value>
	int CipherBlockSize { get; }

	/// <summary>The block size (in bytes) used to derive the secret key for this cipher</summary>
	/// <value>The block size (in bytes) used to derive the secret key for this cipher</value>
	int KdfSize { get; }
}
