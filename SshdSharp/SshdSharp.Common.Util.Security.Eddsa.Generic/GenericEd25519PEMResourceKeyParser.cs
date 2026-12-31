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
using AbstractPEMResourceKeyPairParser = SshdSharp.Common.Config.Keys.Loader.Pem.AbstractPEMResourceKeyPairParser;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IFilePasswordProvider = SshdSharp.Common.Config.Keys.IFilePasswordProvider;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NoCloseInputStream = SshdSharp.Common.Util.Io.Input.NoCloseInputStream;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

public class GenericEd25519PEMResourceKeyParser : AbstractPEMResourceKeyPairParser {
	// From an early draft of RFC 8410 (https://datatracker.ietf.org/doc/html/draft-ietf-curdle-pkix-eddsa-00).
	// The final RFC 8410 dropped the "EDDSA" and moved to PKCS#8 using just "BEGIN PRIVATE KEY".
	[Sharpen.JavaName("BEGIN_MARKER")] public const string BeginMarker = "BEGIN EDDSA PRIVATE KEY";

	// Some (older) OpenSSL versions used this if "traditional" (RFC 1421) PEM format was chosen:
	[Sharpen.JavaName("BEGIN_ED25519_MARKER")] public const string BeginEd25519Marker = "BEGIN ED25519 PRIVATE KEY";

	public static readonly List<string> BEGINNERS = GenericUtils.UnmodifiableList<string>(BeginMarker, BeginEd25519Marker);

	[Sharpen.JavaName("END_MARKER")] public const string EndMarker = "END EDDSA PRIVATE KEY";

	[Sharpen.JavaName("END_ED25519_MARKER")] public const string EndEd25519Marker = "END ED25519 PRIVATE KEY";

	public static readonly List<string> ENDERS = GenericUtils.UnmodifiableList<string>(EndMarker, EndEd25519Marker);

	[Sharpen.JavaName("ED25519_OID")] public const string Ed25519Oid = "1.3.101.112";

	[Sharpen.JavaName("INSTANCE")] public static readonly GenericEd25519PEMResourceKeyParser Instance = new GenericEd25519PEMResourceKeyParser();

	public GenericEd25519PEMResourceKeyParser() : base(SecurityUtils.Eddsa, Ed25519Oid, BEGINNERS, ENDERS) {
	}

	public override Collection<KeyPair> ExtractKeyPairs(ISessionContext session, INamedResource resourceKey, string beginMarker, string endMarker, IFilePasswordProvider passwordProvider, InputStream stream, Map<string, string> headers) {
		KeyPair kp = ParseEd25519KeyPair(stream, false);
		return Collections.SingletonList<KeyPair>(kp);
	}

	public static KeyPair ParseEd25519KeyPair(InputStream inputStream, bool okToClose) {
		using (DERParser parser = new DERParser(NoCloseInputStream.ResolveInputStream(inputStream, okToClose)))
		{
			return ParseEd25519KeyPair(parser);
		}
	}

	/*
	 * See https://tools.ietf.org/html/rfc8410#section-7
	 *
	 * SEQUENCE {
	 *      INTEGER 0x00 (0 decimal)
	 *      SEQUENCE {
	 *          OBJECTIDENTIFIER 1.3.101.112
	 *      }
	 *      OCTETSTRING keyData
	 * }
	 *
	 * NOTE: there is another variant that also has some extra parameters
	 * but it has the same "prefix" structure so we don't care
	 */
	public static KeyPair ParseEd25519KeyPair(DERParser parser) {
		ASN1Object obj = parser.ReadObject();
		if (obj == null) {
			throw new StreamCorruptedException("Missing version value");
		}
		BigInteger version = obj.AsInteger();
		if (!BigInteger.ZERO.Equals(version)) {
			throw new StreamCorruptedException("Invalid version: " + version);
		}
		obj = parser.ReadObject();
		if (obj == null) {
			throw new StreamCorruptedException("Missing OID container");
		}
		ASN1Type objType = obj.ObjType;
		if (objType != ASN1Type.Sequence) {
			throw new StreamCorruptedException("Unexpected OID object type: " + objType);
		}
		List<int?> curveOid;
		using (DERParser oidParser = obj.CreateParser())
		{
			obj = oidParser.ReadObject();
			if (obj == null) {
				throw new StreamCorruptedException("Missing OID value");
			}
			curveOid = obj.AsOID();
		}
		string oid = GenericUtils.Join<int?>(curveOid, '.');
		// TODO modify if more curves supported
		if (!Ed25519Oid.Equals(oid)) {
			throw new StreamCorruptedException("Unsupported curve OID: " + oid);
		}
		obj = parser.ReadObject();
		if (obj == null) {
			throw new StreamCorruptedException("Missing key data");
		}
		return DecodeEd25519KeyPair(obj.Value);
	}

	public static KeyPair DecodeEd25519KeyPair(byte[] keyData) {
		return IEdDSASupport.DecodeEd25519KeyPair(keyData);
	}
}
