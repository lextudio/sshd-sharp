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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using OptionalFeature = SshdSharp.Common.OptionalFeature;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using SyspropsMapWrapper = SshdSharp.Common.SyspropsMapWrapper;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public interface SecurityProviderRegistrar : SecurityProviderChoice, OptionalFeature, PropertyResolver {
	/// <summary>Base name for configuration properties related to security providers</summary>
	[Sharpen.JavaName("CONFIG_PROP_BASE")] public const string ConfigPropBase = "org.apache.sshd.security.provider";

	/// <summary>
	/// Property used to configure whether the provider is enabled regardless of whether it is supported.
	/// </summary>
	/// <seealso cref="SecurityProviderRegistrar.IsEnabled"/>
	[Sharpen.JavaName("ENABLED_PROPERTY")] public const string EnabledProperty = "enabled";

	/// <summary>
	/// Property used to configure whether to use the provider's name rather than its <c>Provider</c> instance
	/// </summary>
	/// <seealso cref="SecurityProviderRegistrar.IsNamedProviderUsed"/>
	[Sharpen.JavaName("NAMED_PROVIDER_PROPERTY")] public const string NamedProviderProperty = "useNamed";

	[Sharpen.JavaName("ALL_OPTIONS_VALUE")] public const string AllOptionsValue = "all";

	[Sharpen.JavaName("ALL_OPTIONS_WILDCARD")] public const string AllOptionsWildcard = "*";

	[Sharpen.JavaName("NO_OPTIONS_VALUE")] public const string NoOptionsValue = "none";

	/// <summary>
	/// All the entities that are used in calls to <see cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	/// </summary>
	[Sharpen.JavaName("SECURITY_ENTITIES")] public static readonly List<System.Type> SecurityEntities = Collections.UnmodifiableList<System.Type>(Arrays.AsList<System.Type>(typeof(Cipher), typeof(KeyFactory), typeof(MessageDigest), typeof(KeyPairGenerator), typeof(KeyAgreement), typeof(Mac), typeof(Signature), typeof(CertificateFactory)));

	string BasePropertyName => SecurityProviderRegistrar.ConfigPropBase + "." + Name;

	string GetConfigurationPropertyName(string name) {
		return BasePropertyName + "." + name;
	}

	/// <summary>
	/// <c>true</c> if the provider is enabled regardless of whether it is supported - default=<c>true</c>.
	///         Note: checks if the provider has been programmatically disabled via
	///         <see cref="SecurityUtils.SetAPrioriDisabledProvider"/>
	/// </summary>
	/// <value>
	/// <c>true</c> if the provider is enabled regardless of whether it is supported - default=<c>true</c>.
	///         Note: checks if the provider has been programmatically disabled via
	///         <see cref="SecurityUtils.SetAPrioriDisabledProvider"/>
	/// </value>
	/// <seealso cref="SecurityProviderRegistrar.EnabledProperty"/>
	bool IsEnabled {
		get {
			if (SecurityUtils.IsAPrioriDisabledProvider(Name)) {
				return false;
			}
			string configPropName = GetConfigurationPropertyName(SecurityProviderRegistrar.EnabledProperty);
			return this.GetBooleanProperty(configPropName, true);
		}
	}

	PropertyResolver ParentPropertyResolver => SyspropsMapWrapper.RawPropsResolver;

	Map<string, object> Properties => global::SshdSharp.Common.Util.IgnoringEmptyMap.GetInstance<string, object>();

	/// <param name="transformation">The requested <c>Cipher</c> transformation</param>
	/// <returns><c>true</c> if this security provider supports the transformation</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsCipherSupported(string transformation) {
		return IsSecurityEntitySupported(typeof(Cipher), transformation);
	}

	/// <param name="algorithm">The <c>KeyFactory</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsKeyFactorySupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyFactory), algorithm);
	}

	/// <param name="algorithm">The <c>MessageDigest</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsMessageDigestSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(MessageDigest), algorithm);
	}

	/// <param name="algorithm">The <c>KeyPairGenerator</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsKeyPairGeneratorSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyPairGenerator), algorithm);
	}

	/// <param name="algorithm">The <c>KeyAgreement</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsKeyAgreementSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyAgreement), algorithm);
	}

	/// <param name="algorithm">The <c>Mac</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsMacSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(Mac), algorithm);
	}

	/// <param name="algorithm">The <c>Signature</c> algorithm</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsSignatureSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(Signature), algorithm);
	}

	/// <param name="type">The <c>CertificateFactory</c> type</param>
	/// <returns><c>true</c> if this security provider supports the algorithm</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	bool IsCertificateFactorySupported(string type) {
		return IsSecurityEntitySupported(typeof(CertificateFactory), type);
	}

	/// <summary>The EdDSA support implementation associated with the security provider (if applicable)</summary>
	/// <value>the EdDSA support implementation associated with the security provider (if applicable)</value>
	Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>> EdDSASupport => Optional.Empty<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>>();

	/// <param name="entityType">The requested entity type - its simple name serves to build the configuration property name.</param>
	/// <returns>Configuration value to use if no specific configuration provided - default=empty</returns>
	/// <seealso cref="SecurityProviderRegistrar.IsSecurityEntitySupported"/>
	string GetDefaultSecurityEntitySupportValue(System.Type entityType) {
		return "";
	}

	bool IsSecurityEntitySupported(System.Type entityType, string name) {
		string defaultValue = GetDefaultSecurityEntitySupportValue(entityType);
		return SecurityProviderRegistrar.IsSecurityEntitySupported(this, entityType, name, defaultValue);
	}

	/// <summary>
	/// <c>true</c> if to use the provider's name rather than its <c>Provider</c> instance -
	///         default=<c>true</c>
	/// </summary>
	/// <value>
	/// <c>true</c> if to use the provider's name rather than its <c>Provider</c> instance -
	///         default=<c>true</c>
	/// </value>
	/// <seealso cref="SecurityProviderRegistrar.NamedProviderProperty"/>
	/// <seealso cref="SecurityProviderChoice.SecurityProvider"/>
	/// <seealso cref="SecurityProviderRegistrar.RegisterSecurityProvider"/>
	bool IsNamedProviderUsed => PropertyResolverUtils.GetBooleanProperty(this, GetConfigurationPropertyName(SecurityProviderRegistrar.NamedProviderProperty), true);

	/// <param name="v">Value to be examined</param>
	/// <returns>
	/// <c>true</c> if the value equals (case insensitive) to either <see cref="SecurityProviderRegistrar.AllOptionsValue"/> or
	///           <see cref="SecurityProviderRegistrar.AllOptionsWildcard"/>
	/// </returns>
	public static bool IsAllOptionsValue(string v) {
		return SecurityProviderRegistrar.AllOptionsValue.EqualsIgnoreCase(v) || SecurityProviderRegistrar.AllOptionsWildcard.EqualsIgnoreCase(v);
	}

	/// <summary>
	/// Checks whether the requested entity type algorithm/name is listed as supported by the registrar's configuration
	/// </summary>
	/// <param name="registrar">The <see cref="SecurityProviderRegistrar"/></param>
	/// <param name="entityType">The requested entity type - its simple name serves to build the configuration property name.</param>
	/// <param name="name">
	/// The requested algorithm/name - Note: if the requested entity is a <c>Cipher</c> then
	///                      the argument is assumed to be a possible &quot;/&quot; separated transformation and parsed
	///                      as such in order to retrieve the pure cipher name
	/// </param>
	/// <param name="defaultValue">Configuration value to use if no specific configuration provided</param>
	/// <returns>
	/// <c>true</c> registrar is supported and the value is listed (case insensitive) or *
	///                      the property is one of the &quot;all&quot; markers
	/// </returns>
	/// <seealso cref="OptionalFeature.IsSupported"/>
	/// <seealso cref="SecurityProviderRegistrar.IsAllOptionsValue"/>
	public static bool IsSecurityEntitySupported(SecurityProviderRegistrar registrar, System.Type entityType, string name, string defaultValue) {
		return Objects.RequireNonNull<SecurityProviderRegistrar>(registrar, "No registrar instance").IsSupported && SecurityProviderRegistrar.IsSecurityEntitySupported(registrar, registrar.GetConfigurationPropertyName(entityType.GetSimpleName()), entityType, name, defaultValue);
	}

	public static bool IsSecurityEntitySupported(PropertyResolver resolver, string propName, System.Type entityType, string name, string defaultValue) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return false;
		}
		string propValue = resolver.GetString(propName);
		if (GenericUtils.IsEmpty(Strings.Chars(propValue))) {
			propValue = defaultValue;
		}
		if (SecurityProviderRegistrar.NoOptionsValue.EqualsIgnoreCase(propValue)) {
			return false;
		}
		string[] values = GenericUtils.Split(propValue, ',');
		if (GenericUtils.IsEmpty<string>(values)) {
			return false;
		}
		if ((values.Length == 1) && SecurityProviderRegistrar.IsAllOptionsValue(values[0])) {
			return true;
		}
		string effectiveName = SecurityProviderRegistrar.GetEffectiveSecurityEntityName(entityType, name);
		int index = Arrays.BinarySearch<string>(values, effectiveName, Strings.CASE_INSENSITIVE_ORDER);
		return index >= 0;
	}

	/// <summary>
	/// Determines the &quot;pure&quot; security entity name - e.g., for <c>Cipher</c>s it strips the trailing
	/// transformation specification in order to extract the base cipher name - e.g., &quot;AES/CBC/NoPadding&quot; =&gt;
	/// &quot;AES&quot;
	/// </summary>
	/// <param name="entityType">The security entity type - ignored if <c>null</c></param>
	/// <param name="name">The effective name - ignored if <c>null</c>/empty</param>
	/// <returns>The resolved name</returns>
	public static string GetEffectiveSecurityEntityName(System.Type entityType, string name) {
		if ((entityType == null) || GenericUtils.IsEmpty(Strings.Chars(name)) || (!(typeof(Cipher)).IsAssignableFrom(entityType))) {
			return name;
		}
		int pos = name.IndexOfOrdinal('/');
		return (pos > 0) ? name.SubstringTo(0, pos) : name;
	}

	/// <summary>
	/// Attempts to register the security provider represented by the registrar if not already registered. Note:
	/// if <see cref="SecurityProviderRegistrar.IsNamedProviderUsed"/> is <c>true</c> then the generated provider will be
	/// added to the system's list of known providers.
	/// </summary>
	/// <param name="registrar">The <see cref="SecurityProviderRegistrar"/></param>
	/// <returns><c>true</c> if no provider was previously registered</returns>
	/// <seealso cref="SecurityProviderChoice.SecurityProvider"/>
	public static bool RegisterSecurityProvider(SecurityProviderRegistrar registrar) {
		string name = ValidateUtils.CheckNotNullAndNotEmpty((registrar == null) ? null : registrar.ProviderName, "No name for registrar=%s", registrar);
		Provider p = Security.GetProvider(name);
		if (p != null) {
			return false;
		}
		p = ValidateUtils.CheckNotNull<Provider>(registrar.SecurityProvider, "No provider created for registrar %s of %s", registrar.Name, name);
		if (registrar.IsNamedProviderUsed) {
			Security.AddProvider(p);
		}
		return true;
	}

	public static SecurityProviderRegistrar FindSecurityProviderRegistrarBySecurityEntity<T0_>(Predicate<SecurityProviderRegistrar> entitySelector, Collection<T0_> registrars) where T0_ : class, SecurityProviderRegistrar {
		return GenericUtils.FindFirstMatchingMember<SecurityProviderRegistrar>(new PredicateLambda<SecurityProviderRegistrar>((r) => ((SecurityProviderRegistrar)r).IsEnabled && r.IsSupported && entitySelector.Test(r)), Collections.ListOf<SecurityProviderRegistrar>(registrars));
	}

	PropertyResolver PropertyResolver.ParentPropertyResolver => ParentPropertyResolver;

	Map<string, object> PropertyResolver.Properties => Properties;

	bool SecurityProviderChoice.IsNamedProviderUsed => IsNamedProviderUsed;
}
