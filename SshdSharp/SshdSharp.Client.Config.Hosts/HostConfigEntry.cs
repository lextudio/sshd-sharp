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
using IMutableUserHolder = SshdSharp.Common.Auth.IMutableUserHolder;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseOutputStream = SshdSharp.Common.Util.Io.Output.NoCloseOutputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using PathUtils = SshdSharp.Common.Util.Io.PathUtils;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Represents an entry in the client's configuration file as defined by the
/// ssh_config configuration file format
/// </summary>
public class HostConfigEntry : HostPatternsHolder, IMutableUserHolder {
	/// <summary>Standard OpenSSH config file name</summary>
	[Sharpen.JavaName("STD_CONFIG_FILENAME")] public const string StdConfigFilename = "config";

	[Sharpen.JavaName("HOST_CONFIG_PROP")] public const string HostConfigProp = "Host";

	[Sharpen.JavaName("MATCH_CONFIG_PROP")] public const string MatchConfigProp = "Match";

	// currently not handled
	[Sharpen.JavaName("HOST_NAME_CONFIG_PROP")] public const string HostNameConfigProp = "HostName";

	[Sharpen.JavaName("PORT_CONFIG_PROP")] public const string PortConfigProp = "Port";

	[Sharpen.JavaName("USER_CONFIG_PROP")] public const string UserConfigProp = "User";

	[Sharpen.JavaName("PROXY_JUMP_CONFIG_PROP")] public const string ProxyJumpConfigProp = "ProxyJump";

	[Sharpen.JavaName("IDENTITY_FILE_CONFIG_PROP")] public const string IdentityFileConfigProp = "IdentityFile";

	[Sharpen.JavaName("CERTIFICATE_FILE_CONFIG_PROP")] public const string CertificateFileConfigProp = "CertificateFile";

	// currently not handled
	/// <summary>Use only the identities specified in the host entry (if any)</summary>
	[Sharpen.JavaName("EXCLUSIVE_IDENTITIES_CONFIG_PROP")] public const string ExclusiveIdentitiesConfigProp = "IdentitiesOnly";

	[Sharpen.JavaName("DEFAULT_EXCLUSIVE_IDENTITIES")] public const bool DefaultExclusiveIdentities = false;

	/// <summary>
	/// The IdentityAgent configuration. If not set in the <see cref="HostConfigEntry"/>, the value of this
	/// <see cref="HostConfigEntry.GetProperty">property</see> is <c>null</c>, which means that a default SSH agent is to be used, if it
	/// is running. Other values defined by OpenSSH are:
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	///
	/// none
	/// No SHH agent is to be used at all, even if one is running.
	/// SSH_AUTH_SOCK
	/// The SSH agent listening on the Unix domain socket given by the environment variable <c>SSH_AUTH_SOCK</c>
	/// shall be used. If the environment variable is not set, no SSH agent is used.
	/// other
	/// For OpenSSH, the value shall resolve to the file name of a Unix domain socket to use to connect to an SSH
	/// agent.
	/// </list>
	/// </remarks>
	[Sharpen.JavaName("IDENTITY_AGENT")] public const string IdentityAgent = "IdentityAgent";

