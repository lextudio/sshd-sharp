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
namespace SshdSharp.Common.Signature;

using Sharpen;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

public abstract class AbstractSecurityKeySignature : Signature {
	[Sharpen.JavaName("FLAG_USER_PRESENCE")] private const int FlagUserPresence = 1 << 0;

	[Sharpen.JavaName("FLAG_VERIFIED")] private const int FlagVerified = 1 << 2;

	protected internal MessageDigest challengeDigest;

	private readonly string keyType;

	private global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey> publicKey;

	protected internal AbstractSecurityKeySignature(string keyType) {
		this.keyType = keyType;
	}

	public virtual void InitVerifier(SessionContext session, PublicKey key) {
		if (!(key is global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>)) {
			throw new System.ArgumentException("Only instances of SecurityKeyPublicKey can be used");
		}
		this.publicKey = (global::SshdSharp.Common.Config.Keys.U2f.SecurityKeyPublicKey<PublicKey>)(object)key;
		this.challengeDigest = SecurityUtils.GetMessageDigest("SHA-256");
	}

	public virtual void Update(SessionContext session, byte[] hash, int off, int len) {
		if (challengeDigest == null) {
			throw new System.InvalidOperationException("initVerifier must be called before update");
		}
		challengeDigest.Update(hash, off, len);
	}

	protected internal abstract string SignatureKeyType { get; }

	protected internal abstract Signature DelegateSignature { get; }

	public virtual bool Verify(SessionContext session, byte[] sig) {
		if (challengeDigest == null) {
			throw new System.InvalidOperationException("initVerifier must be called before verify");
		}
		ByteArrayBuffer data = new ByteArrayBuffer(sig);
		string keyType = data.GetString();
		if (!this.keyType.Equals(keyType)) {
			return false;
		}
		byte[] rawSig = data.GetBytes();
		byte flags = data.GetByte();
		long counter = data.GetUInt();
		// Check user-presence flag is present if required by the public key
		if ((flags & FlagUserPresence) != FlagUserPresence && !publicKey.IsNoTouchRequired) {
			return false;
		}
		if ((flags & FlagVerified) != FlagVerified && publicKey.IsVerifyRequired) {
			return false;
		}
		if (data.Available() > 0) {
			throw new SignatureException("Unexpected trailing data in signature");
		}
		// Re-encode signature in a format to match the delegate
		ByteArrayBuffer encoded = new ByteArrayBuffer();
		encoded.PutString(SignatureKeyType);
		encoded.PutBytes(rawSig);
		MessageDigest md = SecurityUtils.GetMessageDigest("SHA-256");
		byte[] appNameDigest = md.Digest(publicKey.AppName.GetBytes(StandardCharsets.UTF_8));
		byte[] challenge = this.challengeDigest.Digest();
		ByteArrayBuffer counterData = new ByteArrayBuffer(Integer.BYTES, false);
		counterData.PutUInt(counter);
		Signature @delegate = DelegateSignature;
		@delegate.InitVerifier(session, publicKey.DelegatePublicKey);
		@delegate.Update(session, appNameDigest);
		@delegate.Update(session, new byte[] { flags });
		@delegate.Update(session, counterData.CompactData);
		@delegate.Update(session, challenge);
		return @delegate.Verify(session, encoded.CompactData);
	}

	public virtual void InitSigner(SessionContext session, PrivateKey key) {
		throw new System.NotSupportedException("Security key private key signatures are unsupported.");
	}

	public virtual byte[] Sign(SessionContext session) {
		throw new System.NotSupportedException("Security key private key signatures are unsupported.");
	}

	public abstract string Algorithm { get; }
}
