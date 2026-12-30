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
namespace SshdSharp.Server.Auth.Hostbased;

using Sharpen;
using AbstractUserAuth = SshdSharp.Server.Auth.AbstractUserAuth;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ServerSession = SshdSharp.Server.Session.ServerSession;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthHostBased : AbstractUserAuth, SignatureFactoriesManager {
	public const string NAME = "hostbased";

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	public UserAuthHostBased() : this(null) {
	}

	public UserAuthHostBased(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) : base(NAME) {
		this.factories = factories;
		// OK if null/empty
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		return factories;
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public override bool? DoAuth(Buffer buffer, bool init) {
		ValidateUtils.CheckTrue(init, "Instance not initialized");
		int dataLen = buffer.Available();
		string username = GetUsername();
		ServerSession session = GetSession();
		string keyType = buffer.GetString();
		int keyLen = buffer.GetInt();
		int keyOffset = buffer.Rpos();
		int remaining = buffer.Available();
		// Protect against malicious or corrupted packets
		if ((keyLen < 0) || (keyLen > remaining)) {
			log.Error("doAuth({}@{}) Illogical {} key length={} (max. available={})", username, session, keyType, keyLen, remaining);
			throw new System.IndexOutOfRangeException("Illogical " + keyType + " key length: " + keyLen);
		}
		Buffer buf = new ByteArrayBuffer(buffer.Array(), keyOffset, keyLen, true);
		PublicKey clientKey = buf.GetRawPublicKey();
		List<X509Certificate> certs = Collections.EmptyList<X509Certificate>();
		remaining = buf.Available();
		if (remaining > 0) {
			CertificateFactory cf = SecurityUtils.GetCertificateFactory("X.509");
			certs = new ArrayList<X509Certificate>();
			using (ByteArrayInputStream bais = new ByteArrayInputStream(buf.Array(), buf.Rpos(), remaining))
			{
				X509Certificate c = (X509Certificate)cf.GenerateCertificate(bais);
				certs.Add(c);
			}
		}
		buffer.Rpos(keyOffset + keyLen);
		string clientHostName = buffer.GetString();
		string clientUsername = buffer.GetString();
		byte[] signature = buffer.GetBytes();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) authenticate key type={}, fingerprint={}, client={}@{}, num-certs={}", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs));
		}
		HostBasedAuthenticator authenticator = session.GetHostBasedAuthenticator();
		if (authenticator == null) {
			if (debugEnabled) {
				log.Debug("doAuth({}@{}) key type={}, fingerprint={}, client={}@{}, num-certs={} - no authenticator", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs));
			}
			return Boolean.FALSE;
		}
		bool authed;
		try {
			authed = authenticator.Authenticate(session, username, clientKey, clientHostName, clientUsername, certs);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			Warn("doAuth({}@{}) failed ({}) to consult authenticator for {} key={}: {}", username, session, e.GetType().GetSimpleName(), keyType, KeyUtils.GetFingerPrint(clientKey), e.Message, e);
			throw new RuntimeSshException(e);
		}
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) key type={}, fingerprint={}, client={}@{}, num-certs={} - authentication result: {}", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs), authed);
		}
		if (!authed) {
			return Boolean.FALSE;
		}
		// verify signature
		Collection<global::SshdSharp.Common.NamedFactory<Signature>> factories = ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(SignatureFactoriesManager.ResolveSignatureFactories(this, session), "No signature factories for session=%s", session);
		Signature verifier = ValidateUtils.CheckNotNull<Signature>(global::SshdSharp.Common.NamedFactory.Create<Signature>(factories, keyType), "No verifier located for algorithm=%s", keyType);
		verifier.InitVerifier(session, clientKey);
		byte[] id = session.GetSessionId();
		buf = new ByteArrayBuffer(dataLen + id.Length + Long.SIZE, false);
		buf.PutBytes(id);
		buf.PutByte(SshConstants.SSH_MSG_USERAUTH_REQUEST);
		buf.PutString(username);
		buf.PutString(GetService());
		buf.PutString(GetName());
		buf.PutString(keyType);
		buf.PutUInt(keyLen);
		// copy the key + certificates
		buf.PutRawBytes(buffer.Array(), keyOffset, keyLen);
		buf.PutString(clientHostName);
		buf.PutString(clientUsername);
		if (log.IsTraceEnabled()) {
			log.Trace("doAuth({}@{}) key type={}, fingerprint={}, client={}@{}, num-certs={} - verification data: {}", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs), buf.ToHex());
			log.Trace("doAuth({}@{}) key type={}, fingerprint={}, client={}@{}, num-certs={} - expected signature: {}", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs), BufferUtils.ToHex(signature));
		}
		verifier.Update(session, buf.Array(), buf.Rpos(), buf.Available());
		if (!verifier.Verify(session, signature)) {
			throw new SignatureException("Key verification failed");
		}
		if (debugEnabled) {
			log.Debug("doAuth({}@{}) key type={}, fingerprint={}, client={}@{}, num-certs={} - verified signature", username, session, keyType, KeyUtils.GetFingerPrint(clientKey), clientUsername, clientHostName, GenericUtils.Size(certs));
		}
		return Boolean.TRUE;
	}
}
