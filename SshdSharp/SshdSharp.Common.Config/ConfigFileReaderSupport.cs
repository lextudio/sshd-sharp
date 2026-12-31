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
namespace SshdSharp.Common.Config;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using NoCloseReader = SshdSharp.Common.Util.Io.Input.NoCloseReader;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;

/// <seealso href="https://www.freebsd.org/cgi/man.cgi?query=ssh_config&amp;sektion=5"/>
public sealed class ConfigFileReaderSupport {
	[Sharpen.JavaName("COMMENT_CHAR")] public const char CommentChar = '#';

	[Sharpen.JavaName("COMPRESSION_PROP")] public const string CompressionProp = "Compression";

	[Sharpen.JavaName("DEFAULT_COMPRESSION")] public static readonly string DefaultCompression = CompressionConfigValue.No.Name;

	[Sharpen.JavaName("MAX_SESSIONS_CONFIG_PROP")] public const string MaxSessionsConfigProp = "MaxSessions";

	[Sharpen.JavaName("DEFAULT_MAX_SESSIONS")] public const int DefaultMaxSessions = 10;

	[Sharpen.JavaName("PUBKEY_AUTH_CONFIG_PROP")] public const string PubkeyAuthConfigProp = "PubkeyAuthentication";

	[Sharpen.JavaName("DEFAULT_PUBKEY_AUTH")] public const string DefaultPubkeyAuth = "yes";

	[Sharpen.JavaName("DEFAULT_PUBKEY_AUTH_VALUE")] public static readonly bool DefaultPubkeyAuthValue = ParseBooleanValue(DefaultPubkeyAuth);

	[Sharpen.JavaName("PASSWORD_AUTH_CONFIG_PROP")] public const string PasswordAuthConfigProp = "PasswordAuthentication";

	[Sharpen.JavaName("DEFAULT_PASSWORD_AUTH")] public const string DefaultPasswordAuth = "yes";

	[Sharpen.JavaName("DEFAULT_PASSWORD_AUTH_VALUE")] public static readonly bool DefaultPasswordAuthValue = ParseBooleanValue(DefaultPasswordAuth);

	[Sharpen.JavaName("KBD_INTERACTIVE_CONFIG_PROP")] public const string KbdInteractiveConfigProp = "KbdInteractiveAuthentication";

	[Sharpen.JavaName("DEFAULT_KBD_INTERACTIVE_AUTH")] public const string DefaultKbdInteractiveAuth = "yes";

	[Sharpen.JavaName("DEFAULT_KBD_INTERACTIVE_AUTH_VALUE")] public static readonly bool DefaultKbdInteractiveAuthValue = ParseBooleanValue(DefaultKbdInteractiveAuth);

	[Sharpen.JavaName("PREFERRED_AUTHS_CONFIG_PROP")] public const string PreferredAuthsConfigProp = "PreferredAuthentications";

	[Sharpen.JavaName("LISTEN_ADDRESS_CONFIG_PROP")] public const string ListenAddressConfigProp = "ListenAddress";

	[Sharpen.JavaName("DEFAULT_BIND_ADDRESS")] public const string DefaultBindAddress = "0.0.0.0";

	[Sharpen.JavaName("PORT_CONFIG_PROP")] public const string PortConfigProp = "Port";

	[Sharpen.JavaName("KEEP_ALIVE_CONFIG_PROP")] public const string KeepAliveConfigProp = "TCPKeepAlive";

	[Sharpen.JavaName("DEFAULT_KEEP_ALIVE")] public const bool DefaultKeepAlive = true;

	[Sharpen.JavaName("USE_DNS_CONFIG_PROP")] public const string UseDnsConfigProp = "UseDNS";

	// NOTE: the usual default is TRUE
	[Sharpen.JavaName("DEFAULT_USE_DNS")] public const bool DefaultUseDns = true;

	[Sharpen.JavaName("AUTH_KEYS_FILE_CONFIG_PROP")] public const string AuthKeysFileConfigProp = "AuthorizedKeysFile";

	[Sharpen.JavaName("MAX_AUTH_TRIES_CONFIG_PROP")] public const string MaxAuthTriesConfigProp = "MaxAuthTries";

	[Sharpen.JavaName("DEFAULT_MAX_AUTH_TRIES")] public const int DefaultMaxAuthTries = 6;

	[Sharpen.JavaName("MAX_STARTUPS_CONFIG_PROP")] public const string MaxStartupsConfigProp = "MaxStartups";

	[Sharpen.JavaName("DEFAULT_MAX_STARTUPS")] public const int DefaultMaxStartups = 10;

	[Sharpen.JavaName("LOGIN_GRACE_TIME_CONFIG_PROP")] public const string LoginGraceTimeConfigProp = "LoginGraceTime";

	[Sharpen.JavaName("DEFAULT_LOGIN_GRACE_TIME")] public static readonly long DefaultLoginGraceTime = TimeUnit.SECONDS.ToMillis(120);

	[Sharpen.JavaName("KEY_REGENERATE_INTERVAL_CONFIG_PROP")] public const string KeyRegenerateIntervalConfigProp = "KeyRegenerationInterval";

