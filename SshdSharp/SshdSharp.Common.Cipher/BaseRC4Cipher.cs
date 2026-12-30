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
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BaseRC4Cipher : BaseCipher {
	public const int SKIP_SIZE = 1536;

	public BaseRC4Cipher(int ivsize, int kdfSize, int keySize, int blkSize) : base(ivsize, 0, kdfSize, "ARCFOUR", keySize, "RC4", blkSize) {
	}

	protected internal override byte[] InitializeIVData(Cipher.Mode mode, byte[] iv, int reqLen) {
		return iv;
		// not used in any way
	}

	protected internal override global::Sharpen.Cipher CreateCipherInstance(Cipher.Mode mode, byte[] key, byte[] iv) {
		global::Sharpen.Cipher instance = SecurityUtils.GetCipher(GetTransformation());
		instance.Init(Cipher.Mode.Encrypt.Equals(mode) ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, new SecretKeySpec(key, GetAlgorithm()));
		byte[] foo = new byte[1];
		for (int i = 0; i < SKIP_SIZE; i++) {
			instance.Update(foo, 0, 1, foo, 0);
		}
		return instance;
	}

	public override void Update(byte[] input, int inputOffset, int inputLen) {
		GetCipherInstance().Update(input, inputOffset, inputLen, input, inputOffset);
	}
}
