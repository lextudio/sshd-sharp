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

/*
 * Wrapper for a cryptographic cipher, used either for encryption or decryption.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface Cipher : CipherInformation {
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

	/*
	 * Initialize the cipher for encryption or decryption with the given key and initialization vector
	 *
	 * @param  mode      Encrypt/Decrypt initialization
	 * @param  key       Key bytes
	 * @param  iv        Initialization vector bytes
	 * @throws Exception If failed to initialize
	 */
	void Init(Cipher.Mode mode, byte[] key, byte[] iv);

	/*
	 * Performs in-place encryption or decryption on the given data.
	 * <p>
	 * <b>Note:</b>{@code input.length} must be a multiple of the cipher's block size.
	 * </p>
	 *
	 * @param  input     The input/output bytes
	 * @throws Exception If failed to execute
	 * @see              #update(byte[], int, int)
	 */
	void Update(byte[] input) {
		Update(input, 0, NumberUtils.Length(input));
	}

	/*
	 * Performs in-place encryption or decryption on the given data.
	 *
	 * @param  input       The input/output bytes
	 * @param  inputOffset The offset of the data in the data buffer
	 * @param  inputLen    The number of bytes to update, starting at the given offset; must be a multiple of the
	 *                     cipher's block size
	 * @throws Exception   If failed to execute
	 */
	void Update(byte[] input, int inputOffset, int inputLen);

	/*
	 * Adds the provided input data as additional authenticated data during encryption or decryption.
	 *
	 * @param  data      The data to authenticate
	 * @throws Exception If failed to execute
	 */
	void UpdateAAD(byte[] data) {
		UpdateAAD(data, 0, NumberUtils.Length(data));
	}

	/*
	 * Adds the provided input data as additional authenticated data during encryption or decryption.
	 *
	 * @param  data      The additional data to authenticate
	 * @param  offset    The offset of the additional data in the buffer
	 * @param  length    The number of bytes in the buffer to use for authentication
	 * @throws Exception If failed to execute
	 */
	void UpdateAAD(byte[] data, int offset, int length);

	/*
	 * Performs in-place authenticated encryption or decryption with additional data (AEAD). Authentication tags are
	 * implicitly appended after the output ciphertext or implicitly verified after the input ciphertext. Header data
	 * indicated by the {@code aadLen} parameter are authenticated but not encrypted/decrypted, while payload data
	 * indicated by the {@code inputLen} parameter are authenticated and encrypted/decrypted.
	 * <p>
	 * <b>Note:</b> on encryption the {@code input} must have enough space after {@code offset + aadLen + inputLength}
	 * to store the authentication tag. On decryption, the authentication tag is assumed to be in the {@code input} at
	 * that offset (i.e., after the payload data).
	 * </p>
	 *
	 * @param  input     The input/output bytes
	 * @param  offset    The offset of the data in the input buffer
	 * @param  aadLen    The number of bytes to use as additional authenticated data - starting at offset
	 * @param  inputLen  The number of bytes to update, starting at offset + aadLen; must be a multiple of the cipher's
	 *                   block size
	 * @throws Exception If failed to execute
	 */
	void UpdateWithAAD(byte[] input, int offset, int aadLen, int inputLen) {
		UpdateAAD(input, offset, aadLen);
		Update(input, offset + aadLen, inputLen);
	}

	/*
	 * @param  xform     The full cipher transformation - e.g., AES/CBC/NoPadding - never {@code null}/empty
	 * @param  keyLength The required key length in bits - always positive
	 * @return           {@code true} if the cipher transformation <U>and</U> required key length are supported
	 * @see              javax.crypto.Cipher#getMaxAllowedKeyLength(String)
	 */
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
