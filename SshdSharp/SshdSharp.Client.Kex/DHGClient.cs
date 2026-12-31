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
using DHG = SshdSharp.Common.Kex.DHG;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ICurveSizeIndicator = SshdSharp.Common.Kex.ICurveSizeIndicator;
using IDHFactory = SshdSharp.Common.Kex.IDHFactory;
using IDigest = SshdSharp.Common.Digest.IDigest;
using IKeyEncapsulationMethod = SshdSharp.Common.Kex.IKeyEncapsulationMethod;
using IKeyExchange = SshdSharp.Common.Kex.IKeyExchange;
using IKeyExchangeFactory = SshdSharp.Common.Kex.IKeyExchangeFactory;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using ISession = SshdSharp.Common.Session.ISession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Base class for DHG key exchange algorithms. Implementations will only have to configure the required data on the
/// <see cref="DHG"/> class in the <see cref="DHGClient.DH"/> method.
/// </summary>
public class DHGClient : AbstractDHClientKeyExchange {
	protected internal readonly IDHFactory factory;

	protected internal AbstractDH dh;

	private IKeyEncapsulationMethod.IClient kemClient;

	protected internal DHGClient(IDHFactory factory, ISession session) : base(session) {
		this.factory = Objects.RequireNonNull<IDHFactory>(factory, "No factory");
	}

	public sealed override string Name => factory.Name;

	internal sealed class KeyExchangeFactory_1 : IKeyExchangeFactory {
		internal KeyExchangeFactory_1(IDHFactory val_delegate) {
			this.val_delegate = val_delegate;
		}

		public string Name => val_delegate.Name;

		public IKeyExchange CreateKeyExchange(ISession session) {
			return new DHGClient(val_delegate, session);
		}

		public override string ToString() {
			return (typeof(global::SshdSharp.Common.INamedFactory<object>)).GetSimpleName() + "<" + (typeof(IKeyExchange)).GetSimpleName() + ">" + "[" + Name + "]";
		}

		internal readonly IDHFactory val_delegate;
	}

	public static IKeyExchangeFactory NewFactory(IDHFactory @delegate) {
		return new KeyExchangeFactory_1(@delegate);
	}

	public override void Init(byte[] v_s, byte[] v_c, byte[] i_s, byte[] i_c) {
		base.Init(v_s, v_c, i_s, i_c);
		dh = DH;
		hash = dh.Hash;
		hash.Init();
		IKeyEncapsulationMethod kem = dh.KeyEncapsulation;
		byte[] e;
		if (kem == null) {
			e = UpdateE(dh.E);
		}
		else {
			kemClient = kem.GetClient();
			kemClient.Init();
			e = kemClient.PublicKey;
			byte[] dhE = dh.E;
			int l = e.Length;
			e = Arrays.CopyOf(e, l + dhE.Length);
			JavaSystem.Arraycopy(dhE, 0, e, l, dhE.Length);
			e = UpdateE(e);
		}
		ISession s = Session;
		if (log.IsDebugEnabled()) {
			log.Debug("init({})[{}] Send SSH_MSG_KEXDH_INIT", this, s);
		}
		Buffer buffer = s.CreateBuffer(SshConstants.SshMsgKexdhInit, e.Length + Integer.SIZE);
		dh.PutE(buffer, e);
		s.WritePacket(buffer);
	}

	protected internal virtual AbstractDH DH => factory.Create();

