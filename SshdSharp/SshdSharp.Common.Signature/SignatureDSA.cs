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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using DERParser = SshdSharp.Common.Util.Io.Der.DERParser;
using DERWriter = SshdSharp.Common.Util.Io.Der.DERWriter;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * DSA <code>Signature</code>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <A HREF="https://tools.ietf.org/html/rfc4253#section-6.6">RFC4253 section 6.6</A>
 */
public class SignatureDSA : AbstractSignature {
	public const string DEFAULT_ALGORITHM = "SHA1withDSA";

	public const int DSA_SIGNATURE_LENGTH = 40;

	// result must be 40 bytes, but length of r and s may not exceed 20 bytes
	public const int MAX_SIGNATURE_VALUE_LENGTH = DSA_SIGNATURE_LENGTH / 2;

	public SignatureDSA() : this(DEFAULT_ALGORITHM) {
	}

	protected internal SignatureDSA(string algorithm) : base(algorithm, KeyPairProvider.SSH_DSS) {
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
			byte[] result = new byte[DSA_SIGNATURE_LENGTH];
			PutBigInteger(r, result, 0);
			PutBigInteger(s, result, MAX_SIGNATURE_VALUE_LENGTH);
			return result;
		}
	}

	public static void PutBigInteger(BigInteger value, byte[] result, int offset) {
		byte[] data = value.ToByteArray();
		bool maxExceeded = data.Length > MAX_SIGNATURE_VALUE_LENGTH;
		int dstOffset = maxExceeded ? 0 : (MAX_SIGNATURE_VALUE_LENGTH - data.Length);
		JavaSystem.Arraycopy(data, maxExceeded ? 1 : 0, result, offset + dstOffset, JavaMath.Min(MAX_SIGNATURE_VALUE_LENGTH, data.Length));
	}

	public override bool Verify(SessionContext session, byte[] sig) {
		int sigLen = NumberUtils.Length(sig);
		byte[] data = sig;
		if (sigLen != DSA_SIGNATURE_LENGTH) {
			// probably some encoded data
			Map.Entry<string, byte[]> encoding = ExtractEncodedSignature(sig, new PredicateLambda<string>((arg0) => KeyPairProvider.SSH_DSS.EqualsIgnoreCase(arg0)));
			if (encoding != null) {
				string keyType = encoding.GetKey();
				ValidateUtils.CheckTrue(KeyPairProvider.SSH_DSS.Equals(keyType), "Mismatched key type: %s", keyType);
				data = encoding.GetValue();
				sigLen = NumberUtils.Length(data);
			}
		}
		if (sigLen != DSA_SIGNATURE_LENGTH) {
			throw new SignatureException("Bad signature length (" + sigLen + " instead of " + DSA_SIGNATURE_LENGTH + ")" + " for " + BufferUtils.ToHex(':', data));
		}
		byte[] rEncoding;
		using (DERWriter w = new DERWriter(MAX_SIGNATURE_VALUE_LENGTH + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(data, 0, MAX_SIGNATURE_VALUE_LENGTH);
			rEncoding = w.ToByteArray();
		}
		byte[] sEncoding;
		using (DERWriter w = new DERWriter(MAX_SIGNATURE_VALUE_LENGTH + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(data, MAX_SIGNATURE_VALUE_LENGTH, MAX_SIGNATURE_VALUE_LENGTH);
			sEncoding = w.ToByteArray();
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
