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
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using ClientFactoryManager = SshdSharp.Client.ClientFactoryManager;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ConfigFileReaderSupport = SshdSharp.Common.Config.ConfigFileReaderSupport;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using KnownHostEntry = SshdSharp.Client.Config.Hosts.KnownHostEntry;
using KnownHostHashValue = SshdSharp.Client.Config.Hosts.KnownHostHashValue;
using Mac = SshdSharp.Common.Mac.Mac;
using ModifiableFileWatcher = SshdSharp.Common.Util.Io.ModifiableFileWatcher;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using PublicKeyEntry = SshdSharp.Common.Config.Keys.PublicKeyEntry;
using PublicKeyEntryResolver = SshdSharp.Common.Config.Keys.PublicKeyEntryResolver;
using Random = SshdSharp.Common.Random.Random;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UnsupportedSshPublicKey = SshdSharp.Common.Config.Keys.UnsupportedSshPublicKey;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class KnownHostsServerKeyVerifier : ModifiableFileWatcher, ServerKeyVerifier, global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor {
	/// <summary>
	/// Standard option used to indicate whether to use strict host key checking or not. Values may be
	/// &quot;yes/no&quot;, &quot;true/false&quot; or &quot;on/off&quot;
	/// </summary>
	[Sharpen.JavaName("STRICT_CHECKING_OPTION")] public const string StrictCheckingOption = "StrictHostKeyChecking";

	/// <summary>Standard option used to indicate alternative known hosts file location</summary>
	[Sharpen.JavaName("KNOWN_HOSTS_FILE_OPTION")] public const string KnownHostsFileOption = "UserKnownHostsFile";

	/// <summary>Represents an entry in the internal verifier's cache</summary>
	public class HostEntryPair {
		internal KnownHostEntry hostEntry;

		internal PublicKey serverKey;

		public HostEntryPair() {
		}

		public HostEntryPair(KnownHostEntry entry, PublicKey key) {
			this.hostEntry = Objects.RequireNonNull<KnownHostEntry>(entry, "No entry");
			this.serverKey = Objects.RequireNonNull<PublicKey>(key, "No key");
		}

		public virtual KnownHostEntry HostEntry {
			get {
				return hostEntry;
			}
			set {
				this.hostEntry = value;
			}
		}

		public virtual PublicKey ServerKey {
			get {
				return serverKey;
			}
			set {
				this.serverKey = value;
			}
		}

		public override string ToString() {
			return Strings.ValueOf(HostEntry);
		}
	}

	protected internal readonly object updateLock = new object();

	private readonly ServerKeyVerifier @delegate;

	private AtomicReference<Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>> keysSupplier;

	private global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor modKeyAcceptor;

	public KnownHostsServerKeyVerifier(ServerKeyVerifier @delegate, global::Sharpen.Path file) : this(@delegate, file, IoUtils.EmptyLinkOptions) {
	}

	public KnownHostsServerKeyVerifier(ServerKeyVerifier @delegate, global::Sharpen.Path file, params LinkOption[] options) : base(file, options) {
		Init_();
		this.@delegate = Objects.RequireNonNull<ServerKeyVerifier>(@delegate, "No delegate");
	}

	public virtual ServerKeyVerifier DelegateVerifier => @delegate;

	/// <summary>
	/// The delegate <see cref="global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor"/> to consult if a server presents a modified key. If
	///         <c>null</c> then assumed to reject such a modification
	/// </summary>
	/// <value>
	/// The delegate <see cref="global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor"/> to consult if a server presents a modified key. If
	///         <c>null</c> then assumed to reject such a modification
	/// </value>
	public virtual global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor ModifiedServerKeyAcceptor {
		get {
			return modKeyAcceptor;
		}
		set {
			modKeyAcceptor = value;
		}
	}

	public virtual bool VerifyServerKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		try {
			if (CheckReloadRequired()) {
				global::Sharpen.Path file = Path;
				if (Exists()) {
					UpdateReloadAttributes();
					keysSupplier.Set(GenericUtils.MemoizeLock<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>(GetKnownHostSupplier(clientSession, file)));
				}
				else {
					if (log.IsDebugEnabled()) {
						log.Debug("verifyServerKey({})[{}] missing known hosts file {}", clientSession, remoteAddress, file);
					}
					keysSupplier.Set(GenericUtils.MemoizeLock<List<KnownHostsServerKeyVerifier.HostEntryPair>>(new SupplierLambda<List<KnownHostsServerKeyVerifier.HostEntryPair>>(() => Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>())));
				}
			}
		}
		catch (System.Exception t) {
			return AcceptIncompleteHostKeys(clientSession, remoteAddress, serverKey, t);
		}
		Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts = keysSupplier.Get().Get();
		return AcceptKnownHostEntries(clientSession, remoteAddress, serverKey, knownHosts);
	}

	protected internal virtual Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>> GetKnownHostSupplier(ClientSession clientSession, global::Sharpen.Path file) {
		return new SupplierLambda<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>(() => {
			try {
				return ReloadKnownHosts(clientSession, file);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				log.Warn("verifyServerKey({}) Could not reload known hosts file {}", clientSession, file, e);
				return Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>();
			}
		});
	}

	protected internal virtual void SetLoadedHostsEntries(Collection<KnownHostsServerKeyVerifier.HostEntryPair> keys) {
		keysSupplier.Set(new SupplierLambda<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>(() => keys));
	}

	/// <param name="session">The <see cref="ClientSession"/> that triggered this request</param>
	/// <param name="file">The <c>Path</c> to reload from</param>
	/// <returns>
	/// A <c>List</c> of the loaded <see cref="KnownHostsServerKeyVerifier.HostEntryPair"/>s - may be <c>null</c>/empty
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to parse the file</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to resolve the encoded public keys</remarks>
	protected internal virtual List<KnownHostsServerKeyVerifier.HostEntryPair> ReloadKnownHosts(ClientSession session, global::Sharpen.Path file) {
		Collection<KnownHostEntry> entries = KnownHostEntry.ReadKnownHostEntries(file);
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("reloadKnownHosts({}) loaded {} entries", file, entries.Size());
		}
		UpdateReloadAttributes();
		if (GenericUtils.IsEmpty(entries)) {
			return Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>();
		}
		List<KnownHostsServerKeyVerifier.HostEntryPair> keys = new ArrayList<KnownHostsServerKeyVerifier.HostEntryPair>(entries.Size());
		PublicKeyEntryResolver resolver = FallbackPublicKeyEntryResolver;
		foreach (KnownHostEntry entry in entries) {
			try {
				PublicKey key = ResolveHostKey(session, entry, resolver);
				if (key != null) {
					keys.Add(new KnownHostsServerKeyVerifier.HostEntryPair(entry, key));
				}
			}
			catch (System.Exception t) {
				Warn("reloadKnownHosts({}) failed ({}) to load key of {}: {}", file, t.GetType().GetSimpleName(), entry, t.Message, t);
			}
		}
		return keys;
	}

	/// <summary>Recover the associated public key from a known host entry</summary>
	/// <param name="session">The <see cref="ClientSession"/> that triggered this request</param>
	/// <param name="entry">The <see cref="KnownHostEntry"/> - ignored if <c>null</c></param>
	/// <param name="resolver">
	/// The <see cref="PublicKeyEntryResolver"/> to use if immediate - decoding does not work
	///                                  - ignored if <c>null</c>
	/// </param>
	/// <returns>The extracted <c>PublicKey</c> - <c>null</c> if none</returns>
	/// <exception cref="System.IO.IOException">If failed to decode the key</exception>
	/// <seealso cref="KnownHostsServerKeyVerifier.FallbackPublicKeyEntryResolver"/>
	/// <seealso cref="AuthorizedKeyEntry.ResolvePublicKey"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	protected internal virtual PublicKey ResolveHostKey(ClientSession session, KnownHostEntry entry, PublicKeyEntryResolver resolver) {
		if (entry == null) {
			return null;
		}
		AuthorizedKeyEntry authEntry = ValidateUtils.CheckNotNull<AuthorizedKeyEntry>(entry.KeyEntry, "No key extracted from %s", entry);
		PublicKey key = authEntry.ResolvePublicKey(session, resolver);
		if (log.IsDebugEnabled()) {
			log.Debug("resolveHostKey({}) loaded {}-{}", entry, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
		}
		return key;
	}

	protected internal virtual PublicKeyEntryResolver FallbackPublicKeyEntryResolver => PublicKeyEntryResolver.Unsupported;

	protected internal virtual bool AcceptKnownHostEntries(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		List<KnownHostsServerKeyVerifier.HostEntryPair> hostMatches = FindKnownHostEntries(clientSession, remoteAddress, knownHosts);
		if (hostMatches.IsEmpty()) {
			return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
		}
		PublicKey keyToCheck = serverKey is OpenSshCertificate ? ((OpenSshCertificate)serverKey).CaPubKey : serverKey;
		bool isCert = serverKey is OpenSshCertificate;
		string keyType = KeyUtils.GetKeyType(keyToCheck);
		List<KnownHostsServerKeyVerifier.HostEntryPair> keyMatches = hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => keyType.Equals(entry.HostEntry.KeyEntry.KeyType))).Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => KeyUtils.CompareKeys(k.ServerKey, keyToCheck))).Collect<List<KnownHostsServerKeyVerifier.HostEntryPair>, object>(Collectors.ToList<KnownHostsServerKeyVerifier.HostEntryPair>());
		if (keyMatches.Stream().AnyMatch(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => "revoked".Equals(k.HostEntry.Marker)))) {
			HandleRevokedKey(clientSession, remoteAddress, serverKey);
			return false;
		}
		keyMatches = keyMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((e) => isCert == "cert-authority".Equals(e.HostEntry.Marker))).Collect<List<KnownHostsServerKeyVerifier.HostEntryPair>, object>(Collectors.ToList<KnownHostsServerKeyVerifier.HostEntryPair>());
		if (!keyMatches.IsEmpty()) {
			if (serverKey is OpenSshCertificate) {
				// Also check whether the certified key has been revoked.
				PublicKey certifiedKey = ((OpenSshCertificate)serverKey).CertPubKey;
				string certKeyType = KeyUtils.GetKeyType(certifiedKey);
				if (hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => certKeyType.Equals(entry.HostEntry.KeyEntry.KeyType))).Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => KeyUtils.CompareKeys(k.ServerKey, certifiedKey))).AnyMatch(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => "revoked".Equals(entry.HostEntry.Marker)))) {
					HandleRevokedKey(clientSession, remoteAddress, certifiedKey);
					return false;
				}
			}
			return true;
		}
		if (isCert) {
			return false;
		}
		Optional<KnownHostsServerKeyVerifier.HostEntryPair> anyNonRevokedMatch = hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => !"revoked".Equals(k.HostEntry.Marker) && !"cert-authority".Equals(k.HostEntry.Marker))).FindAny();
		if (!anyNonRevokedMatch.IsPresent()) {
			return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
		}
		KnownHostEntry entry_1 = anyNonRevokedMatch.Get().HostEntry;
		PublicKey expected = anyNonRevokedMatch.Get().ServerKey;
		try {
			if (AcceptModifiedServerKey(clientSession, remoteAddress, entry_1, expected, serverKey)) {
				UpdateModifiedServerKey(clientSession, remoteAddress, serverKey, knownHosts, anyNonRevokedMatch.Get());
				return true;
			}
		}
		catch (System.Exception t) {
			Warn("acceptKnownHostEntries({})[{}] failed ({}) to accept modified server key: {}", clientSession, remoteAddress, t.GetType().GetSimpleName(), t.Message, t);
		}
		return false;
	}

	protected internal virtual void UpdateModifiedServerKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts, KnownHostsServerKeyVerifier.HostEntryPair match) {
		global::Sharpen.Path file = Path;
		try {
			UpdateModifiedServerKey(clientSession, remoteAddress, match, serverKey, file, knownHosts);
		}
		catch (System.Exception t) {
			HandleModifiedServerKeyUpdateFailure(clientSession, remoteAddress, match, serverKey, file, knownHosts, t);
		}
	}

	/// <summary>
	/// Invoked if a matching host entry was found, but the key did not match and
	/// <see cref="KnownHostsServerKeyVerifier.AcceptModifiedServerKey"/> returned
	/// <c>true</c>. By default it locates the line to be updated and updates only its key data, marking the file for
	/// reload on next verification just to be on the safe side.
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="match">The <see cref="KnownHostsServerKeyVerifier.HostEntryPair"/> whose key does not match</param>
	/// <param name="actual">The presented server <c>PublicKey</c> to be updated</param>
	/// <param name="file">The file <c>Path</c> to be updated</param>
	/// <param name="knownHosts">The currently loaded entries</param>
	/// <exception cref="System.Exception">If failed to update the file - Note: this may mean the file is now corrupted</exception>
	protected internal virtual void UpdateModifiedServerKey(ClientSession clientSession, SocketAddress remoteAddress, KnownHostsServerKeyVerifier.HostEntryPair match, PublicKey actual, global::Sharpen.Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		if (match.ServerKey is UnsupportedSshPublicKey) {
			// Never replace unsupported keys, always add.
			UpdateKnownHostsFile(clientSession, remoteAddress, actual, file, knownHosts);
			return;
		}
		KnownHostEntry entry = match.HostEntry;
		string matchLine = ValidateUtils.CheckNotNullAndNotEmpty(entry.ConfigLine, "No entry config line");
		string newLine = PrepareModifiedServerKeyLine(clientSession, remoteAddress, entry, matchLine, match.ServerKey, actual);
		if (GenericUtils.IsEmpty(Strings.Chars(newLine))) {
			if (log.IsDebugEnabled()) {
				log.Debug("updateModifiedServerKey({})[{}] no replacement generated for {}", clientSession, remoteAddress, matchLine);
			}
			return;
		}
		if (matchLine.Equals(newLine)) {
			if (log.IsDebugEnabled()) {
				log.Debug("updateModifiedServerKey({})[{}] unmodified updated line for {}", clientSession, remoteAddress, matchLine);
			}
			return;
		}
		List<string> lines = new ArrayList<string>();
		lock (updateLock) {
			int matchingIndex = -1;
			// read all lines but replace the updated one
			using (BufferedReader rdr = Files.NewBufferedReader(file, StandardCharsets.UTF_8))
			{
				for (string line = rdr.ReadLine(); line != null; line = rdr.ReadLine()) {
					// skip if already replaced the original line
					if (matchingIndex >= 0) {
						lines.Add(line);
						continue;
					}
					line = GenericUtils.TrimToEmpty(line);
					if (GenericUtils.IsEmpty(Strings.Chars(line))) {
						lines.Add(line);
						continue;
					}
					int pos = line.IndexOfOrdinal(ConfigFileReaderSupport.CommentChar);
					if (pos == 0) {
						lines.Add(line);
						continue;
					}
					if (pos > 0) {
						line = line.SubstringTo(0, pos);
						line = line.TrimAscii();
					}
					if (!matchLine.Equals(line)) {
						lines.Add(line);
						continue;
					}
					lines.Add(newLine);
					matchingIndex = lines.Size();
				}
			}
			ValidateUtils.CheckTrue(matchingIndex >= 0, "No match found for line=%s", matchLine);
			using (Writer w = Files.NewBufferedWriter(file, StandardCharsets.UTF_8))
			{
				foreach (string l in lines) {
					w.Append(Strings.Chars(l)).Append(Strings.Chars(IoUtils.Eol));
				}
			}
			lock (match) {
				match.ServerKey = actual;
				entry.ConfigLine = newLine;
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("updateModifiedServerKey({}) replaced '{}' with '{}'", file, matchLine, newLine);
		}
		ResetReloadAttributes();
		// force reload on next verification
	}

	/// <summary>
	/// Invoked by
	/// <see cref="KnownHostsServerKeyVerifier.UpdateModifiedServerKey"/> in
	/// order to prepare the replacement - by default it replaces the key part with the new one
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="entry">The <see cref="KnownHostEntry"/></param>
	/// <param name="curLine">The current entry line data</param>
	/// <param name="expected">The expected <c>PublicKey</c></param>
	/// <param name="actual">The present key to be update</param>
	/// <returns>The updated line - ignored if <c>null</c>/empty or same as original one</returns>
	/// <exception cref="System.Exception">if failed to prepare the line</exception>
	protected internal virtual string PrepareModifiedServerKeyLine(ClientSession clientSession, SocketAddress remoteAddress, KnownHostEntry entry, string curLine, PublicKey expected, PublicKey actual) {
		if ((entry == null) || GenericUtils.IsEmpty(Strings.Chars(curLine))) {
			return curLine;
			// just to be on the safe side
		}
		int pos = curLine.IndexOfOrdinal(' ');
		if (curLine[0] == KnownHostEntry.MarkerIndicator) {
			// skip marker till next token
			for (pos++; pos < curLine.Length; pos++) {
				if (curLine[pos] != ' ') {
					break;
				}
			}
			pos = (pos < curLine.Length) ? curLine.IndexOfOrdinal(' ', pos) : -1;
		}
		ValidateUtils.CheckTrue((pos > 0) && (pos < (curLine.Length - 1)), "Missing encoded key in line=%s", curLine);
		StringBuilder sb = new StringBuilder(curLine.Length);
		sb.Append(curLine.SubstringTo(0, pos));
		// copy the marker/patterns as-is
		PublicKeyEntry.AppendPublicKeyEntry<StringBuilder>(sb.Append(' '), actual);
		return sb.ToString();
	}

	/// <summary>
	/// Invoked if <c>#updateModifiedServerKey(ClientSession, SocketAddress, HostEntryPair, PublicKey, Path)</c> throws
	/// an exception. This may mean the file is corrupted, but it can be recovered from the known hosts that are being
	/// provided. By default, it only logs a warning and does not attempt to recover the file
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="match">The <see cref="KnownHostsServerKeyVerifier.HostEntryPair"/> whose key does not match</param>
	/// <param name="serverKey">The presented server <c>PublicKey</c> to be updated</param>
	/// <param name="file">The file <c>Path</c> to be updated</param>
	/// <param name="knownHosts">The currently cached entries (may be <c>null</c>/empty)</param>
	/// <param name="reason">The failure reason</param>
	protected internal virtual void HandleModifiedServerKeyUpdateFailure(ClientSession clientSession, SocketAddress remoteAddress, KnownHostsServerKeyVerifier.HostEntryPair match, PublicKey serverKey, global::Sharpen.Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts, System.Exception reason) {
		// NOTE !!! this may mean the file is corrupted, but it can be recovered from the known hosts
		Warn("acceptKnownHostEntries({})[{}] failed ({}) to update modified server key of {}: {}", clientSession, remoteAddress, reason.GetType().GetSimpleName(), match, reason.Message, reason);
	}

	protected internal virtual List<KnownHostsServerKeyVerifier.HostEntryPair> FindKnownHostEntries(ClientSession clientSession, SocketAddress remoteAddress, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		if (GenericUtils.IsEmpty(knownHosts)) {
			return Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>();
		}
		Collection<SshdSocketAddress> candidates = ResolveHostNetworkIdentities(clientSession, remoteAddress);
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("findKnownHostEntries({})[{}] host network identities: {}", clientSession, remoteAddress, candidates);
		}
		if (GenericUtils.IsEmpty(candidates)) {
			return Collections.EmptyList<KnownHostsServerKeyVerifier.HostEntryPair>();
		}
		List<KnownHostsServerKeyVerifier.HostEntryPair> matches = new ArrayList<KnownHostsServerKeyVerifier.HostEntryPair>();
		foreach (KnownHostsServerKeyVerifier.HostEntryPair line in knownHosts) {
			KnownHostEntry entry = line.HostEntry;
			foreach (SshdSocketAddress host in candidates) {
				try {
					if (entry.IsHostMatch(host.HostName, host.Port)) {
						if (debugEnabled) {
							log.Debug("findKnownHostEntries({})[{}] matched host={} for entry={}", clientSession, remoteAddress, host, entry);
						}
						matches.Add(line);
						break;
					}
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					Warn("findKnownHostEntries({})[{}] failed ({}) to check host={} for entry={}: {}", clientSession, remoteAddress, e.GetType().GetSimpleName(), host, entry.ConfigLine, e.Message, e);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
					Warn("findKnownHostEntries({})[{}] failed ({}) to check host={} for entry={}: {}", clientSession, remoteAddress, e.GetType().GetSimpleName(), host, entry.ConfigLine, e.Message, e);
				}
			}
		}
		return matches;
	}

	/// <summary>Invoked if any matching host entry has a 'revoked' marker</summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The presented server <c>PublicKey</c></param>
	protected internal virtual void HandleRevokedKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		log.Debug("acceptKnownHostEntry({})[{}] key={}-{} marked as revoked", clientSession, remoteAddress, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey));
	}

	/// <summary>
	/// Called if failed to reload known hosts - by default invokes
	/// <see cref="KnownHostsServerKeyVerifier.AcceptUnknownHostKey"/>
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The presented server <c>PublicKey</c></param>
	/// <param name="reason">The <c>Throwable</c> that indicates the reload failure</param>
	/// <returns><c>true</c> if accept the server key anyway</returns>
	/// <seealso cref="KnownHostsServerKeyVerifier.AcceptUnknownHostKey"/>
	protected internal virtual bool AcceptIncompleteHostKeys(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, System.Exception reason) {
		Warn("Failed ({}) to reload server keys from {}: {}", reason.GetType().GetSimpleName(), Path, reason.Message, reason);
		return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
	}

	/// <summary>
	/// Invoked if none of the known hosts matches the current one - by default invokes the delegate. If the delegate
	/// accepts the key, then it is appended to the currently monitored entries and the file is updated
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The presented server <c>PublicKey</c></param>
	/// <returns><c>true</c> if accept the server key</returns>
	/// <seealso cref="KnownHostsServerKeyVerifier.UpdateKnownHostsFile"/>
	protected internal virtual bool AcceptUnknownHostKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		if (log.IsDebugEnabled()) {
			log.Debug("acceptUnknownHostKey({}) host={}, key={}", clientSession, remoteAddress, KeyUtils.GetFingerPrint(serverKey));
		}
		if (@delegate.VerifyServerKey(clientSession, remoteAddress, serverKey) && !(serverKey is OpenSshCertificate)) {
			global::Sharpen.Path file = Path;
			Collection<KnownHostsServerKeyVerifier.HostEntryPair> keys = keysSupplier.Get().Get();
			try {
				UpdateKnownHostsFile(clientSession, remoteAddress, serverKey, file, keys);
			}
			catch (System.Exception t) {
				HandleKnownHostsFileUpdateFailure(clientSession, remoteAddress, serverKey, file, keys, t);
			}
			return true;
		}
		return false;
	}

	/// <summary>
	/// Invoked when <see cref="KnownHostsServerKeyVerifier.UpdateKnownHostsFile"/> fails - by
	/// default just issues a warning. Note: there is a chance that the file is now corrupted and cannot be
	/// re-used, so we provide a way to recover it via overriding this method and using the cached entries to re-created
	/// it.
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The server <c>PublicKey</c> that was attempted to update</param>
	/// <param name="file">The file <c>Path</c> to be updated</param>
	/// <param name="knownHosts">The currently known entries (may be <c>null</c>/empty</param>
	/// <param name="reason">The failure reason</param>
	protected internal virtual void HandleKnownHostsFileUpdateFailure(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, global::Sharpen.Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts, System.Exception reason) {
		Warn("handleKnownHostsFileUpdateFailure({})[{}] failed ({}) to update key={}-{} in {}: {}", clientSession, remoteAddress, reason.GetType().GetSimpleName(), KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey), file, reason.Message, reason);
	}

	/// <summary>
	/// Invoked if a new previously unknown host key has been accepted - by default appends a new entry at the end of the
	/// currently monitored known hosts file
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The server <c>PublicKey</c> that to update</param>
	/// <param name="file">The file <c>Path</c> to be updated</param>
	/// <param name="knownHosts">The currently cached entries (may be <c>null</c>/empty)</param>
	/// <returns>
	/// The generated <see cref="KnownHostEntry"/> or <c>null</c> if nothing updated. If anything
	///                       updated then the file will be re-loaded on next verification regardless of which server is
	///                       verified
	/// </returns>
	/// <exception cref="System.Exception">
	/// If failed to update the file - Note: in this case the file may be corrupted so
	///                       <see cref="KnownHostsServerKeyVerifier.HandleKnownHostsFileUpdateFailure"/>
	///                       will be called in order to enable recovery of its data
	/// </exception>
	/// <seealso cref="ModifiableFileWatcher.ResetReloadAttributes"/>
	protected internal virtual KnownHostEntry UpdateKnownHostsFile(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, global::Sharpen.Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		KnownHostEntry entry = PrepareKnownHostEntry(clientSession, remoteAddress, serverKey);
		if (entry == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("updateKnownHostsFile({})[{}] no entry generated for key={}", clientSession, remoteAddress, KeyUtils.GetFingerPrint(serverKey));
			}
			return null;
		}
		string line = entry.ConfigLine;
		byte[] lineData = line.GetBytes(StandardCharsets.UTF_8);
		bool reuseExisting = Files.Exists(file) && (Files.Size(file) > 0);
		byte[] eolBytes = IoUtils.GetEOLBytes();
		lock (updateLock) {
			using (OutputStream output = reuseExisting ? Files.NewOutputStream(file, StandardOpenOption.APPEND) : Files.NewOutputStream(file))
			{
				if (reuseExisting) {
					output.Write(eolBytes);
					// separate from previous lines
				}
				output.Write(lineData);
				output.Write(eolBytes);
				// add another separator for trailing lines - in case regular SSH client appends
				// to it
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("updateKnownHostsFile({}) updated: {}", file, entry);
		}
		ResetReloadAttributes();
		// force reload on next verification
		return entry;
	}

	/// <summary>
	/// Invoked by <see cref="KnownHostsServerKeyVerifier.UpdateKnownHostsFile"/> in order to
	/// generate the host entry to be written
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="serverKey">The server <c>PublicKey</c> that was attempted to update</param>
	/// <returns>
	/// The <see cref="KnownHostEntry"/> to use - if <c>null</c> then entry is not updated in the file
	/// </returns>
	/// <exception cref="System.Exception">If failed to generate the entry - e.g. failed to hash</exception>
	/// <seealso cref="KnownHostsServerKeyVerifier.ResolveHostNetworkIdentities"/>
	/// <seealso cref="KnownHostEntry.ConfigLine"/>
	protected internal virtual KnownHostEntry PrepareKnownHostEntry(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		Collection<SshdSocketAddress> patterns = ResolveHostNetworkIdentities(clientSession, remoteAddress);
		if (GenericUtils.IsEmpty(patterns)) {
			return null;
		}
		StringBuilder sb = new StringBuilder((sbyte)Byte.MAX_VALUE);
		Random rnd = null;
		foreach (SshdSocketAddress hostIdentity in patterns) {
			if (sb.Length() > 0) {
				sb.Append(',');
			}
			global::SshdSharp.Common.NamedFactory<Mac> digester = GetHostValueDigester(clientSession, remoteAddress, hostIdentity);
			if (digester != null) {
				if (rnd == null) {
					FactoryManager manager = Objects.RequireNonNull<ClientFactoryManager>(clientSession.FactoryManager, "No factory manager");
					global::SshdSharp.Common.Factory<Random> factory = Objects.RequireNonNull<global::SshdSharp.Common.Factory<Random>>(manager.RandomFactory, "No random factory");
					rnd = Objects.RequireNonNull<Random>(factory.Create(), "No randomizer created");
				}
				Mac mac = digester.Create();
				int blockSize = mac.DefaultBlockSize;
				byte[] salt = new byte[blockSize];
				rnd.Fill(salt);
				byte[] digestValue = KnownHostHashValue.CalculateHashValue(hostIdentity.HostName, hostIdentity.Port, mac, salt);
				KnownHostHashValue.Append<StringBuilder>(sb, digester, salt, digestValue);
			}
			else {
				KnownHostHashValue.AppendHostPattern<StringBuilder>(sb, hostIdentity.HostName, hostIdentity.Port);
			}
		}
		PublicKeyEntry.AppendPublicKeyEntry<StringBuilder>(sb.Append(' '), serverKey);
		return KnownHostEntry.ParseKnownHostEntry(sb.ToString());
	}

	/// <summary>
	/// Invoked by <see cref="KnownHostsServerKeyVerifier.PrepareKnownHostEntry"/> in order to query whether to
	/// use a hashed value instead of a plain one for the written host name/address - default returns <c>null</c> -
	/// i.e., no hashing
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <param name="hostIdentity">The entry's host name/address</param>
	/// <returns>
	/// The digester <see cref="global::SshdSharp.Common.NamedFactory{T}"/> - <c>null</c> if no hashing is to be made
	/// </returns>
	protected internal virtual global::SshdSharp.Common.NamedFactory<Mac> GetHostValueDigester(ClientSession clientSession, SocketAddress remoteAddress, SshdSocketAddress hostIdentity) {
		return null;
	}

	/// <summary>
	/// Retrieves the host identities to be used when matching or updating an entry for it - by default returns the
	/// reported remote address and the original connection target host name/address (if same, then only one value is
	/// returned)
	/// </summary>
	/// <param name="clientSession">The <see cref="ClientSession"/></param>
	/// <param name="remoteAddress">The remote host address</param>
	/// <returns>
	/// A <c>Collection</c> of the <c>InetSocketAddress</c>-es to use - if <c>null</c>/empty
	///                       then ignored (i.e., no matching is done or no entry is generated)
	/// </returns>
	/// <seealso cref="ClientSession.ConnectAddress"/>
	/// <seealso cref="SshdSocketAddress.ToSshdSocketAddress"/>
	protected internal virtual Collection<SshdSocketAddress> ResolveHostNetworkIdentities(ClientSession clientSession, SocketAddress remoteAddress) {
		/*
		 * NOTE !!! we do not resolve the fully-qualified name to avoid long DNS timeouts. Instead we use the reported
		 * peer address and the original connection target host
		 */
		Collection<SshdSocketAddress> candidates = new TreeSet<SshdSocketAddress>(SshdSocketAddress.ByHostAndPort);
		candidates.Add(SshdSocketAddress.ToSshdSocketAddress(remoteAddress));
		SocketAddress connectAddress = clientSession.ConnectAddress;
		candidates.Add(SshdSocketAddress.ToSshdSocketAddress(connectAddress));
		return candidates;
	}

	public virtual bool AcceptModifiedServerKey(ClientSession clientSession, SocketAddress remoteAddress, KnownHostEntry entry, PublicKey expected, PublicKey actual) {
		global::SshdSharp.Client.Keyverifier.ModifiedServerKeyAcceptor acceptor = ModifiedServerKeyAcceptor;
		if (acceptor != null) {
			return acceptor.AcceptModifiedServerKey(clientSession, remoteAddress, entry, expected, actual);
		}
		log.Warn("acceptModifiedServerKey({}) mismatched keys presented by {} for entry={}: expected={}-{}, actual={}-{}", clientSession, remoteAddress, entry, KeyUtils.GetKeyType(expected), KeyUtils.GetFingerPrint(expected), KeyUtils.GetKeyType(actual), KeyUtils.GetFingerPrint(actual));
		return false;
	}

	private void Init_() {
		keysSupplier = new AtomicReference<Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>>(GetKnownHostSupplier(null, Path));
	}
}
