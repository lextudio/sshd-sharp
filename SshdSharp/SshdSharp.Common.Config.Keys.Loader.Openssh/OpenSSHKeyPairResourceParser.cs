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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh;

using Sharpen;
using AbstractKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.AbstractKeyPairResourceParser;
using BCryptKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf.BCryptKdfOptions;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICipherFactory = SshdSharp.Common.Cipher.ICipherFactory;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairResourceLoader = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceLoader;
using IKeyTypeNamesSupport = SshdSharp.Common.Config.Keys.IKeyTypeNamesSupport;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using RawKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf.RawKdfOptions;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Basic support for OpenSSH
/// key file(s)
/// </summary>
public class OpenSSHKeyPairResourceParser : AbstractKeyPairResourceParser {
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN OPENSSH PRIVATE KEY";

	public static readonly List<string> BEGINNERS;

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END OPENSSH PRIVATE KEY";

	public static readonly List<string> ENDERS;

	[Sharpen.JavaName("AUTH_MAGIC")] public const string AuthMagic = "openssh-key-v1";

	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSSHKeyPairResourceParser Instance;

	[Sharpen.JavaName("AUTH_MAGIC_BYTES")] private static readonly byte[] AuthMagicBytes;

	[Sharpen.JavaName("BY_KEY_TYPE_DECODERS_MAP")] private static readonly Map<string, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>> ByKeyTypeDecodersMap;

	[Sharpen.JavaName("BY_KEY_CLASS_DECODERS_MAP")] private static readonly Map<System.Type, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>> ByKeyClassDecodersMap;

	public OpenSSHKeyPairResourceParser() : base(BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		bool debugEnabled = log.IsDebugEnabled();
		stream = ValidateStreamMagicMarker<InputStream>(session, resourceKey, stream);
		string cipher = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(stream, IKeyPairResourceLoader.MaxCipherNameLength);
		IOpenSSHKdfOptions kdfOptions = ResolveKdfOptions(session, resourceKey, beginMarker, endMarker, stream, headers);
		OpenSSHParserContext context = new OpenSSHParserContext(cipher, kdfOptions);
		int numKeys = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeInt(stream);
		if (numKeys <= 0) {
			if (debugEnabled) {
				log.Debug("extractKeyPairs({}) no encoded keys for context={}", resourceKey, context);
			}
			return Collections.EmptyList<KeyPair>();
		}
		if (debugEnabled) {
			log.Debug("extractKeyPairs({}) decode {} keys using context={}", resourceKey, numKeys, context);
		}
		List<PublicKey> publicKeys = new ArrayList<PublicKey>(numKeys);
		bool traceEnabled = log.IsTraceEnabled();
		for (int index = 1; index <= numKeys; index++) {
			PublicKey pubKey = ReadPublicKey(session, resourceKey, context, stream, headers);
			ValidateUtils.CheckNotNull<PublicKey>(pubKey, "Empty public key #%d in %s", index, resourceKey);
			if (traceEnabled) {
				log.Trace("extractKeyPairs({}) read public key #{}: {} {}", resourceKey, index, KeyUtils.GetKeyType(pubKey), KeyUtils.GetFingerPrint(pubKey));
			}
			publicKeys.Add(pubKey);
		}
		if (!context.IsEncrypted) {
			byte[] privateData = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(stream, IKeyPairResourceLoader.MaxPrivateKeyDataSize);
			try {
				using (InputStream bais = new ByteArrayInputStream(privateData))
				{
					return ReadPrivateKeys(session, resourceKey, context, publicKeys, passwordProvider, bais);
				}
			}
			finally {
				Arrays.Fill(privateData, unchecked((byte)(0)));
			}
		}
		if (passwordProvider == null) {
			throw new FailedLoginException("No password provider for encrypted key in " + resourceKey);
		}
		ICipherFactory cipherSpec = BuiltinCiphers.ResolveFactory(cipher);
		if (cipherSpec == null || !cipherSpec.IsSupported) {
			throw new NoSuchAlgorithmException("Unsupported cipher: " + cipher + " for encrypted key in " + resourceKey);
		}
		byte[] encryptedData;
		if (cipherSpec.AuthenticationTagSize > 0) {
			// If an AEAD algorithm is used, openSSH simply puts the AT after the RLE-encoded encrypted data. It is not
			// included in the RLE (i.e., the length does not include the AT size). The ciphers do expect the AT (MAC)
			// to follow the payload data.
			int authTokenLength = cipherSpec.AuthenticationTagSize;
			int encryptedLength = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeInt(stream);
			if (encryptedLength < 0) {
				throw new StreamCorruptedException("Key length " + encryptedLength + " negative for encrypted key in " + resourceKey);
			}
			else if (encryptedLength > IKeyPairResourceLoader.MaxPrivateKeyDataSize) {
				throw new StreamCorruptedException("Key length " + encryptedLength + " > allowed maximum " + IKeyPairResourceLoader.MaxPrivateKeyDataSize + " for encrypted key in " + resourceKey);
			}
			encryptedData = new byte[encryptedLength + authTokenLength];
			IoUtils.ReadFully(stream, encryptedData);
		}
		else {
			encryptedData = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(stream, IKeyPairResourceLoader.MaxPrivateKeyDataSize);
		}
		Collection<KeyPair> keys = passwordProvider.Decode<List<KeyPair>>(session, resourceKey, new IFilePasswordProvider.DecoderLambda<List<KeyPair>>((pwd) => {
			byte[] decryptedData = kdfOptions.DecodePrivateKeyBytes(session, resourceKey, cipherSpec, encryptedData, pwd);
			try {
				using (InputStream bais = new ByteArrayInputStream(decryptedData))
				{
					return ReadPrivateKeys(session, resourceKey, context, publicKeys, passwordProvider, bais);
				}
			}
			finally {
				Arrays.Fill(decryptedData, unchecked((byte)(0)));
			}
		}));
		return keys == null ? Collections.EmptyList<KeyPair>() : keys;
	}