	[Sharpen.JavaName("DEFAULT_REKEY_TIME_LIMIT")] public static readonly long DefaultRekeyTimeLimit = TimeUnit.HOURS.ToMillis(1L);

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	[Sharpen.JavaName("CIPHERS_CONFIG_PROP")] public const string CiphersConfigProp = "Ciphers";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	[Sharpen.JavaName("MACS_CONFIG_PROP")] public const string MacsConfigProp = "MACs";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	[Sharpen.JavaName("KEX_ALGORITHMS_CONFIG_PROP")] public const string KexAlgorithmsConfigProp = "KexAlgorithms";

	// see http://linux.die.net/man/5/ssh_config
	[Sharpen.JavaName("HOST_KEY_ALGORITHMS_CONFIG_PROP")] public const string HostKeyAlgorithmsConfigProp = "HostKeyAlgorithms";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	[Sharpen.JavaName("LOG_LEVEL_CONFIG_PROP")] public const string LogLevelConfigProp = "LogLevel";

	[Sharpen.JavaName("DEFAULT_LOG_LEVEL")] public static readonly LogLevelValue DefaultLogLevel = LogLevelValue.Info;

	// see https://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5
	[Sharpen.JavaName("SYSLOG_FACILITY_CONFIG_PROP")] public const string SyslogFacilityConfigProp = "SyslogFacility";

	[Sharpen.JavaName("DEFAULT_SYSLOG_FACILITY")] public static readonly SyslogFacilityValue DefaultSyslogFacility = SyslogFacilityValue.Auth;

	[Sharpen.JavaName("SUBSYSTEM_CONFIG_PROP")] public const string SubsystemConfigProp = "Subsystem";

	private ConfigFileReaderSupport() {
		throw new System.NotSupportedException("No instance");
	}

	public static Properties ReadConfigFile(Path path, params OpenOption[] options) {
		using (InputStream input = Files.NewInputStream(path, options))
		{
			return ReadConfigFile(input, true);
		}
	}

	public static Properties ReadConfigFile(URL url) {
		using (InputStream input = url.OpenStream())
		{
			return ReadConfigFile(input, true);
		}
	}

	public static Properties ReadConfigFile(InputStream input, bool okToClose) {
		using (Reader reader = new InputStreamReader(NoCloseInputStream.ResolveInputStream(input, okToClose), StandardCharsets.UTF_8))
		{
			return ReadConfigFile(reader, true);
		}
	}

	public static Properties ReadConfigFile(Reader reader, bool okToClose) {
		using (BufferedReader buf = new BufferedReader(NoCloseReader.ResolveReader(reader, okToClose)))
		{
			return ReadConfigFile(buf);
		}
	}

	/// <summary>
	/// Reads the configuration file contents into a <c>Properties</c> instance. Note: multiple keys value are
	/// concatenated using a comma - it is up to the caller to know which keys are expected to have multiple values and
	/// handle the split accordingly
	/// </summary>
	/// <param name="rdr">The <c>BufferedReader</c> for reading the file</param>
	/// <returns>The read properties</returns>
	/// <exception cref="System.IO.IOException">If failed to read or malformed content</exception>
	public static Properties ReadConfigFile(BufferedReader rdr) {
		Properties props = new Properties();
		int lineNumber = 1;
		for (string line = rdr.ReadLine(); line != null; line = rdr.ReadLine(), lineNumber++) {
			line = GenericUtils.ReplaceWhitespaceAndTrim(line);
			if (GenericUtils.IsEmpty(Strings.Chars(line))) {
				continue;
			}
			int pos = line.IndexOfOrdinal(CommentChar);
			if (pos == 0) {
				continue;
			}
			if (pos > 0) {
				line = line.SubstringTo(0, pos);
				line = line.TrimAscii();
			}
			/*
			 * Some options use '=', others use ' ' - try both NOTE: we do not validate the format for each option
			 * separately
			 */
			pos = line.IndexOfOrdinal(' ');
			if (pos < 0) {
				pos = line.IndexOfOrdinal('=');
			}
			if (pos < 0) {
				throw new StreamCorruptedException("No delimiter at line " + lineNumber + ": " + line);
			}
			string key = line.SubstringTo(0, pos);
			string value = line.Substring(pos + 1).TrimAscii();
			// see if need to concatenate multi-valued keys
			string prev = props.GetProperty(key);
			if (!GenericUtils.IsEmpty(Strings.Chars(prev))) {
				value = prev + "," + value;
			}
			props.SetProperty(key, value);
		}
		return props;
	}

	/// <param name="v">
	/// Checks if the value is &quot;yes&quot;, &quot;y&quot;, &quot;on&quot;, &quot;t&quot; or
	///           &quot;true&quot;.
	/// </param>
	/// <returns>The result - Note: <c>null</c>/empty values are interpreted as <c>false</c></returns>
	/// <seealso cref="PropertyResolverUtils.TrueValues"/>
	public static bool ParseBooleanValue(string v) {
		if (GenericUtils.IsEmpty(Strings.Chars(v))) {
			return false;
		}
		return PropertyResolverUtils.TrueValues.Contains(v);
	}

	/// <summary>Returns a &quot;yes&quot; or &quot;no&quot; value based on the input parameter</summary>
	/// <param name="flag">The required state</param>
	/// <returns>&quot;yes&quot; if <c>true</c>, &quot;no&quot; otherwise</returns>
	public static string YesNoValueOf(bool flag) {
		return flag ? "yes" : "no";
	}
}
