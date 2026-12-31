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
using IMac = SshdSharp.Common.Mac.IMac;
using Poly1305Mac = SshdSharp.Common.Mac.Poly1305Mac;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// AEAD cipher based on the
/// <see href="https://github.com/openbsd/src/blob/master/usr.bin/ssh/PROTOCOL.chacha20poly1305">OpenSSH
/// ChaCha20-Poly1305</see> cipher extension.
/// </summary>
public class ChaCha20Cipher : ICipher {
	protected internal readonly ChaCha20Cipher.ChaChaEngine headerEngine = new ChaCha20Cipher.ChaChaEngine();

	protected internal readonly ChaCha20Cipher.ChaChaEngine bodyEngine = new ChaCha20Cipher.ChaChaEngine();

	protected internal readonly IMac mac;

	protected internal ICipher.Mode mode;

	public ChaCha20Cipher() {
		this.mac = new Poly1305Mac();
	}

	public virtual string Algorithm => "ChaCha20";

	public virtual void Init(ICipher.Mode mode, byte[] key, byte[] iv) {
		this.mode = mode;
		bodyEngine.InitKey(Arrays.CopyOfRange(key, 0, 32));
		bodyEngine.InitNonce(iv);
		mac.Init(bodyEngine.PolyKey());
		headerEngine.InitKey(Arrays.CopyOfRange(key, 32, 64));
		headerEngine.InitNonce(iv);
		headerEngine.InitCounter(0);
	}

	public virtual void UpdateAAD(byte[] data, int offset, int length) {
		ValidateUtils.CheckState(mode != null, "Cipher not initialized");
		ValidateUtils.CheckTrue(length == 4, "AAD only supported for encrypted packet length");
		if (mode == ICipher.Mode.Decrypt) {
			mac.Update(data, offset, length);
		}
		headerEngine.Crypt(data, offset, length, data, offset);
		if (mode == ICipher.Mode.Encrypt) {
			mac.Update(data, offset, length);
		}
	}

	public virtual void Update(byte[] input, int inputOffset, int inputLen) {
		ValidateUtils.CheckState(mode != null, "Cipher not initialized");
		if (mode == ICipher.Mode.Decrypt) {
			mac.Update(input, inputOffset, inputLen);
			byte[] actual = mac.DoFinal();
			if (!IMac.Equals(input, inputOffset + inputLen, actual, 0, actual.Length)) {
				throw new AEADBadTagException("Tag mismatch");
			}
		}
		bodyEngine.Crypt(input, inputOffset, inputLen, input, inputOffset);
		if (mode == ICipher.Mode.Encrypt) {
			mac.Update(input, inputOffset, inputLen);
			mac.DoFinal(input, inputOffset + inputLen);
		}
		headerEngine.AdvanceNonce();
		headerEngine.InitCounter(0);
		bodyEngine.AdvanceNonce();
		mac.Init(bodyEngine.PolyKey());
	}

	public virtual string Transformation => "ChaCha20";

	public virtual int IVSize => 8;

	public virtual int AuthenticationTagSize => 16;

	public virtual int CipherBlockSize => 8;

	public virtual int KdfSize => 64;

	public virtual int KeySize => 512;

	public override string ToString() {
		return "chacha20-poly1305";
	}

	protected internal class ChaChaEngine {
		[Sharpen.JavaName("BLOCK_BYTES")] internal const int BlockBytes = 64;

		[Sharpen.JavaName("BLOCK_INTS")] internal const int BlockInts = BlockBytes / Integer.BYTES;

		[Sharpen.JavaName("KEY_OFFSET")] internal const int KeyOffset = 4;

		[Sharpen.JavaName("KEY_BYTES")] internal const int KeyBytes = 32;

		[Sharpen.JavaName("KEY_INTS")] internal const int KeyInts = KeyBytes / Integer.BYTES;

		[Sharpen.JavaName("COUNTER_OFFSET")] internal const int CounterOffset = 12;

		[Sharpen.JavaName("NONCE_OFFSET")] internal const int NonceOffset = 14;

		[Sharpen.JavaName("ENGINE_STATE_HEADER")] internal static readonly int[] EngineStateHeader = UnpackSigmaString("expand 32-byte k".GetBytes(StandardCharsets.US_ASCII));

		protected internal readonly int[] engineState = new int[BlockInts];

		protected internal readonly byte[] keyStream = new byte[BlockBytes];

		protected internal readonly byte[] nonce = new byte[Integer.BYTES];

		protected internal long initialNonce;

