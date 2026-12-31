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
namespace SshdSharp.Common.Util.Security;

using Sharpen;

/// <summary>Something that can decrypt encrypted data given a password.</summary>
[Sharpen.JavaName("Decryptor")]
public interface IDecryptor {
	/// <summary>Decrypts encrypted bytes, using the given password as decryption key.</summary>
	/// <param name="encrypted">data to decrypt</param>
	/// <param name="password">decryption key</param>
	/// <returns>decrypted data, possibly <c>null</c> if decryption failed</returns>
	/// <remarks>
	/// <para>
	/// The encrypted data must contain enough information about the encryption algorithm used so that it can be
	/// decrypted at all.
	/// </para>
	/// <para>
	/// If the password is wrong, the method may return wrongly decrypted data. If decryption fails, it may return
	/// <c>null</c> or throw a <c>GeneralSecurityException</c>.
	/// </para>
	/// <para>
	/// The caller is responsible for eventually clearing the <c>password</c> and the decrypted data returned.
	/// </para><para>Throws <c>GeneralSecurityException</c> may be thrown if decryption failed</para>
	/// </remarks>
	byte[] Decrypt(byte[] encrypted, char[] password);
}

public sealed class DecryptorLambda(System.Func<byte[], char[], byte[]> body) : IDecryptor {
	public byte[] Decrypt(byte[] a0, char[] a1) {
		return body(a0, a1);
	}
}
