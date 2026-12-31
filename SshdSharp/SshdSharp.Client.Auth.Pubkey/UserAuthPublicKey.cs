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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using AbstractUserAuth = SshdSharp.Client.Auth.AbstractUserAuth;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using DefaultClientKexExtensionHandler = SshdSharp.Common.Kex.Extension.DefaultClientKexExtensionHandler;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HostBoundPubkeyAuthentication = SshdSharp.Common.Kex.Extension.Parser.HostBoundPubkeyAuthentication;
using HostConfigEntry = SshdSharp.Client.Config.Hosts.HostConfigEntry;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesHolder = SshdSharp.Common.Signature.SignatureFactoriesHolder;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshConstants = SshdSharp.Common.SshConstants;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using UserInteraction = SshdSharp.Client.Auth.Keyboard.UserInteraction;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Implements the &quot;publickey&quot; authentication mechanism</summary>
public class UserAuthPublicKey : AbstractUserAuth, SignatureFactoriesManager, UserAuth {
	public const string NAME = "publickey";

	/// <summary>
	/// Is set on a <see cref="global::SshdSharp.Client.Session.ClientSession"/> when it is created; if <c>Boolean.FALSE</c>, no default identities shall be
	/// used.
	/// </summary>
	[Sharpen.JavaName("USE_DEFAULT_IDENTITIES")] public static readonly AttributeRepository.AttributeKey<bool?> UseDefaultIdentities = new AttributeRepository.AttributeKey<bool?>();

	/// <summary>
	/// Is set on a <see cref="global::SshdSharp.Client.Session.ClientSession"/> when it is created; contains the value of the <c>IdentityAgent</c> SSH config
	/// setting. May be the empty string if not specified in the
	/// <see cref="HostConfigEntry.IdentityAgent">HostConfigEntry</see>.
	/// </summary>
	[Sharpen.JavaName("IDENTITY_AGENT")] public static readonly AttributeRepository.AttributeKey<string> IdentityAgent = new AttributeRepository.AttributeKey<string>();

	protected internal readonly Deque<string> currentAlgorithms = new LinkedList<string>();

	protected internal Iterator<PublicKeyIdentity> keys;

	protected internal PublicKeyIdentity current;

	protected internal List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	protected internal string chosenAlgorithm;

	public UserAuthPublicKey() : this(null) {
	}

