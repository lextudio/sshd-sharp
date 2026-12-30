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
using FilePasswordProvider = SshdSharp.Common.Config.Keys.FilePasswordProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://tools.ietf.org/html/rfc3279#section-2.3.1">RFC-3279 section 2.3.1</a>
 */
public class RSAPEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	// Not exactly according to standard but good enough
	public const string BEGIN_MARKER = "BEGIN RSA PRIVATE KEY";

	public static readonly List<string> BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BEGIN_MARKER));

	public const string END_MARKER = "END RSA PRIVATE KEY";

	public static readonly List<string> ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(END_MARKER));

	public const string RSA_OID = "1.2.840.113549.1.1.1";

	public static readonly RSAPEMResourceKeyPairParser INSTANCE = new RSAPEMResourceKeyPairParser();

	public RSAPEMResourceKeyPairParser() : base(KeyUtils.RSA_ALGORITHM, RSA_OID, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = DecodeRSAKeyPair(SecurityUtils.GetKeyFactory(KeyUtils.RSA_ALGORITHM), stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	/*
	 * <p>
	 * The ASN.1 syntax for the private key as per RFC-3447 section A.1.2:
	 * </P>
	 *
	 * <pre>
	 * <code>
	 * RSAPrivateKey ::= SEQUENCE {
	 *   version           Version,
	 *   modulus           INTEGER,  -- n
	 *   publicExponent    INTEGER,  -- e
	 *   privateExponent   INTEGER,  -- d
	 *   prime1            INTEGER,  -- p
	 *   prime2            INTEGER,  -- q
	 *   exponent1         INTEGER,  -- d mod (p-1)
	 *   exponent2         INTEGER,  -- d mod (q-1)
	 *   coefficient       INTEGER,  -- (inverse of q) mod p
	 *   otherPrimeInfos   OtherPrimeInfos OPTIONAL
	 * }
	 * </code>
	 * </pre>
	 *
	 * @param  kf                       The {@link KeyFactory} To use to generate the keys
	 * @param  s                        The {@link InputStream} containing the encoded bytes
	 * @param  okToClose                <code>true</code> if the method may close the input stream regardless of success
	 *                                  or failure
	 * @return                          The recovered {@link KeyPair}
	 * @throws IOException              If failed to read or decode the bytes
	 * @throws GeneralSecurityException If failed to generate the keys
	 */
	public static KeyPair DecodeRSAKeyPair(KeyFactory kf, InputStream s, bool okToClose) {
		ASN1Object sequence;
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(s, okToClose)))
		{
			sequence = parser.ReadObject();
		}
		if (!ASN1Type.SEQUENCE.Equals(sequence.GetObjType())) {
			throw new System.IO.IOException("Invalid DER: not a sequence: " + sequence.GetObjType());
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
