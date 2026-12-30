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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf;

using Sharpen;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using CipherFactory = SshdSharp.Common.Cipher.CipherFactory;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using OpenSSHKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.OpenSSHKdfOptions;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BCryptKdfOptions : OpenSSHKdfOptions {
	public const string NAME = "bcrypt";

	/*
	 * Various discussions on the net seem to indicate that 64 is the value at which many computers seem to slow down
	 * noticeably, so we are rather generous here. The default value (unless overridden by the {@code -a} parameter to
	 * the {@code ssh-keygen} command) is usually 16.
	 */
	public const int DEFAULT_MAX_ROUNDS = 0xFF;

	private static readonly AtomicInteger MAX_ROUNDS_HOLDER = new AtomicInteger(DEFAULT_MAX_ROUNDS);

	private byte[] salt;

	private int numRounds;

	public BCryptKdfOptions() {
	}

	public virtual void Initialize(string name, byte[] kdfOptions) {
		if (!NAME.EqualsIgnoreCase(name)) {
			throw new StreamCorruptedException("Mismatched KDF name: " + name);
		}
		if (NumberUtils.IsEmpty(kdfOptions)) {
			throw new StreamCorruptedException("Missing KDF options for " + name);
		}
		// Minus 8: 4 bytes for the RLE of the salt itself, plus 4 bytes for the rounds
		int expectedSaltLength = kdfOptions.Length - 2 * Integer.BYTES;
		using (InputStream stream = new ByteArrayInputStream(kdfOptions))
		{
			Initialize(stream, expectedSaltLength);
		}
		byte[] saltValue = GetSalt();
		int actualSaltLength = NumberUtils.Length(saltValue);
		if (actualSaltLength != expectedSaltLength) {
			throw new StreamCorruptedException("Mismatched salt data length:" + " expected=" + expectedSaltLength + ", actual=" + actualSaltLength);
		}
	}

	protected internal virtual void Initialize(InputStream stream, int maxSaltSize) {
		SetSalt(global::SshdSharp.Common.Config.Keys.KeyEntryResolver.ReadRLEBytes(stream, maxSaltSize));
		SetNumRounds(global::SshdSharp.Common.Config.Keys.KeyEntryResolver.DecodeInt(stream));
	}

	public virtual bool IsEncrypted() {
		return true;
	}

	public virtual byte[] DecodePrivateKeyBytes(SessionContext session, NamedResource resourceKey, CipherFactory cipherSpec, byte[] privateDataBytes, string password) {
		if (NumberUtils.IsEmpty(privateDataBytes)) {
			return privateDataBytes;
		}
		int blockSize = cipherSpec.GetCipherBlockSize();
		if ((privateDataBytes.Length % blockSize) != 0) {
			throw new StreamCorruptedException("Encrypted data size (" + privateDataBytes.Length + ")" + " is not aligned to  " + cipherSpec.GetName() + " block size (" + blockSize + ")");
		}
		// Get cipher key & IV sizes.
		int keySize = cipherSpec.GetKdfSize();
		int ivSize = cipherSpec.GetIVSize();
		bool isChaCha = BuiltinCiphers.Constants.CC20P1305_OPENSSH.Equals(cipherSpec.GetName());
		byte[] kv = null;
		byte[] iv = null;
		byte[] sensitive = null;
		byte[] cipherInput = new byte[isChaCha ? keySize : (keySize + ivSize)];
		byte[] pwd = password.GetBytes(StandardCharsets.UTF_8);
		try {
			BcryptKdf(pwd, cipherInput);
			kv = Arrays.CopyOf(cipherInput, keySize);
			iv = new byte[ivSize];
			// openSSH uses no IV (all zeroes) for chacha20-poly1305.
			if (!isChaCha) {
				JavaSystem.Arraycopy(cipherInput, keySize, iv, 0, ivSize);
			}
			Cipher cipher = cipherSpec.Create();
			// cipher.update() does an in-place decryption, so copy the encrypted data
			sensitive = Arrays.CopyOf(privateDataBytes, privateDataBytes.Length);
			int macLength = cipherSpec.GetAuthenticationTagSize();
			cipher.Init(Cipher.Mode.Decrypt, kv, iv);
			cipher.Update(sensitive, 0, sensitive.Length - macLength);
			if (macLength == 0) {
				// Avoid an extra copy
				byte[] result = sensitive;
				sensitive = null;
				// Don't clear in finalization
				return result;
			}
			return Arrays.CopyOf(sensitive, sensitive.Length - macLength);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			System.Exception t = ExceptionUtils.PeelException(e);
			System.Exception err = null;
			if ((t is System.IO.IOException) || (t is GeneralSecurityException)) {
				err = t;
			}
			else {
				t = ExceptionUtils.ResolveExceptionCause(e);
				if ((t is System.IO.IOException) || (t is GeneralSecurityException)) {
					err = t;
				}
			}
			if (err is System.IO.IOException) {
				throw (System.IO.IOException)err;
			}
			else if (err is GeneralSecurityException) {
				throw (GeneralSecurityException)err;
			}
			else {
				throw e;
			}
		}
		catch (System.IO.IOException e) {
			throw e;
		}
		catch (GeneralSecurityException e) {
			throw e;
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			throw new GeneralSecurityException(e);
		}
		finally {
			Arrays.Fill(pwd, unchecked((byte)(0)));
			Arrays.Fill(cipherInput, unchecked((byte)(0)));
			if (kv != null) {
				Arrays.Fill(kv, unchecked((byte)(0)));
			}
			if (iv != null) {
				Arrays.Fill(iv, unchecked((byte)(0)));
			}
			if (sensitive != null) {
				Arrays.Fill(sensitive, unchecked((byte)(0)));
			}
		}
	}

	protected internal virtual void BcryptKdf(byte[] password, byte[] output) {
		BCrypt bcrypt = new BCrypt();
		bcrypt.Pbkdf(password, GetSalt(), GetNumRounds(), output);
	}

	public string GetName() {
		return NAME;
	}

	public virtual byte[] GetSalt() {
		return NumberUtils.EmptyIfNull(salt);
	}

	public virtual void SetSalt(byte[] salt) {
		this.salt = NumberUtils.EmptyIfNull(salt);
	}

	public virtual int GetNumRounds() {
		return numRounds;
	}

	public virtual void SetNumRounds(int numRounds) {
		int maxAllowed = GetMaxAllowedRounds();
		if ((numRounds <= 0) || (numRounds > maxAllowed)) {
			throw new BCryptKdfOptions.BCryptBadRoundsException(numRounds, "Bad rounds value (" + numRounds + ") - max. allowed " + maxAllowed);
		}
		this.numRounds = numRounds;
	}

	public override int GetHashCode() {
		return 31 * GetNumRounds() + Arrays.HashCode(GetSalt());
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		BCryptKdfOptions other = (BCryptKdfOptions)obj;
		return (GetNumRounds() == other.GetNumRounds()) && Arrays.Equals(GetSalt(), other.GetSalt());
	}

	public override string ToString() {
		return GetName() + ": rounds=" + GetNumRounds() + ", salt=" + BufferUtils.ToHex(':', GetSalt());
	}

	public static int GetMaxAllowedRounds() {
		return MAX_ROUNDS_HOLDER.Get();
	}

	public static void SetMaxAllowedRounds(int value) {
		ValidateUtils.CheckTrue(value > 0, "Invalid max. rounds value: %d", value);
		MAX_ROUNDS_HOLDER.Set(value);
	}

	public class BCryptBadRoundsException : RuntimeSshException {
		internal readonly int rounds;

		public BCryptBadRoundsException(int rounds) : this(rounds, "Bad rounds value: " + rounds) {
		}

		public BCryptBadRoundsException(int rounds, string message) : this(rounds, message, null) {
		}

		public BCryptBadRoundsException(int rounds, string message, System.Exception reason) : base(message, reason) {
			this.rounds = rounds;
		}

		public virtual int GetRounds() {
			return rounds;
		}
	}
}
