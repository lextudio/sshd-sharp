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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IdentityUtils = SshdSharp.Common.Config.Keys.IdentityUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides keys loading capability from the user's keys folder - e.g., <c>id_rsa</c></summary>
/// <seealso cref="SecurityUtils.GetKeyPairResourceParser"/>
public sealed class ClientIdentity {
	[Sharpen.JavaName("ID_FILE_PREFIX")] public const string IdFilePrefix = "id_";

	[Sharpen.JavaName("ID_FILE_SUFFIX")] public const string IdFileSuffix = "";

	[Sharpen.JavaName("ID_GENERATOR")] public static readonly Function<string, string> IdGenerator = new FunctionLambda<string, string>((a0_) => GetIdentityFileName(a0_));

	private ClientIdentity() {
		throw new System.NotSupportedException("No instance");
	}

	/// <param name="name">The file name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The identity type - <c>null</c> if cannot determine it - e.g., does not start with the
	///              <see cref="ClientIdentity.IdFilePrefix"/>
	/// </returns>
	public static string GetIdentityType(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name)) || (name.Length <= IdFilePrefix.Length) || (!name.StartsWithOrdinal(IdFilePrefix))) {
			return null;
		}
		else {
			return name.Substring(IdFilePrefix.Length);
		}
	}

	public static string GetIdentityFileName(INamedResource r) {
		return GetIdentityFileName((r == null) ? null : r.Name);
	}

	/// <param name="type">The identity type - e.g., <c>rsa</c> - ignored if <c>null</c>/empty</param>
	/// <returns>The matching file name for the identity - <c>null</c> if no name</returns>
	/// <seealso cref="ClientIdentity.IdFilePrefix"/>
	/// <seealso cref="ClientIdentity.IdFileSuffix"/>
	/// <seealso cref="IdentityUtils.GetIdentityFileName"/>
	public static string GetIdentityFileName(string type) {
		return IdentityUtils.GetIdentityFileName(IdFilePrefix, type, IdFileSuffix);
	}

	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>KeyPair</c> for the identities - <c>null</c> if no identities available
	///                                  (e.g., after filtering unsupported ones or strict permissions)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="PublicKeyEntry.GetDefaultKeysFolderPath"/>
	/// <seealso cref="ClientIdentity.LoadDefaultIdentities"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static IKeyPairProvider LoadDefaultKeyPairProvider(bool strict, bool supportedOnly, IFilePasswordProvider provider, params LinkOption[] options) {
		return LoadDefaultKeyPairProvider(PublicKeyEntry.GetDefaultKeysFolderPath(), strict, supportedOnly, provider, options);
	}

	/// <param name="dir">The folder to scan for the built-in identities</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>KeyPair</c> for the identities - <c>null</c> if no identities available
	///                                  (e.g., after filtering unsupported ones or strict permissions)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ClientIdentity.LoadDefaultIdentities"/>
	/// <seealso cref="IdentityUtils.CreateKeyPairProvider"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static IKeyPairProvider LoadDefaultKeyPairProvider(Path dir, bool strict, bool supportedOnly, IFilePasswordProvider provider, params LinkOption[] options) {
		Map<string, KeyPair> ids = LoadDefaultIdentities(dir, strict, provider, options);
		return IdentityUtils.CreateKeyPairProvider(ids, supportedOnly);
	}

	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>Map</c> of the found files where key=identity type (case
	///                                  insensitive), value=the <c>KeyPair</c> of the identity
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="PublicKeyEntry.GetDefaultKeysFolderPath"/>
	/// <seealso cref="ClientIdentity.LoadDefaultIdentities"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static Map<string, KeyPair> LoadDefaultIdentities(bool strict, IFilePasswordProvider provider, params LinkOption[] options) {
		return LoadDefaultIdentities(PublicKeyEntry.GetDefaultKeysFolderPath(), strict, provider, options);
	}

	/// <param name="dir">The folder to scan for the built-in identities</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>Map</c> of the found files where key=identity type (case
	///                                  insensitive), value=the <c>KeyPair</c> of the identity
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="BuiltinIdentities"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static Map<string, KeyPair> LoadDefaultIdentities(Path dir, bool strict, IFilePasswordProvider provider, params LinkOption[] options) {
		return LoadIdentities(null, dir, strict, BuiltinIdentities.Names, IdGenerator, provider, options);
	}

	/// <summary>Scans a folder and loads all available identity files</summary>
	/// <param name="session">
	/// The <see cref="ISessionContext"/> for invoking this load command - may be <c>null</c>
	///                                  if not invoked within a session context (e.g., offline tool or session unknown).
	/// </param>
	/// <param name="dir">The <c>Path</c> of the folder to scan - ignored if not exists</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are
	///                                  excluded from consideration
	/// </param>
	/// <param name="types">The identity types - ignored if <c>null</c>/empty</param>
	/// <param name="idGenerator">A <c>Function</c> to derive the file name holding the specified type</param>
	/// <param name="provider">
	/// A <see cref="IFilePasswordProvider"/> - may be <c>null</c> if the loaded keys are
	///                                  guaranteed not to be encrypted. The argument to
	///                                  <c>FilePasswordProvider#getPassword</c> is the path of the file whose key is to
	///                                  be loaded
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>Map</c> of the found files where key=identity type (case
	///                                  insensitive), value=the <c>KeyPair</c> of the identity
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static Map<string, KeyPair> LoadIdentities(ISessionContext session, Path dir, bool strict, Collection<string> types, Function<string, string> idGenerator, IFilePasswordProvider provider, params LinkOption[] options) {
		Map<string, Path> paths = ScanIdentitiesFolder(dir, strict, types, idGenerator, options);
		return IdentityUtils.LoadIdentities(session, paths, provider, IoUtils.EmptyOpenOptions);
	}

	/// <summary>Scans a folder for possible identity files</summary>
	/// <param name="dir">The <c>Path</c> of the folder to scan - ignored if not exists</param>
	/// <param name="strict">
	/// If <c>true</c> then files that do not have the required access rights are excluded from
	///                     consideration
	/// </param>
	/// <param name="types">The identity types - ignored if <c>null</c>/empty</param>
	/// <param name="idGenerator">A <c>Function</c> to derive the file name holding the specified type</param>
	/// <param name="options">The <c>LinkOption</c>s to apply when checking for existence</param>
	/// <returns>
	/// A <c>Map</c> of the found files where key=identity type (case insensitive), value=the
	///                     <c>Path</c> of the file holding the key
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="KeyUtils.ValidateStrictKeyFilePermissions"/>
	public static Map<string, Path> ScanIdentitiesFolder(Path dir, bool strict, Collection<string> types, Function<string, string> idGenerator, params LinkOption[] options) {
		if (GenericUtils.IsEmpty(types)) {
			return Collections.EmptyMap<string, Path>();
		}
		if (!Files.Exists(dir, options)) {
			return Collections.EmptyMap<string, Path>();
		}
		ValidateUtils.CheckTrue(global::SshdSharp.Common.Util.Io.IFileInfoExtractor.Isdir.InfoOf(dir, options).Value, "Not a directory: %s", dir);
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
