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
namespace SshdSharp.Server.Config.Keys;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using IdentityUtils = SshdSharp.Common.Config.Keys.IdentityUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SshServer = SshdSharp.Server.SshServer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Loads server identity key files - e.g., <c>/etc/ssh/ssh_host_rsa_key</c></summary>
/// <seealso cref="SecurityUtils.GetKeyPairResourceParser"/>
public sealed class ServerIdentity {
	[Sharpen.JavaName("ID_FILE_PREFIX")] public const string IdFilePrefix = "ssh_host_";

	[Sharpen.JavaName("ID_FILE_SUFFIX")] public const string IdFileSuffix = "_key";

	/// <summary>The server's keys configuration multi-value</summary>
	[Sharpen.JavaName("HOST_KEY_CONFIG_PROP")] public const string HostKeyConfigProp = "HostKey";

	[Sharpen.JavaName("HOST_CERT_CONFIG_PROP")] public const string HostCertConfigProp = "HostCertificate";

	[Sharpen.JavaName("ID_GENERATOR")] public static readonly Function<string, string> IdGenerator = new FunctionLambda<string, string>((a0_) => GetIdentityFileName(a0_));

	private ServerIdentity() {
		throw new System.NotSupportedException("No instance");
	}

	/// <summary>Sets the server's <see cref="IKeyPairProvider"/> with the loaded identities - if any</summary>
	/// <typeparam name="S">The generic server type</typeparam>
	/// <param name="server">The <see cref="SshServer"/> to configure</param>
	/// <param name="props">
	/// The <c>Properties</c> holding the server's configuration - ignored if
	///                                  <c>null</c>/empty
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <returns>The updated server</returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ServerIdentity.LoadKeyPairProvider"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static S SetKeyPairProvider<S>(S server, Properties props, bool supportedOnly) where S : SshServer {
		IKeyPairProvider provider = LoadKeyPairProvider(props, supportedOnly, IoUtils.GetLinkOptions(true));
		if (provider != null) {
			server.KeyPairProvider = provider;
		}
		return server;
	}

	/// <param name="props">
	/// The <c>Properties</c> holding the server's configuration - ignored if
	///                                  <c>null</c>/empty
	/// </param>
	/// <param name="supportedOnly">If <c>true</c> then ignore identities that are not supported internally</param>
	/// <param name="options">The <c>LinkOption</c>s to use when checking files existence</param>
	/// <returns>
	/// A <c>KeyPair</c> for the identities - <c>null</c> if no identities available
	///                                  (e.g., after filtering unsupported ones)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ServerIdentity.LoadIdentities"/>
	/// <seealso cref="IdentityUtils.CreateKeyPairProvider"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static IKeyPairProvider LoadKeyPairProvider(Properties props, bool supportedOnly, params LinkOption[] options) {
		Map<string, KeyPair> ids = LoadIdentities(props, options);
		return IdentityUtils.CreateKeyPairProvider(ids, supportedOnly);
	}

	/// <param name="props">
	/// The <c>Properties</c> holding the server's configuration - ignored if
	///                                  <c>null</c>/empty
	/// </param>
	/// <param name="options">The <c>LinkOption</c>s to use when checking files existence</param>
	/// <returns>
	/// A <c>Map</c> of the identities where key=identity type (case
	///                                  insensitive), value=the <c>KeyPair</c> of the identity
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ServerIdentity.FindIdentities"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to load the keys</remarks>
	public static Map<string, KeyPair> LoadIdentities(Properties props, params LinkOption[] options) {
		Map<string, Path> ids = FindIdentities(props, options);
		return IdentityUtils.LoadIdentities(null, ids, null, IoUtils.EmptyOpenOptions);
	}

	/// <param name="props">The <c>Properties</c> holding the server's configuration - ignored if <c>null</c>/empty</param>
	/// <param name="options">The <c>LinkOption</c>s to use when checking files existence</param>
	/// <returns>
	/// A <c>Map</c> of the found identities where key=the identity type (case insensitive)
	///                     and value=the <c>Path</c> of the file holding the specific type key
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ServerIdentity.GetIdentityType"/>
	/// <seealso cref="ServerIdentity.HostKeyConfigProp"/>
	public static Map<string, Path> FindIdentities(Properties props, params LinkOption[] options) {
		return GetLocations(HostKeyConfigProp, props, options);
	}

	/// <param name="props">The <c>Properties</c> holding the server's configuration - ignored if <c>null</c>/empty</param>
	/// <param name="options">The <c>LinkOption</c>s to use when checking files existence</param>
	/// <returns>
	/// A <c>Map</c> of the found certificates where key=the identity type (case insensitive)
	///                     and value=the <c>Path</c> of the file holding the specific type key
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to access the file system</exception>
	/// <seealso cref="ServerIdentity.GetIdentityType"/>
	/// <seealso cref="ServerIdentity.HostCertConfigProp"/>
	public static Map<string, Path> FindCertificates(Properties props, params LinkOption[] options) {
		return GetLocations(HostCertConfigProp, props, options);
	}

	private static Map<string, Path> GetLocations(string configPropKey, Properties props, params LinkOption[] options) {
		if (MapEntryUtils.IsEmpty(props)) {
			return Collections.EmptyMap<string, Path>();
		}
		string keyList = props.GetProperty(configPropKey);
		string[] paths = GenericUtils.Split(keyList, ',');
		if (GenericUtils.IsEmpty<string>(paths)) {
			return Collections.EmptyMap<string, Path>();
		}
		Map<string, Path> ids = new TreeMap<string, Path>(Strings.CASE_INSENSITIVE_ORDER);
		foreach (string p in paths) {
			File file = new File(p);
			Path path = file.ToPath();
			if (!Files.Exists(path, options)) {
				continue;
			}
			string type = GetIdentityType(path.GetFileName().ToString());
			if (GenericUtils.IsEmpty(Strings.Chars(type))) {
				type = p;
				// just in case the file name does not adhere to the standard naming convention
			}
			Path prev = ids.Put(type, path);
			ValidateUtils.CheckTrue(prev == null, "Multiple mappings for type=%s", type);
		}
		return ids;
	}

	/// <param name="name">The file name - ignored if <c>null</c>/empty</param>
	/// <returns>
	/// The identity type - <c>null</c> if cannot determine it - e.g., does not start/end with the
	///              <see cref="ServerIdentity.IdFilePrefix"/>/<see cref="ServerIdentity.IdFileSuffix"/>
	/// </returns>
	public static string GetIdentityType(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name)) || (name.Length <= (IdFilePrefix.Length + IdFileSuffix.Length)) || (!name.StartsWithOrdinal(IdFilePrefix)) || (!name.EndsWithOrdinal(IdFileSuffix))) {
			return null;
		}
		else {
			return name.SubstringTo(IdFilePrefix.Length, name.Length - IdFileSuffix.Length);
		}
	}

	public static string GetIdentityFileName(INamedResource r) {
		return GetIdentityFileName((r == null) ? null : r.Name);
	}

	/// <param name="type">The identity type - e.g., <c>rsa</c> - ignored if <c>null</c>/empty</param>
	/// <returns>The matching file name for the identity - <c>null</c> if no name</returns>
	/// <seealso cref="ServerIdentity.IdFilePrefix"/>
	/// <seealso cref="ServerIdentity.IdFileSuffix"/>
	/// <seealso cref="IdentityUtils.GetIdentityFileName"/>
	public static string GetIdentityFileName(string type) {
		return IdentityUtils.GetIdentityFileName(IdFilePrefix, type, IdFileSuffix);
	}
}
