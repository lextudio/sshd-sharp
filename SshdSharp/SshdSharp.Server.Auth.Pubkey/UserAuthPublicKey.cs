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
using AbstractUserAuth = SshdSharp.Server.Auth.AbstractUserAuth;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using AuthorizedKeyEntry = SshdSharp.Common.Config.Keys.AuthorizedKeyEntry;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using InetAddressRange = SshdSharp.Common.Net.InetAddressRange;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using PublicKeyEntryResolver = SshdSharp.Common.Config.Keys.PublicKeyEntryResolver;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthPublicKey : AbstractUserAuth, SignatureFactoriesManager {
	public const string NAME = "publickey";

	public static readonly AttributeRepository.AttributeKey<List<PublicKey>> AUTHENTICATED_KEYS = new AttributeRepository.AttributeKey<List<PublicKey>>();

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	public UserAuthPublicKey() : this(null) {
	}

	public UserAuthPublicKey(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) : base(NAME) {
		this.factories = factories;
		// OK if null/empty
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public override bool? DoAuth(Buffer buffer, bool init) {
		ValidateUtils.CheckTrue(init, "Instance not initialized");
		global::SshdSharp.Server.Session.ServerSession session = ServerSession;
		string username = Username;
		bool hasSig = buffer.GetBoolean();
		string alg = buffer.GetString();
		int oldLim = buffer.Wpos();
		int oldPos = buffer.Rpos();
		int len = buffer.GetInt();
		int remaining = buffer.Available();
		// Protect against malicious or corrupted packets
		if ((len < 0) || (len > remaining)) {
			log.Error("doAuth({}@{}) illogical algorithm={} signature length ({}) when remaining={}", username, session, alg, len, remaining);
			throw new System.IndexOutOfRangeException("Illogical signature length (" + len + ") for algorithm=" + alg);
		}
		buffer.Wpos(buffer.Rpos() + len);
		PublicKey key = buffer.GetRawPublicKey();
		PublicKey verifyKey = key;
		if (key is OpenSshCertificate) {
			OpenSshCertificate cert = (OpenSshCertificate)key;
			try {
				if (!OpenSshCertificate.Type.USER.Equals(cert.GetType())) {
					throw new CertificateException("not a user certificate");
				}
				if (!OpenSshCertificate.IsValidNow(cert)) {
					throw new CertificateException("expired");
				}
				VerifyCertificateSignature(session, cert);
				VerifyCriticalOptions(session, cert);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Warn("doAuth({}@{}): public key certificate (id={}) is not valid: {}", username, session, cert.Id, e.Message, e);
				return Boolean.FALSE;
			}
			// Need to use the certified public key for signature verification, not the certificate itself
			verifyKey = cert.CertPubKey;
		}
		List<PublicKey> previouslyAuthenticatedKeys = session.GetAttribute<List<PublicKey>>(AUTHENTICATED_KEYS);
		if (AlreadyAuthenticated(verifyKey, previouslyAuthenticatedKeys)) {
			return Boolean.FALSE;
		}
		Collection<global::SshdSharp.Common.NamedFactory<Signature>> factories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(SignatureFactoriesManager.ResolveSignatureFactories(this, session), "No signature factories for session=%s", session);
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) verify key type={}, factories={}, fingerprint={}", username, session, alg, NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Signature>>(factories), KeyUtils.GetFingerPrint(key));
		}
		Signature verifier = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(factories, alg), "No verifier located for algorithm=%s", alg);
		buffer.Wpos(oldLim);
		byte[] sig = hasSig ? buffer.GetBytes() : null;
		if (buffer.Available() > 0) {
			throw new SignatureException("Unexpected trailing data after signature");
		}
		PublickeyAuthenticator authenticator = session.PublickeyAuthenticator;
		if (authenticator == null) {
			if (debugEnabled) {
				log.Debug("doAuth({}@{}) key type={}, fingerprint={} - no authenticator", username, session, alg, KeyUtils.GetFingerPrint(key));
			}
			return Boolean.FALSE;
		}
		bool authed;
		try {
			authed = authenticator.Authenticate(username, key, session);
			// Also checks username against the certificate's principals, if key is a certificate.
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("doAuth({}@{}) failed ({}) to consult delegate for {} key={}: {}", username, session, e.GetType().GetSimpleName(), alg, KeyUtils.GetFingerPrint(key), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) key type={}, fingerprint={} - authentication result: {}", username, session, alg, KeyUtils.GetFingerPrint(key), authed);
		}
		if (!authed) {
			return Boolean.FALSE;
		}
		if (!hasSig) {
			SendPublicKeyResponse(session, username, alg, key, buffer.Array(), oldPos, 4 + len, buffer);
			return null;
		}
		PublicKey presentedKey = verifyKey;
		if (verifyKey is global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>) {
			AuthorizedKeyEntry entry = session.GetAttribute<AuthorizedKeyEntry>(AuthorizedKeyEntriesPublickeyAuthenticator.AUTHORIZED_KEY);
			if (entry != null) {
				// Use the key including the options defined in the entry.
				verifyKey = entry.ResolvePublicKey(session, entry.LoginOptions, PublicKeyEntryResolver.FAILING);
			}
		}
		verifier.InitVerifier(session, verifyKey);
		buffer.Rpos(oldPos);
		buffer.Wpos(oldPos + 4 + len);
		if (!VerifySignature(session, username, alg, key, buffer, verifier, sig)) {
			throw new SignatureException("Key verification failed");
		}
		if (previouslyAuthenticatedKeys == null) {
			previouslyAuthenticatedKeys = new ArrayList<PublicKey>();
			session.SetAttribute<List<PublicKey>>(AUTHENTICATED_KEYS, previouslyAuthenticatedKeys);
		}
		previouslyAuthenticatedKeys.Add(presentedKey);
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) key type={}, fingerprint={} - verified", username, session, alg, KeyUtils.GetFingerPrint(key));
		}
		return Boolean.TRUE;
	}

	protected internal virtual bool AlreadyAuthenticated(PublicKey key, List<PublicKey> previouslyAuthenticatedKeys) {
		if (GenericUtils.IsEmpty(previouslyAuthenticatedKeys)) {
			return false;
		}
		return previouslyAuthenticatedKeys.Stream().AnyMatch(new PredicateLambda<PublicKey>((k) => KeyUtils.CompareKeys(key, k)));
	}

	protected internal virtual void VerifyCertificateSignature(global::SshdSharp.Server.Session.ServerSession session, OpenSshCertificate cert) {
		PublicKey signatureKey = cert.CaPubKey;
		string keyAlg = KeyUtils.GetKeyType(signatureKey);
		string keyId = cert.Id;
		string sigAlg = cert.SignatureAlgorithm;
		if (!keyAlg.Equals(KeyUtils.GetCanonicalKeyType(sigAlg))) {
			throw new CertificateException("Found invalid signature alg " + sigAlg + " for key ID=" + keyId + " using a " + keyAlg + " CA key");
		}
		Signature verif = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(SignatureFactoriesManager.ResolveSignatureFactories(this, session), sigAlg), "No CA verifier located for algorithm=%s of key ID=%s", sigAlg, keyId);
		verif.InitVerifier(session, signatureKey);
		verif.Update(session, cert.Message);
		if (!verif.Verify(session, cert.Signature)) {
			throw new CertificateException("CA signature verification failed for key type=" + keyAlg + " of key ID=" + keyId);
		}
	}

	protected internal virtual void VerifyCriticalOptions(global::SshdSharp.Server.Session.ServerSession session, OpenSshCertificate cert) {
		Map<string, string> criticalOptions = cert.CriticalOptionsMap;
		foreach (string option in criticalOptions.KeySet()) {
			if (OpenSshCertificate.VERIFY_REQUIRED.Equals(option)) {
				throw new CertificateException("Rejected by verify-required critical option: not implemented yet, have certificate type " + cert.KeyType);
			}
			else if (OpenSshCertificate.SOURCE_ADDRESS.Equals(option)) {
				VerifyCertificateSources(session, cert);
			}
			else if (OpenSshCertificate.FORCE_COMMAND.Equals(option)) {
				throw new CertificateException("Rejected by force-command critical option: not implemented yet");
			}
			else {
				throw new CertificateException("Rejected by unknown critical option " + option);
			}
		}
	}

	protected internal virtual void VerifyCertificateSources(global::SshdSharp.Server.Session.ServerSession session, OpenSshCertificate cert) {
		string allowedSources = cert.CriticalOptionsMap.Get(OpenSshCertificate.SOURCE_ADDRESS);
		if (allowedSources == null) {
			return;
		}
		SocketAddress remote = session.RemoteAddress;
		if (remote is InetSocketAddress) {
			InetAddress remoteAddress = ((InetSocketAddress)remote).GetAddress();
			foreach (string allowed in allowedSources.SplitRegex(",")) {
				string cidr = allowed.TrimAscii();
				if (GenericUtils.IsEmpty(Strings.Chars(cidr))) {
					continue;
				}
				try {
					if (InetAddressRange.FromCIDR(cidr).Contains(remoteAddress)) {
						return;
					}
				}
				catch (System.ArgumentException e) {
					throw new CertificateException("Invalid CIDR range '" + cidr + "' in source-address critical option");
				}
			}
			throw new CertificateException("Rejected by source-address critical option; not allowed from " + remoteAddress);
		}
	}

	protected internal virtual bool VerifySignature(global::SshdSharp.Server.Session.ServerSession session, string username, string alg, PublicKey key, Buffer buffer, Signature verifier, byte[] sig) {
		byte[] id = session.SessionId;
		string service = Service;
		string name = Name;
		Buffer buf = new ByteArrayBuffer(id.Length + username.Length + service.Length + name.Length + alg.Length + ByteArrayBuffer.DEFAULT_SIZE + Long.SIZE, false);
		buf.PutBytes(id);
		buf.PutByte(SshConstants.SSH_MSG_USERAUTH_REQUEST);
		buf.PutString(username);
		buf.PutString(service);
		buf.PutString(name);
		buf.PutBoolean(true);
		buf.PutString(alg);
		buf.PutBuffer(buffer);
		if (log.IsTraceEnabled()) {
			log.Trace("verifySignature({}@{})[{}][{}] key type={}, fingerprint={} - verification data={}", username, session, service, name, alg, KeyUtils.GetFingerPrint(key), buf.ToHex());
			log.Trace("verifySignature({}@{})[{}][{}] key type={}, fingerprint={} - expected signature={}", username, session, service, name, alg, KeyUtils.GetFingerPrint(key), BufferUtils.ToHex(sig));
		}
		verifier.Update(session, buf.Array(), buf.Rpos(), buf.Available());
		return verifier.Verify(session, sig);
	}

	protected internal virtual void SendPublicKeyResponse(global::SshdSharp.Server.Session.ServerSession session, string username, string alg, PublicKey key, byte[] keyBlob, int offset, int blobLen, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("doAuth({}@{}) send SSH_MSG_USERAUTH_PK_OK for key type={}, fingerprint={}", username, session, alg, KeyUtils.GetFingerPrint(key));
		}
		Buffer buf = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_PK_OK, GenericUtils.Length(Strings.Chars(alg)) + blobLen + Integer.SIZE);
		buf.PutString(alg);
		buf.PutRawBytes(keyBlob, offset, blobLen);
		session.WritePacket(buf);
	}
}
