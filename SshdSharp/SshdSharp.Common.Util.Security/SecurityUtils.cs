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
namespace SshdSharp.Common.Util.Security;

using Sharpen;
using BouncyCastleSecurityProviderRegistrar = SshdSharp.Common.Util.Security.Bouncycastle.BouncyCastleSecurityProviderRegistrar;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using IKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.IKeyPairResourceParser;
using INamedResource = SshdSharp.Common.INamedResource;
using IRandomFactory = SshdSharp.Common.Random.IRandomFactory;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISignature = SshdSharp.Common.Signature.ISignature;
using JceRandomFactory = SshdSharp.Common.Random.JceRandomFactory;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSSHKeyPairResourceParser = SshdSharp.Common.Config.Keys.Loader.Openssh.OpenSSHKeyPairResourceParser;
using PEMResourceParserUtils = SshdSharp.Common.Config.Keys.Loader.Pem.PEMResourceParserUtils;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Specific security providers related code</summary>
public sealed class SecurityUtils {
	/// <summary>Bouncy Castle <see cref="ISecurityProviderRegistrar"/> name.</summary>
	[Sharpen.JavaName("BOUNCY_CASTLE")] public const string BouncyCastle = "BC";

	/// <summary>EDDSA support - should match <c>EdDSAKey.KEY_ALGORITHM</c></summary>
	[Sharpen.JavaName("EDDSA")] public const string Eddsa = "EdDSA";

	// A copy-paste from the original, but we don't want to drag the classes into the classpath
	// See EdDSAEngine.SIGNATURE_ALGORITHM
	[Sharpen.JavaName("CURVE_ED25519_SHA512")] public const string CurveEd25519Sha512 = "NONEwithEdDSA";

	[Sharpen.JavaName("ED25519")] public const string Ed25519 = "Ed25519";

	/// <summary>
	/// System property used to configure the value for the minimum supported Diffie-Hellman Group Exchange key size. If
	/// not set, then an internal auto-discovery mechanism is employed. If set to negative value then Diffie-Hellman
	/// Group Exchange is disabled. If set to a negative value then Diffie-Hellman Group Exchange is disabled
	/// </summary>
	[Sharpen.JavaName("MIN_DHGEX_KEY_SIZE_PROP")] public const string MinDhgexKeySizeProp = "org.apache.sshd.minDHGexKeySize";

	/// <summary>
	/// System property used to configure the value for the maximum supported Diffie-Hellman Group Exchange key size. If
	/// not set, then an internal auto-discovery mechanism is employed. If set to negative value then Diffie-Hellman
	/// Group Exchange is disabled. If set to a negative value then Diffie-Hellman Group Exchange is disabled
	/// </summary>
	[Sharpen.JavaName("MAX_DHGEX_KEY_SIZE_PROP")] public const string MaxDhgexKeySizeProp = "org.apache.sshd.maxDHGexKeySize";

	/// <summary>
	/// The min. key size value used for testing whether Diffie-Hellman Group Exchange is supported or not. According to
	/// RFC 4419 section 3: Servers and clients SHOULD support
	/// groups with a modulus length of k bits, where 1024 &lt;= k &lt;= 8192.
	///
	/// Note: this has been amended by RFC 8270
	/// </summary>
	[Sharpen.JavaName("MIN_DHGEX_KEY_SIZE")] public const int MinDhgexKeySize = 2048;

	[Sharpen.JavaName("PREFERRED_DHGEX_KEY_SIZE")] public const int PreferredDhgexKeySize = 4096;

	[Sharpen.JavaName("MAX_DHGEX_KEY_SIZE")] public const int MaxDhgexKeySize = 8192;

	/// <summary>
	/// Comma separated list of fully qualified <see cref="ISecurityProviderRegistrar"/>s to automatically register
	/// </summary>
	[Sharpen.JavaName("SECURITY_PROVIDER_REGISTRARS")] public const string SecurityProviderRegistrars = "org.apache.sshd.security.registrars";

	[Sharpen.JavaName("DEFAULT_SECURITY_PROVIDER_REGISTRARS")] public static readonly List<string> DefaultSecurityProviderRegistrars = Collections.UnmodifiableList<string>(Arrays.AsList<string>("org.apache.sshd.common.util.security.SunJCESecurityProviderRegistrar", "org.apache.sshd.common.util.security.bouncycastle.BouncyCastleSecurityProviderRegistrar", "org.apache.sshd.common.util.security.eddsa.EdDSASecurityProviderRegistrar"));

