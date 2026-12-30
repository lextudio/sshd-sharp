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
namespace SshdSharp.Common.Kex;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/*
 * Provides Diffie-Hellman SSH key exchange algorithms for the Montgomery curves specified in RFC 8731.
 *
 * @see <a href="https://www.rfc-editor.org/info/rfc8731">RFC 8731</a>
 */
public abstract class XDH : AbstractDH, CurveSizeIndicator {
	protected internal readonly MontgomeryCurve curve;

	protected internal readonly bool raw;

	protected internal byte[] f;

	public XDH(MontgomeryCurve curve, bool raw) {
		this.curve = Objects.RequireNonNull<MontgomeryCurve>(curve, "No MontgomeryCurve provided");
		this.raw = raw;
		myKeyAgree = curve.CreateKeyAgreement();
	}

	public virtual int GetByteLength() {
		return curve.GetByteLength();
	}

	protected internal override byte[] CalculateE() {
		KeyPair keyPair = curve.GenerateKeyPair();
		myKeyAgree.Init(keyPair.GetPrivate());
		return curve.Encode(keyPair.GetPublic());
	}

	public override void SetF(byte[] f) {
		this.f = Objects.RequireNonNull<byte[]>(f, "No 'f' value provided");
	}

	public override void PutE(Buffer buffer, byte[] e) {
		// RFC 5656, section 4: Q_C and Q_S, which take the place of e and f, are written as "strings", i.e., byte
		// arrays.
		// RFC 8731, section 3: Public ephemeral keys are encoded for transmission as standard SSH strings. (Q_C and Q_S
		// are the client's and server's ephemeral public keys.)
		buffer.PutBytes(e);
	}

	public override void PutF(Buffer buffer, byte[] f) {
		// RFC 5656, section 4: Q_C and Q_S, which take the place of e and f, are written as "strings", i.e., byte
		// arrays.
		// RFC 8731, section 3: Public ephemeral keys are encoded for transmission as standard SSH strings. (Q_C and Q_S
		// are the client's and server's ephemeral public keys.)
		buffer.PutBytes(f);
	}

	protected internal override byte[] CalculateK() {
		Objects.RequireNonNull<byte[]>(f, "Missing 'f' value");
		myKeyAgree.DoPhase(curve.Decode(f), true);
		byte[] secret = myKeyAgree.GenerateSecret();
		return raw ? secret : AbstractDH.StripLeadingZeroes(secret);
	}
}
