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
namespace SshdSharp.Common.Config.Keys.Writer.Openssh;

using Sharpen;
using AESPrivateKeyObfuscator = SshdSharp.Common.Config.Keys.Loader.AESPrivateKeyObfuscator;
using BCrypt = SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf.BCrypt;
using BCryptKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf.BCryptKdfOptions;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICipherInformation = SshdSharp.Common.Cipher.ICipherInformation;
using IRandom = SshdSharp.Common.Random.IRandom;
using JceRandom = SshdSharp.Common.Random.JceRandom;
using JceRandomFactory = SshdSharp.Common.Random.JceRandomFactory;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSSHKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.Openssh.OpenSSHKeyPairResourceParser;
using OpenSSHParserContext = SshdSharp.Common.Config.Keys.Loader.Openssh.OpenSSHParserContext;
using PrivateKeyEncryptionContext = SshdSharp.Common.Config.Keys.Loader.PrivateKeyEncryptionContext;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <summary>
/// A <see cref="global::SshdSharp.Common.Config.Keys.Writer.IKeyPairResourceWriter{OPTIONS}"/> for writing keys in the modern OpenSSH format, using the OpenBSD bcrypt KDF for
/// passphrase-protected encrypted private keys.
/// </summary>
public class OpenSSHKeyPairResourceWriter : global::SshdSharp.Common.Config.Keys.Writer.IKeyPairResourceWriter<OpenSSHKeyEncryptionContext> {
	[Sharpen.JavaName("DASHES")] public const string Dashes = "-----";

	//$NON-NLS-1$
	[Sharpen.JavaName("LINE_LENGTH")] public const int LineLength = 70;

	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSSHKeyPairResourceWriter Instance = new OpenSSHKeyPairResourceWriter();

	[Sharpen.JavaName("VERTICALSPACE")] private static readonly Pattern Verticalspace = Pattern.Compile("\\v");

	//$NON-NLS-1$
	public OpenSSHKeyPairResourceWriter() {
	}

