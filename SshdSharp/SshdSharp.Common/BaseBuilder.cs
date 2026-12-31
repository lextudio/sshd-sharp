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
namespace SshdSharp.Common;

using Sharpen;
using AbstractFactoryManager = SshdSharp.Common.Helpers.AbstractFactoryManager;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using BuiltinDHFactories = SshdSharp.Common.Kex.BuiltinDHFactories;
using BuiltinMacs = SshdSharp.Common.Mac.BuiltinMacs;
using BuiltinSignatures = SshdSharp.Common.Signature.BuiltinSignatures;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IChannelStreamWriterResolver = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolver;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICompression = SshdSharp.Common.Compression.ICompression;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFileSystemFactory = SshdSharp.Common.File.IFileSystemFactory;
using IForwarderFactory = SshdSharp.Common.Forward.IForwarderFactory;
using IForwardingFilter = SshdSharp.Server.Forward.IForwardingFilter;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IMac = SshdSharp.Common.Mac.IMac;
using IRandom = SshdSharp.Common.Random.IRandom;
using ISignature = SshdSharp.Common.Signature.ISignature;
using IUnknownChannelReferenceHandler = SshdSharp.Common.Session.IUnknownChannelReferenceHandler;
using NativeFileSystemFactory = SshdSharp.Common.File.Nativefs.NativeFileSystemFactory;
using RejectAllForwardingFilter = SshdSharp.Server.Forward.RejectAllForwardingFilter;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SingletonRandomFactory = SshdSharp.Common.Random.SingletonRandomFactory;

/// <summary>Base class for dedicated client/server instance builders</summary>
/// <typeparam name="T">Type of <see cref="AbstractFactoryManager"/> being built</typeparam>
/// <typeparam name="S">Type of builder</typeparam>
public class BaseBuilder<T, S> : global::SshdSharp.Common.Util.IObjectBuilder<T> where T : AbstractFactoryManager where S : BaseBuilder<T, S> {
	protected internal IFactory<T> factory;

	protected internal List<IKeyExchangeFactory> keyExchangeFactories;

	protected internal List<INamedFactory<ICipher>> cipherFactories;

	protected internal List<INamedFactory<ICompression>> compressionFactories;

	protected internal List<INamedFactory<IMac>> macFactories;

	protected internal List<INamedFactory<ISignature>> signatureFactories;

	protected internal IFactory<IRandom> randomFactory;

	protected internal List<IChannelFactory> channelFactories;

	protected internal IFileSystemFactory fileSystemFactory;

	protected internal IForwarderFactory forwarderFactory;

	protected internal List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> globalRequestHandlers;

	protected internal IForwardingFilter forwardingFilter;

	protected internal IChannelStreamWriterResolver channelStreamPacketWriterResolver;

	protected internal IUnknownChannelReferenceHandler unknownChannelReferenceHandler;

	protected internal IKexExtensionHandler kexExtensionHandler;

	public BaseBuilder() {
	}

	protected internal virtual S FillWithDefaultValues() {
		if (randomFactory == null) {
			randomFactory = new SingletonRandomFactory(SecurityUtils.GetRandomFactory());
		}
		if (cipherFactories == null) {
			cipherFactories = BaseBuilder.SetUpDefaultCiphers(true);
		}
		if (macFactories == null) {
			macFactories = BaseBuilder.SetUpDefaultMacs(true);
		}
		if (fileSystemFactory == null) {
			fileSystemFactory = BaseBuilder.DefaultFileSystemFactory;
		}
		if (forwardingFilter == null) {
			forwardingFilter = BaseBuilder.DefaultForwardingFilter;
		}
		if (forwarderFactory == null) {
			forwarderFactory = BaseBuilder.DefaultForwarderFactory;
		}
		if (unknownChannelReferenceHandler == null) {
			unknownChannelReferenceHandler = BaseBuilder.DefaultUnknownChannelReferenceHandler;
		}
		return Me();
	}

	public virtual S KeyExchangeFactories(List<IKeyExchangeFactory> keyExchangeFactories) {
		this.keyExchangeFactories = keyExchangeFactories;
		return Me();
	}

	public virtual S KexExtensionHandler(IKexExtensionHandler kexExtensionHandler) {
		this.kexExtensionHandler = kexExtensionHandler;
		return Me();
	}

	public virtual S SignatureFactories(List<INamedFactory<ISignature>> signatureFactories) {
		this.signatureFactories = signatureFactories;
		return Me();
	}

	public virtual S RandomFactory(IFactory<IRandom> randomFactory) {
		this.randomFactory = randomFactory;
		return Me();
	}

	public virtual S CipherFactories(List<INamedFactory<ICipher>> cipherFactories) {
		this.cipherFactories = cipherFactories;
		return Me();
	}

	public virtual S CompressionFactories(List<INamedFactory<ICompression>> compressionFactories) {
		this.compressionFactories = compressionFactories;
		return Me();
	}

