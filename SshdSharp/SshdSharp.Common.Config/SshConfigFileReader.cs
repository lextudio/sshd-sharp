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
namespace SshdSharp.Common.Config;

using Sharpen;
using AbstractFactoryManager = SshdSharp.Common.Helpers.AbstractFactoryManager;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using BuiltinCompressions = SshdSharp.Common.Compression.BuiltinCompressions;
using BuiltinDHFactories = SshdSharp.Common.Kex.BuiltinDHFactories;
using BuiltinMacs = SshdSharp.Common.Mac.BuiltinMacs;
using BuiltinSignatures = SshdSharp.Common.Signature.BuiltinSignatures;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using CipherFactory = SshdSharp.Common.Cipher.CipherFactory;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionFactory = SshdSharp.Common.Compression.CompressionFactory;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using Mac = SshdSharp.Common.Mac.Mac;
using MacFactory = SshdSharp.Common.Mac.MacFactory;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactory = SshdSharp.Common.Signature.SignatureFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Reads and interprets some useful configurations from an OpenSSH configuration file.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&sektion=5">ssh_config(5)</a>
 */
public sealed class SshConfigFileReader {
	private SshConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/*
	 * @param  props The {@link PropertyResolver} - ignored if {@code null}/empty
	 * @return       A {@code ParseResult} of all the {@link NamedFactory}-ies whose name appears in the string and
	 *               represent a built-in cipher. Any unknown name is <U>ignored</U>. The order of the returned result
	 *               is the same as the original order - bar the unknown ciphers. <B>Note:</B> it is up to caller to
	 *               ensure that the lists do not contain duplicates
	 * @see          ConfigFileReaderSupport#CIPHERS_CONFIG_PROP CIPHERS_CONFIG_PROP
	 * @see          BuiltinCiphers#parseCiphersList(String)
	 */
	public static BuiltinCiphers.ParseResult GetCiphers(PropertyResolver props) {
		return BuiltinCiphers.ParseCiphersList((props == null) ? null : props.GetString(ConfigFileReaderSupport.CIPHERS_CONFIG_PROP));
	}

	/*
	 * @param  props The {@link PropertyResolver} - ignored if {@code null}/empty
	 * @return       A {@code ParseResult} of all the {@link NamedFactory}-ies whose name appears in the string and
	 *               represent a built-in MAC. Any unknown name is <U>ignored</U>. The order of the returned result is
	 *               the same as the original order - bar the unknown MACs. <B>Note:</B> it is up to caller to ensure
	 *               that the list does not contain duplicates
	 * @see          ConfigFileReaderSupport#MACS_CONFIG_PROP MACS_CONFIG_PROP
	 * @see          BuiltinMacs#parseMacsList(String)
	 */
	public static BuiltinMacs.ParseResult GetMacs(PropertyResolver props) {
		return BuiltinMacs.ParseMacsList((props == null) ? null : props.GetString(ConfigFileReaderSupport.MACS_CONFIG_PROP));
	}

	/*
	 * @param  props The {@link PropertyResolver} - ignored if {@code null}/empty
	 * @return       A {@code ParseResult} of all the {@link NamedFactory} whose name appears in the string and
	 *               represent a built-in signature. Any unknown name is <U>ignored</U>. The order of the returned
	 *               result is the same as the original order - bar the unknown signatures. <B>Note:</B> it is up to
	 *               caller to ensure that the list does not contain duplicates
	 * @see          ConfigFileReaderSupport#HOST_KEY_ALGORITHMS_CONFIG_PROP HOST_KEY_ALGORITHMS_CONFIG_PROP
	 * @see          BuiltinSignatures#parseSignatureList(String)
	 */
	public static BuiltinSignatures.ParseResult GetSignatures(PropertyResolver props) {
		return BuiltinSignatures.ParseSignatureList((props == null) ? null : props.GetString(ConfigFileReaderSupport.HOST_KEY_ALGORITHMS_CONFIG_PROP));
	}

	/*
	 * @param  props The {@link PropertyResolver} - ignored if {@code null}/empty
	 * @return       A {@code ParseResult} of all the {@link DHFactory}-ies whose name appears in the string and
	 *               represent a built-in value. Any unknown name is <U>ignored</U>. The order of the returned result is
	 *               the same as the original order - bar the unknown ones. <B>Note:</B> it is up to caller to ensure
	 *               that the list does not contain duplicates
	 * @see          ConfigFileReaderSupport#KEX_ALGORITHMS_CONFIG_PROP KEX_ALGORITHMS_CONFIG_PROP
	 * @see          BuiltinDHFactories#parseDHFactoriesList(String)
	 */
	public static BuiltinDHFactories.ParseResult GetKexFactories(PropertyResolver props) {
		return BuiltinDHFactories.ParseDHFactoriesList((props == null) ? null : props.GetString(ConfigFileReaderSupport.KEX_ALGORITHMS_CONFIG_PROP));
	}

