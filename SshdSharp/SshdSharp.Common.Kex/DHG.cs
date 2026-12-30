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
using Digest = SshdSharp.Common.Digest.Digest;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * Diffie-Hellman key generator.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DHG : AbstractDH {
	public const string KEX_TYPE = "DH";

	private BigInteger p;

	private BigInteger g;

	private BigInteger f;

	// your public key
	private global::SshdSharp.Common.Factory<Digest> factory;

	public DHG(global::SshdSharp.Common.Factory<Digest> digestFactory) : this(digestFactory, null, null) {
	}

	public DHG(global::SshdSharp.Common.Factory<Digest> digestFactory, BigInteger pValue, BigInteger gValue) {
		myKeyAgree = SecurityUtils.GetKeyAgreement(KEX_TYPE);
		factory = digestFactory;
		p = pValue;
		// do not check for null-ity since in some cases it can be
		g = gValue;
		// do not check for null-ity since in some cases it can be
	}

	protected internal override byte[] CalculateE() {
		DHParameterSpec dhSkipParamSpec = new DHParameterSpec(p, g);
		KeyPairGenerator myKpairGen = SecurityUtils.GetKeyPairGenerator("DH");
		myKpairGen.Initialize(dhSkipParamSpec);
		KeyPair myKpair = myKpairGen.GenerateKeyPair();
		myKeyAgree.Init(myKpair.GetPrivate());
		DHPublicKey pubKey = (DHPublicKey)myKpair.GetPublic();
		BigInteger e = pubKey.GetY();
		return e.ToByteArray();
	}

	protected internal override byte[] CalculateK() {
		Objects.RequireNonNull<BigInteger>(f, "Missing 'f' value");
		DHPublicKeySpec keySpec = new DHPublicKeySpec(f, p, g);
		KeyFactory myKeyFac = SecurityUtils.GetKeyFactory("DH");
		PublicKey yourPubKey = myKeyFac.GeneratePublic(keySpec);
		myKeyAgree.DoPhase(yourPubKey, true);
		return AbstractDH.StripLeadingZeroes(myKeyAgree.GenerateSecret());
	}

	public virtual void SetP(byte[] p) {
		SetP(new BigInteger(p));
	}

	public virtual void SetG(byte[] g) {
		SetG(new BigInteger(g));
	}

	public override void SetF(byte[] f) {
		SetF(new BigInteger(f));
	}

	public virtual BigInteger GetP() {
		return p;
	}

	public virtual void SetP(BigInteger p) {
		this.p = p;
	}

	public virtual BigInteger GetG() {
		return g;
	}

	public virtual void SetG(BigInteger g) {
		this.g = g;
	}

	public virtual void SetF(BigInteger f) {
		this.f = Objects.RequireNonNull<BigInteger>(f, "No 'f' value specified");
	}

	public override Digest GetHash() {
		return factory.Create();
	}

	public override string ToString() {
		return base.ToString() + "[p=" + p + ", g=" + g + ", f=" + f + ", digest=" + factory + "]";
	}
}
