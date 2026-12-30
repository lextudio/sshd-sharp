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
using HostBasedAuthenticationReporter = SshdSharp.Client.Auth.Hostbased.HostBasedAuthenticationReporter;
using KeyIdentityProviderHolder = SshdSharp.Common.Keyprovider.KeyIdentityProviderHolder;
using PasswordAuthenticationReporter = SshdSharp.Client.Auth.Password.PasswordAuthenticationReporter;
using PasswordIdentityProvider = SshdSharp.Client.Auth.Password.PasswordIdentityProvider;
using PublicKeyAuthenticationReporter = SshdSharp.Client.Auth.Pubkey.PublicKeyAuthenticationReporter;
using ServerKeyVerifier = SshdSharp.Client.Keyverifier.ServerKeyVerifier;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Client.Auth.UserAuthFactory;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;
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
	AuthenticationIdentitiesProvider GetRegisteredIdentities();

	/*
	 * Retrieve {@link PasswordIdentityProvider} used to provide password candidates
	 *
	 * @return The {@link PasswordIdentityProvider} instance - ignored if {@code null} (i.e., no passwords available).
	 * @see    #addPasswordIdentity(String)
	 */
	PasswordIdentityProvider GetPasswordIdentityProvider();

	void SetPasswordIdentityProvider(PasswordIdentityProvider provider);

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
	ServerKeyVerifier GetServerKeyVerifier();

	void SetServerKeyVerifier(ServerKeyVerifier serverKeyVerifier);

	/*
	 * @return A {@link UserInteraction} object to communicate with the user (may be {@code null} to indicate that no
	 *         such communication is allowed)
	 */
	UserInteraction GetUserInteraction();

	void SetUserInteraction(UserInteraction userInteraction);

	PasswordAuthenticationReporter GetPasswordAuthenticationReporter();

	void SetPasswordAuthenticationReporter(PasswordAuthenticationReporter reporter);

	PublicKeyAuthenticationReporter GetPublicKeyAuthenticationReporter();

	void SetPublicKeyAuthenticationReporter(PublicKeyAuthenticationReporter reporter);

	HostBasedAuthenticationReporter GetHostBasedAuthenticationReporter();

	void SetHostBasedAuthenticationReporter(HostBasedAuthenticationReporter reporter);

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<UserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(result.GetParsedFactories(), "No supported user authentication factories: %s", names);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported user authentication factories found: %s", unsupported);
		SetUserAuthFactories(factories);
	}

	void global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ClientSession, UserAuth, UserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
