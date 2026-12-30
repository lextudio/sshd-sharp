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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BuiltinDigests = SshdSharp.Common.Digest.BuiltinDigests;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using DSSPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.DSSPublicKeyEntryDecoder;
using Digest = SshdSharp.Common.Digest.Digest;
using DigestFactory = SshdSharp.Common.Digest.DigestFactory;
using DigestUtils = SshdSharp.Common.Digest.DigestUtils;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using ECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.ECDSAPublicKeyEntryDecoder;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using OpenSSHCertificateDecoder = SshdSharp.Common.Config.Keys.Impl.OpenSSHCertificateDecoder;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using RSAPublicKeyDecoder = SshdSharp.Common.Config.Keys.Impl.RSAPublicKeyDecoder;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkECDSAPublicKeyEntryDecoder;
using SkED25519PublicKey = SshdSharp.Common.Config.Keys.U2f.SkED25519PublicKey;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;
using SkEcdsaPublicKey = SshdSharp.Common.Config.Keys.U2f.SkEcdsaPublicKey;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Utility class for keys
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class KeyUtils {
	/*
	 * Name of algorithm for RSA keys to be used when calling security provider
	 */
	public const string RSA_ALGORITHM = "RSA";

	/*
	 * The most commonly used RSA public key exponent
	 */
	public static readonly BigInteger DEFAULT_RSA_PUBLIC_EXPONENT;

	/*
	 * Name of algorithm for DSS keys to be used when calling security provider
	 */
	public const string DSS_ALGORITHM = "DSA";

	/*
	 * Name of algorithm for EC keys to be used when calling security provider
	 */
	public const string EC_ALGORITHM = "EC";

	/*
	 * The {@link Set} of {@link PosixFilePermission} <U>not</U> allowed if strict permissions are enforced on key files
	 */
	public static readonly Set<PosixFilePermission> STRICTLY_PROHIBITED_FILE_PERMISSION;

	/*
	 * System property that can be used to control the default fingerprint factory used for keys. If not set the
	 * {@link #DEFAULT_FINGERPRINT_DIGEST_FACTORY} is used
	 */
	public const string KEY_FINGERPRINT_FACTORY_PROP = "org.apache.sshd.keyFingerprintFactory";

	/*
	 * The default {@link Factory} of {@link Digest}s initialized as the value of
	 * {@link #getDefaultFingerPrintFactory()} if not overridden by {@link #KEY_FINGERPRINT_FACTORY_PROP} or
	 * {@link #setDefaultFingerPrintFactory(DigestFactory)}
	 */
	public static readonly DigestFactory DEFAULT_FINGERPRINT_DIGEST_FACTORY;

	/* @see <A HREF="">https://tools.ietf.org/html/rfc8332#section-3</A> */
	public const string RSA_SHA256_KEY_TYPE_ALIAS = "rsa-sha2-256";

	public const string RSA_SHA512_KEY_TYPE_ALIAS = "rsa-sha2-512";

	public const string RSA_SHA256_CERT_TYPE_ALIAS = "rsa-sha2-256-cert-v01@openssh.com";

	public const string RSA_SHA512_CERT_TYPE_ALIAS = "rsa-sha2-512-cert-v01@openssh.com";

	private static readonly AtomicReference<DigestFactory> DEFAULT_DIGEST_HOLDER;

	private static readonly Map<string, PublicKeyEntryDecoder<PublicKey, PrivateKey>> BY_KEY_TYPE_DECODERS_MAP;

	// order matters here, when, for example, SkED25519PublicKeyEntryDecoder is used, it registers the PrivateKey
	// type as java.security.PrivateKey, and all PrivateKey types are assignable to this, so it must be consulted last
	private static readonly Map<System.Type, PublicKeyEntryDecoder<PublicKey, PrivateKey>> BY_KEY_CLASS_DECODERS_MAP;

	private static readonly Map<string, string> KEY_TYPE_ALIASES;

	private static readonly Map<string, string> SIGNATURE_ALGORITHM_MAP;

	private KeyUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * <P>
	 * Checks if a path has strict permissions
	 * </P>
	 * <UL>
	 * <LI>
	 * <P>
	 * The path may not have {@link PosixFilePermission#OTHERS_EXECUTE} permission
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) The path may not have group or others permissions
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) If the path is a file, then its folder may not have group or others permissions
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * The path must be owned by current user.
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) The path may be owned by root.
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * (For {@code Unix}) If the path is a file, then its folder must also have valid owner.
	 * </P>
	 * </LI>
	 *
	 * </UL>
	 *
	 * @param  path        The {@link Path} to be checked - ignored if {@code null} or does not exist
	 * @param  options     The {@link LinkOption}s to use to query the file's permissions
	 * @return             The violated permission as {@link SimpleImmutableEntry} where key is a message and value is
	 *                     the offending object {@link PosixFilePermission} or {@link String} for owner - {@code null}
	 *                     if no violations detected
	 * @throws IOException If failed to retrieve the permissions
	 * @see                #STRICTLY_PROHIBITED_FILE_PERMISSION
	 */
	public static AbstractMap.SimpleImmutableEntry<string, object> ValidateStrictKeyFilePermissions(Path path, params LinkOption[] options) {
		if ((path == null) || (!Files.Exists(path, options))) {
			return null;
		}
		/*
		 * Android permission are not really consistent with standard Linux ones since the device is
		 * a "single" user O/S but with each application being a different "user". We therefore assume
		 * that if the application has access to a file, then it is good enough since there is really
		 * only one user, and we don't have to worry about multi-user access. Furthermore, the SE Linux
		 * security available on Android seems to be enough of a safeguard against inadvertent or even
		 * malicious access.
		 */
		if (OsUtils.IsAndroid()) {
			return null;
		}
		Collection<PosixFilePermission> perms = IoUtils.GetPermissions(path, options);
		if (GenericUtils.IsEmpty(perms)) {
			return null;
		}
		if (perms.Contains(PosixFilePermission.OTHERS_EXECUTE)) {
			PosixFilePermission p = PosixFilePermission.OTHERS_EXECUTE;
			return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Permissions violation (%s)", p), p);
		}
		if (OsUtils.IsUNIX()) {
			PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, STRICTLY_PROHIBITED_FILE_PERMISSION);
			if (p != null) {
				return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Permissions violation (%s)", p), p);
			}
			if (Files.IsRegularFile(path, options)) {
				Path parent = path.GetParent();
				p = IoUtils.ValidateExcludedPermissions(IoUtils.GetPermissions(parent, options), STRICTLY_PROHIBITED_FILE_PERMISSION);
				if (p != null) {
					return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Parent permissions violation (%s)", p), p);
				}
			}
		}
		string owner = IoUtils.GetFileOwner(path, options);
		if (GenericUtils.IsEmpty(Strings.Chars(owner))) {
			// we cannot get owner
			// general issue: jvm does not support permissions
			// security issue: specific filesystem does not support permissions
			return null;
		}
		string current = OsUtils.GetCurrentUser();
		Set<string> expected = new HashSet<string>();
		expected.Add(current);
		if (OsUtils.IsUNIX()) {
			// Windows "Administrator" was considered however in Windows most likely a group is used.
			expected.Add(OsUtils.ROOT_USER);
		}
		if (!expected.Contains(owner)) {
			return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Owner violation (%s)", owner), owner);
		}
		if (OsUtils.IsUNIX()) {
			if (Files.IsRegularFile(path, options)) {
				string parentOwner = IoUtils.GetFileOwner(path.GetParent(), options);
				if ((!GenericUtils.IsEmpty(Strings.Chars(parentOwner))) && (!expected.Contains(parentOwner))) {
					return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Parent owner violation (%s)", parentOwner), parentOwner);
				}
			}
		}
		return null;
	}

	/*
	 * Reads a single {@link PublicKey} from a public key file.
	 *
	 * @param  path                     {@link Path} of the file to read; must not be {@code null}
	 * @return                          the {@link PublicKey}, may be {@code null} if the file is empty
	 * @throws IOException              if the file cannot be read or parsed
	 * @throws GeneralSecurityException if the file contents cannot be read as a single {@link PublicKey}
	 */
	public static PublicKey LoadPublicKey(Path path) {
		List<AuthorizedKeyEntry> keys = AuthorizedKeyEntry.ReadAuthorizedKeys(Objects.RequireNonNull<Path>(path));
		if (GenericUtils.IsEmpty(keys)) {
			return null;
		}
		if (keys.Size() > 1) {
			throw new InvalidKeySpecException("Public key file contains multiple entries: " + path);
		}
		return keys.Get(0).ResolvePublicKey(null, PublicKeyEntryResolver.IGNORING);
	}

	/*
	 * @param  keyType                  The key type - {@code OpenSSH} name - e.g., {@code ssh-rsa, ssh-dss}
	 * @param  keySize                  The key size (in bits)
	 * @return                          A {@link KeyPair} of the specified type and size
	 * @throws GeneralSecurityException If failed to generate the key pair
	 * @see                             #getPublicKeyEntryDecoder(String)
	 * @see                             PublicKeyEntryDecoder#generateKeyPair(int)
	 */
	public static KeyPair GenerateKeyPair(string keyType, int keySize) {
		PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder for key type=" + keyType);
		}
		return decoder.GenerateKeyPair(keySize);
	}

	/*
	 * Performs a deep-clone of the original {@link KeyPair} - i.e., creates <U>new</U> public/private keys that are
	 * clones of the original one
	 *
	 * @param  keyType                  The key type - {@code OpenSSH} name - e.g., {@code ssh-rsa, ssh-dss}
	 * @param  kp                       The {@link KeyPair} to clone - ignored if {@code null}
	 * @return                          The cloned instance
	 * @throws GeneralSecurityException If failed to clone the pair
	 */
	public static KeyPair CloneKeyPair(string keyType, KeyPair kp) {
		PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder for key type=" + keyType);
		}
		return decoder.CloneKeyPair(kp);
	}

	/*
	 * @param  decoder                  The decoder to register
	 * @throws IllegalArgumentException if no decoder or not key type or no supported names for the decoder
	 * @see                             PublicKeyEntryDecoder#getPublicKeyType()
	 * @see                             PublicKeyEntryDecoder#getSupportedKeyTypes()
	 */
	public static void RegisterPublicKeyEntryDecoder(PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<PublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		System.Type pubType = Objects.RequireNonNull<System.Type>(decoder.GetPublicKeyType(), "No public key type declared");
		System.Type prvType = Objects.RequireNonNull<System.Type>(decoder.GetPrivateKeyType(), "No private key type declared");
		lock (BY_KEY_CLASS_DECODERS_MAP) {
			BY_KEY_CLASS_DECODERS_MAP.Put(pubType, decoder);
			BY_KEY_CLASS_DECODERS_MAP.Put(prvType, decoder);
		}
		RegisterPublicKeyEntryDecoderKeyTypes(decoder);
	}

	/*
	 * Registers the specified decoder for all the types it {@link PublicKeyEntryDecoder#getSupportedKeyTypes()
	 * supports}
	 *
	 * @param decoder The (never {@code null}) {@link PublicKeyEntryDecoder decoder} to register
	 * @see           #registerPublicKeyEntryDecoderForKeyType(String, PublicKeyEntryDecoder)
	 */
	public static void RegisterPublicKeyEntryDecoderKeyTypes(PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<PublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		Collection<string> names = ValidateUtils.CheckNotNullAndNotEmpty<string, NavigableSet<string>>(decoder.GetSupportedKeyTypes(), "No supported key types");
		foreach (string n in names) {
			PublicKeyEntryDecoder<PublicKey, PrivateKey> prev = RegisterPublicKeyEntryDecoderForKeyType(n, decoder);
			if (prev != null) {
				// noinspection UnnecessaryContinue
				continue;
				// debug breakpoint
			}
		}
	}

	/*
	 * @param  keyType The key (never {@code null}/empty) key type
	 * @param  decoder The (never {@code null}) {@link PublicKeyEntryDecoder decoder} to register
	 * @return         The previously registered decoder for this key type - {@code null} if none
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> RegisterPublicKeyEntryDecoderForKeyType(string keyType, PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type specified");
		Objects.RequireNonNull<PublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		lock (BY_KEY_TYPE_DECODERS_MAP) {
			return BY_KEY_TYPE_DECODERS_MAP.Put(keyType, decoder);
		}
	}

	/*
	 * @param  decoder The (never {@code null}) {@link PublicKeyEntryDecoder decoder} to unregister
	 * @return         The case <U>insensitive</U> {@link NavigableSet} of all the effectively un-registered key types
	 *                 out of all the {@link PublicKeyEntryDecoder#getSupportedKeyTypes() supported} ones.
	 * @see            #unregisterPublicKeyEntryDecoderKeyTypes(PublicKeyEntryDecoder)
	 */
	public static NavigableSet<string> UnregisterPublicKeyEntryDecoder(PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<PublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		System.Type pubType = Objects.RequireNonNull<System.Type>(decoder.GetPublicKeyType(), "No public key type declared");
		System.Type prvType = Objects.RequireNonNull<System.Type>(decoder.GetPrivateKeyType(), "No private key type declared");
		lock (BY_KEY_CLASS_DECODERS_MAP) {
			BY_KEY_CLASS_DECODERS_MAP.Remove(pubType);
			BY_KEY_CLASS_DECODERS_MAP.Remove(prvType);
		}
		return UnregisterPublicKeyEntryDecoderKeyTypes(decoder);
	}

	/*
	 * Unregisters the specified decoder for all the types it supports
	 *
	 * @param  decoder The (never {@code null}) {@link PublicKeyEntryDecoder decoder} to unregister
	 * @return         The case <U>insensitive</U> {@link NavigableSet} of all the effectively un-registered key types
	 *                 out of all the {@link PublicKeyEntryDecoder#getSupportedKeyTypes() supported} ones.
	 * @see            #unregisterPublicKeyEntryDecoderForKeyType(String)
	 */
	public static NavigableSet<string> UnregisterPublicKeyEntryDecoderKeyTypes(PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<PublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		Collection<string> names = ValidateUtils.CheckNotNullAndNotEmpty<string, NavigableSet<string>>(decoder.GetSupportedKeyTypes(), "No supported key types");
		NavigableSet<string> removed = Collections.EmptyNavigableSet<string>();
		foreach (string n in names) {
			PublicKeyEntryDecoder<PublicKey, PrivateKey> prev = UnregisterPublicKeyEntryDecoderForKeyType(n);
			if (prev == null) {
				continue;
			}
			if (removed.IsEmpty()) {
				removed = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
			}
			if (!removed.Add(n)) {
				// noinspection UnnecessaryContinue
				continue;
				// debug breakpoint
			}
		}
		return removed;
	}

	/*
	 * Unregister the decoder registered for the specified key type
	 *
	 * @param  keyType The key (never {@code null}/empty) key type
	 * @return         The unregistered {@link PublicKeyEntryDecoder} - {@code null} if none registered for this key
	 *                 type
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> UnregisterPublicKeyEntryDecoderForKeyType(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type specified");
		lock (BY_KEY_TYPE_DECODERS_MAP) {
			return BY_KEY_TYPE_DECODERS_MAP.Remove(keyType);
		}
	}

	/*
	 * @param  keyType The {@code OpenSSH} key type string - e.g., {@code ssh-rsa, ssh-dss} - ignored if
	 *                 {@code null}/empty
	 * @return         The registered {@link PublicKeyEntryDecoder} or {code null} if not found
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return null;
		}
		lock (BY_KEY_TYPE_DECODERS_MAP) {
			return BY_KEY_TYPE_DECODERS_MAP.Get(keyType);
		}
	}

	/*
	 * @param  kp The {@link KeyPair} to examine - ignored if {@code null}
	 * @return    The matching {@link PublicKeyEntryDecoder} provided <U>both</U> the public and private keys have the
	 *            same decoder - {@code null} if no match found
	 * @see       #getPublicKeyEntryDecoder(Key)
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		PublicKeyEntryDecoder<PublicKey, PrivateKey> d1 = GetPublicKeyEntryDecoder(kp.GetPublic());
		PublicKeyEntryDecoder<PublicKey, PrivateKey> d2 = GetPublicKeyEntryDecoder(kp.GetPrivate());
		if (d1 == d2) {
			return d1;
		}
		else {
			return null;
			// some kind of mixed keys...
		}
	}

	/*
	 * @param  key The {@link Key} (public or private) - ignored if {@code null}
	 * @return     The registered {@link PublicKeyEntryDecoder} for this key or {code null} if no match found
	 * @see        #getPublicKeyEntryDecoder(Class)
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(Key key) {
		if (key == null) {
			return null;
		}
		else {
			return GetPublicKeyEntryDecoder(key.GetType());
		}
	}

	/*
	 * @param  keyType The key {@link Class} - ignored if {@code null} or not a {@link Key} compatible type
	 * @return         The registered {@link PublicKeyEntryDecoder} or {code null} if no match found
	 */
	public static PublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(System.Type keyType) {
		if ((keyType == null) || (!(typeof(Key)).IsAssignableFrom(keyType))) {
			return null;
		}
		lock (BY_KEY_TYPE_DECODERS_MAP) {
			PublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = BY_KEY_CLASS_DECODERS_MAP.Get(keyType);
			if (decoder != null) {
				return decoder;
			}
			// in case it is a derived class
			foreach (PublicKeyEntryDecoder<PublicKey, PrivateKey> dec in BY_KEY_CLASS_DECODERS_MAP.Values()) {
				System.Type pubType = dec.GetPublicKeyType();
				System.Type prvType = dec.GetPrivateKeyType();
				if (pubType.IsAssignableFrom(keyType) || prvType.IsAssignableFrom(keyType)) {
					return dec;
				}
			}
		}
		return null;
	}

	/*
	 * @return The default {@link DigestFactory} by the {@link #getFingerPrint(PublicKey)} and
	 *         {@link #getFingerPrint(String)} methods
	 * @see    #KEY_FINGERPRINT_FACTORY_PROP
	 * @see    #setDefaultFingerPrintFactory(DigestFactory)
	 */
	public static DigestFactory GetDefaultFingerPrintFactory() {
		DigestFactory factory = null;
		lock (DEFAULT_DIGEST_HOLDER) {
			factory = DEFAULT_DIGEST_HOLDER.Get();
			if (factory != null) {
				return factory;
			}
			string propVal = JavaSystem.GetProperty(KEY_FINGERPRINT_FACTORY_PROP);
			if (GenericUtils.IsEmpty(Strings.Chars(propVal))) {
				factory = DEFAULT_FINGERPRINT_DIGEST_FACTORY;
			}
			else {
				factory = ValidateUtils.CheckNotNull<BuiltinDigests>(BuiltinDigests.FromFactoryName(propVal), "Unknown digest factory: %s", propVal);
			}
			ValidateUtils.CheckTrue(factory.IsSupported(), "Selected fingerprint digest not supported: %s", factory.GetName());
			DEFAULT_DIGEST_HOLDER.Set(factory);
		}
		return factory;
	}

	/*
	 * @param f The {@link DigestFactory} of {@link Digest}s to be used - may not be {@code null}
	 */
	public static void SetDefaultFingerPrintFactory(DigestFactory f) {
		lock (DEFAULT_DIGEST_HOLDER) {
			DEFAULT_DIGEST_HOLDER.Set(Objects.RequireNonNull<DigestFactory>(f, "No digest factory"));
		}
	}

	/*
	 * @param  key the public key - ignored if {@code null}
	 * @return     the fingerprint or {@code null} if no key. <B>Note:</B> if exception encountered then returns the
	 *             exception's simple class name
	 * @see        #getFingerPrint(Factory, PublicKey)
	 */
	public static string GetFingerPrint(PublicKey key) {
		return GetFingerPrint(GetDefaultFingerPrintFactory(), key);
	}

	/*
	 * @param  password The {@link String} to digest - ignored if {@code null}/empty, otherwise its UTF-8 representation
	 *                  is used as input for the fingerprint
	 * @return          The fingerprint - {@code null} if {@code null}/empty input. <B>Note:</B> if exception
	 *                  encountered then returns the exception's simple class name
	 * @see             #getFingerPrint(String, Charset)
	 */
	public static string GetFingerPrint(string password) {
		return GetFingerPrint(password, StandardCharsets.UTF_8);
	}

	/*
	 * @param  password The {@link String} to digest - ignored if {@code null}/empty
	 * @param  charset  The {@link Charset} to use in order to convert the string to its byte representation to use as
	 *                  input for the fingerprint
	 * @return          The fingerprint - {@code null} if {@code null}/empty input. <B>Note:</B> if exception
	 *                  encountered then returns the exception's simple class name
	 * @see             #getFingerPrint(Factory, String, Charset)
	 * @see             #getDefaultFingerPrintFactory()
	 */
	public static string GetFingerPrint(string password, Charset charset) {
		return GetFingerPrint(GetDefaultFingerPrintFactory(), password, charset);
	}

	/*
	 * @param  f   The {@link Factory} to create the {@link Digest} to use
	 * @param  key the public key - ignored if {@code null}
	 * @return     the fingerprint or {@code null} if no key. <B>Note:</B> if exception encountered then returns the
	 *             exception's simple class name
	 * @see        #getFingerPrint(Digest, PublicKey)
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, PublicKey key) {
		return (key == null) ? null : GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No digest factory").Create(), key);
	}

	/*
	 * @param  d   The {@link Digest} to use
	 * @param  key the public key - ignored if {@code null}
	 * @return     the fingerprint or {@code null} if no key. <B>Note:</B> if exception encountered then returns the
	 *             exception's simple class name
	 * @see        DigestUtils#getFingerPrint(Digest, byte[], int, int)
	 */
	public static string GetFingerPrint(Digest d, PublicKey key) {
		if (key == null) {
			return null;
		}
		try {
			Buffer buffer = new ByteArrayBuffer();
			buffer.PutRawPublicKey(key);
			return DigestUtils.GetFingerPrint(d, buffer.Array(), 0, buffer.Wpos());
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return Strings.Of(e);
		}
	}

	public static byte[] GetRawFingerprint(PublicKey key) {
		return GetRawFingerprint(GetDefaultFingerPrintFactory(), key);
	}

	public static byte[] GetRawFingerprint(global::SshdSharp.Common.Factory<Digest> f, PublicKey key) {
		return (key == null) ? null : GetRawFingerprint(Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No digest factory").Create(), key);
	}

	public static byte[] GetRawFingerprint(Digest d, PublicKey key) {
		if (key == null) {
			return null;
		}
		Buffer buffer = new ByteArrayBuffer();
		buffer.PutRawPublicKey(key);
		return DigestUtils.GetRawFingerprint(d, buffer.Array(), 0, buffer.Wpos());
	}

	/*
	 * @param  f The {@link Factory} to create the {@link Digest} to use
	 * @param  s The {@link String} to digest - ignored if {@code null}/empty, otherwise its UTF-8 representation is
	 *           used as input for the fingerprint
	 * @return   The fingerprint - {@code null} if {@code null}/empty input. <B>Note:</B> if exception encountered then
	 *           returns the exception's simple class name
	 * @see      #getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, string s) {
		return GetFingerPrint(f, s, StandardCharsets.UTF_8);
	}

	/*
	 * @param  f       The {@link Factory} to create the {@link Digest} to use
	 * @param  s       The {@link String} to digest - ignored if {@code null}/empty
	 * @param  charset The {@link Charset} to use in order to convert the string to its byte representation to use as
	 *                 input for the fingerprint
	 * @return         The fingerprint - {@code null} if {@code null}/empty input <B>Note:</B> if exception encountered
	 *                 then returns the exception's simple class name
	 * @see            DigestUtils#getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(global::SshdSharp.Common.Factory<Digest> f, string s, Charset charset) {
		return GetFingerPrint(f.Create(), s, charset);
	}

	/*
	 * @param  d The {@link Digest} to use
	 * @param  s The {@link String} to digest - ignored if {@code null}/empty, otherwise its UTF-8 representation is
	 *           used as input for the fingerprint
	 * @return   The fingerprint - {@code null} if {@code null}/empty input. <B>Note:</B> if exception encountered then
	 *           returns the exception's simple class name
	 * @see      DigestUtils#getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(Digest d, string s) {
		return GetFingerPrint(d, s, StandardCharsets.UTF_8);
	}

	/*
	 * @param  d       The {@link Digest} to use to calculate the fingerprint
	 * @param  s       The string to digest - ignored if {@code null}/empty
	 * @param  charset The {@link Charset} to use in order to convert the string to its byte representation to use as
	 *                 input for the fingerprint
	 * @return         The fingerprint - {@code null} if {@code null}/empty input. <B>Note:</B> if exception encountered
	 *                 then returns the exception's simple class name
	 * @see            DigestUtils#getFingerPrint(Digest, String, Charset)
	 */
	public static string GetFingerPrint(Digest d, string s, Charset charset) {
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return null;
		}
		try {
			return DigestUtils.GetFingerPrint(d, s, charset);
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			return e.GetType().GetSimpleName();
		}
	}

	/*
	 * @param  expected The expected fingerprint if {@code null} or empty then returns a failure with the default
	 *                  fingerprint.
	 * @param  key      the {@link PublicKey} - if {@code null} then returns null.
	 * @return          SimpleImmutableEntry&lt;Boolean, String> - key is success indicator, value is actual
	 *                  fingerprint, {@code null} if no key.
	 * @see             #getDefaultFingerPrintFactory()
	 * @see             #checkFingerPrint(String, Factory, PublicKey)
	 */
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, PublicKey key) {
		return CheckFingerPrint(expected, GetDefaultFingerPrintFactory(), key);
	}

	/*
	 * @param  expected The expected fingerprint if {@code null} or empty then returns a failure with the default
	 *                  fingerprint.
	 * @param  f        The {@link Factory} to be used to generate the default {@link Digest} for the key
	 * @param  key      the {@link PublicKey} - if {@code null} then returns null.
	 * @return          SimpleImmutableEntry&lt;Boolean, String> - key is success indicator, value is actual
	 *                  fingerprint, {@code null} if no key.
	 */
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, global::SshdSharp.Common.Factory<Digest> f, PublicKey key) {
		return CheckFingerPrint(expected, Objects.RequireNonNull<global::SshdSharp.Common.Factory<Digest>>(f, "No digest factory").Create(), key);
	}

	/*
	 * @param  expected The expected fingerprint if {@code null} or empty then returns a failure with the default
	 *                  fingerprint.
	 * @param  d        The {@link Digest} to be used to generate the default fingerprint for the key
	 * @param  key      the {@link PublicKey} - if {@code null} then returns null.
	 * @return          SimpleImmutableEntry&lt;Boolean, String> - key is success indicator, value is actual
	 *                  fingerprint, {@code null} if no key.
	 */
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, Digest d, PublicKey key) {
		if (key == null) {
			return null;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(expected))) {
			return new AbstractMap.SimpleImmutableEntry<bool?, string>(false, GetFingerPrint(d, key));
		}
		// de-construct fingerprint
		int pos = expected.IndexOfOrdinal(':');
		if ((pos < 0) || (pos >= (expected.Length - 1))) {
			return new AbstractMap.SimpleImmutableEntry<bool?, string>(false, GetFingerPrint(d, key));
		}
		string name = expected.SubstringTo(0, pos);
		string value = expected.Substring(pos + 1);
		DigestFactory expectedFactory;
		// We know that all digest names have a length > 2 - if 2 (or less) then assume a pure HEX value
		if (name.Length > 2) {
			expectedFactory = BuiltinDigests.FromFactoryName(name);
			if (expectedFactory == null) {
				return new AbstractMap.SimpleImmutableEntry<bool?, string>(false, GetFingerPrint(d, key));
			}
			expected = name.ToUpperCase() + ":" + value;
		}
		else {
			expectedFactory = BuiltinDigests.md5;
			expected = expectedFactory.GetName().ToUpperCase() + ":" + expected;
		}
		string fingerprint = GetFingerPrint(expectedFactory, key);
		bool matches = BuiltinDigests.md5.GetName().Equals(expectedFactory.GetName()) ? expected.EqualsIgnoreCase(fingerprint) : expected.Equals(fingerprint);
		return new AbstractMap.SimpleImmutableEntry<bool?, string>(matches, fingerprint);
	}

	/*
	 * @param  kp a key pair - ignored if {@code null}. If the private key is non-{@code null} then it is used to
	 *            determine the type, otherwise the public one is used.
	 * @return    the key type or {@code null} if cannot determine it
	 * @see       #getKeyType(Key)
	 */
	public static string GetKeyType(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		PrivateKey key = kp.GetPrivate();
		if (key != null) {
			return GetKeyType(key);
		}
		else {
			return GetKeyType(kp.GetPublic());
		}
	}

	/*
	 * @param  key a public or private key
	 * @return     the key type or {@code null} if cannot determine it
	 */
	public static string GetKeyType(Key key) {
		if (key == null) {
			return null;
		}
		else if (key is SshPublicKey) {
			return ((SshPublicKey)key).GetKeyType();
		}
		else if (key is DSAKey) {
			return KeyPairProvider.SSH_DSS;
		}
		else if (key is RSAKey) {
			return KeyPairProvider.SSH_RSA;
		}
		else if (key is ECKey) {
			ECKey ecKey = (ECKey)key;
			ECParameterSpec ecSpec = ecKey.GetParams();
			ECCurves curve = ECCurves.FromCurveParameters(ecSpec);
			if (curve == null) {
				return null;
				// debug breakpoint
			}
			else {
				return curve.GetKeyType();
			}
		}
		else if (SecurityUtils.EDDSA.EqualsIgnoreCase(key.GetAlgorithm()) || SecurityUtils.ED25519.EqualsIgnoreCase(key.GetAlgorithm())) {
			return KeyPairProvider.SSH_ED25519;
		}
		return null;
	}

	/*
	 * @param  keyType A key type name - ignored if {@code null}/empty
	 * @return         A {@link List} of they canonical key name and all its aliases
	 * @see            #getCanonicalKeyType(String)
	 */
	public static List<string> GetAllEquivalentKeyTypes(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return Collections.EmptyList<string>();
		}
		string canonicalName = GetCanonicalKeyType(keyType);
		List<string> equivalents = new ArrayList<string>();
		equivalents.Add(canonicalName);
		lock (KEY_TYPE_ALIASES) {
			foreach (Map.Entry<string, string> ae in KEY_TYPE_ALIASES.EntrySet()) {
				string alias = ae.GetKey();
				string name = ae.GetValue();
				if (canonicalName.EqualsIgnoreCase(name)) {
					equivalents.Add(alias);
				}
			}
		}
		return equivalents;
	}

	/*
	 * @param  keyType The available key-type - ignored if {@code null}/empty
	 * @return         The canonical key type - same as input if no alias registered for the provided key type
	 * @see            #RSA_SHA256_KEY_TYPE_ALIAS
	 * @see            #RSA_SHA512_KEY_TYPE_ALIAS
	 */
	public static string GetCanonicalKeyType(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return keyType;
		}
		string canonicalName;
		lock (KEY_TYPE_ALIASES) {
			canonicalName = KEY_TYPE_ALIASES.Get(keyType);
		}
		if (GenericUtils.IsEmpty(Strings.Chars(canonicalName))) {
			return keyType;
		}
		return canonicalName;
	}

	/*
	 * @return A case insensitive {@link NavigableSet} of the currently registered key type &quot;aliases&quot;.
	 * @see    #getCanonicalKeyType(String)
	 */
	public static NavigableSet<string> GetRegisteredKeyTypeAliases() {
		lock (KEY_TYPE_ALIASES) {
			return KEY_TYPE_ALIASES.IsEmpty() ? Collections.EmptyNavigableSet<string>() : GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, KEY_TYPE_ALIASES.KeySet());
		}
	}

	/*
	 * Registers a collection of aliases to a canonical key type
	 *
	 * @param  keyType The (never {@code null}/empty) canonical name
	 * @param  aliases The (never {@code null}/empty) aliases
	 * @return         A {@link List} of the replaced aliases - empty if no previous aliases for the canonical name
	 */
	public static List<string> RegisterCanonicalKeyTypes(string keyType, Collection<string> aliases) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type value");
		ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(aliases, "No aliases provided");
		List<string> replaced = Collections.EmptyList<string>();
		lock (KEY_TYPE_ALIASES) {
			foreach (string a in aliases) {
				ValidateUtils.CheckNotNullAndNotEmpty(a, "Null/empty alias registration for %s", keyType);
				string prev = KEY_TYPE_ALIASES.Put(a, keyType);
				if (GenericUtils.IsEmpty(Strings.Chars(prev))) {
					continue;
				}
				if (replaced.IsEmpty()) {
					replaced = new ArrayList<string>();
				}
				replaced.Add(prev);
			}
		}
		return replaced;
	}

	/*
	 * @param  alias The alias to unregister (ignored if {@code null}/empty)
	 * @return       The associated canonical key type - {@code null} if alias not registered
	 */
	public static string UnregisterCanonicalKeyTypeAlias(string alias) {
		if (GenericUtils.IsEmpty(Strings.Chars(alias))) {
			return alias;
		}
		lock (KEY_TYPE_ALIASES) {
			return KEY_TYPE_ALIASES.Remove(alias);
		}
	}

	/*
	 * Determines the key size in bits
	 *
	 * @param  key The {@link Key} to examine - ignored if {@code null}
	 * @return     The key size - non-positive value if cannot determine it
	 */
	public static int GetKeySize(Key key) {
		if (key == null) {
			return -1;
		}
		else if (key is RSAKey) {
			BigInteger n = ((RSAKey)key).GetModulus();
			return n.BitLength();
		}
		else if (key is DSAKey) {
			DSAParams @params = ((DSAKey)key).GetParams();
			BigInteger p = @params.GetP();
			return p.BitLength();
		}
		else if (key is ECKey) {
			ECParameterSpec ecSpec = ((ECKey)key).GetParams();
			ECCurves curve = ECCurves.FromCurveParameters(ecSpec);
			if (curve != null) {
				return curve.GetKeySize();
			}
		}
		else if (SecurityUtils.EDDSA.EqualsIgnoreCase(key.GetAlgorithm())) {
			return SecurityUtils.GetEDDSAKeySize(key);
		}
		return -1;
	}

	/*
	 * @param  key    The {@link PublicKey} to be checked - ignored if {@code null}
	 * @param  keySet The keys to be searched - ignored if {@code null}/empty
	 * @return        The matching {@link PublicKey} from the keys or {@code null} if no match found
	 * @see           #compareKeys(PublicKey, PublicKey)
	 */
	public static PublicKey FindMatchingKey(PublicKey key, params PublicKey[] keySet) {
		if (key == null || GenericUtils.IsEmpty<PublicKey>(keySet)) {
			return null;
		}
		else {
			return FindMatchingKey(key, Arrays.AsList<PublicKey>(keySet));
		}
	}

	/*
	 * @param  key    The {@link PublicKey} to be checked - ignored if {@code null}
	 * @param  keySet The keys to be searched - ignored if {@code null}/empty
	 * @return        The matching {@link PublicKey} from the keys or {@code null} if no match found
	 * @see           #compareKeys(PublicKey, PublicKey)
	 */
	public static PublicKey FindMatchingKey<T0_>(PublicKey key, Collection<T0_> keySet) where T0_ : class, PublicKey {
		if (key == null || GenericUtils.IsEmpty(keySet)) {
			return null;
		}
		foreach (PublicKey k in keySet) {
			if (CompareKeys(key, k)) {
				return k;
			}
		}
		return null;
	}

	public static bool CompareKeyPairs(KeyPair k1, KeyPair k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if ((k1 == null) || (k2 == null)) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return CompareKeys(k1.GetPublic(), k2.GetPublic()) && CompareKeys(k1.GetPrivate(), k2.GetPrivate());
		}
	}

	public static bool CompareKeys(PublicKey k1, PublicKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		if ((k1 is RSAPublicKey) && (k2 is RSAPublicKey)) {
			return CompareRSAKeys(((RSAPublicKey)(typeof(RSAPublicKey)).Cast(k1)), ((RSAPublicKey)(typeof(RSAPublicKey)).Cast(k2)));
		}
		else if ((k1 is DSAPublicKey) && (k2 is DSAPublicKey)) {
			return CompareDSAKeys(((DSAPublicKey)(typeof(DSAPublicKey)).Cast(k1)), ((DSAPublicKey)(typeof(DSAPublicKey)).Cast(k2)));
		}
		else if ((k1 is ECPublicKey) && (k2 is ECPublicKey)) {
			return CompareECKeys(((ECPublicKey)(typeof(ECPublicKey)).Cast(k1)), ((ECPublicKey)(typeof(ECPublicKey)).Cast(k2)));
		}
		else if ((k1 is SkEcdsaPublicKey) && (k2 is SkEcdsaPublicKey)) {
			return CompareSkEcdsaKeys(((SkEcdsaPublicKey)(typeof(SkEcdsaPublicKey)).Cast(k1)), ((SkEcdsaPublicKey)(typeof(SkEcdsaPublicKey)).Cast(k2)));
		}
		else if ((k1 != null) && SecurityUtils.EDDSA.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.EDDSA.EqualsIgnoreCase(k2.GetAlgorithm())) {
			return SecurityUtils.CompareEDDSAPPublicKeys(k1, k2);
		}
		else if ((k1 != null) && SecurityUtils.ED25519.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.ED25519.EqualsIgnoreCase(k2.GetAlgorithm())) {
			return SecurityUtils.CompareEDDSAPPublicKeys(k1, k2);
		}
		else if ((k1 is SkED25519PublicKey) && (k2 is SkED25519PublicKey)) {
			return CompareSkEd25519Keys(((SkED25519PublicKey)(typeof(SkED25519PublicKey)).Cast(k1)), ((SkED25519PublicKey)(typeof(SkED25519PublicKey)).Cast(k2)));
		}
		else if ((k1 is OpenSshCertificate) && (k2 is OpenSshCertificate)) {
			return CompareOpenSSHCertificateKeys(((OpenSshCertificate)(typeof(OpenSshCertificate)).Cast(k1)), ((OpenSshCertificate)(typeof(OpenSshCertificate)).Cast(k2)));
		}
		else {
			return false;
			// either key is null or not of same class
		}
	}

	public static PublicKey RecoverPublicKey(PrivateKey key) {
		if (key is RSAPrivateKey) {
			return RecoverRSAPublicKey((RSAPrivateKey)key);
		}
		else if (key is DSAPrivateKey) {
			return RecoverDSAPublicKey((DSAPrivateKey)key);
		}
		else if ((key != null) && SecurityUtils.EDDSA.EqualsIgnoreCase(key.GetAlgorithm())) {
			return SecurityUtils.RecoverEDDSAPublicKey(key);
		}
		else {
			return null;
		}
	}

	public static bool CompareKeys(PrivateKey k1, PrivateKey k2) {
		if ((k1 is RSAPrivateKey) && (k2 is RSAPrivateKey)) {
			return CompareRSAKeys(((RSAPrivateKey)(typeof(RSAPrivateKey)).Cast(k1)), ((RSAPrivateKey)(typeof(RSAPrivateKey)).Cast(k2)));
		}
		else if ((k1 is DSAPrivateKey) && (k2 is DSAPrivateKey)) {
			return CompareDSAKeys(((DSAPrivateKey)(typeof(DSAPrivateKey)).Cast(k1)), ((DSAPrivateKey)(typeof(DSAPrivateKey)).Cast(k2)));
		}
		else if ((k1 is ECPrivateKey) && (k2 is ECPrivateKey)) {
			return CompareECKeys(((ECPrivateKey)(typeof(ECPrivateKey)).Cast(k1)), ((ECPrivateKey)(typeof(ECPrivateKey)).Cast(k2)));
		}
		else if ((k1 != null) && SecurityUtils.EDDSA.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.EDDSA.EqualsIgnoreCase(k2.GetAlgorithm())) {
			return SecurityUtils.CompareEDDSAPrivateKeys(k1, k2);
		}
		else {
			return false;
			// either key is null or not of same class
		}
	}

	public static bool CompareRSAKeys(RSAPublicKey k1, RSAPublicKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetPublicExponent(), k2.GetPublicExponent()) && Objects.Equals(k1.GetModulus(), k2.GetModulus());
		}
	}

	public static bool CompareRSAKeys(RSAPrivateKey k1, RSAPrivateKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetModulus(), k2.GetModulus()) && Objects.Equals(k1.GetPrivateExponent(), k2.GetPrivateExponent());
		}
	}

	public static bool CompareOpenSSHCertificateKeys(OpenSshCertificate k1, OpenSshCertificate k2) {
		if (k1 == k2) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered above
		}
		else {
			return Objects.Equals(k1.GetSerial(), k2.GetSerial()) && Arrays.Equals(k1.GetSignature(), k2.GetSignature()) && CompareKeys(k1.GetCertPubKey(), k2.GetCertPubKey());
		}
	}

	public static RSAPublicKey RecoverRSAPublicKey(RSAPrivateKey privateKey) {
		if (privateKey is RSAPrivateCrtKey) {
			return RecoverFromRSAPrivateCrtKey((RSAPrivateCrtKey)privateKey);
		}
		else {
			// Not ideal, but best we can do under the circumstances
			return RecoverRSAPublicKey(privateKey.GetModulus(), DEFAULT_RSA_PUBLIC_EXPONENT);
		}
	}

	public static RSAPublicKey RecoverFromRSAPrivateCrtKey(RSAPrivateCrtKey rsaKey) {
		return RecoverRSAPublicKey(rsaKey.GetPrimeP(), rsaKey.GetPrimeQ(), rsaKey.GetPublicExponent());
	}

	public static RSAPublicKey RecoverRSAPublicKey(BigInteger p, BigInteger q, BigInteger publicExponent) {
		return RecoverRSAPublicKey(p.Multiply(q), publicExponent);
	}

	public static RSAPublicKey RecoverRSAPublicKey(BigInteger modulus, BigInteger publicExponent) {
		KeyFactory kf = SecurityUtils.GetKeyFactory(RSA_ALGORITHM);
		return (RSAPublicKey)kf.GeneratePublic(new RSAPublicKeySpec(modulus, publicExponent));
	}

	public static bool CompareDSAKeys(DSAPublicKey k1, DSAPublicKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetY(), k2.GetY()) && CompareDSAParams(k1.GetParams(), k2.GetParams());
		}
	}

	public static bool CompareDSAKeys(DSAPrivateKey k1, DSAPrivateKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetX(), k2.GetX()) && CompareDSAParams(k1.GetParams(), k2.GetParams());
		}
	}

	public static bool CompareDSAParams(DSAParams p1, DSAParams p2) {
		if (Objects.Equals(p1, p2)) {
			return true;
		}
		else if (p1 == null || p2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(p1.GetG(), p2.GetG()) && Objects.Equals(p1.GetP(), p2.GetP()) && Objects.Equals(p1.GetQ(), p2.GetQ());
		}
	}

	// based on code from
	// https://github.com/alexo/SAML-2.0/blob/master/java-opensaml/opensaml-security-api/src/main/java/org/opensaml/xml/security/SecurityHelper.java
	public static DSAPublicKey RecoverDSAPublicKey(DSAPrivateKey privateKey) {
		DSAParams keyParams = privateKey.GetParams();
		BigInteger p = keyParams.GetP();
		BigInteger x = privateKey.GetX();
		BigInteger q = keyParams.GetQ();
		BigInteger g = keyParams.GetG();
		BigInteger y = g.ModPow(x, p);
		KeyFactory kf = SecurityUtils.GetKeyFactory(DSS_ALGORITHM);
		return (DSAPublicKey)kf.GeneratePublic(new DSAPublicKeySpec(y, p, q, g));
	}

	public static bool CompareECKeys(ECPrivateKey k1, ECPrivateKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetS(), k2.GetS()) && CompareECParams(k1.GetParams(), k2.GetParams());
		}
	}

	public static bool CompareECKeys(ECPublicKey k1, ECPublicKey k2) {
		if (Objects.Equals(k1, k2)) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(k1.GetW(), k2.GetW()) && CompareECParams(k1.GetParams(), k2.GetParams());
		}
	}

	public static bool CompareECParams(ECParameterSpec s1, ECParameterSpec s2) {
		if (Objects.Equals(s1, s2)) {
			return true;
		}
		else if (s1 == null || s2 == null) {
			return false;
			// both null is covered by Objects#equals
		}
		else {
			return Objects.Equals(s1.GetOrder(), s2.GetOrder()) && (s1.GetCofactor() == s2.GetCofactor()) && Objects.Equals(s1.GetGenerator(), s2.GetGenerator()) && Objects.Equals(s1.GetCurve(), s2.GetCurve());
		}
	}

	public static bool CompareSkEcdsaKeys(SkEcdsaPublicKey k1, SkEcdsaPublicKey k2) {
		return Objects.Equals(k1, k2);
	}

	public static bool CompareSkEd25519Keys(SkED25519PublicKey k1, SkED25519PublicKey k2) {
		return Objects.Equals(k1, k2);
	}

	public static string GetSignatureAlgorithm(string chosenAlgorithm, PublicKey key) {
		// check key as we know only certificates require a mapped signature algorithm currently
		if (key is OpenSshCertificate) {
			lock (SIGNATURE_ALGORITHM_MAP) {
				return SIGNATURE_ALGORITHM_MAP.Get(chosenAlgorithm);
			}
		}
		else {
			return chosenAlgorithm;
		}
	}

	public static bool IsCertificateAlgorithm(string algorithm) {
		lock (SIGNATURE_ALGORITHM_MAP) {
			return SIGNATURE_ALGORITHM_MAP.ContainsKey(algorithm);
		}
	}

	static KeyUtils() {
		DEFAULT_RSA_PUBLIC_EXPONENT = BigInteger.ValueOf(65537);
		STRICTLY_PROHIBITED_FILE_PERMISSION = Collections.UnmodifiableSet<PosixFilePermission>(EnumSet.Of<PosixFilePermission>(PosixFilePermission.GROUP_READ, PosixFilePermission.GROUP_WRITE, PosixFilePermission.GROUP_EXECUTE, PosixFilePermission.OTHERS_READ, PosixFilePermission.OTHERS_WRITE, PosixFilePermission.OTHERS_EXECUTE));
		DEFAULT_FINGERPRINT_DIGEST_FACTORY = BuiltinDigests.sha256;
		DEFAULT_DIGEST_HOLDER = new AtomicReference<DigestFactory>();
		BY_KEY_TYPE_DECODERS_MAP = new TreeMap<string, PublicKeyEntryDecoder<PublicKey, PrivateKey>>(Strings.CASE_INSENSITIVE_ORDER);
		BY_KEY_CLASS_DECODERS_MAP = new LinkedHashMap<System.Type, PublicKeyEntryDecoder<PublicKey, PrivateKey>>();
		KEY_TYPE_ALIASES = MapEntryUtils.NavigableMapBuilder.Builder<string, string>(Strings.CASE_INSENSITIVE_ORDER).Put(RSA_SHA256_KEY_TYPE_ALIAS, KeyPairProvider.SSH_RSA).Put(RSA_SHA512_KEY_TYPE_ALIAS, KeyPairProvider.SSH_RSA).Put(RSA_SHA256_CERT_TYPE_ALIAS, KeyPairProvider.SSH_RSA_CERT).Put(RSA_SHA512_CERT_TYPE_ALIAS, KeyPairProvider.SSH_RSA_CERT).Build();
		SIGNATURE_ALGORITHM_MAP = MapEntryUtils.MapBuilder.Builder<string, string>().Put(RSA_SHA256_CERT_TYPE_ALIAS, RSA_SHA256_KEY_TYPE_ALIAS).Put(RSA_SHA512_CERT_TYPE_ALIAS, RSA_SHA512_KEY_TYPE_ALIAS).Put(KeyPairProvider.SSH_RSA_CERT, KeyPairProvider.SSH_RSA).Put(KeyPairProvider.SSH_DSS_CERT, KeyPairProvider.SSH_DSS).Put(KeyPairProvider.SSH_ED25519_CERT, KeyPairProvider.SSH_ED25519).Put(KeyPairProvider.SSH_ECDSA_SHA2_NISTP256_CERT, KeyPairProvider.ECDSA_SHA2_NISTP256).Put(KeyPairProvider.SSH_ECDSA_SHA2_NISTP384_CERT, KeyPairProvider.ECDSA_SHA2_NISTP384).Put(KeyPairProvider.SSH_ECDSA_SHA2_NISTP521_CERT, KeyPairProvider.ECDSA_SHA2_NISTP521).Build();
		{
			// order matters here, when, for example, SkED25519PublicKeyEntryDecoder is used, it registers the PrivateKey
			// type as java.security.PrivateKey, and all PrivateKey types are assignable to this, so it must be consulted last
			RegisterPublicKeyEntryDecoder(OpenSSHCertificateDecoder.INSTANCE);
			RegisterPublicKeyEntryDecoder(RSAPublicKeyDecoder.INSTANCE);
			RegisterPublicKeyEntryDecoder(DSSPublicKeyEntryDecoder.INSTANCE);
			if (SecurityUtils.IsECCSupported()) {
				RegisterPublicKeyEntryDecoder(ECDSAPublicKeyEntryDecoder.INSTANCE);
			}
			if (SecurityUtils.IsEDDSACurveSupported()) {
				RegisterPublicKeyEntryDecoder(SecurityUtils.GetEDDSAPublicKeyEntryDecoder());
			}
			// order matters, these must be last since they register their PrivateKey type as java.security.PrivateKey
			// there is logical code which discovers a decoder type by instance assignability to this registered type
			if (SecurityUtils.IsECCSupported()) {
				RegisterPublicKeyEntryDecoder(SkECDSAPublicKeyEntryDecoder.INSTANCE);
			}
			if (SecurityUtils.IsEDDSACurveSupported()) {
				RegisterPublicKeyEntryDecoder(SkED25519PublicKeyEntryDecoder.INSTANCE);
			}
		}
	}
}
