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
namespace SshdSharp.Common.Config.Keys.Loader;

using Sharpen;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using PathResource = SshdSharp.Common.Util.Io.Resource.PathResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using URLResource = SshdSharp.Common.Util.Io.Resource.URLResource;

/// <summary>Loads <c>KeyPair</c>s from text resources</summary>
public interface KeyPairResourceLoader {
	[Sharpen.JavaName("MAX_CIPHER_NAME_LENGTH")] public const int MaxCipherNameLength = 256;

	[Sharpen.JavaName("MAX_KEY_TYPE_NAME_LENGTH")] public const int MaxKeyTypeNameLength = 256;

	[Sharpen.JavaName("MAX_KEY_COMMENT_LENGTH")] public const int MaxKeyCommentLength = 1024;

	[Sharpen.JavaName("MAX_PUBLIC_KEY_DATA_SIZE")] public const int MaxPublicKeyDataSize = 2 * Short.MAX_VALUE;

	[Sharpen.JavaName("MAX_PRIVATE_KEY_DATA_SIZE")] public const int MaxPrivateKeyDataSize = 4 * KeyPairResourceLoader.MaxPublicKeyDataSize;

	/// <summary>An empty loader that never fails but always returns an empty list</summary>
	[Sharpen.JavaName("EMPTY")] public static readonly KeyPairResourceLoader Empty = new KeyPairResourceLoaderLambda((session, resourceKey, passwordProvider, lines) => Collections.EmptyList<KeyPair>());

	/// <summary>Loads private key data - Note: any non-ASCII characters are assumed to be UTF-8 encoded</summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="path">The private key file <c>Path</c></param>
	/// <param name="passwordProvider">
	/// The <see cref="FilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted data is expected
	/// </param>
	/// <param name="options">The <c>OpenOption</c>-s to use to access the file data</param>
	/// <returns>
	/// The extracted <c>KeyPair</c>s - may be <c>null</c>/empty if none. Note:
	///                                  the resource loader may decide to skip unknown lines if more than one key pair
	///                                  type is encoded in it
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to process the lines</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys from the parsed data</remarks>
	Collection<KeyPair> LoadKeyPairs(SessionContext session, Path path, FilePasswordProvider passwordProvider, params OpenOption[] options) {
		return LoadKeyPairs(session, path, passwordProvider, StandardCharsets.UTF_8, options);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, Path path, FilePasswordProvider passwordProvider, Charset cs, params OpenOption[] options) {
		return LoadKeyPairs(session, new PathResource(path, options), passwordProvider, cs);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, URL url, FilePasswordProvider passwordProvider) {
		return LoadKeyPairs(session, url, passwordProvider, StandardCharsets.UTF_8);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, URL url, FilePasswordProvider passwordProvider, Charset cs) {
		return LoadKeyPairs(session, new URLResource(url), passwordProvider, cs);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, global::SshdSharp.Common.Util.Io.Resource.IoResource<object> resource, FilePasswordProvider passwordProvider) {
		return LoadKeyPairs(session, resource, passwordProvider, StandardCharsets.UTF_8);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, global::SshdSharp.Common.Util.Io.Resource.IoResource<object> resource, FilePasswordProvider passwordProvider, Charset cs) {
		using (InputStream stream = Objects.RequireNonNull<global::SshdSharp.Common.Util.Io.Resource.IoResource<object>>(resource, "No resource data").OpenInputStream())
		{
			return LoadKeyPairs(session, resource, passwordProvider, stream, cs);
		}
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, string data) {
		using (Reader reader = new StringReader((data == null) ? "" : data))
		{
			return LoadKeyPairs(session, resourceKey, passwordProvider, reader);
		}
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, InputStream stream) {
		return LoadKeyPairs(session, resourceKey, passwordProvider, stream, StandardCharsets.UTF_8);
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, InputStream stream, Charset cs) {
		using (Reader reader = new InputStreamReader(Objects.RequireNonNull<InputStream>(stream, "No stream instance"), Objects.RequireNonNull<Charset>(cs, "No charset")))
		{
			return LoadKeyPairs(session, resourceKey, passwordProvider, reader);
		}
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, Reader r) {
		using (BufferedReader br = new BufferedReader(Objects.RequireNonNull<Reader>(r, "No reader instance"), IoUtils.DefaultCopySize))
		{
			return LoadKeyPairs(session, resourceKey, passwordProvider, br);
		}
	}

	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, BufferedReader r) {
		List<string> lines = IoUtils.ReadAllLines(r);
		try {
			return LoadKeyPairs(session, resourceKey, passwordProvider, lines);
		}
		finally {
			lines.Clear();
			// clean up sensitive data a.s.a.p.
		}
	}

	/// <summary>Loads key pairs from the given resource text lines</summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="resourceKey">A hint as to the origin of the text lines</param>
	/// <param name="passwordProvider">
	/// The <see cref="FilePasswordProvider"/> to use in case the data is encrypted - may be
	///                                  <c>null</c> if no encrypted data is expected
	/// </param>
	/// <param name="lines">The <c>List</c> of lines as read from the resource</param>
	/// <returns>
	/// The extracted <c>KeyPair</c>s - may be <c>null</c>/empty if none. Note:
	///                                  the resource loader may decide to skip unknown lines if more than one key pair
	///                                  type is encoded in it
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to process the lines</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys from the parsed data</remarks>
	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines);
}

public sealed class KeyPairResourceLoaderLambda(System.Func<SessionContext, NamedResource, FilePasswordProvider, List<string>, Collection<KeyPair>> body) : KeyPairResourceLoader {
	public Collection<KeyPair> LoadKeyPairs(SessionContext a0, NamedResource a1, FilePasswordProvider a2, List<string> a3) {
		return body(a0, a1, a2, a3);
	}
}