		protected internal long nonceVal;

		// Elements 12 to 15 in the engineState are the counter and the nonce. The counter is a 64bit little-
		// endian value; the nonce is a 64bit big-endian value.
		//
		// The counter always starts at zero, is incremented with each full block (64 bytes), and in SSH never
		// overflows 32bits because it counts only inside a single SSH packet. The nonce in SSH is the packet
		// sequence number, which is a 32bit unsigned int that wraps around on overflow.
		//
		// Therefore, engineState[13] and engineState[14] are always zero. engineState[12] is the counter, and
		// engineState[15] is the packet sequence number in inverse byte order.
		protected internal ChaChaEngine() {
			JavaSystem.Arraycopy(EngineStateHeader, 0, engineState, 0, 4);
		}

		protected internal virtual void InitKey(byte[] key) {
			UnpackIntsLE(key, 0, KeyInts, engineState, KeyOffset);
		}

		protected internal virtual void InitNonce(byte[] nonce) {
			long hiBits = BufferUtils.GetUInt(nonce, 0, Integer.BYTES);
			ValidateUtils.CheckState(hiBits == 0, "ChaCha20 nonce is not a valid SSH packet sequence number");
			initialNonce = BufferUtils.GetUInt(nonce, Integer.BYTES, Integer.BYTES);
			nonceVal = initialNonce;
			engineState[NonceOffset] = 0;
			engineState[NonceOffset + 1] = Poly1305Mac.UnpackIntLE(nonce, Integer.BYTES);
		}

		protected internal virtual void AdvanceNonce() {
			// SSH packet sequence number wraps around on uint32 overflow.
			nonceVal = (nonceVal + 1) & 0xFFFF_FFFFL;
			ValidateUtils.CheckState(nonceVal != initialNonce, "Packet sequence number cannot be reused with the same key");
			BufferUtils.PutUInt(nonceVal, nonce, 0, Integer.BYTES);
			engineState[NonceOffset + 1] = Poly1305Mac.UnpackIntLE(nonce, 0);
		}

		protected internal virtual void InitCounter(long counter) {
			engineState[CounterOffset] = (int)counter;
			engineState[CounterOffset + 1] = 0;
			// Always zero; and counter never overflows in SSH.
		}

		// one-shot usage
		protected internal virtual void Crypt(byte[] @in, int offset, int length, byte[] @out, int outOffset) {
			while (length > 0) {
				SetKeyStream(engineState);
				int want = JavaMath.Min(BlockBytes, length);
				for (int i = 0; i < want; i++) {
					@out[outOffset++] = (byte)((sbyte)@in[offset++] ^ (sbyte)keyStream[i]);
				}
				length -= want;
				++engineState[CounterOffset];
				// Never overflows in SSH
			}
		}

		protected internal virtual byte[] PolyKey() {
			byte[] block = new byte[Poly1305Mac.KeyBytes];
			InitCounter(0);
			Crypt(block, 0, block.Length, block, 0);
			InitCounter(1);
			return block;
		}