	public virtual void WritePrivateKey(KeyPair key, string comment, OpenSSHKeyEncryptionContext options, OutputStream @out) {
		Objects.RequireNonNull<KeyPair>(key, "Cannot write null key");
		string keyType = KeyUtils.GetKeyType(key);
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			throw new GeneralSecurityException("Unsupported key: " + key.GetType().GetName());
		}
		OpenSSHKeyEncryptionContext opt = DetermineEncryption(options);
		// See https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.key
		Write(@out, Dashes + OpenSSHKeyPairResourceParser.BeginMarker + Dashes);
		// $NON-NLS-1$
		// OpenSSH expects a single \n here, not a system line terminator!
		@out.Write('\n');
		string cipherName = OpenSSHParserContext.NoneCipher;
		int blockSize = 8;
		// OpenSSH "none" cipher has block size 8
		if (opt != null) {
			cipherName = opt.CipherFactoryName;
			ICipherInformation spec = BuiltinCiphers.FromFactoryName(cipherName);
			if (spec == null) {
				// Internal error, no translation
				throw new System.ArgumentException("Unsupported cipher " + cipherName);
				//$NON-NLS-1$
			}
			blockSize = spec.CipherBlockSize;
		}
		byte[] privateBytes = EncodePrivateKey(key, keyType, blockSize, comment);
		string kdfName = OpenSSHParserContext.NoneCipher;
		byte[] kdfOptions = GenericUtils.EmptyByteArray;
		try {
			using (SecureByteArrayOutputStream bytes = new SecureByteArrayOutputStream())
			{
				Write(bytes, OpenSSHKeyPairResourceParser.AuthMagic);
				bytes.Write(0);
				if (opt != null) {
					OpenSSHKeyPairResourceWriter.KeyEncryptor encryptor = new OpenSSHKeyPairResourceWriter.KeyEncryptor(opt);
					opt.PrivateKeyObfuscator = encryptor;
					byte[] encodedBytes = encryptor.ApplyPrivateKeyCipher(privateBytes, opt, true);
					Arrays.Fill(privateBytes, unchecked((byte)(0)));
					privateBytes = encodedBytes;
					kdfName = BCryptKdfOptions.NAME;
					kdfOptions = encryptor.KdfOptions;
				}
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(bytes, cipherName);
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(bytes, kdfName);
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(bytes, kdfOptions);
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeInt(bytes, 1);
				// 1 key only.
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(bytes, EncodePublicKey(key.GetPublic(), keyType));
				global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(bytes, privateBytes);
				Write(@out, bytes.ToByteArray(), LineLength);
			}
		}
		finally {
			Arrays.Fill(privateBytes, unchecked((byte)(0)));
		}
		Write(@out, Dashes + OpenSSHKeyPairResourceParser.EndMarker + Dashes);
		// $NON-NLS-1$
		@out.Write('\n');
	}

	public static OpenSSHKeyEncryptionContext DetermineEncryption(OpenSSHKeyEncryptionContext options) {
		CharSequence password = (options == null) ? null : Strings.Chars(options.Password);
		if (GenericUtils.IsEmpty(password)) {
			return null;
		}
		for (int pos = 0, len = password.Length(); pos < len; pos++) {
			char ch = password.CharAt(pos);
			if (!Character.IsWhitespace(ch)) {
				return options;
			}
		}
		return null;
	}

	public static byte[] EncodePrivateKey(KeyPair key, string keyType, int blockSize, string comment) {
		using (SecureByteArrayOutputStream @out = new SecureByteArrayOutputStream())
		{
			int check = JceRandom.GetGlobalInstance().NextInt();
			global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeInt(@out, check);
			global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeInt(@out, check);
			global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(@out, keyType);
			global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> encoder = (global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>)(object)OpenSSHKeyPairResourceParser.GetPrivateKeyEntryDecoder(keyType);
			if (encoder.EncodePrivateKey(@out, key.GetPrivate(), key.GetPublic()) == null) {
				throw new GeneralSecurityException("Cannot encode key of type " + keyType);
			}
			global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeString(@out, comment == null ? "" : comment);
			//$NON-NLS-1$
			if (blockSize > 1) {
				// Padding
				int size = @out.Size();
				int extra = size % blockSize;
				if (extra != 0) {
					for (int i = 1; i <= blockSize - extra; i++) {
						@out.Write(i & 0xFF);
					}
				}
			}
			return @out.ToByteArray();
		}
	}

	public static byte[] EncodePublicKey(PublicKey key, string keyType) {
		global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = (global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PublicKey, PrivateKey>)(object)KeyUtils.GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new GeneralSecurityException("Unknown key type: " + keyType);
		}
		using (ByteArrayOutputStream @out = new ByteArrayOutputStream())
		{
			decoder.EncodePublicKey(@out, key);
			return @out.ToByteArray();
		}
	}

	public static void Write(OutputStream @out, byte[] bytes, int lineLength) {
		byte[] encoded = Base64.GetEncoder().Encode(bytes);
		Arrays.Fill(bytes, unchecked((byte)(0)));
		try {
			int last = encoded.Length;
			for (int i = 0; i < last; i += lineLength) {
				if ((i + lineLength) <= last) {
					@out.Write(encoded, i, lineLength);
				}
				else {
					@out.Write(encoded, i, last - i);
				}
				@out.Write('\n');
			}
		}
		finally {
			Arrays.Fill(encoded, unchecked((byte)(0)));
		}
	}

	/// <summary>
	/// Writes the public key in the single-line OpenSSH format "key-type pub-key comment" without terminating line
	/// ending. If the comment has multiple lines, only the first line is written.
	/// </summary>
	public virtual void WritePublicKey(PublicKey key, string comment, OutputStream @out) {
		StringBuilder b = new StringBuilder(82);
		PublicKeyEntry.AppendPublicKeyEntry<StringBuilder>(b, key);
		// Append first line of comment - if available
		string line = FirstLine(comment);
		if (GenericUtils.IsNotEmpty(Strings.Chars(line))) {
			b.Append(' ').Append(line);
		}
		Write(@out, b.ToString());
	}

	public static string FirstLine(string text) {
		if (GenericUtils.IsNotEmpty(Strings.Chars(text))) {
			Matcher m = Verticalspace.Matcher(Strings.Chars(text));
			if (m.Find()) {
				return text.SubstringTo(0, m.Start()).TrimAscii();
			}
		}
		return text;
	}

	public static void Write(OutputStream @out, string s) {
		@out.Write(s.GetBytes(StandardCharsets.UTF_8));
	}

	/// <summary>A key encryptor for modern-style OpenSSH private keys using the bcrypt KDF.</summary>
	public class KeyEncryptor : AESPrivateKeyObfuscator {
		[Sharpen.JavaName("BCRYPT_SALT_LENGTH")] public const int BcryptSaltLength = 16;

		protected internal readonly OpenSSHKeyEncryptionContext options;

		internal byte[] kdfOptions;

		public KeyEncryptor(OpenSSHKeyEncryptionContext options) {
			this.options = Objects.RequireNonNull<OpenSSHKeyEncryptionContext>(options);
		}

		/// <summary>
		/// Retrieves the KDF options used. Valid only after
		/// <see cref="OpenSSHKeyPairResourceWriter.KeyEncryptor.DeriveEncryptionKey"/> has been called.
		/// </summary>
		/// <value>the number of KDF rounds applied</value>
		public virtual byte[] KdfOptions => kdfOptions;

		/// <summary>
		/// Derives an encryption key and set the IV on the <c>context</c> from the passphase provided by the context
		/// using the OpenBSD <see cref="BCrypt"/> KDF.
		/// </summary>
		/// <param name="context">
		/// for the encryption, provides the passphrase and transports other encryption-related
		///                   information including the IV
		/// </param>
		/// <param name="keyLength">number of key bytes to generate</param>
		/// <returns><c>keyLength</c> bytes to use as encryption key</returns>
		protected internal override byte[] DeriveEncryptionKey(PrivateKeyEncryptionContext context, int keyLength) {
			if (SecurityUtils.IsFipsMode()) {
				throw new NoSuchAlgorithmException(BCryptKdfOptions.NAME + " is disabled in FIPS mode");
			}
			byte[] iv = context.InitVector;
			if (iv == null) {
				iv = GenerateInitializationVector(context);
			}
			byte[] salt = new byte[BcryptSaltLength];
			IRandom random = JceRandomFactory.Instance.Create();
			random.Fill(salt);
			byte[] kdfOutput = new byte[keyLength + iv.Length];
			BCrypt bcrypt = new BCrypt();
			// "kdf" collects the salt and number of rounds; not sensitive data.
			try {
				using (ByteArrayOutputStream kdf = new ByteArrayOutputStream())
				{
					int rounds = options.KdfRounds;
					byte[] pwd = Convert(options.Password);
					try {
						bcrypt.Pbkdf(pwd, salt, rounds, kdfOutput);
					}
					finally {
						if (pwd != null) {
							Arrays.Fill(pwd, unchecked((byte)(0)));
						}
					}
					global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(kdf, salt);
					global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeInt(kdf, rounds);
					kdfOptions = kdf.ToByteArray();
					context.SetInitVector(Arrays.CopyOfRange(kdfOutput, keyLength, kdfOutput.Length));
					return Arrays.CopyOf(kdfOutput, keyLength);
				}
			}
			finally {
				Arrays.Fill(kdfOutput, unchecked((byte)(0)));
				// Contains the IV at the end
			}
		}

		protected internal virtual byte[] Convert(string password) {
			if (GenericUtils.IsEmpty(Strings.Chars(password))) {
				return GenericUtils.EmptyByteArray;
			}
			char[] pass = password.ToCharArray();
			ByteBuffer bytes;
			try {
				bytes = StandardCharsets.UTF_8.Encode(CharBuffer.Wrap(pass));
			}
			finally {
				Arrays.Fill(pass, '\u0000');
			}
			byte[] pwd = new byte[bytes.Remaining()];
			bytes.Get(pwd);
			if (bytes.HasArray()) {
				Arrays.Fill(bytes.Array(), unchecked((byte)(0)));
			}
			return pwd;
		}
	}
}
