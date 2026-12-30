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
namespace SshdSharp.Common.Util.Security.Eddsa.Bouncycastle;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using EdDSAUtils = SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSAUtils;
using GenericSignatureEd25519 = SshdSharp.Common.Util.Security.Eddsa.Generic.GenericSignatureEd25519;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using Signature = SshdSharp.Common.Signature.Signature;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class BouncyCastleEdDSASupport : global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport<EdDSAPublicKey, EdDSAPrivateKey> {
	public BouncyCastleEdDSASupport() {
	}

	public virtual global::SshdSharp.Common.Config.Keys.PublicKeyEntryDecoder<EdDSAPublicKey, EdDSAPrivateKey> GetEDDSAPublicKeyEntryDecoder() {
		return new global::SshdSharp.Common.Util.Security.Eddsa.Generic.GenericEd25519PublicKeyDecoder<EdDSAPublicKey, EdDSAPrivateKey>(typeof(EdDSAPublicKey), typeof(EdDSAPrivateKey), this);
	}

	public virtual global::SshdSharp.Common.Config.Keys.PrivateKeyEntryDecoder<EdDSAPublicKey, EdDSAPrivateKey> GetOpenSSHEDDSAPrivateKeyEntryDecoder() {
		return new global::SshdSharp.Common.Util.Security.Eddsa.Generic.GenericOpenSSHEd25519PrivateKeyEntryDecoder<EdDSAPublicKey, EdDSAPrivateKey>(typeof(EdDSAPublicKey), typeof(EdDSAPrivateKey), this);
	}

	public virtual Signature GetEDDSASigner() {
		return new GenericSignatureEd25519(SecurityUtils.EDDSA);
	}

	public virtual int GetEDDSAKeySize(Key key) {
		return key is EdDSAKey ? global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport.KEY_SIZE : -1;
	}

	public virtual System.Type GetEDDSAPublicKeyType() {
		return typeof(EdDSAPublicKey);
	}

	public virtual System.Type GetEDDSAPrivateKeyType() {
		return typeof(EdDSAPrivateKey);
	}

	public virtual bool CompareEDDSAPPublicKeys(PublicKey k1, PublicKey k2) {
		if (!(k1 is EdDSAPublicKey) || !(k2 is EdDSAPublicKey)) {
			return false;
		}
		return k1.Equals(k2);
	}

	public virtual bool CompareEDDSAPrivateKeys(PrivateKey k1, PrivateKey k2) {
		if (!(k1 is EdDSAPrivateKey) || !(k2 is EdDSAPrivateKey)) {
			return false;
		}
		return k1.Equals(k2);
	}

	public virtual EdDSAPublicKey RecoverEDDSAPublicKey(PrivateKey key) {
		if (!(key is EdDSAPrivateKey)) {
			throw new InvalidKeyException("Private key is not " + SecurityUtils.EDDSA);
		}
		EdDSAPrivateKey edDSAKey = (EdDSAPrivateKey)key;
		return edDSAKey.GetPublicKey();
	}

	public virtual EdDSAPublicKey GenerateEDDSAPublicKey(byte[] seed) {
		KeyFactory factory = SecurityUtils.GetKeyFactory(GetKeyFactoryAlgorithm());
		return (EdDSAPublicKey)factory.GeneratePublic(EdDSAUtils.CreatePublicKeySpec(seed));
	}

	public virtual EdDSAPrivateKey GenerateEDDSAPrivateKey(byte[] seed) {
		KeyFactory factory = SecurityUtils.GetKeyFactory(GetKeyFactoryAlgorithm());
		return (EdDSAPrivateKey)factory.GeneratePrivate(EdDSAUtils.CreatePrivateKeySpec(seed));
	}

	public virtual B PutRawEDDSAPublicKey<B>(B buffer, PublicKey key) where B : Buffer {
		EdDSAPublicKey edKey = ValidateUtils.CheckInstanceOf<EdDSAPublicKey>(key, typeof(EdDSAPublicKey), "Not an EDDSA public key: %s", key);
		try {
			buffer.PutBytes(EdDSAUtils.GetBytes(edKey));
		}
		catch (InvalidKeyException e) {
			throw new System.ArgumentException(e.Message, e);
		}
		return buffer;
	}

	public virtual B PutEDDSAKeyPair<B>(B buffer, PublicKey pubKey, PrivateKey prvKey) where B : Buffer {
		ValidateUtils.CheckInstanceOf<EdDSAPublicKey>(pubKey, typeof(EdDSAPublicKey), "Not an EDDSA public key: %s", pubKey);
		ValidateUtils.CheckInstanceOf<EdDSAPrivateKey>(prvKey, typeof(EdDSAPrivateKey), "Not an EDDSA private key: %s", prvKey);
		throw new System.NotSupportedException("Full SSHD-440 implementation N/A");
	}

	public virtual KeySpec CreatePublicKeySpec(PublicKey publicKey0) {
		EdDSAPublicKey publicKey = (EdDSAPublicKey)publicKey0;
		return new X509EncodedKeySpec(publicKey.GetEncoded());
	}

	public virtual KeySpec CreatePrivateKeySpec(PrivateKey privateKey0) {
		EdDSAPrivateKey privateKey = (EdDSAPrivateKey)privateKey0;
		return new PKCS8EncodedKeySpec(privateKey.GetEncoded());
	}

	public virtual byte[] GetPublicKeyData(PublicKey publicKey0) {
		EdDSAPublicKey publicKey = (EdDSAPublicKey)publicKey0;
		try {
			return publicKey == null ? null : EdDSAUtils.GetBytes(publicKey);
		}
		catch (InvalidKeyException e) {
			throw new System.ArgumentException(e.Message, e);
		}
	}

	public virtual byte[] GetPrivateKeyData(PrivateKey privateKey0) {
		EdDSAPrivateKey privateKey = (EdDSAPrivateKey)privateKey0;
		try {
			return EdDSAUtils.GetBytes(privateKey);
		}
		catch (InvalidKeyException e) {
			throw new System.IO.IOException(e.Message, e);
		}
	}

	public virtual string GetKeyFactoryAlgorithm() {
		return SecurityUtils.ED25519;
	}
}
