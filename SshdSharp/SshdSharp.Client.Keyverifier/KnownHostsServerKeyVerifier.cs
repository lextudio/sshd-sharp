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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KnownHostsServerKeyVerifier : ModifiableFileWatcher, ServerKeyVerifier, ModifiedServerKeyAcceptor {
	/*
	 * Standard option used to indicate whether to use strict host key checking or not. Values may be
	 * &quot;yes/no&quot;, &quot;true/false&quot; or &quot;on/off&quot;
	 */
	public const string STRICT_CHECKING_OPTION = "StrictHostKeyChecking";

	/*
	 * Standard option used to indicate alternative known hosts file location
	 */
	public const string KNOWN_HOSTS_FILE_OPTION = "UserKnownHostsFile";

	/*
	 * Represents an entry in the internal verifier's cache
	 *
	 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
	 */
	public class HostEntryPair {
		internal KnownHostEntry hostEntry;

		internal PublicKey serverKey;

		public HostEntryPair() {
		}

		public HostEntryPair(KnownHostEntry entry, PublicKey key) {
			this.hostEntry = Objects.RequireNonNull<KnownHostEntry>(entry, "No entry");
			this.serverKey = Objects.RequireNonNull<PublicKey>(key, "No key");
		}

		public virtual KnownHostEntry GetHostEntry() {
			return hostEntry;
		}

		public virtual void SetHostEntry(KnownHostEntry hostEntry) {
			this.hostEntry = hostEntry;
		}

		public virtual PublicKey GetServerKey() {
			return serverKey;
		}

		public virtual void SetServerKey(PublicKey serverKey) {
			this.serverKey = serverKey;
		}

		public override string ToString() {
			return Strings.ValueOf(GetHostEntry());
		}
	}

	protected internal readonly object updateLock = new object();

	private readonly ServerKeyVerifier @delegate;

	private AtomicReference<Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>> keysSupplier;

	private ModifiedServerKeyAcceptor modKeyAcceptor;

	public KnownHostsServerKeyVerifier(ServerKeyVerifier @delegate, Path file) : this(@delegate, file, IoUtils.EMPTY_LINK_OPTIONS) {
	}

	public KnownHostsServerKeyVerifier(ServerKeyVerifier @delegate, Path file, params LinkOption[] options) : base(file, options) {
		Init_();
		this.@delegate = Objects.RequireNonNull<ServerKeyVerifier>(@delegate, "No delegate");
	}

	public virtual ServerKeyVerifier GetDelegateVerifier() {
		return @delegate;
	}

	/*
	 * @return The delegate {@link ModifiedServerKeyAcceptor} to consult if a server presents a modified key. If
	 *         {@code null} then assumed to reject such a modification
	 */
	public virtual ModifiedServerKeyAcceptor GetModifiedServerKeyAcceptor() {
		return modKeyAcceptor;
	}

	/*
	 * @param acceptor The delegate {@link ModifiedServerKeyAcceptor} to consult if a server presents a modified key. If
	 *                 {@code null} then assumed to reject such a modification
	 */
	public virtual void SetModifiedServerKeyAcceptor(ModifiedServerKeyAcceptor acceptor) {
		modKeyAcceptor = acceptor;
	}

	public virtual bool VerifyServerKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		try {
			if (CheckReloadRequired()) {
				Path file = GetPath();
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

	protected internal virtual Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>> GetKnownHostSupplier(ClientSession clientSession, Path file) {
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

	/*
	 * @param  session                  The {@link ClientSession} that triggered this request
	 * @param  file                     The {@link Path} to reload from
	 * @return                          A {@link List} of the loaded {@link HostEntryPair}s - may be {@code null}/empty
	 * @throws IOException              If failed to parse the file
	 * @throws GeneralSecurityException If failed to resolve the encoded public keys
	 */
	protected internal virtual List<KnownHostsServerKeyVerifier.HostEntryPair> ReloadKnownHosts(ClientSession session, Path file) {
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
		PublicKeyEntryResolver resolver = GetFallbackPublicKeyEntryResolver();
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

	/*
	 * Recover the associated public key from a known host entry
	 *
	 * @param  session                  The {@link ClientSession} that triggered this request
	 * @param  entry                    The {@link KnownHostEntry} - ignored if {@code null}
	 * @param  resolver                 The {@link PublicKeyEntryResolver} to use if immediate - decoding does not work
	 *                                  - ignored if {@code null}
	 * @return                          The extracted {@link PublicKey} - {@code null} if none
	 * @throws IOException              If failed to decode the key
	 * @throws GeneralSecurityException If failed to generate the key
	 * @see                             #getFallbackPublicKeyEntryResolver()
	 * @see                             AuthorizedKeyEntry#resolvePublicKey(SessionContext, PublicKeyEntryResolver)
	 */
	protected internal virtual PublicKey ResolveHostKey(ClientSession session, KnownHostEntry entry, PublicKeyEntryResolver resolver) {
		if (entry == null) {
			return null;
		}
		AuthorizedKeyEntry authEntry = ValidateUtils.CheckNotNull<AuthorizedKeyEntry>(entry.GetKeyEntry(), "No key extracted from %s", entry);
		PublicKey key = authEntry.ResolvePublicKey(session, resolver);
		if (log.IsDebugEnabled()) {
			log.Debug("resolveHostKey({}) loaded {}-{}", entry, KeyUtils.GetKeyType(key), KeyUtils.GetFingerPrint(key));
		}
		return key;
	}

	protected internal virtual PublicKeyEntryResolver GetFallbackPublicKeyEntryResolver() {
		return PublicKeyEntryResolver.UNSUPPORTED;
	}

	protected internal virtual bool AcceptKnownHostEntries(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		List<KnownHostsServerKeyVerifier.HostEntryPair> hostMatches = FindKnownHostEntries(clientSession, remoteAddress, knownHosts);
		if (hostMatches.IsEmpty()) {
			return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
		}
		PublicKey keyToCheck = serverKey is OpenSshCertificate ? ((OpenSshCertificate)serverKey).GetCaPubKey() : serverKey;
		bool isCert = serverKey is OpenSshCertificate;
		string keyType = KeyUtils.GetKeyType(keyToCheck);
		List<KnownHostsServerKeyVerifier.HostEntryPair> keyMatches = hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => keyType.Equals(entry.GetHostEntry().GetKeyEntry().GetKeyType()))).Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => KeyUtils.CompareKeys(k.GetServerKey(), keyToCheck))).Collect<List<KnownHostsServerKeyVerifier.HostEntryPair>, object>(Collectors.ToList<KnownHostsServerKeyVerifier.HostEntryPair>());
		if (keyMatches.Stream().AnyMatch(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => "revoked".Equals(k.GetHostEntry().GetMarker())))) {
			HandleRevokedKey(clientSession, remoteAddress, serverKey);
			return false;
		}
		keyMatches = keyMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((e) => isCert == "cert-authority".Equals(e.GetHostEntry().GetMarker()))).Collect<List<KnownHostsServerKeyVerifier.HostEntryPair>, object>(Collectors.ToList<KnownHostsServerKeyVerifier.HostEntryPair>());
		if (!keyMatches.IsEmpty()) {
			if (serverKey is OpenSshCertificate) {
				// Also check whether the certified key has been revoked.
				PublicKey certifiedKey = ((OpenSshCertificate)serverKey).GetCertPubKey();
				string certKeyType = KeyUtils.GetKeyType(certifiedKey);
				if (hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => certKeyType.Equals(entry.GetHostEntry().GetKeyEntry().GetKeyType()))).Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => KeyUtils.CompareKeys(k.GetServerKey(), certifiedKey))).AnyMatch(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((entry) => "revoked".Equals(entry.GetHostEntry().GetMarker())))) {
					HandleRevokedKey(clientSession, remoteAddress, certifiedKey);
					return false;
				}
			}
			return true;
		}
		if (isCert) {
			return false;
		}
		Optional<KnownHostsServerKeyVerifier.HostEntryPair> anyNonRevokedMatch = hostMatches.Stream().Filter(new PredicateLambda<KnownHostsServerKeyVerifier.HostEntryPair>((k) => !"revoked".Equals(k.GetHostEntry().GetMarker()) && !"cert-authority".Equals(k.GetHostEntry().GetMarker()))).FindAny();
		if (!anyNonRevokedMatch.IsPresent()) {
			return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
		}
		KnownHostEntry entry_1 = anyNonRevokedMatch.Get().GetHostEntry();
		PublicKey expected = anyNonRevokedMatch.Get().GetServerKey();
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
		Path file = GetPath();
		try {
			UpdateModifiedServerKey(clientSession, remoteAddress, match, serverKey, file, knownHosts);
		}
		catch (System.Exception t) {
			HandleModifiedServerKeyUpdateFailure(clientSession, remoteAddress, match, serverKey, file, knownHosts, t);
		}
	}

	/*
	 * Invoked if a matching host entry was found, but the key did not match and
	 * {@link #acceptModifiedServerKey(ClientSession, SocketAddress, KnownHostEntry, PublicKey, PublicKey)} returned
	 * {@code true}. By default it locates the line to be updated and updates only its key data, marking the file for
	 * reload on next verification just to be on the safe side.
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  match         The {@link HostEntryPair} whose key does not match
	 * @param  actual        The presented server {@link PublicKey} to be updated
	 * @param  file          The file {@link Path} to be updated
	 * @param  knownHosts    The currently loaded entries
	 * @throws Exception     If failed to update the file - <B>Note:</B> this may mean the file is now corrupted
	 * @see                  #handleModifiedServerKeyUpdateFailure(ClientSession, SocketAddress, HostEntryPair,
	 *                       PublicKey, Path, Collection, Throwable)
	 * @see                  #prepareModifiedServerKeyLine(ClientSession, SocketAddress, KnownHostEntry, String,
	 *                       PublicKey, PublicKey)
	 */
	protected internal virtual void UpdateModifiedServerKey(ClientSession clientSession, SocketAddress remoteAddress, KnownHostsServerKeyVerifier.HostEntryPair match, PublicKey actual, Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		if (match.GetServerKey() is UnsupportedSshPublicKey) {
			// Never replace unsupported keys, always add.
			UpdateKnownHostsFile(clientSession, remoteAddress, actual, file, knownHosts);
			return;
		}
		KnownHostEntry entry = match.GetHostEntry();
		string matchLine = ValidateUtils.CheckNotNullAndNotEmpty(entry.GetConfigLine(), "No entry config line");
		string newLine = PrepareModifiedServerKeyLine(clientSession, remoteAddress, entry, matchLine, match.GetServerKey(), actual);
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
					int pos = line.IndexOfOrdinal(ConfigFileReaderSupport.COMMENT_CHAR);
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
					w.Append(Strings.Chars(l)).Append(Strings.Chars(IoUtils.EOL));
				}
			}
			lock (match) {
				match.SetServerKey(actual);
				entry.SetConfigLine(newLine);
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("updateModifiedServerKey({}) replaced '{}' with '{}'", file, matchLine, newLine);
		}
		ResetReloadAttributes();
		// force reload on next verification
	}

	/*
	 * Invoked by
	 * {@link #updateModifiedServerKey(ClientSession, SocketAddress, HostEntryPair, PublicKey, Path, Collection)} in
	 * order to prepare the replacement - by default it replaces the key part with the new one
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  entry         The {@link KnownHostEntry}
	 * @param  curLine       The current entry line data
	 * @param  expected      The expected {@link PublicKey}
	 * @param  actual        The present key to be update
	 * @return               The updated line - ignored if {@code null}/empty or same as original one
	 * @throws Exception     if failed to prepare the line
	 */
	protected internal virtual string PrepareModifiedServerKeyLine(ClientSession clientSession, SocketAddress remoteAddress, KnownHostEntry entry, string curLine, PublicKey expected, PublicKey actual) {
		if ((entry == null) || GenericUtils.IsEmpty(Strings.Chars(curLine))) {
			return curLine;
			// just to be on the safe side
		}
		int pos = curLine.IndexOfOrdinal(' ');
		if (curLine[0] == KnownHostEntry.MARKER_INDICATOR) {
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

	/*
	 * Invoked if {@code #updateModifiedServerKey(ClientSession, SocketAddress, HostEntryPair, PublicKey, Path)} throws
	 * an exception. This may mean the file is corrupted, but it can be recovered from the known hosts that are being
	 * provided. By default, it only logs a warning and does not attempt to recover the file
	 *
	 * @param clientSession The {@link ClientSession}
	 * @param remoteAddress The remote host address
	 * @param match         The {@link HostEntryPair} whose key does not match
	 * @param serverKey     The presented server {@link PublicKey} to be updated
	 * @param file          The file {@link Path} to be updated
	 * @param knownHosts    The currently cached entries (may be {@code null}/empty)
	 * @param reason        The failure reason
	 */
	protected internal virtual void HandleModifiedServerKeyUpdateFailure(ClientSession clientSession, SocketAddress remoteAddress, KnownHostsServerKeyVerifier.HostEntryPair match, PublicKey serverKey, Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts, System.Exception reason) {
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
			KnownHostEntry entry = line.GetHostEntry();
			foreach (SshdSocketAddress host in candidates) {
				try {
					if (entry.IsHostMatch(host.GetHostName(), host.GetPort())) {
						if (debugEnabled) {
							log.Debug("findKnownHostEntries({})[{}] matched host={} for entry={}", clientSession, remoteAddress, host, entry);
						}
						matches.Add(line);
						break;
					}
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
					Warn("findKnownHostEntries({})[{}] failed ({}) to check host={} for entry={}: {}", clientSession, remoteAddress, e.GetType().GetSimpleName(), host, entry.GetConfigLine(), e.Message, e);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
					Warn("findKnownHostEntries({})[{}] failed ({}) to check host={} for entry={}: {}", clientSession, remoteAddress, e.GetType().GetSimpleName(), host, entry.GetConfigLine(), e.Message, e);
				}
			}
		}
		return matches;
	}

	/*
	 * Invoked if any matching host entry has a 'revoked' marker
	 *
	 * @param clientSession The {@link ClientSession}
	 * @param remoteAddress The remote host address
	 * @param serverKey     The presented server {@link PublicKey}
	 */
	protected internal virtual void HandleRevokedKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		log.Debug("acceptKnownHostEntry({})[{}] key={}-{} marked as revoked", clientSession, remoteAddress, KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey));
	}

	/*
	 * Called if failed to reload known hosts - by default invokes
	 * {@link #acceptUnknownHostKey(ClientSession, SocketAddress, PublicKey)}
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  serverKey     The presented server {@link PublicKey}
	 * @param  reason        The {@link Throwable} that indicates the reload failure
	 * @return               {@code true} if accept the server key anyway
	 * @see                  #acceptUnknownHostKey(ClientSession, SocketAddress, PublicKey)
	 */
	protected internal virtual bool AcceptIncompleteHostKeys(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, System.Exception reason) {
		Warn("Failed ({}) to reload server keys from {}: {}", reason.GetType().GetSimpleName(), GetPath(), reason.Message, reason);
		return AcceptUnknownHostKey(clientSession, remoteAddress, serverKey);
	}

	/*
	 * Invoked if none of the known hosts matches the current one - by default invokes the delegate. If the delegate
	 * accepts the key, then it is <U>appended</U> to the currently monitored entries and the file is updated
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  serverKey     The presented server {@link PublicKey}
	 * @return               {@code true} if accept the server key
	 * @see                  #updateKnownHostsFile(ClientSession, SocketAddress, PublicKey, Path, Collection)
	 * @see                  #handleKnownHostsFileUpdateFailure(ClientSession, SocketAddress, PublicKey, Path,
	 *                       Collection, Throwable)
	 */
	protected internal virtual bool AcceptUnknownHostKey(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey) {
		if (log.IsDebugEnabled()) {
			log.Debug("acceptUnknownHostKey({}) host={}, key={}", clientSession, remoteAddress, KeyUtils.GetFingerPrint(serverKey));
		}
		if (@delegate.VerifyServerKey(clientSession, remoteAddress, serverKey) && !(serverKey is OpenSshCertificate)) {
			Path file = GetPath();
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

	/*
	 * Invoked when {@link #updateKnownHostsFile(ClientSession, SocketAddress, PublicKey, Path, Collection)} fails - by
	 * default just issues a warning. <B>Note:</B> there is a chance that the file is now corrupted and cannot be
	 * re-used, so we provide a way to recover it via overriding this method and using the cached entries to re-created
	 * it.
	 *
	 * @param clientSession The {@link ClientSession}
	 * @param remoteAddress The remote host address
	 * @param serverKey     The server {@link PublicKey} that was attempted to update
	 * @param file          The file {@link Path} to be updated
	 * @param knownHosts    The currently known entries (may be {@code null}/empty
	 * @param reason        The failure reason
	 */
	protected internal virtual void HandleKnownHostsFileUpdateFailure(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts, System.Exception reason) {
		Warn("handleKnownHostsFileUpdateFailure({})[{}] failed ({}) to update key={}-{} in {}: {}", clientSession, remoteAddress, reason.GetType().GetSimpleName(), KeyUtils.GetKeyType(serverKey), KeyUtils.GetFingerPrint(serverKey), file, reason.Message, reason);
	}

	/*
	 * Invoked if a new previously unknown host key has been accepted - by default appends a new entry at the end of the
	 * currently monitored known hosts file
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  serverKey     The server {@link PublicKey} that to update
	 * @param  file          The file {@link Path} to be updated
	 * @param  knownHosts    The currently cached entries (may be {@code null}/empty)
	 * @return               The generated {@link KnownHostEntry} or {@code null} if nothing updated. If anything
	 *                       updated then the file will be re-loaded on next verification regardless of which server is
	 *                       verified
	 * @throws Exception     If failed to update the file - <B>Note:</B> in this case the file may be corrupted so
	 *                       {@link #handleKnownHostsFileUpdateFailure(ClientSession, SocketAddress, PublicKey, Path, Collection, Throwable)}
	 *                       will be called in order to enable recovery of its data
	 * @see                  #resetReloadAttributes()
	 */
	protected internal virtual KnownHostEntry UpdateKnownHostsFile(ClientSession clientSession, SocketAddress remoteAddress, PublicKey serverKey, Path file, Collection<KnownHostsServerKeyVerifier.HostEntryPair> knownHosts) {
		KnownHostEntry entry = PrepareKnownHostEntry(clientSession, remoteAddress, serverKey);
		if (entry == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("updateKnownHostsFile({})[{}] no entry generated for key={}", clientSession, remoteAddress, KeyUtils.GetFingerPrint(serverKey));
			}
			return null;
		}
		string line = entry.GetConfigLine();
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

	/*
	 * Invoked by {@link #updateKnownHostsFile(ClientSession, SocketAddress, PublicKey, Path, Collection)} in order to
	 * generate the host entry to be written
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  serverKey     The server {@link PublicKey} that was attempted to update
	 * @return               The {@link KnownHostEntry} to use - if {@code null} then entry is not updated in the file
	 * @throws Exception     If failed to generate the entry - e.g. failed to hash
	 * @see                  #resolveHostNetworkIdentities(ClientSession, SocketAddress)
	 * @see                  KnownHostEntry#getConfigLine()
	 */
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
					FactoryManager manager = Objects.RequireNonNull<ClientFactoryManager>(clientSession.GetFactoryManager(), "No factory manager");
					global::SshdSharp.Common.Factory<Random> factory = Objects.RequireNonNull<global::SshdSharp.Common.Factory<Random>>(manager.GetRandomFactory(), "No random factory");
					rnd = Objects.RequireNonNull<Random>(factory.Create(), "No randomizer created");
				}
				Mac mac = digester.Create();
				int blockSize = mac.GetDefaultBlockSize();
				byte[] salt = new byte[blockSize];
				rnd.Fill(salt);
				byte[] digestValue = KnownHostHashValue.CalculateHashValue(hostIdentity.GetHostName(), hostIdentity.GetPort(), mac, salt);
				KnownHostHashValue.Append<StringBuilder>(sb, digester, salt, digestValue);
			}
			else {
				KnownHostHashValue.AppendHostPattern<StringBuilder>(sb, hostIdentity.GetHostName(), hostIdentity.GetPort());
			}
		}
		PublicKeyEntry.AppendPublicKeyEntry<StringBuilder>(sb.Append(' '), serverKey);
		return KnownHostEntry.ParseKnownHostEntry(sb.ToString());
	}

	/*
	 * Invoked by {@link #prepareKnownHostEntry(ClientSession, SocketAddress, PublicKey)} in order to query whether to
	 * use a hashed value instead of a plain one for the written host name/address - default returns {@code null} -
	 * i.e., no hashing
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @param  hostIdentity  The entry's host name/address
	 * @return               The digester {@link NamedFactory} - {@code null} if no hashing is to be made
	 */
	protected internal virtual global::SshdSharp.Common.NamedFactory<Mac> GetHostValueDigester(ClientSession clientSession, SocketAddress remoteAddress, SshdSocketAddress hostIdentity) {
		return null;
	}

	/*
	 * Retrieves the host identities to be used when matching or updating an entry for it - by default returns the
	 * reported remote address and the original connection target host name/address (if same, then only one value is
	 * returned)
	 *
	 * @param  clientSession The {@link ClientSession}
	 * @param  remoteAddress The remote host address
	 * @return               A {@link Collection} of the {@code InetSocketAddress}-es to use - if {@code null}/empty
	 *                       then ignored (i.e., no matching is done or no entry is generated)
	 * @see                  ClientSession#getConnectAddress()
	 * @see                  SshdSocketAddress#toSshdSocketAddress(SocketAddress)
	 */
	protected internal virtual Collection<SshdSocketAddress> ResolveHostNetworkIdentities(ClientSession clientSession, SocketAddress remoteAddress) {
		/*
		 * NOTE !!! we do not resolve the fully-qualified name to avoid long DNS timeouts. Instead we use the reported
		 * peer address and the original connection target host
		 */
		Collection<SshdSocketAddress> candidates = new TreeSet<SshdSocketAddress>(SshdSocketAddress.BY_HOST_AND_PORT);
		candidates.Add(SshdSocketAddress.ToSshdSocketAddress(remoteAddress));
		SocketAddress connectAddress = clientSession.GetConnectAddress();
		candidates.Add(SshdSocketAddress.ToSshdSocketAddress(connectAddress));
		return candidates;
	}

	public virtual bool AcceptModifiedServerKey(ClientSession clientSession, SocketAddress remoteAddress, KnownHostEntry entry, PublicKey expected, PublicKey actual) {
		ModifiedServerKeyAcceptor acceptor = GetModifiedServerKeyAcceptor();
		if (acceptor != null) {
			return acceptor.AcceptModifiedServerKey(clientSession, remoteAddress, entry, expected, actual);
		}
		log.Warn("acceptModifiedServerKey({}) mismatched keys presented by {} for entry={}: expected={}-{}, actual={}-{}", clientSession, remoteAddress, entry, KeyUtils.GetKeyType(expected), KeyUtils.GetFingerPrint(expected), KeyUtils.GetKeyType(actual), KeyUtils.GetFingerPrint(actual));
		return false;
	}

	private void Init_() {
		keysSupplier = new AtomicReference<Supplier<Collection<KnownHostsServerKeyVerifier.HostEntryPair>>>(GetKnownHostSupplier(null, GetPath()));
	}
}
