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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICipherFactory = SshdSharp.Common.Cipher.ICipherFactory;
using ICompression = SshdSharp.Common.Compression.ICompression;
using ICompressionFactory = SshdSharp.Common.Compression.ICompressionFactory;
using IDHFactory = SshdSharp.Common.Kex.IDHFactory;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IMac = SshdSharp.Common.Mac.IMac;
using IMacFactory = SshdSharp.Common.Mac.IMacFactory;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactory = SshdSharp.Common.Signature.ISignatureFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Reads and interprets some useful configurations from an OpenSSH configuration file.</summary>
/// <seealso href="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&amp;sektion=5"/>
public sealed class SshConfigFileReader {
	private SshConfigFileReader() {
		throw new System.NotSupportedException("No instance allowed");
	}

	/// <param name="props">The <see cref="IPropertyResolver"/> - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>ParseResult</c> of all the <see cref="global::SshdSharp.Common.INamedFactory{T}"/>-ies whose name appears in the string and
	///               represent a built-in cipher. Any unknown name is ignored. The order of the returned result
	///               is the same as the original order - bar the unknown ciphers. Note: it is up to caller to
	///               ensure that the lists do not contain duplicates
	/// </returns>
	/// <seealso cref="ConfigFileReaderSupport.CiphersConfigProp"/>
	/// <seealso cref="BuiltinCiphers.ParseCiphersList"/>
	public static BuiltinCiphers.ParseResult GetCiphers(IPropertyResolver props) {
		return BuiltinCiphers.ParseCiphersList((props == null) ? null : props.GetString(ConfigFileReaderSupport.CiphersConfigProp));
	}

	/// <param name="props">The <see cref="IPropertyResolver"/> - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>ParseResult</c> of all the <see cref="global::SshdSharp.Common.INamedFactory{T}"/>-ies whose name appears in the string and
	///               represent a built-in MAC. Any unknown name is ignored. The order of the returned result is
	///               the same as the original order - bar the unknown MACs. Note: it is up to caller to ensure
	///               that the list does not contain duplicates
	/// </returns>
	/// <seealso cref="ConfigFileReaderSupport.MacsConfigProp"/>
	/// <seealso cref="BuiltinMacs.ParseMacsList"/>
	public static BuiltinMacs.ParseResult GetMacs(IPropertyResolver props) {
		return BuiltinMacs.ParseMacsList((props == null) ? null : props.GetString(ConfigFileReaderSupport.MacsConfigProp));
	}

	/// <param name="props">The <see cref="IPropertyResolver"/> - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>ParseResult</c> of all the <see cref="global::SshdSharp.Common.INamedFactory{T}"/> whose name appears in the string and
	///               represent a built-in signature. Any unknown name is ignored. The order of the returned
	///               result is the same as the original order - bar the unknown signatures. Note: it is up to
	///               caller to ensure that the list does not contain duplicates
	/// </returns>
	/// <seealso cref="ConfigFileReaderSupport.HostKeyAlgorithmsConfigProp"/>
	/// <seealso cref="BuiltinSignatures.ParseSignatureList"/>
	public static BuiltinSignatures.ParseResult GetSignatures(IPropertyResolver props) {
		return BuiltinSignatures.ParseSignatureList((props == null) ? null : props.GetString(ConfigFileReaderSupport.HostKeyAlgorithmsConfigProp));
	}

	/// <param name="props">The <see cref="IPropertyResolver"/> - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// A <c>ParseResult</c> of all the <see cref="IDHFactory"/>-ies whose name appears in the string and
	///               represent a built-in value. Any unknown name is ignored. The order of the returned result is
	///               the same as the original order - bar the unknown ones. Note: it is up to caller to ensure
	///               that the list does not contain duplicates
	/// </returns>
	/// <seealso cref="ConfigFileReaderSupport.KexAlgorithmsConfigProp"/>
	/// <seealso cref="BuiltinDHFactories.ParseDHFactoriesList"/>
	public static BuiltinDHFactories.ParseResult GetKexFactories(IPropertyResolver props) {
		return BuiltinDHFactories.ParseDHFactoriesList((props == null) ? null : props.GetString(ConfigFileReaderSupport.KexAlgorithmsConfigProp));
	}

	/// <param name="props">The <see cref="IPropertyResolver"/> - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The matching <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the configured value. <c>null</c> if no configuration or
	///               unknown name specified
	/// </returns>
	/// <seealso cref="ConfigFileReaderSupport.CompressionProp"/>
	public static ICompressionFactory GetCompression(IPropertyResolver props) {
		return CompressionConfigValue.FromName((props == null) ? null : props.GetString(ConfigFileReaderSupport.CompressionProp));
	}