		protected internal virtual void SetKeyStream(int[] engine) {
			int x0 = engine[0];
			int x1 = engine[1];
			int x2 = engine[2];
			int x3 = engine[3];
			int x4 = engine[4];
			int x5 = engine[5];
			int x6 = engine[6];
			int x7 = engine[7];
			int x8 = engine[8];
			int x9 = engine[9];
			int x10 = engine[10];
			int x11 = engine[11];
			int x12 = engine[12];
			// counter
			int x13 = engine[13];
			// 0
			int x14 = engine[14];
			// 0
			int x15 = engine[15];
			// nonce
			for (int i = 0; i < 10; i++) {
				// Columns
				// Quarter round 0, 4, 8, 12
				x0 += x4;
				x12 = Integer.RotateLeft(x12 ^ x0, 16);
				x8 += x12;
				x4 = Integer.RotateLeft(x4 ^ x8, 12);
				x0 += x4;
				x12 = Integer.RotateLeft(x12 ^ x0, 8);
				x8 += x12;
				x4 = Integer.RotateLeft(x4 ^ x8, 7);
				// Quarter round 1, 5, 9, 13
				x1 += x5;
				x13 = Integer.RotateLeft(x13 ^ x1, 16);
				x9 += x13;
				x5 = Integer.RotateLeft(x5 ^ x9, 12);
				x1 += x5;
				x13 = Integer.RotateLeft(x13 ^ x1, 8);
				x9 += x13;
				x5 = Integer.RotateLeft(x5 ^ x9, 7);
				// Quarter round 2, 6, 10, 14
				x2 += x6;
				x14 = Integer.RotateLeft(x14 ^ x2, 16);
				x10 += x14;
				x6 = Integer.RotateLeft(x6 ^ x10, 12);
				x2 += x6;
				x14 = Integer.RotateLeft(x14 ^ x2, 8);
				x10 += x14;
				x6 = Integer.RotateLeft(x6 ^ x10, 7);
				// Quarter round 3, 7, 11, 15
				x3 += x7;
				x15 = Integer.RotateLeft(x15 ^ x3, 16);
				x11 += x15;
				x7 = Integer.RotateLeft(x7 ^ x11, 12);
				x3 += x7;
				x15 = Integer.RotateLeft(x15 ^ x3, 8);
				x11 += x15;
				x7 = Integer.RotateLeft(x7 ^ x11, 7);
				// Diagonals
				// Quarter round 0, 5, 10, 15
				x0 += x5;
				x15 = Integer.RotateLeft(x15 ^ x0, 16);
				x10 += x15;
				x5 = Integer.RotateLeft(x5 ^ x10, 12);
				x0 += x5;
				x15 = Integer.RotateLeft(x15 ^ x0, 8);
				x10 += x15;
				x5 = Integer.RotateLeft(x5 ^ x10, 7);
				// Quarter round 1, 6, 11, 12
				x1 += x6;
				x12 = Integer.RotateLeft(x12 ^ x1, 16);
				x11 += x12;
				x6 = Integer.RotateLeft(x6 ^ x11, 12);
				x1 += x6;
				x12 = Integer.RotateLeft(x12 ^ x1, 8);
				x11 += x12;
				x6 = Integer.RotateLeft(x6 ^ x11, 7);
				// Quarter round 2, 7, 8, 13
				x2 += x7;
				x13 = Integer.RotateLeft(x13 ^ x2, 16);
				x8 += x13;
				x7 = Integer.RotateLeft(x7 ^ x8, 12);
				x2 += x7;
				x13 = Integer.RotateLeft(x13 ^ x2, 8);
				x8 += x13;
				x7 = Integer.RotateLeft(x7 ^ x8, 7);
				// Quarter round 3, 4, 9, 14
				x3 += x4;
				x14 = Integer.RotateLeft(x14 ^ x3, 16);
				x9 += x14;
				x4 = Integer.RotateLeft(x4 ^ x9, 12);
				x3 += x4;
				x14 = Integer.RotateLeft(x14 ^ x3, 8);
				x9 += x14;
				x4 = Integer.RotateLeft(x4 ^ x9, 7);
			}
			Poly1305Mac.PackIntLE(engine[0] + x0, keyStream, 0);
			Poly1305Mac.PackIntLE(engine[1] + x1, keyStream, 4);
			Poly1305Mac.PackIntLE(engine[2] + x2, keyStream, 8);
			Poly1305Mac.PackIntLE(engine[3] + x3, keyStream, 12);
			Poly1305Mac.PackIntLE(engine[4] + x4, keyStream, 16);
			Poly1305Mac.PackIntLE(engine[5] + x5, keyStream, 20);
			Poly1305Mac.PackIntLE(engine[6] + x6, keyStream, 24);
			Poly1305Mac.PackIntLE(engine[7] + x7, keyStream, 28);
			Poly1305Mac.PackIntLE(engine[8] + x8, keyStream, 32);
			Poly1305Mac.PackIntLE(engine[9] + x9, keyStream, 36);
			Poly1305Mac.PackIntLE(engine[10] + x10, keyStream, 40);
			Poly1305Mac.PackIntLE(engine[11] + x11, keyStream, 44);
			Poly1305Mac.PackIntLE(engine[12] + x12, keyStream, 48);
			Poly1305Mac.PackIntLE(engine[13] + x13, keyStream, 52);
			Poly1305Mac.PackIntLE(engine[14] + x14, keyStream, 56);
			Poly1305Mac.PackIntLE(engine[15] + x15, keyStream, 60);
		}

		internal static void UnpackIntsLE(byte[] buf, int off, int nrInts, int[] dst, int dstOff) {
			for (int i = 0; i < nrInts; i++) {
				dst[dstOff++] = Poly1305Mac.UnpackIntLE(buf, off);
				off += Integer.BYTES;
			}
		}

		internal static int[] UnpackSigmaString(byte[] buf) {
			int[] values = new int[4];
			UnpackIntsLE(buf, 0, 4, values, 0);
			return values;
		}
	}
}
