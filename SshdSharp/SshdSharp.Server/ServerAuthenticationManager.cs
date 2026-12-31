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
using BuiltinUserAuthFactories = SshdSharp.Server.Auth.BuiltinUserAuthFactories;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IHostBasedAuthenticator = SshdSharp.Server.Auth.Hostbased.IHostBasedAuthenticator;
using IHostKeyCertificateProvider = SshdSharp.Common.Keyprovider.IHostKeyCertificateProvider;
using IKeyPairProviderHolder = SshdSharp.Common.Keyprovider.IKeyPairProviderHolder;
using IKeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.IKeyboardInteractiveAuthenticator;
using IPasswordAuthenticator = SshdSharp.Server.Auth.Password.IPasswordAuthenticator;
using IPublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.IPublickeyAuthenticator;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IUserAuth = SshdSharp.Server.Auth.IUserAuth;
using IUserAuthFactory = SshdSharp.Server.Auth.IUserAuthFactory;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Server.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Server.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKeyFactory = SshdSharp.Server.Auth.Pubkey.UserAuthPublicKeyFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds providers and helpers related to the server side authentication process</summary>
[Sharpen.JavaName("ServerAuthenticationManager")]
public interface IServerAuthenticationManager : global::SshdSharp.Common.Auth.IUserAuthFactoriesManager<IServerSession, IUserAuth, IUserAuthFactory>, IKeyPairProviderHolder {
	[Sharpen.JavaName("DEFAULT_USER_AUTH_PUBLIC_KEY_FACTORY")] public static readonly UserAuthPublicKeyFactory DefaultUserAuthPublicKeyFactory = UserAuthPublicKeyFactory.Instance;

	[Sharpen.JavaName("DEFAULT_USER_AUTH_PASSWORD_FACTORY")] public static readonly UserAuthPasswordFactory DefaultUserAuthPasswordFactory = UserAuthPasswordFactory.Instance;

	[Sharpen.JavaName("DEFAULT_USER_AUTH_KB_INTERACTIVE_FACTORY")] public static readonly UserAuthKeyboardInteractiveFactory DefaultUserAuthKbInteractiveFactory = UserAuthKeyboardInteractiveFactory.Instance;

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<IUserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<IUserAuthFactory, List<IUserAuthFactory>>(result.ParsedFactories, "No supported cipher factories: %s", names);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		UserAuthFactories = factories;
	}

	/// <summary>
	/// Retrieve the <c>PublickeyAuthenticator</c> to be used by SSH server. If no authenticator has been
	/// configured (i.e. this method returns <c>null</c>), then client authentication requests based on keys will be
	/// rejected.
	/// </summary>
	/// <value>the <see cref="IPublickeyAuthenticator"/> or <c>null</c></value>
	IPublickeyAuthenticator PublickeyAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>PasswordAuthenticator</c> to be used by the SSH server. If no authenticator has been
	/// configured (i.e. this method returns <c>null</c>), then client authentication requests based on passwords will
	/// be rejected.
	/// </summary>
	/// <value>the <see cref="IPasswordAuthenticator"/> or <c>null</c></value>
	IPasswordAuthenticator PasswordAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>KeyboardInteractiveAuthenticator</c> to be used by the SSH server. If no authenticator has
	/// been configured (i.e. this method returns <c>null</c>), then client authentication requests based on this method
	/// will be rejected.
	/// </summary>
	/// <value>The <see cref="IKeyboardInteractiveAuthenticator"/> or <c>null</c></value>
	IKeyboardInteractiveAuthenticator KeyboardInteractiveAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>HostBasedAuthenticator</c> to be used by the SSH server. If no authenticator has been configured
	/// (i.e. this method returns <c>null</c>), then client authentication requests based on this method will be
	/// rejected.
	/// </summary>
	/// <value>the <see cref="IHostBasedAuthenticator"/> or <c>null</c></value>
	IHostBasedAuthenticator HostBasedAuthenticator { get; set; }

	/// <summary>A <see cref="IHostKeyCertificateProvider"/> if available, null as default</summary>
	/// <value>a <see cref="IHostKeyCertificateProvider"/> if available, null as default</value>
	IHostKeyCertificateProvider HostKeyCertificateProvider { get; set; }

	/// <summary>
	/// If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	/// the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	/// </summary>
	/// <param name="manager">The <see cref="IServerAuthenticationManager"/> - ignored if <c>null</c></param>
	/// <returns>
	/// The resolved <c>List</c> of <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the <see cref="IUserAuth"/>s
	/// </returns>
	/// <seealso cref="IServerAuthenticationManager.ResolveUserAuthFactories"/>
	public static List<IUserAuthFactory> ResolveUserAuthFactories(IServerAuthenticationManager manager) {
		if (manager == null) {
			return Collections.EmptyList<IUserAuthFactory>();
		}
		else {
			return IServerAuthenticationManager.ResolveUserAuthFactories(manager, manager.UserAuthFactories);
		}
	}

	/// <summary>
	/// If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	/// the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	/// </summary>
	/// <param name="manager">The <see cref="IServerAuthenticationManager"/> - ignored if <c>null</c></param>
	/// <param name="userFactories">
	/// The currently available <see cref="IUserAuth"/> factories - if not <c>null</c>/empty then they
	///                       are used as-is.
	/// </param>
	/// <returns>
	/// The resolved <c>List</c> of <see cref="global::SshdSharp.Common.INamedFactory{T}"/> for the <see cref="IUserAuth"/>s
	/// </returns>
	public static List<IUserAuthFactory> ResolveUserAuthFactories(IServerAuthenticationManager manager, List<IUserAuthFactory> userFactories) {
		if (GenericUtils.Size(userFactories) > 0) {
			return userFactories;
			// use whatever the user decided
		}
		if (manager == null) {
			return Collections.EmptyList<IUserAuthFactory>();
		}
		List<IUserAuthFactory> factories = new ArrayList<IUserAuthFactory>();
		if (manager.PasswordAuthenticator != null) {
			factories.Add(IServerAuthenticationManager.DefaultUserAuthPasswordFactory);
			factories.Add(IServerAuthenticationManager.DefaultUserAuthKbInteractiveFactory);
		}
		else if (manager.KeyboardInteractiveAuthenticator != null) {
			factories.Add(IServerAuthenticationManager.DefaultUserAuthKbInteractiveFactory);
		}
		if (manager.PublickeyAuthenticator != null) {
			factories.Add(IServerAuthenticationManager.DefaultUserAuthPublicKeyFactory);
		}
		return factories;
	}

	void global::SshdSharp.Common.Auth.IUserAuthFactoriesManager<IServerSession, IUserAuth, IUserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
