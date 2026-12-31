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

/// <seealso href="https://tools.ietf.org/html/rfc3279#section-2.3.2"/>
public class DSSPEMResourceKeyPairParser : AbstractPEMResourceKeyPairParser {
	// Not exactly according to standard but good enough
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN DSA PRIVATE KEY";

	public static readonly List<string> BEGINNERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(BeginMarker));

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END DSA PRIVATE KEY";

	public static readonly List<string> ENDERS = Collections.UnmodifiableList<string>(Collections.SingletonList<string>(EndMarker));

	[Sharpen.JavaName("DSS_OID")] public const string DssOid = "1.2.840.10040.4.1";

	[Sharpen.JavaName("INSTANCE")] public static readonly DSSPEMResourceKeyPairParser Instance = new DSSPEMResourceKeyPairParser();

	public DSSPEMResourceKeyPairParser() : base(KeyUtils.DssAlgorithm, DssOid, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = DecodeDSSKeyPair(SecurityUtils.GetKeyFactory(KeyUtils.DssAlgorithm), stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	/// <summary>The ASN.1 syntax for the private key:</summary>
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
	/// DSAPrivateKey ::= SEQUENCE {
	///      version Version,
	///      p       INTEGER,
	///      q       INTEGER,
	///      g       INTEGER,
	///      y       INTEGER,
	///      x       INTEGER
	/// }
	/// </code><para>Throws <c>GeneralSecurityException</c> If failed to generate the keys</para>
	/// </remarks>
	public static KeyPair DecodeDSSKeyPair(KeyFactory kf, InputStream s, bool okToClose) {
		ASN1Object sequence;
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(s, okToClose)))
		{
			sequence = parser.ReadObject();
		}
		if (!ASN1Type.Sequence.Equals(sequence.ObjType)) {
			throw new System.IO.IOException("Invalid DER: not a sequence: " + sequence.ObjType);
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
