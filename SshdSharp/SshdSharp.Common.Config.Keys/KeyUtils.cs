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
using DigestUtils = SshdSharp.Common.Digest.DigestUtils;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using ECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.ECDSAPublicKeyEntryDecoder;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IDigestFactory = SshdSharp.Common.Digest.IDigestFactory;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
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

/// <summary>Utility class for keys</summary>
public sealed class KeyUtils {
	/// <summary>Name of algorithm for RSA keys to be used when calling security provider</summary>
	[Sharpen.JavaName("RSA_ALGORITHM")] public const string RsaAlgorithm = "RSA";

	/// <summary>The most commonly used RSA public key exponent</summary>
	[Sharpen.JavaName("DEFAULT_RSA_PUBLIC_EXPONENT")] public static readonly BigInteger DefaultRsaPublicExponent;

	/// <summary>Name of algorithm for DSS keys to be used when calling security provider</summary>
	[Sharpen.JavaName("DSS_ALGORITHM")] public const string DssAlgorithm = "DSA";

	/// <summary>Name of algorithm for EC keys to be used when calling security provider</summary>
	[Sharpen.JavaName("EC_ALGORITHM")] public const string EcAlgorithm = "EC";

	/// <summary>
	/// The <c>Set</c> of <c>PosixFilePermission</c> not allowed if strict permissions are enforced on key files
	/// </summary>
	[Sharpen.JavaName("STRICTLY_PROHIBITED_FILE_PERMISSION")] public static readonly Set<PosixFilePermission> StrictlyProhibitedFilePermission;

	/// <summary>
	/// System property that can be used to control the default fingerprint factory used for keys. If not set the
	/// <see cref="KeyUtils.DefaultFingerprintDigestFactory"/> is used
	/// </summary>
	[Sharpen.JavaName("KEY_FINGERPRINT_FACTORY_PROP")] public const string KeyFingerprintFactoryProp = "org.apache.sshd.keyFingerprintFactory";

	/// <summary>
	/// The default <see cref="global::SshdSharp.Common.IFactory{T}"/> of <see cref="IDigest"/>s initialized as the value of
	/// <see cref="KeyUtils.GetDefaultFingerPrintFactory"/> if not overridden by <see cref="KeyUtils.KeyFingerprintFactoryProp"/> or
	/// <see cref="KeyUtils.SetDefaultFingerPrintFactory"/>
	/// </summary>
	[Sharpen.JavaName("DEFAULT_FINGERPRINT_DIGEST_FACTORY")] public static readonly IDigestFactory DefaultFingerprintDigestFactory;

	[Sharpen.JavaName("RSA_SHA256_KEY_TYPE_ALIAS")] public const string RsaSha256KeyTypeAlias = "rsa-sha2-256";

	[Sharpen.JavaName("RSA_SHA512_KEY_TYPE_ALIAS")] public const string RsaSha512KeyTypeAlias = "rsa-sha2-512";

	[Sharpen.JavaName("RSA_SHA256_CERT_TYPE_ALIAS")] public const string RsaSha256CertTypeAlias = "rsa-sha2-256-cert-v01@openssh.com";

	[Sharpen.JavaName("RSA_SHA512_CERT_TYPE_ALIAS")] public const string RsaSha512CertTypeAlias = "rsa-sha2-512-cert-v01@openssh.com";

	[Sharpen.JavaName("DEFAULT_DIGEST_HOLDER")] private static readonly AtomicReference<IDigestFactory> DefaultDigestHolder;

	[Sharpen.JavaName("BY_KEY_TYPE_DECODERS_MAP")] private static readonly Map<string, IPublicKeyEntryDecoder<PublicKey, PrivateKey>> ByKeyTypeDecodersMap;

	// order matters here, when, for example, SkED25519PublicKeyEntryDecoder is used, it registers the PrivateKey
	// type as java.security.PrivateKey, and all PrivateKey types are assignable to this, so it must be consulted last
	[Sharpen.JavaName("BY_KEY_CLASS_DECODERS_MAP")] private static readonly Map<System.Type, IPublicKeyEntryDecoder<PublicKey, PrivateKey>> ByKeyClassDecodersMap;

	[Sharpen.JavaName("KEY_TYPE_ALIASES")] private static readonly Map<string, string> KeyTypeAliases;

	[Sharpen.JavaName("SIGNATURE_ALGORITHM_MAP")] private static readonly Map<string, string> SignatureAlgorithmMap;

