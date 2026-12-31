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
namespace SshdSharp.Server;

using Sharpen;
using BuiltinCiphers = SshdSharp.Common.Cipher.BuiltinCiphers;
using BuiltinCompressions = SshdSharp.Common.Compression.BuiltinCompressions;
using BuiltinDHFactories = SshdSharp.Common.Kex.BuiltinDHFactories;
using BuiltinSignatures = SshdSharp.Common.Signature.BuiltinSignatures;
using CancelTcpipForwardHandler = SshdSharp.Server.Global.CancelTcpipForwardHandler;
using ChannelSessionFactory = SshdSharp.Server.Channel.ChannelSessionFactory;
using DHGEXServer = SshdSharp.Server.Kex.DHGEXServer;
using DHGServer = SshdSharp.Server.Kex.DHGServer;
using DefaultAuthorizedKeysAuthenticator = SshdSharp.Server.Config.Keys.DefaultAuthorizedKeysAuthenticator;
using DefaultKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.DefaultKeyboardInteractiveAuthenticator;
using DefaultServerKexExtensionHandler = SshdSharp.Common.Kex.Extension.DefaultServerKexExtensionHandler;
using DirectTcpipFactory = SshdSharp.Server.Forward.DirectTcpipFactory;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using ICipher = SshdSharp.Common.Cipher.ICipher;
using ICompression = SshdSharp.Common.Compression.ICompression;
using ICompressionFactory = SshdSharp.Common.Compression.ICompressionFactory;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IDHFactory = SshdSharp.Common.Kex.IDHFactory;
using IKexExtensionHandler = SshdSharp.Common.Kex.Extension.IKexExtensionHandler;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.IKeyboardInteractiveAuthenticator;
using IPublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.IPublickeyAuthenticator;
using ISignature = SshdSharp.Common.Signature.ISignature;
using KeepAliveHandler = SshdSharp.Common.Global.KeepAliveHandler;
using NoMoreSessionsHandler = SshdSharp.Server.Global.NoMoreSessionsHandler;
using OpenSshHostKeysHandler = SshdSharp.Server.Global.OpenSshHostKeysHandler;
using TcpipForwardHandler = SshdSharp.Server.Global.TcpipForwardHandler;

/// <summary>SshServer builder</summary>
public class ServerBuilder : global::SshdSharp.Common.BaseBuilder<SshServer, ServerBuilder> {
	[Sharpen.JavaName("DH2KEX")] public static readonly Function<IDHFactory, IKeyExchangeFactory> Dh2kex = new FunctionLambda<IDHFactory, IKeyExchangeFactory>((factory) => factory == null ? null : factory.IsGroupExchange ? DHGEXServer.NewFactory(factory) : DHGServer.NewFactory(factory));

	[Sharpen.JavaName("DEFAULT_CHANNEL_FACTORIES")] public static readonly List<IChannelFactory> DefaultChannelFactories = Collections.UnmodifiableList<IChannelFactory>(Arrays.AsList<IChannelFactory>(ChannelSessionFactory.Instance, DirectTcpipFactory.Instance));

	[Sharpen.JavaName("DEFAULT_GLOBAL_REQUEST_HANDLERS")] public static readonly List<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> DefaultGlobalRequestHandlers = Collections.UnmodifiableList<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>>(Arrays.AsList<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>>(KeepAliveHandler.Instance, NoMoreSessionsHandler.Instance, TcpipForwardHandler.Instance, CancelTcpipForwardHandler.Instance, OpenSshHostKeysHandler.Instance));

	[Sharpen.JavaName("DEFAULT_PUBLIC_KEY_AUTHENTICATOR")] public static readonly IPublickeyAuthenticator DefaultPublicKeyAuthenticator = DefaultAuthorizedKeysAuthenticator.Instance;

	[Sharpen.JavaName("DEFAULT_INTERACTIVE_AUTHENTICATOR")] public static readonly IKeyboardInteractiveAuthenticator DefaultInteractiveAuthenticator = DefaultKeyboardInteractiveAuthenticator.Instance;

	[Sharpen.JavaName("DEFAULT_COMPRESSION_FACTORIES")] public static readonly List<ICompressionFactory> DefaultCompressionFactories = Collections.UnmodifiableList<ICompressionFactory>(Arrays.AsList<ICompressionFactory>(BuiltinCompressions.none, BuiltinCompressions.zlib, BuiltinCompressions.delayedZlib));

	[Sharpen.JavaName("DEFAULT_KEX_EXTENSION_HANDLER")] public static readonly IKexExtensionHandler DefaultKexExtensionHandler = DefaultServerKexExtensionHandler.Instance;

