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
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;

public class BaseCTRCipher : BaseCipher {
	private long blocksProcessed;

	public BaseCTRCipher(int ivsize, int authSize, int kdfSize, string algorithm, int keySize, string transformation, int blkSize) : base(ivsize, authSize, kdfSize, algorithm, keySize, transformation, blkSize) {
	}

	public override void Update(byte[] input, int inputOffset, int inputLen) {
		blocksProcessed += inputLen / GetCipherBlockSize();
		base.Update(input, inputOffset, inputLen);
	}

	protected internal override void ReInit(byte[] processed, int offset, int length) {
		base.ReInit(processed, offset, length);
		blocksProcessed = 0;
	}

	protected internal override AlgorithmParameterSpec DetermineNewParameters(byte[] processed, int offset, int length) {
		byte[] iv = ((byte[])GetCipherInstance().GetIV().Clone());
		// Treat the IV as a counter and add blocksProcessed
		ByteArrayBuffer buf = new ByteArrayBuffer(iv, iv.Length - Long.BYTES, Long.BYTES);
		long unsigned = buf.GetLong();
		long highBitBefore = unsigned & ~Long.MAX_VALUE;
		unsigned &= Long.MAX_VALUE;
		// Clear most significant bit
		unsigned += blocksProcessed;
		long highBitNow = unsigned & ~Long.MAX_VALUE;
		unsigned = (unsigned & Long.MAX_VALUE) | (highBitBefore ^ highBitNow);
		int carry = (int)((highBitBefore & highBitNow) >>> (Long.SIZE - 1));
		AddCarry(iv, iv.Length - Long.BYTES, carry);
		buf.Wpos(iv.Length - Long.BYTES);
		buf.PutLong(unsigned);
		return new IvParameterSpec(iv);
	}

	private void AddCarry(byte[] iv, int length, int carry) {
		int add = carry;
		for (int i = length - 1; i >= 0; i--) {
			int b = (iv[i] & 0xFF) + add;
			iv[i] = (byte)b;
			add = b >> Byte.SIZE;
		}
	}
}