	public UserAuthPublicKey(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) : base(NAME) {
		this.factories = factories;
		// OK if null/empty
		SetCancellable(true);
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public override void Init(global::SshdSharp.Client.Session.ClientSession session, string service) {
		base.Init(session, service);
		ReleaseKeys();
		// just making sure in case multiple calls to the method
		try {
			keys = CreatePublicKeyIterator(session, this);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("init({})[{}] failed ({}) to initialize session keys: {}", session, service, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
	}

	protected internal virtual Iterator<PublicKeyIdentity> CreatePublicKeyIterator(global::SshdSharp.Client.Session.ClientSession session, SignatureFactoriesManager manager) {
		return new UserAuthPublicKeyIterator(session, manager);
	}

	protected internal override bool SendAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service) {
		bool debugEnabled = log.IsDebugEnabled();
		string currentAlgorithm = null;
		if (current == null) {
			// Just to be safe. (Paranoia)
			currentAlgorithms.Clear();
			chosenAlgorithm = null;
		}
		else if (!currentAlgorithms.IsEmpty()) {
			currentAlgorithm = currentAlgorithms.Poll();
			if (chosenAlgorithm != null) {
				Set<string> knownServerAlgorithms = session.GetAttribute<Set<string>>(DefaultClientKexExtensionHandler.ServerAlgorithms);
				if (knownServerAlgorithms != null && knownServerAlgorithms.Contains(chosenAlgorithm)) {
					// We've tried key 'current' with 'chosenAlgorithm', but it
					// failed. However, the server had told us it supported
					// 'chosenAlgorithm'. Thus it makes no sense to continue
					// with this key and other signature algorithms. Skip to the
					// next key, if any.
					if (log.IsDebugEnabled()) {
						log.Debug("sendAuthDataRequest({})[{}] server rejected publickey authentication with known signature algorithm {}", session, service, chosenAlgorithm);
					}
					currentAlgorithm = null;
				}
			}
		}
		PublicKeyAuthenticationReporter reporter = session.PublicKeyAuthenticationReporter;
		KeyPair keyPair;
		PublicKey pubKey;
		do {
			if (currentAlgorithm == null) {
				try {
					current = ResolveAttemptedPublicKeyIdentity(session, service, reporter);
				}
				catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
					Warn("sendAuthDataRequest({})[{}] failed ({}) to get next key: {}", session, service, e.GetType().GetSimpleName(), e.Message, e);
					throw new RuntimeSshException(e);
				}
				currentAlgorithms.Clear();
				chosenAlgorithm = null;
				if (current == null) {
					if (debugEnabled) {
						log.Debug("resolveAttemptedPublicKeyIdentity({})[{}] no more keys to send", session, service);
					}
					if (reporter != null) {
						reporter.SignalAuthenticationExhausted(session, service);
					}
					return false;
				}
			}
			if (log.IsTraceEnabled()) {
				log.Trace("sendAuthDataRequest({})[{}] current key details: {}", session, service, current);
			}
			try {
				keyPair = current.KeyIdentity;
			}
			catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
				Warn("sendAuthDataRequest({})[{}] failed ({}) to retrieve key identity: {}", session, service, e.GetType().GetSimpleName(), e.Message, e);
				throw new RuntimeSshException(e);
			}
			pubKey = keyPair.GetPublic();
			if (currentAlgorithm == null) {
				string keyType = KeyUtils.GetKeyType(pubKey);
				Set<string> aliases = new TreeSet<string>(Strings.CASE_INSENSITIVE_ORDER);
				aliases.AddAll(KeyUtils.GetAllEquivalentKeyTypes(keyType));
				aliases.Add(keyType);
				List<global::SshdSharp.Common.NamedFactory<Signature>> existingFactories = null;
				if (current is SignatureFactoriesHolder) {
					existingFactories = ((SignatureFactoriesHolder)current).SignatureFactories;
				}
				if (GenericUtils.IsEmpty(existingFactories)) {
					existingFactories = SignatureFactories;
				}
				if (GenericUtils.IsEmpty(existingFactories)) {
					existingFactories = session.SignatureFactories;
				}
				if (existingFactories != null) {
					// Select the factories by name and in order
					existingFactories.ForEach(new ConsumerLambda<global::SshdSharp.Common.NamedFactory<Signature>>((f) => {
						if (aliases.Contains(f.Name)) {
							currentAlgorithms.Add(f.Name);
						}
					}));
				}
				currentAlgorithm = currentAlgorithms.Poll();
				if (GenericUtils.IsEmpty(Strings.Chars(currentAlgorithm))) {
					currentAlgorithm = GetDefaultSignatureAlgorithm(session, service, current, keyPair, keyType);
					if (GenericUtils.IsEmpty(Strings.Chars(currentAlgorithm))) {
						currentAlgorithm = null;
						if (debugEnabled) {
							log.Debug("sendAuthDataRequest({})[{}] skipping {} key {}; no signature algorithm", session, service, keyType, KeyUtils.GetFingerPrint(pubKey));
						}
						if (reporter != null) {
							reporter.SignalIdentitySkipped(session, service, keyPair);
						}
					}
				}
			}
		} while (currentAlgorithm == null);
		string name = Name;
		int? hostBoundPubKeyVersion = session.GetAttribute<int?>(DefaultClientKexExtensionHandler.HostboundAuthentication);
		bool doHostBoundAuth = hostBoundPubKeyVersion != null && hostBoundPubKeyVersion.IntValue() == 0;
		if (doHostBoundAuth) {
			name = HostBoundPubkeyAuthentication.AuthName;
		}
		if (debugEnabled) {
			log.Debug("sendAuthDataRequest({})[{}] send SSH_MSG_USERAUTH_REQUEST request {} type={} - fingerprint={}", session, service, name, currentAlgorithm, KeyUtils.GetFingerPrint(pubKey));
		}
		if (reporter != null) {
			reporter.SignalAuthenticationAttempt(session, service, keyPair, currentAlgorithm);
		}
		chosenAlgorithm = currentAlgorithm;
		Buffer buffer = session.CreateBuffer(SshConstants.SshMsgUserauthRequest);
		buffer.PutString(session.Username);
		buffer.PutString(service);
		buffer.PutString(name);
		buffer.PutBoolean(false);
		buffer.PutString(currentAlgorithm);
		buffer.PutPublicKey(pubKey);
		if (doHostBoundAuth) {
			buffer.PutPublicKey(session.ServerKey);
		}
		SetCancellable(true);
		session.WritePacket(buffer);
		return true;
	}

