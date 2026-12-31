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
using KeyPairProviderHolder = SshdSharp.Common.Keyprovider.KeyPairProviderHolder;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using UserAuth = SshdSharp.Server.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Server.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Server.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKeyFactory = SshdSharp.Server.Auth.Pubkey.UserAuthPublicKeyFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds providers and helpers related to the server side authentication process</summary>
public interface ServerAuthenticationManager : global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ServerSession, UserAuth, UserAuthFactory>, KeyPairProviderHolder {
	[Sharpen.JavaName("DEFAULT_USER_AUTH_PUBLIC_KEY_FACTORY")] public static readonly UserAuthPublicKeyFactory DefaultUserAuthPublicKeyFactory = UserAuthPublicKeyFactory.Instance;

	[Sharpen.JavaName("DEFAULT_USER_AUTH_PASSWORD_FACTORY")] public static readonly UserAuthPasswordFactory DefaultUserAuthPasswordFactory = UserAuthPasswordFactory.Instance;

	[Sharpen.JavaName("DEFAULT_USER_AUTH_KB_INTERACTIVE_FACTORY")] public static readonly UserAuthKeyboardInteractiveFactory DefaultUserAuthKbInteractiveFactory = UserAuthKeyboardInteractiveFactory.Instance;

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<UserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(result.ParsedFactories, "No supported cipher factories: %s", names);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		UserAuthFactories = factories;
	}

	/// <summary>
	/// Retrieve the <c>PublickeyAuthenticator</c> to be used by SSH server. If no authenticator has been
	/// configured (i.e. this method returns <c>null</c>), then client authentication requests based on keys will be
	/// rejected.
	/// </summary>
	/// <value>the <see cref="global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator"/> or <c>null</c></value>
	global::SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator PublickeyAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>PasswordAuthenticator</c> to be used by the SSH server. If no authenticator has been
	/// configured (i.e. this method returns <c>null</c>), then client authentication requests based on passwords will
	/// be rejected.
	/// </summary>
	/// <value>the <see cref="global::SshdSharp.Server.Auth.Password.PasswordAuthenticator"/> or <c>null</c></value>
	global::SshdSharp.Server.Auth.Password.PasswordAuthenticator PasswordAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>KeyboardInteractiveAuthenticator</c> to be used by the SSH server. If no authenticator has
	/// been configured (i.e. this method returns <c>null</c>), then client authentication requests based on this method
	/// will be rejected.
	/// </summary>
	/// <value>
	/// The <see cref="global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator"/> or <c>null</c>
	/// </value>
	global::SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator KeyboardInteractiveAuthenticator { get; set; }

	/// <summary>
	/// Retrieve the <c>HostBasedAuthenticator</c> to be used by the SSH server. If no authenticator has been configured
	/// (i.e. this method returns <c>null</c>), then client authentication requests based on this method will be
	/// rejected.
	/// </summary>
	/// <value>
	/// the <see cref="global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator"/> or <c>null</c>
	/// </value>
	global::SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator HostBasedAuthenticator { get; set; }

	/// <summary>
	/// A <see cref="global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider"/> if available, null as default
	/// </summary>
	/// <value>
	/// a <see cref="global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider"/> if available, null as default
	/// </value>
	global::SshdSharp.Common.Keyprovider.HostKeyCertificateProvider HostKeyCertificateProvider { get; set; }

	/// <summary>
	/// If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	/// the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	/// </summary>
	/// <param name="manager">The <see cref="ServerAuthenticationManager"/> - ignored if <c>null</c></param>
	/// <returns>
	/// The resolved <c>List</c> of <see cref="global::SshdSharp.Common.NamedFactory{T}"/> for the <see cref="UserAuth"/>s
	/// </returns>
	/// <seealso cref="ServerAuthenticationManager.ResolveUserAuthFactories"/>
	public static List<UserAuthFactory> ResolveUserAuthFactories(ServerAuthenticationManager manager) {
		if (manager == null) {
			return Collections.EmptyList<UserAuthFactory>();
		}
		else {
			return ServerAuthenticationManager.ResolveUserAuthFactories(manager, manager.UserAuthFactories);
		}
	}

	/// <summary>
	/// If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	/// the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	/// </summary>
	/// <param name="manager">The <see cref="ServerAuthenticationManager"/> - ignored if <c>null</c></param>
	/// <param name="userFactories">
	/// The currently available <see cref="UserAuth"/> factories - if not <c>null</c>/empty then they
	///                       are used as-is.
	/// </param>
	/// <returns>
	/// The resolved <c>List</c> of <see cref="global::SshdSharp.Common.NamedFactory{T}"/> for the <see cref="UserAuth"/>s
	/// </returns>
	public static List<UserAuthFactory> ResolveUserAuthFactories(ServerAuthenticationManager manager, List<UserAuthFactory> userFactories) {
		if (GenericUtils.Size(userFactories) > 0) {
			return userFactories;
			// use whatever the user decided
		}
		if (manager == null) {
			return Collections.EmptyList<UserAuthFactory>();
		}
		List<UserAuthFactory> factories = new ArrayList<UserAuthFactory>();
		if (manager.PasswordAuthenticator != null) {
			factories.Add(ServerAuthenticationManager.DefaultUserAuthPasswordFactory);
			factories.Add(ServerAuthenticationManager.DefaultUserAuthKbInteractiveFactory);
		}
		else if (manager.KeyboardInteractiveAuthenticator != null) {
			factories.Add(ServerAuthenticationManager.DefaultUserAuthKbInteractiveFactory);
		}
		if (manager.PublickeyAuthenticator != null) {
			factories.Add(ServerAuthenticationManager.DefaultUserAuthPublicKeyFactory);
		}
		return factories;
	}

	void global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ServerSession, UserAuth, UserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
