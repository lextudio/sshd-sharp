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
 * @see    <a href="https://tools.ietf.org/html/rfc3279#section-2.3.2">RFC-3279 section 2.3.2</a>
 */
public class DSSPEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	// Not exactly according to standard but good enough
	public const string BEGIN_MARKER = "BEGIN DSA PRIVATE KEY";

	public static readonly List<string> BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BEGIN_MARKER));

	public const string END_MARKER = "END DSA PRIVATE KEY";

	public static readonly List<string> ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(END_MARKER));

	public const string DSS_OID = "1.2.840.10040.4.1";

	public static readonly DSSPEMResourceKeyPairParser INSTANCE = new DSSPEMResourceKeyPairParser();

	public DSSPEMResourceKeyPairParser() : base(KeyUtils.DSS_ALGORITHM, DSS_OID, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(SessionContext session, NamedResource resourceKey, string beginMarker, string endMarker, FilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = DecodeDSSKeyPair(SecurityUtils.GetKeyFactory(KeyUtils.DSS_ALGORITHM), stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	/*
	 * <p>
	 * The ASN.1 syntax for the private key:
	 * </P>
	 *
	 * <pre>
	 * <code>
	 * DSAPrivateKey ::= SEQUENCE {
	 *      version Version,
	 *      p       INTEGER,
	 *      q       INTEGER,
	 *      g       INTEGER,
	 *      y       INTEGER,
	 *      x       INTEGER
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
	public static KeyPair DecodeDSSKeyPair(KeyFactory kf, InputStream s, bool okToClose) {
		ASN1Object sequence;
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(s, okToClose)))
		{
			sequence = parser.ReadObject();
		}
		if (!ASN1Type.SEQUENCE.Equals(sequence.GetObjType())) {
			throw new System.IO.IOException("Invalid DER: not a sequence: " + sequence.GetObjType());
		}
		// Parse inside the sequence
		using (DERParser parser = sequence.CreateParser())
		{
			// Skip version
			ASN1Object version = parser.ReadObject();
			if (version == null) {
				throw new StreamCorruptedException("No version");
			}
			BigInteger p = parser.ReadObject().AsInteger();
			BigInteger q = parser.ReadObject().AsInteger();
			BigInteger g = parser.ReadObject().AsInteger();
			BigInteger y = parser.ReadObject().AsInteger();
			BigInteger x = parser.ReadObject().AsInteger();
			PublicKey pubKey = kf.GeneratePublic(new DSAPublicKeySpec(y, p, q, g));
			PrivateKey prvKey = kf.GeneratePrivate(new DSAPrivateKeySpec(x, p, q, g));
			return new KeyPair(pubKey, prvKey);
		}
	}
}
