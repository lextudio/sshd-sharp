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
namespace SshdSharp.Client.Kex;

using Sharpen;
using AbstractClientSession = SshdSharp.Client.Session.AbstractClientSession;
using AbstractDH = SshdSharp.Common.Kex.AbstractDH;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using CurveSizeIndicator = SshdSharp.Common.Kex.CurveSizeIndicator;
using DHFactory = SshdSharp.Common.Kex.DHFactory;
using Digest = SshdSharp.Common.Digest.Digest;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyEncapsulationMethod = SshdSharp.Common.Kex.KeyEncapsulationMethod;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using Session = SshdSharp.Common.Session.Session;
using Signature = SshdSharp.Common.Signature.Signature;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Base class for DHG key exchange algorithms. Implementations will only have to configure the required data on the
 * {@link org.apache.sshd.common.kex.DHG} class in the {@link #getDH()} method.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DHGClient : AbstractDHClientKeyExchange {
	protected internal readonly DHFactory factory;

	protected internal AbstractDH dh;

	private KeyEncapsulationMethod.Client kemClient;

	protected internal DHGClient(DHFactory factory, Session session) : base(session) {
		this.factory = Objects.RequireNonNull<DHFactory>(factory, "No factory");
	}

	public sealed override string GetName() {
		return factory.GetName();
	}

	internal sealed class KeyExchangeFactory_1 : KeyExchangeFactory {
		internal KeyExchangeFactory_1(DHFactory val_delegate) {
			this.val_delegate = val_delegate;
		}

		public string GetName() {
			return val_delegate.GetName();
		}

		public KeyExchange CreateKeyExchange(Session session) {
			return new DHGClient(val_delegate, session);
		}

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.NamedFactory<object>)).GetSimpleName() + "<" + (typeof(KeyExchange)).GetSimpleName() + ">" + "[" + GetName() + "]";
		}

		internal readonly DHFactory val_delegate;
	}

	public static KeyExchangeFactory NewFactory(DHFactory @delegate) {
		return new KeyExchangeFactory_1(@delegate);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		dh = GetDH();
		hash = dh.GetHash();
		hash.Init();
		KeyEncapsulationMethod kem = dh.GetKeyEncapsulation();
		byte[] e;
		if (kem == null) {
			e = UpdateE(dh.GetE());
		}
		else {
			kemClient = kem.GetClient();
			kemClient.Init();
			e = kemClient.GetPublicKey();
			byte[] dhE = dh.GetE();
			int l = e.Length;
			e = Arrays.CopyOf(e, l + dhE.Length);
			JavaSystem.Arraycopy(dhE, 0, e, l, dhE.Length);
			e = UpdateE(e);
		}
		Session s = GetSession();
		if (log.IsDebugEnabled()) {
			log.Debug("init({})[{}] Send SSH_MSG_KEXDH_INIT", this, s);
		}
		Buffer buffer = s.CreateBuffer(SshConstants.SSH_MSG_KEXDH_INIT, e.Length + Integer.SIZE);
		dh.PutE(buffer, e);
		s.WritePacket(buffer);
	}

	protected internal virtual AbstractDH GetDH() {
		return factory.Create();
	}

	public override bool Next(int cmd, Buffer buffer) {
		AbstractClientSession session = GetClientSession();
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] process command={}", this, session, KeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		if (cmd != (sbyte)SshConstants.SSH_MSG_KEXDH_REPLY) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Protocol error: expected packet SSH_MSG_KEXDH_REPLY, got " + KeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		byte[] k_s = buffer.GetBytes();
		byte[] f = UpdateF(buffer);
		byte[] sig = buffer.GetBytes();
		if (kemClient == null) {
			dh.SetF(f);
			k = Normalize(dh.GetK());
		}
		else {
			try {
				int l = kemClient.GetEncapsulationLength();
				if (dh is CurveSizeIndicator) {
					int expectedLength = l + ((CurveSizeIndicator)dh).GetByteLength();
					if (f.Length != expectedLength) {
						throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Wrong F length (should be " + expectedLength + " bytes): " + f.Length);
					}
				}
				else if (f.Length <= l) {
					throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Strange F length: " + f.Length + "  <= " + l);
				}
				dh.SetF(Arrays.CopyOfRange(f, l, f.Length));
				Digest keyHash = dh.GetHash();
				keyHash.Init();
				keyHash.Update(kemClient.ExtractSecret(Arrays.CopyOf(f, l)));
				keyHash.Update(dh.GetK());
				k = keyHash.DoDigest();
			}
			catch (System.ArgumentException ex) {
				log.Error("Key encapsulation error", ex);
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Key encapsulation error: " + ex.Message);
			}
		}
		string keyAlg = session.GetNegotiatedKexParameter(KexProposalOption.SERVERKEYS);
		bool wantCert = KeyUtils.IsCertificateAlgorithm(keyAlg);
		buffer = new ByteArrayBuffer(k_s);
		PublicKey serverKey = buffer.GetRawPublicKey();
		PublicKey serverPublicHostKey = serverKey;
		if (serverKey is OpenSshCertificate) {
			OpenSshCertificate openSshKey = (OpenSshCertificate)serverKey;
			if (!wantCert) {
				log.Error("Got a server key certificate, but negotiated algorithm is {}", keyAlg);
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "OpenSshCertificate found with KEX algorithm " + keyAlg);
			}
			serverPublicHostKey = openSshKey.GetCertPubKey();
			try {
				VerifyCertificate(session, openSshKey);
			}
			catch (SshException e) {
				if (CoreModuleProperties.ABORT_ON_INVALID_CERTIFICATE.GetRequired(session).Value) {
					throw e;
				}
				else {
					// ignore certificate
					serverKey = openSshKey.GetCertPubKey();
					log.Info("Ignoring invalid certificate {}", openSshKey.GetId(), e);
				}
			}
		}
		else if (wantCert) {
			log.Error("Got a plain public key (not a certificate) for negotiated algorithm {}", keyAlg);
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Server did not send a certificate with KEX algorithm " + keyAlg);
		}
		buffer = new ByteArrayBuffer();
		buffer.PutBytes(v_c);
		buffer.PutBytes(v_s);
		buffer.PutBytes(i_c);
		buffer.PutBytes(i_s);
		buffer.PutBytes(k_s);
		dh.PutE(buffer, GetE());
		dh.PutF(buffer, f);
		buffer.PutBytes(k);
		hash.Update(buffer.Array(), 0, buffer.Available());
		h = hash.DoDigest();
		Signature verif = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(session.GetSignatureFactories(), keyAlg), "No verifier located for algorithm=%s", keyAlg);
		verif.InitVerifier(session, serverPublicHostKey);
		verif.Update(session, h);
		if (!verif.Verify(session, sig)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed for key type=" + keyAlg);
		}
		session.SetServerKey(serverKey);
		return true;
	}

	protected internal virtual void VerifyCertificate(Session session, OpenSshCertificate openSshKey) {
		PublicKey signatureKey = openSshKey.GetCaPubKey();
		string keyAlg = KeyUtils.GetKeyType(signatureKey);
		string keyId = openSshKey.GetId();
		if (!OpenSshCertificate.Type.HOST.Equals(openSshKey.GetType())) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed, not a host key (2) " + openSshKey.GetType() + " for key ID=" + keyId);
		}
		if (!OpenSshCertificate.IsValidNow(openSshKey)) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed, CA expired for key ID=" + keyId);
		}
		string sigAlg = openSshKey.GetSignatureAlgorithm();
		if (!keyAlg.Equals(KeyUtils.GetCanonicalKeyType(sigAlg))) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "Found invalid signature alg " + sigAlg + " for key ID=" + keyId + " using a " + keyAlg + " CA key");
		}
		Signature verif = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(session.GetSignatureFactories(), sigAlg), "No KeyExchange CA verifier located for algorithm=%s of key ID=%s", sigAlg, keyId);
		verif.InitVerifier(session, signatureKey);
		verif.Update(session, openSshKey.GetMessage());
		if (!verif.Verify(session, openSshKey.GetSignature())) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange CA signature verification failed for key type=" + keyAlg + " of key ID=" + keyId);
		}
		// OpenSSH < 10.3:
		//
		// "As a special case, a zero-length "valid principals" field means the certificate is valid for
		// any principal of the specified type."
		// See https://github.com/openssh/openssh-portable/blob/master/PROTOCOL.certkeys
		//
		// Empty principals in a host certificate mean the certificate is valid for any host.
		//
		// OpenSSH >= 10.3: such certificates are never valid.
		Collection<string> principals = openSshKey.GetPrincipals();
		if (!GenericUtils.IsEmpty(principals)) {
			/*
			 * We compare only the connect address against the principals and do not do any reverse DNS lookups. If one
			 * wants to connect with the IP it has to be included in the principals list of the certificate.
			 */
			SocketAddress connectSocketAddress = GetClientSession().GetConnectAddress();
			if (connectSocketAddress is SshdSocketAddress) {
				connectSocketAddress = ((SshdSocketAddress)connectSocketAddress).ToInetSocketAddress();
			}
			if (connectSocketAddress is InetSocketAddress) {
				string hostName = ((InetSocketAddress)connectSocketAddress).GetHostString();
				if (!HostMatches(principals, hostName)) {
					throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed, invalid principal " + hostName + " for key ID=" + keyId + " - allowed=" + principals);
				}
			}
			else {
				throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed, could not determine connect host for key ID=" + keyId);
			}
		}
		else if (!CoreModuleProperties.ALLOW_EMPTY_CERTIFICATE_PRINCIPALS.GetRequired(session).Value) {
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed because the certificate has no principals; key ID=" + keyId);
		}
		if (!GenericUtils.IsEmpty(openSshKey.GetCriticalOptions())) {
			// no critical option defined for host keys yet
			throw new SshException(SshConstants.SSH2_DISCONNECT_KEY_EXCHANGE_FAILED, "KeyExchange signature verification failed, unrecognized critical options " + openSshKey.GetCriticalOptions() + " for key ID=" + keyId);
		}
	}

	private Pattern WildcardToRegex(string wildcardPattern) {
		string re = "^\\Q" + wildcardPattern + "\\E$";
		re = re.Replace("?", "\\E.\\Q").ReplaceAll("\\*+", Matcher.QuoteReplacement("\\E.*?\\Q")).Replace("\\Q\\E", "");
		return Pattern.Compile(re);
	}

	private bool HostMatches(Collection<string> principals, string hostName) {
		return principals.Stream().Filter(new PredicateLambda<string>((s) => s != null && !s.IsEmpty())).AnyMatch(new PredicateLambda<string>((principal) => (principal.Contains("?") || principal.Contains("*")) ? WildcardToRegex(principal).Matcher(Strings.Chars(hostName)).Matches() : principal.Equals(hostName)));
	}
}