	/// <summary>
	/// Configures an <see cref="AbstractFactoryManager"/> with the values read from some configuration. Currently it
	/// configures:
	/// </summary>
	/// <typeparam name="M">The generic factory manager</typeparam>
	/// <param name="manager">The <see cref="AbstractFactoryManager"/> to configure</param>
	/// <param name="props">
	/// The <see cref="IPropertyResolver"/> to use for configuration - Note: if any known
	///                           configuration value has a default and does not appear in the properties, the default is
	///                           used
	/// </param>
	/// <param name="lenient">
	/// If <c>true</c> then any unknown configuration values are ignored. Otherwise an
	///                           <see cref="System.ArgumentException"/> is thrown
	/// </param>
	/// <param name="ignoreUnsupported">
	/// filter out unsupported configuration values (e.g., ciphers, key exchanges, etc..).
	///                           Note: if after filtering out all the unknown or unsupported values there is an
	///                           empty configuration exception is thrown
	/// </param>
	/// <returns>The configured manager</returns>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>The <see cref="ICipher"/>s - via the <see cref="ConfigFileReaderSupport.CiphersConfigProp"/></description></item>
	/// <item><description>The <see cref="IMac"/>s - via the <see cref="ConfigFileReaderSupport.MacsConfigProp"/></description></item>
	/// <item><description>The <see cref="ISignature"/>s - via the <see cref="ConfigFileReaderSupport.HostKeyAlgorithmsConfigProp"/></description></item>
	/// <item><description>The <see cref="ICompression"/> - via the <see cref="ConfigFileReaderSupport.CompressionProp"/></description></item>
	/// </list>
	/// </remarks>
	public static M Configure<M>(M manager, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		ConfigureCiphers<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureSignatures<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureMacs<M>(manager, props, lenient, ignoreUnsupported);
		ConfigureCompression<M>(manager, props, lenient, ignoreUnsupported);
		return manager;
	}

	public static M ConfigureCiphers<M>(M manager, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<IPropertyResolver>(props, "No properties to configure");
		return ConfigureCiphers<M>(manager, props.GetString(ConfigFileReaderSupport.CiphersConfigProp), lenient, ignoreUnsupported);
	}

	public static M ConfigureCiphers<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinCiphers.ParseResult result = BuiltinCiphers.ParseCiphersList(value);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported cipher(s) (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.INamedFactory<ICipher>> factories = global::SshdSharp.Common.IBuiltinFactory.SetUpFactories<ICipher, ICipherFactory>(ignoreUnsupported, result.ParsedFactories);
		manager.CipherFactories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ICipher>, List<global::SshdSharp.Common.INamedFactory<ICipher>>>(factories, "No known/unsupported ciphers(s): %s", value);
		return manager;
	}

	public static M ConfigureSignatures<M>(M manager, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<IPropertyResolver>(props, "No properties to configure");
		return ConfigureSignatures<M>(manager, props.GetString(ConfigFileReaderSupport.HostKeyAlgorithmsConfigProp), lenient, ignoreUnsupported);
	}

	public static M ConfigureSignatures<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinSignatures.ParseResult result = BuiltinSignatures.ParseSignatureList(value);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported signatures (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.INamedFactory<ISignature>> factories = global::SshdSharp.Common.IBuiltinFactory.SetUpFactories<ISignature, ISignatureFactory>(ignoreUnsupported, result.ParsedFactories);
		manager.SetSignatureFactories(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ISignature>, List<global::SshdSharp.Common.INamedFactory<ISignature>>>(factories, "No known/supported signatures: %s", value));
		return manager;
	}

	public static M ConfigureMacs<M>(M manager, IPropertyResolver resolver, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<IPropertyResolver>(resolver, "No properties to configure");
		return ConfigureMacs<M>(manager, resolver.GetString(ConfigFileReaderSupport.MacsConfigProp), lenient, ignoreUnsupported);
	}

