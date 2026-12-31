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
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;

/// <summary>
/// Monitors the <c>~/.ssh/config</c> file of the user currently running the client, re-loading it if necessary. It also
/// (optionally) enforces the same permissions regime as <c>OpenSSH</c>
/// </summary>
public class DefaultConfigFileHostEntryResolver : ConfigFileHostEntryResolver {
	/// <summary>The default instance that enforces the same permissions regime as <c>OpenSSH</c></summary>
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultConfigFileHostEntryResolver Instance = new DefaultConfigFileHostEntryResolver(true);

	private readonly bool strict;

	/// <param name="strict">
	/// If <c>true</c> then makes sure that the containing folder has 0700 access and the file 0644.
	///               Note: for Windows it does not check these permissions
	/// </param>
	/// <seealso cref="ModifiableFileWatcher.ValidateStrictConfigFilePermissions"/>
	public DefaultConfigFileHostEntryResolver(bool strict) : this(HostConfigEntry.GetDefaultHostConfigFile(), strict) {
	}

	public DefaultConfigFileHostEntryResolver(global::Sharpen.Path path, bool strict, params LinkOption[] options) : base(path, options) {
		this.strict = strict;
	}

	/// <summary>
	/// If <c>true</c> then makes sure that the containing folder has 0700 access and the file 0644.
	///         Note: for Windows it does not check these permissions
	/// </summary>
	/// <value>
	/// If <c>true</c> then makes sure that the containing folder has 0700 access and the file 0644.
	///         Note: for Windows it does not check these permissions
	/// </value>
	/// <seealso cref="ModifiableFileWatcher.ValidateStrictConfigFilePermissions"/>
	public bool IsStrict => strict;

	protected internal override List<HostConfigEntry> ReloadHostConfigEntries(global::Sharpen.Path path, string host, int port, string username, string proxyJump) {
		if (IsStrict) {
			if (log.IsDebugEnabled()) {
				log.Debug("reloadHostConfigEntries({}@{}:{}/{}) check permissions of {}", username, host, port, proxyJump, path);
			}
			Map.Entry<string, object> violation = ModifiableFileWatcher.ValidateStrictConfigFilePermissions(path);
			if (violation != null) {
				log.Warn("reloadHostConfigEntries({}@{}:{}/{}) invalid file={} permissions: {}", username, host, port, proxyJump, path, violation.GetKey());
				UpdateReloadAttributes();
				return Collections.EmptyList<HostConfigEntry>();
			}
		}
		return base.ReloadHostConfigEntries(path, host, port, username, proxyJump);
	}
}
