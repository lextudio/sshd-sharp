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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISignature = SshdSharp.Common.Signature.ISignature;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <summary>Provides generic operations required of a security provider to support EdDSA and Ed25519.</summary>
/// <typeparam name="PUB">type of the public key supported by the security provider</typeparam>
/// <typeparam name="PRV">type of the private key supported by the security provider</typeparam>
[Sharpen.JavaName("EdDSASupport")]
public interface IEdDSASupport<out PUB, out PRV> where PUB : PublicKey where PRV : PrivateKey {
	/// <summary>The public key entry decoder implementation associated with the security provider.</summary>
	/// <value>the public key entry decoder implementation associated with the security provider.</value>
	global::SshdSharp.Common.Config.Keys.IPublicKeyEntryDecoder<PUB, PRV> EDDSAPublicKeyEntryDecoder { get; }

	/// <summary>The private key entry decoder implementation associated with the security provider.</summary>
	/// <value>the private key entry decoder implementation associated with the security provider.</value>
	global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PUB, PRV> OpenSSHEDDSAPrivateKeyEntryDecoder { get; }

	/// <summary>The signature implementation associated with the security provider.</summary>
	/// <value>the signature implementation associated with the security provider.</value>
	ISignature EDDSASigner { get; }

	/// <param name="key">the key to get the size of.</param>
	/// <returns>the size of the key if it is an EdDSA key, -1 otherwise.</returns>
	int GetEDDSAKeySize(Key key);

	/// <summary>The public key class type associated with the security provider.</summary>
	/// <value>the public key class type associated with the security provider.</value>
	System.Type EDDSAPublicKeyType { get; }

	/// <summary>The private key class type associated with the security provider.</summary>
	/// <value>the private key class type associated with the security provider.</value>
	System.Type EDDSAPrivateKeyType { get; }

	/// <param name="k1">the first key</param>
	/// <param name="k2">the second key</param>
	/// <returns>
	/// <c>true</c> if both keys are instances of the public key type associated with the security provider
	///            and they are equal.
	/// </returns>
	bool CompareEDDSAPPublicKeys(PublicKey k1, PublicKey k2);

	/// <param name="k1">the first key</param>
	/// <param name="k2">the second key</param>
	/// <returns>
	/// <c>true</c> if both keys are instances of the private key type associated with the security provider
	///            and they are equal.
	/// </returns>
	bool CompareEDDSAPrivateKeys(PrivateKey k1, PrivateKey k2);

	/// <param name="key">the private key</param>
	/// <returns>the public key associated with the private key.</returns>
	PUB RecoverEDDSAPublicKey(PrivateKey key);

	/// <param name="seed">the raw public key bytes</param>
	/// <returns>the associated public key</returns>
	PUB GenerateEDDSAPublicKey(byte[] seed);

	/// <param name="seed">the raw private key bytes</param>
	/// <returns>the associated private key</returns>
	PRV GenerateEDDSAPrivateKey(byte[] seed);

	/// <param name="buffer">the buffer to insert the public key into</param>
	/// <param name="key">the public key to be inserted into the buffer</param>
	/// <returns>the buffer that was passed in</returns>
	/// <typeparam name="B">type of the buffer</typeparam>
	B PutRawEDDSAPublicKey<B>(B buffer, PublicKey key) where B : Buffer;

	/// <param name="buffer">the buffer to insert the keys into</param>
	/// <param name="pubKey">the public key to be inserted into the buffer</param>
	/// <param name="prvKey">the private key to be inserted into the buffer</param>
	/// <returns>the buffer that was passed in</returns>
	/// <typeparam name="B">type of the buffer</typeparam>
	B PutEDDSAKeyPair<B>(B buffer, PublicKey pubKey, PrivateKey prvKey) where B : Buffer;

	/// <param name="publicKey">the public key</param>
	/// <returns>a key spec from the public key</returns>
	KeySpec CreatePublicKeySpec(PublicKey publicKey);

	/// <param name="privateKey">the private key</param>
	/// <returns>a key spec from the private key</returns>
	KeySpec CreatePrivateKeySpec(PrivateKey privateKey);

	/// <param name="publicKey">the public key</param>
	/// <returns>the raw public key bytes associated with the key</returns>
	byte[] GetPublicKeyData(PublicKey publicKey);

	/// <param name="privateKey">the private key</param>
	/// <returns>the raw private key bytes associated with the key</returns>
	byte[] GetPrivateKeyData(PrivateKey privateKey);

	/// <summary>The algorithm name used by the provider's <c>java.security.KeyFactory</c>.</summary>
	/// <value>the algorithm name used by the provider's <c>java.security.KeyFactory</c>.</value>
	string KeyFactoryAlgorithm { get; }
}

public static class IEdDSASupport {
	[Sharpen.JavaName("KEY_SIZE")] public const int KeySize = 256;

	[Sharpen.JavaName("ED25519_OID")] public const string Ed25519Oid = "1.3.101.112";

	/// <param name="keyData">the raw private key bytes.</param>
	/// <returns>a <c>KeyPair</c> from the given raw private key data.</returns>
	public static KeyPair DecodeEd25519KeyPair(byte[] keyData) {
		PrivateKey privateKey = IEdDSASupport.DecodeEdDSAPrivateKey(keyData);
		PublicKey publicKey = SecurityUtils.RecoverEDDSAPublicKey(privateKey);
		return new KeyPair(publicKey, privateKey);
	}

	/// <param name="keyData">the raw private key bytes.</param>
	/// <returns>the associated private key.</returns>
	public static PrivateKey DecodeEdDSAPrivateKey(byte[] keyData) {
		using (DERParser parser = new DERParser(keyData))
		{
			ASN1Object obj = parser.ReadObject();
			if (obj == null) {
				throw new StreamCorruptedException("Missing key data container");
			}
			ASN1Type objType = obj.ObjType;
			if (objType != ASN1Type.OctetString) {
				throw new StreamCorruptedException("Mismatched key data container type: " + objType);
			}
			return SecurityUtils.GenerateEDDSAPrivateKey(IKeyPairProvider.SshEd25519, obj.Value);
		}
	}
}
