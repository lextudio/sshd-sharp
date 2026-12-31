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
using IKeyPairProvider = SshdSharp.Common.Keyprovider.IKeyPairProvider;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>DSA <c>Signature</c></summary>
public class SignatureDSA : AbstractSignature {
	[Sharpen.JavaName("DEFAULT_ALGORITHM")] public const string DefaultAlgorithm = "SHA1withDSA";

	[Sharpen.JavaName("DSA_SIGNATURE_LENGTH")] public const int DsaSignatureLength = 40;

	// result must be 40 bytes, but length of r and s may not exceed 20 bytes
	[Sharpen.JavaName("MAX_SIGNATURE_VALUE_LENGTH")] public const int MaxSignatureValueLength = DsaSignatureLength / 2;

	public SignatureDSA() : this(DefaultAlgorithm) {
	}

	protected internal SignatureDSA(string algorithm) : base(algorithm, IKeyPairProvider.SshDss) {
	}

	public override byte[] Sign(ISessionContext session) {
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
			byte[] result = new byte[DsaSignatureLength];
			PutBigInteger(r, result, 0);
			PutBigInteger(s, result, MaxSignatureValueLength);
			return result;
		}
	}

	public static void PutBigInteger(BigInteger value, byte[] result, int offset) {
		byte[] data = value.ToByteArray();
		bool maxExceeded = data.Length > MaxSignatureValueLength;
		int dstOffset = maxExceeded ? 0 : (MaxSignatureValueLength - data.Length);
		JavaSystem.Arraycopy(data, maxExceeded ? 1 : 0, result, offset + dstOffset, JavaMath.Min(MaxSignatureValueLength, data.Length));
	}

	public override bool Verify(ISessionContext session, byte[] sig) {
		int sigLen = NumberUtils.Length(sig);
		byte[] data = sig;
		if (sigLen != DsaSignatureLength) {
			// probably some encoded data
			Map.Entry<string, byte[]> encoding = ExtractEncodedSignature(sig, new PredicateLambda<string>((arg0) => IKeyPairProvider.SshDss.EqualsIgnoreCase(arg0)));
			if (encoding != null) {
				string keyType = encoding.GetKey();
				ValidateUtils.CheckTrue(IKeyPairProvider.SshDss.Equals(keyType), "Mismatched key type: %s", keyType);
				data = encoding.GetValue();
				sigLen = NumberUtils.Length(data);
			}
		}
		if (sigLen != DsaSignatureLength) {
			throw new SignatureException("Bad signature length (" + sigLen + " instead of " + DsaSignatureLength + ")" + " for " + BufferUtils.ToHex(':', data));
		}
		byte[] rEncoding;
		using (DERWriter w = new DERWriter(MaxSignatureValueLength + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(data, 0, MaxSignatureValueLength);
			rEncoding = w.ToByteArray();
		}
		byte[] sEncoding;
		using (DERWriter w = new DERWriter(MaxSignatureValueLength + 4))
		{
			// in case length > 0x7F
			w.WriteBigInteger(data, MaxSignatureValueLength, MaxSignatureValueLength);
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