	protected internal virtual IOpenSSHKdfOptions ResolveKdfOptions(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, InputStream stream, Map<string, string> headers) {
		string kdfName = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(stream, IOpenSSHKdfOptions.MaxKdfNameLength);
		byte[] kdfOptions = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(stream, IOpenSSHKdfOptions.MaxKdfOptionsSize);
		IOpenSSHKdfOptions options;
		// TODO define a factory class where users can register extra KDF options
		if (BCryptKdfOptions.NAME.EqualsIgnoreCase(kdfName)) {
			if (SecurityUtils.IsFipsMode()) {
				throw new NoSuchAlgorithmException(BCryptKdfOptions.NAME + " is disabled in FIPS mode");
			}
			options = new BCryptKdfOptions();
		}
		else {
			options = new RawKdfOptions();
		}
		options.Initialize(kdfName, kdfOptions);
		return options;
	}

	protected internal virtual PublicKey ReadPublicKey(ISessionContext session, INamedResource resourceKey, OpenSSHParserContext context, InputStream stream, Map<string, string> headers) {
		byte[] keyData = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(stream, IKeyPairResourceLoader.MaxPublicKeyDataSize);
		using (InputStream bais = new ByteArrayInputStream(keyData))
		{
			string keyType = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(bais, IKeyPairResourceLoader.MaxKeyTypeNameLength);
			global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = KeyUtils.GetPublicKeyEntryDecoder(keyType);
			if (decoder == null) {
				throw new NoSuchAlgorithmException("Unsupported key type (" + keyType + ") in " + resourceKey);
			}
			return decoder.DecodePublicKey(session, keyType, bais, headers);
		}
	}