	/// <summary>
	/// System property used to control whether to automatically register the <c>Bouncyastle</c> JCE provider
	/// </summary>
	/// <remarks>Deprecated. Please use &quot;org.apache.sshd.security.provider.BC.enabled&quot;</remarks>
	[Sharpen.JavaName("REGISTER_BOUNCY_CASTLE_PROP")] public const string RegisterBouncyCastleProp = "org.apache.sshd.registerBouncyCastle";

	/// <summary>
	/// System property used to control whether Elliptic Curves are supported or not. If not set then the support is
	/// auto-detected. Note: if set to <c>true</c> it is up to the user to make sure that indeed there is a
	/// provider for them
	/// </summary>
	[Sharpen.JavaName("ECC_SUPPORTED_PROP")] public const string EccSupportedProp = "org.apache.sshd.eccSupport";

	/// <summary>
	/// System property used to decide whether EDDSA curves are supported or not (in addition or even in spite of
	/// <see cref="SecurityUtils.IsEDDSACurveSupported"/>). If not set or set to <c>true</c>, then the existence of the optional support
	/// classes determines the support.
	/// </summary>
	/// <remarks>Deprecated. Please use &quot;org.apache.sshd.security.provider.EdDSA.enabled&amp;qupt;</remarks>
	[Sharpen.JavaName("EDDSA_SUPPORTED_PROP")] public const string EddsaSupportedProp = "org.apache.sshd.eddsaSupport";

	[Sharpen.JavaName("PROP_DEFAULT_SECURITY_PROVIDER")] public const string PropDefaultSecurityProvider = "org.apache.sshd.security.defaultProvider";

	/// <summary>
	/// A boolean system property that can be set to <c>"true"</c> to enable FIPS mode. In FIPS mode, crypto-algorithms
	/// not approved in FIPS-140 will not be available.
	/// </summary>
	/// <remarks>
	/// Note: if this system property is not <c>"true"</c>, it can be overridden via <see cref="SecurityUtils.SetFipsMode"/>.
	/// </remarks>
	[Sharpen.JavaName("FIPS_ENABLED")] public const string FipsEnabled = "org.apache.sshd.security.fipsEnabled";

	[Sharpen.JavaName("MIN_DHG_KEY_SIZE_HOLDER")] private static readonly AtomicInteger MinDhgKeySizeHolder = new AtomicInteger(0);

	[Sharpen.JavaName("MAX_DHG_KEY_SIZE_HOLDER")] private static readonly AtomicInteger MaxDhgKeySizeHolder = new AtomicInteger(0);

	/*
	 * NOTE: we use a LinkedHashMap in order to preserve registration order in case several providers support the same
	 * security entity
	 */
	[Sharpen.JavaName("REGISTERED_PROVIDERS")] private static readonly Map<string, ISecurityProviderRegistrar> RegisteredProviders = new LinkedHashMap<string, ISecurityProviderRegistrar>();

	[Sharpen.JavaName("KEYPAIRS_PARSER_HODLER")] private static readonly AtomicReference<IKeyPairResourceParser> KeypairsParserHodler = new AtomicReference<IKeyPairResourceParser>();

	// If an entry already exists for the named provider, then it overrides its SecurityProviderRegistrar#isEnabled()
	[Sharpen.JavaName("APRIORI_DISABLED_PROVIDERS")] private static readonly Set<string> AprioriDisabledProviders = new TreeSet<string>();

	[Sharpen.JavaName("REGISTRATION_STATE_HOLDER")] private static readonly AtomicBoolean RegistrationStateHolder = new AtomicBoolean(false);

	[Sharpen.JavaName("DEFAULT_PROVIDER_HOLDER")] private static readonly AtomicReference<ISecurityProviderChoice> DefaultProviderHolder = new AtomicReference<ISecurityProviderChoice>();

	[Sharpen.JavaName("FIPS_MODE")] private static readonly AtomicReference<bool?> FipsMode = new AtomicReference<bool?>();

	private static bool? hasEcc;

	private SecurityUtils() {
		throw new System.NotSupportedException("No instance");
	}