	public static M ConfigureMacs<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinMacs.ParseResult result = BuiltinMacs.ParseMacsList(value);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported MAC(s) (%s) in %s", unsupported, value);
		List<global::SshdSharp.Common.INamedFactory<IMac>> factories = global::SshdSharp.Common.IBuiltinFactory.SetUpFactories<IMac, IMacFactory>(ignoreUnsupported, result.ParsedFactories);
		manager.MacFactories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<IMac>, List<global::SshdSharp.Common.INamedFactory<IMac>>>(factories, "No known/supported MAC(s): %s", value);
		return manager;
	}

	/// <typeparam name="M">The generic factory manager</typeparam>
	/// <param name="manager">The <see cref="AbstractFactoryManager"/> to set up (may not be <c>null</c>)</param>
	/// <param name="props">The (non-<c>null</c>) <see cref="IPropertyResolver"/> containing the configuration</param>
	/// <param name="lenient">
	/// If <c>true</c> then any unknown/unsupported configuration values are ignored.
	///                           Otherwise an <see cref="System.ArgumentException"/> is thrown
	/// </param>
	/// <param name="xformer">
	/// A <c>Function</c> to convert the configured <see cref="IDHFactory"/>-ies to
	///                           <see cref="global::SshdSharp.Common.INamedFactory{T}"/>-ies of <see cref="IKeyExchange"/>
	/// </param>
	/// <param name="ignoreUnsupported">
	/// Filter out any un-supported configurations - Note: if after ignoring the unknown
	///                           and un-supported values the result is an empty list of factories and exception is
	///                           thrown
	/// </param>
	/// <returns>The configured manager</returns>
	/// <seealso cref="ConfigFileReaderSupport.KexAlgorithmsConfigProp"/>
	public static M ConfigureKeyExchanges<M>(M manager, IPropertyResolver props, bool lenient, Function<IDHFactory, IKeyExchangeFactory> xformer, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<IPropertyResolver>(props, "No properties to configure");
		return ConfigureKeyExchanges<M>(manager, props.GetString(ConfigFileReaderSupport.KexAlgorithmsConfigProp), lenient, xformer, ignoreUnsupported);
	}

	public static M ConfigureKeyExchanges<M>(M manager, string value, bool lenient, Function<IDHFactory, IKeyExchangeFactory> xformer, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		Objects.RequireNonNull<Function<IDHFactory, IKeyExchangeFactory>>(xformer, "No DHFactory transformer");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		BuiltinDHFactories.ParseResult result = BuiltinDHFactories.ParseDHFactoriesList(value);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported KEX(s) (%s) in %s", unsupported, value);
		List<IKeyExchangeFactory> factories = global::SshdSharp.Common.INamedFactory.SetUpTransformedFactories<IDHFactory, IKeyExchangeFactory>(ignoreUnsupported, result.ParsedFactories, xformer);
		manager.KeyExchangeFactories = ValidateUtils.CheckNotNullAndNotEmpty<IKeyExchangeFactory, List<IKeyExchangeFactory>>(factories, "No known/supported KEXS(s): %s", value);
		return manager;
	}

	/// <summary>Configure the factory manager using one of the known <see cref="CompressionConfigValue"/>s.</summary>
	/// <typeparam name="M">The generic factory manager</typeparam>
	/// <param name="manager">The <see cref="AbstractFactoryManager"/> to configure</param>
	/// <param name="props">The configuration <c>Properties</c></param>
	/// <param name="lenient">If <c>true</c> and an unknown value is provided then it is ignored</param>
	/// <param name="ignoreUnsupported">If <c>false</c> then check if the compression is currently supported before setting it</param>
	/// <returns>
	/// The configured manager - Note: if the result of filtering due to lenient mode or
	///                           ignored unsupported value is empty then no factories are set
	/// </returns>
	public static M ConfigureCompression<M>(M manager, IPropertyResolver props, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		Objects.RequireNonNull<IPropertyResolver>(props, "No properties to configure");
		string value = props.GetString(ConfigFileReaderSupport.CompressionProp);
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		ICompressionFactory factory = CompressionConfigValue.FromName(value);
		ValidateUtils.CheckTrue(lenient || (factory != null), "Unsupported compression value: %s", value);
		if ((factory != null) && factory.IsSupported) {
			manager.CompressionFactories = Collections.SingletonList<global::SshdSharp.Common.INamedFactory<ICompression>>(factory);
		}
		return manager;
	}

	// accepts BOTH CompressionConfigValue(s) and/or BuiltinCompressions - including extensions
	public static M ConfigureCompression<M>(M manager, string value, bool lenient, bool ignoreUnsupported) where M : AbstractFactoryManager {
		Objects.RequireNonNull<M>(manager, "No manager to configure");
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return manager;
		}
		ICompressionFactory factory = CompressionConfigValue.FromName(value);
		if (factory != null) {
			// SSH can work without compression
			if (ignoreUnsupported || factory.IsSupported) {
				manager.CompressionFactories = Collections.SingletonList<global::SshdSharp.Common.INamedFactory<ICompression>>(factory);
			}
		}
		else {
			BuiltinCompressions.ParseResult result = BuiltinCompressions.ParseCompressionsList(value);
			Collection<string> unsupported = result.UnsupportedFactories;
			ValidateUtils.CheckTrue(lenient || GenericUtils.IsEmpty(unsupported), "Unsupported compressions(s) (%s) in %s", unsupported, value);
			List<global::SshdSharp.Common.INamedFactory<ICompression>> factories = global::SshdSharp.Common.IBuiltinFactory.SetUpFactories<ICompression, ICompressionFactory>(ignoreUnsupported, result.ParsedFactories);
			// SSH can work without compression
			if (GenericUtils.Size(factories) > 0) {
				manager.CompressionFactories = factories;
			}
		}
		return manager;
	}
}
