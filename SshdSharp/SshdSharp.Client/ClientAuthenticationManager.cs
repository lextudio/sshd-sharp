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
using BuiltinUserAuthFactories = SshdSharp.Client.Auth.BuiltinUserAuthFactories;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAuthenticationIdentitiesProvider = SshdSharp.Client.Auth.IAuthenticationIdentitiesProvider;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IHostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.IHostBasedAuthenticationReporter;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using IKeyIdentityProviderHolder = SshdSharp.Common.Keyprovider.IKeyIdentityProviderHolder;
using IPasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.IPasswordAuthenticationReporter;
using IPasswordIdentityProvider = SshdSharp.Client.Auth.Password.IPasswordIdentityProvider;
using IPublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.IPublicKeyAuthenticationReporter;
using IServerKeyVerifier = SshdSharp.Client.Keyverifier.IServerKeyVerifier;
using IUserAuth = SshdSharp.Client.Auth.IUserAuth;
using IUserAuthFactory = SshdSharp.Client.Auth.IUserAuthFactory;
using IUserInteraction = SshdSharp.Client.Auth.Keyboard.IUserInteraction;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds information required for the client to perform authentication with the server</summary>
[Sharpen.JavaName("ClientAuthenticationManager")]
public interface IClientAuthenticationManager : global::SshdSharp.Common.Auth.IUserAuthFactoriesManager<IClientSession, IUserAuth, IUserAuthFactory>, IKeyIdentityProviderHolder {
	/// <summary>
	/// The <see cref="IAuthenticationIdentitiesProvider"/> to be used for attempting password or public key
	///         authentication
	/// </summary>
	/// <value>
	/// The <see cref="IAuthenticationIdentitiesProvider"/> to be used for attempting password or public key
	///         authentication
	/// </value>
	IAuthenticationIdentitiesProvider RegisteredIdentities { get; }

	/// <summary>Retrieve <see cref="IPasswordIdentityProvider"/> used to provide password candidates</summary>
	/// <value>
	/// The <see cref="IPasswordIdentityProvider"/> instance - ignored if <c>null</c> (i.e., no passwords available).
	/// </value>
	/// <seealso cref="IClientAuthenticationManager.AddPasswordIdentity"/>
	IPasswordIdentityProvider PasswordIdentityProvider { get; set; }

	/// <param name="password">
	/// Password to be added - may not be <c>null</c>/empty. Note: this password is in
	///                 addition to whatever passwords are available via the <see cref="IPasswordIdentityProvider"/> (if
	///                 any)
	/// </param>
	void AddPasswordIdentity(string password);

	/// <param name="password">The password to remove - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The removed password - same one that was added via <see cref="IClientAuthenticationManager.AddPasswordIdentity"/> - or
	///                  <c>null</c> if no match found
	/// </returns>
	string RemovePasswordIdentity(string password);

	/// <param name="key">
	/// The <c>KeyPair</c> to add - may not be <c>null</c> Note: this key is in addition to
	///            whatever keys are available via the <see cref="IKeyIdentityProvider"/> (if
	///            any)
	/// </param>
	void AddPublicKeyIdentity(KeyPair key);

	/// <param name="kp">The <c>KeyPair</c> to remove - ignored if <c>null</c></param>
	/// <returns>
	/// The removed <c>KeyPair</c> - same one that was added via <see cref="IClientAuthenticationManager.AddPublicKeyIdentity"/> - or
	///            <c>null</c> if no match found
	/// </returns>
	KeyPair RemovePublicKeyIdentity(KeyPair kp);

	/// <summary>
	/// Retrieve the server key verifier to be used to check the key when connecting to an SSH server.
	/// </summary>
	/// <value>the <see cref="IServerKeyVerifier"/> to use - never <c>null</c></value>
	IServerKeyVerifier ServerKeyVerifier { get; set; }

	/// <summary>
	/// A <see cref="IUserInteraction"/> object to communicate with the user (may be <c>null</c> to indicate that no
	///         such communication is allowed)
	/// </summary>
	/// <value>
	/// A <see cref="IUserInteraction"/> object to communicate with the user (may be <c>null</c> to indicate that no
	///         such communication is allowed)
	/// </value>
	IUserInteraction UserInteraction { get; set; }

	IPasswordAuthenticationReporter PasswordAuthenticationReporter { get; set; }

	IPublicKeyAuthenticationReporter PublicKeyAuthenticationReporter { get; set; }

	IHostBasedAuthenticationReporter HostBasedAuthenticationReporter { get; set; }

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<IUserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<IUserAuthFactory, List<IUserAuthFactory>>(result.ParsedFactories, "No supported user authentication factories: %s", names);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported user authentication factories found: %s", unsupported);
		UserAuthFactories = factories;
	}

	void global::SshdSharp.Common.Auth.IUserAuthFactoriesManager<IClientSession, IUserAuth, IUserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