	/*
	 * @param  props The {@link PropertyResolver} - ignored if {@code null}/empty
	 * @return       The matching {@link NamedFactory} for the configured value. {@code null} if no configuration or
	 *               unknown name specified
	 * @see          ConfigFileReaderSupport#COMPRESSION_PROP COMPRESSION_PROP
	 */
	public static CompressionFactory GetCompression(PropertyResolver props) {
		return CompressionConfigValue.FromName((props == null) ? null : props.GetString(ConfigFileReaderSupport.COMPRESSION_PROP));
	}

	/*
	 * <P>
	 * Configures an {@link AbstractFactoryManager} with the values read from some configuration. Currently it
	 * configures:
	 * </P>
	 * <UL>
	 * <LI>The {@link Cipher}s - via the {@link ConfigFileReaderSupport#CIPHERS_CONFIG_PROP}</LI>
	 * <LI>The {@link Mac}s - via the {@link ConfigFileReaderSupport#MACS_CONFIG_PROP}</LI>
	 * <LI>The {@link Signature}s - via the {@link ConfigFileReaderSupport#HOST_KEY_ALGORITHMS_CONFIG_PROP}</LI>
	 * <LI>The {@link Compression} - via the {@link ConfigFileReaderSupport#COMPRESSION_PROP}</LI>
	 * </UL>
	 *
	 * @param  <M>               The generic factory manager
	 * @param  manager           The {@link AbstractFactoryManager} to configure
	 * @param  props             The {@link PropertyResolver} to use for configuration - <B>Note:</B> if any known
	 *                           configuration value has a default and does not appear in the properties, the default is
	 *                           used
	 * @param  lenient           If {@code true} then any unknown configuration values are ignored. Otherwise an
	 *                           {@link IllegalArgumentException} is thrown
	 * @param  ignoreUnsupported filter out unsupported configuration values (e.g., ciphers, key exchanges, etc..).
	 *                           <B>Note:</B> if after filtering out all the unknown or unsupported values there is an
	 *                           empty configuration exception is thrown
	 * @return                   The configured manager
	 */
	public static M Configure<M>(M manager, PropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		ConfigureCiphers<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureSignatures<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureMacs<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureCompression<M>(manager, props, lenient, ignoreUnsupported);
		return manager;
	}

	public static M ConfigureCiphers<M>(M manager, PropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<PropertyResolver>(props, "No properties to configure");
		return ConfigureCiphers<M>(manager, props.GetString(ConfigFileReaderSupport.CIPHERS_CONFIG_PROP), lenient, ignoreUnsupported);
	}

	public static M ConfigureCiphers<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinCiphers.ParseResult result = BuiltinCiphers.ParseCiphersList(value);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported cipher(s) (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.NamedFactory<Cipher>> factories = global::SshdSharp.Common.BuiltinFactory.SetUpFactories<Cipher, CipherFactory>(ignoreUnsupported, result.GetParsedFactories());
		manager.SetCipherFactories(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(factories, "No known/unsupported ciphers(s): %s", value));
		return manager;
	}

	public static M ConfigureSignatures<M>(M manager, PropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<PropertyResolver>(props, "No properties to configure");
		return ConfigureSignatures<M>(manager, props.GetString(ConfigFileReaderSupport.HOST_KEY_ALGORITHMS_CONFIG_PROP), lenient, ignoreUnsupported);
	}

	public static M ConfigureSignatures<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinSignatures.ParseResult result = BuiltinSignatures.ParseSignatureList(value);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported signatures (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.NamedFactory<Signature>> factories = global::SshdSharp.Common.BuiltinFactory.SetUpFactories<Signature, SignatureFactory>(ignoreUnsupported, result.GetParsedFactories());
		manager.SetSignatureFactories(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(factories, "No known/supported signatures: %s", value));
		return manager;
	}

	public static M ConfigureMacs<M>(M manager, PropertyResolver resolver, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<PropertyResolver>(resolver, "No properties to configure");
		return ConfigureMacs<M>(manager, resolver.GetString(ConfigFileReaderSupport.MACS_CONFIG_PROP), lenient, ignoreUnsupported);
	}

	public static M ConfigureMacs<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinMacs.ParseResult result = BuiltinMacs.ParseMacsList(value);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported MAC(s) (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.NamedFactory<Mac>> factories = global::SshdSharp.Common.BuiltinFactory.SetUpFactories<Mac, MacFactory>(ignoreUnsupported, result.GetParsedFactories());
		manager.SetMacFactories(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(factories, "No known/supported MAC(s): %s", value));
		return manager;
	}

