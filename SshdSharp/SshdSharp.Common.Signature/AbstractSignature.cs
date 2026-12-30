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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Useful base class for {@link Signature} implementation
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSignature : Signature {
	private global::Sharpen.Signature signatureInstance;

	private readonly string algorithm;

	private readonly string sshAlgorithmName;

	protected internal AbstractSignature(string algorithm, string sshAlgorithmName) {
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No signature algorithm specified");
		this.sshAlgorithmName = ValidateUtils.CheckNotNullAndNotEmpty(sshAlgorithmName, "Missing protocol name of the signature algorithm.");
	}

	public string GetAlgorithm() {
		return algorithm;
	}

	public virtual string GetSshAlgorithmName(string algo) {
		return sshAlgorithmName;
	}

	/*
	 * Initializes the internal signature instance
	 *
	 * @param  session                  The {@link SessionContext} for calling this method - may be {@code null} if not
	 *                                  called within a session context
	 * @param  algo                     The signature's algorithm name
	 * @param  key                      the {@link Key} that is provided for initialization - a {@link PrivateKey} for
	 *                                  signing and a {@link PublicKey} for verification
	 * @param  forSigning               If {@code true} then it is being initialized for signing, otherwise for
	 *                                  verifying a signature
	 * @return                          The {@link java.security.Signature} instance
	 * @throws GeneralSecurityException if failed to initialize
	 */
	protected internal virtual global::Sharpen.Signature DoInitSignature(SessionContext session, string algo, Key key, bool forSigning) {
		return SecurityUtils.GetSignature(algo);
	}

	/*
	 * @return The current {@link java.security.Signature} instance - {@code null} if not initialized
	 * @see    #doInitSignature(SessionContext, String, Key, boolean)
	 */
	protected internal virtual global::Sharpen.Signature GetSignature() {
		return signatureInstance;
	}

	public virtual byte[] Sign(SessionContext session) {
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(GetSignature(), "Signature not initialized");
		return signature.Sign();
	}

	public virtual void InitVerifier(SessionContext session, PublicKey key) {
		string algo = GetAlgorithm();
		signatureInstance = Objects.RequireNonNull<global::Sharpen.Signature>(DoInitSignature(session, algo, key, false), "No signature instance create");
		signatureInstance.InitVerify(Objects.RequireNonNull<PublicKey>(key, "No public key provided"));
	}

	public virtual void InitSigner(SessionContext session, PrivateKey key) {
		string algo = GetAlgorithm();
		signatureInstance = Objects.RequireNonNull<global::Sharpen.Signature>(DoInitSignature(session, algo, key, true), "No signature instance create");
		signatureInstance.InitSign(Objects.RequireNonNull<PrivateKey>(key, "No private key provided"));
	}

	public virtual void Update(SessionContext session, byte[] hash, int off, int len) {
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(GetSignature(), "Signature not initialized");
		signature.Update(hash, off, len);
	}

	/*
	 * Makes an attempt to detect if the signature is encoded or pure data
	 *
	 * @param  sig           The original signature
	 * @param  expectedTypes The expected encoded key types
	 * @return               A {@link SimpleImmutableEntry} where first value is the key type and second value is the
	 *                       data - {@code null} if not encoded
	 */
	protected internal virtual Map.Entry<string, byte[]> ExtractEncodedSignature(byte[] sig, Collection<string> expectedTypes) {
		return GenericUtils.IsEmpty(expectedTypes) ? null : ExtractEncodedSignature(sig, new PredicateLambda<string>((arg0) => expectedTypes.Contains(arg0)));
	}

	protected internal virtual Map.Entry<string, byte[]> ExtractEncodedSignature(byte[] sig, Predicate<string> typeSelector) {
		int dataLen = NumberUtils.Length(sig);
		// if it is encoded then we must have at least 2 UINT32 values
		if (dataLen < (2 * Integer.BYTES)) {
			return null;
		}
		long keyTypeLen = BufferUtils.GetUInt(sig, 0, dataLen);
		// after the key type we MUST have data bytes
		if (keyTypeLen >= (dataLen - Integer.BYTES)) {
			return null;
		}
		int keyTypeStartPos = Integer.BYTES;
		int keyTypeEndPos = keyTypeStartPos + (int)keyTypeLen;
		int remainLen = dataLen - keyTypeEndPos;
		// must have UINT32 with the data bytes length
		if (remainLen < Integer.BYTES) {
			return null;
		}
		long dataBytesLen = BufferUtils.GetUInt(sig, keyTypeEndPos, remainLen);
		// make sure reported number of bytes does not exceed available
		if (dataBytesLen > (remainLen - Integer.BYTES)) {
			return null;
		}
		string keyType = Strings.New(sig, keyTypeStartPos, (int)keyTypeLen, StandardCharsets.UTF_8);
		if (!typeSelector.Test(keyType)) {
			return null;
		}
		byte[] data = new byte[(int)dataBytesLen];
		JavaSystem.Arraycopy(sig, keyTypeEndPos + Integer.BYTES, data, 0, (int)dataBytesLen);
		return new AbstractMap.SimpleImmutableEntry<string, byte[]>(keyType, data);
	}

	protected internal virtual bool DoVerify(byte[] data) {
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(GetSignature(), "Signature not initialized");
		return signature.Verify(data);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetAlgorithm() + "]";
	}

	public abstract bool Verify(SessionContext a0, byte[] a1);
}
