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
namespace SshdSharp.Server.Auth.Pubkey;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostPatternValue = SshdSharp.Client.Config.Hosts.HostPatternValue;
using HostPatternsHolder = SshdSharp.Client.Config.Hosts.HostPatternsHolder;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using IPublicKeyEntryResolver = SshdSharp.Common.Config.Keys.IPublicKeyEntryResolver;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using InetAddressRange = SshdSharp.Common.Net.InetAddressRange;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;

/// <summary>
/// Checks against a <c>Collection</c> of <see cref="AuthorizedKeyEntry"/>s
///
/// Records the matched entry under a session attribute.
/// </summary>
public class AuthorizedKeyEntriesPublickeyAuthenticator : AbstractLoggingBean, IPublickeyAuthenticator {
	[Sharpen.JavaName("AUTHORIZED_KEY")] public static readonly IAttributeRepository.AttributeKey<AuthorizedKeyEntry> AuthorizedKey = new IAttributeRepository.AttributeKey<AuthorizedKeyEntry>();

	private Map<AuthorizedKeyEntry, PublicKey> resolvedKeys;

	private object id;

	public AuthorizedKeyEntriesPublickeyAuthenticator(object id, IServerSession session, Collection<AuthorizedKeyEntry> entries, IPublicKeyEntryResolver fallbackResolver) {
		this.id = id;
		int numEntries = GenericUtils.Size(entries);
		if (numEntries <= 0) {
			resolvedKeys = Collections.EmptyMap<AuthorizedKeyEntry, PublicKey>();
		}
		else {
			resolvedKeys = new HashMap<AuthorizedKeyEntry, PublicKey>(numEntries);
			foreach (AuthorizedKeyEntry e in entries) {
				PublicKey k = e.ResolvePublicKey(session, Collections.EmptyMap<string, string>(), fallbackResolver);
				if (k != null) {
					resolvedKeys.Put(e, k);
				}
			}
		}
	}

	/// <summary>Some kind of mnemonic identifier for the authenticator - used also in <c>toString()</c></summary>
	/// <value>Some kind of mnemonic identifier for the authenticator - used also in <c>toString()</c></value>
	public virtual object Id => id;