	protected internal virtual PublicKeyIdentity ResolveAttemptedPublicKeyIdentity(global::SshdSharp.Client.Session.ClientSession session, string service) {
		return ResolveAttemptedPublicKeyIdentity(session, service, null);
	}

	protected internal virtual PublicKeyIdentity ResolveAttemptedPublicKeyIdentity(global::SshdSharp.Client.Session.ClientSession session, string service, PublicKeyAuthenticationReporter reporter) {
		if (keys != null) {
			while (keys.HasNext()) {
				PublicKeyIdentity nextKey = keys.Next();
				KeyPair identity = nextKey.KeyIdentity;
				PublicKey pk = identity.GetPublic();
				if (pk is OpenSshCertificate) {
					OpenSshCertificate cert = (OpenSshCertificate)pk;
					if (!OpenSshCertificate.Type.User.Equals(cert.GetType())) {
						log.Warn("resolveAttemptedPublicKeyIdentity({})[{}]: public key certificate {} {} (id={}) is not a user certificate", session, service, KeyUtils.GetKeyType(cert), KeyUtils.GetFingerPrint(cert), cert.Id);
						if (reporter != null) {
							reporter.SignalIdentitySkipped(session, service, identity);
						}
						continue;
					}
					if (!OpenSshCertificate.IsValidNow(cert)) {
						log.Warn("resolveAttemptedPublicKeyIdentity({})[{}]: public key certificate {} {} (id={}) is not valid now", session, service, KeyUtils.GetKeyType(cert), KeyUtils.GetFingerPrint(cert), cert.Id);
						if (reporter != null) {
							reporter.SignalIdentitySkipped(session, service, identity);
						}
						continue;
					}
				}
				return nextKey;
			}
		}
		UserInteraction ui = session.UserInteraction;
		if ((ui == null) || (!ui.IsInteractionAllowed(session))) {
			return null;
		}
		KeyPair kp = ui.ResolveAuthPublicKeyIdentityAttempt(session);
		if (kp == null) {
			return null;
		}
		return new KeyPairIdentity(this, session, kp);
	}

	/// <summary>
	/// Determines a signature algorithm name to use for the authentication request if none could be determined from the
	/// installed signature factories. If a non-<c>null</c> non-empty string is returned, it is used as is in
	/// the authentication.
	/// </summary>
	/// <param name="session"><see cref="global::SshdSharp.Client.Session.ClientSession"/> trying to authenticate</param>
	/// <param name="service">SSH service name</param>
	/// <param name="identity"><see cref="PublicKeyIdentity"/> considered to be used for authentication</param>
	/// <param name="keyPair"><c>KeyPair</c> from <c>identity</c></param>
	/// <param name="keyType">the key type of <c>keyPair</c></param>
	/// <returns>
	/// <c>null</c> or an empty string to skip this key and consider another key, if any, to use for
	///                   authentication, or a non-empty signature algorithm name to use for the authentication attempt
	///                   using the given <c>identity</c>
	/// </returns>
	/// <exception cref="System.Exception">if an error occurs</exception>
	/// <seealso cref="KeyAgentIdentity"/>
	/// <remarks>
	/// <para>
	/// This is mainly intended for use with identities from an SSH agent, where the SSH agent may be able to sign the
	/// request even if there is no appropriate signature factory present in Java. Whether it makes sense to allow this
	/// depends on the application logic and how it handles e.g. SSH config <c>PubkeyAcceptedKeyTypes</c> (or
	/// <c>PubkeyAcceptedAlgorithms</c>}.
	/// </para>
	/// <para>
	/// This default implementation always returns <c>null</c>, skipping the key.
	/// </para>
	/// </remarks>
	protected internal virtual string GetDefaultSignatureAlgorithm(global::SshdSharp.Client.Session.ClientSession session, string service, PublicKeyIdentity identity, KeyPair keyPair, string keyType) {
		return null;
	}

