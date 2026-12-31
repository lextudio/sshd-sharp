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
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactoriesHolder = SshdSharp.Common.Signature.ISignatureFactoriesHolder;
using ISignatureFactoriesManager = SshdSharp.Common.Signature.ISignatureFactoriesManager;
using ISignatureFactory = SshdSharp.Common.Signature.ISignatureFactory;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Uses a <c>KeyPair</c> to generate the identity signature</summary>
public class KeyPairIdentity : IPublicKeyIdentity, ISignatureFactoriesHolder {
	private readonly KeyPair pair;

	private readonly List<global::SshdSharp.Common.INamedFactory<ISignature>> signatureFactories;

	public KeyPairIdentity(ISignatureFactoriesManager primary, ISignatureFactoriesManager secondary, KeyPair pair) {
		this.signatureFactories = Collections.UnmodifiableList<global::SshdSharp.Common.INamedFactory<ISignature>>(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.INamedFactory<ISignature>, List<global::SshdSharp.Common.INamedFactory<ISignature>>>(ISignatureFactoriesManager.ResolveSignatureFactories(primary, secondary), "No available signature factories"));
		this.pair = Objects.RequireNonNull<KeyPair>(pair, "No key pair");
	}

	public virtual KeyPair KeyIdentity => pair;

	public virtual List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => signatureFactories;

	public virtual Map.Entry<string, byte[]> Sign(ISessionContext session, string algo, byte[] data) {
		global::SshdSharp.Common.INamedFactory<ISignature> factory;
		if (GenericUtils.IsEmpty(Strings.Chars(algo))) {
			KeyPair kp = KeyIdentity;
			algo = KeyUtils.GetKeyType(kp.GetPublic());
			// SSHD-1104 check if the key type is aliased
			factory = ISignatureFactory.ResolveSignatureFactory(algo, SignatureFactories);
		}
		else {
			factory = INamedResource.FindByName<global::SshdSharp.Common.INamedFactory<ISignature>>(algo, Strings.CASE_INSENSITIVE_ORDER, SignatureFactories);
		}
		ISignature verifier = (factory == null) ? null : factory.Create();
		ValidateUtils.CheckNotNull<ISignature>(verifier, "No signer could be located for key type=%s", algo);
		verifier.InitSigner(session, pair.GetPrivate());
		verifier.Update(session, data);
		byte[] signature = verifier.Sign(session);
		return new AbstractMap.SimpleImmutableEntry<string, byte[]>(factory.Name, signature);
	}

	public override string ToString() {
		KeyPair kp = KeyIdentity;
		PublicKey pubKey = kp.GetPublic();
		return this.GetType().GetSimpleName() + " type=" + KeyUtils.GetKeyType(pubKey) + ", factories=" + ((ISignatureFactoriesHolder)this).SignatureFactoriesNameList + ", fingerprint=" + KeyUtils.GetFingerPrint(pubKey);
	}
}
