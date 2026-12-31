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
	public const char COMMENT_CHAR = '#';

	public const string COMPRESSION_PROP = "Compression";

	public static readonly string DEFAULT_COMPRESSION = CompressionConfigValue.NO.Name;

	public const string MAX_SESSIONS_CONFIG_PROP = "MaxSessions";

	public const int DEFAULT_MAX_SESSIONS = 10;

	public const string PUBKEY_AUTH_CONFIG_PROP = "PubkeyAuthentication";

	public const string DEFAULT_PUBKEY_AUTH = "yes";

	public static readonly bool DEFAULT_PUBKEY_AUTH_VALUE = ParseBooleanValue(DEFAULT_PUBKEY_AUTH);

	public const string PASSWORD_AUTH_CONFIG_PROP = "PasswordAuthentication";

	public const string DEFAULT_PASSWORD_AUTH = "yes";

	public static readonly bool DEFAULT_PASSWORD_AUTH_VALUE = ParseBooleanValue(DEFAULT_PASSWORD_AUTH);

	public const string KBD_INTERACTIVE_CONFIG_PROP = "KbdInteractiveAuthentication";

	public const string DEFAULT_KBD_INTERACTIVE_AUTH = "yes";

	public static readonly bool DEFAULT_KBD_INTERACTIVE_AUTH_VALUE = ParseBooleanValue(DEFAULT_KBD_INTERACTIVE_AUTH);

	public const string PREFERRED_AUTHS_CONFIG_PROP = "PreferredAuthentications";

	public const string LISTEN_ADDRESS_CONFIG_PROP = "ListenAddress";

	public const string DEFAULT_BIND_ADDRESS = "0.0.0.0";

	public const string PORT_CONFIG_PROP = "Port";

	public const string KEEP_ALIVE_CONFIG_PROP = "TCPKeepAlive";

	public const bool DEFAULT_KEEP_ALIVE = true;

	public const string USE_DNS_CONFIG_PROP = "UseDNS";

	// NOTE: the usual default is TRUE
	public const bool DEFAULT_USE_DNS = true;

	public const string AUTH_KEYS_FILE_CONFIG_PROP = "AuthorizedKeysFile";

	public const string MAX_AUTH_TRIES_CONFIG_PROP = "MaxAuthTries";

	public const int DEFAULT_MAX_AUTH_TRIES = 6;

	public const string MAX_STARTUPS_CONFIG_PROP = "MaxStartups";

	public const int DEFAULT_MAX_STARTUPS = 10;

	public const string LOGIN_GRACE_TIME_CONFIG_PROP = "LoginGraceTime";

	public static readonly long DEFAULT_LOGIN_GRACE_TIME = TimeUnit.SECONDS.ToMillis(120);

	public const string KEY_REGENERATE_INTERVAL_CONFIG_PROP = "KeyRegenerationInterval";

	public static readonly long DEFAULT_REKEY_TIME_LIMIT = TimeUnit.HOURS.ToMillis(1L);

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	public const string CIPHERS_CONFIG_PROP = "Ciphers";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	public const string MACS_CONFIG_PROP = "MACs";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	public const string KEX_ALGORITHMS_CONFIG_PROP = "KexAlgorithms";

	// see http://linux.die.net/man/5/ssh_config
	public const string HOST_KEY_ALGORITHMS_CONFIG_PROP = "HostKeyAlgorithms";

	// see http://manpages.ubuntu.com/manpages/precise/en/man5/sshd_config.5.html
	public const string LOG_LEVEL_CONFIG_PROP = "LogLevel";

	public static readonly LogLevelValue DEFAULT_LOG_LEVEL = LogLevelValue.INFO;

	// see https://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5
	public const string SYSLOG_FACILITY_CONFIG_PROP = "SyslogFacility";

	public static readonly SyslogFacilityValue DEFAULT_SYSLOG_FACILITY = SyslogFacilityValue.AUTH;

	public const string SUBSYSTEM_CONFIG_PROP = "Subsystem";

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
			int pos = line.IndexOfOrdinal(COMMENT_CHAR);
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
	/// <seealso cref="PropertyResolverUtils.TRUE_VALUES"/>
	public static bool ParseBooleanValue(string v) {
		if (GenericUtils.IsEmpty(Strings.Chars(v))) {
			return false;
		}
		return PropertyResolverUtils.TRUE_VALUES.Contains(v);
	}

	/// <summary>Returns a &quot;yes&quot; or &quot;no&quot; value based on the input parameter</summary>
	/// <param name="flag">The required state</param>
	/// <returns>&quot;yes&quot; if <c>true</c>, &quot;no&quot; otherwise</returns>
	public static string YesNoValueOf(bool flag) {
		return flag ? "yes" : "no";
	}
}
