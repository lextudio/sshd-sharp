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
using BuiltinIdentities = SshdSharp.Common.Config.Keys.BuiltinIdentities;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IdentityUtils = SshdSharp.Common.Config.Keys.IdentityUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Provides keys loading capability from the user's keys folder - e.g., {@code id_rsa}
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    org.apache.sshd.common.util.security.SecurityUtils#getKeyPairResourceParser()
 */
public sealed class ClientIdentity {
	public const string ID_FILE_PREFIX = "id_";

	public const string ID_FILE_SUFFIX = "";

	public static readonly Function<string, string> ID_GENERATOR = new FunctionLambda<string, string>((a0_) => GetIdentityFileName(a0_));

	private ClientIdentity() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * @param  name The file name - ignored if {@code null}/empty
	 * @return      The identity type - {@code null} if cannot determine it - e.g., does not start with the
	 *              {@link #ID_FILE_PREFIX}
	 */
	public static string GetIdentityType(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name)) || (name.Length <= ID_FILE_PREFIX.Length) || (!name.StartsWithOrdinal(ID_FILE_PREFIX))) {
			return null;
		}
		else {
			return name.Substring(ID_FILE_PREFIX.Length);
		}
	}

	public static string GetIdentityFileName(NamedResource r) {
		return GetIdentityFileName((r == null) ? null : r.GetName());
	}

	/*
	 * @param  type The identity type - e.g., {@code rsa} - ignored if {@code null}/empty
	 * @return      The matching file name for the identity - {@code null} if no name
	 * @see         #ID_FILE_PREFIX
	 * @see         #ID_FILE_SUFFIX
	 * @see         IdentityUtils#getIdentityFileName(String, String, String)
	 */
	public static string GetIdentityFileName(string type) {
		return IdentityUtils.GetIdentityFileName(ID_FILE_PREFIX, type, ID_FILE_SUFFIX);
	}

	/*
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          A {@link KeyPair} for the identities - {@code null} if no identities available
	 *                                  (e.g., after filtering unsupported ones or strict permissions)
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             PublicKeyEntry#getDefaultKeysFolderPath()
	 * @see                             #loadDefaultIdentities(Path, boolean, FilePasswordProvider, LinkOption...)
	 */
	public static KeyPairProvider LoadDefaultKeyPairProvider(bool strict, bool supportedOnly, FilePasswordProvider provider, params LinkOption[] options) {
		return LoadDefaultKeyPairProvider(PublicKeyEntry.GetDefaultKeysFolderPath(), strict, supportedOnly, provider, options);
	}

	/*
	 * @param  dir                      The folder to scan for the built-in identities
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          A {@link KeyPair} for the identities - {@code null} if no identities available
	 *                                  (e.g., after filtering unsupported ones or strict permissions)
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             #loadDefaultIdentities(Path, boolean, FilePasswordProvider, LinkOption...)
	 * @see                             IdentityUtils#createKeyPairProvider(Map, boolean)
	 */
	public static KeyPairProvider LoadDefaultKeyPairProvider(Path dir, bool strict, bool supportedOnly, FilePasswordProvider provider, params LinkOption[] options) {
		Map<string, KeyPair> ids = LoadDefaultIdentities(dir, strict, provider, options);
		return IdentityUtils.CreateKeyPairProvider(ids, supportedOnly);
	}

	/*
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          A {@link Map} of the found files where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link KeyPair} of the identity
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             PublicKeyEntry#getDefaultKeysFolderPath()
	 * @see                             #loadDefaultIdentities(Path, boolean, FilePasswordProvider, LinkOption...)
	 */
	public static Map<string, KeyPair> LoadDefaultIdentities(bool strict, FilePasswordProvider provider, params LinkOption[] options) {
		return LoadDefaultIdentities(PublicKeyEntry.GetDefaultKeysFolderPath(), strict, provider, options);
	}

	/*
	 * @param  dir                      The folder to scan for the built-in identities
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          A {@link Map} of the found files where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link KeyPair} of the identity
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             BuiltinIdentities
	 */
	public static Map<string, KeyPair> LoadDefaultIdentities(Path dir, bool strict, FilePasswordProvider provider, params LinkOption[] options) {
		return LoadIdentities(null, dir, strict, BuiltinIdentities.NAMES, ID_GENERATOR, provider, options);
	}

	/*
	 * Scans a folder and loads all available identity files
	 *
	 * @param  session                  The {@link SessionContext} for invoking this load command - may be {@code null}
	 *                                  if not invoked within a session context (e.g., offline tool or session unknown).
	 * @param  dir                      The {@link Path} of the folder to scan - ignored if not exists
	 * @param  strict                   If {@code true} then files that do not have the required access rights are
	 *                                  excluded from consideration
	 * @param  types                    The identity types - ignored if {@code null}/empty
	 * @param  idGenerator              A {@link Function} to derive the file name holding the specified type
	 * @param  provider                 A {@link FilePasswordProvider} - may be {@code null} if the loaded keys are
	 *                                  <U>guaranteed</U> not to be encrypted. The argument to
	 *                                  {@code FilePasswordProvider#getPassword} is the path of the file whose key is to
	 *                                  be loaded
	 * @param  options                  The {@link LinkOption}s to apply when checking for existence
	 * @return                          A {@link Map} of the found files where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link KeyPair} of the identity
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 */
	public static Map<string, KeyPair> LoadIdentities(SessionContext session, Path dir, bool strict, Collection<string> types, Function<string, string> idGenerator, FilePasswordProvider provider, params LinkOption[] options) {
		Map<string, Path> paths = ScanIdentitiesFolder(dir, strict, types, idGenerator, options);
		return IdentityUtils.LoadIdentities(session, paths, provider, IoUtils.EMPTY_OPEN_OPTIONS);
	}

	/*
	 * Scans a folder for possible identity files
	 *
	 * @param  dir         The {@link Path} of the folder to scan - ignored if not exists
	 * @param  strict      If {@code true} then files that do not have the required access rights are excluded from
	 *                     consideration
	 * @param  types       The identity types - ignored if {@code null}/empty
	 * @param  idGenerator A {@link Function} to derive the file name holding the specified type
	 * @param  options     The {@link LinkOption}s to apply when checking for existence
	 * @return             A {@link Map} of the found files where key=identity type (case <U>insensitive</U>), value=the
	 *                     {@link Path} of the file holding the key
	 * @throws IOException If failed to access the file system
	 * @see                KeyUtils#validateStrictKeyFilePermissions(Path, LinkOption...)
	 */
	public static Map<string, Path> ScanIdentitiesFolder(Path dir, bool strict, Collection<string> types, Function<string, string> idGenerator, params LinkOption[] options) {
		if (GenericUtils.IsEmpty(types)) {
			return Collections.EmptyMap<string, Path>();
		}
		if (!Files.Exists(dir, options)) {
			return Collections.EmptyMap<string, Path>();
		}
		ValidateUtils.CheckTrue(global::SshdSharp.Common.Util.Io.FileInfoExtractor.ISDIR.InfoOf(dir, options).Value, "Not a directory: %s", dir);
		Map<string, Path> paths = new TreeMap<string, Path>(Strings.CASE_INSENSITIVE_ORDER);
		foreach (string t in types) {
			string fileName = idGenerator.Apply(t);
			Path p = dir.Resolve(fileName);
			if (!Files.Exists(p, options)) {
				continue;
			}
			if (strict) {
				if (KeyUtils.ValidateStrictKeyFilePermissions(p, options) != null) {
					continue;
				}
			}
			Path prev = paths.Put(t, p);
			ValidateUtils.CheckTrue(prev == null, "Multiple mappings for type=%s", t);
		}
		return paths;
	}
}
