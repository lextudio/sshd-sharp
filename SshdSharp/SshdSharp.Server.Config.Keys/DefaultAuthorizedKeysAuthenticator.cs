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
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using UsernameHolder = SshdSharp.Common.Auth.UsernameHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Monitors the {@code ~/.ssh/authorized_keys} file of the user currently running the server, re-loading it if
 * necessary. It also (optionally) enforces the same permissions regime as {@code OpenSSH} does for the file
 * permissions. By default also compares the current username with the authenticated one.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultAuthorizedKeysAuthenticator : AuthorizedKeysAuthenticator, UsernameHolder {
	/*
	 * The default instance that enforces the same permissions regime as {@code OpenSSH}
	 */
	public static readonly DefaultAuthorizedKeysAuthenticator INSTANCE = new DefaultAuthorizedKeysAuthenticator(true);

	private readonly bool strict;

	private readonly string user;

	/*
	 * @param strict If {@code true} then makes sure that the containing folder has 0700 access and the file 0600.
	 *               <B>Note:</B> for <I>Windows</I> it does not check these permissions
	 */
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

	protected internal override bool IsValidUsername(string username, ServerSession session) {
		if (!base.IsValidUsername(username, session)) {
			return false;
		}
		string expected = Username;
		return username.Equals(expected);
	}

	protected internal override Collection<AuthorizedKeyEntry> ReloadAuthorizedKeys(global::Sharpen.Path path, string username, ServerSession session) {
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

	/*
	 * @param  path        The {@link Path} to be validated
	 * @param  perms       The current {@link PosixFilePermission}s
	 * @param  excluded    The permissions <U>not</U> allowed to exist
	 * @return             The original path
	 * @throws IOException If an excluded permission appears in the current ones
	 */
	protected internal virtual global::Sharpen.Path ValidateFilePath(global::Sharpen.Path path, Collection<PosixFilePermission> perms, Collection<PosixFilePermission> excluded) {
		PosixFilePermission p = IoUtils.ValidateExcludedPermissions(perms, excluded);
		if (p != null) {
			string filePath = path.ToString();
			throw new FileSystemException(filePath, filePath, "File not allowed to have " + p + " permission: " + filePath);
		}
		return path;
	}
}
