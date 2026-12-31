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
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>Represents a user authentication method</summary>
/// <typeparam name="S">The type of <see cref="ISessionContext"/> being provided to the instance creator</typeparam>
/// <typeparam name="M">The authentication method factory type</typeparam>
[Sharpen.JavaName("UserAuthMethodFactory")]
public interface IUserAuthMethodFactory<S, out M> : INamedResource where S : ISessionContext where M : IUserAuthInstance<S> {
	/// <param name="session">The session for which authentication is required</param>
	/// <returns>The authenticator instance</returns>
	/// <exception cref="System.IO.IOException">If failed to create the instance</exception>
	M CreateUserAuth(S session);
}

public static class IUserAuthMethodFactory {
	/// <summary>Password authentication method name</summary>
	[Sharpen.JavaName("PASSWORD")] public const string Password = "password";

	/// <summary>Public key authentication method name</summary>
	[Sharpen.JavaName("PUBLIC_KEY")] public const string PublicKey = "publickey";

	/// <summary>Keyboard interactive authentication method</summary>
	[Sharpen.JavaName("KB_INTERACTIVE")] public const string KbInteractive = "keyboard-interactive";

	/// <summary>Host-based authentication method</summary>
	[Sharpen.JavaName("HOST_BASED")] public const string HostBased = "hostbased";

	/// <typeparam name="S">The type of <see cref="ISessionContext"/> being provided to the instance creator</typeparam>
	/// <typeparam name="M">The authentication method factory type</typeparam>
	/// <param name="session">The session through which the request is being made</param>
	/// <param name="factories">The available factories</param>
	/// <param name="name">The requested factory name</param>
	/// <returns>The created authenticator instance - <c>null</c> if no matching factory</returns>
	/// <exception cref="System.IO.IOException">If failed to create the instance</exception>
	public static M CreateUserAuth<S, M>(S session, Iterable<IUserAuthMethodFactory<S, M>> factories, string name) where S : ISessionContext where M : IUserAuthInstance<S> {
		IUserAuthMethodFactory<S, M> f = INamedResource.FindByName<IUserAuthMethodFactory<S, M>>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.CreateUserAuth(session);
		}
		else {
			return default;
		}
	}

	/// <summary>According to RFC 4252 - section 8:</summary>
	/// <param name="session">The <see cref="ISessionContext"/> being used for authentication</param>
	/// <returns>
	/// <c>true</c> if the context is not <c>null</c> and the ciphers have been established to anything
	///                 other than &quot;none&quot;.
	/// </returns>
	/// <seealso cref="CommonModuleProperties.AllowInsecureAuth"/>
	/// <seealso cref="ISessionContext.IsSecureSessionTransport"/>
	/// <remarks>
	/// <code>
	///      Both the server and the client should check whether the underlying
	///      transport layer provides confidentiality (i.e., if encryption is
	///      being used).  If no confidentiality is provided ("none" cipher),
	///      password authentication SHOULD be disabled.  If there is no
	///      confidentiality or no MAC, password change SHOULD be disabled.
	/// </code>
	/// </remarks>
	public static bool IsSecureAuthenticationTransport(ISessionContext session) {
		if (session == null) {
			return false;
		}
		bool allowInsecure = CommonModuleProperties.AllowInsecureAuth.GetRequired(session).Value;
		if (allowInsecure) {
			return true;
		}
		return ISessionContext.IsSecureSessionTransport(session);
	}

	/// <param name="session">The <see cref="ISessionContext"/> being used for authentication</param>
	/// <returns>
	/// <c>true</c> if the context is not <c>null</c> and the MAC(s) used to verify packet integrity
	///                 have been established.
	/// </returns>
	/// <seealso cref="CommonModuleProperties.AllowNonIntegrityAuth"/>
	/// <seealso cref="ISessionContext.IsDataIntegrityTransport"/>
	public static bool IsDataIntegrityAuthenticationTransport(ISessionContext session) {
		if (session == null) {
			return false;
		}
		bool allowNonValidated = CommonModuleProperties.AllowNonIntegrityAuth.GetRequired(session).Value;
		if (allowNonValidated) {
			return true;
		}
		return ISessionContext.IsDataIntegrityTransport(session);
	}
}
