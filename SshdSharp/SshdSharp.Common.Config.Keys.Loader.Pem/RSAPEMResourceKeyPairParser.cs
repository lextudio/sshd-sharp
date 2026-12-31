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
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/// <seealso href="https://tools.ietf.org/html/rfc3279#section-2.3.1"/>
public class RSAPEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	// Not exactly according to standard but good enough
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN RSA PRIVATE KEY";

	public static readonly List<string> BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BeginMarker));

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END RSA PRIVATE KEY";

	public static readonly List<string> ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(EndMarker));

	[Sharpen.JavaName("RSA_OID")] public const string RsaOid = "1.2.840.113549.1.1.1";

	[Sharpen.JavaName("INSTANCE")] public static readonly RSAPEMResourceKeyPairParser Instance = new RSAPEMResourceKeyPairParser();

	public RSAPEMResourceKeyPairParser() : base(KeyUtils.RsaAlgorithm, RsaOid, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = DecodeRSAKeyPair(SecurityUtils.GetKeyFactory(KeyUtils.RsaAlgorithm), stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	/// <summary>The ASN.1 syntax for the private key as per RFC-3447 section A.1.2:</summary>
	/// <param name="kf">The <c>KeyFactory</c> To use to generate the keys</param>
	/// <param name="s">The <c>InputStream</c> containing the encoded bytes</param>
	/// <param name="okToClose">
	/// <c>true</c> if the method may close the input stream regardless of success
	///                                  or failure
	/// </param>
	/// <returns>The recovered <c>KeyPair</c></returns>
	/// <exception cref="System.IO.IOException">If failed to read or decode the bytes</exception>
	/// <remarks>
	/// <code>
	/// RSAPrivateKey ::= SEQUENCE {
	///   version           Version,
	///   modulus           INTEGER,  -- n
	///   publicExponent    INTEGER,  -- e
	///   privateExponent   INTEGER,  -- d
	///   prime1            INTEGER,  -- p
	///   prime2            INTEGER,  -- q
	///   exponent1         INTEGER,  -- d mod (p-1)
	///   exponent2         INTEGER,  -- d mod (q-1)
	///   coefficient       INTEGER,  -- (inverse of q) mod p
	///   otherPrimeInfos   OtherPrimeInfos OPTIONAL
	/// }
	/// </code><para>Throws <c>GeneralSecurityException</c> If failed to generate the keys</para>
	/// </remarks>
	public static KeyPair DecodeRSAKeyPair(KeyFactory kf, InputStream s, bool okToClose) {
		ASN1Object sequence;
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(s, okToClose)))
		{
			sequence = parser.ReadObject();
		}
		if (!ASN1Type.Sequence.Equals(sequence.ObjType)) {
			throw new System.IO.IOException("Invalid DER: not a sequence: " + sequence.ObjType);
		}
		using (DERParser parser = sequence.CreateParser())
		{
			// Skip version
			ASN1Object versionObject = parser.ReadObject();
			if (versionObject == null) {
				throw new StreamCorruptedException("No version");
			}
			// as per RFC-3447 section A.1.2
			BigInteger version = versionObject.AsInteger();
			if (!BigInteger.ZERO.Equals(version)) {
				throw new StreamCorruptedException("Multi-primes N/A");
			}
			BigInteger modulus = parser.ReadObject().AsInteger();
			BigInteger publicExp = parser.ReadObject().AsInteger();
			PublicKey pubKey = kf.GeneratePublic(new RSAPublicKeySpec(modulus, publicExp));
			BigInteger privateExp = parser.ReadObject().AsInteger();
			BigInteger primeP = parser.ReadObject().AsInteger();
			BigInteger primeQ = parser.ReadObject().AsInteger();
			BigInteger primeExponentP = parser.ReadObject().AsInteger();
			BigInteger primeExponentQ = parser.ReadObject().AsInteger();
			BigInteger crtCoef = parser.ReadObject().AsInteger();
			RSAPrivateKeySpec prvSpec = new RSAPrivateCrtKeySpec(modulus, publicExp, privateExp, primeP, primeQ, primeExponentP, primeExponentQ, crtCoef);
			PrivateKey prvKey = kf.GeneratePrivate(prvSpec);
			return new KeyPair(pubKey, prvKey);
		}
	}
}