	/*
	 * NOTE: called AFTER decrypting the original bytes, however we still propagate the password provider - just in case
	 * some "sub-encryption" is detected
	 */
	protected internal virtual List<KeyPair> ReadPrivateKeys<T0_>(ISessionContext session, INamedResource resourceKey, OpenSSHParserContext context, Collection<T0_> publicKeys, IFilePasswordProvider passwordProvider, InputStream stream) where T0_ : class, PublicKey {
		if (GenericUtils.IsEmpty(publicKeys)) {
			return Collections.EmptyList<KeyPair>();
		}
		bool traceEnabled = log.IsTraceEnabled();
		int check1 = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeInt(stream);
		int check2 = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeInt(stream);
		if (traceEnabled) {
			log.Trace("readPrivateKeys({}) check1=0x{}, check2=0x{}", resourceKey, Integer.ToHexString(check1), Integer.ToHexString(check2));
		}
		/*
		 * According to the documentation:
		 *
		 * Before the key is encrypted, a random integer is assigned to both checkint fields so successful decryption
		 * can be quickly checked by verifying that both checkint fields hold the same value.
		 */
		if (check1 != check2) {
			throw new StreamCorruptedException("Mismatched private key check values (" + Integer.ToHexString(check1) + "/" + Integer.ToHexString(check2) + ") in " + resourceKey);
		}
		List<KeyPair> keyPairs = new ArrayList<KeyPair>(publicKeys.Size());
		foreach (PublicKey pubKey in publicKeys) {
			string pubType = KeyUtils.GetKeyType(pubKey);
			int keyIndex = keyPairs.Size() + 1;
			if (traceEnabled) {
				log.Trace("extractKeyPairs({}) read private key #{}: {}", resourceKey, keyIndex, pubType);
			}
			Map.Entry<PrivateKey, string> prvData = ReadPrivateKey(session, resourceKey, context, pubType, passwordProvider, stream);
			PrivateKey prvKey = (prvData == null) ? null : prvData.GetKey();
			ValidateUtils.CheckNotNull<PrivateKey>(prvKey, "Empty private key #%d in %s", keyIndex, resourceKey);
			string prvType = KeyUtils.GetKeyType(prvKey);
			ValidateUtils.CheckTrue(Objects.Equals(pubType, prvType), "Mismatched public (%s) vs. private (%s) key type #%d in %s", pubType, prvType, keyIndex, resourceKey);
			if (traceEnabled) {
				log.Trace("extractKeyPairs({}) add private key #{}: {} {}", resourceKey, keyIndex, prvType, prvData.GetValue());
			}
			keyPairs.Add(new KeyPair(pubKey, prvKey));
		}
		return keyPairs;
	}

	protected internal virtual Map.Entry<PrivateKey, string> ReadPrivateKey(ISessionContext session, INamedResource resourceKey, OpenSSHParserContext context, string keyType, IFilePasswordProvider passwordProvider, InputStream stream) {
		string prvType = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(stream, IKeyPairResourceLoader.MaxKeyTypeNameLength);
		if (!Objects.Equals(keyType, prvType)) {
			throw new StreamCorruptedException("Mismatched private key type: " + ", expected=" + keyType + ", actual=" + prvType + " in " + resourceKey);
		}
		global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> decoder = GetPrivateKeyEntryDecoder(prvType);
		if (decoder == null) {
			throw new NoSuchAlgorithmException("Unsupported key type (" + prvType + ") in " + resourceKey);
		}
		PrivateKey prvKey = decoder.DecodePrivateKey(session, prvType, passwordProvider, stream);
		if (prvKey == null) {
			throw new InvalidKeyException("Cannot parse key type (" + prvType + ") in " + resourceKey);
		}
		string comment = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeString(stream, IKeyPairResourceLoader.MaxKeyCommentLength);
		return new AbstractMap.SimpleImmutableEntry<PrivateKey, string>(prvKey, comment);
	}

	protected internal virtual S ValidateStreamMagicMarker<S>(ISessionContext session, INamedResource resourceKey, S stream) where S : InputStream {
		byte[] actual = new byte[AuthMagicBytes.Length];
		IoUtils.ReadFully(stream, actual);
		if (!Arrays.Equals(AuthMagicBytes, actual)) {
			throw new StreamCorruptedException(resourceKey + ": Mismatched magic marker value: " + BufferUtils.ToHex(':', actual));
		}
		int eos = stream.Read();
		if (eos == -1) {
			throw new System.IO.EndOfStreamException(resourceKey + ": Premature EOF after magic marker value");
		}
		if (eos != 0) {
			throw new StreamCorruptedException(resourceKey + ": Missing EOS after magic marker value: 0x" + Integer.ToHexString(eos));
		}
		return stream;
	}

	/// <param name="decoder">The decoder to register</param>
	/// <exception cref="System.ArgumentException">if no decoder or not key type or no supported names for the decoder</exception>
	/// <seealso cref="global::SshdSharp.Common.Config.Keys.IIdentityResourceLoader{PUB,PRV}.PublicKeyType"/>
	/// <seealso cref="IKeyTypeNamesSupport.SupportedKeyTypes"/>
	public static void RegisterPrivateKeyEntryDecoder(global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		System.Type pubType = Objects.RequireNonNull<System.Type>(decoder.PublicKeyType, "No public key type declared");
		System.Type prvType = Objects.RequireNonNull<System.Type>(decoder.PrivateKeyType, "No private key type declared");
		lock (ByKeyClassDecodersMap) {
			ByKeyClassDecodersMap.Put(pubType, decoder);
			ByKeyClassDecodersMap.Put(prvType, decoder);
		}
		Collection<string> names = ValidateUtils.CheckNotNullAndNotEmpty<string, NavigableSet<string>>(decoder.SupportedKeyTypes, "No supported key type");
		lock (ByKeyTypeDecodersMap) {
			foreach (string n in names) {
				global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> prev = ByKeyTypeDecodersMap.Put(n, decoder);
				if (prev != null) {
					// noinspection UnnecessaryContinue
					continue;
					// debug breakpoint
				}
			}
		}
	}

