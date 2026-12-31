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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh;

using Sharpen;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class OpenSSHDSSPrivateKeyEntryDecoder : global::SshdSharp.Common.Config.Keys.Impl.AbstractPrivateKeyEntryDecoder<DSAPublicKey, DSAPrivateKey>, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<DSAPublicKey, DSAPrivateKey> {
	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSSHDSSPrivateKeyEntryDecoder Instance = new OpenSSHDSSPrivateKeyEntryDecoder();

	public OpenSSHDSSPrivateKeyEntryDecoder() : base(typeof(DSAPublicKey), typeof(DSAPrivateKey), Collections.UnmodifiableList<string>(Collections.SingletonList<string>(IKeyPairProvider.SshDss))) {
	}

	public override DSAPrivateKey DecodePrivateKey(ISessionContext session, string keyType, IFilePasswordProvider passwordProvider, InputStream keyData) {
		if (!IKeyPairProvider.SshDss.Equals(keyType)) {
			// just in case we were invoked directly
			throw new InvalidKeySpecException("Unexpected key type: " + keyType);
		}
		BigInteger p = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeBigInt(keyData);
		BigInteger q = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeBigInt(keyData);
		BigInteger g = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeBigInt(keyData);
		BigInteger y = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeBigInt(keyData);
		Objects.RequireNonNull<BigInteger>(y, "No public key data");
		// TODO run some validation on it
		BigInteger x = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.DecodeBigInt(keyData);
		return GeneratePrivateKey(new DSAPrivateKeySpec(x, p, q, g));
	}

	public virtual string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key0, PublicKey pubKey0) {
		DSAPrivateKey key = (DSAPrivateKey)key0;
		DSAPublicKey pubKey = (DSAPublicKey)pubKey0;
		Objects.RequireNonNull<DSAPrivateKey>(key, "No private key provided");
		DSAParams keyParams = Objects.RequireNonNull<DSAParams>(key.GetParams(), "No DSA params available");
		BigInteger p = keyParams.GetP();
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeBigInt(s, p);
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeBigInt(s, keyParams.GetQ());
		BigInteger g = keyParams.GetG();
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeBigInt(s, g);
		BigInteger x = key.GetX();
		BigInteger y = pubKey != null ? pubKey.GetY() : g.ModPow(x, p);
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeBigInt(s, y);
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.EncodeBigInt(s, x);
		return IKeyPairProvider.SshDss;
	}

	public virtual bool IsPublicKeyRecoverySupported => true;

	public virtual DSAPublicKey RecoverPublicKey(PrivateKey privateKey0) {
		DSAPrivateKey privateKey = (DSAPrivateKey)privateKey0;
		return KeyUtils.RecoverDSAPublicKey(privateKey);
	}

	public override DSAPublicKey ClonePublicKey(PublicKey key0) {
		DSAPublicKey key = (DSAPublicKey)key0;
		if (key == null) {
			return null;
		}
		DSAParams @params = key.GetParams();
		if (@params == null) {
			throw new InvalidKeyException("Missing parameters in key");
		}
		return GeneratePublicKey(new DSAPublicKeySpec(key.GetY(), @params.GetP(), @params.GetQ(), @params.GetG()));
	}

	public override DSAPrivateKey ClonePrivateKey(PrivateKey key0) {
		DSAPrivateKey key = (DSAPrivateKey)key0;
		if (key == null) {
			return null;
		}
		DSAParams @params = key.GetParams();
		if (@params == null) {
			throw new InvalidKeyException("Missing parameters in key");
		}
		return GeneratePrivateKey(new DSAPrivateKeySpec(key.GetX(), @params.GetP(), @params.GetQ(), @params.GetG()));
	}

	public override global::Sharpen.KeyPairGenerator KeyPairGenerator => SecurityUtils.GetKeyPairGenerator(KeyUtils.DssAlgorithm);

	public override KeyFactory KeyFactoryInstance => SecurityUtils.GetKeyFactory(KeyUtils.DssAlgorithm);
}
