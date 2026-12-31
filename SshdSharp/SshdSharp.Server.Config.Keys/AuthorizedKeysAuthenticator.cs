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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IPublicKeyEntryResolver = SshdSharp.Common.Config.Keys.IPublicKeyEntryResolver;
using IPublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.IPublickeyAuthenticator;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using RejectAllPublickeyAuthenticator = SshdSharp.Server.Auth.Pubkey.RejectAllPublickeyAuthenticator;

/// <summary>
/// Uses the authorized keys file to implement <see cref="IPublickeyAuthenticator"/> while automatically re-loading the keys if
/// the file has changed when a new authentication request is received. Note: by default, the only validation of
/// the username is that it is not <c>null</c>/empty - see <see cref="AuthorizedKeysAuthenticator.IsValidUsername"/>
/// </summary>
public class AuthorizedKeysAuthenticator : ModifiableFileWatcher, IPublickeyAuthenticator {
	/// <summary>Standard OpenSSH authorized keys file name</summary>
	[Sharpen.JavaName("STD_AUTHORIZED_KEYS_FILENAME")] public const string StdAuthorizedKeysFilename = "authorized_keys";

	internal sealed class LazyDefaultAuthorizedKeysFileHolder {
		[Sharpen.JavaName("KEYS_FILE")] internal static readonly global::Sharpen.Path KeysFile = PublicKeyEntry.GetDefaultKeysFolderPath().Resolve(StdAuthorizedKeysFilename);

		internal LazyDefaultAuthorizedKeysFileHolder() {
			throw new System.NotSupportedException("No instance allowed");
		}
	}

	private readonly AtomicReference<IPublickeyAuthenticator> delegateHolder = new AtomicReference<IPublickeyAuthenticator>(RejectAllPublickeyAuthenticator.Instance);

	public AuthorizedKeysAuthenticator(global::Sharpen.Path file) : this(file, IoUtils.GetLinkOptions(false)) {
	}

	public AuthorizedKeysAuthenticator(global::Sharpen.Path file, params LinkOption[] options) : base(file, options) {
	}

	public virtual bool Authenticate(string username, PublicKey key, IServerSession session) {
		bool debugEnabled = log.IsDebugEnabled();
		if (!IsValidUsername(username, session)) {
			if (debugEnabled) {
				log.Debug("authenticate({})[{}][{}] invalid user name - file = {}", username, session, key.GetAlgorithm(), Path);
			}
			return false;
		}
		try {
			IPublickeyAuthenticator @delegate = Objects.RequireNonNull<IPublickeyAuthenticator>(ResolvePublickeyAuthenticator(username, session), "No delegate");
			bool accepted = @delegate.Authenticate(username, key, session);
			if (debugEnabled) {
				log.Debug("authenticate({})[{}][{}] invalid user name - accepted={} from file = {}", username, session, key.GetAlgorithm(), accepted, Path);
			}
			return accepted;
		}
		catch (System.Exception e) {
			Debug("authenticate({})[{}] failed ({}) to authenticate {} key from {}: {}", username, session, e.GetType().GetSimpleName(), key.GetAlgorithm(), Path, e.Message, e);
			return false;
		}
	}

	protected internal virtual bool IsValidUsername(string username, IServerSession session) {
		return GenericUtils.IsNotEmpty(Strings.Chars(username));
	}

	protected internal virtual IPublickeyAuthenticator ResolvePublickeyAuthenticator(string username, IServerSession session) {
		if (CheckReloadRequired()) {
			/*
			 * Start fresh - NOTE: if there is any error then we want to reject all attempts since we don't want to
			 * remain with the previous data - safer that way
			 */
			delegateHolder.Set(RejectAllPublickeyAuthenticator.Instance);
			global::Sharpen.Path path = Path;
			if (Exists()) {
				Collection<AuthorizedKeyEntry> entries = ReloadAuthorizedKeys(path, username, session);
				if (GenericUtils.Size(entries) > 0) {
					IPublickeyAuthenticator authDelegate = CreateDelegateAuthenticator(username, session, path, entries, FallbackPublicKeyEntryResolver);
					delegateHolder.Set(authDelegate);
				}
			}
			else {
				log.Info("resolvePublickeyAuthenticator({})[{}] no authorized keys file at {}", username, session, path);
			}
		}
		return delegateHolder.Get();
	}

	protected internal virtual IPublickeyAuthenticator CreateDelegateAuthenticator(string username, IServerSession session, global::Sharpen.Path path, Collection<AuthorizedKeyEntry> entries, IPublicKeyEntryResolver fallbackResolver) {
		return IPublickeyAuthenticator.FromAuthorizedEntries(path, session, entries, fallbackResolver);
	}

	protected internal virtual IPublicKeyEntryResolver FallbackPublicKeyEntryResolver => IPublicKeyEntryResolver.Ignoring;

	protected internal virtual Collection<AuthorizedKeyEntry> ReloadAuthorizedKeys(global::Sharpen.Path path, string username, IServerSession session) {
		Collection<AuthorizedKeyEntry> entries = AuthorizedKeyEntry.ReadAuthorizedKeys(path);
		log.Info("reloadAuthorizedKeys({})[{}] loaded {} keys from {}", username, session, GenericUtils.Size(entries), path);
		UpdateReloadAttributes();
		return entries;
	}

	/// <returns>The default <c>Path</c> location of the OpenSSH authorized keys file</returns>
	public static global::Sharpen.Path GetDefaultAuthorizedKeysFile() {
		return AuthorizedKeysAuthenticator.LazyDefaultAuthorizedKeysFileHolder.KeysFile;
	}

	/// <summary>Reads read the contents of the default OpenSSH <c>authorized_keys</c> file</summary>
	/// <param name="options">The <c>OpenOption</c>s to use when reading the file</param>
	/// <returns>
	/// A <c>List</c> of all the <see cref="AuthorizedKeyEntry"/>-ies found there - or empty if file does
	///                     not exist
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to read keys from file</exception>
	public static List<AuthorizedKeyEntry> ReadDefaultAuthorizedKeys(params OpenOption[] options) {
		global::Sharpen.Path keysFile = GetDefaultAuthorizedKeysFile();
		if (Files.Exists(keysFile, IoUtils.EmptyLinkOptions)) {
			return AuthorizedKeyEntry.ReadAuthorizedKeys(keysFile);
		}
		else {
			return Collections.EmptyList<AuthorizedKeyEntry>();
		}
	}
}
