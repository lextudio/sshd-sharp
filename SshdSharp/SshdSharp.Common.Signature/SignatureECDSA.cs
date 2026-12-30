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
namespace SshdSharp.Common.Signature;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;
using DERWriter = SshdSharp.Common.Util.Io.Der.DERWriter;
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Signature algorithm for EC keys using ECDSA.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="http://tools.ietf.org/html/rfc3278#section-8.2">RFC3278 section 8.2</A>
 */
public class SignatureECDSA : AbstractSignature {
	public class SignatureECDSA256 : SignatureECDSA {
		public const string DEFAULT_ALGORITHM = "SHA256withECDSA";

		public SignatureECDSA256() : base(DEFAULT_ALGORITHM, ECCurves.nistp256.GetKeyType()) {
		}
	}

	public class SignatureECDSA384 : SignatureECDSA {
		public const string DEFAULT_ALGORITHM = "SHA384withECDSA";

		public SignatureECDSA384() : base(DEFAULT_ALGORITHM, ECCurves.nistp384.GetKeyType()) {
		}
	}

	public class SignatureECDSA521 : SignatureECDSA {
		public const string DEFAULT_ALGORITHM = "SHA512withECDSA";

		public SignatureECDSA521() : base(DEFAULT_ALGORITHM, ECCurves.nistp521.GetKeyType()) {
		}
	}

	protected internal SignatureECDSA(string algo, string sshAlgorithmName) : base(algo, sshAlgorithmName) {
	}

	public override byte[] Sign(SessionContext session) {
		byte[] sig = base.Sign(session);
		using (DERParser parser = new DERParser(sig))
		{
			int type = parser.Read();
			if (type != 0x30) {
				throw new StreamCorruptedException("Invalid signature format - not a DER SEQUENCE: 0x" + Integer.ToHexString(type));
			}
			// length of remaining encoding of the 2 integers
			int remainLen = parser.ReadLength();
			/*
			 * There are supposed to be 2 INTEGERs, each encoded with:
			 *
			 * - one byte representing the fact that it is an INTEGER - one byte of the integer encoding length - at
			 * least one byte of integer data (zero length is not an option)
			 */
			if (remainLen < (2 * 3)) {
				throw new StreamCorruptedException("Invalid signature format - not enough encoded data length: " + remainLen);
			}
			BigInteger r = parser.ReadBigInteger();
			BigInteger s = parser.ReadBigInteger();
			// Write the <r,s> to its own types writer.
			Buffer rsBuf = new ByteArrayBuffer();
			rsBuf.PutMPInt(r);
			rsBuf.PutMPInt(s);
			return rsBuf.GetCompactData();
		}
	}

	public override bool Verify(SessionContext session, byte[] sig) {
		byte[] data = sig;
		Map.Entry<string, byte[]> encoding = ExtractEncodedSignature(data, ECCurves.KEY_TYPES);
		if (encoding != null) {
			string keyType = encoding.GetKey();
			ECCurves curve = ECCurves.FromKeyType(keyType);
			ValidateUtils.CheckNotNull<ECCurves>(curve, "Unknown curve type: %s", keyType);
			data = encoding.GetValue();
		}
		Buffer rsBuf = new ByteArrayBuffer(data);
		byte[] rArray = rsBuf.GetMPIntAsBytes();
		byte[] rEncoding;
		using (DERWriter w = new DERWriter(rArray.Length + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(rArray);
			rEncoding = w.ToByteArray();
		}
		byte[] sArray = rsBuf.GetMPIntAsBytes();
		byte[] sEncoding;
		using (DERWriter w = new DERWriter(sArray.Length + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(sArray);
			sEncoding = w.ToByteArray();
		}
		int remaining = rsBuf.Available();
		if (remaining != 0) {
			throw new StreamCorruptedException("Signature had padding - remaining=" + remaining);
		}
		int length = rEncoding.Length + sEncoding.Length;
		byte[] encoded;
		using (DERWriter w = new DERWriter(1 + length + 4))
		{
			// in case length > 0x7F
			w.Write(0x30);
			// SEQUENCE
			w.WriteLength(length);
			w.Write(rEncoding);
			w.Write(sEncoding);
			encoded = w.ToByteArray();
		}
		return DoVerify(encoded);
	}
}
