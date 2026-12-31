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
namespace SshdSharp.Client.Auth.Hostbased;

using Sharpen;
using AbstractUserAuth = SshdSharp.Client.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using OsUtils = SshdSharp.Common.Util.OsUtils;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshConstants = SshdSharp.Common.SshConstants;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using UserAuth = SshdSharp.Client.Auth.UserAuth;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthHostBased : AbstractUserAuth, SignatureFactoriesManager, UserAuth {
	public const string NAME = "hostbased";

	protected internal Iterator<Map.Entry<KeyPair, List<X509Certificate>>> keys;

	protected internal Map.Entry<KeyPair, List<X509Certificate>> keyInfo;

	protected internal readonly HostKeyIdentityProvider clientHostKeys;

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	private string clientUsername;

	private string clientHostname;

	public UserAuthHostBased(HostKeyIdentityProvider clientHostKeys) : base(NAME) {
		this.clientHostKeys = clientHostKeys;
		// OK if null
	}

	public override void Init(global::SshdSharp.Client.Session.ClientSession session, string service) {
		base.Init(session, service);
		keys = HostKeyIdentityProvider.IteratorOf(session, clientHostKeys);
		// in case multiple calls to the method
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public virtual string ClientUsername {
		get {
			return clientUsername;
		}
		set {
			this.clientUsername = value;
		}
	}

	public virtual string ClientHostname {
		get {
			return clientHostname;
		}
		set {
			this.clientHostname = value;
		}
	}

	protected internal override bool SendAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service) {
		string name = Name;
		bool debugEnabled = log.IsDebugEnabled();
		string clientUsername = ResolveClientUsername(session);
		string clientHostname = ResolveClientHostname(session);
		HostBasedAuthenticationReporter reporter = session.HostBasedAuthenticationReporter;
		keyInfo = ((keys != null) && keys.HasNext()) ? keys.Next() : null;
		if (keyInfo == null) {
			if (debugEnabled) {
				log.Debug("sendAuthDataRequest({})[{}][{}] no more keys to send", session, service, name);
			}
			if (reporter != null) {
				reporter.SignalAuthenticationExhausted(session, service, clientUsername, clientHostname);
			}
			return false;
		}
		KeyPair kp = keyInfo.GetKey();
		PublicKey pub = kp.GetPublic();
		string keyType = KeyUtils.GetKeyType(pub);
		if (log.IsTraceEnabled()) {
			log.Trace("sendAuthDataRequest({})[{}][{}] current key details: type={}, fingerprint={}", session, service, name, keyType, KeyUtils.GetFingerPrint(pub));
		}
		Collection<global::SshdSharp.Common.NamedFactory<Signature>> factories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(SignatureFactoriesManager.ResolveSignatureFactories(this, session), "No signature factories for session=%s", session);
		Signature verifier = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(factories, keyType), "No signer could be located for key type=%s", keyType);
		byte[] id = session.SessionId;
		string username = session.Username;
		if (debugEnabled) {
			log.Debug("sendAuthDataRequest({})[{}][{}] client={}@{}", session, service, name, clientUsername, clientHostname);
		}
		int length = id.Length + username.Length + service.Length + clientUsername.Length + clientHostname.Length + keyType.Length + ByteArrayBuffer.DEFAULT_SIZE + Long.SIZE;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, length);
		buffer.Clear();
		buffer.PutRawPublicKey(pub);
		Collection<X509Certificate> certs = keyInfo.GetValue();
		if (GenericUtils.Size(certs) > 0) {
			foreach (X509Certificate c in certs) {
				// TODO make sure this yields DER encoding
				buffer.PutRawBytes(c.GetEncoded());
			}
		}
		verifier.InitSigner(session, kp.GetPrivate());
		byte[] keyBytes = buffer.CompactData;
		buffer = session.PrepareBuffer(SshConstants.SSH_MSG_USERAUTH_REQUEST, BufferUtils.Clear<Buffer>(buffer));
		buffer.PutString(username);
		buffer.PutString(service);
		buffer.PutString(name);
		buffer.PutString(keyType);
		buffer.PutBytes(keyBytes);
		buffer.PutString(clientHostname);
		buffer.PutString(clientUsername);
		byte[] signature = AppendSignature(session, service, keyType, pub, keyBytes, clientHostname, clientUsername, verifier, buffer);
		if (reporter != null) {
			reporter.SignalAuthenticationAttempt(session, service, kp, clientHostname, clientUsername, signature);
		}
		session.WritePacket(buffer);
		return true;
	}

	protected internal virtual byte[] AppendSignature(global::SshdSharp.Client.Session.ClientSession session, string service, string keyType, PublicKey key, byte[] keyBytes, string clientHostname, string clientUsername, Signature verifier, Buffer buffer) {
		byte[] id = session.SessionId;
		string username = session.Username;
		string name = Name;
		int length = id.Length + username.Length + service.Length + name.Length + keyType.Length + keyBytes.Length + clientHostname.Length + clientUsername.Length + ByteArrayBuffer.DEFAULT_SIZE + Long.SIZE;
		Buffer bs = new ByteArrayBuffer(length, false);
		bs.PutBytes(id);
		bs.PutByte(SshConstants.SSH_MSG_USERAUTH_REQUEST);
		bs.PutString(username);
		bs.PutString(service);
		bs.PutString(name);
		bs.PutString(keyType);
		bs.PutBytes(keyBytes);
		bs.PutString(clientHostname);
		bs.PutString(clientUsername);
		verifier.Update(session, bs.Array(), bs.Rpos(), bs.Available());
		byte[] signature = verifier.Sign(session);
		if (log.IsTraceEnabled()) {
			log.Trace("appendSignature({})[{}][{}] type={}, fingerprint={}, client={}@{}: signature={}", session, service, name, keyType, KeyUtils.GetFingerPrint(key), clientUsername, clientHostname, BufferUtils.ToHex(signature));
		}
		bs.Clear();
		bs.PutString(keyType);
		bs.PutBytes(signature);
		buffer.PutBytes(bs.Array(), bs.Rpos(), bs.Available());
		return signature;
	}

	protected internal override bool ProcessAuthDataRequest(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		int cmd = buffer.GetUByte();
		throw new System.InvalidOperationException("processAuthDataRequest(" + session + ")[" + service + "]" + " received unknown packet: cmd=" + SshConstants.GetCommandMessageName(cmd));
	}

	public virtual void SignalAuthMethodSuccess(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		HostBasedAuthenticationReporter reporter = session.HostBasedAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationSuccess(session, service, (keyInfo == null) ? null : keyInfo.GetKey(), ResolveClientHostname(session), ResolveClientUsername(session));
		}
	}

	public virtual void SignalAuthMethodFailure(global::SshdSharp.Client.Session.ClientSession session, string service, bool partial, List<string> serverMethods, Buffer buffer) {
		HostBasedAuthenticationReporter reporter = session.HostBasedAuthenticationReporter;
		if (reporter != null) {
			reporter.SignalAuthenticationFailure(session, service, (keyInfo == null) ? null : keyInfo.GetKey(), ResolveClientHostname(session), ResolveClientUsername(session), partial, serverMethods);
		}
	}

	protected internal virtual string ResolveClientUsername(global::SshdSharp.Client.Session.ClientSession session) {
		string value = ClientUsername;
		return GenericUtils.IsEmpty(Strings.Chars(value)) ? OsUtils.GetCurrentUser() : value;
	}

	protected internal virtual string ResolveClientHostname(global::SshdSharp.Client.Session.ClientSession session) {
		string value = ClientHostname;
		if (GenericUtils.IsEmpty(Strings.Chars(value))) {
			value = SshdSocketAddress.ToAddressString(SshdSocketAddress.GetFirstExternalNetwork4Address());
		}
		return GenericUtils.IsEmpty(Strings.Chars(value)) ? SshdSocketAddress.LOCALHOST_IPV4 : value;
	}
}
