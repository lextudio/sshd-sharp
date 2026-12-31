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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using SecureByteArrayOutputStream = SshdSharp.Common.Util.Io.Output.SecureByteArrayOutputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class GenericOpenSSHEd25519PrivateKeyEntryDecoder<PUB, PRV> : global::SshdSharp.Common.Config.Keys.Impl.AbstractPrivateKeyEntryDecoder<PUB, PRV>, global::SshdSharp.Common.Config.Keys.IPrivateKeyEntryDecoder<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	protected internal readonly IEdDSASupport<PUB, PRV> edDSASupport;

	public GenericOpenSSHEd25519PrivateKeyEntryDecoder(System.Type pubType, System.Type prvType, IEdDSASupport<PUB, PRV> edDSASupport) : base(pubType, prvType, Collections.SingletonList<string>(IKeyPairProvider.SshEd25519)) {
		this.edDSASupport = edDSASupport;
	}

	public override PRV DecodePrivateKey(ISessionContext session, string keyType, IFilePasswordProvider passwordProvider, InputStream keyData) {
		if (!IKeyPairProvider.SshEd25519.Equals(keyType)) {
			throw new InvalidKeyException("Unsupported key type: " + keyType);
		}
		if (!SecurityUtils.IsEDDSACurveSupported()) {
			throw new NoSuchAlgorithmException(SecurityUtils.Eddsa + " provider not supported");
		}
		// ed25519 bernstein naming: pk .. public key, sk .. secret key
		// we expect to find two byte arrays with the following structure (type:size):
		// [pk:32], [sk:32,pk:32]
		byte[] pk = GenericUtils.EmptyByteArray;
		byte[] keypair = GenericUtils.EmptyByteArray;
		try {
			pk = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(keyData, GenericOpenSSHEd25519PrivateKeyEntryDecoder.PkSize * 2);
			keypair = global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.ReadRLEBytes(keyData, GenericOpenSSHEd25519PrivateKeyEntryDecoder.KeypairSize * 2);
			if (pk.Length != GenericOpenSSHEd25519PrivateKeyEntryDecoder.PkSize) {
				throw new InvalidKeyException(Strings.Format("Unexpected pk size: %s (expected %s)", pk.Length, GenericOpenSSHEd25519PrivateKeyEntryDecoder.PkSize));
			}
			if (keypair.Length != GenericOpenSSHEd25519PrivateKeyEntryDecoder.KeypairSize) {
				throw new InvalidKeyException(Strings.Format("Unexpected keypair size: %s (expected %s)", keypair.Length, GenericOpenSSHEd25519PrivateKeyEntryDecoder.KeypairSize));
			}
			// verify that the keypair contains the expected pk
			// yes, it's stored redundant, this seems to mimic the output structure of the keypair generation interface
			if (!Arrays.Equals(pk, Arrays.CopyOfRange(keypair, GenericOpenSSHEd25519PrivateKeyEntryDecoder.SkSize, GenericOpenSSHEd25519PrivateKeyEntryDecoder.KeypairSize))) {
				throw new InvalidKeyException("Keypair did not contain the public key.");
			}
			byte[] sk = Arrays.CopyOf(keypair, GenericOpenSSHEd25519PrivateKeyEntryDecoder.SkSize);
			PRV privateKey = edDSASupport.GenerateEDDSAPrivateKey(sk);
			// we can now verify the generated pk matches the one we read
			if (!Arrays.Equals(edDSASupport.GetPublicKeyData(RecoverPublicKey(privateKey)), pk)) {
				throw new InvalidKeyException("The provided pk does NOT match the computed pk for the given sk.");
			}
			return privateKey;
		}
		finally {
			// get rid of sensitive data a.s.a.p
			Arrays.Fill(pk, unchecked((byte)(0)));
			Arrays.Fill(keypair, unchecked((byte)(0)));
		}
	}

	public virtual string EncodePrivateKey(SecureByteArrayOutputStream s, PrivateKey key0, PublicKey pubKey0) {
		PRV key = (PRV)(object)key0;
		PUB pubKey = (PUB)(object)pubKey0;
		Objects.RequireNonNull<PRV>(key, "No private key provided");
		// ed25519 bernstein naming: pk .. public key, sk .. secret key
		// we are expected to write the following arrays (type:size):
		// [pk:32], [sk:32,pk:32]
		byte[] sk = edDSASupport.GetPrivateKeyData(key);
		byte[] pk = edDSASupport.GetPublicKeyData(pubKey);
		Objects.RequireNonNull<byte[]>(sk, "No seed");
		byte[] keypair = new byte[GenericOpenSSHEd25519PrivateKeyEntryDecoder.KeypairSize];
		JavaSystem.Arraycopy(sk, 0, keypair, 0, GenericOpenSSHEd25519PrivateKeyEntryDecoder.SkSize);
		JavaSystem.Arraycopy(pk, 0, keypair, GenericOpenSSHEd25519PrivateKeyEntryDecoder.SkSize, GenericOpenSSHEd25519PrivateKeyEntryDecoder.PkSize);
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(s, pk);
		global::SshdSharp.Common.Config.Keys.IKeyEntryResolver.WriteRLEBytes(s, keypair);
		return IKeyPairProvider.SshEd25519;
	}

	public virtual bool IsPublicKeyRecoverySupported => true;

	public virtual PUB RecoverPublicKey(PrivateKey prvKey0) {
		PRV prvKey = (PRV)(object)prvKey0;
		return edDSASupport.RecoverEDDSAPublicKey(prvKey);
	}

	public override PUB ClonePublicKey(PublicKey key0) {
		PUB key = (PUB)(object)key0;
		if (key == null) {
			return default;
		}
		else {
			return GeneratePublicKey(edDSASupport.CreatePublicKeySpec(key));
		}
	}

	public override PRV ClonePrivateKey(PrivateKey key0) {
		PRV key = (PRV)(object)key0;
		if (key == null) {
			return default;
		}
		else {
			return GeneratePrivateKey(edDSASupport.CreatePrivateKeySpec(key));
		}
	}

	public override global::Sharpen.KeyPairGenerator KeyPairGenerator => SecurityUtils.GetKeyPairGenerator(SecurityUtils.Eddsa);

	public override KeyFactory KeyFactoryInstance => SecurityUtils.GetKeyFactory(SecurityUtils.Eddsa);
}

public static class GenericOpenSSHEd25519PrivateKeyEntryDecoder {
	[Sharpen.JavaName("PK_SIZE")] internal const int PkSize = 32;

	[Sharpen.JavaName("SK_SIZE")] internal const int SkSize = 32;

	[Sharpen.JavaName("KEYPAIR_SIZE")] internal const int KeypairSize = GenericOpenSSHEd25519PrivateKeyEntryDecoder.PkSize + GenericOpenSSHEd25519PrivateKeyEntryDecoder.SkSize;
}
