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
namespace SshdSharp.Common.Config.Keys.Loader.Pem;

using Sharpen;
using ASN1Object = SshdSharp.Common.Util.Io.Der.ASN1Object;
using ASN1Type = SshdSharp.Common.Util.Io.Der.ASN1Type;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;
using Decryptor = SshdSharp.Common.Util.Security.Decryptor;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://tools.ietf.org/html/rfc5208">RFC 5208</A>
 */
public class PKCS8PEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	public const string BEGIN_MARKER = "BEGIN PRIVATE KEY";

	public const string BEGIN_ENCRYPTED_MARKER = "BEGIN ENCRYPTED PRIVATE KEY";

	public static readonly List<string> BEGINNERS = GenericUtils.UnmodifiableList<string>(BEGIN_MARKER, BEGIN_ENCRYPTED_MARKER);

	public const string END_MARKER = "END PRIVATE KEY";

	public const string END_ENCRYPTED_MARKER = "END ENCRYPTED PRIVATE KEY";

	public static readonly List<string> ENDERS = GenericUtils.UnmodifiableList<string>(END_MARKER, END_ENCRYPTED_MARKER);

	public const string PKCS8_FORMAT = "PKCS#8";

	public static readonly PKCS8PEMResourceKeyPairParser INSTANCE = new PKCS8PEMResourceKeyPairParser();

	public PKCS8PEMResourceKeyPairParser() : base(PKCS8_FORMAT, PKCS8_FORMAT, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		byte[] privateBytes = IoUtils.ToByteArray(stream);
		if (beginMarker.Contains(BEGIN_ENCRYPTED_MARKER)) {
			// RFC 5958 EncryptedPrivateKeyInfo.
			return DecryptKeyPairs(session, resourceKey, passwordProvider, privateBytes);
		}
		PKCS8PrivateKeyInfo pkcs8Info = new PKCS8PrivateKeyInfo(privateBytes);
		try {
			return ExtractKeyPairs(privateBytes, pkcs8Info);
		}
		finally {
			pkcs8Info.Clear();
			Arrays.Fill(privateBytes, unchecked((byte)(0)));
		}
	}

	public virtual Collection<KeyPair> DecryptKeyPairs(SessionContext session, NamedResource resourceKey, FilePasswordProvider passwordProvider, byte[] encrypted) {
		if (passwordProvider == null) {
			throw new CredentialException("Missing password provider for encrypted resource=" + resourceKey);
		}
		// This requires Bouncy Castle due to various bugs regarding PBES2 in various Java versions.
		//
		// See https://stackoverflow.com/questions/66286457/load-an-encrypted-pcks8-pem-private-key-in-java
		Decryptor decryptor = SecurityUtils.GetBouncycastleEncryptedPrivateKeyInfoDecryptor();
		Collection<KeyPair> keyPairs = passwordProvider.Decode<Collection<KeyPair>>(session, resourceKey, new FilePasswordProvider.DecoderLambda<Collection<KeyPair>>((password) => {
			char[] key = password.ToCharArray();
			try {
				byte[] decrypted = decryptor.Decrypt(encrypted, key);
				PKCS8PrivateKeyInfo pkcs8Info = new PKCS8PrivateKeyInfo(decrypted);
				try {
					return ExtractKeyPairs(decrypted, pkcs8Info);
				}
				finally {
					pkcs8Info.Clear();
					Arrays.Fill(decrypted, unchecked((byte)(0)));
				}
			}
			finally {
				Arrays.Fill(key, unchecked((char)(0)));
			}
		}));
		return keyPairs == null ? Collections.EmptyList<KeyPair>() : keyPairs;
	}

	public virtual Collection<KeyPair> ExtractKeyPairs(byte[] encBytes, PKCS8PrivateKeyInfo pkcs8Info) {
		List<int?> oidAlgorithm = pkcs8Info.GetAlgorithmIdentifier();
		string oid = GenericUtils.Join<int?>(oidAlgorithm, '.');
		KeyPair kp;
		if (SecurityUtils.IsECCSupported() && ECDSAPEMResourceKeyPairParser.ECDSA_OID.Equals(oid)) {
			ASN1Object privateKeyBytes = pkcs8Info.GetPrivateKeyBytes();
			ASN1Object extraInfo = pkcs8Info.GetAlgorithmParameter();
			ASN1Type objType = (extraInfo == null) ? ASN1Type.NULL : extraInfo.GetObjType();
			List<int?> oidCurve = (objType == ASN1Type.NULL) ? Collections.EmptyList<int?>() : extraInfo.AsOID();
			ECCurves curve = null;
			if (GenericUtils.IsNotEmpty(oidCurve)) {
				curve = ECCurves.FromOIDValue(oidCurve);
				if (curve == null) {
					throw new NoSuchAlgorithmException("Cannot match EC curve OID=" + oidCurve);
				}
			}
			using (DERParser parser = privateKeyBytes.CreateParser())
			{
				kp = ECDSAPEMResourceKeyPairParser.ParseECKeyPair(curve, parser);
			}
		}
		else if (SecurityUtils.IsEDDSACurveSupported() && global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport.ED25519_OID.EndsWithOrdinal(oid)) {
			ASN1Object privateKeyBytes = pkcs8Info.GetPrivateKeyBytes();
			kp = global::SshdSharp.Common.Util.Security.Eddsa.Generic.EdDSASupport.DecodeEd25519KeyPair(privateKeyBytes.GetPureValueBytes());
		}
		else {
			PrivateKey prvKey = DecodePEMPrivateKeyPKCS8(oidAlgorithm, encBytes);
			PublicKey pubKey = ValidateUtils.CheckNotNull<PublicKey>(KeyUtils.RecoverPublicKey(prvKey), "Failed to recover public key of OID=%s", oidAlgorithm);
			kp = new KeyPair(pubKey, prvKey);
		}
		return Collections.SingletonList<KeyPair>(kp);
	}

	public static PrivateKey DecodePEMPrivateKeyPKCS8(List<int?> oidAlgorithm, byte[] keyBytes) {
		ValidateUtils.CheckNotNullAndNotEmpty<int?, List<int?>>(oidAlgorithm, "No PKCS8 algorithm OID");
		return DecodePEMPrivateKeyPKCS8(GenericUtils.Join<int?>(oidAlgorithm, '.'), keyBytes);
	}

	public static PrivateKey DecodePEMPrivateKeyPKCS8(string oid, byte[] keyBytes) {
		KeyPairPEMResourceParser parser = PEMResourceParserUtils.GetPEMResourceParserByOid(ValidateUtils.CheckNotNullAndNotEmpty(oid, "No PKCS8 algorithm OID"));
		if (parser == null) {
			throw new NoSuchAlgorithmException("decodePEMPrivateKeyPKCS8(" + oid + ") unknown algorithm identifier");
		}
		string algorithm = ValidateUtils.CheckNotNullAndNotEmpty(parser.GetAlgorithm(), "No parser algorithm");
		KeyFactory factory = SecurityUtils.GetKeyFactory(algorithm);
		PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(keyBytes);
		return factory.GeneratePrivate(keySpec);
	}
}