	protected internal override bool ProcessAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		string name = Name;
		PublicKey serverKey = null;
		int? hostBoundPubKeyVersion = session.GetAttribute<int?>(DefaultClientKexExtensionHandler.HostboundAuthentication);
		bool doHostBoundAuth = hostBoundPubKeyVersion != null && hostBoundPubKeyVersion.IntValue() == 0;
		if (doHostBoundAuth) {
			name = HostBoundPubkeyAuthentication.AuthName;
			serverKey = session.ServerKey;
		}
		int cmd = buffer.GetUByte();
		if (cmd != (sbyte)SshConstants.SshMsgUserauthPkOk) {
			throw new System.InvalidOperationException("processAuthDataRequest(" + session + ")[" + service + "][" + name + "]" + " received unknown packet: cmd=" + SshConstants.GetCommandMessageName(cmd));
		}
		/*
		 * Make sure the server echo-ed the same key we sent as sanctioned by RFC4252 section 7
		 */
		KeyPair keyPair;
		bool debugEnabled = log.IsDebugEnabled();
		try {
			keyPair = current.KeyIdentity;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("processAuthDataRequest({})[{}][{}] failed ({}) to retrieve key identity: {}", session, service, name, e.GetType().GetSimpleName(), e.Message, e);
			throw new RuntimeSshException(e);
		}
		PublicKey pubKey = keyPair.GetPublic();
		string rspKeyType = buffer.GetString();
		PublicKey rspKey = buffer.GetPublicKey();
		if (debugEnabled) {
			log.Debug("processAuthDataRequest({})[{}][{}] SSH_MSG_USERAUTH_PK_OK type={}, fingerprint={}", session, service, name, rspKeyType, KeyUtils.GetFingerPrint(rspKey));
		}
		if (!KeyUtils.CompareKeys(rspKey, pubKey)) {
			throw new InvalidKeySpecException("processAuthDataRequest(" + session + ")[" + service + "][" + name + "]" + " mismatched " + rspKeyType + " keys: expected=" + KeyUtils.GetFingerPrint(pubKey) + ", actual=" + KeyUtils.GetFingerPrint(rspKey));
		}
		if (!chosenAlgorithm.EqualsIgnoreCase(rspKeyType)) {
			log.Warn("processAuthDataRequest({})[{}][{}] sent algorithm {} but got back {} from {}", session, service, name, chosenAlgorithm, rspKeyType, session.ServerVersion);
		}
		string username = session.Username;
		string algo = chosenAlgorithm;
		int length = GenericUtils.Length(Strings.Chars(username)) + GenericUtils.Length(Strings.Chars(service)) + GenericUtils.Length(Strings.Chars(name)) + GenericUtils.Length(Strings.Chars(algo)) + ByteArrayBuffer.DefaultSize + Long.SIZE;
		buffer = session.CreateBuffer(SshConstants.SshMsgUserauthRequest, length);
		buffer.PutString(username);
		buffer.PutString(service);
		buffer.PutString(name);
		buffer.PutBoolean(true);
		buffer.PutString(algo);
		buffer.PutPublicKey(pubKey);
		if (serverKey != null) {
			buffer.PutPublicKey(serverKey);
		}
		if (debugEnabled) {
			log.Debug("processAuthDataRequest({})[{}][{}]: signing with algorithm {}", session, service, name, algo);
		}
		byte[] sig = AppendSignature(session, service, name, username, algo, pubKey, serverKey, buffer);
		PublicKeyAuthenticationReporter reporter = session.PublicKeyAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalSignatureAttempt(session, service, keyPair, algo, sig);
		}
		SetCancellable(false);
		session.WritePacket(buffer);
		return true;
	}

	protected internal virtual byte[] AppendSignature(global::SshdSharp.Client.Session.ClientSession session, string service, string name, string username, string algo, PublicKey key, PublicKey serverKey, Buffer buffer) {
		byte[] id = session.SessionId;
		int length = id.Length + username.Length + service.Length + name.Length + algo.Length + ByteArrayBuffer.DefaultSize + Long.SIZE;
		Buffer bs = new ByteArrayBuffer(length, false);
		bs.PutBytes(id);
		bs.PutByte(SshConstants.SshMsgUserauthRequest);
		bs.PutString(username);
		bs.PutString(service);
		bs.PutString(name);
		bs.PutBoolean(true);
		bs.PutString(algo);
		bs.PutPublicKey(key);
		if (serverKey != null) {
			bs.PutPublicKey(serverKey);
		}
		byte[] contents = bs.CompactData;
		byte[] sig;
		try {
			Map.Entry<string, byte[]> result = current.Sign(session, algo, contents);
			string factoryName = result.GetKey();
			ValidateUtils.CheckState(algo.EqualsIgnoreCase(factoryName), "Mismatched signature type generated: requested=%s, used=%s", algo, factoryName);
			sig = result.GetValue();
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("appendSignature({})[{}][{}] failed ({}) to sign contents using {}: {}", session, service, name, e.GetType().GetSimpleName(), algo, e.Message, e);
			throw new RuntimeSshException(e);
		}
		string signatureAlgo = KeyUtils.GetSignatureAlgorithm(algo, key);
		if (log.IsTraceEnabled()) {
			log.Trace("appendSignature({})[{}] name={}, key type={}, fingerprint={} - verification data={}", session, service, name, signatureAlgo, KeyUtils.GetFingerPrint(key), BufferUtils.ToHex(contents));
			log.Trace("appendSignature({})[{}] name={}, key type={}, fingerprint={} - generated signature={}", session, service, name, signatureAlgo, KeyUtils.GetFingerPrint(key), BufferUtils.ToHex(sig));
		}
		bs.Clear();
		bs.PutString(signatureAlgo);
		if (key is global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>) {
			bs.PutRawBytes(sig);
		}
		else {
			bs.PutBytes(sig);
		}
		buffer.PutBytes(bs.Array(), bs.Rpos(), bs.Available());
		return sig;
	}

	public virtual void SignalAuthMethodSuccess(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		PublicKeyIdentity successfulKey = current;
		KeyPair identity = (successfulKey == null) ? null : successfulKey.KeyIdentity;
		current = null;
		PublicKeyAuthenticationReporter reporter = session.PublicKeyAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationSuccess(session, service, identity);
		}
	}

	public virtual void SignalAuthMethodFailure(global::SshdSharp.Client.Session.ClientSession session, string service, bool partial, List<string> serverMethods, Buffer buffer) {
		PublicKeyIdentity keyUsed = current;
		if (partial) {
			// Actually a pubkey success, but we must continue with either this or another authentication method.
			//
			// Prevent re-use of this key if this instance of UserAuthPublicKey is used again. See OpenBSD sshd_config,
			// AuthenticationMethods: "If the publickey method is listed more than once, sshd(8) verifies that keys
			// that have been used successfully are not reused for subsequent authentications. For example,
			// "publickey,publickey" requires successful authentication using two different public keys."
			//
			// https://man.openbsd.org/sshd_config#AuthenticationMethods
			//
			// If the successful key was an RSA key, and we succeeded with an rsa-sha2-512 signature, we might otherwise
			// re-try that same key with an rsa-sha2-256 and ssh-rsa signature, which would be wrong. We have to
			// continue with the next available key from the iterator.
			//
			// Note that if a server imposes an order on the keys used in such a case (say, it requires successful
			// pubkey authentication first with key A, then with key B), it is the user's responsibility to ensure that
			// the iterator has the keys in that order, for instance by specifying them in that order in "IdentityFile"
			// directives in the host entry in the client-side ~/.ssh/config.
			current = null;
		}
		PublicKeyAuthenticationReporter reporter = session.PublicKeyAuthenticationReporter;
		if (reporter != null) {
			KeyPair identity = (keyUsed == null) ? null : keyUsed.KeyIdentity;
			reporter.SignalAuthenticationFailure(session, service, identity, partial, serverMethods);
		}
	}

	public override void Destroy() {
		try {
			ReleaseKeys();
		}
		catch (System.IO.IOException e) {
			throw new UncheckedIOException("Failed (" + e.GetType().GetSimpleName() + ") to close agent: " + e.Message, e);
		}
		base.Destroy();
		// for logging
	}

	protected internal virtual void ReleaseKeys() {
		currentAlgorithms.Clear();
		current = null;
		chosenAlgorithm = null;
		try {
			if (keys is Closeable) {
				if (log.IsTraceEnabled()) {
					log.Trace("releaseKeys({}) closing {}", ClientSession, keys);
				}
				((Closeable)(object)keys).Close();
			}
		}
		finally {
			keys = null;
		}
	}
}