	/// <summary>
	/// Unconditionally set FIPS mode, overriding the <see cref="SecurityUtils.FipsEnabled"/> system property.
	/// </summary>
	/// <exception cref="System.InvalidOperationException">
	/// if a call to <see cref="SecurityUtils.IsFipsMode"/> had already occurred and returned <c>false</c>.
	/// </exception>
	public static void SetFipsMode() {
		if (!FipsMode.CompareAndSet(null, Boolean.TRUE)) {
			if (!Boolean.TRUE.Equals(FipsMode.Get())) {
				throw new System.InvalidOperationException("FIPS mode was already set to FALSE");
			}
		}
	}

	/// <summary>
	/// Tells whether FIPS mode is enabled, either through the system property <see cref="SecurityUtils.FipsEnabled"/> or via
	/// <see cref="SecurityUtils.SetFipsMode"/>.
	/// </summary>
	/// <returns><c>true</c> if FIPS mode is enabled, <c>false</c> otherwise.</returns>
	public static bool IsFipsMode() {
		bool? value = FipsMode.Get();
		if (FipsMode.Get() == null) {
			value = Boolean.GetBoolean(FipsEnabled);
			if (!FipsMode.CompareAndSet(null, value)) {
				value = FipsMode.Get();
			}
		}
		return value.Value;
	}

