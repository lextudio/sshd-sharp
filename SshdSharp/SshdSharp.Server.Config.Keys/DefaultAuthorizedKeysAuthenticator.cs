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
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IUsernameHolder = SshdSharp.Common.Auth.IUsernameHolder;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Monitors the <c>~/.ssh/authorized_keys</c> file of the user currently running the server, re-loading it if
/// necessary. It also (optionally) enforces the same permissions regime as <c>OpenSSH</c> does for the file
/// permissions. By default also compares the current username with the authenticated one.
/// </summary>
public class DefaultAuthorizedKeysAuthenticator : AuthorizedKeysAuthenticator, IUsernameHolder {
	/// <summary>The default instance that enforces the same permissions regime as <c>OpenSSH</c></summary>
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultAuthorizedKeysAuthenticator Instance = new DefaultAuthorizedKeysAuthenticator(true);

	private readonly bool strict;

	private readonly string user;

	/// <param name="strict">
	/// If <c>true</c> then makes sure that the containing folder has 0700 access and the file 0600.
	///               Note: for Windows it does not check these permissions
	/// </param>
	public DefaultAuthorizedKeysAuthenticator(bool strict) : this(OsUtils.GetCurrentUser(), strict) {
	}

	public DefaultAuthorizedKeysAuthenticator(string user, bool strict) : this(user, AuthorizedKeysAuthenticator.GetDefaultAuthorizedKeysFile(), strict) {
	}

	public DefaultAuthorizedKeysAuthenticator(global::Sharpen.Path path, bool strict, params LinkOption[] options) : this(OsUtils.GetCurrentUser(), path, strict, options) {
	}

	public DefaultAuthorizedKeysAuthenticator(string user, global::Sharpen.Path path, bool strict, params LinkOption[] options) : base(path, options) {
		this.user = ValidateUtils.HasContent(user, "No username provided");
		this.strict = strict;
	}

	public string Username => user;

	public bool IsStrict => strict;

	protected internal override bool IsValidUsername(string username, IServerSession session) {
		if (!base.IsValidUsername(username, session)) {
			return false;
		}
		string expected = Username;
		return username.Equals(expected);
	}

	protected internal override Collection<AuthorizedKeyEntry> ReloadAuthorizedKeys(global::Sharpen.Path path, string username, IServerSession session) {
		if (IsStrict) {
			if (log.IsDebugEnabled()) {
				log.Debug("reloadAuthorizedKeys({})[{}] check permissions of {}", username, session, path);
			}
			Map.Entry<string, object> violation = KeyUtils.ValidateStrictKeyFilePermissions(path);
			if (violation != null) {
				log.Warn("reloadAuthorizedKeys({})[{}] invalid file={} permissions: {}", username, session, path, violation.GetKey());
				UpdateReloadAttributes();
				return Collections.EmptyList<AuthorizedKeyEntry>();
			}
		}
		return base.ReloadAuthorizedKeys(path, username, session);
	}

	/// <param name="path">The <c>Path</c> to be validated</param>
	/// <param name="perms">The current <c>PosixFilePermission</c>s</param>
	/// <param name="excluded">The permissions not allowed to exist</param>
	/// <returns>The original path</returns>
	/// <exception cref="System.IO.IOException">If an excluded permission appears in the current ones</exception>
	protected internal virtual global::Sharpen.Path ValidateFilePath(global::Sharpen.Path path, Collection<PosixFilePermission> perms, Collection<PosixFilePermission> excluded) {
		PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, excluded);
		if (p != null) {
			string filePath = path.ToString();
			throw new FileSystemException(filePath, filePath, "File not allowed to have " + p + " permission: " + filePath);
		}
		return path;
	}
}
