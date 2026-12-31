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
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICipherFactory = SshdSharp.Common.Cipher.ICipherFactory;
using INamedResource = SshdSharp.Common.INamedResource;
using IOpenSSHKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.IOpenSSHKdfOptions;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class BCryptKdfOptions : IOpenSSHKdfOptions {
	public const string NAME = "bcrypt";

	/// <summary>
	/// Various discussions on the net seem to indicate that 64 is the value at which many computers seem to slow down
	/// noticeably, so we are rather generous here. The default value (unless overridden by the <c>-a</c> parameter to
	/// the <c>ssh-keygen</c> command) is usually 16.
	/// </summary>
	[Sharpen.JavaName("DEFAULT_MAX_ROUNDS")] public const int DefaultMaxRounds = 0xFF;

	[Sharpen.JavaName("MAX_ROUNDS_HOLDER")] private static readonly AtomicInteger MaxRoundsHolder = new AtomicInteger(DefaultMaxRounds);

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
		byte[] saltValue = Salt;
		int actualSaltLength = NumberUtils.Length(saltValue);
		if (actualSaltLength != expectedSaltLength) {
			throw new StreamCorruptedException("Mismatched salt data length:" + " expected=" + expectedSaltLength + ", actual=" + actualSaltLength);
		}
	}

	protected internal virtual void Initialize(InputStream stream, int maxSaltSize) {
		Salt = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(stream, maxSaltSize);
		NumRounds = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeInt(stream);
	}

	public virtual bool IsEncrypted => true;

	public virtual byte[] DecodePrivateKeyBytes(ISessionContext session, INamedResource resourceKey, ICipherFactory cipherSpec, byte[] privateDataBytes, string password) {
		if (NumberUtils.IsEmpty(privateDataBytes)) {
			return privateDataBytes;
		}
		int blockSize = cipherSpec.CipherBlockSize;
		if ((privateDataBytes.Length % blockSize) != 0) {
			throw new StreamCorruptedException("Encrypted data size (" + privateDataBytes.Length + ")" + " is not aligned to  " + cipherSpec.Name + " block size (" + blockSize + ")");
		}
		// Get cipher key & IV sizes.
		int keySize = cipherSpec.KdfSize;
		int ivSize = cipherSpec.IVSize;
		bool isChaCha = BuiltinCiphers.Constants.Cc20p1305Openssh.Equals(cipherSpec.Name);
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
			ICipher cipher = cipherSpec.Create();
			// cipher.update() does an in-place decryption, so copy the encrypted data
			sensitive = Arrays.CopyOf(privateDataBytes, privateDataBytes.Length);
			int macLength = cipherSpec.AuthenticationTagSize;
			cipher.Init(ICipher.Mode.Decrypt, kv, iv);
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
		bcrypt.Pbkdf(password, Salt, NumRounds, output);
	}

	public string Name => NAME;

	public virtual byte[] Salt {
		get {
			return NumberUtils.EmptyIfNull(salt);
		}
		set {
			this.salt = NumberUtils.EmptyIfNull(value);
		}
	}

	public virtual int NumRounds {
		get {
			return numRounds;
		}
		set {
			int maxAllowed = GetMaxAllowedRounds();
			if ((value <= 0) || (value > maxAllowed)) {
				throw new BCryptKdfOptions.BCryptBadRoundsException(value, "Bad rounds value (" + value + ") - max. allowed " + maxAllowed);
			}
			this.numRounds = value;
		}
	}

	public override int GetHashCode() {
		return 31 * NumRounds + Arrays.HashCode(Salt);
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
		return (NumRounds == other.NumRounds) && Arrays.Equals(Salt, other.Salt);
	}

	public override string ToString() {
		return Name + ": rounds=" + NumRounds + ", salt=" + BufferUtils.ToHex(':', Salt);
	}

	public static int GetMaxAllowedRounds() {
		return MaxRoundsHolder.Get();
	}

	public static void SetMaxAllowedRounds(int value) {
		ValidateUtils.CheckTrue(value > 0, "Invalid max. rounds value: %d", value);
		MaxRoundsHolder.Set(value);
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

		public virtual int Rounds => rounds;
	}
}
