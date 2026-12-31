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
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <seealso href="https://tools.ietf.org/html/rfc5915"/>
public class ECDSAPEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN EC PRIVATE KEY";

	public static readonly List<string> BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BeginMarker));

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END EC PRIVATE KEY";

	public static readonly List<string> ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(EndMarker));

	[Sharpen.JavaName("ECDSA_OID")] public const string EcdsaOid = "1.2.840.10045.2.1";

	[Sharpen.JavaName("INSTANCE")] public static readonly ECDSAPEMResourceKeyPairParser Instance = new ECDSAPEMResourceKeyPairParser();

	public ECDSAPEMResourceKeyPairParser() : base(KeyUtils.EcAlgorithm, EcdsaOid, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = ParseECKeyPair(stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	public static KeyPair ParseECKeyPair(InputStream inputStream, bool okToClose) {
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(inputStream, okToClose)))
		{
			return ParseECKeyPair(null, parser);
		}
	}

	/// <param name="curve">
	/// The <see cref="ECCurves">curve</see> represented by this data (in case it was optional and
	///                                  somehow known externally) if <c>null</c> then it is assumed to be part of the
	///                                  parsed data. then it is assumed to be part of the data.
	/// </param>
	/// <param name="parser">The <see cref="DERParser"/> for the data</param>
	/// <returns>The parsed <c>KeyPair</c></returns>
	/// <exception cref="System.IO.IOException">If failed to parse the data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	public static KeyPair ParseECKeyPair(ECCurves curve, DERParser parser) {
		ASN1Object sequence = parser.ReadObject();
		Map.Entry<ECPublicKeySpec, ECPrivateKeySpec> spec = DecodeECPrivateKeySpec(curve, sequence);
		if (!SecurityUtils.IsECCSupported()) {
			throw new NoSuchProviderException("ECC not supported");
		}
		KeyFactory kf = SecurityUtils.GetKeyFactory(KeyUtils.EcAlgorithm);
		ECPublicKey pubKey = (ECPublicKey)kf.GeneratePublic(spec.GetKey());
		ECPrivateKey prvKey = (ECPrivateKey)kf.GeneratePrivate(spec.GetValue());
		return new KeyPair(pubKey, prvKey);
	}

	/// <summary>ASN.1 syntax according to RFC 5915 is:</summary>
	/// <param name="curve">
	/// The <see cref="ECCurves">curve</see> represented by this data (in case it was optional and somehow
	///                     known externally) if <c>null</c> then it is assumed to be part of the parsed data.
	/// </param>
	/// <param name="sequence">The <see cref="ASN1Object"/> sequence containing the DER encoded data</param>
	/// <returns>
	/// The decoded <c>SimpleImmutableEntry</c> of <c>ECPublicKeySpec</c> and
	///                     <c>ECPrivateKeySpec</c>
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to to decode the DER stream</exception>
	/// <remarks>
	/// <code>
	/// ECPrivateKey ::= SEQUENCE {
	///      version        INTEGER { ecPrivkeyVer1(1) } (ecPrivkeyVer1),
	///      privateKey     OCTET STRING,
	///      parameters [0] ECParameters {{ NamedCurve }} OPTIONAL,
	///      publicKey  [1] BIT STRING OPTIONAL
	/// }
	/// </code>
	/// <para>
	/// ECParameters syntax according to RFC5480:
	/// </para>
	///
	/// <code>
	/// ECParameters ::= CHOICE {
	///      namedCurve         OBJECT IDENTIFIER
	///      -- implicitCurve   NULL
	///      -- specifiedCurve  SpecifiedECDomain
	/// }
	/// </code>
	/// </remarks>
	public static Map.Entry<ECPublicKeySpec, ECPrivateKeySpec> DecodeECPrivateKeySpec(ECCurves curve, ASN1Object sequence) {
		ASN1Type objType = (sequence == null) ? null : sequence.ObjType;
		if (!ASN1Type.Sequence.Equals(objType)) {
			throw new System.IO.IOException("Invalid DER: not a sequence: " + objType);
		}
		using (DERParser parser = sequence.CreateParser())
		{
			Map.Entry<ECPrivateKeySpec, ASN1Object> result = DecodeECPrivateKeySpec(curve, parser);
			ECPrivateKeySpec prvSpec = result.GetKey();
			ASN1Object publicData = result.GetValue();
			ECPoint w = (publicData == null) ? DecodeECPublicKeyValue(parser) : DecodeECPointData(publicData);
			ECPublicKeySpec pubSpec = new ECPublicKeySpec(w, prvSpec.GetParams());
			return new AbstractMap.SimpleImmutableEntry<ECPublicKeySpec, ECPrivateKeySpec>(pubSpec, prvSpec);
		}
	}

	/*
	 * According to https://tools.ietf.org/html/rfc5915 - section 3
	 *
	 * ECPrivateKey ::= SEQUENCE {
	 *      version INTEGER { ecPrivkeyVer1(1) } (ecPrivkeyVer1),
	 *      privateKey OCTET STRING,
	 *      parameters [0] ECParameters {{ NamedCurve }} OPTIONAL,
	 *      publicKey [1] BIT STRING OPTIONAL
	 * }
	 */
	public static Map.Entry<ECPrivateKeySpec, ASN1Object> DecodeECPrivateKeySpec(ECCurves curve, DERParser parser) {
		// see openssl asn1parse -inform PEM -in ...file... -dump
		ASN1Object versionObject = parser.ReadObject();
		if (versionObject == null) {
			throw new StreamCorruptedException("No version");
		}
		/*
		 * According to https://tools.ietf.org/html/rfc5915 - section 3
		 *
		 * For this version of the document, it SHALL be set to ecPrivkeyVer1,
		 * which is of type INTEGER and whose value is one (1)
		 */
		BigInteger version = versionObject.AsInteger();
		if (!BigInteger.ONE.Equals(version)) {
			throw new StreamCorruptedException("Bad version value: " + version);
		}
		ASN1Object keyObject = parser.ReadObject();
		if (keyObject == null) {
			throw new StreamCorruptedException("No private key value");
		}
		ASN1Type objType = keyObject.ObjType;
		if (!ASN1Type.OctetString.Equals(objType)) {
			throw new StreamCorruptedException("Non-matching private key object type: " + objType);
		}
		/*
		 * According to https://tools.ietf.org/html/rfc5915 - section 3
		 *
		 * parameters specifies the elliptic curve domain parameters associated to the private key. The type
		 * ECParameters is discussed in [RFC5480]. As specified in [RFC5480], only the namedCurve CHOICE is permitted.
		 * namedCurve is an object identifier that fully identifies the required values for a particular set of elliptic
		 * curve domain parameters. Though the ASN.1 indicates that the parameters field is OPTIONAL, implementations
		 * that conform to this document MUST always include the parameters field.
		 */
		Map.Entry<ECCurves, ASN1Object> result = ParseCurveParameter(parser);
		ECCurves namedParam = (result == null) ? null : result.GetKey();
		if (namedParam == null) {
			if (curve == null) {
				throw new StreamCorruptedException("Cannot determine curve type");
			}
		}
		else if (curve == null) {
			curve = namedParam;
		}
		else if (namedParam != curve) {
			throw new StreamCorruptedException("Mismatched provide (" + curve + ") vs. parsed curve (" + namedParam + ")");
		}
		BigInteger s = ECCurves.OctetStringToInteger(keyObject.PureValueBytes);
		ECPrivateKeySpec keySpec = new ECPrivateKeySpec(s, curve.Parameters);
		return new AbstractMap.SimpleImmutableEntry<ECPrivateKeySpec, ASN1Object>(keySpec, (result == null) ? null : result.GetValue());
	}

	public static Map.Entry<ECCurves, ASN1Object> ParseCurveParameter(DERParser parser) {
		return ParseCurveParameter(parser.ReadObject());
	}

	public static Map.Entry<ECCurves, ASN1Object> ParseCurveParameter(ASN1Object paramsObject) {
		if (paramsObject == null) {
			return null;
		}
		ASN1Type objType = paramsObject.ObjType;
		if (objType == ASN1Type.Null) {
			return null;
		}
		List<int?> curveOID;
		using (DERParser paramsParser = paramsObject.CreateParser())
		{
			ASN1Object namedCurve = paramsParser.ReadObject();
			if (namedCurve == null) {
				throw new StreamCorruptedException("Missing named curve parameter");
			}
			/*
			 * The curve OID is OPTIONAL - if it is not there then the
			 * public key data replaces it
			 */
			objType = namedCurve.ObjType;
			if (objType == ASN1Type.BitString) {
				return new AbstractMap.SimpleImmutableEntry<ECCurves, ASN1Object>(null, namedCurve);
			}
			curveOID = namedCurve.AsOID();
		}
		ECCurves curve = ECCurves.FromOIDValue(curveOID);
		if (curve == null) {
			throw new StreamCorruptedException("Unknown curve OID: " + curveOID);
		}
		return new AbstractMap.SimpleImmutableEntry<ECCurves, ASN1Object>(curve, null);
	}

	/// <summary>ASN.1 syntax according to rfc5915 is:</summary>
	/// <param name="parser">The <see cref="DERParser"/> assumed to be positioned at the start of the data</param>
	/// <returns>The encoded <c>ECPoint</c></returns>
	/// <exception cref="System.IO.IOException">If failed to create the point</exception>
	/// <remarks>
	/// <code>
	///      publicKey  [1] BIT STRING OPTIONAL
	/// </code>
	/// </remarks>
	public static ECPoint DecodeECPublicKeyValue(DERParser parser) {
		return DecodeECPublicKeyValue(parser.ReadObject());
	}

	public static ECPoint DecodeECPublicKeyValue(ASN1Object dataObject) {
		// see openssl asn1parse -inform PEM -in ...file... -dump
		if (dataObject == null) {
			throw new StreamCorruptedException("No public key data bytes");
		}
		/*
		 * According to https://tools.ietf.org/html/rfc5915
		 *
		 * Though the ASN.1 indicates publicKey is OPTIONAL, implementations
		 * that conform to this document SHOULD always include the publicKey field
		 */
		using (DERParser dataParser = dataObject.CreateParser())
		{
			return DecodeECPointData(dataParser.ReadObject());
		}
	}

	public static ECPoint DecodeECPointData(ASN1Object pointData) {
		if (pointData == null) {
			throw new StreamCorruptedException("Missing public key data parameter");
		}
		ASN1Type objType = pointData.ObjType;
		if (!ASN1Type.BitString.Equals(objType)) {
			throw new StreamCorruptedException("Non-matching public key object type: " + objType);
		}
		// see https://tools.ietf.org/html/rfc5480#section-2.2
		byte[] octets = pointData.Value;
		return ECCurves.OctetStringToEcPoint(octets);
	}
}
