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

public class BaseCBCCipher : BaseCipher {
	private byte[] lastEncryptedBlock;

	public BaseCBCCipher(int ivsize, int authSize, int kdfSize, string algorithm, int keySize, string transformation, int blkSize) : base(ivsize, authSize, kdfSize, algorithm, keySize, transformation, blkSize) {
	}

	public override void Update(byte[] input, int inputOffset, int inputLen) {
		if (mode == Cipher.Mode.Decrypt) {
			lastEncryptedBlock = Arrays.CopyOfRange(input, inputOffset + inputLen - GetCipherBlockSize(), inputOffset + inputLen);
		}
		base.Update(input, inputOffset, inputLen);
	}

	protected internal override AlgorithmParameterSpec DetermineNewParameters(byte[] processed, int offset, int length) {
		// The IV is the last encrypted block
		if (mode == Cipher.Mode.Decrypt) {
			byte[] result = lastEncryptedBlock;
			lastEncryptedBlock = null;
			return new IvParameterSpec(result);
		}
		return new IvParameterSpec(Arrays.CopyOfRange(processed, offset + length - GetCipherBlockSize(), offset + length));
	}
}
