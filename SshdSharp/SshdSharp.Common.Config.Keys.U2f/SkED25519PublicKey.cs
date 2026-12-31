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
namespace SshdSharp.Common.Config.Keys.U2f;

using Sharpen;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class SkED25519PublicKey : ISecurityKeyPublicKey<PublicKey> {
	[Sharpen.JavaName("ALGORITHM")] public const string Algorithm = "ED25519-SK";

	private readonly string appName;

	private readonly bool noTouchRequired;

	private readonly bool verifyRequired;

	private readonly PublicKey delegatePublicKey;

	/// <summary>Creates a new instance.</summary>
	/// <param name="appName">application name</param>
	/// <param name="noTouchRequired">whether the "no-touch-required" flag was present in authorized_keys</param>
	/// <param name="delegatePublicKey">the underlying real public key</param>
	/// <remarks>Deprecated. use <see cref="SkED25519PublicKey"/> instead</remarks>
	public SkED25519PublicKey(string appName, bool noTouchRequired, PublicKey delegatePublicKey) : this(appName, noTouchRequired, false, delegatePublicKey) {
	}

	public SkED25519PublicKey(string appName, bool noTouchRequired, bool verifyRequired, PublicKey delegatePublicKey) {
		this.appName = appName;
		this.noTouchRequired = noTouchRequired;
		this.verifyRequired = verifyRequired;
		ValidateUtils.CheckTrue(IKeyPairProvider.SshEd25519.Equals(KeyUtils.GetKeyType(delegatePublicKey)), "Key is not an ed25519 key");
		this.delegatePublicKey = delegatePublicKey;
	}

	public virtual string GetAlgorithm() {
		return Algorithm;
	}

	public virtual string KeyType => SkED25519PublicKeyEntryDecoder.KeyType;

	public virtual string GetFormat() {
		return null;
	}

	public virtual byte[] GetEncoded() {
		return null;
	}

	public virtual string AppName => appName;

	public virtual bool IsNoTouchRequired => noTouchRequired;

	public virtual bool IsVerifyRequired => verifyRequired;

	public virtual PublicKey DelegatePublicKey => delegatePublicKey;

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[appName=" + AppName + ", noTouchRequired=" + Strings.Of(IsNoTouchRequired) + ", verifyRequired=" + Strings.Of(IsVerifyRequired) + ", delegatePublicKey=" + DelegatePublicKey + "]";
	}

	public override int GetHashCode() {
		return Objects.Hash(appName, noTouchRequired, verifyRequired, delegatePublicKey);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		SkED25519PublicKey other = (SkED25519PublicKey)obj;
		return Objects.Equals(this.appName, other.appName) && this.noTouchRequired == other.noTouchRequired && this.verifyRequired == other.verifyRequired && SecurityUtils.CompareEDDSAPPublicKeys(this.delegatePublicKey, other.delegatePublicKey);
	}
}
