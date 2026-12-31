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
namespace SshdSharp.Client.Keyverifier;

using Sharpen;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KnownHostEntry = SshdSharp.Client.Config.Hosts.KnownHostEntry;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;

/// <summary>
/// Monitors the <c>~/.ssh/known_hosts</c> file of the user currently running the client, updating and re-loading it if
/// necessary. It also (optionally) enforces the same permissions regime as <c>OpenSSH</c>.
/// </summary>
public class DefaultKnownHostsServerKeyVerifier : KnownHostsServerKeyVerifier {
	private readonly bool strict;

	public DefaultKnownHostsServerKeyVerifier(IServerKeyVerifier @delegate) : this(@delegate, true) {
	}

	public DefaultKnownHostsServerKeyVerifier(IServerKeyVerifier @delegate, bool strict) : this(@delegate, strict, KnownHostEntry.GetDefaultKnownHostsFile(), IoUtils.GetLinkOptions(true)) {
	}

	public DefaultKnownHostsServerKeyVerifier(IServerKeyVerifier @delegate, bool strict, File file) : this(@delegate, strict, Objects.RequireNonNull<File>(file, "No file provided").ToPath(), IoUtils.GetLinkOptions(true)) {
	}

	public DefaultKnownHostsServerKeyVerifier(IServerKeyVerifier @delegate, bool strict, global::Sharpen.Path file, params LinkOption[] options) : base(@delegate, file, options) {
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

	protected internal override List<KnownHostsServerKeyVerifier.HostEntryPair> ReloadKnownHosts(IClientSession session, global::Sharpen.Path file) {
		if (IsStrict) {
			if (log.IsDebugEnabled()) {
				log.Debug("reloadKnownHosts({}) check permissions", file);
			}
			Map.Entry<string, object> violation = ModifiableFileWatcher.ValidateStrictConfigFilePermissions(file);
			if (violation != null) {
				log.Warn("reloadKnownHosts({}) invalid file permissions: {}", file, violation.GetKey());
				UpdateReloadAttributes();
				return Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>();
			}
		}
		return base.ReloadKnownHosts(session, file);
	}
}
