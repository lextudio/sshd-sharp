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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class BaseGCMCipher : BaseCipher {
	protected internal ICipher.Mode mode;

	protected internal bool initialized;

	protected internal BaseGCMCipher.CounterGCMParameterSpec parameters;

	protected internal SecretKey secretKey;

	public BaseGCMCipher(int ivsize, int authSize, int kdfSize, string algorithm, int keySize, string transformation, int blkSize) : base(ivsize, authSize, kdfSize, algorithm, keySize, transformation, blkSize) {
	}

	protected internal override global::Sharpen.Cipher CreateCipherInstance(ICipher.Mode mode, byte[] key, byte[] iv) {
		this.mode = mode;
		secretKey = new SecretKeySpec(key, Algorithm);
		parameters = new BaseGCMCipher.CounterGCMParameterSpec(AuthenticationTagSize * Byte.SIZE, iv);
		return SecurityUtils.GetCipher(Transformation);
	}

	protected internal virtual global::Sharpen.Cipher InitializedCipherInstance {
		get {
			global::Sharpen.Cipher cipher = CipherInstance;
			if (!initialized) {
				cipher.Init(mode == ICipher.Mode.Encrypt ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, secretKey, parameters);
				initialized = true;
			}
			return cipher;
		}
	}

	public override void UpdateAAD(byte[] data, int offset, int length) {
		InitializedCipherInstance.UpdateAAD(data, offset, length);
	}

	public override void Update(byte[] input, int inputOffset, int inputLen) {
		if (mode == ICipher.Mode.Decrypt) {
			inputLen += AuthenticationTagSize;
		}
		global::Sharpen.Cipher cipher = InitializedCipherInstance;
		cipher.DoFinal(input, inputOffset, inputLen, input, inputOffset);
		parameters.IncrementCounter();
		initialized = false;
	}

	/// <summary>
	/// Algorithm parameters for AES/GCM that assumes the IV uses an 8-byte counter field as its least significant bytes.
	/// </summary>
	protected internal class CounterGCMParameterSpec : GCMParameterSpec {
		protected internal readonly byte[] iv;

		protected internal readonly long initialCounter;

		protected internal CounterGCMParameterSpec(int tLen, byte[] src) : base(tLen, src) {
			if (src.Length != 12) {
				throw new System.ArgumentException("GCM nonce must be 12 bytes, but given len=" + src.Length);
			}
			iv = ((byte[])src.Clone());
			initialCounter = BufferUtils.GetLong(iv, iv.Length - Long.BYTES, Long.BYTES);
		}

		protected internal virtual void IncrementCounter() {
			int off = iv.Length - Long.BYTES;
			long counter = BufferUtils.GetLong(iv, off, Long.BYTES);
			long newCounter = counter + 1L;
			if (newCounter == initialCounter) {
				throw new System.InvalidOperationException("GCM IV would be reused");
			}
			BufferUtils.PutLong(newCounter, iv, off, Long.BYTES);
		}

		public override byte[] GetIV() {
			// JCE implementation of GCM will complain if the reference doesn't change between inits
			return ((byte[])iv.Clone());
		}
	}
}