	/// <param name="name">The provider's name - never <c>null</c>/empty</param>
	/// <returns><c>true</c> if the provider is marked as disabled a-priori</returns>
	/// <seealso cref="SecurityUtils.SetAPrioriDisabledProvider"/>
	public static bool IsAPrioriDisabledProvider(string name) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No provider name specified");
		lock (AprioriDisabledProviders) {
			return AprioriDisabledProviders.Contains(name);
		}
	}

	/// <summary>
	/// Marks a provider's registrar as &quot;a-priori&quot; programatically so that when its
	/// <see cref="ISecurityProviderRegistrar.IsEnabled"/> is eventually consulted it will return <c>false</c> regardless of
	/// the configured value for the specific provider registrar instance. Note: has no effect if the provider has
	/// already been registered.
	/// </summary>
	/// <param name="name">The provider's name - never <c>null</c>/empty</param>
	/// <param name="disabled"><c>true</c> whether to disable it a-priori</param>
	/// <seealso cref="SecurityUtils.IsAPrioriDisabledProvider"/>
	public static void SetAPrioriDisabledProvider(string name, bool disabled) {
		ValidateUtils.CheckNotNullAndNotEmpty(name, "No provider name specified");
		lock (AprioriDisabledProviders) {
			if (disabled) {
				AprioriDisabledProviders.Add(name);
			}
			else {
				AprioriDisabledProviders.Remove(name);
			}
		}
	}

	/// <returns>A copy if the current a-priori disabled providers names</returns>
	public static Set<string> GetAPrioriDisabledProviders() {
		lock (AprioriDisabledProviders) {
			return new TreeSet<string>(AprioriDisabledProviders);
		}
	}

	/// <returns><c>true</c> if Elliptic Curve Cryptography is supported</returns>
	/// <seealso cref="SecurityUtils.EccSupportedProp"/>
	public static bool IsECCSupported() {
		if (hasEcc == null) {
			string propValue = JavaSystem.GetProperty(EccSupportedProp);
			if (GenericUtils.IsEmpty(Strings.Chars(propValue))) {
				try {
					GetKeyPairGenerator(KeyUtils.EcAlgorithm);
					hasEcc = Boolean.TRUE;
				}
				catch (System.Exception t) {
					hasEcc = Boolean.FALSE;
				}
			}
			else {
				Logger logger = LoggerFactory.GetLogger(typeof(SecurityUtils));
				logger.Info("Override ECC support value: {}", propValue);
				hasEcc = Boolean.ValueOf(propValue);
			}
		}
		return hasEcc.Value;
	}

	/// <returns><c>true</c> if Diffie-Hellman Group Exchange is supported</returns>
	/// <seealso cref="SecurityUtils.GetMinDHGroupExchangeKeySize"/>
	/// <seealso cref="SecurityUtils.GetMaxDHGroupExchangeKeySize"/>
	public static bool IsDHGroupExchangeSupported() {
		int maxSize = GetMaxDHGroupExchangeKeySize();
		int minSize = GetMinDHGroupExchangeKeySize();
		return (minSize > 0) && (maxSize > 0) && (minSize <= maxSize);
	}

	/// <param name="keySize">The expected key size</param>
	/// <returns><c>true</c> if Oakely Diffie-Hellman Group Exchange is supported for the specified key size</returns>
	/// <seealso cref="SecurityUtils.IsDHGroupExchangeSupported"/>
	/// <seealso cref="SecurityUtils.GetMaxDHGroupExchangeKeySize"/>
	public static bool IsDHOakelyGroupSupported(int keySize) {
		return IsDHGroupExchangeSupported() && (GetMaxDHGroupExchangeKeySize() >= keySize);
	}

	/// <returns>
	/// The minimum supported Diffie-Hellman Group Exchange key size, or non-positive if not supported
	/// </returns>
	public static int GetMinDHGroupExchangeKeySize() {
		return ResolveDHGEXKeySizeValue(MinDhgKeySizeHolder, MinDhgexKeySizeProp, MinDhgexKeySize);
	}

	/// <summary>
	/// Set programmatically the reported value for <see cref="SecurityUtils.GetMinDHGroupExchangeKeySize"/>
	/// </summary>
	/// <param name="keySize">
	/// The reported key size - if zero, then it will be auto-detected, if negative then DH group exchange
	///                will be disabled
	/// </param>
	public static void SetMinDHGroupExchangeKeySize(int keySize) {
		lock (MinDhgKeySizeHolder) {
			MinDhgKeySizeHolder.Set(keySize);
		}
	}

	/// <returns>
	/// The maximum supported Diffie-Hellman Group Exchange key size, or non-positive if not supported
	/// </returns>
	public static int GetMaxDHGroupExchangeKeySize() {
		return ResolveDHGEXKeySizeValue(MaxDhgKeySizeHolder, MaxDhgexKeySizeProp, MaxDhgexKeySize);
	}

	/// <summary>
	/// Set programmatically the reported value for <see cref="SecurityUtils.GetMaxDHGroupExchangeKeySize"/>
	/// </summary>
	/// <param name="keySize">
	/// The reported key size - if zero, then it will be auto-detected, if negative then DH group exchange
	///                will be disabled
	/// </param>
	public static void SetMaxDHGroupExchangeKeySize(int keySize) {
		lock (MaxDhgKeySizeHolder) {
			MaxDhgKeySizeHolder.Set(keySize);
		}
	}

	private static int ResolveDHGEXKeySizeValue(AtomicInteger holder, string propName, int maxKeySize) {
		int maxSupportedKeySize;
		lock (holder) {
			maxSupportedKeySize = holder.Get();
			if (maxSupportedKeySize != 0) {
				// 1st time we are called ?
				return maxSupportedKeySize;
			}
			string propValue = JavaSystem.GetProperty(propName);
			if (GenericUtils.IsEmpty(Strings.Chars(propValue))) {
				maxSupportedKeySize = -1;
				// Go down from max. to min. to ensure we stop at 1st maximum value success
				for (int testKeySize = maxKeySize; testKeySize >= MinDhgexKeySize; testKeySize -= 1024) {
					if (IsDHGroupExchangeSupported(testKeySize)) {
						maxSupportedKeySize = testKeySize;
						break;
					}
				}
			}
			else {
				Logger logger = LoggerFactory.GetLogger(typeof(SecurityUtils));
				logger.Info("Override DH group exchange key size via {}: {}", propName, propValue);
				maxSupportedKeySize = Integer.ParseInt(propValue);
				// negative is OK - means user wants to disable DH group exchange
				ValidateUtils.CheckTrue(maxSupportedKeySize != 0, "Configured " + propName + " value must be non-zero: %d", maxSupportedKeySize);
			}
			holder.Set(maxSupportedKeySize);
		}
		return maxSupportedKeySize;
	}

	public static bool IsDHGroupExchangeSupported(int maxKeySize) {
		ValidateUtils.CheckTrue(maxKeySize > Byte.SIZE, "Invalid max. key size: %d", maxKeySize);
		try {
			BigInteger r = BigInteger.ZERO.SetBit(maxKeySize - 1);
			DHParameterSpec dhSkipParamSpec = new DHParameterSpec(r, r);
			KeyPairGenerator kpg = GetKeyPairGenerator("DH");
			kpg.Initialize(dhSkipParamSpec);
			return true;
		}
		catch (GeneralSecurityException t) {
			return false;
		}
	}

	public static ISecurityProviderChoice GetDefaultProviderChoice() {
		ISecurityProviderChoice choice;
		lock (DefaultProviderHolder) {
			choice = DefaultProviderHolder.Get();
			if (choice != null) {
				return choice;
			}
			string name = JavaSystem.GetProperty(PropDefaultSecurityProvider);
			choice = (GenericUtils.IsEmpty(Strings.Chars(name)) || PropertyResolverUtils.IsNoneValue(name)) ? ISecurityProviderChoice.Empty : ISecurityProviderChoice.ToSecurityProviderChoice(name);
			DefaultProviderHolder.Set(choice);
		}
		return choice;
	}

	public static void SetDefaultProviderChoice(ISecurityProviderChoice choice) {
		DefaultProviderHolder.Set(choice);
	}

	/// <returns>A copy of the currently registered security providers</returns>
	public static Set<string> GetRegisteredProviders() {
		// returns a COPY of the providers in order to avoid modifications
		lock (RegisteredProviders) {
			return new TreeSet<string>(RegisteredProviders.KeySet());
		}
	}

	public static bool IsBouncyCastleRegistered() {
		Register();
		return IsProviderRegistered(BouncyCastle);
	}

	public static bool IsProviderRegistered(string provider) {
		return GetRegisteredProvider(provider) != null;
	}

	public static ISecurityProviderRegistrar GetRegisteredProvider(string provider) {
		ValidateUtils.CheckNotNullAndNotEmpty(provider, "No provider name specified");
		lock (RegisteredProviders) {
			return RegisteredProviders.Get(provider);
		}
	}

	public static bool IsRegistrationCompleted() {
		return RegistrationStateHolder.Get();
	}

	private static void Register() {
		lock (RegistrationStateHolder) {
			if (RegistrationStateHolder.Get()) {
				return;
			}
			bool bouncyCastleRegistered = RegisterSecurityProvider(new BouncyCastleSecurityProviderRegistrar()) != null;
			ISecurityProviderChoice choice = GetDefaultProviderChoice();
			if (((choice == null) || (choice == ISecurityProviderChoice.Empty)) && bouncyCastleRegistered) {
				SetDefaultProviderChoice(ISecurityProviderChoice.ToSecurityProviderChoice(BouncyCastle));
			}
			RegistrationStateHolder.Set(true);
		}
	}

	/// <param name="registrar">The registrar instance to register</param>
	/// <returns>
	/// The registered instance - may be different than required if already registered. Returns
	///                   <c>null</c> if not already registered and not enabled or not supported registrar.
	/// </returns>
	public static ISecurityProviderRegistrar RegisterSecurityProvider(ISecurityProviderRegistrar registrar) {
		Objects.RequireNonNull<ISecurityProviderRegistrar>(registrar, "No registrar instance to register");
		string name = registrar.Name;
		ISecurityProviderRegistrar registeredInstance = GetRegisteredProvider(name);
		if ((registeredInstance == null) && registrar.IsEnabled && registrar.IsSupported) {
			try {
				ISecurityProviderRegistrar.RegisterSecurityProvider(registrar);
				lock (RegisteredProviders) {
					RegisteredProviders.Put(name, registrar);
				}
				return registrar;
			}
			catch (System.Exception t) {
				Logger logger = LoggerFactory.GetLogger(typeof(SecurityUtils));
				logger.Error("Failed {} to register {} as a JCE provider: {}", t.GetType().GetSimpleName(), name, t.Message);
				throw new System.ArgumentException("Failed to register " + name + " as a JCE provider", t);
			}
		}
		return registeredInstance;
	}

	///////////////// Bouncycastle specific implementations //////////////////
	/* -------------------------------------------------------------------- */
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <param name="resourceKey">
	/// An identifier of the key being loaded - used as argument to the
	///                                  <c>FilePasswordProvider#getPassword</c> invocation
	/// </param>
	/// <param name="inputStream">The <c>InputStream</c> for the private key</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded key is
	///                                  guaranteed not to be encrypted
	/// </param>
	/// <returns>The loaded <c>KeyPair</c>-s - or <c>null</c> if none loaded</returns>
	/// <exception cref="System.IO.IOException">If failed to read/parse the input stream</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	public static Iterable<KeyPair> LoadKeyPairIdentities(ISessionContext session, INamedResource resourceKey, InputStream inputStream, IFilePasswordProvider provider) {
		IKeyPairResourceParser parser = GetKeyPairResourceParser();
		if (parser == null) {
			throw new NoSuchProviderException("No registered key-pair resource parser");
		}
		Collection<KeyPair> ids = parser.LoadKeyPairs(session, resourceKey, provider, inputStream);
		int numLoaded = GenericUtils.Size(ids);
		if (numLoaded <= 0) {
			return null;
		}
		return ids;
	}

	/* -------------------------------------------------------------------- */
	public static IDecryptor GetBouncycastleEncryptedPrivateKeyInfoDecryptor() {
		return EncryptedPrivateKeyInfoDecryptor.Instance;
	}

	public static IRandomFactory GetRandomFactory() {
		return JceRandomFactory.Instance;
	}

	///////////////////////////// ED25519 support ///////////////////////////////
	/// <returns><c>true</c> if EDDSA curves (e.g., <c>ed25519</c>) are supported</returns>
	public static bool IsEDDSACurveSupported() {
		return GetEdDSASupport().IsPresent();
	}

	public static bool IsNetI2pCryptoEdDSARegistered() {
		Register();
		return IsProviderRegistered(Eddsa);
	}

	public static Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> GetEdDSASupport() {
		Register();
		lock (RegisteredProviders) {
			// Prefer the net.i2p.crypto provider if it's available for backwards compatibility
			ISecurityProviderRegistrar netI2pCryptoProvider = RegisteredProviders.Get(Eddsa);
			if (netI2pCryptoProvider != null) {
				Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = netI2pCryptoProvider.EdDSASupport;
				if (support.IsPresent()) {
					return support;
				}
			}
			foreach (Map.Entry<string, ISecurityProviderRegistrar> entry in RegisteredProviders.EntrySet()) {
				Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = entry.GetValue().EdDSASupport;
				if (support.IsPresent()) {
					return support;
				}
			}
		}
		return Optional.Empty<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>>();
	}

	/* -------------------------------------------------------------------- */
	public static global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PublicKey, PrivateKey> GetEDDSAPublicKeyEntryDecoder() {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new System.NotSupportedException(Eddsa + " provider N/A");
		}
		return support.Get().EDDSAPublicKeyEntryDecoder;
	}

	public static global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PublicKey, PrivateKey> GetOpenSSHEDDSAPrivateKeyEntryDecoder() {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new System.NotSupportedException(Eddsa + " provider N/A");
		}
		return support.Get().OpenSSHEDDSAPrivateKeyEntryDecoder;
	}

	public static ISignature GetEDDSASigner() {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (support.IsPresent()) {
			return support.Get().EDDSASigner;
		}
		throw new System.NotSupportedException(Eddsa + " Signer not available");
	}

	public static int GetEDDSAKeySize(Key key) {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		return support.Map<int?>(new FunctionLambda<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>, int?>((edDSASupport) => edDSASupport.GetEDDSAKeySize(key))).OrElse(-1).Value;
	}

	public static System.Type GetEDDSAPublicKeyType() {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			return typeof(PublicKey);
		}
		return support.Get().EDDSAPublicKeyType;
	}

	public static System.Type GetEDDSAPrivateKeyType() {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			return typeof(PrivateKey);
		}
		return support.Get().EDDSAPrivateKeyType;
	}

	public static bool CompareEDDSAPPublicKeys(PublicKey k1, PublicKey k2) {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		return support.Map<bool?>(new FunctionLambda<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>, bool?>((edDSASupport) => edDSASupport.CompareEDDSAPPublicKeys(k1, k2))).OrElse(false).Value;
	}

	public static bool CompareEDDSAPrivateKeys(PrivateKey k1, PrivateKey k2) {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		return support.Map<bool?>(new FunctionLambda<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>, bool?>((edDSASupport) => edDSASupport.CompareEDDSAPrivateKeys(k1, k2))).OrElse(false).Value;
	}

	public static PublicKey RecoverEDDSAPublicKey(PrivateKey key) {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new NoSuchAlgorithmException(Eddsa + " provider not supported");
		}
		return support.Get().RecoverEDDSAPublicKey(key);
	}

	public static PublicKey GenerateEDDSAPublicKey(string keyType, byte[] seed) {
		if (!IKeyPairProvider.SshEd25519.Equals(keyType)) {
			throw new InvalidKeyException("Unsupported key type: " + keyType);
		}
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new NoSuchAlgorithmException(Eddsa + " provider not supported");
		}
		return support.Get().GenerateEDDSAPublicKey(seed);
	}

	public static PrivateKey GenerateEDDSAPrivateKey(string keyType, byte[] seed) {
		if (!IKeyPairProvider.SshEd25519.Equals(keyType)) {
			throw new InvalidKeyException("Unsupported key type: " + keyType);
		}
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new NoSuchAlgorithmException(Eddsa + " provider not supported");
		}
		return support.Get().GenerateEDDSAPrivateKey(seed);
	}

	public static B PutRawEDDSAPublicKey<B>(B buffer, PublicKey key) where B : Buffer {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new System.NotSupportedException(Eddsa + " provider not supported");
		}
		return support.Get().PutRawEDDSAPublicKey<B>(buffer, key);
	}

	public static B PutEDDSAKeyPair<B>(B buffer, KeyPair kp) where B : Buffer {
		return PutEDDSAKeyPair<B>(buffer, Objects.RequireNonNull<KeyPair>(kp, "No key pair").GetPublic(), kp.GetPrivate());
	}

	public static B PutEDDSAKeyPair<B>(B buffer, PublicKey pubKey, PrivateKey prvKey) where B : Buffer {
		Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport<PublicKey, PrivateKey>> support = GetEdDSASupport();
		if (!support.IsPresent()) {
			throw new System.NotSupportedException(Eddsa + " provider not supported");
		}
		return support.Get().PutEDDSAKeyPair<B>(buffer, pubKey, prvKey);
	}

	public static KeyPair ExtractEDDSAKeyPair(Buffer buffer, string keyType) {
		if (!IKeyPairProvider.SshEd25519.Equals(keyType)) {
			throw new InvalidKeyException("Unsupported key type: " + keyType);
		}
		if (!IsEDDSACurveSupported()) {
			throw new NoSuchAlgorithmException(Eddsa + " provider not supported");
		}
		throw new GeneralSecurityException("Full SSHD-440 implementation N/A");
	}

	/// <summary>//////////////////////////////////////////////////////////////////////</summary>
	public static IKeyPairResourceParser GetKeyPairResourceParser() {
		IKeyPairResourceParser parser;
		lock (KeypairsParserHodler) {
			parser = KeypairsParserHodler.Get();
			if (parser != null) {
				return parser;
			}
			parser = IKeyPairResourceParser.Aggregate(PEMResourceParserUtils.Proxy, OpenSSHKeyPairResourceParser.Instance);
			KeypairsParserHodler.Set(parser);
		}
		return parser;
	}

	/// <param name="parser">
	/// The system-wide <c>KeyPairResourceParser</c> to use. If set to <c>null</c>, then the default
	///               parser will be re-constructed on next call to <see cref="SecurityUtils.GetKeyPairResourceParser"/>
	/// </param>
	public static void SetKeyPairResourceParser(IKeyPairResourceParser parser) {
		lock (KeypairsParserHodler) {
			KeypairsParserHodler.Set(parser);
		}
	}

	/// <summary>///////////////////////// Security entities factories ////////////////////////////</summary>
	public static AlgorithmParameters GetAlgorithmParameters(string algorithm) {
		return AlgorithmParameters.GetInstance(algorithm);
	}

	public static KeyFactory GetKeyFactory(string algorithm) {
		return KeyFactory.GetInstance(algorithm);
	}

	public static Cipher GetCipher(string algorithm) {
		return Cipher.GetInstance(algorithm);
	}

	public static MessageDigest GetMessageDigest(string algorithm) {
		return MessageDigest.GetInstance(algorithm);
	}

	public static KeyPairGenerator GetKeyPairGenerator(string algorithm) {
		return KeyPairGenerator.GetInstance(algorithm);
	}

	public static KeyAgreement GetKeyAgreement(string algorithm) {
		return KeyAgreement.GetInstance(algorithm);
	}

	public static Mac GetMac(string algorithm) {
		return Mac.GetInstance(algorithm);
	}

	public static Signature GetSignature(string algorithm) {
		return Signature.GetInstance(algorithm);
	}

	public static CertificateFactory GetCertificateFactory(string algorithm) {
		return CertificateFactory.GetInstance(algorithm);
	}
}
