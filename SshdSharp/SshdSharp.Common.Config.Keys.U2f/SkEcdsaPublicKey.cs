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
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SkECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkECDSAPublicKeyEntryDecoder;

public class SkEcdsaPublicKey : ISecurityKeyPublicKey<ECPublicKey> {
	[Sharpen.JavaName("ALGORITHM")] public const string Algorithm = "ECDSA-SK";

	private readonly string appName;

	private readonly bool noTouchRequired;

	private readonly bool verifyRequired;

	private readonly ECPublicKey delegatePublicKey;

	/// <summary>Creates a new instance.</summary>
	/// <param name="appName">application name</param>
	/// <param name="noTouchRequired">whether the "no-touch-required" flag was present in authorized_keys</param>
	/// <param name="delegatePublicKey">the underlying real public key</param>
	/// <remarks>Deprecated. use <see cref="SkEcdsaPublicKey"/> instead</remarks>
	public SkEcdsaPublicKey(string appName, bool noTouchRequired, ECPublicKey delegatePublicKey) : this(appName, noTouchRequired, false, delegatePublicKey) {
	}

	public SkEcdsaPublicKey(string appName, bool noTouchRequired, bool verifyRequired, ECPublicKey delegatePublicKey) {
		this.appName = appName;
		this.noTouchRequired = noTouchRequired;
		this.verifyRequired = verifyRequired;
		this.delegatePublicKey = delegatePublicKey;
	}

	public virtual string GetAlgorithm() {
		return Algorithm;
	}

	public virtual string KeyType => SkECDSAPublicKeyEntryDecoder.KeyType;

	public virtual string GetFormat() {
		return null;
	}

	public virtual byte[] GetEncoded() {
		return null;
	}

	public virtual string AppName => appName;

	public virtual bool IsNoTouchRequired => noTouchRequired;

	public virtual bool IsVerifyRequired => verifyRequired;

	public virtual ECPublicKey DelegatePublicKey => delegatePublicKey;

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
		SkEcdsaPublicKey other = (SkEcdsaPublicKey)obj;
		return Objects.Equals(this.appName, other.appName) && this.noTouchRequired == other.noTouchRequired && this.verifyRequired == other.verifyRequired && KeyUtils.CompareECKeys(this.delegatePublicKey, other.delegatePublicKey);
	}
}