	public override bool Next(int cmd, Buffer buffer) {
		AbstractClientSession session = ClientSession;
		if (log.IsDebugEnabled()) {
			log.Debug("next({})[{}] process command={}", this, session, IKeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		if (cmd != (sbyte)SshConstants.SshMsgKexdhReply) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Protocol error: expected packet SSH_MSG_KEXDH_REPLY, got " + IKeyExchange.GetSimpleKexOpcodeName(cmd));
		}
		byte[] k_s = buffer.GetBytes();
		byte[] f = UpdateF(buffer);
		byte[] sig = buffer.GetBytes();
		if (kemClient == null) {
			dh.SetF(f);
			k = Normalize(dh.K);
		}
		else {
			try {
				int l = kemClient.EncapsulationLength;
				if (dh is ICurveSizeIndicator) {
					int expectedLength = l + ((ICurveSizeIndicator)dh).ByteLength;
					if (f.Length != expectedLength) {
						throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Wrong F length (should be " + expectedLength + " bytes): " + f.Length);
					}
				}
				else if (f.Length <= l) {
					throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Strange F length: " + f.Length + "  <= " + l);
				}
				dh.SetF(Arrays.CopyOfRange(f, l, f.Length));
				IDigest keyHash = dh.Hash;
				keyHash.Init();
				keyHash.Update(kemClient.ExtractSecret(Arrays.CopyOf(f, l)));
				keyHash.Update(dh.K);
				k = keyHash.Digest();
			}
			catch (System.ArgumentException ex) {
				log.Error("Key encapsulation error", ex);
				throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Key encapsulation error: " + ex.Message);
			}
		}
		string keyAlg = session.GetNegotiatedKexParameter(KexProposalOption.Serverkeys);
		bool wantCert = KeyUtils.IsCertificateAlgorithm(keyAlg);
		buffer = new ByteArrayBuffer(k_s);
		PublicKey serverKey = buffer.GetRawPublicKey();
		PublicKey serverPublicHostKey = serverKey;
		if (serverKey is IOpenSshCertificate) {
			IOpenSshCertificate openSshKey = (IOpenSshCertificate)serverKey;
			if (!wantCert) {
				log.Error("Got a server key certificate, but negotiated algorithm is {}", keyAlg);
				throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "OpenSshCertificate found with KEX algorithm " + keyAlg);
			}
			serverPublicHostKey = openSshKey.CertPubKey;
			try {
				VerifyCertificate(session, openSshKey);
			}
			catch (SshException e) {
				if (CoreModuleProperties.AbortOnInvalidCertificate.GetRequired(session).Value) {
					throw e;
				}
				else {
					// ignore certificate
					serverKey = openSshKey.CertPubKey;
					log.Info("Ignoring invalid certificate {}", openSshKey.Id, e);
				}
			}
		}
		else if (wantCert) {
			log.Error("Got a plain public key (not a certificate) for negotiated algorithm {}", keyAlg);
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Server did not send a certificate with KEX algorithm " + keyAlg);
		}
		buffer = new ByteArrayBuffer();
		buffer.PutBytes(v_c);
		buffer.PutBytes(v_s);
		buffer.PutBytes(i_c);
		buffer.PutBytes(i_s);
		buffer.PutBytes(k_s);
		dh.PutE(buffer, E);
		dh.PutF(buffer, f);
		buffer.PutBytes(k);
		hash.Update(buffer.Array(), 0, buffer.Available());
		h = hash.Digest();
		ISignature verif = ValidateUtils.CheckNotNull<ISignature>(global::SshdSharp.Common.INamedFactory.Create<ISignature>(session.SignatureFactories, keyAlg), "No verifier located for algorithm=%s", keyAlg);
		verif.InitVerifier(session, serverPublicHostKey);
		verif.Update(session, h);
		if (!verif.Verify(session, sig)) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed for key type=" + keyAlg);
		}
		session.SetServerKey(serverKey);
		return true;
	}

	protected internal virtual void VerifyCertificate(ISession session, IOpenSshCertificate openSshKey) {
		PublicKey signatureKey = openSshKey.CaPubKey;
		string keyAlg = KeyUtils.GetKeyType(signatureKey);
		string keyId = openSshKey.Id;
		if (!IOpenSshCertificate.Type.Host.Equals(openSshKey.GetType())) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed, not a host key (2) " + openSshKey.GetType() + " for key ID=" + keyId);
		}
		if (!IOpenSshCertificate.IsValidNow(openSshKey)) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed, CA expired for key ID=" + keyId);
		}
		string sigAlg = openSshKey.SignatureAlgorithm;
		if (!keyAlg.Equals(KeyUtils.GetCanonicalKeyType(sigAlg))) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "Found invalid signature alg " + sigAlg + " for key ID=" + keyId + " using a " + keyAlg + " CA key");
		}
		ISignature verif = ValidateUtils.CheckNotNull<ISignature>(global::SshdSharp.Common.INamedFactory.Create<ISignature>(session.SignatureFactories, sigAlg), "No KeyExchange CA verifier located for algorithm=%s of key ID=%s", sigAlg, keyId);
		verif.InitVerifier(session, signatureKey);
		verif.Update(session, openSshKey.Message);
		if (!verif.Verify(session, openSshKey.Signature)) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange CA signature verification failed for key type=" + keyAlg + " of key ID=" + keyId);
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
		Collection<string> principals = openSshKey.Principals;
		if (!GenericUtils.IsEmpty(principals)) {
			/*
			 * We compare only the connect address against the principals and do not do any reverse DNS lookups. If one
			 * wants to connect with the IP it has to be included in the principals list of the certificate.
			 */
			SocketAddress connectSocketAddress = ClientSession.ConnectAddress;
			if (connectSocketAddress is SshdSocketAddress) {
				connectSocketAddress = ((SshdSocketAddress)connectSocketAddress).ToInetSocketAddress();
			}
			if (connectSocketAddress is InetSocketAddress) {
				string hostName = ((InetSocketAddress)connectSocketAddress).GetHostString();
				if (!HostMatches(principals, hostName)) {
					throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed, invalid principal " + hostName + " for key ID=" + keyId + " - allowed=" + principals);
				}
			}
			else {
				throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed, could not determine connect host for key ID=" + keyId);
			}
		}
		else if (!CoreModuleProperties.AllowEmptyCertificatePrincipals.GetRequired(session).Value) {
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed because the certificate has no principals; key ID=" + keyId);
		}
		if (!GenericUtils.IsEmpty(openSshKey.CriticalOptions)) {
			// no critical option defined for host keys yet
			throw new SshException(SshConstants.Ssh2DisconnectKeyExchangeFailed, "KeyExchange signature verification failed, unrecognized critical options " + openSshKey.CriticalOptions + " for key ID=" + keyId);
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
