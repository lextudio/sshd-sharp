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
using AuthenticationIdentitiesProvider = SshdSharp.Client.Auth.AuthenticationIdentitiesProvider;
using BuiltinUserAuthFactories = SshdSharp.Client.Auth.BuiltinUserAuthFactories;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyIdentityProviderHolder = SshdSharp.Common.Keyprovider.KeyIdentityProviderHolder;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Holds information required for the client to perform authentication with the server</summary>
public interface ClientAuthenticationManager : global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ClientSession, UserAuth, UserAuthFactory>, KeyIdentityProviderHolder {
	/// <summary>
	/// The <see cref="AuthenticationIdentitiesProvider"/> to be used for attempting password or public key
	///         authentication
	/// </summary>
	/// <value>
	/// The <see cref="AuthenticationIdentitiesProvider"/> to be used for attempting password or public key
	///         authentication
	/// </value>
	AuthenticationIdentitiesProvider RegisteredIdentities { get; }

	/// <summary>
	/// Retrieve <see cref="global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider"/> used to provide password candidates
	/// </summary>
	/// <value>
	/// The <see cref="global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider"/> instance - ignored if <c>null</c> (i.e., no passwords available).
	/// </value>
	/// <seealso cref="ClientAuthenticationManager.AddPasswordIdentity"/>
	global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider PasswordIdentityProvider { get; set; }

	/// <param name="password">
	/// Password to be added - may not be <c>null</c>/empty. Note: this password is in
	///                 addition to whatever passwords are available via the <see cref="global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider"/> (if
	///                 any)
	/// </param>
	void AddPasswordIdentity(string password);

	/// <param name="password">The password to remove - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The removed password - same one that was added via <see cref="ClientAuthenticationManager.AddPasswordIdentity"/> - or
	///                  <c>null</c> if no match found
	/// </returns>
	string RemovePasswordIdentity(string password);

	/// <param name="key">
	/// The <c>KeyPair</c> to add - may not be <c>null</c> Note: this key is in addition to
	///            whatever keys are available via the <see cref="global::SshdSharp.Common.Keyprovider.KeyIdentityProvider"/> (if
	///            any)
	/// </param>
	void AddPublicKeyIdentity(KeyPair key);

	/// <param name="kp">The <c>KeyPair</c> to remove - ignored if <c>null</c></param>
	/// <returns>
	/// The removed <c>KeyPair</c> - same one that was added via <see cref="ClientAuthenticationManager.AddPublicKeyIdentity"/> - or
	///            <c>null</c> if no match found
	/// </returns>
	KeyPair RemovePublicKeyIdentity(KeyPair kp);

	/// <summary>
	/// Retrieve the server key verifier to be used to check the key when connecting to an SSH server.
	/// </summary>
	/// <value>
	/// the <see cref="global::SshdSharp.Client.Keyverifier.ServerKeyVerifier"/> to use - never <c>null</c>
	/// </value>
	global::SshdSharp.Client.Keyverifier.ServerKeyVerifier ServerKeyVerifier { get; set; }

	/// <summary>
	/// A <see cref="global::SshdSharp.Client.Auth.Keyboard.UserInteraction"/> object to communicate with the user (may be <c>null</c> to indicate that no
	///         such communication is allowed)
	/// </summary>
	/// <value>
	/// A <see cref="global::SshdSharp.Client.Auth.Keyboard.UserInteraction"/> object to communicate with the user (may be <c>null</c> to indicate that no
	///         such communication is allowed)
	/// </value>
	global::SshdSharp.Client.Auth.Keyboard.UserInteraction UserInteraction { get; set; }

	global::SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter PasswordAuthenticationReporter { get; set; }

	global::SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter PublicKeyAuthenticationReporter { get; set; }

	global::SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter HostBasedAuthenticationReporter { get; set; }

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<UserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(result.ParsedFactories, "No supported user authentication factories: %s", names);
		Collection<string> unsupported = result.UnsupportedFactories;
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported user authentication factories found: %s", unsupported);
		UserAuthFactories = factories;
	}

	void global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ClientSession, UserAuth, UserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
