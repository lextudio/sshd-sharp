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

/*
 * Loads {@link KeyPair}s from text resources
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface KeyPairResourceLoader {
	public const int MAX_CIPHER_NAME_LENGTH = 256;

	public const int MAX_KEY_TYPE_NAME_LENGTH = 256;

	public const int MAX_KEY_COMMENT_LENGTH = 1024;

	public const int MAX_PUBLIC_KEY_DATA_SIZE = 2 * Short.MAX_VALUE;

	public const int MAX_PRIVATE_KEY_DATA_SIZE = 4 * KeyPairResourceLoader.MAX_PUBLIC_KEY_DATA_SIZE;

	/*
	 * An empty loader that never fails but always returns an empty list
	 */
	public static readonly KeyPairResourceLoader EMPTY = new KeyPairResourceLoaderLambda((session, resourceKey, passwordProvider, lines) => Collections.EmptyList<KeyPair>());

	/*
	 * Loads private key data - <B>Note:</B> any non-ASCII characters are assumed to be UTF-8 encoded
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  path                     The private key file {@link Path}
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted data is expected
	 * @param  options                  The {@link OpenOption}-s to use to access the file data
	 * @return                          The extracted {@link KeyPair}s - may be {@code null}/empty if none. <B>Note:</B>
	 *                                  the resource loader may decide to skip unknown lines if more than one key pair
	 *                                  type is encoded in it
	 * @throws IOException              If failed to process the lines
	 * @throws GeneralSecurityException If failed to generate the keys from the parsed data
	 */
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
		using (BufferedReader br = new BufferedReader(Objects.RequireNonNull<Reader>(r, "No reader instance"), IoUtils.DEFAULT_COPY_SIZE))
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

	/*
	 * Loads key pairs from the given resource text lines
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  resourceKey              A hint as to the origin of the text lines
	 * @param  passwordProvider         The {@link FilePasswordProvider} to use in case the data is encrypted - may be
	 *                                  {@code null} if no encrypted data is expected
	 * @param  lines                    The {@link List} of lines as read from the resource
	 * @return                          The extracted {@link KeyPair}s - may be {@code null}/empty if none. <B>Note:</B>
	 *                                  the resource loader may decide to skip unknown lines if more than one key pair
	 *                                  type is encoded in it
	 * @throws IOException              If failed to process the lines
	 * @throws GeneralSecurityException If failed to generate the keys from the parsed data
	 */
	Collection<KeyPair> LoadKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, List<string> lines);
}

public sealed class KeyPairResourceLoaderLambda(System.Func<SessionContext, NamedResource, FilePasswordProvider, List<string>, Collection<KeyPair>> body) : KeyPairResourceLoader {
	public Collection<KeyPair> LoadKeyPairs(SessionContext a0, NamedResource a1, FilePasswordProvider a2, List<string> a3) {
		return body(a0, a1, a2, a3);
	}
}