	public virtual S MacFactories(List<INamedFactory<IMac>> macFactories) {
		this.macFactories = macFactories;
		return Me();
	}

	public virtual S ChannelFactories(List<IChannelFactory> channelFactories) {
		this.channelFactories = channelFactories;
		return Me();
	}

	public virtual S FileSystemFactory(IFileSystemFactory fileSystemFactory) {
		this.fileSystemFactory = fileSystemFactory;
		return Me();
	}

	public virtual S ForwardingFilter(IForwardingFilter filter) {
		this.forwardingFilter = filter;
		return Me();
	}

	public virtual S ForwarderFactory(IForwarderFactory forwarderFactory) {
		this.forwarderFactory = forwarderFactory;
		return Me();
	}

	public virtual S GlobalRequestHandlers(List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> globalRequestHandlers) {
		this.globalRequestHandlers = globalRequestHandlers;
		return Me();
	}

	public virtual S Factory(IFactory<T> factory) {
		this.factory = factory;
		return Me();
	}

	public virtual S ChannelStreamPacketWriterResolver(IChannelStreamWriterResolver resolver) {
		channelStreamPacketWriterResolver = resolver;
		return Me();
	}

	public virtual S UnknownChannelReferenceHandler(IUnknownChannelReferenceHandler handler) {
		unknownChannelReferenceHandler = handler;
		return Me();
	}

	public virtual T Build(bool isFillWithDefaultValues) {
		if (isFillWithDefaultValues) {
			FillWithDefaultValues();
		}
		T ssh = factory.Create();
		ssh.KexExtensionHandler = kexExtensionHandler;
		ssh.KeyExchangeFactories = keyExchangeFactories;
		ssh.SetSignatureFactories(signatureFactories);
		ssh.SetRandomFactory(randomFactory);
		ssh.CipherFactories = cipherFactories;
		ssh.CompressionFactories = compressionFactories;
		ssh.MacFactories = macFactories;
		ssh.SetChannelFactories(channelFactories);
		ssh.SetFileSystemFactory(fileSystemFactory);
		ssh.SetForwardingFilter(forwardingFilter);
		ssh.SetForwarderFactory(forwarderFactory);
		ssh.SetGlobalRequestHandlers(globalRequestHandlers);
		ssh.ChannelStreamWriterResolver = channelStreamPacketWriterResolver;
		ssh.UnknownChannelReferenceHandler = unknownChannelReferenceHandler;
		return ssh;
	}

	public virtual T Build() {
		return Build(true);
	}

	protected internal virtual S Me() {
		return (S)(object)this;
	}
}

public static class BaseBuilder {
	[Sharpen.JavaName("DEFAULT_FILE_SYSTEM_FACTORY")] public static readonly IFileSystemFactory DefaultFileSystemFactory = NativeFileSystemFactory.Instance;

	[Sharpen.JavaName("DEFAULT_FORWARDING_FILTER")] public static readonly IForwardingFilter DefaultForwardingFilter = RejectAllForwardingFilter.Instance;

	[Sharpen.JavaName("DEFAULT_FORWARDER_FACTORY")] public static readonly IForwarderFactory DefaultForwarderFactory = global::SshdSharp.Common.Forward.DefaultForwarderFactory.Instance;

	/// <summary>
	/// The default <see cref="BuiltinCiphers"/> setup in order of preference as specified by
	/// ssh_config(5)
	/// </summary>
	[Sharpen.JavaName("DEFAULT_CIPHERS_PREFERENCE")] public static readonly List<BuiltinCiphers> DefaultCiphersPreference = Collections.UnmodifiableList<BuiltinCiphers>(Arrays.AsList<BuiltinCiphers>(BuiltinCiphers.cc20p1305_openssh, BuiltinCiphers.aes128ctr, BuiltinCiphers.aes192ctr, BuiltinCiphers.aes256ctr, BuiltinCiphers.aes128gcm, BuiltinCiphers.aes256gcm, BuiltinCiphers.aes128cbc, BuiltinCiphers.aes192cbc, BuiltinCiphers.aes256cbc));

	/// <summary>
	/// The default <see cref="BuiltinDHFactories"/> setup in order of preference as specified by
	///  ssh_config(5)
	/// </summary>
	[Sharpen.JavaName("DEFAULT_KEX_PREFERENCE")] public static readonly List<BuiltinDHFactories> DefaultKexPreference = Collections.UnmodifiableList<BuiltinDHFactories>(Arrays.AsList<BuiltinDHFactories>(BuiltinDHFactories.sntrup761x25519, BuiltinDHFactories.sntrup761x25519_openssh, BuiltinDHFactories.mlkem768x25519, BuiltinDHFactories.mlkem1024nistp384, BuiltinDHFactories.mlkem768nistp256, BuiltinDHFactories.curve25519, BuiltinDHFactories.curve25519_libssh, BuiltinDHFactories.curve448, BuiltinDHFactories.ecdhp521, BuiltinDHFactories.ecdhp384, BuiltinDHFactories.ecdhp256, BuiltinDHFactories.dhgex256, BuiltinDHFactories.dhg18_512, BuiltinDHFactories.dhg17_512, BuiltinDHFactories.dhg16_512, BuiltinDHFactories.dhg15_512, BuiltinDHFactories.dhg14_256));

