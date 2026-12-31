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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyIdentityProvider = SshdSharp.Common.Keyprovider.IKeyIdentityProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

[Sharpen.JavaName("ClientIdentityLoader")]
public interface IClientIdentityLoader {
	internal sealed class ClientIdentityLoader_1 : IClientIdentityLoader {
		internal ClientIdentityLoader_1() {
		}

		public bool IsValidLocation(INamedResource location) {
			Path path = ToPath(location);
			return Files.Exists(path, IoUtils.EmptyLinkOptions);
		}

		public Iterable<KeyPair> LoadClientIdentities(ISessionContext session, INamedResource location, IFilePasswordProvider provider) {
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

		internal Path ToPath(INamedResource location) {
			Objects.RequireNonNull<INamedResource>(location, "No location provided");
			Path path = Paths.Get(ValidateUtils.HasContent(location.Name, "No location value for %s", location));
			path = path.ToAbsolutePath();
			path = path.Normalize();
			return path;
		}
	}

	/// <summary>A default implementation that assumes a file location that must exist.</summary>
	/// <remarks>
	/// Note: It calls
	/// <see cref="SecurityUtils.LoadKeyPairIdentities"/>
	/// </remarks>
	[Sharpen.JavaName("DEFAULT")] public static readonly IClientIdentityLoader Default = new ClientIdentityLoader_1();

	/// <param name="location">
	/// The identity key-pair location - the actual meaning (file, URL, etc.) depends on the
	///                     implementation.
	/// </param>
	/// <returns>
	/// <c>true</c> if it represents a valid location - the actual meaning of the validity depends
	///                     on the implementation
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to validate the location</exception>
	bool IsValidLocation(INamedResource location);

	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool).
	/// </param>
	/// <param name="location">
	/// The identity key-pair location - the actual meaning (file, URL, etc.) depends on
	///                                  the implementation.
	/// </param>
	/// <param name="provider">
	/// The <see cref="IFilePasswordProvider"/> to consult if the location contains an
	///                                  encrypted identity
	/// </param>
	/// <returns>
	/// The loaded <c>KeyPair</c> - <c>null</c> if location is empty and it is OK that
	///                                  it does not exist
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access / process the remote location</exception>
	/// <remarks>
	/// Throws <c>GeneralSecurityException</c> If failed to convert the contents into a valid identity
	/// </remarks>
	Iterable<KeyPair> LoadClientIdentities(ISessionContext session, INamedResource location, IFilePasswordProvider provider);

	/// <summary>Uses the provided <see cref="IClientIdentityLoader"/> to lazy load the keys locations</summary>
	/// <param name="loader">The loader instance to use</param>
	/// <param name="locations">The locations to load - ignored if <c>null</c>/empty</param>
	/// <param name="passwordProvider">The <see cref="IFilePasswordProvider"/> to use if any encrypted keys found</param>
	/// <param name="ignoreNonExisting">
	/// Whether to ignore non existing locations as indicated by
	///                           <see cref="IClientIdentityLoader.IsValidLocation"/>
	/// </param>
	/// <returns>The <see cref="IKeyIdentityProvider"/> wrapper</returns>
	public static IKeyIdentityProvider AsKeyIdentityProvider<T0_>(IClientIdentityLoader loader, Collection<T0_> locations, IFilePasswordProvider passwordProvider, bool ignoreNonExisting) where T0_ : class, INamedResource {
		return GenericUtils.IsEmpty(locations) ? IKeyIdentityProvider.EmptyKeysProvider : new LazyClientKeyIdentityProvider(loader, Collections.ListOf<INamedResource>(locations), passwordProvider, ignoreNonExisting);
	}
}
