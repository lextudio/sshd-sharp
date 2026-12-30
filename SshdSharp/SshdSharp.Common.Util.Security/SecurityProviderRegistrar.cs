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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface SecurityProviderRegistrar : SecurityProviderChoice, OptionalFeature, PropertyResolver {
	/*
	 * Base name for configuration properties related to security providers
	 */
	public const string CONFIG_PROP_BASE = "org.apache.sshd.security.provider";

	/*
	 * Property used to configure whether the provider is enabled regardless of whether it is supported.
	 *
	 * @see #isEnabled()
	 */
	public const string ENABLED_PROPERTY = "enabled";

	/*
	 * Property used to configure whether to use the provider's name rather than its {@link Provider} instance
	 *
	 * @see #isNamedProviderUsed()
	 */
	public const string NAMED_PROVIDER_PROPERTY = "useNamed";

	public const string ALL_OPTIONS_VALUE = "all";

	public const string ALL_OPTIONS_WILDCARD = "*";

	public const string NO_OPTIONS_VALUE = "none";

	/*
	 * All the entities that are used in calls to {@link #isSecurityEntitySupported(Class, String)}
	 */
	public static readonly List<System.Type> SECURITY_ENTITIES = Collections.UnmodifiableList<System.Type>(Arrays.AsList<System.Type>(typeof(Cipher), typeof(KeyFactory), typeof(MessageDigest), typeof(KeyPairGenerator), typeof(KeyAgreement), typeof(Mac), typeof(Signature), typeof(CertificateFactory)));

	string GetBasePropertyName() {
		return SecurityProviderRegistrar.CONFIG_PROP_BASE + "." + GetName();
	}

	string GetConfigurationPropertyName(string name) {
		return GetBasePropertyName() + "." + name;
	}

	/*
	 * @return {@code true} if the provider is enabled regardless of whether it is supported - default={@code true}.
	 *         <B>Note:</B> checks if the provider has been <U>programmatically</U> disabled via
	 *         {@link SecurityUtils#setAPrioriDisabledProvider(String, boolean)}
	 * @see    #ENABLED_PROPERTY
	 */
	bool IsEnabled() {
		if (SecurityUtils.IsAPrioriDisabledProvider(GetName())) {
			return false;
		}
		string configPropName = GetConfigurationPropertyName(SecurityProviderRegistrar.ENABLED_PROPERTY);
		return this.GetBooleanProperty(configPropName, true);
	}

	PropertyResolver GetParentPropertyResolver() {
		return SyspropsMapWrapper.RAW_PROPS_RESOLVER;
	}

	Map<string, object> GetProperties() {
		return global::SshdSharp.Common.Util.IgnoringEmptyMap.GetInstance<string, object>();
	}

	/*
	 * @param  transformation The requested {@link Cipher} transformation
	 * @return                {@code true} if this security provider supports the transformation
	 * @see                   #isSecurityEntitySupported(Class, String)
	 */
	bool IsCipherSupported(string transformation) {
		return IsSecurityEntitySupported(typeof(Cipher), transformation);
	}

	/*
	 * @param  algorithm The {@link KeyFactory} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsKeyFactorySupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyFactory), algorithm);
	}

	/*
	 * @param  algorithm The {@link MessageDigest} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsMessageDigestSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(MessageDigest), algorithm);
	}

	/*
	 * @param  algorithm The {@link KeyPairGenerator} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsKeyPairGeneratorSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyPairGenerator), algorithm);
	}

	/*
	 * @param  algorithm The {@link KeyAgreement} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsKeyAgreementSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(KeyAgreement), algorithm);
	}

	/*
	 * @param  algorithm The {@link Mac} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsMacSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(Mac), algorithm);
	}

	/*
	 * @param  algorithm The {@link Signature} algorithm
	 * @return           {@code true} if this security provider supports the algorithm
	 * @see              #isSecurityEntitySupported(Class, String)
	 */
	bool IsSignatureSupported(string algorithm) {
		return IsSecurityEntitySupported(typeof(Signature), algorithm);
	}

	/*
	 * @param  type The {@link CertificateFactory} type
	 * @return      {@code true} if this security provider supports the algorithm
	 * @see         #isSecurityEntitySupported(Class, String)
	 */
	bool IsCertificateFactorySupported(string type) {
		return IsSecurityEntitySupported(typeof(CertificateFactory), type);
	}

	/*
	 * @return the EdDSA support implementation associated with the security provider (if applicable)
	 */
	Optional<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>> GetEdDSASupport() {
		return Optional.Empty<global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<PublicKey, PrivateKey>>();
	}

	/*
	 * @param  entityType The requested entity type - its simple name serves to build the configuration property name.
	 * @return            Configuration value to use if no specific configuration provided - default=empty
	 * @see               #isSecurityEntitySupported(Class, String)
	 */
	string GetDefaultSecurityEntitySupportValue(System.Type entityType) {
		return "";
	}

	bool IsSecurityEntitySupported(System.Type entityType, string name) {
		string defaultValue = GetDefaultSecurityEntitySupportValue(entityType);
		return SecurityProviderRegistrar.IsSecurityEntitySupported(this, entityType, name, defaultValue);
	}

	/*
	 * @return {@code true} if to use the provider's name rather than its {@link Provider} instance -
	 *         default={@code true}
	 * @see    #NAMED_PROVIDER_PROPERTY
	 * @see    #getSecurityProvider()
	 * @see    #registerSecurityProvider(SecurityProviderRegistrar)
	 */
	bool IsNamedProviderUsed() {
		return PropertyResolverUtils.GetBooleanProperty(this, GetConfigurationPropertyName(SecurityProviderRegistrar.NAMED_PROVIDER_PROPERTY), true);
	}

	/*
	 * @param  v Value to be examined
	 * @return   {@code true} if the value equals (case insensitive) to either {@link #ALL_OPTIONS_VALUE} or
	 *           {@link #ALL_OPTIONS_WILDCARD}
	 */
	public static bool IsAllOptionsValue(string v) {
		return SecurityProviderRegistrar.ALL_OPTIONS_VALUE.EqualsIgnoreCase(v) || SecurityProviderRegistrar.ALL_OPTIONS_WILDCARD.EqualsIgnoreCase(v);
	}

	/*
	 * Checks whether the requested entity type algorithm/name is listed as supported by the registrar's configuration
	 *
	 * @param  registrar    The {@link SecurityProviderRegistrar}
	 * @param  entityType   The requested entity type - its simple name serves to build the configuration property name.
	 * @param  name         The requested algorithm/name - <B>Note:</B> if the requested entity is a {@link Cipher} then
	 *                      the argument is assumed to be a possible &quot;/&quot; separated transformation and parsed
	 *                      as such in order to retrieve the pure cipher name
	 * @param  defaultValue Configuration value to use if no specific configuration provided
	 * @return              {@code true} registrar is supported and the value is listed (case <U>insensitive</U>) or *
	 *                      the property is one of the &quot;all&quot; markers
	 * @see                 SecurityProviderRegistrar#isSupported()
	 * @see                 #isAllOptionsValue(String)
	 */
	public static bool IsSecurityEntitySupported(SecurityProviderRegistrar registrar, System.Type entityType, string name, string defaultValue) {
		return Objects.RequireNonNull<SecurityProviderRegistrar>(registrar, "No registrar instance").IsSupported() && SecurityProviderRegistrar.IsSecurityEntitySupported(registrar, registrar.GetConfigurationPropertyName(entityType.GetSimpleName()), entityType, name, defaultValue);
	}

	public static bool IsSecurityEntitySupported(PropertyResolver resolver, string propName, System.Type entityType, string name, string defaultValue) {
		if (GenericUtils.IsEmpty(Strings.Chars(name))) {
			return false;
		}
		string propValue = resolver.GetString(propName);
		if (GenericUtils.IsEmpty(Strings.Chars(propValue))) {
			propValue = defaultValue;
		}
		if (SecurityProviderRegistrar.NO_OPTIONS_VALUE.EqualsIgnoreCase(propValue)) {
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

	/*
	 * Determines the &quot;pure&quot; security entity name - e.g., for {@link Cipher}s it strips the trailing
	 * transformation specification in order to extract the base cipher name - e.g., &quot;AES/CBC/NoPadding&quot; =&gt;
	 * &quot;AES&quot;
	 *
	 * @param  entityType The security entity type - ignored if {@code null}
	 * @param  name       The effective name - ignored if {@code null}/empty
	 * @return            The resolved name
	 */
	public static string GetEffectiveSecurityEntityName(System.Type entityType, string name) {
		if ((entityType == null) || GenericUtils.IsEmpty(Strings.Chars(name)) || (!(typeof(Cipher)).IsAssignableFrom(entityType))) {
			return name;
		}
		int pos = name.IndexOfOrdinal('/');
		return (pos > 0) ? name.SubstringTo(0, pos) : name;
	}

	/*
	 * Attempts to register the security provider represented by the registrar if not already registered. <B>Note:</B>
	 * if {@link SecurityProviderRegistrar#isNamedProviderUsed()} is {@code true} then the generated provider will be
	 * added to the system's list of known providers.
	 *
	 * @param  registrar The {@link SecurityProviderRegistrar}
	 * @return           {@code true} if no provider was previously registered
	 * @see              Security#getProvider(String)
	 * @see              SecurityProviderRegistrar#getSecurityProvider()
	 * @see              Security#addProvider(Provider)
	 */
	public static bool RegisterSecurityProvider(SecurityProviderRegistrar registrar) {
		string name = ValidateUtils.CheckNotNullAndNotEmpty((registrar == null) ? null : registrar.GetProviderName(), "No name for registrar=%s", registrar);
		Provider p = Security.GetProvider(name);
		if (p != null) {
			return false;
		}
		p = ValidateUtils.CheckNotNull<Provider>(registrar.GetSecurityProvider(), "No provider created for registrar %s of %s", registrar.GetName(), name);
		if (registrar.IsNamedProviderUsed()) {
			Security.AddProvider(p);
		}
		return true;
	}

	public static SecurityProviderRegistrar FindSecurityProviderRegistrarBySecurityEntity<T0_>(Predicate<SecurityProviderRegistrar> entitySelector, Collection<T0_> registrars) where T0_ : class, SecurityProviderRegistrar {
		return GenericUtils.FindFirstMatchingMember<SecurityProviderRegistrar>(new PredicateLambda<SecurityProviderRegistrar>((r) => ((SecurityProviderRegistrar)r).IsEnabled() && r.IsSupported() && entitySelector.Test(r)), Collections.ListOf<SecurityProviderRegistrar>(registrars));
	}

	PropertyResolver PropertyResolver.GetParentPropertyResolver() {
		return GetParentPropertyResolver();
	}

	Map<string, object> PropertyResolver.GetProperties() {
		return GetProperties();
	}

	bool SecurityProviderChoice.IsNamedProviderUsed() {
		return IsNamedProviderUsed();
	}
}
