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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using BuiltinDigests = SshdSharp.Common.Digest.BuiltinDigests;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using JceRandom = SshdSharp.Common.Random.JceRandom;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractPrivateKeyObfuscator : PrivateKeyObfuscator {
	private readonly string algName;

	protected internal AbstractPrivateKeyObfuscator(string name) {
		algName = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name specified");
	}

	public string GetCipherName() {
		return algName;
	}

	public virtual byte[] GenerateInitializationVector(PrivateKeyEncryptionContext encContext) {
		int ivSize = ResolveInitializationVectorLength(encContext);
		byte[] initVector = new byte[ivSize];
		Random randomizer = JceRandom.GetGlobalInstance();
		randomizer.NextBytes(initVector);
		return initVector;
	}

	public virtual A AppendPrivateKeyEncryptionContext<A>(A sb, PrivateKeyEncryptionContext encContext) where A : Appendable {
		if (encContext == null) {
			return sb;
		}
		sb.Append(Strings.Chars("DEK-Info: ")).Append(Strings.Chars(encContext.GetCipherName())).Append('-').Append(Strings.Chars(encContext.GetCipherType())).Append('-').Append(Strings.Chars(encContext.GetCipherMode()));
		byte[] initVector = encContext.GetInitVector();
		Objects.RequireNonNull<byte[]>(initVector, "No encryption init vector");
		ValidateUtils.CheckTrue(initVector.Length > 0, "Empty encryption init vector");
		BufferUtils.AppendHex<Appendable>(sb.Append(','), BufferUtils.EMPTY_HEX_SEPARATOR, initVector);
		sb.Append(Strings.Chars(JavaSystem.LineSeparator()));
		return sb;
	}

	protected internal abstract int ResolveInitializationVectorLength(PrivateKeyEncryptionContext encContext);

	protected internal abstract int ResolveKeyLength(PrivateKeyEncryptionContext encContext);

	// see http://martin.kleppmann.com/2013/05/24/improving-security-of-ssh-private-keys.html
	// see http://www.ict.griffith.edu.au/anthony/info/crypto/openssl.hints (Password to Encryption Key section)
	// see http://openssl.6102.n7.nabble.com/DES-EDE3-CBC-technical-details-td24883.html
	protected internal virtual byte[] DeriveEncryptionKey(PrivateKeyEncryptionContext encContext, int outputKeyLength) {
		Objects.RequireNonNull<PrivateKeyEncryptionContext>(encContext, "No encryption context");
		ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherName(), "No cipher name");
		ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherType(), "No cipher type");
		ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherMode(), "No cipher mode");
		byte[] initVector = Objects.RequireNonNull<byte[]>(encContext.GetInitVector(), "No encryption init vector");
		ValidateUtils.CheckTrue(initVector.Length > 0, "Empty encryption init vector");
		string password = ValidateUtils.HasContent(encContext.GetPassword(), "No encryption password");
		byte[] passBytes = password.GetBytes(StandardCharsets.UTF_8);
		byte[] prevHash = GenericUtils.EMPTY_BYTE_ARRAY;
		try {
			byte[] keyValue = new byte[outputKeyLength];
			MessageDigest hash = SecurityUtils.GetMessageDigest(BuiltinDigests.Constants.MD5);
			for (int index = 0, remLen = keyValue.Length; index < keyValue.Length; ) {
				hash.Reset();
				// just making sure
				hash.Update(prevHash, 0, prevHash.Length);
				hash.Update(passBytes, 0, passBytes.Length);
				hash.Update(initVector, 0, JavaMath.Min(initVector.Length, 8));
				prevHash = hash.Digest();
				JavaSystem.Arraycopy(prevHash, 0, keyValue, index, JavaMath.Min(remLen, prevHash.Length));
				index += prevHash.Length;
				remLen -= prevHash.Length;
			}
			return keyValue;
		}
		finally {
			password = null;
			Arrays.Fill(passBytes, unchecked((byte)(0)));
			// clean up sensitive data a.s.a.p.
			Arrays.Fill(prevHash, unchecked((byte)(0)));
			// clean up sensitive data a.s.a.p.
		}
	}

	protected internal virtual byte[] ApplyPrivateKeyCipher(byte[] bytes, PrivateKeyEncryptionContext encContext, int numBits, byte[] keyValue, bool encryptIt) {
		Objects.RequireNonNull<PrivateKeyEncryptionContext>(encContext, "No encryption context");
		string cipherName = ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherName(), "No cipher name");
		ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherType(), "No cipher type");
		string cipherMode = ValidateUtils.CheckNotNullAndNotEmpty(encContext.GetCipherMode(), "No cipher mode");
		Objects.RequireNonNull<byte[]>(bytes, "No source data");
		Objects.RequireNonNull<byte[]>(keyValue, "No encryption key");
		ValidateUtils.CheckTrue(keyValue.Length > 0, "Empty encryption key");
		byte[] initVector = Objects.RequireNonNull<byte[]>(encContext.GetInitVector(), "No encryption init vector");
		ValidateUtils.CheckTrue(initVector.Length > 0, "Empty encryption init vector");
		string xform = cipherName + "/" + cipherMode + "/NoPadding";
		int maxAllowedBits = Cipher.GetMaxAllowedKeyLength(xform);
		// see http://www.javamex.com/tutorials/cryptography/unrestricted_policy_files.shtml
		if (numBits > maxAllowedBits) {
			throw new InvalidKeySpecException("applyPrivateKeyCipher(" + xform + ")[encrypt=" + Strings.Of(encryptIt) + "]" + " required key length (" + numBits + ")" + " exceeds max. available: " + maxAllowedBits);
		}
		SecretKeySpec skeySpec = new SecretKeySpec(keyValue, cipherName);
		IvParameterSpec ivspec = new IvParameterSpec(initVector);
		Cipher cipher = SecurityUtils.GetCipher(xform);
		int blockSize = cipher.GetBlockSize();
		int dataSize = bytes.Length;
		cipher.Init(encryptIt ? Cipher.ENCRYPT_MODE : Cipher.DECRYPT_MODE, skeySpec, ivspec);
		if (blockSize <= 0) {
			return cipher.DoFinal(bytes);
		}
		int remLen = dataSize % blockSize;
		if (remLen <= 0) {
			return cipher.DoFinal(bytes);
		}
		int updateSize = dataSize - remLen;
		byte[] lastBlock = new byte[blockSize];
		// TODO for some reason, calling cipher.update followed by cipher.doFinal does not work
		ByteArrayOutputStream baos = new ByteArrayOutputStream(dataSize);
		try {
			Arrays.Fill(lastBlock, unchecked((byte)(10)));
			JavaSystem.Arraycopy(bytes, updateSize, lastBlock, 0, remLen);
			try {
				byte[] buf = cipher.Update(bytes, 0, updateSize);
				try {
					baos.Write(buf);
				}
				finally {
					Arrays.Fill(buf, unchecked((byte)(0)));
					// get rid of sensitive data a.s.a.p.
				}
				buf = cipher.DoFinal(lastBlock);
				try {
					baos.Write(buf);
				}
				finally {
					Arrays.Fill(buf, unchecked((byte)(0)));
					// get rid of sensitive data a.s.a.p.
				}
			}
			finally {
				baos.Close();
			}
		}
		finally {
			Arrays.Fill(lastBlock, unchecked((byte)(0)));
		}
		return baos.ToByteArray();
	}

	public abstract byte[] ApplyPrivateKeyCipher(byte[] a0, PrivateKeyEncryptionContext a1, bool a2);

	public abstract List<int?> GetSupportedKeySizes();
}
