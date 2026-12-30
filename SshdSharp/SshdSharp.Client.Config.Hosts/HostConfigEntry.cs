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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using ConfigFileReaderSupport = SshdSharp.Common.Config.ConfigFileReaderSupport;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using MutableUserHolder = SshdSharp.Common.Auth.MutableUserHolder;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseOutputStream = SshdSharp.Common.Util.Io.Output.NoCloseOutputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using PathUtils = SshdSharp.Common.Util.Io.PathUtils;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Represents an entry in the client's configuration file as defined by the
 * <A HREF="https://linux.die.net/man/5/ssh_config">ssh_config</A> configuration file format
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://www.cyberciti.biz/faq/create-ssh-config-file-on-linux-unix/">OpenSSH Config File
 *         Examples</A>
 */
public class HostConfigEntry : HostPatternsHolder, MutableUserHolder {
	/*
	 * Standard OpenSSH config file name
	 */
	public const string STD_CONFIG_FILENAME = "config";

	public const string HOST_CONFIG_PROP = "Host";

	public const string MATCH_CONFIG_PROP = "Match";

	// currently not handled
	public const string HOST_NAME_CONFIG_PROP = "HostName";

	public const string PORT_CONFIG_PROP = "Port";

	public const string USER_CONFIG_PROP = "User";

	public const string PROXY_JUMP_CONFIG_PROP = "ProxyJump";

	public const string IDENTITY_FILE_CONFIG_PROP = "IdentityFile";

	public const string CERTIFICATE_FILE_CONFIG_PROP = "CertificateFile";

	// currently not handled
	/*
	 * Use only the identities specified in the host entry (if any)
	 */
	public const string EXCLUSIVE_IDENTITIES_CONFIG_PROP = "IdentitiesOnly";

	public const bool DEFAULT_EXCLUSIVE_IDENTITIES = false;

	/*
	 * The IdentityAgent configuration. If not set in the {@link HostConfigEntry}, the value of this
	 * {@link #getProperty(String) property} is {@code null}, which means that a default SSH agent is to be used, if it
	 * is running. Other values defined by OpenSSH are:
	 * <ul>
	 * <dl>
	 * <dt>none</dt>
	 * <dd>No SHH agent is to be used at all, even if one is running.</dd>
	 * <dt>SSH_AUTH_SOCK</dt>
	 * <dd>The SSH agent listening on the Unix domain socket given by the environment variable {@code SSH_AUTH_SOCK}
	 * shall be used. If the environment variable is not set, no SSH agent is used.</dd>
	 * <dt><em>other</em></dt>
	 * <dd>For OpenSSH, the value shall resolve to the file name of a Unix domain socket to use to connect to an SSH
	 * agent.</dd>
	 * </dl>
	 */
	public const string IDENTITY_AGENT = "IdentityAgent";

