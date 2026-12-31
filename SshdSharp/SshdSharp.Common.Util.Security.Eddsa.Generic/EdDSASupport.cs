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
namespace SshdSharp.Common.Util.Security.Eddsa.Generic;

using Sharpen;
using ASN1Object = SshdSharp.Common.Util.Io.Der.ASN1Object;
using ASN1Type = SshdSharp.Common.Util.Io.Der.ASN1Type;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using Signature = SshdSharp.Common.Signature.Signature;

/*
 * Provides generic operations required of a security provider to support EdDSA and Ed25519.
 *
 * @param  <PUB> type of the public key supported by the security provider
 * @param  <PRV> type of the private key supported by the security provider
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface EdDSASupport<out PUB, out PRV> where PUB : PublicKey where PRV : PrivateKey {
	/*
	 * @return the public key entry decoder implementation associated with the security provider.
	 */
	global::SshdSharp.Common.Config.Keys.PublicKeyEntryDecoder<PUB, PRV> EDDSAPublicKeyEntryDecoder { get; }

	/*
	 * @return the private key entry decoder implementation associated with the security provider.
	 */
	global::SshdSharp.Common.Config.Keys.PrivateKeyEntryDecoder<PUB, PRV> OpenSSHEDDSAPrivateKeyEntryDecoder { get; }

	/*
	 * @return the signature implementation associated with the security provider.
	 */
	Signature EDDSASigner { get; }

	/*
	 * @param  key the key to get the size of.
	 * @return     the size of the key if it is an EdDSA key, -1 otherwise.
	 */
	int GetEDDSAKeySize(Key key);

	/*
	 * @return the public key class type associated with the security provider.
	 */
	System.Type EDDSAPublicKeyType { get; }

	/*
	 * @return the private key class type associated with the security provider.
	 */
	System.Type EDDSAPrivateKeyType { get; }

	/*
	 * @param  k1 the first key
	 * @param  k2 the second key
	 * @return    {@code true} if both keys are instances of the public key type associated with the security provider
	 *            and they are equal.
	 */
	bool CompareEDDSAPPublicKeys(PublicKey k1, PublicKey k2);

	/*
	 * @param  k1 the first key
	 * @param  k2 the second key
	 * @return    {@code true} if both keys are instances of the private key type associated with the security provider
	 *            and they are equal.
	 */
	bool CompareEDDSAPrivateKeys(PrivateKey k1, PrivateKey k2);

	/*
	 * @param  key the private key
	 * @return     the public key associated with the private key.
	 */
	PUB RecoverEDDSAPublicKey(PrivateKey key);

	/*
	 * @param  seed the raw public key bytes
	 * @return      the associated public key
	 */
	PUB GenerateEDDSAPublicKey(byte[] seed);

	/*
	 * @param  seed the raw private key bytes
	 * @return      the associated private key
	 */
	PRV GenerateEDDSAPrivateKey(byte[] seed);

	/*
	 * @param  buffer the buffer to insert the public key into
	 * @param  key    the public key to be inserted into the buffer
	 * @return        the buffer that was passed in
	 * @param  <B>    type of the buffer
	 */
	B PutRawEDDSAPublicKey<B>(B buffer, PublicKey key) where B : Buffer;

	/*
	 * @param  buffer the buffer to insert the keys into
	 * @param  pubKey the public key to be inserted into the buffer
	 * @param  prvKey the private key to be inserted into the buffer
	 * @return        the buffer that was passed in
	 * @param  <B>    type of the buffer
	 */
	B PutEDDSAKeyPair<B>(B buffer, PublicKey pubKey, PrivateKey prvKey) where B : Buffer;

	/*
	 * @param  publicKey the public key
	 * @return           a key spec from the public key
	 */
	KeySpec CreatePublicKeySpec(PublicKey publicKey);

	/*
	 * @param  privateKey the private key
	 * @return            a key spec from the private key
	 */
	KeySpec CreatePrivateKeySpec(PrivateKey privateKey);

	/*
	 * @param  publicKey the public key
	 * @return           the raw public key bytes associated with the key
	 */
	byte[] GetPublicKeyData(PublicKey publicKey);

	/*
	 * @param  privateKey the private key
	 * @return            the raw private key bytes associated with the key
	 */
	byte[] GetPrivateKeyData(PrivateKey privateKey);

	/*
	 * @return the algorithm name used by the provider's {@link java.security.KeyFactory}.
	 */
	string KeyFactoryAlgorithm { get; }
}

public static class EdDSASupport {
	public const int KEY_SIZE = 256;

	/*
	 * @see <A HREF="https://tools.ietf.org/html/rfc8410#section-3">RFC8412 section 3</A>
	 */
	public const string ED25519_OID = "1.3.101.112";

	/*
	 * @param  keyData the raw private key bytes.
	 * @return         a {@link KeyPair} from the given raw private key data.
	 */
	public static KeyPair DecodeEd25519KeyPair(byte[] keyData) {
		PrivateKey privateKey = EdDSASupport.DecodeEdDSAPrivateKey(keyData);
		PublicKey publicKey = SecurityUtils.RecoverEDDSAPublicKey(privateKey);
		return new KeyPair(publicKey, privateKey);
	}

	/*
	 * @param  keyData the raw private key bytes.
	 * @return         the associated private key.
	 */
	public static PrivateKey DecodeEdDSAPrivateKey(byte[] keyData) {
		using (DERParser parser = new DERParser(keyData))
		{
			ASN1Object obj = parser.ReadObject();
			if (obj == null) {
				throw new StreamCorruptedException("Missing key data container");
			}
			ASN1Type objType = obj.ObjType;
			if (objType != ASN1Type.OCTET_STRING) {
				throw new StreamCorruptedException("Mismatched key data container type: " + objType);
			}
			return SecurityUtils.GenerateEDDSAPrivateKey(KeyPairProvider.SSH_ED25519, obj.Value);
		}
	}
}
