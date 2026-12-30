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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesHolder = SshdSharp.Common.Signature.SignatureFactoriesHolder;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;
using SignatureFactory = SshdSharp.Common.Signature.SignatureFactory;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Uses a {@link KeyPair} to generate the identity signature
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class KeyPairIdentity : PublicKeyIdentity, SignatureFactoriesHolder {
	private readonly KeyPair pair;

	private readonly List<global::SshdSharp.Common.NamedFactory<Signature>> signatureFactories;

	public KeyPairIdentity(SignatureFactoriesManager primary, SignatureFactoriesManager secondary, KeyPair pair) {
		this.signatureFactories = Collections.UnmodifiableList<global::SshdSharp.Common.NamedFactory<Signature>>(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Signature>, List<global::SshdSharp.Common.NamedFactory<Signature>>>(SignatureFactoriesManager.ResolveSignatureFactories(primary, secondary), "No available signature factories"));
		this.pair = Objects.RequireNonNull<KeyPair>(pair, "No key pair");
	}

	public virtual KeyPair GetKeyIdentity() {
		return pair;
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		return signatureFactories;
	}

	public virtual Map.Entry<string, byte[]> Sign(SessionContext session, string algo, byte[] data) {
		global::SshdSharp.Common.NamedFactory<Signature> factory;
		if (GenericUtils.IsEmpty(Strings.Chars(algo))) {
			KeyPair kp = GetKeyIdentity();
			algo = KeyUtils.GetKeyType(kp.GetPublic());
			// SSHD-1104 check if the key type is aliased
			factory = SignatureFactory.ResolveSignatureFactory(algo, GetSignatureFactories());
		}
		else {
			factory = NamedResource.FindByName<global::SshdSharp.Common.NamedFactory<Signature>>(algo, Strings.CASE_INSENSITIVE_ORDER, GetSignatureFactories());
		}
		Signature verifier = (factory == null) ? null : factory.Create();
		ValidateUtils.CheckNotNull<Signature>(verifier, "No signer could be located for key type=%s", algo);
		verifier.InitSigner(session, pair.GetPrivate());
		verifier.Update(session, data);
		byte[] signature = verifier.Sign(session);
		return new AbstractMap.SimpleImmutableEntry<string, byte[]>(factory.GetName(), signature);
	}

	public override string ToString() {
		KeyPair kp = GetKeyIdentity();
		PublicKey pubKey = kp.GetPublic();
		return this.GetType().GetSimpleName() + " type=" + KeyUtils.GetKeyType(pubKey) + ", factories=" + ((SignatureFactoriesHolder)this).GetSignatureFactoriesNameList() + ", fingerprint=" + KeyUtils.GetFingerPrint(pubKey);
	}
}
