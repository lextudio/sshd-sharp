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
using HostBasedAuthenticator = SshdSharp.Server.Auth.Hostbased.HostBasedAuthenticator;
using HostKeyCertificateProvider = SshdSharp.Common.Keyprovider.HostKeyCertificateProvider;
using KeyPairProviderHolder = SshdSharp.Common.Keyprovider.KeyPairProviderHolder;
using KeyboardInteractiveAuthenticator = SshdSharp.Server.Auth.Keyboard.KeyboardInteractiveAuthenticator;
using PasswordAuthenticator = SshdSharp.Server.Auth.Password.PasswordAuthenticator;
using PublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.PublickeyAuthenticator;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using UserAuth = SshdSharp.Server.Auth.UserAuth;
using UserAuthFactory = SshdSharp.Server.Auth.UserAuthFactory;
using UserAuthKeyboardInteractiveFactory = SshdSharp.Server.Auth.Keyboard.UserAuthKeyboardInteractiveFactory;
using UserAuthPasswordFactory = SshdSharp.Server.Auth.Password.UserAuthPasswordFactory;
using UserAuthPublicKeyFactory = SshdSharp.Server.Auth.Pubkey.UserAuthPublicKeyFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Holds providers and helpers related to the server side authentication process
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ServerAuthenticationManager : global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ServerSession, UserAuth, UserAuthFactory>, KeyPairProviderHolder {
	public static readonly UserAuthPublicKeyFactory DEFAULT_USER_AUTH_PUBLIC_KEY_FACTORY = UserAuthPublicKeyFactory.INSTANCE;

	public static readonly UserAuthPasswordFactory DEFAULT_USER_AUTH_PASSWORD_FACTORY = UserAuthPasswordFactory.INSTANCE;

	public static readonly UserAuthKeyboardInteractiveFactory DEFAULT_USER_AUTH_KB_INTERACTIVE_FACTORY = UserAuthKeyboardInteractiveFactory.INSTANCE;

	void SetUserAuthFactoriesNames(Collection<string> names) {
		BuiltinUserAuthFactories.ParseResult result = BuiltinUserAuthFactories.ParseFactoriesList(names);
		List<UserAuthFactory> factories = ValidateUtils.CheckNotNullAndNotEmpty<UserAuthFactory, List<UserAuthFactory>>(result.GetParsedFactories(), "No supported cipher factories: %s", names);
		Collection<string> unsupported = result.GetUnsupportedFactories();
		ValidateUtils.CheckTrue(GenericUtils.IsEmpty(unsupported), "Unsupported cipher factories found: %s", unsupported);
		SetUserAuthFactories(factories);
	}

	/*
	 * Retrieve the <code>PublickeyAuthenticator</code> to be used by SSH server. If no authenticator has been
	 * configured (i.e. this method returns {@code null}), then client authentication requests based on keys will be
	 * rejected.
	 *
	 * @return the {@link PublickeyAuthenticator} or {@code null}
	 */
	PublickeyAuthenticator GetPublickeyAuthenticator();

	void SetPasswordAuthenticator(PasswordAuthenticator passwordAuthenticator);

	/*
	 * Retrieve the <code>PasswordAuthenticator</code> to be used by the SSH server. If no authenticator has been
	 * configured (i.e. this method returns {@code null}), then client authentication requests based on passwords will
	 * be rejected.
	 *
	 * @return the {@link PasswordAuthenticator} or {@code null}
	 */
	PasswordAuthenticator GetPasswordAuthenticator();

	void SetPublickeyAuthenticator(PublickeyAuthenticator publickeyAuthenticator);

	/*
	 * Retrieve the <code>KeyboardInteractiveAuthenticator</code> to be used by the SSH server. If no authenticator has
	 * been configured (i.e. this method returns {@code null}), then client authentication requests based on this method
	 * will be rejected.
	 *
	 * @return The {@link KeyboardInteractiveAuthenticator} or {@code null}
	 */
	KeyboardInteractiveAuthenticator GetKeyboardInteractiveAuthenticator();

	void SetKeyboardInteractiveAuthenticator(KeyboardInteractiveAuthenticator interactiveAuthenticator);

	/*
	 * Retrieve the {@code HostBasedAuthenticator} to be used by the SSH server. If no authenticator has been configured
	 * (i.e. this method returns {@code null}), then client authentication requests based on this method will be
	 * rejected.
	 *
	 * @return the {@link HostBasedAuthenticator} or {@code null}
	 */
	HostBasedAuthenticator GetHostBasedAuthenticator();

	void SetHostBasedAuthenticator(HostBasedAuthenticator hostBasedAuthenticator);

	/*
	 * @return a {@link HostKeyCertificateProvider} if available, null as default
	 */
	HostKeyCertificateProvider GetHostKeyCertificateProvider();

	void SetHostKeyCertificateProvider(HostKeyCertificateProvider provider);

	/*
	 * If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	 * the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	 *
	 * @param  manager The {@link ServerAuthenticationManager} - ignored if {@code null}
	 * @return         The resolved {@link List} of {@link NamedFactory} for the {@link UserAuth}s
	 * @see            #resolveUserAuthFactories(ServerAuthenticationManager, List)
	 */
	public static List<UserAuthFactory> ResolveUserAuthFactories(ServerAuthenticationManager manager) {
		if (manager == null) {
			return Collections.EmptyList<UserAuthFactory>();
		}
		else {
			return ServerAuthenticationManager.ResolveUserAuthFactories(manager, manager.GetUserAuthFactories());
		}
	}

	/*
	 * If user authentication factories already set, then simply returns them. Otherwise, builds the factories list from
	 * the individual authenticators available for the manager - password public key, keyboard-interactive, GSS, etc...
	 *
	 * @param  manager       The {@link ServerAuthenticationManager} - ignored if {@code null}
	 * @param  userFactories The currently available {@link UserAuth} factories - if not {@code null}/empty then they
	 *                       are used as-is.
	 * @return               The resolved {@link List} of {@link NamedFactory} for the {@link UserAuth}s
	 */
	public static List<UserAuthFactory> ResolveUserAuthFactories(ServerAuthenticationManager manager, List<UserAuthFactory> userFactories) {
		if (GenericUtils.Size(userFactories) > 0) {
			return userFactories;
			// use whatever the user decided
		}
		if (manager == null) {
			return Collections.EmptyList<UserAuthFactory>();
		}
		List<UserAuthFactory> factories = new ArrayList<UserAuthFactory>();
		if (manager.GetPasswordAuthenticator() != null) {
			factories.Add(ServerAuthenticationManager.DEFAULT_USER_AUTH_PASSWORD_FACTORY);
			factories.Add(ServerAuthenticationManager.DEFAULT_USER_AUTH_KB_INTERACTIVE_FACTORY);
		}
		else if (manager.GetKeyboardInteractiveAuthenticator() != null) {
			factories.Add(ServerAuthenticationManager.DEFAULT_USER_AUTH_KB_INTERACTIVE_FACTORY);
		}
		if (manager.GetPublickeyAuthenticator() != null) {
			factories.Add(ServerAuthenticationManager.DEFAULT_USER_AUTH_PUBLIC_KEY_FACTORY);
		}
		return factories;
	}

	void global::SshdSharp.Common.Auth.UserAuthFactoriesManager<ServerSession, UserAuth, UserAuthFactory>.SetUserAuthFactoriesNames(Collection<string> a0) {
		SetUserAuthFactoriesNames(a0);
	}
}
