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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;

[Sharpen.JavaName("PrivateKeyObfuscator")]
public interface IPrivateKeyObfuscator {
	/// <summary>Basic cipher used to obfuscate</summary>
	/// <value>Basic cipher used to obfuscate</value>
	string CipherName { get; }

	/// <summary>
	/// A <c>List</c> of the supported key sizes - Note: every call returns a and un-modifiable
	///         instance.
	/// </summary>
	/// <value>
	/// A <c>List</c> of the supported key sizes - Note: every call returns a and un-modifiable
	///         instance.
	/// </value>
	List<int?> SupportedKeySizes { get; }

	/// <typeparam name="A">Appendable generic type</typeparam>
	/// <param name="sb">The <c>Appendable</c> instance to update</param>
	/// <returns>Same appendable instance</returns>
	/// <exception cref="System.IO.IOException"></exception>
	A AppendPrivateKeyEncryptionContext<A>(A sb, PrivateKeyEncryptionContext encContext) where A : Appendable;

	/// <param name="encContext">The encryption context</param>
	/// <returns>An initialization vector suitable to the specified context</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c></remarks>
	byte[] GenerateInitializationVector(PrivateKeyEncryptionContext encContext);

	/// <param name="bytes">Original bytes</param>
	/// <param name="encContext">The encryption context</param>
	/// <param name="encryptIt">If <c>true</c> then encrypt the original bytes, otherwise decrypt them</param>
	/// <returns>The result of applying the cipher to the original bytes</returns>
	/// <exception cref="System.IO.IOException">If malformed input</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If cannot encrypt/decrypt</remarks>
	byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, bool encryptIt);
}
