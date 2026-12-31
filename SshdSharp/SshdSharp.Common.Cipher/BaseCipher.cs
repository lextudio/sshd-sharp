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

/// <summary>Base class for all Cipher implementations delegating to the JCE provider.</summary>
public class BaseCipher : ICipher {
	// For tests
	[Sharpen.JavaName("CipherFactory")]
	internal interface ICipherFactory {
		global::Sharpen.Cipher GetCipher(string transformation);
	}

	internal sealed class CipherFactoryLambda(System.Func<string, global::Sharpen.Cipher> body) : ICipherFactory {
		public global::Sharpen.Cipher GetCipher(string a0) {
			return body(a0);
		}
	}

	internal static BaseCipher.ICipherFactory factory = new BaseCipher.CipherFactoryLambda((a0_) => SecurityUtils.GetCipher(a0_));

	internal static bool alwaysReInit;

	protected internal ICipher.Mode mode;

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

	public virtual string Algorithm => algorithm;

	public virtual int KeySize => keySize;

	public virtual string Transformation => transformation;

	public virtual int IVSize => ivsize;

	public virtual int AuthenticationTagSize => authSize;

	public virtual int KdfSize => kdfSize;

	public virtual int CipherBlockSize => blkSize;

	public virtual void Init(ICipher.Mode mode, byte[] key, byte[] iv) {
		key = InitializeKeyData(mode, key, KdfSize);
		iv = InitializeIVData(mode, iv, IVSize);
		cipher = CreateCipherInstance(mode, key, iv);
	}

	protected internal virtual global::Sharpen.Cipher CipherInstance => cipher;

	protected internal virtual global::Sharpen.Cipher CreateCipherInstance(ICipher.Mode mode, byte[] key, byte[] iv) {
		global::Sharpen.Cipher instance = factory.GetCipher(Transformation);
		this.mode = mode;
		this.secretKey = new SecretKeySpec(key, Algorithm);
		instance.Init(ICipher.Mode.Encrypt.Equals(mode) ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, secretKey, new IvParameterSpec(iv));
		return instance;
	}

	protected internal virtual byte[] InitializeKeyData(ICipher.Mode mode, byte[] key, int reqLen) {
		return Resize(key, reqLen);
	}

	protected internal virtual byte[] InitializeIVData(ICipher.Mode mode, byte[] iv, int reqLen) {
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
			throw new GeneralSecurityException("BaseCipher.update() for " + Transformation + '/' + KeySize + " failed (" + mode + ')', e);
		}
	}

	protected internal virtual void ReInit(byte[] processed, int offset, int length) {
		cipher.Init(ICipher.Mode.Encrypt.Equals(mode) ? global::Sharpen.Cipher.ENCRYPT_MODE : global::Sharpen.Cipher.DECRYPT_MODE, secretKey, DetermineNewParameters(processed, offset, length));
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
				s = this.GetType().GetSimpleName() + "[" + Algorithm + ", ivSize=" + IVSize + ", kdfSize=" + KdfSize + "," + Transformation + ", blkSize=" + CipherBlockSize + "]";
			}
		}
		return s;
	}
}
