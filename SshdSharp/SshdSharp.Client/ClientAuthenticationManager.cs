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

/*
 * Holds information required for the client to perform authentication with the server
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientAuthenticationManager : global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ClientSession, UserAuth, UserAuthFactory>, KeyIdentityProviderHolder {
	/*
	 * @return The {@link AuthenticationIdentitiesProvider} to be used for attempting password or public key
	 *         authentication
	 */
	AuthenticationIdentitiesProvider RegisteredIdentities { get; }

	/*
	 * Retrieve {@link PasswordIdentityProvider} used to provide password candidates
	 *
	 * @return The {@link PasswordIdentityProvider} instance - ignored if {@code null} (i.e., no passwords available).
	 * @see    #addPasswordIdentity(String)
	 */
	global::SshdSharp.Client.Auth.Password.PasswordIdentityProvider PasswordIdentityProvider { get; set; }

	/*
	 * @param password Password to be added - may not be {@code null}/empty. <B>Note:</B> this password is <U>in
	 *                 addition</U> to whatever passwords are available via the {@link PasswordIdentityProvider} (if
	 *                 any)
	 */
	void AddPasswordIdentity(string password);

	/*
	 * @param  password The password to remove - ignored if {@code null}/empty
	 * @return          The removed password - same one that was added via {@link #addPasswordIdentity(String)} - or
	 *                  {@code null} if no match found
	 */
	string RemovePasswordIdentity(string password);

	/*
	 * @param key The {@link KeyPair} to add - may not be {@code null} <B>Note:</B> this key is <U>in addition</U> to
	 *            whatever keys are available via the {@link org.apache.sshd.common.keyprovider.KeyIdentityProvider} (if
	 *            any)
	 */
	void AddPublicKeyIdentity(KeyPair key);

	/*
	 * @param  kp The {@link KeyPair} to remove - ignored if {@code null}
	 * @return    The removed {@link KeyPair} - same one that was added via {@link #addPublicKeyIdentity(KeyPair)} - or
	 *            {@code null} if no match found
	 */
	KeyPair RemovePublicKeyIdentity(KeyPair kp);

	/*
	 * Retrieve the server key verifier to be used to check the key when connecting to an SSH server.
	 *
	 * @return the {@link ServerKeyVerifier} to use - never {@code null}
	 */
	global::SshdSharp.Client.Keyverifier.ServerKeyVerifier ServerKeyVerifier { get; set; }

	/*
	 * @return A {@link UserInteraction} object to communicate with the user (may be {@code null} to indicate that no
	 *         such communication is allowed)
	 */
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
