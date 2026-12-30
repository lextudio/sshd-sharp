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
namespace SshdSharp.Client.Config.Keys;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyIdentityProvider = SshdSharp.Common.Keyprovider.KeyIdentityProvider;
using NamedResource = SshdSharp.Common.NamedResource;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ClientIdentityLoader {
	internal sealed class ClientIdentityLoader_1 : ClientIdentityLoader {
		internal ClientIdentityLoader_1() {
		}

		public bool IsValidLocation(NamedResource location) {
			Path path = ToPath(location);
			return Files.Exists(path, IoUtils.EMPTY_LINK_OPTIONS);
		}

		public Iterable<KeyPair> LoadClientIdentities(SessionContext session, NamedResource location, FilePasswordProvider provider) {
			Path path = ToPath(location);
			PathResource resource = new PathResource(path);
			using (InputStream inputStream = resource.OpenInputStream())
			{
				return SecurityUtils.LoadKeyPairIdentities(session, resource, inputStream, provider);
			}
		}

		public override string ToString() {
			return "DEFAULT";
		}

		internal Path ToPath(NamedResource location) {
			Objects.RequireNonNull<NamedResource>(location, "No location provided");
			Path path = Paths.Get(ValidateUtils.HasContent(location.GetName(), "No location value for %s", location));
			path = path.ToAbsolutePath();
			path = path.Normalize();
			return path;
		}
	}

	/*
	 * <P>
	 * A default implementation that assumes a file location that <U>must</U> exist.
	 * </P>
	 *
	 * <P>
	 * <B>Note:</B> It calls
	 * {@link SecurityUtils#loadKeyPairIdentities(SessionContext, NamedResource, InputStream, FilePasswordProvider)}
	 * </P>
	 */
	public static readonly ClientIdentityLoader DEFAULT = new ClientIdentityLoader_1();

	/*
	 * @param  location    The identity key-pair location - the actual meaning (file, URL, etc.) depends on the
	 *                     implementation.
	 * @return             {@code true} if it represents a valid location - the actual meaning of the validity depends
	 *                     on the implementation
	 * @throws IOException If failed to validate the location
	 */
	bool IsValidLocation(NamedResource location);

	/*
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool).
	 * @param  location                 The identity key-pair location - the actual meaning (file, URL, etc.) depends on
	 *                                  the implementation.
	 * @param  provider                 The {@link FilePasswordProvider} to consult if the location contains an
	 *                                  encrypted identity
	 * @return                          The loaded {@link KeyPair} - {@code null} if location is empty and it is OK that
	 *                                  it does not exist
	 * @throws IOException              If failed to access / process the remote location
	 * @throws GeneralSecurityException If failed to convert the contents into a valid identity
	 */
	Iterable<KeyPair> LoadClientIdentities(SessionContext session, NamedResource location, FilePasswordProvider provider);

	/*
	 * Uses the provided {@link ClientIdentityLoader} to <U>lazy</U> load the keys locations
	 *
	 * @param  loader            The loader instance to use
	 * @param  locations         The locations to load - ignored if {@code null}/empty
	 * @param  passwordProvider  The {@link FilePasswordProvider} to use if any encrypted keys found
	 * @param  ignoreNonExisting Whether to ignore non existing locations as indicated by
	 *                           {@link #isValidLocation(NamedResource)}
	 * @return                   The {@link KeyIdentityProvider} wrapper
	 */
	public static KeyIdentityProvider AsKeyIdentityProvider<T0_>(ClientIdentityLoader loader, Collection<T0_> locations, FilePasswordProvider passwordProvider, bool ignoreNonExisting) where T0_ : class, NamedResource {
		return GenericUtils.IsEmpty(locations) ? KeyIdentityProvider.EMPTY_KEYS_PROVIDER : new LazyClientKeyIdentityProvider(loader, Collections.ListOf<NamedResource>(locations), passwordProvider, ignoreNonExisting);
	}
}
