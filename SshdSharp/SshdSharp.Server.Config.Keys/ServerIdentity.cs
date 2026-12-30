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
using IdentityUtils = SshdSharp.Common.Config.Keys.IdentityUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SshServer = SshdSharp.Server.SshServer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Loads server identity key files - e.g., {@code /etc/ssh/ssh_host_rsa_key}
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    org.apache.sshd.common.util.security.SecurityUtils#getKeyPairResourceParser()
 */
public sealed class ServerIdentity {
	public const string ID_FILE_PREFIX = "ssh_host_";

	public const string ID_FILE_SUFFIX = "_key";

	/*
	 * The server's keys configuration multi-value
	 */
	public const string HOST_KEY_CONFIG_PROP = "HostKey";

	public const string HOST_CERT_CONFIG_PROP = "HostCertificate";

	public static readonly Function<string, string> ID_GENERATOR = new FunctionLambda<string, string>((a0_) => GetIdentityFileName(a0_));

	private ServerIdentity() {
		throw new System.NotSupportedException("No instance");
	}

	/*
	 * Sets the server's {@link KeyPairProvider} with the loaded identities - if any
	 *
	 * @param  <S>                      The generic server type
	 * @param  server                   The {@link SshServer} to configure
	 * @param  props                    The {@link Properties} holding the server's configuration - ignored if
	 *                                  {@code null}/empty
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @return                          The updated server
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             #loadKeyPairProvider(Properties, boolean, LinkOption...)
	 */
	public static S SetKeyPairProvider<S>(S server, Properties props, bool supportedOnly) where S : SshServer {
		KeyPairProvider provider = LoadKeyPairProvider(props, supportedOnly, IoUtils.GetLinkOptions(true));
		if (provider != null) {
			server.SetKeyPairProvider(provider);
		}
		return server;
	}

	/*
	 * @param  props                    The {@link Properties} holding the server's configuration - ignored if
	 *                                  {@code null}/empty
	 * @param  supportedOnly            If {@code true} then ignore identities that are not supported internally
	 * @param  options                  The {@link LinkOption}s to use when checking files existence
	 * @return                          A {@link KeyPair} for the identities - {@code null} if no identities available
	 *                                  (e.g., after filtering unsupported ones)
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             #loadIdentities(Properties, LinkOption...)
	 * @see                             IdentityUtils#createKeyPairProvider(Map, boolean)
	 */
	public static KeyPairProvider LoadKeyPairProvider(Properties props, bool supportedOnly, params LinkOption[] options) {
		Map<string, KeyPair> ids = LoadIdentities(props, options);
		return IdentityUtils.CreateKeyPairProvider(ids, supportedOnly);
	}

	/*
	 * @param  props                    The {@link Properties} holding the server's configuration - ignored if
	 *                                  {@code null}/empty
	 * @param  options                  The {@link LinkOption}s to use when checking files existence
	 * @return                          A {@link Map} of the identities where key=identity type (case
	 *                                  <U>insensitive</U>), value=the {@link KeyPair} of the identity
	 * @throws IOException              If failed to access the file system
	 * @throws GeneralSecurityException If failed to load the keys
	 * @see                             #findIdentities(Properties, LinkOption...)
	 */
	public static Map<string, KeyPair> LoadIdentities(Properties props, params LinkOption[] options) {
		Map<string, Path> ids = FindIdentities(props, options);
		return IdentityUtils.LoadIdentities(null, ids, null, IoUtils.EMPTY_OPEN_OPTIONS);
	}

	/*
	 * @param  props       The {@link Properties} holding the server's configuration - ignored if {@code null}/empty
	 * @param  options     The {@link LinkOption}s to use when checking files existence
	 * @return             A {@link Map} of the found identities where key=the identity type (case <U>insensitive</U>)
	 *                     and value=the {@link Path} of the file holding the specific type key
	 * @throws IOException If failed to access the file system
	 * @see                #getIdentityType(String)
	 * @see                #HOST_KEY_CONFIG_PROP
	 * @see                org.apache.sshd.common.config.ConfigFileReaderSupport#readConfigFile(Path,
	 *                     java.nio.file.OpenOption...)
	 */
	public static Map<string, Path> FindIdentities(Properties props, params LinkOption[] options) {
		return GetLocations(HOST_KEY_CONFIG_PROP, props, options);
	}

	/*
	 * @param  props       The {@link Properties} holding the server's configuration - ignored if {@code null}/empty
	 * @param  options     The {@link LinkOption}s to use when checking files existence
	 * @return             A {@link Map} of the found certificates where key=the identity type (case <U>insensitive</U>)
	 *                     and value=the {@link Path} of the file holding the specific type key
	 * @throws IOException If failed to access the file system
	 * @see                #getIdentityType(String)
	 * @see                #HOST_CERT_CONFIG_PROP
	 * @see                org.apache.sshd.common.config.ConfigFileReaderSupport#readConfigFile(Path,
	 *                     java.nio.file.OpenOption...)
	 */
	public static Map<string, Path> FindCertificates(Properties props, params LinkOption[] options) {
		return GetLocations(HOST_CERT_CONFIG_PROP, props, options);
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

	/*
	 * @param  name The file name - ignored if {@code null}/empty
	 * @return      The identity type - {@code null} if cannot determine it - e.g., does not start/end with the
	 *              {@link #ID_FILE_PREFIX}/{@link #ID_FILE_SUFFIX}
	 */
	public static string GetIdentityType(string name) {
		if (GenericUtils.IsEmpty(Strings.Chars(name)) || (name.Length <= (ID_FILE_PREFIX.Length + ID_FILE_SUFFIX.Length)) || (!name.StartsWithOrdinal(ID_FILE_PREFIX)) || (!name.EndsWithOrdinal(ID_FILE_SUFFIX))) {
			return null;
		}
		else {
			return name.SubstringTo(ID_FILE_PREFIX.Length, name.Length - ID_FILE_SUFFIX.Length);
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
}