	/// <summary>
	/// Default list of ciphers for a server. This excludes the AES-CBC ciphers -- OpenSSH has stopped proposing them by
	/// default in 2014 (and removed them from the client proposal in 2017, too). CBC is susceptible to padding oracle
	/// attacks and other attacks and is thus not recommended anymore.
	/// </summary>
	/// <remarks>
	/// For clients, we do still include the CBC modes to better support connecting with legacy servers.
	/// </remarks>
	[Sharpen.JavaName("DEFAULT_SERVER_CIPHERS_PREFERENCE")] public static readonly List<BuiltinCiphers> DefaultServerCiphersPreference = Collections.UnmodifiableList<BuiltinCiphers>(Arrays.AsList<BuiltinCiphers>(BuiltinCiphers.cc20p1305_openssh, BuiltinCiphers.aes128ctr, BuiltinCiphers.aes192ctr, BuiltinCiphers.aes256ctr, BuiltinCiphers.aes128gcm, BuiltinCiphers.aes256gcm));

	protected internal IPublickeyAuthenticator pubkeyAuthenticator;

	protected internal IKeyboardInteractiveAuthenticator interactiveAuthenticator;

	public ServerBuilder() {
	}

	public virtual ServerBuilder InteractiveAuthenticator(IKeyboardInteractiveAuthenticator auth) {
		interactiveAuthenticator = auth;
		return this;
	}

	public virtual ServerBuilder PublickeyAuthenticator(IPublickeyAuthenticator auth) {
		pubkeyAuthenticator = auth;
		return this;
	}

	protected internal override ServerBuilder FillWithDefaultValues() {
		if (cipherFactories == null) {
			CipherFactories(global::SshdSharp.Common.IBuiltinFactory.SetUpFactories<ICipher, BuiltinCiphers>(false, DefaultServerCiphersPreference));
		}
		base.FillWithDefaultValues();
		if (compressionFactories == null) {
			compressionFactories = SetUpDefaultCompressionFactories(true);
		}
		if (signatureFactories == null) {
			signatureFactories = SetUpDefaultSignatureFactories(true);
		}
		if (keyExchangeFactories == null) {
			keyExchangeFactories = SetUpDefaultKeyExchanges(true);
		}
		if (kexExtensionHandler == null) {
			kexExtensionHandler = DefaultKexExtensionHandler;
		}
		if (channelFactories == null) {
			channelFactories = DefaultChannelFactories;
		}
		if (globalRequestHandlers == null) {
			globalRequestHandlers = DefaultGlobalRequestHandlers;
		}
		if (pubkeyAuthenticator == null) {
			pubkeyAuthenticator = DefaultPublicKeyAuthenticator;
		}
		if (interactiveAuthenticator == null) {
			interactiveAuthenticator = DefaultInteractiveAuthenticator;
		}
		if (factory == null) {
			factory = SshServer.DefaultSshServerFactory;
		}
		return Me();
	}

	public override SshServer Build(bool isFillWithDefaultValues) {
		SshServer server = base.Build(isFillWithDefaultValues);
		server.PublickeyAuthenticator = pubkeyAuthenticator;
		server.KeyboardInteractiveAuthenticator = interactiveAuthenticator;
		return server;
	}

	// safe due to the hierarchy
	public static List<global::SshdSharp.Common.INamedFactory<ISignature>> SetUpDefaultSignatureFactories(bool ignoreUnsupported) {
		return new ArrayList<global::SshdSharp.Common.INamedFactory<ISignature>>(Collections.ListOf<global::SshdSharp.Common.INamedFactory<ISignature>>(global::SshdSharp.Common.INamedFactory.SetUpBuiltinFactories<BuiltinSignatures>(ignoreUnsupported, global::SshdSharp.Common.BaseBuilder.DefaultSignaturePreference)));
	}

	// safe due to the hierarchy
	public static List<global::SshdSharp.Common.INamedFactory<ICompression>> SetUpDefaultCompressionFactories(bool ignoreUnsupported) {
		return new ArrayList<global::SshdSharp.Common.INamedFactory<ICompression>>(Collections.ListOf<global::SshdSharp.Common.INamedFactory<ICompression>>(global::SshdSharp.Common.INamedFactory.SetUpBuiltinFactories<ICompressionFactory>(ignoreUnsupported, DefaultCompressionFactories)));
	}

	/// <param name="ignoreUnsupported">
	/// If <c>true</c> then all the default key exchanges are included, regardless of whether
	///                           they are currently supported by the JCE. Otherwise, only the supported ones out of the
	///                           list are included
	/// </param>
	/// <returns>
	/// A <c>List</c> of the default <see cref="global::SshdSharp.Common.INamedFactory{T}"/> instances of the
	///                           <see cref="IKeyExchange"/>s according to the preference order defined by
	///                           <see cref="global::SshdSharp.Common.BaseBuilder.DefaultKexPreference"/>. Note: the list may be filtered to exclude
	///                           unsupported JCE key exchanges according to the <c>ignoreUnsupported</c> parameter
	/// </returns>
	/// <seealso cref="BuiltinDHFactories.IsSupported"/>
	public static List<IKeyExchangeFactory> SetUpDefaultKeyExchanges(bool ignoreUnsupported) {
		return global::SshdSharp.Common.INamedFactory.SetUpTransformedFactories<BuiltinDHFactories, IKeyExchangeFactory>(ignoreUnsupported, global::SshdSharp.Common.BaseBuilder.DefaultKexPreference, Dh2kex);
	}

	public static ServerBuilder Builder() {
		return new ServerBuilder();
	}
}
