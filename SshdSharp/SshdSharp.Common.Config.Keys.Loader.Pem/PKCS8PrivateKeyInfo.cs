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

/// <summary>
/// <code>
/// PrivateKeyInfo ::= SEQUENCE {
///          version Version,
///          privateKeyAlgorithm PrivateKeyAlgorithmIdentifier,
///          privateKey PrivateKey,
///          attributes [0] IMPLICIT Attributes OPTIONAL
///  }
///
/// Version ::= INTEGER
/// PrivateKeyAlgorithmIdentifier ::= AlgorithmIdentifier
/// PrivateKey ::= OCTET STRING
/// Attributes ::= SET OF Attribute
/// AlgorithmIdentifier ::= SEQUENCE {
///      algorithm       OBJECT IDENTIFIER,
///      parameters      ANY DEFINED BY algorithm OPTIONAL
/// }
/// </code>
/// </summary>
/// <seealso href="https://tools.ietf.org/html/rfc5208#section-5"/>
public class PKCS8PrivateKeyInfo {
	/* TODO Cloneable */
	private BigInteger version;

	private List<int?> algorithmIdentifier;

	private ASN1Object algorithmParameter;

	private ASN1Object privateKeyBytes;

	public PKCS8PrivateKeyInfo() {
	}

	public PKCS8PrivateKeyInfo(byte[] encBytes) {
		Decode(encBytes);
	}

	public PKCS8PrivateKeyInfo(DERParser parser) : this(parser.ReadObject()) {
	}

	public PKCS8PrivateKeyInfo(ASN1Object privateKeyInfo) {
		Decode(privateKeyInfo);
	}

	public virtual BigInteger Version {
		get {
			return version;
		}
		set {
			this.version = value;
		}
	}

	public virtual List<int?> AlgorithmIdentifier {
		get {
			return algorithmIdentifier;
		}
		set {
			this.algorithmIdentifier = value;
		}
	}

	public virtual ASN1Object AlgorithmParameter {
		get {
			return algorithmParameter;
		}
		set {
			this.algorithmParameter = value;
		}
	}

	public virtual ASN1Object PrivateKeyBytes {
		get {
			return privateKeyBytes;
		}
		set {
			this.privateKeyBytes = value;
		}
	}

	public virtual void Decode(byte[] encBytes) {
		using (DERParser parser = new DERParser(encBytes))
		{
			Decode(parser);
		}
	}

	public virtual void Decode(DERParser parser) {
		Decode(parser.ReadObject());
	}

	/// <summary>
	/// Decodes the current information with the data from the provided encoding. Note: User should
	/// <see cref="PKCS8PrivateKeyInfo.Clear"/> the current information before parsing
	/// </summary>
	/// <param name="privateKeyInfo">The <see cref="ASN1Object"/> encoding</param>
	/// <exception cref="System.IO.IOException">If failed to parse the encoding</exception>
	public virtual void Decode(ASN1Object privateKeyInfo) {
		/*
		 * SEQUENCE {
		 *      INTEGER 0x00 (0 decimal)
		 *      SEQUENCE {
		 *         OBJECTIDENTIFIER encryption type
		 *         OBJECTIDENTIFIER extra info - may be NULL
		 *      }
		 *      OCTETSTRING private key
		 * }
		 */
		ASN1Type objType = privateKeyInfo.ObjType;
		if (objType != ASN1Type.SEQUENCE) {
			throw new StreamCorruptedException("Not a top level sequence: " + objType);
		}
		using (DERParser parser = privateKeyInfo.CreateParser())
		{
			ASN1Object versionObject = parser.ReadObject();
			if (versionObject == null) {
				throw new StreamCorruptedException("No version");
			}
			Version = versionObject.AsInteger();
			ASN1Object privateKeyAlgorithm = parser.ReadObject();
			if (privateKeyAlgorithm == null) {
				throw new StreamCorruptedException("No private key algorithm");
			}
			objType = privateKeyInfo.ObjType;
			if (objType != ASN1Type.SEQUENCE) {
				throw new StreamCorruptedException("Not an algorithm parameters sequence: " + objType);
			}
			using (DERParser oidParser = privateKeyAlgorithm.CreateParser())
			{
				ASN1Object oid = oidParser.ReadObject();
				AlgorithmIdentifier = oid.AsOID();
				// Extra information is OPTIONAL
				ASN1Object extraInfo = oidParser.ReadObject();
				objType = (extraInfo == null) ? ASN1Type.NULL : extraInfo.ObjType;
				if (objType != ASN1Type.NULL) {
					AlgorithmParameter = extraInfo;
				}
			}
			ASN1Object privateKeyData = parser.ReadObject();
			if (privateKeyData == null) {
				throw new StreamCorruptedException("No private key data");
			}
			objType = privateKeyData.ObjType;
			if (objType != ASN1Type.OCTET_STRING) {
				throw new StreamCorruptedException("Private key data not an " + ASN1Type.OCTET_STRING + ": " + objType);
			}
			PrivateKeyBytes = privateKeyData;
			// TODO add implicit attributes parsing
		}
	}

	public virtual void Clear() {
		Version = null;
		AlgorithmIdentifier = null;
		PrivateKeyBytes = null;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[version=" + Version + ", algorithmIdentifier=" + AlgorithmIdentifier + "]";
	}
}