	/*
	 * @param  <M>               The generic factory manager
	 * @param  manager           The {@link AbstractFactoryManager} to set up (may not be {@code null})
	 * @param  props             The (non-{@code null}) {@link PropertyResolver} containing the configuration
	 * @param  lenient           If {@code true} then any unknown/unsupported configuration values are ignored.
	 *                           Otherwise an {@link IllegalArgumentException} is thrown
	 * @param  xformer           A {@link Function} to convert the configured {@link DHFactory}-ies to
	 *                           {@link NamedFactory}-ies of {@link KeyExchange}
	 * @param  ignoreUnsupported Filter out any un-supported configurations - <B>Note:</B> if after ignoring the unknown
	 *                           and un-supported values the result is an empty list of factories and exception is
	 *                           thrown
	 * @return                   The configured manager
	 * @see                      ConfigFileReaderSupport#KEX_ALGORITHMS_CONFIG_PROP KEX_ALGORITHMS_CONFIG_PROP
	 */
	public static M ConfigureKeyExchanges<M>(M manager, PropertyResolver props, bool lenient, Function<DHFactory, KeyExchangeFactory> xformer, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<PropertyResolver>(props, "No properties to configure");
		return ConfigureKeyExchanges<M>(manager, props.GetString(ConfigFileReaderSupport.KEX_ALGORITHMS_CONFIG_PROP), lenient, xformer, ignoreUnsupported);
	}

	public static M ConfigureKeyExchanges<M>(M manager, string value, bool lenient, Function<DHFactory, KeyExchangeFactory> xformer, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		Objects.RequireNonNull<Function<DHFactory, KeyExchangeFactory>>(xformer, "No DHFactory transformer");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinDHFactories.ParseResult result = BuiltinDHFactories.ParseDHFactoriesList(value);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported KEX(s) (%s) in %s", unsupported, value);
		List<KeyExchangeFactory> factories = global::SshdSharp.Common.NamedFactory.SetUpTransformedFactories<DHFactory, KeyExchangeFactory>(ignoreUnsupported, result.GetParsedFactories(), xformer);
		manager.SetKeyExchangeFactories(ValidateUtils.CheckNotNullAndNotEmpty<KeyExchangeFactory, List<KeyExchangeFactory>>(factories, "No known/supported KEXS(s): %s", value));
		return manager;
	}

	/*
	 * Configure the factory manager using one of the known {@link CompressionConfigValue}s.
	 *
	 * @param  <M>               The generic factory manager
	 * @param  manager           The {@link AbstractFactoryManager} to configure
	 * @param  props             The configuration {@link Properties}
	 * @param  lenient           If {@code true} and an unknown value is provided then it is ignored
	 * @param  ignoreUnsupported If {@code false} then check if the compression is currently supported before setting it
	 * @return                   The configured manager - <B>Note:</B> if the result of filtering due to lenient mode or
	 *                           ignored unsupported value is empty then no factories are set
	 */
	public static M ConfigureCompression<M>(M manager, PropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		Objects.RequireNonNull<PropertyResolver>(props, "No properties to configure");
		string value = props.GetString(ConfigFileReaderSupport.COMPRESSION_PROP);
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		CompressionFactory factory = CompressionConfigValue.FromName(value);
		ValidateUtils.CheckTrue(lenient || (factory != null), "Unsupported compression value: %s", value);
		if ((factory != null) && factory.IsSupported()) {
			manager.SetCompressionFactories(Collections.SingletonList<global::SshdSharp.Common.NamedFactory<Compression>>(factory));
		}
		return manager;
	}

	// accepts BOTH CompressionConfigValue(s) and/or BuiltinCompressions - including extensions
	public static M ConfigureCompression<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		CompressionFactory factory = CompressionConfigValue.FromName(value);
		if (factory != null) {
			// SSH can work without compression
			if (ignoreUnsupported || factory.IsSupported()) {
				manager.SetCompressionFactories(Collections.SingletonList<global::SshdSharp.Common.NamedFactory<Compression>>(factory));
			}
		}
		else {
			BuiltinCompressions.ParseResult result = BuiltinCompressions.ParseCompressionsList(value);
			Collection<string> unsupported = result.GetUnsupportedFactories();
			ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported compressions(s) (%s) in %s", unsupported, value);
			List<global::SshdSharp.Common.NamedFactory<Compression>> factories = global::SshdSharp.Common.BuiltinFactory.SetUpFactories<Compression, CompressionFactory>(ignoreUnsupported, result.GetParsedFactories());
			// SSH can work without compression
			if (GenericUtils.Size(factories) > 0) {
				manager.SetCompressionFactories(factories);
			}
		}
		return manager;
	}
}
