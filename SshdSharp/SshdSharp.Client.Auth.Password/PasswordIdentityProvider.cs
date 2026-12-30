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
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface PasswordIdentityProvider {
	internal sealed class PasswordIdentityProvider_1 : PasswordIdentityProvider {
		internal PasswordIdentityProvider_1() {
		}

		public Iterable<string> LoadPasswords(SessionContext session) {
			return Collections.EmptyList<string>();
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/*
	 * An empty implementation of {@link PasswordIdentityProvider} that returns an empty group of passwords.
	 */
	public static readonly PasswordIdentityProvider EMPTY_PASSWORDS_PROVIDER = new PasswordIdentityProvider_1();

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @return                          The currently available passwords - ignored if {@code null}
	 * @throws IOException              If failed to load the passwords
	 * @throws GeneralSecurityException If some security issue with the passwords
	 */
	Iterable<string> LoadPasswords(SessionContext session);

	/*
	 * Creates a &quot;unified&quot; {@link Iterator} of passwords out of 2 possible {@link PasswordIdentityProvider}
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @param  identities               The registered passwords
	 * @param  passwords                Extra available passwords
	 * @return                          The wrapping iterator
	 * @throws IOException              If failed to load the passwords
	 * @throws GeneralSecurityException If some security issue with the passwords
	 * @see                             #resolvePasswordIdentityProvider(SessionContext, PasswordIdentityProvider,
	 *                                  PasswordIdentityProvider)
	 */
	public static Iterator<string> IteratorOf(SessionContext session, PasswordIdentityProvider identities, PasswordIdentityProvider passwords) {
		return PasswordIdentityProvider.IteratorOf(session, PasswordIdentityProvider.ResolvePasswordIdentityProvider(session, identities, passwords));
	}

	/*
	 * Resolves a non-{@code null} iterator of the available passwords
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @param  provider                 The {@link PasswordIdentityProvider} - ignored if {@code null} (i.e., return an
	 *                                  empty iterator)
	 * @return                          A non-{@code null} iterator - which may be empty if no provider or no passwords
	 * @throws IOException              If failed to load the passwords
	 * @throws GeneralSecurityException If some security issue with the passwords
	 */
	public static Iterator<string> IteratorOf(SessionContext session, PasswordIdentityProvider provider) {
		return GenericUtils.IteratorOf<string>((provider == null) ? null : provider.LoadPasswords(session));
	}

	/*
	 * <P>
	 * Creates a &quot;unified&quot; {@link PasswordIdentityProvider} out of 2 possible ones as follows:
	 * </P>
	 * </BR>
	 * <UL>
	 * <LI>If both are {@code null} then return {@code null}.</LI>
	 * <LI>If either one is {@code null} then use the non-{@code null} one.</LI>
	 * <LI>If both are the same instance then use it.</U>
	 * <LI>Otherwise, returns a wrapper that groups both providers.</LI>
	 * </UL>
	 *
	 * @param  session    The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                    within a session context (e.g., offline tool).
	 * @param  identities The registered passwords
	 * @param  passwords  The extra available passwords
	 * @return            The resolved provider
	 * @see               #multiProvider(SessionContext, PasswordIdentityProvider...)
	 */
	public static PasswordIdentityProvider ResolvePasswordIdentityProvider(SessionContext session, PasswordIdentityProvider identities, PasswordIdentityProvider passwords) {
		if ((passwords == null) || (identities == passwords)) {
			return identities;
		}
		else if (identities == null) {
			return passwords;
		}
		else {
			return PasswordIdentityProvider.MultiProvider(session, identities, passwords);
		}
	}

	/*
	 * Wraps a group of {@link PasswordIdentityProvider} into a single one
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool).
	 * @param  providers The providers - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_PASSWORDS_PROVIDER}
	 * @return           The wrapping provider
	 * @see              #multiProvider(SessionContext, Collection)
	 */
	public static PasswordIdentityProvider MultiProvider(SessionContext session, params PasswordIdentityProvider[] providers) {
		return PasswordIdentityProvider.MultiProvider(session, GenericUtils.AsList<PasswordIdentityProvider>(providers));
	}

	/*
	 * Wraps a group of {@link PasswordIdentityProvider} into a single one
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool).
	 * @param  providers The providers - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_PASSWORDS_PROVIDER}
	 * @return           The wrapping provider
	 */
	public static PasswordIdentityProvider MultiProvider<T0_>(SessionContext session, Collection<T0_> providers) where T0_ : class, PasswordIdentityProvider {
		return GenericUtils.IsEmpty(providers) ? PasswordIdentityProvider.EMPTY_PASSWORDS_PROVIDER : PasswordIdentityProvider.WrapPasswords(PasswordIdentityProvider.IterableOf(session, providers));
	}

	/*
	 * Wraps a group of {@link PasswordIdentityProvider} into an {@link Iterable} of their combined passwords
	 *
	 * @param  session   The {@link SessionContext} for invoking this load command - may be {@code null} if not invoked
	 *                   within a session context (e.g., offline tool).
	 * @param  providers The providers - ignored if {@code null}/empty (i.e., returns an empty iterable instance)
	 * @return           The wrapping iterable
	 */
	public static Iterable<string> IterableOf<T0_>(SessionContext session, Collection<T0_> providers) where T0_ : class, PasswordIdentityProvider {
		Iterable<Supplier<Iterable<string>>> passwordSuppliers = GenericUtils.WrapIterable<PasswordIdentityProvider, Supplier<Iterable<string>>>(providers, new FunctionLambda<PasswordIdentityProvider, Supplier<Iterable<string>>>((p) => new SupplierLambda<Iterable<string>>(() => {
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

	/*
	 * Wraps a group of passwords into a {@link PasswordIdentityProvider}
	 *
	 * @param  passwords The passwords - ignored if {@code null}/empty (i.e., returns {@link #EMPTY_PASSWORDS_PROVIDER})
	 * @return           The provider wrapper
	 */
	public static PasswordIdentityProvider WrapPasswords(params string[] passwords) {
		return PasswordIdentityProvider.WrapPasswords(GenericUtils.AsList<string>(passwords));
	}

	/*
	 * Wraps a group of passwords into a {@link PasswordIdentityProvider}
	 *
	 * @param  passwords The passwords {@link Iterable} - ignored if {@code null} (i.e., returns
	 *                   {@link #EMPTY_PASSWORDS_PROVIDER})
	 * @return           The provider wrapper
	 */
	public static PasswordIdentityProvider WrapPasswords(Iterable<string> passwords) {
		return (passwords == null) ? PasswordIdentityProvider.EMPTY_PASSWORDS_PROVIDER : new PasswordIdentityProviderLambda((session) => passwords);
	}
}

public sealed class PasswordIdentityProviderLambda(System.Func<SessionContext, Iterable<string>> body) : PasswordIdentityProvider {
	public Iterable<string> LoadPasswords(SessionContext a0) {
		return body(a0);
	}
}
