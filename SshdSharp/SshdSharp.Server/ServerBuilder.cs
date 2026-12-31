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
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelSessionFactory = SshdSharp.Server.Channel.ChannelSessionFactory;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionFactory = SshdSharp.Common.Compression.CompressionFactory;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using DHGEXServer = SshdSharp.Server.Kex.DHGEXServer;
using DHGServer = SshdSharp.Server.Kex.DHGServer;
using DefaultAuthorizedKeysAuthenticator = SshdSharp.Server.Config.Keys.DefaultAuthorizedKeysAuthenticator;
using DefaultKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.DefaultKeyboardInteractiveAuthenticator;
using DefaultServerKexExtensionHandler = SshdSharp.Common.Kex.Extension.DefaultServerKexExtensionHandler;
using DirectTcpipFactory = SshdSharp.Server.Forward.DirectTcpipFactory;
using KeepAliveHandler = SshdSharp.Common.Global.KeepAliveHandler;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using KeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator;
using NoMoreSessionsHandler = SshdSharp.Server.Global.NoMoreSessionsHandler;
using OpenSshHostKeysHandler = SshdSharp.Server.Global.OpenSshHostKeysHandler;
using Signature = SshdSharp.Common.Signature.Signature;
using TcpipForwardHandler = SshdSharp.Server.Global.TcpipForwardHandler;

/// <summary>SshServer builder</summary>
public class ServerBuilder : global::SshdSharp.Common.BaseBuilder<SshServer, ServerBuilder> {
	public static readonly Function<DHFactory, KeyExchangeFactory> DH2KEX = new FunctionLambda<DHFactory, KeyExchangeFactory>((factory) => factory == null ? null : factory.IsGroupExchange ? DHGEXServer.NewFactory(factory) : DHGServer.NewFactory(factory));

	public static readonly List<ChannelFactory> DEFAULT_CHANNEL_FACTORIES = Collections.UnmodifiableList<ChannelFactory>(Arrays.AsList<ChannelFactory>(ChannelSessionFactory.INSTANCE, DirectTcpipFactory.INSTANCE));

	public static readonly List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> DEFAULT_GLOBAL_REQUEST_HANDLERS = Collections.UnmodifiableList<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>>(Arrays.AsList<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>>(KeepAliveHandler.INSTANCE, NoMoreSessionsHandler.INSTANCE, TcpipForwardHandler.INSTANCE, CancelTcpipForwardHandler.INSTANCE, OpenSshHostKeysHandler.INSTANCE));

	public static readonly global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator DEFAULT_PUBLIC_KEY_AUTHENTICATOR = DefaultAuthorizedKeysAuthenticator.INSTANCE;

	public static readonly KeyboardInteractiveAuthenticator DEFAULT_INTERACTIVE_AUTHENTICATOR = DefaultKeyboardInteractiveAuthenticator.INSTANCE;

	public static readonly List<CompressionFactory> DEFAULT_COMPRESSION_FACTORIES = Collections.UnmodifiableList<CompressionFactory>(Arrays.AsList<CompressionFactory>(BuiltinCompressions.none, BuiltinCompressions.zlib, BuiltinCompressions.delayedZlib));

	public static readonly global::SshdSharp.Common.Kex.Extension.KexExtensionHandler DEFAULT_KEX_EXTENSION_HANDLER = DefaultServerKexExtensionHandler.INSTANCE;

	/// <summary>
	/// Default list of ciphers for a server. This excludes the AES-CBC ciphers -- OpenSSH has stopped proposing them by
	/// default in 2014 (and removed them from the client proposal in 2017, too). CBC is susceptible to padding oracle
	/// attacks and other attacks and is thus not recommended anymore.
	/// </summary>
	/// <remarks>
	/// For clients, we do still include the CBC modes to better support connecting with legacy servers.
	/// </remarks>
	public static readonly List<BuiltinCiphers> DEFAULT_SERVER_CIPHERS_PREFERENCE = Collections.UnmodifiableList<BuiltinCiphers>(Arrays.AsList<BuiltinCiphers>(BuiltinCiphers.cc20p1305_openssh, BuiltinCiphers.aes128ctr, BuiltinCiphers.aes192ctr, BuiltinCiphers.aes256ctr, BuiltinCiphers.aes128gcm, BuiltinCiphers.aes256gcm));