	/// <summary>A case insensitive <c>NavigableSet</c> of the properties that receive special handling</summary>
	[Sharpen.JavaName("EXPLICIT_PROPERTIES")] public static readonly NavigableSet<string> ExplicitProperties = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, HostConfigProp, HostNameConfigProp, PortConfigProp, UserConfigProp, IdentityFileConfigProp, ExclusiveIdentitiesConfigProp));

	[Sharpen.JavaName("MULTI_VALUE_SEPARATORS")] public const string MultiValueSeparators = " ,";

	[Sharpen.JavaName("PATH_MACRO_CHAR")] public const char PathMacroChar = '%';

	[Sharpen.JavaName("LOCAL_HOME_MACRO")] public const char LocalHomeMacro = 'd';

	[Sharpen.JavaName("LOCAL_USER_MACRO")] public const char LocalUserMacro = 'u';

	[Sharpen.JavaName("LOCAL_HOST_MACRO")] public const char LocalHostMacro = 'l';

	[Sharpen.JavaName("REMOTE_HOST_MACRO")] public const char RemoteHostMacro = 'h';

	[Sharpen.JavaName("REMOTE_USER_MACRO")] public const char RemoteUserMacro = 'r';

	// Extra - not part of the standard
	[Sharpen.JavaName("REMOTE_PORT_MACRO")] public const char RemotePortMacro = 'p';

	internal sealed class LazyDefaultConfigFileHolder {
		[Sharpen.JavaName("CONFIG_FILE")] internal static readonly Path ConfigFile = PublicKeyEntry.GetDefaultKeysFolderPath().Resolve(StdConfigFilename);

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
		Host = pattern;
		HostName = host;
		Port = port;
		SetUsername(username);
		ProxyJump = proxyJump;
	}

	/// <summary>
	/// Merges that into this via underride. That is, any value present in this entry takes precedence over the given
	/// entry. Only this object is modified. The given entry remains unchanged.
	/// </summary>
	/// <param name="that">The HostConfigEntry to merge.</param>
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
				if (key.EqualsIgnoreCase(IdentityFileConfigProp) || key.EqualsIgnoreCase(CertificateFileConfigProp)) {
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

	/// <summary>The pattern(s) represented by this entry</summary>
	/// <value>The pattern(s) represented by this entry</value>
	public virtual string Host {
		get {
			return host;
		}
		set {
			this.host = value;
			Patterns = HostPatternsHolder.ParsePatterns(ParseConfigValue(value));
		}
	}

	public virtual void SetHost(Collection<string> patterns) {
		this.host = GenericUtils.Join<string>(ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(patterns, "No patterns"), ',');
		Patterns = HostPatternsHolder.ParsePatterns(patterns);
	}

	/// <summary>The effective host name to connect to if the pattern matches</summary>
	/// <value>The effective host name to connect to if the pattern matches</value>
	public virtual string HostName {
		get {
			return hostName;
		}
		set {
			this.hostName = value;
			SetProperty(HostNameConfigProp, value);
		}
	}

	/// <summary>A port override - if positive</summary>
	/// <value>A port override - if positive</value>
	public virtual int Port {
		get {
			return port;
		}
		set {
			this.port = value;
			if (value <= 0) {
				properties.Remove(PortConfigProp);
			}
			else {
				SetProperty(PortConfigProp, Strings.ValueOf(value));
			}
		}
	}

	/// <summary>A username override - if not <c>null</c>/empty</summary>
	/// <value>A username override - if not <c>null</c>/empty</value>
	public virtual string Username => username;

	public virtual void SetUsername(string username) {
		this.username = username;
		SetProperty(UserConfigProp, username);
	}

	/// <summary>The host to use as a proxy</summary>
	/// <value>the host to use as a proxy</value>
	public virtual string ProxyJump {
		get {
			return proxyJump;
		}
		set {
			this.proxyJump = value;
			SetProperty(ProxyJumpConfigProp, value);
		}
	}

	/// <summary>The current identities file paths - may be <c>null</c>/empty</summary>
	/// <value>The current identities file paths - may be <c>null</c>/empty</value>
	public virtual Collection<string> Identities {
		get {
			return identities;
		}
		set {
			this.identities.Clear();
			properties.Remove(IdentityFileConfigProp);
			if (value != null) {
				value.ForEach(new ConsumerLambda<string>((a0_) => this.AddIdentity(a0_)));
			}
		}
	}

	/// <param name="path">A <c>Path</c> to a file that contains an identity key - never <c>null</c></param>
	public virtual void AddIdentity(Path path) {
		AddIdentity(Objects.RequireNonNull<Path>(path, "No path").ToAbsolutePath().Normalize().ToString());
	}

	/// <summary>Adds a path to an identity file</summary>
	/// <param name="id">The identity path to add - never <c>null</c></param>
	public virtual void AddIdentity(string id) {
		string path = ValidateUtils.HasContent(id, "No identity provided");
		identities.Add(path);
		AppendPropertyValue(IdentityFileConfigProp, id);
	}

	/// <summary><c>true</c> if must use only the identities in this entry</summary>
	/// <value><c>true</c> if must use only the identities in this entry</value>
	public virtual bool IsIdentitiesOnly {
		get {
			return (exclusiveIdentites == null) ? DefaultExclusiveIdentities : exclusiveIdentites.Value;
		}
		set {
			exclusiveIdentites = value;
			SetProperty(ExclusiveIdentitiesConfigProp, Boolean.ToString(value));
		}
	}

	/// <summary>
	/// A <c>Map</c> of extra properties that have been read - may be <c>null</c>/empty, or even contain some
	///         values that have been parsed and set as members of the entry (e.g., host, port, etc.). Note:
	///         multi-valued keys use a comma-separated list of values
	/// </summary>
	/// <value>
	/// A <c>Map</c> of extra properties that have been read - may be <c>null</c>/empty, or even contain some
	///         values that have been parsed and set as members of the entry (e.g., host, port, etc.). Note:
	///         multi-valued keys use a comma-separated list of values
	/// </value>
	public virtual Map<string, string> Properties {
		get {
			return properties;
		}
		set {
			this.properties.Clear();
			if (value != null) {
				this.properties.PutAll(value);
			}
		}
	}

	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <returns>Property value or <c>null</c> if no such property</returns>
	/// <seealso cref="HostConfigEntry.GetProperty"/>
	public virtual string GetProperty(string name) {
		return GetProperty(name, null);
	}

	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <param name="defaultValue">Default value to return if no such property</param>
	/// <returns>The property value or the default one if no such property</returns>
	public virtual string GetProperty(string name, string defaultValue) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		Map<string, string> props = Properties;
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

	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <param name="valsList">The available values for the property</param>
	/// <seealso cref="HostConfigEntry.HostNameConfigProp"/>
	/// <seealso cref="HostConfigEntry.PortConfigProp"/>
	/// <seealso cref="HostConfigEntry.UserConfigProp"/>
	/// <seealso cref="HostConfigEntry.IdentityFileConfigProp"/>
	public virtual void ProcessProperty(string name, Collection<string> valsList) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		string joinedValue = GenericUtils.Join<string>(valsList, ',');
		if (HostNameConfigProp.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target hosts N/A: %s", joinedValue);
			HostName = joinedValue;
		}
		else if (PortConfigProp.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target ports N/A: %s", joinedValue);
			int newValue = Integer.ParseInt(joinedValue);
			ValidateUtils.CheckTrue(newValue > 0, "Bad new port value: %d", newValue);
			Port = newValue;
		}
		else if (UserConfigProp.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) == 1, "Multiple target users N/A: %s", joinedValue);
			SetUsername(joinedValue);
		}
		else if (IdentityFileConfigProp.EqualsIgnoreCase(key)) {
			ValidateUtils.CheckTrue(GenericUtils.Size(valsList) > 0, "No identity files specified");
			foreach (string id in valsList) {
				AddIdentity(id);
			}
		}
		else if (ExclusiveIdentitiesConfigProp.EqualsIgnoreCase(key)) {
			IsIdentitiesOnly = ConfigFileReaderSupport.ParseBooleanValue(ValidateUtils.CheckNotNullAndNotEmpty(joinedValue, "No identities option value"));
		}
		else if (ProxyJumpConfigProp.EqualsIgnoreCase(key)) {
			ProxyJump = joinedValue;
		}
		else if (CertificateFileConfigProp.EqualsIgnoreCase(key)) {
			AppendPropertyValue(key, joinedValue);
		}
		else {
			properties.Put(key, joinedValue);
			// Default is to overwrite any previous value. Only identities
		}
	}

	/// <summary>
	/// Appends a value using a comma to an existing one. If no previous value then same as calling
	/// <see cref="HostConfigEntry.SetProperty"/>.
	/// </summary>
	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <param name="value">The value to be appended - ignored if <c>null</c>/empty</param>
	/// <returns>The value before appending - <c>null</c> if no previous value</returns>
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

	/// <summary>Sets / Replaces the property value</summary>
	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <param name="value">
	/// Property value - if <c>null</c>/empty then <see cref="HostConfigEntry.RemoveProperty"/> is called
	/// </param>
	/// <returns>The previous property value - <c>null</c> if no such name</returns>
	public virtual string SetProperty(string name, string value) {
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			return RemoveProperty(name);
		}
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		return properties.Put(key, value);
	}

	/// <param name="name">Property name - never <c>null</c>/empty</param>
	/// <returns>The removed property value - <c>null</c> if no such property name</returns>
	public virtual string RemoveProperty(string name) {
		string key = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		Map<string, string> props = Properties;
		if (MapEntryUtils.IsEmpty(props)) {
			return null;
		}
		else {
			return props.Remove(key);
		}
	}

	public virtual A Append<A>(A sb) where A : Appendable {
		sb.Append(Strings.Chars(HostConfigProp)).Append(' ').Append(Strings.Chars(ValidateUtils.CheckNotNullAndNotEmpty(Host, "No host pattern"))).Append(Strings.Chars(IoUtils.Eol));
		AppendNonEmptyProperty<A>(sb, HostNameConfigProp, HostName);
		AppendNonEmptyPort<A>(sb, PortConfigProp, Port);
		AppendNonEmptyProperty<A>(sb, UserConfigProp, Username);
		AppendNonEmptyValues(sb, IdentityFileConfigProp, Identities);
		if (exclusiveIdentites != null) {
			AppendNonEmptyProperty<A>(sb, ExclusiveIdentitiesConfigProp, ConfigFileReaderSupport.YesNoValueOf(exclusiveIdentites.Value));
		}
		AppendNonEmptyProperties<A>(sb, Properties);
		return sb;
	}

	public override string ToString() {
		return Host + ": " + Username + "@" + HostName + ":" + Port;
	}

	/// <typeparam name="A">The <c>Appendable</c> type</typeparam>
	/// <param name="sb">The target appender</param>
	/// <param name="name">The property name - never <c>null</c>/empty</param>
	/// <param name="port">The port value - ignored if non-positive</param>
	/// <returns>The target appender after having appended (or not) the value</returns>
	/// <exception cref="System.IO.IOException">If failed to append the requested data</exception>
	/// <seealso cref="HostConfigEntry.AppendNonEmptyProperty"/>
	public static A AppendNonEmptyPort<A>(A sb, string name, int port) where A : Appendable {
		return AppendNonEmptyProperty<A>(sb, name, (port > 0) ? Integer.ToString(port) : null);
	}

	/// <summary>
	/// Appends the extra properties - while skipping the <see cref="HostConfigEntry.ExplicitProperties"/> ones
	/// </summary>
	/// <typeparam name="A">The <c>Appendable</c> type</typeparam>
	/// <param name="sb">The target appender</param>
	/// <param name="props">The <c>Map</c> of properties - ignored if <c>null</c>/empty</param>
	/// <returns>The target appender after having appended (or not) the value</returns>
	/// <exception cref="System.IO.IOException">If failed to append the requested data</exception>
	/// <seealso cref="HostConfigEntry.AppendNonEmptyProperty"/>
	public static A AppendNonEmptyProperties<A>(A sb, Map<string, string> props) where A : Appendable {
		if (MapEntryUtils.IsEmpty(props)) {
			return sb;
		}
		// Cannot use forEach because of the IOException being thrown by appendNonEmptyProperty
		foreach (Map.Entry<string, string> pe in props.EntrySet()) {
			string name = pe.GetKey();
			if (ExplicitProperties.Contains(name)) {
				continue;
			}
			AppendNonEmptyProperty<A>(sb, name, pe.GetValue());
		}
		return sb;
	}

	/// <typeparam name="A">The <c>Appendable</c> type</typeparam>
	/// <param name="sb">The target appender</param>
	/// <param name="name">The property name - never <c>null</c>/empty</param>
	/// <param name="value">
	/// The property value - ignored if <c>null</c>. Note: if the string representation of
	///                     the value contains any commas, they are assumed to indicate a multi-valued property which is
	///                     broken down to individual lines - one per value.
	/// </param>
	/// <returns>The target appender after having appended (or not) the value</returns>
	/// <exception cref="System.IO.IOException">If failed to append the requested data</exception>
	/// <seealso cref="HostConfigEntry.AppendNonEmptyValues"/>
	public static A AppendNonEmptyProperty<A>(A sb, string name, object value) where A : Appendable {
		string s = Objects.ToString(value, null);
		string[] vals = GenericUtils.Split(s, ',');
		return AppendNonEmptyValues<A>(sb, name, (object[])vals);
	}

	/// <typeparam name="A">The <c>Appendable</c> type</typeparam>
	/// <param name="sb">The target appender</param>
	/// <param name="name">The property name - never <c>null</c>/empty</param>
	/// <param name="values">The values to be added - one per line - ignored if <c>null</c>/empty</param>
	/// <returns>The target appender after having appended (or not) the value</returns>
	/// <exception cref="System.IO.IOException">If failed to append the requested data</exception>
	/// <seealso cref="HostConfigEntry.AppendNonEmptyValues"/>
	public static A AppendNonEmptyValues<A>(A sb, string name, params object[] values) where A : Appendable {
		return AppendNonEmptyValues(sb, name, GenericUtils.IsEmpty<object>(values) ? Collections.EmptyList<object>() : Arrays.AsList<object>(values));
	}

	/// <typeparam name="A">The <c>Appendable</c> type</typeparam>
	/// <param name="sb">The target appender</param>
	/// <param name="name">The property name - never <c>null</c>/empty</param>
	/// <param name="values">The values to be added - one per line - ignored if <c>null</c>/empty</param>
	/// <returns>The target appender after having appended (or not) the value</returns>
	/// <exception cref="System.IO.IOException">If failed to append the requested data</exception>
	public static A AppendNonEmptyValues<A, T0_>(A sb, string name, Collection<T0_> values) where A : Appendable {
		string k = ValidateUtils.CheckNotNullAndNotEmpty(name, "No property name");
		if (GenericUtils.IsEmpty(values)) {
			return sb;
		}
		foreach (object v in values) {
			sb.Append(Strings.Chars("    ")).Append(Strings.Chars(k)).Append(' ').Append(Strings.Chars(Objects.ToString(v))).Append(Strings.Chars(IoUtils.Eol));
		}
		return sb;
	}

	/// <summary>Locates all the matching entries for a give host name / address</summary>
	/// <param name="host">The host name / address - ignored if <c>null</c>/empty</param>
	/// <param name="entries">The <see cref="HostConfigEntry"/>-ies to scan - ignored if <c>null</c>/empty</param>
	/// <returns>A <c>List</c> of all the matching entries</returns>
	/// <seealso cref="HostPatternsHolder.IsHostMatch"/>
	public static List<HostConfigEntry> FindMatchingEntries(string host, params HostConfigEntry[] entries) {
		if (GenericUtils.IsEmpty(Strings.Chars(host)) || GenericUtils.IsEmpty<HostConfigEntry>(entries)) {
			return Collections.EmptyList<HostConfigEntry>();
		}
		else {
			return FindMatchingEntries(host, Arrays.AsList<HostConfigEntry>(entries));
		}
	}

	/// <summary>Locates all the matching entries for a give host name / address</summary>
	/// <param name="host">The host name / address - ignored if <c>null</c>/empty</param>
	/// <param name="entries">The <see cref="HostConfigEntry"/>-ies to scan - ignored if <c>null</c>/empty</param>
	/// <returns>A <c>List</c> of all the matching entries</returns>
	/// <seealso cref="HostPatternsHolder.IsHostMatch"/>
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

	/// <param name="entries">The entries - ignored if <c>null</c>/empty</param>
	/// <returns>A <see cref="IHostConfigEntryResolver"/> wrapper using the entries</returns>
	public static IHostConfigEntryResolver ToHostConfigEntryResolver<T0_>(Collection<T0_> entries) where T0_ : HostConfigEntry {
		if (GenericUtils.IsEmpty(entries)) {
			return IHostConfigEntryResolver.Empty;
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
				string temp = entry.HostName;
				// Remember that this was null above.
				if (temp == null || temp.IsEmpty()) {
					entry.HostName = host;
				}
				else {
					entry.HostName = SubstituteHostName(temp, host);
				}
				temp = entry.Username;
				if (temp == null || temp.IsEmpty()) {
					entry.SetUsername(OsUtils.GetCurrentUser());
				}
				if (entry.Port < 1) {
					entry.Port = SshConstants.DefaultPort;
				}
				// Resolve file names
				Collection<string> identities = entry.Identities;
				if (!GenericUtils.IsEmpty(identities)) {
					identities = new ArrayList<string>(identities);
					entry.Identities = Collections.EmptyList<string>();
					foreach (string id in identities) {
						entry.AddIdentity(ResolveIdentityFilePath(id, entry.HostName, entry.Port, entry.Username));
					}
				}
				// Same for CertificateFile
				string certificateFiles = entry.GetProperty(CertificateFileConfigProp);
				if (!GenericUtils.IsEmpty(Strings.Chars(certificateFiles))) {
					entry.RemoveProperty(CertificateFileConfigProp);
					string[] split = certificateFiles.SplitRegex(",");
					List<string> resolved = new ArrayList<string>(split.Length);
					foreach (string raw in split) {
						resolved.Add(ResolveIdentityFilePath(raw, entry.HostName, entry.Port, entry.Username));
					}
					entry.ProcessProperty(CertificateFileConfigProp, resolved);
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

	/// <summary>Reads configuration entries</summary>
	/// <param name="rdr">The <c>BufferedReader</c> to use</param>
	/// <returns>The <c>List</c> of read <see cref="HostConfigEntry"/>-ies</returns>
	/// <exception cref="System.IO.IOException">If failed to parse the read configuration</exception>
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
			int pos = line.IndexOfOrdinal(ConfigFileReaderSupport.CommentChar);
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
			if (HostConfigProp.EqualsIgnoreCase(key)) {
				if (GenericUtils.IsEmpty(valsList)) {
					throw new StreamCorruptedException("Missing host pattern(s) at line " + lineNumber + ": " + line);
				}
				if (curEntry != null) {
					entries.Add(curEntry);
				}
				curEntry = new HostConfigEntry();
				curEntry.SetHost(valsList);
			}
			else if (MatchConfigProp.EqualsIgnoreCase(key)) {
				throw new StreamCorruptedException("Currently not able to process Match sections");
			}
			else if (curEntry == null) {
				// Properties that occur before the first Host or Match keyword are a kind of global entry.
				curEntry = new HostConfigEntry();
				curEntry.SetHost(Collections.SingletonList<string>(HostPatternsHolder.AllHostsPattern));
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

	/// <summary>Checks if this is a multi-value - allow space and comma</summary>
	/// <param name="value">The value - ignored if <c>null</c>/empty (after trimming)</param>
	/// <returns>A <c>List</c> of the encountered values</returns>
	public static List<string> ParseConfigValue(string value) {
		string s = GenericUtils.ReplaceWhitespaceAndTrim(value);
		if (GenericUtils.IsEmpty(Strings.Chars(s))) {
			return Collections.EmptyList<string>();
		}
		for (int index = 0; index < MultiValueSeparators.Length; index++) {
			char sep = MultiValueSeparators[index];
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
				if (ch == PathUtils.HomeTildeChar) {
					ValidateUtils.CheckTrue((curPos == 0) && (index == 0), "Home tilde must be first: %s", id);
					PathUtils.AppendUserHome(sb);
				}
				else if (ch == PathMacroChar) {
					curPos++;
					ValidateUtils.CheckTrue(curPos < elem.Length, "Missing macro modifier in %s", id);
					ch = elem[curPos];
					switch (ch) {
					case PathMacroChar:
						sb.Append(ch);
						break;
					case LocalHomeMacro:
						ValidateUtils.CheckTrue((curPos == 1) && (index == 0), "Home macro must be first: %s", id);
						PathUtils.AppendUserHome(sb);
						break;
					case LocalUserMacro:
						sb.Append(OsUtils.GetCurrentUser());
						break;
					case LocalHostMacro:
						{
							InetAddress address = Objects.RequireNonNull<InetAddress>(InetAddress.GetLocalHost(), "No local address");
							sb.Append(ValidateUtils.CheckNotNullAndNotEmpty(address.GetHostName(), "No local name"));
							break;
						}
					case RemoteHostMacro:
						sb.Append(ValidateUtils.CheckNotNullAndNotEmpty(host, "No remote host provided"));
						break;
					case RemoteUserMacro:
						sb.Append(ValidateUtils.HasContent(username, "No remote user provided"));
						break;
					case RemotePortMacro:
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
		int j = host.IndexOfOrdinal(PathMacroChar);
		if (j < 0) {
			return host;
		}
		StringBuilder result = new StringBuilder(len);
		result.Append(host.SubstringTo(0, j));
		for (int i = j; i < len; i++) {
			char ch = host[i];
			if (ch == PathMacroChar) {
				i++;
				ValidateUtils.CheckTrue(i < len, "Missing macro modifier in hostname %s", host);
				ch = host[i];
				switch (ch) {
				case PathMacroChar:
					result.Append(ch);
					break;
				case RemoteHostMacro:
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

	/// <returns>The default <c>Path</c> location of the OpenSSH hosts entries configuration file</returns>
	public static Path GetDefaultHostConfigFile() {
		return HostConfigEntry.LazyDefaultConfigFileHolder.ConfigFile;
	}
}
