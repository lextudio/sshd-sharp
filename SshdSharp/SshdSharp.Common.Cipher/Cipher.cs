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
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Wrapper for a cryptographic cipher, used either for encryption or decryption.</summary>
[Sharpen.JavaName("Cipher")]
public interface ICipher : ICipherInformation {
	public class Mode : Sharpen.Enum {
		public static readonly Mode Encrypt = (Mode)new Mode().Init("Encrypt", 0);

		public static readonly Mode Decrypt = (Mode)new Mode().Init("Decrypt", 1);

		private static readonly Mode[] values_ = { Encrypt, Decrypt };

		public static Mode[] Values() {
			return (Mode[])values_.Clone();
		}

		public static Mode ValueOf(string name) {
			return (Mode)Sharpen.Enum.ValueOf(typeof(Mode), name);
		}
	}

	/// <summary>
	/// Initialize the cipher for encryption or decryption with the given key and initialization vector
	/// </summary>
	/// <param name="mode">Encrypt/Decrypt initialization</param>
	/// <param name="key">Key bytes</param>
	/// <param name="iv">Initialization vector bytes</param>
	/// <exception cref="System.Exception">If failed to initialize</exception>
	void Init(ICipher.Mode mode, byte[] key, byte[] iv);

	/// <summary>Performs in-place encryption or decryption on the given data.</summary>
	/// <param name="input">The input/output bytes</param>
	/// <exception cref="System.Exception">If failed to execute</exception>
	/// <seealso cref="ICipher.Update"/>
	/// <remarks>Note:<c>input.length</c> must be a multiple of the cipher's block size.</remarks>
	void Update(byte[] input) {
		Update(input, 0, NumberUtils.Length(input));
	}

	/// <summary>Performs in-place encryption or decryption on the given data.</summary>
	/// <param name="input">The input/output bytes</param>
	/// <param name="inputOffset">The offset of the data in the data buffer</param>
	/// <param name="inputLen">
	/// The number of bytes to update, starting at the given offset; must be a multiple of the
	///                     cipher's block size
	/// </param>
	/// <exception cref="System.Exception">If failed to execute</exception>
	void Update(byte[] input, int inputOffset, int inputLen);

	/// <summary>
	/// Adds the provided input data as additional authenticated data during encryption or decryption.
	/// </summary>
	/// <param name="data">The data to authenticate</param>
	/// <exception cref="System.Exception">If failed to execute</exception>
	void UpdateAAD(byte[] data) {
		UpdateAAD(data, 0, NumberUtils.Length(data));
	}

	/// <summary>
	/// Adds the provided input data as additional authenticated data during encryption or decryption.
	/// </summary>
	/// <param name="data">The additional data to authenticate</param>
	/// <param name="offset">The offset of the additional data in the buffer</param>
	/// <param name="length">The number of bytes in the buffer to use for authentication</param>
	/// <exception cref="System.Exception">If failed to execute</exception>
	void UpdateAAD(byte[] data, int offset, int length);

	/// <summary>
	/// Performs in-place authenticated encryption or decryption with additional data (AEAD). Authentication tags are
	/// implicitly appended after the output ciphertext or implicitly verified after the input ciphertext. Header data
	/// indicated by the <c>aadLen</c> parameter are authenticated but not encrypted/decrypted, while payload data
	/// indicated by the <c>inputLen</c> parameter are authenticated and encrypted/decrypted.
	/// </summary>
	/// <param name="input">The input/output bytes</param>
	/// <param name="offset">The offset of the data in the input buffer</param>
	/// <param name="aadLen">The number of bytes to use as additional authenticated data - starting at offset</param>
	/// <param name="inputLen">
	/// The number of bytes to update, starting at offset + aadLen; must be a multiple of the cipher's
	///                   block size
	/// </param>
	/// <exception cref="System.Exception">If failed to execute</exception>
	/// <remarks>
	/// Note: on encryption the <c>input</c> must have enough space after <c>offset + aadLen + inputLength</c>
	/// to store the authentication tag. On decryption, the authentication tag is assumed to be in the <c>input</c> at
	/// that offset (i.e., after the payload data).
	/// </remarks>
	void UpdateWithAAD(byte[] input, int offset, int aadLen, int inputLen) {
		UpdateAAD(input, offset, aadLen);
		Update(input, offset + aadLen, inputLen);
	}

	/// <param name="xform">The full cipher transformation - e.g., AES/CBC/NoPadding - never <c>null</c>/empty</param>
	/// <param name="keyLength">The required key length in bits - always positive</param>
	/// <returns><c>true</c> if the cipher transformation and required key length are supported</returns>
	public static bool CheckSupported(string xform, int keyLength) {
		ValidateUtils.CheckNotNullAndNotEmpty(xform, "No transformation");
		if (keyLength <= 0) {
			throw new System.ArgumentException("Bad key length (" + keyLength + ") for cipher=" + xform);
		}
		try {
			int maxKeyLength = global::Sharpen.Cipher.GetMaxAllowedKeyLength(xform);
			return maxKeyLength >= keyLength;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return false;
		}
	}
}
