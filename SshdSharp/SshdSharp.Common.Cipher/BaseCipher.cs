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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Base class for all Cipher implementations delegating to the JCE provider.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BaseCipher : Cipher {
	// For tests
	internal interface CipherFactory {
		global::Sharpen.Cipher GetCipher(string transformation);
	}

	internal sealed class CipherFactoryLambda(System.Func<string, global::Sharpen.Cipher> body) : CipherFactory {
		public global::Sharpen.Cipher GetCipher(string a0) {
			return body(a0);
		}
	}

	internal static BaseCipher.CipherFactory factory = new BaseCipher.CipherFactoryLambda((a0_) => SecurityUtils.GetCipher(a0_));

	internal static bool alwaysReInit;

	protected internal Cipher.Mode mode;

	private global::Sharpen.Cipher cipher;

	private readonly int ivsize;

	private readonly int authSize;

	private readonly int kdfSize;

	private readonly string algorithm;

	private readonly int keySize;

	private readonly int blkSize;

	private readonly string transformation;

	private string s;

	private SecretKey secretKey;

	public BaseCipher(int ivsize, int authSize, int kdfSize, string algorithm, int keySize, string transformation, int blkSize) {
		this.ivsize = ivsize;
		this.authSize = authSize;
		this.kdfSize = kdfSize;
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No algorithm");
		this.keySize = keySize;
		this.transformation = ValidateUtils.CheckNotNullAndNotEmpty(transformation, "No transformation");
		this.blkSize = blkSize;
	}

	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public virtual int GetKeySize() {
		return keySize;
	}

	public virtual string GetTransformation() {
		return transformation;
	}

	public virtual int GetIVSize() {
		return ivsize;
	}

	public virtual int GetAuthenticationTagSize() {
		return authSize;
	}

	public virtual int GetKdfSize() {
		return kdfSize;
	}

	public virtual int GetCipherBlockSize() {
		return blkSize;
	}

	public virtual void Init(Cipher.Mode mode, byte[] key, byte[] iv) {
		key = InitializeKeyData(mode, key, GetKdfSize());
		iv = InitializeIVData(mode, iv, GetIVSize());
		cipher = CreateCipherInstance(mode, key, iv);
	}

	protected internal virtual global::Sharpen.Cipher GetCipherInstance() {
		return cipher;
	}

	protected internal virtual global::Sharpen.Cipher CreateCipherInstance(Cipher.Mode mode, byte[] key, byte[] iv) {
		global::Sharpen.Cipher instance = factory.GetCipher(GetTransformation());
		this.mode = mode;
		this.secretKey = new SecretKeySpec(key, GetAlgorithm());
		instance.Init(Cipher.Mode.Encrypt.Equals(mode) ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, secretKey, new IvParameterSpec(iv));
		return instance;
	}

	protected internal virtual byte[] InitializeKeyData(Cipher.Mode mode, byte[] key, int reqLen) {
		return Resize(key, reqLen);
	}

	protected internal virtual byte[] InitializeIVData(Cipher.Mode mode, byte[] iv, int reqLen) {
		return Resize(iv, reqLen);
	}

	public virtual void Update(byte[] input, int inputOffset, int inputLen) {
		try {
			int stored = cipher.Update(input, inputOffset, inputLen, input, inputOffset);
			if (stored < inputLen || alwaysReInit) {
				// Cipher.update() may buffer. We need all. Call doFinal and re-init the cipher.
				// This works because in SSH inputLen is always a multiple of the cipher's block size.
				stored += cipher.DoFinal(input, inputOffset + stored);
				// Now stored had better be inputLen
				if (stored != inputLen) {
					throw new GeneralSecurityException("Cipher.doFinal() did not return all bytes: " + stored + " != " + inputLen);
				}
				ReInit(input, inputOffset, inputLen);
			}
		}
		catch (GeneralSecurityException e) {
			// Add algorithm information
			throw new GeneralSecurityException("BaseCipher.update() for " + GetTransformation() + '/' + GetKeySize() + " failed (" + mode + ')', e);
		}
	}

	protected internal virtual void ReInit(byte[] processed, int offset, int length) {
		cipher.Init(Cipher.Mode.Encrypt.Equals(mode) ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, secretKey, DetermineNewParameters(processed, offset, length));
	}

	protected internal virtual AlgorithmParameterSpec DetermineNewParameters(byte[] processed, int offset, int length) {
		// Default implementation; overridden as appropriate in subclasses
		throw new System.NotSupportedException(this.GetType() + " needs to override determineNewParameters()");
	}

	public virtual void UpdateAAD(byte[] data, int offset, int length) {
		throw new System.NotSupportedException(this.GetType() + " does not support AAD operations");
	}

	protected internal static byte[] Resize(byte[] data, int size) {
		if (data.Length > size) {
			byte[] tmp = new byte[size];
			JavaSystem.Arraycopy(data, 0, tmp, 0, size);
			data = tmp;
		}
		return data;
	}

	public override string ToString() {
		lock (this) {
			if (s == null) {
				s = this.GetType().GetSimpleName() + "[" + GetAlgorithm() + ", ivSize=" + GetIVSize() + ", kdfSize=" + GetKdfSize() + "," + GetTransformation() + ", blkSize=" + GetCipherBlockSize() + "]";
			}
		}
		return s;
	}
}