	/*
	 * A case <U>insensitive</U> {@link NavigableSet} of the properties that receive special handling
	 */
	public static readonly NavigableSet<string> EXPLICIT_PROPERTIES = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, HOST_CONFIG_PROP, HOST_NAME_CONFIG_PROP, PORT_CONFIG_PROP, USER_CONFIG_PROP, IDENTITY_FILE_CONFIG_PROP, EXCLUSIVE_IDENTITIES_CONFIG_PROP));

	public const string MULTI_VALUE_SEPARATORS = " ,";

	public const char PATH_MACRO_CHAR = '%';

	public const char LOCAL_HOME_MACRO = 'd';

	public const char LOCAL_USER_MACRO = 'u';

	public const char LOCAL_HOST_MACRO = 'l';

	public const char REMOTE_HOST_MACRO = 'h';

	public const char REMOTE_USER_MACRO = 'r';

	// Extra - not part of the standard
	public const char REMOTE_PORT_MACRO = 'p';

	internal sealed class LazyDefaultConfigFileHolder {
		internal static readonly Path CONFIG_FILE = PublicKeyEntry.GetDefaultKeysFolderPath().Resolve(STD_CONFIG_FILENAME);

		internal LazyDefaultConfigFileHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	// TODO: A better approach would be to only store "host" and the properties map. Accessors can read/write the properties map.
	// TODO: Map property key to generic object. Any code that calls getProperties() would need to be updated.
	protected internal string host;

	protected internal string hostName;

	protected internal int port;

	protected internal string username;

	protected internal string proxyJump;

	protected internal bool? exclusiveIdentites;

	// TODO: OpenSSH ignores duplicates. Ignoring them here (via a set) would complicate keeping the map entry in sync.
	protected internal readonly Collection<string> identities = new ArrayList<string>();

	protected internal readonly Map<string, string> properties = new TreeMap<string, string>(Strings.CASE_INSENSITIVE_ORDER);

	public HostConfigEntry() {
	}

	public HostConfigEntry(string pattern, string host, int port, string username) : this(pattern, host, port, username, null) {
	}

	public HostConfigEntry(string pattern, string host, int port, string username, string proxyJump) {
		SetHost(pattern);
		SetHostName(host);
		SetPort(port);
		SetUsername(username);
		SetProxyJump(proxyJump);
	}

	/*
	 * Merges that into this via underride. That is, any value present in this entry takes precedence over the given
	 * entry. Only this object is modified. The given entry remains unchanged.
	 *
	 * @param that The HostConfigEntry to merge.
	 */
	public virtual void Collate(HostConfigEntry that) {
		if (hostName == null || hostName.IsEmpty()) {
			hostName = that.hostName;
			// It doesn't matter whether that host is defined or not, since ours is not.
		}
		if (port <= 0) {
			port = that.port;
		}
		if (username == null || username.IsEmpty()) {
			username = that.username;
		}
		if (proxyJump == null || proxyJump.IsEmpty()) {
			proxyJump = that.proxyJump;
		}
		if (exclusiveIdentites == null) {
			exclusiveIdentites = that.exclusiveIdentites;
		}
		identities.AddAll(that.identities);
		foreach (Map.Entry<string, string> e in that.properties.EntrySet()) {
			string key = e.GetKey();
			string value = e.GetValue();
			if (properties.ContainsKey(key)) {
				if (key.EqualsIgnoreCase(IDENTITY_FILE_CONFIG_PROP) || key.EqualsIgnoreCase(CERTIFICATE_FILE_CONFIG_PROP)) {
					properties.Put(key, properties.Get(key) + "," + value);
				}
				// else ignore, since our value takes precedence over that
			}
			else {
				// key is not present in our properties
				properties.Put(key, value);
			}
		}
	}

	/*
	 * @return The <U>pattern(s)</U> represented by this entry
	 */
	public virtual string GetHost() {
		return host;
	}

	public virtual void SetHost(string host) {
		this.host = host;
		SetPatterns(HostPatternsHolder.ParsePatterns(ParseConfigValue(host)));
	}

	public virtual void SetHost(Collection<string> patterns) {
		this.host = GenericUtils.Join<string>(ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(patterns, "No patterns"), ',');
		SetPatterns(HostPatternsHolder.ParsePatterns(patterns));
	}

	/*
	 * @return The effective host name to connect to if the pattern matches
	 */
	public virtual string GetHostName() {
		return hostName;
	}

	public virtual void SetHostName(string hostName) {
		this.hostName = hostName;
		SetProperty(HOST_NAME_CONFIG_PROP, hostName);
	}

	/*
	 * @return A port override - if positive
	 */
	public virtual int GetPort() {
		return port;
	}

	public virtual void SetPort(int port) {
		this.port = port;
		if (port <= 0) {
			properties.Remove(PORT_CONFIG_PROP);
		}
		else {
			SetProperty(PORT_CONFIG_PROP, Strings.ValueOf(port));
		}
	}

	/*
	 * @return A username override - if not {@code null}/empty
	 */
	public virtual string GetUsername() {
		return username;
	}

	public virtual void SetUsername(string username) {
		this.username = username;
		SetProperty(USER_CONFIG_PROP, username);
	}

	/*
	 * @return the host to use as a proxy
	 */
	public virtual string GetProxyJump() {
		return proxyJump;
	}

	public virtual void SetProxyJump(string proxyJump) {
		this.proxyJump = proxyJump;
		SetProperty(PROXY_JUMP_CONFIG_PROP, proxyJump);
	}

	/*
	 * @return The current identities file paths - may be {@code null}/empty
	 */
	public virtual Collection<string> GetIdentities() {
		return identities;
	}

	/*
	 * @param path A {@link Path} to a file that contains an identity key - never {@code null}
	 */
	public virtual void AddIdentity(Path path) {
		AddIdentity(Objects.RequireNonNull<Path>(path, "No path").ToAbsolutePath().Normalize().ToString());
	}

	/*
	 * Adds a path to an identity file
	 *
	 * @param id The identity path to add - never {@code null}
	 */
	public virtual void AddIdentity(string id) {
		string path = ValidateUtils.HasContent(id, "No identity provided");
		identities.Add(path);
		AppendPropertyValue(IDENTITY_FILE_CONFIG_PROP, id);
	}

	public virtual void SetIdentities(Collection<string> identities) {
		this.identities.Clear();
		properties.Remove(IDENTITY_FILE_CONFIG_PROP);
		if (identities != null) {
			identities.ForEach(new ConsumerLambda<string>((a0_) => this.AddIdentity(a0_)));
		}
	}

	/*
	 * @return {@code true} if must use only the identities in this entry
	 */
	public virtual bool IsIdentitiesOnly() {
		return (exclusiveIdentites == null) ? DEFAULT_EXCLUSIVE_IDENTITIES : exclusiveIdentites.Value;
	}

	public virtual void SetIdentitiesOnly(bool identitiesOnly) {
		exclusiveIdentites = identitiesOnly;
		SetProperty(EXCLUSIVE_IDENTITIES_CONFIG_PROP, Boolean.ToString(identitiesOnly));
	}

	/*
	 * @return A {@link Map} of extra properties that have been read - may be {@code null}/empty, or even contain some
	 *         values that have been parsed and set as members of the entry (e.g., host, port, etc.). <B>Note:</B>
	 *         multi-valued keys use a comma-separated list of values
	 */
	public virtual Map<string, string> GetProperties() {
		return properties;
	}

	/*
	 * @param  name Property name - never {@code null}/empty
	 * @return      Property value or {@code null} if no such property
	 * @see         #getProperty(String, String)
	 */
	public virtual string GetProperty(string name) {
		return GetProperty(name, null);
	}

	/*
	 * @param  name         Property name - never {@code null}/empty
	 * @param  defaultValue Default value to return if no such property
	 * @return              The property value or the default one if no such property
	 */
	public virtual string GetProperty(string name, string defaultValue) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		Map<string, string> props = GetProperties();
		if (MapEntryUtils.IsEmpty(props)) {
			return defaultValue;
		}
		string value = props.Get(key);
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return defaultValue;
		}
		else {
			return value;
		}
	}

	/*
	 * @param name     Property name - never {@code null}/empty
	 * @param valsList The available values for the property
	 * @see            #HOST_NAME_CONFIG_PROP
	 * @see            #PORT_CONFIG_PROP
	 * @see            #USER_CONFIG_PROP
	 * @see            #IDENTITY_FILE_CONFIG_PROP
	 */
	public virtual void ProcessProperty(string name, Collection<string> valsList) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		string joinedValue = GenericUtils.Join<string>(valsList, ',');
		if (HOST_NAME_CONFIG_PROP.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target hosts N/A: %s", joinedValue);
			SetHostName(joinedValue);
		}
		else if (PORT_CONFIG_PROP.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target ports N/A: %s", joinedValue);
			int newValue = Integer.ParseInt(joinedValue);
			ValidateUtils.CheckTrue(newValue > 0, "Bad new port value: %d", newValue);
			SetPort(newValue);
		}
		else if (USER_CONFIG_PROP.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target users N/A: %s", joinedValue);
			SetUsername(joinedValue);
		}
		else if (IDENTITY_FILE_CONFIG_PROP.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) > 0, "No identity files specified");
			foreach (string id in valsList) {
				AddIdentity(id);
			}
		}
		else if (EXCLUSIVE_IDENTITIES_CONFIG_PROP.EqualsIgnoreCase(key)) {
			SetIdentitiesOnly(ConfigFileReaderSupport.ParseBooleanValue(ValidateUtils.CheckNotNullAndNotEmpty(joinedValue, "No identities option value")));
		}
		else if (PROXY_JUMP_CONFIG_PROP.EqualsIgnoreCase(key)) {
			SetProxyJump(joinedValue);
		}
		else if (CERTIFICATE_FILE_CONFIG_PROP.EqualsIgnoreCase(key)) {
			AppendPropertyValue(key, joinedValue);
		}
		else {
			properties.Put(key, joinedValue);
			// Default is to overwrite any previous value. Only identities
		}
	}

	/*
	 * Appends a value using a <U>comma</U> to an existing one. If no previous value then same as calling
	 * {@link #setProperty(String, String)}.
	 *
	 * @param  name  Property name - never {@code null}/empty
	 * @param  value The value to be appended - ignored if {@code null}/empty
	 * @return       The value <U>before</U> appending - {@code null} if no previous value
	 */
	public virtual string AppendPropertyValue(string name, string value) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		string curVal = GetProperty(key);
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return curVal;
		}
		if (GenericUtils.IsEmpty(Strings.Chars(curVal))) {
			return SetProperty(key, value);
		}
		return SetProperty(key, curVal + ',' + value);
	}

	/*
	 * Sets / Replaces the property value
	 *
	 * @param  name  Property name - never {@code null}/empty
	 * @param  value Property value - if {@code null}/empty then {@link #removeProperty(String)} is called
	 * @return       The previous property value - {@code null} if no such name
	 */
	public virtual string SetProperty(string name, string value) {
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return RemoveProperty(name);
		}
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		return properties.Put(key, value);
	}

	/*
	 * @param  name Property name - never {@code null}/empty
	 * @return      The removed property value - {@code null} if no such property name
	 */
	public virtual string RemoveProperty(string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		Map<string, string> props = GetProperties();
		if (MapEntryUtils.IsEmpty(props)) {
			return null;
		}
		else {
			return props.Remove(key);
		}
	}

	/*
	 * @param properties The properties to set - if {@code null} then an empty map is effectively set. <B>Note:</B> it
	 *                   is highly recommended to use a <U>case insensitive</U> key mapper.
	 */
	public virtual void SetProperties(Map<string, string> properties) {
		this.properties.Clear();
		if (properties != null) {
			this.properties.PutAll(properties);
		}
	}

	public virtual A Append<A>(A sb) where A : Appendable {
		sb.Append(Strings.Chars(HOST_CONFIG_PROP)).Append(' ').Append(Strings.Chars(ValidateUtils.CheckNotNullAndNotEmpty(GetHost(), "No host pattern"))).Append(Strings.Chars(IoUtils.EOL));
		AppendNonEmptyProperty<A>(sb, HOST_NAME_CONFIG_PROP, GetHostName());
		AppendNonEmptyPort<A>(sb, PORT_CONFIG_PROP, GetPort());
		AppendNonEmptyProperty<A>(sb, USER_CONFIG_PROP, GetUsername());
		AppendNonEmptyValues(sb, IDENTITY_FILE_CONFIG_PROP, GetIdentities());
		if (exclusiveIdentites != null) {
			AppendNonEmptyProperty<A>(sb, EXCLUSIVE_IDENTITIES_CONFIG_PROP, ConfigFileReaderSupport.YesNoValueOf(exclusiveIdentites.Value));
		}
		AppendNonEmptyProperties<A>(sb, GetProperties());
		return sb;
	}

	public override string ToString() {
		return GetHost() + ": " + GetUsername() + "@" + GetHostName() + ":" + GetPort();
	}

	/*
	 * @param  <A>         The {@link Appendable} type
	 * @param  sb          The target appender
	 * @param  name        The property name - never {@code null}/empty
	 * @param  port        The port value - ignored if non-positive
	 * @return             The target appender after having appended (or not) the value
	 * @throws IOException If failed to append the requested data
	 * @see                #appendNonEmptyProperty(Appendable, String, Object)
	 */
	public static A AppendNonEmptyPort<A>(A sb, string name, int port) where A : Appendable {
		return AppendNonEmptyProperty<A>(sb, name, (port > 0) ? Integer.ToString(port) : null);
	}

	/*
	 * Appends the extra properties - while skipping the {@link #EXPLICIT_PROPERTIES} ones
	 *
	 * @param  <A>         The {@link Appendable} type
	 * @param  sb          The target appender
	 * @param  props       The {@link Map} of properties - ignored if {@code null}/empty
	 * @return             The target appender after having appended (or not) the value
	 * @throws IOException If failed to append the requested data
	 * @see                #appendNonEmptyProperty(Appendable, String, Object)
	 */
	public static A AppendNonEmptyProperties<A>(A sb, Map<string, string> props) where A : Appendable {
		if (MapEntryUtils.IsEmpty(props)) {
			return sb;
		}
		// Cannot use forEach because of the IOException being thrown by appendNonEmptyProperty
		foreach (Map.Entry<string, string> pe in props.EntrySet()) {
			string name = pe.GetKey();
			if (EXPLICIT_PROPERTIES.Contains(name)) {
				continue;
			}
			AppendNonEmptyProperty<A>(sb, name, pe.GetValue());
		}
		return sb;
	}

	/*
	 * @param  <A>         The {@link Appendable} type
	 * @param  sb          The target appender
	 * @param  name        The property name - never {@code null}/empty
	 * @param  value       The property value - ignored if {@code null}. <B>Note:</B> if the string representation of
	 *                     the value contains any commas, they are assumed to indicate a multi-valued property which is
	 *                     broken down to <U>individual</U> lines - one per value.
	 * @return             The target appender after having appended (or not) the value
	 * @throws IOException If failed to append the requested data
	 * @see                #appendNonEmptyValues(Appendable, String, Object...)
	 */
	public static A AppendNonEmptyProperty<A>(A sb, string name, object value) where A : Appendable {
		string s = Objects.ToString(value, null);
		string[] vals = GenericUtils.Split(s, ',');
		return AppendNonEmptyValues<A>(sb, name, (object[])vals);
	}

	/*
	 * @param  <A>         The {@link Appendable} type
	 * @param  sb          The target appender
	 * @param  name        The property name - never {@code null}/empty
	 * @param  values      The values to be added - one per line - ignored if {@code null}/empty
	 * @return             The target appender after having appended (or not) the value
	 * @throws IOException If failed to append the requested data
	 * @see                #appendNonEmptyValues(Appendable, String, Collection)
	 */
	public static A AppendNonEmptyValues<A>(A sb, string name, params object[] values) where A : Appendable {
		return AppendNonEmptyValues(sb, name, GenericUtils.IsEmpty<object>(values) ? Collections.EmptyList<object>() : Arrays.AsList<object>(values));
	}

	/*
	 * @param  <A>         The {@link Appendable} type
	 * @param  sb          The target appender
	 * @param  name        The property name - never {@code null}/empty
	 * @param  values      The values to be added - one per line - ignored if {@code null}/empty
	 * @return             The target appender after having appended (or not) the value
	 * @throws IOException If failed to append the requested data
	 */
	public static A AppendNonEmptyValues<A, T0_>(A sb, string name, Collection<T0_> values) where A : Appendable {
		string k = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		if (GenericUtils.IsEmpty(values)) {
			return sb;
		}
		foreach (object v in values) {
			sb.Append(Strings.Chars("    ")).Append(Strings.Chars(k)).Append(' ').Append(Strings.Chars(Objects.ToString(v))).Append(Strings.Chars(IoUtils.EOL));
		}
		return sb;
	}

	/*
	 * Locates all the matching entries for a give host name / address
	 *
	 * @param  host    The host name / address - ignored if {@code null}/empty
	 * @param  entries The {@link HostConfigEntry}-ies to scan - ignored if {@code null}/empty
	 * @return         A {@link List} of all the matching entries
	 * @see            #isHostMatch(String, int)
	 */
	public static List<HostConfigEntry> FindMatchingEntries(string host, params HostConfigEntry[] entries) {
		if (GenericUtils.IsEmpty(Strings.Chars(host)) || GenericUtils.IsEmpty<HostConfigEntry>(entries)) {
			return Collections.EmptyList<HostConfigEntry>();
		}
		else {
			return FindMatchingEntries(host, Arrays.AsList<HostConfigEntry>(entries));
		}
	}

	/*
	 * Locates all the matching entries for a give host name / address
	 *
	 * @param  host    The host name / address - ignored if {@code null}/empty
	 * @param  entries The {@link HostConfigEntry}-ies to scan - ignored if {@code null}/empty
	 * @return         A {@link List} of all the matching entries
	 * @see            #isHostMatch(String, int)
	 */
	public static List<HostConfigEntry> FindMatchingEntries<T0_>(string host, Collection<T0_> entries) where T0_ : HostConfigEntry {
		if (GenericUtils.IsEmpty(Strings.Chars(host)) || GenericUtils.IsEmpty(entries)) {
			return Collections.EmptyList<HostConfigEntry>();
		}
		List<HostConfigEntry> matches = null;
		foreach (HostConfigEntry entry in entries) {
			if (!entry.IsHostMatch(host, 0)) {
				continue;
				// debug breakpoint
			}
			if (matches == null) {
				matches = new ArrayList<HostConfigEntry>(entries.Size());
				// in case ALL of them match
			}
			matches.Add(entry);
		}
		if (matches == null) {
			return Collections.EmptyList<HostConfigEntry>();
		}
		else {
			return matches;
		}
	}

	/*
	 * @param  entries The entries - ignored if {@code null}/empty
	 * @return         A {@link HostConfigEntryResolver} wrapper using the entries
	 */
	public static HostConfigEntryResolver ToHostConfigEntryResolver<T0_>(Collection<T0_> entries) where T0_ : HostConfigEntry {
		if (GenericUtils.IsEmpty(entries)) {
			return HostConfigEntryResolver.EMPTY;
		}
		else {
			return new HostConfigEntryResolverLambda((host, port, lclAddress, username, proxyJump, ctx) => {
				List<HostConfigEntry> matches = FindMatchingEntries(host, entries);
				int numMatches = GenericUtils.Size(matches);
				if (numMatches <= 0) {
					return null;
				}
				// Collate attributes from all matching entries.
				HostConfigEntry entry = new HostConfigEntry(host, null, port, username);
				foreach (HostConfigEntry m in matches) {
					entry.Collate(m);
				}
				// Apply standard defaults.
				string temp = entry.GetHostName();
				// Remember that this was null above.
				if (temp == null || temp.IsEmpty()) {
					entry.SetHostName(host);
				}
				else {
					entry.SetHostName(SubstituteHostName(temp, host));
				}
				temp = entry.GetUsername();
				if (temp == null || temp.IsEmpty()) {
					entry.SetUsername(OsUtils.GetCurrentUser());
				}
				if (entry.GetPort() < 1) {
					entry.SetPort(SshConstants.DEFAULT_PORT);
				}
				// Resolve file names
				Collection<string> identities = entry.GetIdentities();
				if (!GenericUtils.IsEmpty(identities)) {
					identities = new ArrayList<string>(identities);
					entry.SetIdentities(Collections.EmptyList<string>());
					foreach (string id in identities) {
						entry.AddIdentity(ResolveIdentityFilePath(id, entry.GetHostName(), entry.GetPort(), entry.GetUsername()));
					}
				}
				// Same for CertificateFile
				string certificateFiles = entry.GetProperty(CERTIFICATE_FILE_CONFIG_PROP);
				if (!GenericUtils.IsEmpty(Strings.Chars(certificateFiles))) {
					entry.RemoveProperty(CERTIFICATE_FILE_CONFIG_PROP);
					string[] split = certificateFiles.SplitRegex(",");
					List<string> resolved = new ArrayList<string>(split.Length);
					foreach (string raw in split) {
						resolved.Add(ResolveIdentityFilePath(raw, entry.GetHostName(), entry.GetPort(), entry.GetUsername()));
					}
					entry.ProcessProperty(CERTIFICATE_FILE_CONFIG_PROP, resolved);
				}
				return entry;
			});
		}
	}

	public static List<HostConfigEntry> ReadHostConfigEntries(Path path, params OpenOption[] options) {
		using (InputStream input = Files.NewInputStream(path, options))
		{
			return ReadHostConfigEntries(input, true);
		}
	}

	public static List<HostConfigEntry> ReadHostConfigEntries(URL url) {
		using (InputStream input = url.OpenStream())
		{
			return ReadHostConfigEntries(input, true);
		}
	}

	public static List<HostConfigEntry> ReadHostConfigEntries(InputStream inStream, bool okToClose) {
		using (Reader reader = new InputStreamReader(NoCloseInputStream.ResolveInputStream(inStream, okToClose), StandardCharsets.UTF_8))
		{
			return ReadHostConfigEntries(reader, true);
		}
	}

	public static List<HostConfigEntry> ReadHostConfigEntries(Reader rdr, bool okToClose) {
		using (BufferedReader buf = new BufferedReader(NoCloseReader.ResolveReader(rdr, okToClose)))
		{
			return ReadHostConfigEntries(buf);
		}
	}

	/*
	 * Reads configuration entries
	 *
	 * @param  rdr         The {@link BufferedReader} to use
	 * @return             The {@link List} of read {@link HostConfigEntry}-ies
	 * @throws IOException If failed to parse the read configuration
	 */
	public static List<HostConfigEntry> ReadHostConfigEntries(BufferedReader rdr) {
		HostConfigEntry curEntry = null;
		List<HostConfigEntry> entries = new ArrayList<HostConfigEntry>();
		int lineNumber = 1;
		for (string line = rdr.ReadLine(); line != null; line = rdr.ReadLine(), lineNumber++) {
			line = GenericUtils.ReplaceWhitespaceAndTrim(line);
			if (GenericUtils.IsEmpty(Strings.Chars(line))) {
				continue;
			}
			// Strip off comments
			int pos = line.IndexOfOrdinal(ConfigFileReaderSupport.COMMENT_CHAR);
			if (pos == 0) {
				continue;
			}
			if (pos > 0) {
				line = line.SubstringTo(0, pos);
				line = line.TrimAscii();
			}
			/*
			 * Some options use '=' as delimiter, others use ' '
			 * TODO: This version treats '=' as taking precedence, but that means '=' can't show up
			 * in a file name. A better approach is to break the line into tokens, possibly quoted,
			 * then detect '='.
			 */
			string key;
			string value;
			List<string> valsList;
			pos = line.IndexOfOrdinal('=');
			if (pos > 0) {
				key = line.SubstringTo(0, pos).TrimAscii();
				value = line.Substring(pos + 1);
				valsList = new ArrayList<string>(1);
				valsList.Add(value);
			}
			else {
				pos = line.IndexOfOrdinal(' ');
				if (pos < 0) {
					throw new StreamCorruptedException("No configuration value delimiter at line " + lineNumber + ": " + line);
				}
				key = line.SubstringTo(0, pos);
				value = line.Substring(pos + 1);
				valsList = GenericUtils.FilterToNotBlank(ParseConfigValue(value));
			}
			// Detect transition to new entry.
			if (HOST_CONFIG_PROP.EqualsIgnoreCase(key)) {
				if (GenericUtils.IsEmpty(valsList)) {
					throw new StreamCorruptedException("Missing host pattern(s) at line " + lineNumber + ": " + line);
				}
				if (curEntry != null) {
					entries.Add(curEntry);
				}
				curEntry = new HostConfigEntry();
				curEntry.SetHost(valsList);
			}
			else if (MATCH_CONFIG_PROP.EqualsIgnoreCase(key)) {
				throw new StreamCorruptedException("Currently not able to process Match sections");
			}
			else if (curEntry == null) {
				// Properties that occur before the first Host or Match keyword are a kind of global entry.
				curEntry = new HostConfigEntry();
				curEntry.SetHost(Collections.SingletonList<string>(HostPatternsHolder.ALL_HOSTS_PATTERN));
			}
			string joinedValue = GenericUtils.Join<string>(valsList, ',');
			curEntry.AppendPropertyValue(key, joinedValue);
			curEntry.ProcessProperty(key, valsList);
		}
		if (curEntry != null) {
			entries.Add(curEntry);
		}
		return entries;
	}

	public static void WriteHostConfigEntries<T0_>(Path path, Collection<T0_> entries, params OpenOption[] options) where T0_ : HostConfigEntry {
		using (OutputStream outputStream = Files.NewOutputStream(path, options))
		{
			WriteHostConfigEntries(outputStream, true, entries);
		}
	}

	public static void WriteHostConfigEntries<T0_>(OutputStream outputStream, bool okToClose, Collection<T0_> entries) where T0_ : HostConfigEntry {
		if (GenericUtils.IsEmpty(entries)) {
			return;
		}
		using (Writer w = new OutputStreamWriter(NoCloseOutputStream.ResolveOutputStream(outputStream, okToClose), StandardCharsets.UTF_8))
		{
			AppendHostConfigEntries(w, entries);
		}
	}

	public static A AppendHostConfigEntries<A, T0_>(A sb, Collection<T0_> entries) where A : Appendable where T0_ : HostConfigEntry {
		if (GenericUtils.IsEmpty(entries)) {
			return sb;
		}
		foreach (HostConfigEntry entry in entries) {
			entry.Append<A>(sb);
		}
		return sb;
	}

	/*
	 * Checks if this is a multi-value - allow space and comma
	 *
	 * @todo         Handle quote marks.
	 * @param  value The value - ignored if {@code null}/empty (after trimming)
	 * @return       A {@link List} of the encountered values
	 */
	public static List<string> ParseConfigValue(string value) {
		string s = GenericUtils.ReplaceWhitespaceAndTrim(value);
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return Collections.EmptyList<string>();
		}
		for (int index = 0; index < MULTI_VALUE_SEPARATORS.Length; index++) {
			char sep = MULTI_VALUE_SEPARATORS[index];
			int pos = s.IndexOfOrdinal(sep);
			if (pos >= 0) {
				string[] vals = GenericUtils.Split(s, sep);
				if (GenericUtils.IsEmpty<string>(vals)) {
					return Collections.EmptyList<string>();
				}
				else {
					return Arrays.AsList<string>(vals);
				}
			}
		}
		// this point is reached if no separators found
		return Collections.SingletonList<string>(s);
	}

	// The file name may use the tilde syntax to refer to a user’s home directory or one of the following escape
	// characters:
	// '%d' (local user's home directory), '%u' (local user name), '%l' (local host name), '%h' (remote host name) or
	// '%r' (remote user name).
	public static string ResolveIdentityFilePath(string id, string host, int port, string username) {
		if (GenericUtils.IsEmpty(Strings.Chars(id))) {
			return id;
		}
		string path = id.Replace('/', File.separatorChar);
		// make sure all separators are local
		string[] elements = GenericUtils.Split(path, File.separatorChar);
		StringBuilder sb = new StringBuilder(path.Length + Long.SIZE);
		for (int index = 0; index < elements.Length; index++) {
			string elem = elements[index];
			if (index > 0) {
				sb.Append(File.separatorChar);
			}
			for (int curPos = 0; curPos < elem.Length; curPos++) {
				char ch = elem[curPos];
				if (ch == PathUtils.HOME_TILDE_CHAR) {
					ValidateUtils.CheckTrue((curPos == 0) && (index == 0), "Home tilde must be first: %s", id);
					PathUtils.AppendUserHome(sb);
				}
				else if (ch == PATH_MACRO_CHAR) {
					curPos++;
					ValidateUtils.CheckTrue(curPos < elem.Length, "Missing macro modifier in %s", id);
					ch = elem[curPos];
					switch (ch) {
					case PATH_MACRO_CHAR:
						sb.Append(ch);
						break;
					case LOCAL_HOME_MACRO:
						ValidateUtils.CheckTrue((curPos == 1) && (index == 0), "Home macro must be first: %s", id);
						PathUtils.AppendUserHome(sb);
						break;
					case LOCAL_USER_MACRO:
						sb.Append(OsUtils.GetCurrentUser());
						break;
					case LOCAL_HOST_MACRO:
						{
							InetAddress address = Objects.RequireNonNull<InetAddress>(InetAddress.GetLocalHost(), "No local address");
							sb.Append(ValidateUtils.CheckNotNullAndNotEmpty(address.GetHostName(), "No local name"));
							break;
						}
					case REMOTE_HOST_MACRO:
						sb.Append(ValidateUtils.CheckNotNullAndNotEmpty(host, "No remote host provided"));
						break;
					case REMOTE_USER_MACRO:
						sb.Append(ValidateUtils.HasContent(username, "No remote user provided"));
						break;
					case REMOTE_PORT_MACRO:
						ValidateUtils.CheckTrue(port > 0, "Bad remote port value: %d", port);
						sb.Append(port);
						break;
					default:
						ValidateUtils.ThrowIllegalArgumentException("Bad modifier '%s' in %s", Strings.ValueOf(ch), id);
						break;
					}
				}
				else {
					sb.Append(ch);
				}
			}
		}
		return sb.ToString();
	}

	private static string SubstituteHostName(string host, string originalHostName) {
		int len = host.Length;
		int j = host.IndexOfOrdinal(PATH_MACRO_CHAR);
		if (j < 0) {
			return host;
		}
		StringBuilder result = new StringBuilder(len);
		result.Append(host.SubstringTo(0, j));
		for (int i = j; i < len; i++) {
			char ch = host[i];
			if (ch == PATH_MACRO_CHAR) {
				i++;
				ValidateUtils.CheckTrue(i < len, "Missing macro modifier in hostname %s", host);
				ch = host[i];
				switch (ch) {
				case PATH_MACRO_CHAR:
					result.Append(ch);
					break;
				case REMOTE_HOST_MACRO:
					result.Append(originalHostName);
					break;
				default:
					ValidateUtils.ThrowIllegalArgumentException("Bad modifier '%s' in hostname %s", Strings.ValueOf(ch), host);
					break;
				}
			}
			else {
				result.Append(ch);
			}
		}
		return result.ToString();
	}

	/*
	 * @return The default {@link Path} location of the OpenSSH hosts entries configuration file
	 */
	public static Path GetDefaultHostConfigFile() {
		return HostConfigEntry.LazyDefaultConfigFileHolder.CONFIG_FILE;
	}
}
