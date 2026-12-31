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
namespace SshdSharp.Server.Auth.Pubkey;

using Sharpen;
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using IPublicKeyEntryResolver = SshdSharp.Common.Config.Keys.IPublicKeyEntryResolver;
using IServerSession = SshdSharp.Server.Session.IServerSession;

/// <summary>
/// The <c>PublickeyAuthenticator</c> is used on the server side to authenticate user public keys.
/// </summary>
[Sharpen.JavaName("PublickeyAuthenticator")]
public interface IPublickeyAuthenticator {
	/// <summary>
	/// Checks whether the given <c>PublicKey</c> is allowed to be used for authenticating user "username" in a session.
	/// </summary>
	/// <param name="username">the username</param>
	/// <param name="key">the key</param>
	/// <param name="session">the server session</param>
	/// <returns><c>true</c> if the key may be used; <c>false</c> otherwise</returns>
	/// <remarks>
	/// Note that the <c>key</c> may be a <see cref="IOpenSshCertificate"/>. A typical
	/// implementation for a certificate would check that the certificate's CA key is known to be trusted as a
	/// certificate authority, and that the given user name is listed in the certificate's principals.
	/// </remarks>
	bool Authenticate(string username, PublicKey key, IServerSession session);

	/// <param name="id">
	/// Some kind of mnemonic identifier for the authenticator - used also in
	///                                  <c>toString()</c>
	/// </param>
	/// <param name="session">
	/// The <see cref="IServerSession"/> that triggered this call - may be <c>null</c> if
	///                                  invoked by offline tool (e.g., unit test) or session context unknown to caller.
	/// </param>
	/// <param name="entries">The entries to parse - ignored if <c>null</c>/empty</param>
	/// <param name="fallbackResolver">The public key resolver to use if none of the default registered ones works</param>
	/// <returns>A wrapper with all the parsed keys</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the keys data</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to generate the relevant keys from the parsed data
	/// </remarks>
	public static IPublickeyAuthenticator FromAuthorizedEntries<T0_>(object id, IServerSession session, Collection<T0_> entries, IPublicKeyEntryResolver fallbackResolver) where T0_ : AuthorizedKeyEntry {
		if (GenericUtils.IsEmpty(entries)) {
			return RejectAllPublickeyAuthenticator.Instance;
		}
		else {
			return new AuthorizedKeyEntriesPublickeyAuthenticator(id, session, Collections.ListOf<AuthorizedKeyEntry>(entries), fallbackResolver);
		}
	}
}

public sealed class PublickeyAuthenticatorLambda(System.Func<string, PublicKey, IServerSession, bool> body) : IPublickeyAuthenticator {
	public bool Authenticate(string a0, PublicKey a1, IServerSession a2) {
		return body(a0, a1, a2);
	}
}