	/// <summary>
	/// The default <see cref="BuiltinMacs"/> setup in order of preference as specified by
	///  ssh_config(5)
	/// </summary>
	[Sharpen.JavaName("DEFAULT_MAC_PREFERENCE")] public static readonly List<BuiltinMacs> DefaultMacPreference = Collections.UnmodifiableList<BuiltinMacs>(Arrays.AsList<BuiltinMacs>(BuiltinMacs.hmacsha256etm, BuiltinMacs.hmacsha512etm, BuiltinMacs.hmacsha1etm, BuiltinMacs.hmacsha256, BuiltinMacs.hmacsha512, BuiltinMacs.hmacsha1));

	/// <summary>
	/// Preferred <see cref="BuiltinSignatures"/> according to
	/// sshd_config(5) - HostKeyAlgorithms
	/// <c>HostKeyAlgorithms</c> recommendation
	/// </summary>
	[Sharpen.JavaName("DEFAULT_SIGNATURE_PREFERENCE")] public static readonly List<BuiltinSignatures> DefaultSignaturePreference = Collections.UnmodifiableList<BuiltinSignatures>(Arrays.AsList<BuiltinSignatures>(BuiltinSignatures.nistp256_cert, BuiltinSignatures.nistp384_cert, BuiltinSignatures.nistp521_cert, BuiltinSignatures.ed25519_cert, BuiltinSignatures.rsaSHA512_cert, BuiltinSignatures.rsaSHA256_cert, BuiltinSignatures.nistp256, BuiltinSignatures.nistp384, BuiltinSignatures.nistp521, BuiltinSignatures.ed25519, BuiltinSignatures.sk_ecdsa_sha2_nistp256, BuiltinSignatures.sk_ssh_ed25519, BuiltinSignatures.rsaSHA512, BuiltinSignatures.rsaSHA256, BuiltinSignatures.rsa));

	[Sharpen.JavaName("DEFAULT_UNKNOWN_CHANNEL_REFERENCE_HANDLER")] public static readonly IUnknownChannelReferenceHandler DefaultUnknownChannelReferenceHandler = global::SshdSharp.Common.Session.Helpers.DefaultUnknownChannelReferenceHandler.Instance;

	/// <param name="ignoreUnsupported">
	/// If <c>true</c> then all the default ciphers are included, regardless of whether they
	///                           are currently supported by the JCE. Otherwise, only the supported ones out of the list
	///                           are included
	/// </param>
	/// <returns>
	/// A <c>List</c> of the default <see cref="INamedFactory{T}"/> instances of the <see cref="ICipher"/>s
	///                           according to the preference order defined by <see cref="BaseBuilder.DefaultCiphersPreference"/>.
	///                           Note: the list may be filtered to exclude unsupported JCE ciphers according to
	///                           the <c>ignoreUnsupported</c> parameter
	/// </returns>
	/// <seealso cref="BuiltinCiphers.IsSupported"/>
	// safe due to the hierarchy
	public static List<INamedFactory<ICipher>> SetUpDefaultCiphers(bool ignoreUnsupported) {
		return new ArrayList<INamedFactory<ICipher>>(Collections.ListOf<INamedFactory<ICipher>>(INamedFactory.SetUpBuiltinFactories<BuiltinCiphers>(ignoreUnsupported, BaseBuilder.DefaultCiphersPreference)));
	}

	/// <param name="ignoreUnsupported">
	/// If <c>true</c> all the available built-in <see cref="IMac"/> factories are added, otherwise
	///                           only those that are supported by the current JDK setup
	/// </param>
	/// <returns>
	/// A <c>List</c> of the default <see cref="INamedFactory{T}"/> instances of the <see cref="IMac"/>s
	///                           according to the preference order defined by <see cref="BaseBuilder.DefaultMacPreference"/>.
	///                           Note: the list may be filtered to exclude unsupported JCE MACs according to the
	///                           <c>ignoreUnsupported</c> parameter
	/// </returns>
	/// <seealso cref="BuiltinMacs.IsSupported"/>
	// safe due to the hierarchy
	public static List<INamedFactory<IMac>> SetUpDefaultMacs(bool ignoreUnsupported) {
		return new ArrayList<INamedFactory<IMac>>(Collections.ListOf<INamedFactory<IMac>>(INamedFactory.SetUpBuiltinFactories<BuiltinMacs>(ignoreUnsupported, BaseBuilder.DefaultMacPreference)));
	}
}
