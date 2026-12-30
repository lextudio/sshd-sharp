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
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class SkED25519PublicKey : SecurityKeyPublicKey<PublicKey> {
	public const string ALGORITHM = "ED25519-SK";

	private readonly string appName;

	private readonly bool noTouchRequired;

	private readonly bool verifyRequired;

	private readonly PublicKey delegatePublicKey;

	/*
	 * Creates a new instance.
	 *
	 * @param      appName           application name
	 * @param      noTouchRequired   whether the "no-touch-required" flag was present in authorized_keys
	 * @param      delegatePublicKey the underlying real public key
	 * @deprecated                   use {@link #SkED25519PublicKey(String, boolean, boolean, PublicKey)} instead
	 */
	public SkED25519PublicKey(string appName, bool noTouchRequired, PublicKey delegatePublicKey) : this(appName, noTouchRequired, false, delegatePublicKey) {
	}

	public SkED25519PublicKey(string appName, bool noTouchRequired, bool verifyRequired, PublicKey delegatePublicKey) {
		this.appName = appName;
		this.noTouchRequired = noTouchRequired;
		this.verifyRequired = verifyRequired;
		ValidateUtils.CheckTrue(KeyPairProvider.SSH_ED25519.Equals(KeyUtils.GetKeyType(delegatePublicKey)), "Key is not an ed25519 key");
		this.delegatePublicKey = delegatePublicKey;
	}

	public virtual string GetAlgorithm() {
		return ALGORITHM;
	}

	public virtual string GetKeyType() {
		return SkED25519PublicKeyEntryDecoder.KEY_TYPE;
	}

	public virtual string GetFormat() {
		return null;
	}

	public virtual byte[] GetEncoded() {
		return null;
	}

	public virtual string GetAppName() {
		return appName;
	}

	public virtual bool IsNoTouchRequired() {
		return noTouchRequired;
	}

	public virtual bool IsVerifyRequired() {
		return verifyRequired;
	}

	public virtual PublicKey GetDelegatePublicKey() {
		return delegatePublicKey;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[appName=" + GetAppName() + ", noTouchRequired=" + Strings.Of(IsNoTouchRequired()) + ", verifyRequired=" + Strings.Of(IsVerifyRequired()) + ", delegatePublicKey=" + GetDelegatePublicKey() + "]";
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
