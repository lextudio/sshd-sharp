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
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelStreamWriterResolver = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using DefaultForwarderFactory = SshdSharp.Common.Forward.DefaultForwarderFactory;
using DefaultUnknownChannelReferenceHandler = SshdSharp.Common.Session.Helpers.DefaultUnknownChannelReferenceHandler;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using NativeFileSystemFactory = SshdSharp.Common.File.Nativefs.NativeFileSystemFactory;
using RejectAllForwardingFilter = SshdSharp.Server.Forward.RejectAllForwardingFilter;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SingletonRandomFactory = SshdSharp.Common.Random.SingletonRandomFactory;

/*
 * Base class for dedicated client/server instance builders
 *
 * @param  <T> Type of {@link AbstractFactoryManager} being built
 * @param  <S> Type of builder
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BaseBuilder<T, S> : global::SshdSharp.Common.Util.ObjectBuilder<T> where T : AbstractFactoryManager where S : BaseBuilder<T, S> {
	protected internal global::SshdSharp.Common.Factory<T> factory;

	protected internal List<KeyExchangeFactory> keyExchangeFactories;

	protected internal List<NamedFactory<global::SshdSharp.Common.Cipher.Cipher>> cipherFactories;

	protected internal List<NamedFactory<global::SshdSharp.Common.Compression.Compression>> compressionFactories;

	protected internal List<NamedFactory<global::SshdSharp.Common.Mac.Mac>> macFactories;

	protected internal List<NamedFactory<global::SshdSharp.Common.Signature.Signature>> signatureFactories;

	protected internal global::SshdSharp.Common.Factory<global::SshdSharp.Common.Random.Random> randomFactory;

	protected internal List<ChannelFactory> channelFactories;

	protected internal global::SshdSharp.Common.File.FileSystemFactory fileSystemFactory;

	protected internal global::SshdSharp.Common.Forward.ForwarderFactory forwarderFactory;

	protected internal List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> globalRequestHandlers;

	protected internal global::SshdSharp.Server.Forward.ForwardingFilter forwardingFilter;

	protected internal ChannelStreamWriterResolver channelStreamPacketWriterResolver;

	protected internal global::SshdSharp.Common.Session.UnknownChannelReferenceHandler unknownChannelReferenceHandler;

	protected internal global::SshdSharp.Common.Kex.Extension.KexExtensionHandler kexExtensionHandler;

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
			fileSystemFactory = BaseBuilder.DEFAULT_FILE_SYSTEM_FACTORY;
		}
		if (forwardingFilter == null) {
			forwardingFilter = BaseBuilder.DEFAULT_FORWARDING_FILTER;
		}
		if (forwarderFactory == null) {
			forwarderFactory = BaseBuilder.DEFAULT_FORWARDER_FACTORY;
		}
		if (unknownChannelReferenceHandler == null) {
			unknownChannelReferenceHandler = BaseBuilder.DEFAULT_UNKNOWN_CHANNEL_REFERENCE_HANDLER;
		}
		return Me();
	}

	public virtual S KeyExchangeFactories(List<KeyExchangeFactory> keyExchangeFactories) {
		this.keyExchangeFactories = keyExchangeFactories;
		return Me();
	}

	public virtual S KexExtensionHandler(global::SshdSharp.Common.Kex.Extension.KexExtensionHandler kexExtensionHandler) {
		this.kexExtensionHandler = kexExtensionHandler;
		return Me();
	}

	public virtual S SignatureFactories(List<NamedFactory<global::SshdSharp.Common.Signature.Signature>> signatureFactories) {
		this.signatureFactories = signatureFactories;
		return Me();
	}

	public virtual S RandomFactory(global::SshdSharp.Common.Factory<global::SshdSharp.Common.Random.Random> randomFactory) {
		this.randomFactory = randomFactory;
		return Me();
	}

	public virtual S CipherFactories(List<NamedFactory<global::SshdSharp.Common.Cipher.Cipher>> cipherFactories) {
		this.cipherFactories = cipherFactories;
		return Me();
	}

	public virtual S CompressionFactories(List<NamedFactory<global::SshdSharp.Common.Compression.Compression>> compressionFactories) {
		this.compressionFactories = compressionFactories;
		return Me();
	}

	public virtual S MacFactories(List<NamedFactory<global::SshdSharp.Common.Mac.Mac>> macFactories) {
		this.macFactories = macFactories;
		return Me();
	}

	public virtual S ChannelFactories(List<ChannelFactory> channelFactories) {
		this.channelFactories = channelFactories;
		return Me();
	}

	public virtual S FileSystemFactory(global::SshdSharp.Common.File.FileSystemFactory fileSystemFactory) {
		this.fileSystemFactory = fileSystemFactory;
		return Me();
	}

	public virtual S ForwardingFilter(global::SshdSharp.Server.Forward.ForwardingFilter filter) {
		this.forwardingFilter = filter;
		return Me();
	}

	public virtual S ForwarderFactory(global::SshdSharp.Common.Forward.ForwarderFactory forwarderFactory) {
		this.forwarderFactory = forwarderFactory;
		return Me();
	}

	public virtual S GlobalRequestHandlers(List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> globalRequestHandlers) {
		this.globalRequestHandlers = globalRequestHandlers;
		return Me();
	}

	public virtual S Factory(global::SshdSharp.Common.Factory<T> factory) {
		this.factory = factory;
		return Me();
	}

	public virtual S ChannelStreamPacketWriterResolver(ChannelStreamWriterResolver resolver) {
		channelStreamPacketWriterResolver = resolver;
		return Me();
	}

	public virtual S UnknownChannelReferenceHandler(global::SshdSharp.Common.Session.UnknownChannelReferenceHandler handler) {
		unknownChannelReferenceHandler = handler;
		return Me();
	}

	public virtual T Build(bool isFillWithDefaultValues) {
		if (isFillWithDefaultValues) {
			FillWithDefaultValues();
		}
		T ssh = factory.Create();
		ssh.SetKexExtensionHandler(kexExtensionHandler);
		ssh.SetKeyExchangeFactories(keyExchangeFactories);
		ssh.SetSignatureFactories(signatureFactories);
		ssh.SetRandomFactory(randomFactory);
		ssh.SetCipherFactories(cipherFactories);
		ssh.SetCompressionFactories(compressionFactories);
		ssh.SetMacFactories(macFactories);
		ssh.SetChannelFactories(channelFactories);
		ssh.SetFileSystemFactory(fileSystemFactory);
		ssh.SetForwardingFilter(forwardingFilter);
		ssh.SetForwarderFactory(forwarderFactory);
		ssh.SetGlobalRequestHandlers(globalRequestHandlers);
		ssh.SetChannelStreamWriterResolver(channelStreamPacketWriterResolver);
		ssh.SetUnknownChannelReferenceHandler(unknownChannelReferenceHandler);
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
	public static readonly global::SshdSharp.Common.File.FileSystemFactory DEFAULT_FILE_SYSTEM_FACTORY = NativeFileSystemFactory.INSTANCE;

	public static readonly global::SshdSharp.Server.Forward.ForwardingFilter DEFAULT_FORWARDING_FILTER = RejectAllForwardingFilter.INSTANCE;

	public static readonly global::SshdSharp.Common.Forward.ForwarderFactory DEFAULT_FORWARDER_FACTORY = DefaultForwarderFactory.INSTANCE;

	/*
	 * The default {@link BuiltinCiphers} setup in order of preference as specified by
	 * <A HREF="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&sektion=5">ssh_config(5)</A>
	 */
	public static readonly List<BuiltinCiphers> DEFAULT_CIPHERS_PREFERENCE = Collections.UnmodifiableList<BuiltinCiphers>(Arrays.AsList<BuiltinCiphers>(BuiltinCiphers.cc20p1305_openssh, BuiltinCiphers.aes128ctr, BuiltinCiphers.aes192ctr, BuiltinCiphers.aes256ctr, BuiltinCiphers.aes128gcm, BuiltinCiphers.aes256gcm, BuiltinCiphers.aes128cbc, BuiltinCiphers.aes192cbc, BuiltinCiphers.aes256cbc));

	/*
	 * The default {@link BuiltinDHFactories} setup in order of preference as specified by
	 * <A HREF="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&sektion=5"> ssh_config(5)</A>
	 */
	public static readonly List<BuiltinDHFactories> DEFAULT_KEX_PREFERENCE = Collections.UnmodifiableList<BuiltinDHFactories>(Arrays.AsList<BuiltinDHFactories>(BuiltinDHFactories.sntrup761x25519, BuiltinDHFactories.sntrup761x25519_openssh, BuiltinDHFactories.mlkem768x25519, BuiltinDHFactories.mlkem1024nistp384, BuiltinDHFactories.mlkem768nistp256, BuiltinDHFactories.curve25519, BuiltinDHFactories.curve25519_libssh, BuiltinDHFactories.curve448, BuiltinDHFactories.ecdhp521, BuiltinDHFactories.ecdhp384, BuiltinDHFactories.ecdhp256, BuiltinDHFactories.dhgex256, BuiltinDHFactories.dhg18_512, BuiltinDHFactories.dhg17_512, BuiltinDHFactories.dhg16_512, BuiltinDHFactories.dhg15_512, BuiltinDHFactories.dhg14_256));

	/*
	 * The default {@link BuiltinMacs} setup in order of preference as specified by
	 * <A HREF="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&sektion=5"> ssh_config(5)</A>
	 */
	public static readonly List<BuiltinMacs> DEFAULT_MAC_PREFERENCE = Collections.UnmodifiableList<BuiltinMacs>(Arrays.AsList<BuiltinMacs>(BuiltinMacs.hmacsha256etm, BuiltinMacs.hmacsha512etm, BuiltinMacs.hmacsha1etm, BuiltinMacs.hmacsha256, BuiltinMacs.hmacsha512, BuiltinMacs.hmacsha1));

	/*
	 * Preferred {@link BuiltinSignatures} according to
	 * <A HREF="http://man7.org/linux/man-pages/man5/sshd_config.5.html">sshd_config(5) - HostKeyAlgorithms</A>
	 * {@code HostKeyAlgorithms} recommendation
	 */
	public static readonly List<BuiltinSignatures> DEFAULT_SIGNATURE_PREFERENCE = Collections.UnmodifiableList<BuiltinSignatures>(Arrays.AsList<BuiltinSignatures>(BuiltinSignatures.nistp256_cert, BuiltinSignatures.nistp384_cert, BuiltinSignatures.nistp521_cert, BuiltinSignatures.ed25519_cert, BuiltinSignatures.rsaSHA512_cert, BuiltinSignatures.rsaSHA256_cert, BuiltinSignatures.nistp256, BuiltinSignatures.nistp384, BuiltinSignatures.nistp521, BuiltinSignatures.ed25519, BuiltinSignatures.sk_ecdsa_sha2_nistp256, BuiltinSignatures.sk_ssh_ed25519, BuiltinSignatures.rsaSHA512, BuiltinSignatures.rsaSHA256, BuiltinSignatures.rsa));

	public static readonly global::SshdSharp.Common.Session.UnknownChannelReferenceHandler DEFAULT_UNKNOWN_CHANNEL_REFERENCE_HANDLER = DefaultUnknownChannelReferenceHandler.INSTANCE;

	/*
	 * @param  ignoreUnsupported If {@code true} then all the default ciphers are included, regardless of whether they
	 *                           are currently supported by the JCE. Otherwise, only the supported ones out of the list
	 *                           are included
	 * @return                   A {@link List} of the default {@link NamedFactory} instances of the {@link Cipher}s
	 *                           according to the preference order defined by {@link #DEFAULT_CIPHERS_PREFERENCE}.
	 *                           <B>Note:</B> the list may be filtered to exclude unsupported JCE ciphers according to
	 *                           the <tt>ignoreUnsupported</tt> parameter
	 * @see                      BuiltinCiphers#isSupported()
	 */
	// safe due to the hierarchy
	public static List<NamedFactory<global::SshdSharp.Common.Cipher.Cipher>> SetUpDefaultCiphers(bool ignoreUnsupported) {
		return new ArrayList<NamedFactory<global::SshdSharp.Common.Cipher.Cipher>>(Collections.ListOf<NamedFactory<global::SshdSharp.Common.Cipher.Cipher>>(NamedFactory.SetUpBuiltinFactories<BuiltinCiphers>(ignoreUnsupported, BaseBuilder.DEFAULT_CIPHERS_PREFERENCE)));
	}

	/*
	 * @param  ignoreUnsupported If {@code true} all the available built-in {@link Mac} factories are added, otherwise
	 *                           only those that are supported by the current JDK setup
	 * @return                   A {@link List} of the default {@link NamedFactory} instances of the {@link Mac}s
	 *                           according to the preference order defined by {@link #DEFAULT_MAC_PREFERENCE}.
	 *                           <B>Note:</B> the list may be filtered to exclude unsupported JCE MACs according to the
	 *                           <tt>ignoreUnsupported</tt> parameter
	 * @see                      BuiltinMacs#isSupported()
	 */
	// safe due to the hierarchy
	public static List<NamedFactory<global::SshdSharp.Common.Mac.Mac>> SetUpDefaultMacs(bool ignoreUnsupported) {
		return new ArrayList<NamedFactory<global::SshdSharp.Common.Mac.Mac>>(Collections.ListOf<NamedFactory<global::SshdSharp.Common.Mac.Mac>>(NamedFactory.SetUpBuiltinFactories<BuiltinMacs>(ignoreUnsupported, BaseBuilder.DEFAULT_MAC_PREFERENCE)));
	}
}
