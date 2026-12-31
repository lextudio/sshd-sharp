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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IDecryptor = SshdSharp.Common.Util.Security.IDecryptor;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <seealso href="https://tools.ietf.org/html/rfc5208"/>
public class PKCS8PEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN PRIVATE KEY";

	[Sharpen.JavaName("BEGIN_ENCRYPTED_MARKER")] public const string BeginEncryptedMarker = "BEGIN ENCRYPTED PRIVATE KEY";

	public static readonly List<string> BEGINNERS = GenericUtils.UnmodifiableList<string>(BeginMarker, BeginEncryptedMarker);

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END PRIVATE KEY";

	[Sharpen.JavaName("END_ENCRYPTED_MARKER")] public const string EndEncryptedMarker = "END ENCRYPTED PRIVATE KEY";

	public static readonly List<string> ENDERS = GenericUtils.UnmodifiableList<string>(EndMarker, EndEncryptedMarker);

	[Sharpen.JavaName("PKCS8_FORMAT")] public const string Pkcs8Format = "PKCS#8";

	[Sharpen.JavaName("INSTANCE")] public static readonly PKCS8PEMResourceKeyPairParser Instance = new PKCS8PEMResourceKeyPairParser();

	public PKCS8PEMResourceKeyPairParser() : base(Pkcs8Format, Pkcs8Format, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		byte[] privateBytes = IoUtils.ToByteArray(stream);
		if (beginMarker.Contains(BeginEncryptedMarker)) {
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

	public virtual Collection<KeyPair> DecryptKeyPairs(ISessionContext session, INamedResource resourceKey, IFilePasswordProvider passwordProvider, byte[] encrypted) {
		if (passwordProvider == null) {
			throw new CredentialException("Missing password provider for encrypted resource=" + resourceKey);
		}
		// This requires Bouncy Castle due to various bugs regarding PBES2 in various Java versions.
		//
		// See https://stackoverflow.com/questions/66286457/load-an-encrypted-pcks8-pem-private-key-in-java
		IDecryptor decryptor = SecurityUtils.GetBouncycastleEncryptedPrivateKeyInfoDecryptor();
		Collection<KeyPair> keyPairs = passwordProvider.Decode<Collection<KeyPair>>(session, resourceKey, new IFilePasswordProvider.DecoderLambda<Collection<KeyPair>>((password) => {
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
		List<int?> oidAlgorithm = pkcs8Info.AlgorithmIdentifier;
		string oid = GenericUtils.Join<int?>(oidAlgorithm, '.');
		KeyPair kp;
		if (SecurityUtils.IsECCSupported() && ECDSAPEMResourceKeyPairParser.EcdsaOid.Equals(oid)) {
			ASN1Object privateKeyBytes = pkcs8Info.PrivateKeyBytes;
			ASN1Object extraInfo = pkcs8Info.AlgorithmParameter;
			ASN1Type objType = (extraInfo == null) ? ASN1Type.Null : extraInfo.ObjType;
			List<int?> oidCurve = (objType == ASN1Type.Null) ? Collections.EmptyList<int?>() : extraInfo.AsOID();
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
		else if (SecurityUtils.IsEDDSACurveSupported() && global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport.Ed25519Oid.EndsWithOrdinal(oid)) {
			ASN1Object privateKeyBytes = pkcs8Info.PrivateKeyBytes;
			kp = global::SshdSharp.Common.Util.Security.Eddsa.Generic.IEdDSASupport.DecodeEd25519KeyPair(privateKeyBytes.PureValueBytes);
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
		IKeyPairPEMResourceParser parser = PEMResourceParserUtils.GetPEMResourceParserByOid(ValidateUtils.CheckNotNullAndNotEmpty(oid, "No PKCS8 algorithm OID"));
		if (parser == null) {
			throw new NoSuchAlgorithmException("decodePEMPrivateKeyPKCS8(" + oid + ") unknown algorithm identifier");
		}
		string algorithm = ValidateUtils.CheckNotNullAndNotEmpty(parser.Algorithm, "No parser algorithm");
		KeyFactory factory = SecurityUtils.GetKeyFactory(algorithm);
		PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(keyBytes);
		return factory.GeneratePrivate(keySpec);
	}
}