	/// <param name="keyType">
	/// The <c>OpenSSH</c> key type string - e.g., <c>ssh-rsa, ssh-dss</c> - ignored if
	///                 <c>null</c>/empty
	/// </param>
	/// <returns>
	/// The registered <see cref="global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder{PUB,PRV}"/> or {code null} if not found
	/// </returns>
	public static global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> GetPrivateKeyEntryDecoder(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return null;
		}
		lock (ByKeyTypeDecodersMap) {
			return ByKeyTypeDecodersMap.Get(keyType);
		}
	}

	/// <param name="kp">The <c>KeyPair</c> to examine - ignored if <c>null</c></param>
	/// <returns>
	/// The matching <see cref="global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder{PUB,PRV}"/> provided both the public and private keys have the
	///            same decoder - <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="OpenSSHKeyPairResourceParser.GetPrivateKeyEntryDecoder"/>
	public static global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> GetPrivateKeyEntryDecoder(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> d1 = GetPrivateKeyEntryDecoder(kp.GetPublic());
		global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> d2 = GetPrivateKeyEntryDecoder(kp.GetPrivate());
		if (d1 == d2) {
			return d1;
		}
		else {
			return null;
			// some kind of mixed keys...
		}
	}

	/// <param name="key">The <c>Key</c> (public or private) - ignored if <c>null</c></param>
	/// <returns>
	/// The registered <see cref="global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder{PUB,PRV}"/> for this key or {code null} if no match found
	/// </returns>
	/// <seealso cref="OpenSSHKeyPairResourceParser.GetPrivateKeyEntryDecoder"/>
	public static global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> GetPrivateKeyEntryDecoder(Key key) {
		if (key == null) {
			return null;
		}
		else {
			return GetPrivateKeyEntryDecoder(key.GetType());
		}
	}

	/// <param name="keyType">The key <c>Class</c> - ignored if <c>null</c> or not a <c>Key</c> compatible type</param>
	/// <returns>
	/// The registered <see cref="global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder{PUB,PRV}"/> or {code null} if no match found
	/// </returns>
	public static global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> GetPrivateKeyEntryDecoder(System.Type keyType) {
		if ((keyType == null) || (!(typeof(Key)).IsAssignableFrom(keyType))) {
			return null;
		}
		lock (ByKeyTypeDecodersMap) {
			global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> decoder = ByKeyClassDecodersMap.Get(keyType);
			if (decoder != null) {
				return decoder;
			}
			// in case it is a derived class
			foreach (var dec in ByKeyClassDecodersMap.Values()) {
				System.Type pubType = dec.PublicKeyType;
				System.Type prvType = dec.PrivateKeyType;
				if (pubType.IsAssignableFrom(keyType) || prvType.IsAssignableFrom(keyType)) {
					return dec;
				}
			}
		}
		return null;
	}

	static OpenSSHKeyPairResourceParser() {
		BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BeginMarker));
		ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(EndMarker));
		Instance = new OpenSSHKeyPairResourceParser();
		AuthMagicBytes = AuthMagic.GetBytes(StandardCharsets.UTF_8);
		ByKeyTypeDecodersMap = new TreeMap<string, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>>(Strings.CASE_INSENSITIVE_ORDER);
		ByKeyClassDecodersMap = new HashMap<System.Type, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey>>();
		{
			RegisterPrivateKeyEntryDecoder(OpenSSHRSAPrivateKeyDecoder.Instance);
			RegisterPrivateKeyEntryDecoder(OpenSSHDSSPrivateKeyEntryDecoder.Instance);
			if (SecurityUtils.IsECCSupported()) {
				RegisterPrivateKeyEntryDecoder(OpenSSHECDSAPrivateKeyEntryDecoder.Instance);
			}
			if (SecurityUtils.IsEDDSACurveSupported()) {
				RegisterPrivateKeyEntryDecoder(SecurityUtils.GetOpenSSHEDDSAPrivateKeyEntryDecoder());
			}
		}
	}
}
