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
namespace SshdSharp.Common.Auth;

using Sharpen;
using CommonModuleProperties = SshdSharp.Common.CommonModuleProperties;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Represents a user authentication method
 *
 * @param  <S> The type of {@link SessionContext} being provided to the instance creator
 * @param  <M> The authentication method factory type
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface UserAuthMethodFactory<S, out M> : NamedResource where S : SessionContext where M : UserAuthInstance<S> {
	/*
	 * @param  session     The session for which authentication is required
	 * @return             The authenticator instance
	 * @throws IOException If failed to create the instance
	 */
	M CreateUserAuth(S session);
}

public static class UserAuthMethodFactory {
	/*
	 * Password authentication method name
	 */
	public const string PASSWORD = "password";

	/*
	 * Public key authentication method name
	 */
	public const string PUBLIC_KEY = "publickey";

	/*
	 * Keyboard interactive authentication method
	 */
	public const string KB_INTERACTIVE = "keyboard-interactive";

	/*
	 * Host-based authentication method
	 */
	public const string HOST_BASED = "hostbased";

	/*
	 * @param  <S>         The type of {@link SessionContext} being provided to the instance creator
	 * @param  <M>         The authentication method factory type
	 * @param  session     The session through which the request is being made
	 * @param  factories   The available factories
	 * @param  name        The requested factory name
	 * @return             The created authenticator instance - {@code null} if no matching factory
	 * @throws IOException If failed to create the instance
	 */
	public static M CreateUserAuth<S, M>(S session, Iterable<UserAuthMethodFactory<S, M>> factories, string name) where S : SessionContext where M : UserAuthInstance<S> {
		UserAuthMethodFactory<S, M> f = NamedResource.FindByName<UserAuthMethodFactory<S, M>>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.CreateUserAuth(session);
		}
		else {
			return default;
		}
	}

	/*
	 * According to <A HREF="https://tools.ietf.org/html/rfc4252#section-8">RFC 4252 - section 8</A>:
	 *
	 * <PRE>
	 *      Both the server and the client should check whether the underlying
	 *      transport layer provides confidentiality (i.e., if encryption is
	 *      being used).  If no confidentiality is provided ("none" cipher),
	 *      password authentication SHOULD be disabled.  If there is no
	 *      confidentiality or no MAC, password change SHOULD be disabled.
	 * </PRE>
	 *
	 * @param  session The {@link SessionContext} being used for authentication
	 * @return         {@code true} if the context is not {@code null} and the ciphers have been established to anything
	 *                 other than &quot;none&quot;.
	 * @see            CommonModuleProperties#ALLOW_INSECURE_AUTH
	 * @see            SessionContext#isSecureSessionTransport(SessionContext)
	 */
	public static bool IsSecureAuthenticationTransport(SessionContext session) {
		if (session == null) {
			return false;
		}
		bool allowInsecure = CommonModuleProperties.ALLOW_INSECURE_AUTH.GetRequired(session).Value;
		if (allowInsecure) {
			return true;
		}
		return SessionContext.IsSecureSessionTransport(session);
	}

	/*
	 * @param  session The {@link SessionContext} being used for authentication
	 * @return         {@code true} if the context is not {@code null} and the MAC(s) used to verify packet integrity
	 *                 have been established.
	 * @see            CommonModuleProperties#ALLOW_NON_INTEGRITY_AUTH
	 * @see            SessionContext#isDataIntegrityTransport(SessionContext)
	 */
	public static bool IsDataIntegrityAuthenticationTransport(SessionContext session) {
		if (session == null) {
			return false;
		}
		bool allowNonValidated = CommonModuleProperties.ALLOW_NON_INTEGRITY_AUTH.GetRequired(session).Value;
		if (allowNonValidated) {
			return true;
		}
		return SessionContext.IsDataIntegrityTransport(session);
	}
}
