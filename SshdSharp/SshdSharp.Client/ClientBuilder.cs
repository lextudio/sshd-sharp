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
namespace SshdSharp.Client;

using Sharpen;
using AcceptAllServerKeyVerifier = SshdSharp.Client.Keyverifier.AcceptAllServerKeyVerifier;
using BuiltinCompressions = SshdSharp.Common.Compression.BuiltinCompressions;
using BuiltinDHFactories = SshdSharp.Common.Kex.BuiltinDHFactories;
using BuiltinSignatures = SshdSharp.Common.Signature.BuiltinSignatures;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionFactory = SshdSharp.Common.Compression.CompressionFactory;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using DHGClient = SshdSharp.Client.Kex.DHGClient;
using DHGEXClient = SshdSharp.Client.Kex.DHGEXClient;
using DefaultClientKexExtensionHandler = SshdSharp.Common.Kex.Extension.DefaultClientKexExtensionHandler;
using DefaultConfigFileHostEntryResolver = SshdSharp.Client.Config.Hosts.DefaultConfigFileHostEntryResolver;
using ForwardedTcpipFactory = SshdSharp.Server.Forward.ForwardedTcpipFactory;
using KeepAliveHandler = SshdSharp.Common.Global.KeepAliveHandler;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using OpenSshHostKeysHandler = SshdSharp.Client.Global.OpenSshHostKeysHandler;
using Signature = SshdSharp.Common.Signature.Signature;

/// <summary>SshClient builder</summary>
public class ClientBuilder : global::SshdSharp.Common.BaseBuilder<SshClient, ClientBuilder> {
	public static readonly Function<DHFactory, KeyExchangeFactory> DH2KEX = new FunctionLambda<DHFactory, KeyExchangeFactory>((factory) => factory == null ? null : factory.IsGroupExchange ? DHGEXClient.NewFactory(factory) : DHGClient.NewFactory(factory));

	// Compression is not enabled by default for the client
	public static readonly List<CompressionFactory> DEFAULT_COMPRESSION_FACTORIES = Collections.UnmodifiableList<CompressionFactory>(Collections.ListOf<CompressionFactory>(Collections.SingletonList<BuiltinCompressions>(BuiltinCompressions.none)));

	public static readonly List<ChannelFactory> DEFAULT_CHANNEL_FACTORIES = Collections.UnmodifiableList<ChannelFactory>(Collections.ListOf<ChannelFactory>(Collections.SingletonList<ForwardedTcpipFactory>(ForwardedTcpipFactory.INSTANCE)));

	public static readonly List<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> DEFAULT_GLOBAL_REQUEST_HANDLERS = Collections.UnmodifiableList<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>>(Arrays.AsList<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>>(OpenSshHostKeysHandler.INSTANCE, KeepAliveHandler.INSTANCE));

	public static readonly global::SshdSharp.Client.Keyverifier.ServerKeyVerifier DEFAULT_SERVER_KEY_VERIFIER = AcceptAllServerKeyVerifier.INSTANCE;

	public static readonly global::SshdSharp.Client.Config.Hosts.HostConfigEntryResolver DEFAULT_HOST_CONFIG_ENTRY_RESOLVER = DefaultConfigFileHostEntryResolver.INSTANCE;

	public static readonly global::SshdSharp.Client.Config.Keys.ClientIdentityLoader DEFAULT_CLIENT_IDENTITY_LOADER = global::SshdSharp.Client.Config.Keys.ClientIdentityLoader.DEFAULT;

	public static readonly global::SshdSharp.Common.Config.Keys.FilePasswordProvider DEFAULT_FILE_PASSWORD_PROVIDER = global::SshdSharp.Common.Config.Keys.FilePasswordProvider.EMPTY;

	public static readonly global::SshdSharp.Common.Kex.Extension.KexExtensionHandler DEFAULT_KEX_EXTENSION_HANDLER = DefaultClientKexExtensionHandler.INSTANCE;

	protected internal global::SshdSharp.Client.Keyverifier.ServerKeyVerifier serverKeyVerifier;

	protected internal global::SshdSharp.Client.Config.Hosts.HostConfigEntryResolver hostConfigEntryResolver;

	protected internal global::SshdSharp.Client.Config.Keys.ClientIdentityLoader clientIdentityLoader;

	protected internal global::SshdSharp.Common.Config.Keys.FilePasswordProvider filePasswordProvider;

	public ClientBuilder() {
	}

	public virtual ClientBuilder ServerKeyVerifier(global::SshdSharp.Client.Keyverifier.ServerKeyVerifier serverKeyVerifier) {
		this.serverKeyVerifier = serverKeyVerifier;
		return Me();
	}

	public virtual ClientBuilder HostConfigEntryResolver(global::SshdSharp.Client.Config.Hosts.HostConfigEntryResolver resolver) {
		this.hostConfigEntryResolver = resolver;
		return Me();
	}

	public virtual ClientBuilder ClientIdentityLoader(global::SshdSharp.Client.Config.Keys.ClientIdentityLoader loader) {
		this.clientIdentityLoader = loader;
		return Me();
	}

	public virtual ClientBuilder FilePasswordProvider(global::SshdSharp.Common.Config.Keys.FilePasswordProvider provider) {
		this.filePasswordProvider = provider;
		return Me();
	}

	protected internal override ClientBuilder FillWithDefaultValues() {
		base.FillWithDefaultValues();
		if (signatureFactories == null) {
			signatureFactories = SetUpDefaultSignatureFactories(true);
		}
		if (compressionFactories == null) {
			compressionFactories = SetUpDefaultCompressionFactories(true);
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
		if (serverKeyVerifier == null) {
			serverKeyVerifier = DEFAULT_SERVER_KEY_VERIFIER;
		}
		if (hostConfigEntryResolver == null) {
			hostConfigEntryResolver = DEFAULT_HOST_CONFIG_ENTRY_RESOLVER;
		}
		if (clientIdentityLoader == null) {
			clientIdentityLoader = DEFAULT_CLIENT_IDENTITY_LOADER;
		}
		if (filePasswordProvider == null) {
			filePasswordProvider = DEFAULT_FILE_PASSWORD_PROVIDER;
		}
		if (factory == null) {
			factory = SshClient.DEFAULT_SSH_CLIENT_FACTORY;
		}
		return Me();
	}

	public override SshClient Build(bool isFillWithDefaultValues) {
		SshClient client = base.Build(isFillWithDefaultValues);
		client.ServerKeyVerifier = serverKeyVerifier;
		client.HostConfigEntryResolver = hostConfigEntryResolver;
		client.SetClientIdentityLoader(clientIdentityLoader);
		client.SetFilePasswordProvider(filePasswordProvider);
		return client;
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

	public static ClientBuilder Builder() {
		return new ClientBuilder();
	}
}