	private KeyUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <summary>Checks if a path has strict permissions</summary>
	/// <param name="path">The <c>Path</c> to be checked - ignored if <c>null</c> or does not exist</param>
	/// <param name="options">The <c>LinkOption</c>s to use to query the file's permissions</param>
	/// <returns>
	/// The violated permission as <c>SimpleImmutableEntry</c> where key is a message and value is
	///                     the offending object <c>PosixFilePermission</c> or <c>String</c> for owner - <c>null</c>
	///                     if no violations detected
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to retrieve the permissions</exception>
	/// <seealso cref="KeyUtils.StrictlyProhibitedFilePermission"/>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>
	/// <para>
	/// The path may not have <c>PosixFilePermission.OTHERS_EXECUTE</c> permission
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) The path may not have group or others permissions
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) If the path is a file, then its folder may not have group or others permissions
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// The path must be owned by current user.
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) The path may be owned by root.
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// (For <c>Unix</c>) If the path is a file, then its folder must also have valid owner.
	/// </para>
	/// </description></item>
	///
	/// </list>
	/// </remarks>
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
			PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, StrictlyProhibitedFilePermission);
			if (p != null) {
				return new AbstractMap.SimpleImmutableEntry<string, object>(Strings.Format("Permissions violation (%s)", p), p);
			}
			if (Files.IsRegularFile(path, options)) {
				Path parent = path.GetParent();
				p = IoUtils.ValidateExcludedPermissions(IoUtils.GetPermissions(parent, options), StrictlyProhibitedFilePermission);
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
			expected.Add(OsUtils.RootUser);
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

	/// <summary>Reads a single <c>PublicKey</c> from a public key file.</summary>
	/// <param name="path"><c>Path</c> of the file to read; must not be <c>null</c></param>
	/// <returns>the <c>PublicKey</c>, may be <c>null</c> if the file is empty</returns>
	/// <exception cref="System.IO.IOException">if the file cannot be read or parsed</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> if the file contents cannot be read as a single <c>PublicKey</c>
	/// </remarks>
	public static PublicKey LoadPublicKey(Path path) {
		List<AuthorizedKeyEntry> keys = AuthorizedKeyEntry.ReadAuthorizedKeys(Objects.RequireNonNull<Path>(path));
		if (GenericUtils.IsEmpty(keys)) {
			return null;
		}
		if (keys.Size() > 1) {
			throw new InvalidKeySpecException("Public key file contains multiple entries: " + path);
		}
		return keys.Get(0).ResolvePublicKey(null, IPublicKeyEntryResolver.Ignoring);
	}

	/// <param name="keyType">The key type - <c>OpenSSH</c> name - e.g., <c>ssh-rsa, ssh-dss</c></param>
	/// <param name="keySize">The key size (in bits)</param>
	/// <returns>A <c>KeyPair</c> of the specified type and size</returns>
	/// <seealso cref="KeyUtils.GetPublicKeyEntryDecoder"/>
	/// <seealso cref="IKeyEntryResolver{PUB,PRV}.GenerateKeyPair"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key pair</remarks>
	public static KeyPair GenerateKeyPair(string keyType, int keySize) {
		IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder for key type=" + keyType);
		}
		return decoder.GenerateKeyPair(keySize);
	}

	/// <summary>
	/// Performs a deep-clone of the original <c>KeyPair</c> - i.e., creates new public/private keys that are
	/// clones of the original one
	/// </summary>
	/// <param name="keyType">The key type - <c>OpenSSH</c> name - e.g., <c>ssh-rsa, ssh-dss</c></param>
	/// <param name="kp">The <c>KeyPair</c> to clone - ignored if <c>null</c></param>
	/// <returns>The cloned instance</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to clone the pair</remarks>
	public static KeyPair CloneKeyPair(string keyType, KeyPair kp) {
		IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = GetPublicKeyEntryDecoder(keyType);
		if (decoder == null) {
			throw new InvalidKeySpecException("No decoder for key type=" + keyType);
		}
		return decoder.CloneKeyPair(kp);
	}

	/// <param name="decoder">The decoder to register</param>
	/// <exception cref="System.ArgumentException">if no decoder or not key type or no supported names for the decoder</exception>
	/// <seealso cref="IIdentityResourceLoader{PUB,PRV}.PublicKeyType"/>
	/// <seealso cref="IKeyTypeNamesSupport.SupportedKeyTypes"/>
	public static void RegisterPublicKeyEntryDecoder(IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		System.Type pubType = Objects.RequireNonNull<System.Type>(decoder.PublicKeyType, "No public key type declared");
		System.Type prvType = Objects.RequireNonNull<System.Type>(decoder.PrivateKeyType, "No private key type declared");
		lock (ByKeyClassDecodersMap) {
			ByKeyClassDecodersMap.Put(pubType, decoder);
			ByKeyClassDecodersMap.Put(prvType, decoder);
		}
		RegisterPublicKeyEntryDecoderKeyTypes(decoder);
	}

	/// <summary>
	/// Registers the specified decoder for all the types it <see cref="IKeyTypeNamesSupport.SupportedKeyTypes">supports</see>
	/// </summary>
	/// <param name="decoder">The (never <c>null</c>) <see cref="IPublicKeyEntryDecoder{PUB,PRV}">decoder</see> to register</param>
	/// <seealso cref="KeyUtils.RegisterPublicKeyEntryDecoderForKeyType"/>
	public static void RegisterPublicKeyEntryDecoderKeyTypes(IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		Collection<string> names = ValidateUtils.CheckNotNullAndNotEmpty<string, NavigableSet<string>>(decoder.SupportedKeyTypes, "No supported key types");
		foreach (string n in names) {
			IPublicKeyEntryDecoder<PublicKey, PrivateKey> prev = RegisterPublicKeyEntryDecoderForKeyType(n, decoder);
			if (prev != null) {
				// noinspection UnnecessaryContinue
				continue;
				// debug breakpoint
			}
		}
	}

	/// <param name="keyType">The key (never <c>null</c>/empty) key type</param>
	/// <param name="decoder">The (never <c>null</c>) <see cref="IPublicKeyEntryDecoder{PUB,PRV}">decoder</see> to register</param>
	/// <returns>The previously registered decoder for this key type - <c>null</c> if none</returns>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> RegisterPublicKeyEntryDecoderForKeyType(string keyType, IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type specified");
		Objects.RequireNonNull<IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		lock (ByKeyTypeDecodersMap) {
			return ByKeyTypeDecodersMap.Put(keyType, decoder);
		}
	}

	/// <param name="decoder">
	/// The (never <c>null</c>) <see cref="IPublicKeyEntryDecoder{PUB,PRV}">decoder</see> to unregister
	/// </param>
	/// <returns>
	/// The case insensitive <c>NavigableSet</c> of all the effectively un-registered key types
	///                 out of all the <see cref="IKeyTypeNamesSupport.SupportedKeyTypes">supported</see> ones.
	/// </returns>
	/// <seealso cref="KeyUtils.UnregisterPublicKeyEntryDecoderKeyTypes"/>
	public static NavigableSet<string> UnregisterPublicKeyEntryDecoder(IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		System.Type pubType = Objects.RequireNonNull<System.Type>(decoder.PublicKeyType, "No public key type declared");
		System.Type prvType = Objects.RequireNonNull<System.Type>(decoder.PrivateKeyType, "No private key type declared");
		lock (ByKeyClassDecodersMap) {
			ByKeyClassDecodersMap.Remove(pubType);
			ByKeyClassDecodersMap.Remove(prvType);
		}
		return UnregisterPublicKeyEntryDecoderKeyTypes(decoder);
	}

	/// <summary>Unregisters the specified decoder for all the types it supports</summary>
	/// <param name="decoder">
	/// The (never <c>null</c>) <see cref="IPublicKeyEntryDecoder{PUB,PRV}">decoder</see> to unregister
	/// </param>
	/// <returns>
	/// The case insensitive <c>NavigableSet</c> of all the effectively un-registered key types
	///                 out of all the <see cref="IKeyTypeNamesSupport.SupportedKeyTypes">supported</see> ones.
	/// </returns>
	/// <seealso cref="KeyUtils.UnregisterPublicKeyEntryDecoderForKeyType"/>
	public static NavigableSet<string> UnregisterPublicKeyEntryDecoderKeyTypes(IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder) {
		Objects.RequireNonNull<IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(decoder, "No decoder specified");
		Collection<string> names = ValidateUtils.CheckNotNullAndNotEmpty<string, NavigableSet<string>>(decoder.SupportedKeyTypes, "No supported key types");
		NavigableSet<string> removed = Collections.EmptyNavigableSet<string>();
		foreach (string n in names) {
			IPublicKeyEntryDecoder<PublicKey, PrivateKey> prev = UnregisterPublicKeyEntryDecoderForKeyType(n);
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

	/// <summary>Unregister the decoder registered for the specified key type</summary>
	/// <param name="keyType">The key (never <c>null</c>/empty) key type</param>
	/// <returns>
	/// The unregistered <see cref="IPublicKeyEntryDecoder{PUB,PRV}"/> - <c>null</c> if none registered for this key
	///                 type
	/// </returns>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> UnregisterPublicKeyEntryDecoderForKeyType(string keyType) {
		keyType = ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type specified");
		lock (ByKeyTypeDecodersMap) {
			return ByKeyTypeDecodersMap.Remove(keyType);
		}
	}

	/// <param name="keyType">
	/// The <c>OpenSSH</c> key type string - e.g., <c>ssh-rsa, ssh-dss</c> - ignored if
	///                 <c>null</c>/empty
	/// </param>
	/// <returns>The registered <see cref="IPublicKeyEntryDecoder{PUB,PRV}"/> or {code null} if not found</returns>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return null;
		}
		lock (ByKeyTypeDecodersMap) {
			return ByKeyTypeDecodersMap.Get(keyType);
		}
	}

	/// <param name="kp">The <c>KeyPair</c> to examine - ignored if <c>null</c></param>
	/// <returns>
	/// The matching <see cref="IPublicKeyEntryDecoder{PUB,PRV}"/> provided both the public and private keys have the
	///            same decoder - <c>null</c> if no match found
	/// </returns>
	/// <seealso cref="KeyUtils.GetPublicKeyEntryDecoder"/>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(KeyPair kp) {
		if (kp == null) {
			return null;
		}
		IPublicKeyEntryDecoder<PublicKey, PrivateKey> d1 = GetPublicKeyEntryDecoder(kp.GetPublic());
		IPublicKeyEntryDecoder<PublicKey, PrivateKey> d2 = GetPublicKeyEntryDecoder(kp.GetPrivate());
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
	/// The registered <see cref="IPublicKeyEntryDecoder{PUB,PRV}"/> for this key or {code null} if no match found
	/// </returns>
	/// <seealso cref="KeyUtils.GetPublicKeyEntryDecoder"/>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(Key key) {
		if (key == null) {
			return null;
		}
		else {
			return GetPublicKeyEntryDecoder(key.GetType());
		}
	}

	/// <param name="keyType">The key <c>Class</c> - ignored if <c>null</c> or not a <c>Key</c> compatible type</param>
	/// <returns>
	/// The registered <see cref="IPublicKeyEntryDecoder{PUB,PRV}"/> or {code null} if no match found
	/// </returns>
	public static IPublicKeyEntryDecoder<PublicKey, PrivateKey> GetPublicKeyEntryDecoder(System.Type keyType) {
		if ((keyType == null) || (!(typeof(Key)).IsAssignableFrom(keyType))) {
			return null;
		}
		lock (ByKeyTypeDecodersMap) {
			IPublicKeyEntryDecoder<PublicKey, PrivateKey> decoder = ByKeyClassDecodersMap.Get(keyType);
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

	/// <returns>
	/// The default <see cref="IDigestFactory"/> by the <see cref="KeyUtils.GetFingerPrint"/> and
	///         <see cref="KeyUtils.GetFingerPrint"/> methods
	/// </returns>
	/// <seealso cref="KeyUtils.KeyFingerprintFactoryProp"/>
	/// <seealso cref="KeyUtils.SetDefaultFingerPrintFactory"/>
	public static IDigestFactory GetDefaultFingerPrintFactory() {
		IDigestFactory factory = null;
		lock (DefaultDigestHolder) {
			factory = DefaultDigestHolder.Get();
			if (factory != null) {
				return factory;
			}
			string propVal = JavaSystem.GetProperty(KeyFingerprintFactoryProp);
			if (GenericUtils.IsEmpty(Strings.Chars(propVal))) {
				factory = DefaultFingerprintDigestFactory;
			}
			else {
				factory = ValidateUtils.CheckNotNull<BuiltinDigests>(BuiltinDigests.FromFactoryName(propVal), "Unknown digest factory: %s", propVal);
			}
			ValidateUtils.CheckTrue(factory.IsSupported, "Selected fingerprint digest not supported: %s", factory.Name);
			DefaultDigestHolder.Set(factory);
		}
		return factory;
	}

	/// <param name="f">The <see cref="IDigestFactory"/> of <see cref="IDigest"/>s to be used - may not be <c>null</c></param>
	public static void SetDefaultFingerPrintFactory(IDigestFactory f) {
		lock (DefaultDigestHolder) {
			DefaultDigestHolder.Set(Objects.RequireNonNull<IDigestFactory>(f, "No digest factory"));
		}
	}

	/// <param name="key">the public key - ignored if <c>null</c></param>
	/// <returns>
	/// the fingerprint or <c>null</c> if no key. Note: if exception encountered then returns the
	///             exception's simple class name
	/// </returns>
	/// <seealso cref="KeyUtils.GetFingerPrint"/>
	public static string GetFingerPrint(PublicKey key) {
		return GetFingerPrint(GetDefaultFingerPrintFactory(), key);
	}

	/// <param name="password">
	/// The <c>String</c> to digest - ignored if <c>null</c>/empty, otherwise its UTF-8 representation
	///                  is used as input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input. Note: if exception
	///                  encountered then returns the exception's simple class name
	/// </returns>
	/// <seealso cref="KeyUtils.GetFingerPrint"/>
	public static string GetFingerPrint(string password) {
		return GetFingerPrint(password, StandardCharsets.UTF_8);
	}

	/// <param name="password">The <c>String</c> to digest - ignored if <c>null</c>/empty</param>
	/// <param name="charset">
	/// The <c>Charset</c> to use in order to convert the string to its byte representation to use as
	///                  input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input. Note: if exception
	///                  encountered then returns the exception's simple class name
	/// </returns>
	/// <seealso cref="KeyUtils.GetFingerPrint"/>
	/// <seealso cref="KeyUtils.GetDefaultFingerPrintFactory"/>
	public static string GetFingerPrint(string password, Charset charset) {
		return GetFingerPrint(GetDefaultFingerPrintFactory(), password, charset);
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="key">the public key - ignored if <c>null</c></param>
	/// <returns>
	/// the fingerprint or <c>null</c> if no key. Note: if exception encountered then returns the
	///             exception's simple class name
	/// </returns>
	/// <seealso cref="KeyUtils.GetFingerPrint"/>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, PublicKey key) {
		return (key == null) ? null : GetFingerPrint(Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No digest factory").Create(), key);
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="key">the public key - ignored if <c>null</c></param>
	/// <returns>
	/// the fingerprint or <c>null</c> if no key. Note: if exception encountered then returns the
	///             exception's simple class name
	/// </returns>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(IDigest d, PublicKey key) {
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

	public static byte[] GetRawFingerprint(global::SshdSharp.Common.IFactory<IDigest> f, PublicKey key) {
		return (key == null) ? null : GetRawFingerprint(Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No digest factory").Create(), key);
	}

	public static byte[] GetRawFingerprint(IDigest d, PublicKey key) {
		if (key == null) {
			return null;
		}
		Buffer buffer = new ByteArrayBuffer();
		buffer.PutRawPublicKey(key);
		return DigestUtils.GetRawFingerprint(d, buffer.Array(), 0, buffer.Wpos());
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="s">
	/// The <c>String</c> to digest - ignored if <c>null</c>/empty, otherwise its UTF-8 representation is
	///           used as input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input. Note: if exception encountered then
	///           returns the exception's simple class name
	/// </returns>
	/// <seealso cref="KeyUtils.GetFingerPrint"/>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, string s) {
		return GetFingerPrint(f, s, StandardCharsets.UTF_8);
	}

	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to create the <see cref="IDigest"/> to use
	/// </param>
	/// <param name="s">The <c>String</c> to digest - ignored if <c>null</c>/empty</param>
	/// <param name="charset">
	/// The <c>Charset</c> to use in order to convert the string to its byte representation to use as
	///                 input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input Note: if exception encountered
	///                 then returns the exception's simple class name
	/// </returns>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(global::SshdSharp.Common.IFactory<IDigest> f, string s, Charset charset) {
		return GetFingerPrint(f.Create(), s, charset);
	}

	/// <param name="d">The <see cref="IDigest"/> to use</param>
	/// <param name="s">
	/// The <c>String</c> to digest - ignored if <c>null</c>/empty, otherwise its UTF-8 representation is
	///           used as input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input. Note: if exception encountered then
	///           returns the exception's simple class name
	/// </returns>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(IDigest d, string s) {
		return GetFingerPrint(d, s, StandardCharsets.UTF_8);
	}

	/// <param name="d">The <see cref="IDigest"/> to use to calculate the fingerprint</param>
	/// <param name="s">The string to digest - ignored if <c>null</c>/empty</param>
	/// <param name="charset">
	/// The <c>Charset</c> to use in order to convert the string to its byte representation to use as
	///                 input for the fingerprint
	/// </param>
	/// <returns>
	/// The fingerprint - <c>null</c> if <c>null</c>/empty input. Note: if exception encountered
	///                 then returns the exception's simple class name
	/// </returns>
	/// <seealso cref="DigestUtils.GetFingerPrint"/>
	public static string GetFingerPrint(IDigest d, string s, Charset charset) {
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

	/// <param name="expected">
	/// The expected fingerprint if <c>null</c> or empty then returns a failure with the default
	///                  fingerprint.
	/// </param>
	/// <param name="key">the <c>PublicKey</c> - if <c>null</c> then returns null.</param>
	/// <returns>
	/// SimpleImmutableEntry&lt;Boolean, String&gt; - key is success indicator, value is actual
	///                  fingerprint, <c>null</c> if no key.
	/// </returns>
	/// <seealso cref="KeyUtils.GetDefaultFingerPrintFactory"/>
	/// <seealso cref="KeyUtils.CheckFingerPrint"/>
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, PublicKey key) {
		return CheckFingerPrint(expected, GetDefaultFingerPrintFactory(), key);
	}

	/// <param name="expected">
	/// The expected fingerprint if <c>null</c> or empty then returns a failure with the default
	///                  fingerprint.
	/// </param>
	/// <param name="f">
	/// The <see cref="global::SshdSharp.Common.IFactory{T}"/> to be used to generate the default <see cref="IDigest"/> for the key
	/// </param>
	/// <param name="key">the <c>PublicKey</c> - if <c>null</c> then returns null.</param>
	/// <returns>
	/// SimpleImmutableEntry&lt;Boolean, String&gt; - key is success indicator, value is actual
	///                  fingerprint, <c>null</c> if no key.
	/// </returns>
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, global::SshdSharp.Common.IFactory<IDigest> f, PublicKey key) {
		return CheckFingerPrint(expected, Objects.RequireNonNull<global::SshdSharp.Common.IFactory<IDigest>>(f, "No digest factory").Create(), key);
	}

	/// <param name="expected">
	/// The expected fingerprint if <c>null</c> or empty then returns a failure with the default
	///                  fingerprint.
	/// </param>
	/// <param name="d">The <see cref="IDigest"/> to be used to generate the default fingerprint for the key</param>
	/// <param name="key">the <c>PublicKey</c> - if <c>null</c> then returns null.</param>
	/// <returns>
	/// SimpleImmutableEntry&lt;Boolean, String&gt; - key is success indicator, value is actual
	///                  fingerprint, <c>null</c> if no key.
	/// </returns>
	public static AbstractMap.SimpleImmutableEntry<bool?, string> CheckFingerPrint(string expected, IDigest d, PublicKey key) {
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
		IDigestFactory expectedFactory;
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
			expected = expectedFactory.Name.ToUpperCase() + ":" + expected;
		}
		string fingerprint = GetFingerPrint(expectedFactory, key);
		bool matches = BuiltinDigests.md5.Name.Equals(expectedFactory.Name) ? expected.EqualsIgnoreCase(fingerprint) : expected.Equals(fingerprint);
		return new AbstractMap.SimpleImmutableEntry<bool?, string>(matches, fingerprint);
	}

	/// <param name="kp">
	/// a key pair - ignored if <c>null</c>. If the private key is non-<c>null</c> then it is used to
	///            determine the type, otherwise the public one is used.
	/// </param>
	/// <returns>the key type or <c>null</c> if cannot determine it</returns>
	/// <seealso cref="KeyUtils.GetKeyType"/>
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

	/// <param name="key">a public or private key</param>
	/// <returns>the key type or <c>null</c> if cannot determine it</returns>
	public static string GetKeyType(Key key) {
		if (key == null) {
			return null;
		}
		else if (key is ISshPublicKey) {
			return ((ISshPublicKey)key).KeyType;
		}
		else if (key is DSAKey) {
			return IKeyPairProvider.SshDss;
		}
		else if (key is RSAKey) {
			return IKeyPairProvider.SshRsa;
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
				return curve.KeyType;
			}
		}
		else if (SecurityUtils.Eddsa.EqualsIgnoreCase(key.GetAlgorithm()) || SecurityUtils.Ed25519.EqualsIgnoreCase(key.GetAlgorithm())) {
			return IKeyPairProvider.SshEd25519;
		}
		return null;
	}

	/// <param name="keyType">A key type name - ignored if <c>null</c>/empty</param>
	/// <returns>A <c>List</c> of they canonical key name and all its aliases</returns>
	/// <seealso cref="KeyUtils.GetCanonicalKeyType"/>
	public static List<string> GetAllEquivalentKeyTypes(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return Collections.EmptyList<string>();
		}
		string canonicalName = GetCanonicalKeyType(keyType);
		List<string> equivalents = new ArrayList<string>();
		equivalents.Add(canonicalName);
		lock (KeyTypeAliases) {
			foreach (Map.Entry<string, string> ae in KeyTypeAliases.EntrySet()) {
				string alias = ae.GetKey();
				string name = ae.GetValue();
				if (canonicalName.EqualsIgnoreCase(name)) {
					equivalents.Add(alias);
				}
			}
		}
		return equivalents;
	}

	/// <param name="keyType">The available key-type - ignored if <c>null</c>/empty</param>
	/// <returns>The canonical key type - same as input if no alias registered for the provided key type</returns>
	/// <seealso cref="KeyUtils.RsaSha256KeyTypeAlias"/>
	/// <seealso cref="KeyUtils.RsaSha512KeyTypeAlias"/>
	public static string GetCanonicalKeyType(string keyType) {
		if (GenericUtils.IsEmpty(Strings.Chars(keyType))) {
			return keyType;
		}
		string canonicalName;
		lock (KeyTypeAliases) {
			canonicalName = KeyTypeAliases.Get(keyType);
		}
		if (GenericUtils.IsEmpty(Strings.Chars(canonicalName))) {
			return keyType;
		}
		return canonicalName;
	}

	/// <returns>
	/// A case insensitive <c>NavigableSet</c> of the currently registered key type &quot;aliases&quot;.
	/// </returns>
	/// <seealso cref="KeyUtils.GetCanonicalKeyType"/>
	public static NavigableSet<string> GetRegisteredKeyTypeAliases() {
		lock (KeyTypeAliases) {
			return KeyTypeAliases.IsEmpty() ? Collections.EmptyNavigableSet<string>() : GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, KeyTypeAliases.KeySet());
		}
	}

	/// <summary>Registers a collection of aliases to a canonical key type</summary>
	/// <param name="keyType">The (never <c>null</c>/empty) canonical name</param>
	/// <param name="aliases">The (never <c>null</c>/empty) aliases</param>
	/// <returns>A <c>List</c> of the replaced aliases - empty if no previous aliases for the canonical name</returns>
	public static List<string> RegisterCanonicalKeyTypes(string keyType, Collection<string> aliases) {
		ValidateUtils.CheckNotNullAndNotEmpty(keyType, "No key type value");
		ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(aliases, "No aliases provided");
		List<string> replaced = Collections.EmptyList<string>();
		lock (KeyTypeAliases) {
			foreach (string a in aliases) {
				ValidateUtils.CheckNotNullAndNotEmpty(a, "Null/empty alias registration for %s", keyType);
				string prev = KeyTypeAliases.Put(a, keyType);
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

	/// <param name="alias">The alias to unregister (ignored if <c>null</c>/empty)</param>
	/// <returns>The associated canonical key type - <c>null</c> if alias not registered</returns>
	public static string UnregisterCanonicalKeyTypeAlias(string alias) {
		if (GenericUtils.IsEmpty(Strings.Chars(alias))) {
			return alias;
		}
		lock (KeyTypeAliases) {
			return KeyTypeAliases.Remove(alias);
		}
	}

	/// <summary>Determines the key size in bits</summary>
	/// <param name="key">The <c>Key</c> to examine - ignored if <c>null</c></param>
	/// <returns>The key size - non-positive value if cannot determine it</returns>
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
				return curve.KeySize;
			}
		}
		else if (SecurityUtils.Eddsa.EqualsIgnoreCase(key.GetAlgorithm())) {
			return SecurityUtils.GetEDDSAKeySize(key);
		}
		return -1;
	}

	/// <param name="key">The <c>PublicKey</c> to be checked - ignored if <c>null</c></param>
	/// <param name="keySet">The keys to be searched - ignored if <c>null</c>/empty</param>
	/// <returns>The matching <c>PublicKey</c> from the keys or <c>null</c> if no match found</returns>
	/// <seealso cref="KeyUtils.CompareKeys"/>
	public static PublicKey FindMatchingKey(PublicKey key, params PublicKey[] keySet) {
		if (key == null || GenericUtils.IsEmpty<PublicKey>(keySet)) {
			return null;
		}
		else {
			return FindMatchingKey(key, Arrays.AsList<PublicKey>(keySet));
		}
	}

	/// <param name="key">The <c>PublicKey</c> to be checked - ignored if <c>null</c></param>
	/// <param name="keySet">The keys to be searched - ignored if <c>null</c>/empty</param>
	/// <returns>The matching <c>PublicKey</c> from the keys or <c>null</c> if no match found</returns>
	/// <seealso cref="KeyUtils.CompareKeys"/>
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
		else if ((k1 != null) && SecurityUtils.Eddsa.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.Eddsa.EqualsIgnoreCase(k2.GetAlgorithm())) {
			return SecurityUtils.CompareEDDSAPPublicKeys(k1, k2);
		}
		else if ((k1 != null) && SecurityUtils.Ed25519.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.Ed25519.EqualsIgnoreCase(k2.GetAlgorithm())) {
			return SecurityUtils.CompareEDDSAPPublicKeys(k1, k2);
		}
		else if ((k1 is SkED25519PublicKey) && (k2 is SkED25519PublicKey)) {
			return CompareSkEd25519Keys(((SkED25519PublicKey)(typeof(SkED25519PublicKey)).Cast(k1)), ((SkED25519PublicKey)(typeof(SkED25519PublicKey)).Cast(k2)));
		}
		else if ((k1 is IOpenSshCertificate) && (k2 is IOpenSshCertificate)) {
			return CompareOpenSSHCertificateKeys(((IOpenSshCertificate)(typeof(IOpenSshCertificate)).Cast(k1)), ((IOpenSshCertificate)(typeof(IOpenSshCertificate)).Cast(k2)));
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
		else if ((key != null) && SecurityUtils.Eddsa.EqualsIgnoreCase(key.GetAlgorithm())) {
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
		else if ((k1 != null) && SecurityUtils.Eddsa.EqualsIgnoreCase(k1.GetAlgorithm()) && (k2 != null) && SecurityUtils.Eddsa.EqualsIgnoreCase(k2.GetAlgorithm())) {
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

	public static bool CompareOpenSSHCertificateKeys(IOpenSshCertificate k1, IOpenSshCertificate k2) {
		if (k1 == k2) {
			return true;
		}
		else if (k1 == null || k2 == null) {
			return false;
			// both null is covered above
		}
		else {
			return Objects.Equals(k1.Serial, k2.Serial) && Arrays.Equals(k1.Signature, k2.Signature) && CompareKeys(k1.CertPubKey, k2.CertPubKey);
		}
	}

	public static RSAPublicKey RecoverRSAPublicKey(RSAPrivateKey privateKey) {
		if (privateKey is RSAPrivateCrtKey) {
			return RecoverFromRSAPrivateCrtKey((RSAPrivateCrtKey)privateKey);
		}
		else {
			// Not ideal, but best we can do under the circumstances
			return RecoverRSAPublicKey(privateKey.GetModulus(), DefaultRsaPublicExponent);
		}
	}

	public static RSAPublicKey RecoverFromRSAPrivateCrtKey(RSAPrivateCrtKey rsaKey) {
		return RecoverRSAPublicKey(rsaKey.GetPrimeP(), rsaKey.GetPrimeQ(), rsaKey.GetPublicExponent());
	}

	public static RSAPublicKey RecoverRSAPublicKey(BigInteger p, BigInteger q, BigInteger publicExponent) {
		return RecoverRSAPublicKey(p.Multiply(q), publicExponent);
	}

	public static RSAPublicKey RecoverRSAPublicKey(BigInteger modulus, BigInteger publicExponent) {
		KeyFactory kf = SecurityUtils.GetKeyFactory(RsaAlgorithm);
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
		KeyFactory kf = SecurityUtils.GetKeyFactory(DssAlgorithm);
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
		if (key is IOpenSshCertificate) {
			lock (SignatureAlgorithmMap) {
				return SignatureAlgorithmMap.Get(chosenAlgorithm);
			}
		}
		else {
			return chosenAlgorithm;
		}
	}

	public static bool IsCertificateAlgorithm(string algorithm) {
		lock (SignatureAlgorithmMap) {
			return SignatureAlgorithmMap.ContainsKey(algorithm);
		}
	}

	static KeyUtils() {
		DefaultRsaPublicExponent = BigInteger.ValueOf(65537);
		StrictlyProhibitedFilePermission = Collections.UnmodifiableSet<PosixFilePermission>(EnumSet.Of<PosixFilePermission>(PosixFilePermission.GROUP_READ, PosixFilePermission.GROUP_WRITE, PosixFilePermission.GROUP_EXECUTE, PosixFilePermission.OTHERS_READ, PosixFilePermission.OTHERS_WRITE, PosixFilePermission.OTHERS_EXECUTE));
		DefaultFingerprintDigestFactory = BuiltinDigests.sha256;
		DefaultDigestHolder = new AtomicReference<IDigestFactory>();
		ByKeyTypeDecodersMap = new TreeMap<string, IPublicKeyEntryDecoder<PublicKey, PrivateKey>>(Strings.CASE_INSENSITIVE_ORDER);
		ByKeyClassDecodersMap = new LinkedHashMap<System.Type, IPublicKeyEntryDecoder<PublicKey, PrivateKey>>();
		KeyTypeAliases = MapEntryUtils.NavigableMapBuilder.Builder<string, string>(Strings.CASE_INSENSITIVE_ORDER).Put(RsaSha256KeyTypeAlias, IKeyPairProvider.SshRsa).Put(RsaSha512KeyTypeAlias, IKeyPairProvider.SshRsa).Put(RsaSha256CertTypeAlias, IKeyPairProvider.SshRsaCert).Put(RsaSha512CertTypeAlias, IKeyPairProvider.SshRsaCert).Build();
		SignatureAlgorithmMap = MapEntryUtils.MapBuilder.Builder<string, string>().Put(RsaSha256CertTypeAlias, RsaSha256KeyTypeAlias).Put(RsaSha512CertTypeAlias, RsaSha512KeyTypeAlias).Put(IKeyPairProvider.SshRsaCert, IKeyPairProvider.SshRsa).Put(IKeyPairProvider.SshDssCert, IKeyPairProvider.SshDss).Put(IKeyPairProvider.SshEd25519Cert, IKeyPairProvider.SshEd25519).Put(IKeyPairProvider.SshEcdsaSha2Nistp256Cert, IKeyPairProvider.EcdsaSha2Nistp256).Put(IKeyPairProvider.SshEcdsaSha2Nistp384Cert, IKeyPairProvider.EcdsaSha2Nistp384).Put(IKeyPairProvider.SshEcdsaSha2Nistp521Cert, IKeyPairProvider.EcdsaSha2Nistp521).Build();
		{
			// order matters here, when, for example, SkED25519PublicKeyEntryDecoder is used, it registers the PrivateKey
			// type as java.security.PrivateKey, and all PrivateKey types are assignable to this, so it must be consulted last
			RegisterPublicKeyEntryDecoder(OpenSSHCertificateDecoder.Instance);
			RegisterPublicKeyEntryDecoder(RSAPublicKeyDecoder.Instance);
			RegisterPublicKeyEntryDecoder(DSSPublicKeyEntryDecoder.Instance);
			if (SecurityUtils.IsECCSupported()) {
				RegisterPublicKeyEntryDecoder(ECDSAPublicKeyEntryDecoder.Instance);
			}
			if (SecurityUtils.IsEDDSACurveSupported()) {
				RegisterPublicKeyEntryDecoder(SecurityUtils.GetEDDSAPublicKeyEntryDecoder());
			}
			// order matters, these must be last since they register their PrivateKey type as java.security.PrivateKey
			// there is logical code which discovers a decoder type by instance assignability to this registered type
			if (SecurityUtils.IsECCSupported()) {
				RegisterPublicKeyEntryDecoder(SkECDSAPublicKeyEntryDecoder.Instance);
			}
			if (SecurityUtils.IsEDDSACurveSupported()) {
				RegisterPublicKeyEntryDecoder(SkED25519PublicKeyEntryDecoder.Instance);
			}
		}
	}
}