	protected internal global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator pubkeyAuthenticator;

	protected internal KeyboardInteractiveAuthenticator interactiveAuthenticator;

	public ServerBuilder() {
	}

	public virtual ServerBuilder InteractiveAuthenticator(KeyboardInteractiveAuthenticator auth) {
		interactiveAuthenticator = auth;
		return this;
	}

	public virtual ServerBuilder PublickeyAuthenticator(global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator auth) {
		pubkeyAuthenticator = auth;
		return this;
	}

	protected internal override ServerBuilder FillWithDefaultValues() {
		if (cipherFactories == null) {
			CipherFactories(global::SshdSharp.Common.BuiltinFactory.SetUpFactories<Cipher, BuiltinCiphers>(false, DEFAULT_SERVER_CIPHERS_PREFERENCE));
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
			kexExtensionHandler = DEFAULT_KEX_EXTENSION_HANDLER;
		}
		if (channelFactories == null) {
			channelFactories = DEFAULT_CHANNEL_FACTORIES;
		}
		if (globalRequestHandlers == null) {
			globalRequestHandlers = DEFAULT_GLOBAL_REQUEST_HANDLERS;
		}
		if (pubkeyAuthenticator == null) {
			pubkeyAuthenticator = DEFAULT_PUBLIC_KEY_AUTHENTICATOR;
		}
		if (interactiveAuthenticator == null) {
			interactiveAuthenticator = DEFAULT_INTERACTIVE_AUTHENTICATOR;
		}
		if (factory == null) {
			factory = SshServer.DEFAULT_SSH_SERVER_FACTORY;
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
	public static List<global::SshdSharp.Common.NamedFactory<Signature>> SetUpDefaultSignatureFactories(bool ignoreUnsupported) {
		return new ArrayList<global::SshdSharp.Common.NamedFactory<Signature>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Signature>>(global::SshdSharp.Common.NamedFactory.SetUpBuiltinFactories<BuiltinSignatures>(ignoreUnsupported, global::SshdSharp.Common.BaseBuilder.DEFAULT_SIGNATURE_PREFERENCE)));
	}

	// safe due to the hierarchy
	public static List<global::SshdSharp.Common.NamedFactory<Compression>> SetUpDefaultCompressionFactories(bool ignoreUnsupported) {
		return new ArrayList<global::SshdSharp.Common.NamedFactory<Compression>>(Collections.ListOf<global::SshdSharp.Common.NamedFactory<Compression>>(global::SshdSharp.Common.NamedFactory.SetUpBuiltinFactories<CompressionFactory>(ignoreUnsupported, DEFAULT_COMPRESSION_FACTORIES)));
	}

	/// <param name="ignoreUnsupported">
	/// If <c>true</c> then all the default key exchanges are included, regardless of whether
	///                           they are currently supported by the JCE. Otherwise, only the supported ones out of the
	///                           list are included
	/// </param>
	/// <returns>
	/// A <c>List</c> of the default <see cref="global::SshdSharp.Common.NamedFactory{T}"/> instances of the
	///                           <see cref="KeyExchange"/>s according to the preference order defined by
	///                           <see cref="global::SshdSharp.Common.BaseBuilder.DEFAULT_KEX_PREFERENCE"/>. Note: the list may be filtered to exclude
	///                           unsupported JCE key exchanges according to the <c>ignoreUnsupported</c> parameter
	/// </returns>
	/// <seealso cref="BuiltinDHFactories.IsSupported"/>
	public static List<KeyExchangeFactory> SetUpDefaultKeyExchanges(bool ignoreUnsupported) {
		return global::SshdSharp.Common.NamedFactory.SetUpTransformedFactories<BuiltinDHFactories, KeyExchangeFactory>(ignoreUnsupported, global::SshdSharp.Common.BaseBuilder.DEFAULT_KEX_PREFERENCE, DH2KEX);
	}

	public static ServerBuilder Builder() {
		return new ServerBuilder();
	}
}