	public virtual bool Authenticate(string username, PublicKey key, IServerSession session) {
		if (MapEntryUtils.IsEmpty(resolvedKeys)) {
			if (log.IsDebugEnabled()) {
				log.Debug("authenticate({})[{}] no entries", username, session);
			}
			return false;
		}
		PublicKey keyToCheck = key;
		bool isCert = false;
		if (key is IOpenSshCertificate) {
			keyToCheck = ((IOpenSshCertificate)key).CaPubKey;
			isCert = true;
		}
		foreach (Map.Entry<AuthorizedKeyEntry, PublicKey> e in resolvedKeys.EntrySet()) {
			AuthorizedKeyEntry entry = e.GetKey();
			if (isCert == entry.LoginOptions.ContainsKey("cert-authority") && KeyUtils.CompareKeys(keyToCheck, e.GetValue())) {
				if (log.IsDebugEnabled()) {
					log.Debug("authenticate({})[{}] match found", username, session);
				}
				if (!MatchesLoginOptions(entry, username, session)) {
					continue;
				}
				if (isCert && !MatchesPrincipals(entry, username, (IOpenSshCertificate)key, session)) {
					continue;
				}
				if (session != null) {
					session.SetAttribute<AuthorizedKeyEntry>(AuthorizedKey, entry);
				}
				return true;
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("authenticate({})[{}] no match found", username, session);
		}
		return false;
	}

	protected internal virtual bool MatchesLoginOptions(AuthorizedKeyEntry entry, string username, IServerSession session) {
		Map<string, string> options = entry.LoginOptions;
		if (MapEntryUtils.IsEmpty(options)) {
			return true;
		}
		if (!MatchesExpiryTime(username, session, options.Get("expiry-time"))) {
			return false;
		}
		return MatchesFrom(username, session, options.Get("from"));
	}

	protected internal virtual bool MatchesExpiryTime(string username, IServerSession session, string expiryTime) {
		if (GenericUtils.IsEmpty(Strings.Chars(expiryTime))) {
			return true;
		}
		try {
			Instant expiry = ParseExpiryTime(expiryTime);
			if (Instant.Now().IsBefore(expiry)) {
				return true;
			}
			log.Debug("authenticate({})[{}] authorized key rejected, expiry-time has passed: {}", username, session, expiryTime);
		}
		catch (DateTimeException e) {
			log.Debug("authenticate({})[{}] authorized key rejected, invalid expiry-time: {}", username, session, expiryTime, e);
		}
		catch (System.ArgumentException e) {
			log.Debug("authenticate({})[{}] authorized key rejected, invalid expiry-time: {}", username, session, expiryTime, e);
		}
		return false;
	}

	protected internal virtual Instant ParseExpiryTime(string expiryTime) {
		string value = GenericUtils.TrimToEmpty(expiryTime);
		bool utc = value.EndsWithOrdinal("Z");
		if (utc) {
			value = value.SubstringTo(0, value.Length - 1);
		}
		ZoneId zone = utc ? ZoneOffset.UTC : ZoneId.SystemDefault();
		switch (value.Length) {
		case 8:
			return ((ChronoZonedDateTime<LocalDate>)LocalDate.Parse(Strings.Chars(value), DateTimeFormatter.BASIC_ISO_DATE).AtStartOfDay(zone)).ToInstant();
		case 12:
			return ((ChronoZonedDateTime<LocalDate>)LocalDateTime.Parse(Strings.Chars(value), DateTimeFormatter.OfPattern("yyyyMMddHHmm")).AtZone(zone)).ToInstant();
		case 14:
			return ((ChronoZonedDateTime<LocalDate>)LocalDateTime.Parse(Strings.Chars(value), DateTimeFormatter.OfPattern("yyyyMMddHHmmss")).AtZone(zone)).ToInstant();
		default:
			throw new System.ArgumentException("Unsupported expiry-time format: " + expiryTime);
		}
	}

	protected internal virtual bool MatchesFrom(string username, IServerSession session, string from) {
		if (GenericUtils.IsEmpty(Strings.Chars(from))) {
			return true;
		}
		InetSocketAddress remote = ResolveClientAddress(session);
		if (remote == null) {
			log.Debug("authenticate({})[{}] authorized key rejected, no client address for from={}", username, session, from);
			return false;
		}
		InetAddress remoteAddress = remote.GetAddress();
		string remoteHostAddress = (remoteAddress == null) ? remote.GetHostString() : remoteAddress.GetHostAddress();
		string remoteCanonicalHostName = (remoteAddress == null) ? remote.GetHostString() : remoteAddress.GetCanonicalHostName();
		bool matchFound = false;
		foreach (string pattern in from.SplitRegex(",")) {
			try {
				string candidate = GenericUtils.TrimToEmpty(pattern);
				if (GenericUtils.IsEmpty(Strings.Chars(candidate))) {
					continue;
				}
				bool negated = candidate[0] == HostPatternsHolder.NegationCharPattern;
				string rawPattern = negated ? candidate.Substring(1) : candidate;
				if (GenericUtils.IsEmpty(Strings.Chars(rawPattern))) {
					return false;
				}
				bool matched;
				if (InetAddressRange.IsCIDR(rawPattern)) {
					matched = (remoteAddress != null) && InetAddressRange.FromCIDR(rawPattern).Contains(remoteAddress);
				}
				else {
					HostPatternValue hostPattern = HostPatternsHolder.ToPattern(Strings.Chars(candidate));
					matched = HostPatternsHolder.IsHostMatch(remoteHostAddress, hostPattern.Pattern) || HostPatternsHolder.IsHostMatch(remoteCanonicalHostName, hostPattern.Pattern);
				}
				if (!matched) {
					continue;
				}
				if (negated) {
					log.Debug("authenticate({})[{}] authorized key rejected, client address matched negated from pattern: {}", username, session, candidate);
					return false;
				}
				matchFound = true;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
				log.Debug("authenticate({})[{}] authorized key rejected, invalid from pattern: {}", username, session, pattern, e);
				return false;
			}
		}
		if (!matchFound) {
			log.Debug("authenticate({})[{}] authorized key rejected, client address did not match from={}", username, session, from);
		}
		return matchFound;
	}

	protected internal virtual InetSocketAddress ResolveClientAddress(IServerSession session) {
		if (session == null) {
			return null;
		}
		SocketAddress address = session.ClientAddress;
		if (!(address is InetSocketAddress)) {
			address = session.RemoteAddress;
		}
		return (address is InetSocketAddress) ? (InetSocketAddress)address : null;
	}

	protected internal virtual bool MatchesPrincipals(AuthorizedKeyEntry entry, string username, IOpenSshCertificate cert, IServerSession session) {
		Collection<string> certPrincipals = cert.Principals;
		// OpenSSH < 10.3:
		//
		// "As a special case, a zero-length "valid principals" field means the certificate is valid for
		// any principal of the specified type."
		// See https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.certkeys
		//
		// This is true for user certificates unless they are checked via a TrustedUserCAKeys file, but
		// that is not what we implement here.
		// See https://man.openbsd.org/sshd_config#TrustedUserCAKeys
		//
		// OpenSSH >= 10.3: certificates without principals never match
		if (!GenericUtils.IsEmpty(certPrincipals)) {
			string allowedPrincipals = entry.LoginOptions.Get("principals");
			if (!GenericUtils.IsEmpty(Strings.Chars(allowedPrincipals))) {
				if (Stream.Of<string>(allowedPrincipals.SplitRegex(",")).Map<string>(new FunctionLambda<string, string>((a0_) => a0_.TrimAscii())).Filter(new PredicateLambda<string>((s) => !GenericUtils.IsEmpty(Strings.Chars(s)))).NoneMatch(new PredicateLambda<string>((arg0) => certPrincipals.Contains(arg0)))) {
					log.Debug("authenticate({})[{}] certificate match ignored, none of the allowed principals matched: {}", username, session, allowedPrincipals);
					return false;
				}
			}
			else {
				// We have a match for the certificate, but no principals from the entry: check that given
				// user name is in the certificate's principals.
				if (!certPrincipals.Contains(username)) {
					log.Debug("authenticate({})[{}] certificate match rejected, user not in certificate principals: {}", username, session, certPrincipals);
					return false;
				}
			}
		}
		else if (!CoreModuleProperties.AllowEmptyCertificatePrincipals.GetRequired(session).Value) {
			log.Debug("authenticate({})[{}] certificate match rejected because the certificate has no principals", username, session);
			return false;
		}
		return true;
	}

	public override string ToString() {
		return Objects.ToString(Id);
	}
}
