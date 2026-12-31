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
namespace SshdSharp.Client.Auth.Password;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("PasswordIdentityProvider")]
public interface IPasswordIdentityProvider {
	internal sealed class PasswordIdentityProvider_1 : IPasswordIdentityProvider {
		internal PasswordIdentityProvider_1() {
		}

		public Iterable<string> LoadPasswords(ISessionContext session) {
			return Collections.EmptyList<string>();
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/// <summary>
	/// An empty implementation of <see cref="IPasswordIdentityProvider"/> that returns an empty group of passwords.
	/// </summary>
	[Sharpen.JavaName("EMPTY_PASSWORDS_PROVIDER")] public static readonly IPasswordIdentityProvider EmptyPasswordsProvider = new PasswordIdentityProvider_1();

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <returns>The currently available passwords - ignored if <c>null</c></returns>
	/// <exception cref="System.IO.IOException">If failed to load the passwords</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If some security issue with the passwords</remarks>
	Iterable<string> LoadPasswords(ISessionContext session);

	/// <summary>
	/// Creates a &quot;unified&quot; <c>Iterator</c> of passwords out of 2 possible <see cref="IPasswordIdentityProvider"/>
	/// </summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <param name="identities">The registered passwords</param>
	/// <param name="passwords">Extra available passwords</param>
	/// <returns>The wrapping iterator</returns>
	/// <exception cref="System.IO.IOException">If failed to load the passwords</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If some security issue with the passwords</remarks>
	public static Iterator<string> IteratorOf(ISessionContext session, IPasswordIdentityProvider identities, IPasswordIdentityProvider passwords) {
		return IPasswordIdentityProvider.IteratorOf(session, IPasswordIdentityProvider.ResolvePasswordIdentityProvider(session, identities, passwords));
	}

	/// <summary>Resolves a non-<c>null</c> iterator of the available passwords</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <param name="provider">
	/// The <see cref="IPasswordIdentityProvider"/> - ignored if <c>null</c> (i.e., return an
	///                                  empty iterator)
	/// </param>
	/// <returns>A non-<c>null</c> iterator - which may be empty if no provider or no passwords</returns>
	/// <exception cref="System.IO.IOException">If failed to load the passwords</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If some security issue with the passwords</remarks>
	public static Iterator<string> IteratorOf(ISessionContext session, IPasswordIdentityProvider provider) {
		return GenericUtils.IteratorOf<string>((provider == null) ? null : provider.LoadPasswords(session));
	}

	/// <summary>
	/// Creates a &quot;unified&quot; <see cref="IPasswordIdentityProvider"/> out of 2 possible ones as follows:
	/// </summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                    within a session context (e.g., offline tool).
	/// </param>
	/// <param name="identities">The registered passwords</param>
	/// <param name="passwords">The extra available passwords</param>
	/// <returns>The resolved provider</returns>
	/// <seealso cref="IPasswordIdentityProvider.MultiProvider"/>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>If both are <c>null</c> then return <c>null</c>.</description></item>
	/// <item><description>If either one is <c>null</c> then use the non-<c>null</c> one.</description></item>
	/// <item><description>If both are the same instance then use it.
	/// </description></item><item><description>Otherwise, returns a wrapper that groups both providers.</description></item>
	/// </list>
	/// </remarks>
	public static IPasswordIdentityProvider ResolvePasswordIdentityProvider(ISessionContext session, IPasswordIdentityProvider identities, IPasswordIdentityProvider passwords) {
		if ((passwords == null) || (identities == passwords)) {
			return identities;
		}
		else if (identities == null) {
			return passwords;
		}
		else {
			return IPasswordIdentityProvider.MultiProvider(session, identities, passwords);
		}
	}

	/// <summary>Wraps a group of <see cref="IPasswordIdentityProvider"/> into a single one</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool).
	/// </param>
	/// <param name="providers">
	/// The providers - ignored if <c>null</c>/empty (i.e., returns <see cref="IPasswordIdentityProvider.EmptyPasswordsProvider"/>
	/// </param>
	/// <returns>The wrapping provider</returns>
	/// <seealso cref="IPasswordIdentityProvider.MultiProvider"/>
	public static IPasswordIdentityProvider MultiProvider(ISessionContext session, params IPasswordIdentityProvider[] providers) {
		return IPasswordIdentityProvider.MultiProvider(session, GenericUtils.AsList<IPasswordIdentityProvider>(providers));
	}

	/// <summary>Wraps a group of <see cref="IPasswordIdentityProvider"/> into a single one</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool).
	/// </param>
	/// <param name="providers">
	/// The providers - ignored if <c>null</c>/empty (i.e., returns <see cref="IPasswordIdentityProvider.EmptyPasswordsProvider"/>
	/// </param>
	/// <returns>The wrapping provider</returns>
	public static IPasswordIdentityProvider MultiProvider<T0_>(ISessionContext session, Collection<T0_> providers) where T0_ : class, IPasswordIdentityProvider {
		return GenericUtils.IsEmpty(providers) ? IPasswordIdentityProvider.EmptyPasswordsProvider : IPasswordIdentityProvider.WrapPasswords(IPasswordIdentityProvider.IterableOf(session, providers));
	}

	/// <summary>
	/// Wraps a group of <see cref="IPasswordIdentityProvider"/> into an <c>Iterable</c> of their combined passwords
	/// </summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c> if not invoked
	///                   within a session context (e.g., offline tool).
	/// </param>
	/// <param name="providers">The providers - ignored if <c>null</c>/empty (i.e., returns an empty iterable instance)</param>
	/// <returns>The wrapping iterable</returns>
	public static Iterable<string> IterableOf<T0_>(ISessionContext session, Collection<T0_> providers) where T0_ : class, IPasswordIdentityProvider {
		Iterable<Supplier<Iterable<string>>> passwordSuppliers = GenericUtils.WrapIterable<IPasswordIdentityProvider, Supplier<Iterable<string>>>(providers, new FunctionLambda<IPasswordIdentityProvider, Supplier<Iterable<string>>>((p) => new SupplierLambda<Iterable<string>>(() => {
			try {
				return p.LoadPasswords(session);
			}
			catch (System.IO.IOException e) {
				throw new System.ArgumentException(Throwables.TextOf(e), e);
			}
			catch (GeneralSecurityException e) {
				throw new System.ArgumentException(Throwables.TextOf(e), e);
			}
		})));
		return GenericUtils.MultiIterableSuppliers<string>(passwordSuppliers);
	}

	/// <summary>Wraps a group of passwords into a <see cref="IPasswordIdentityProvider"/></summary>
	/// <param name="passwords">
	/// The passwords - ignored if <c>null</c>/empty (i.e., returns <see cref="IPasswordIdentityProvider.EmptyPasswordsProvider"/>)
	/// </param>
	/// <returns>The provider wrapper</returns>
	public static IPasswordIdentityProvider WrapPasswords(params string[] passwords) {
		return IPasswordIdentityProvider.WrapPasswords(GenericUtils.AsList<string>(passwords));
	}

	/// <summary>Wraps a group of passwords into a <see cref="IPasswordIdentityProvider"/></summary>
	/// <param name="passwords">
	/// The passwords <c>Iterable</c> - ignored if <c>null</c> (i.e., returns
	///                   <see cref="IPasswordIdentityProvider.EmptyPasswordsProvider"/>)
	/// </param>
	/// <returns>The provider wrapper</returns>
	public static IPasswordIdentityProvider WrapPasswords(Iterable<string> passwords) {
		return (passwords == null) ? IPasswordIdentityProvider.EmptyPasswordsProvider : new PasswordIdentityProviderLambda((session) => passwords);
	}
}

public sealed class PasswordIdentityProviderLambda(System.Func<ISessionContext, Iterable<string>> body) : IPasswordIdentityProvider {
	public Iterable<string> LoadPasswords(ISessionContext a0) {
		return body(a0);
	}
}
