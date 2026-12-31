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

/// <summary>Useful base class for <see cref="Signature"/> implementation</summary>
public abstract class AbstractSignature : global::SshdSharp.Common.Signature.Signature {
	private global::Sharpen.Signature signatureInstance;

	private readonly string algorithm;

	private readonly string sshAlgorithmName;

	protected internal AbstractSignature(string algorithm, string sshAlgorithmName) {
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No signature algorithm specified");
		this.sshAlgorithmName = ValidateUtils.CheckNotNullAndNotEmpty(sshAlgorithmName, "Missing protocol name of the signature algorithm.");
	}

	public string Algorithm => algorithm;

	public virtual string GetSshAlgorithmName(string algo) {
		return sshAlgorithmName;
	}

	/// <summary>Initializes the internal signature instance</summary>
	/// <param name="session">
	/// The <see cref="SessionContext"/> for calling this method - may be <c>null</c> if not
	///                                  called within a session context
	/// </param>
	/// <param name="algo">The signature's algorithm name</param>
	/// <param name="key">
	/// the <c>Key</c> that is provided for initialization - a <c>PrivateKey</c> for
	///                                  signing and a <c>PublicKey</c> for verification
	/// </param>
	/// <param name="forSigning">
	/// If <c>true</c> then it is being initialized for signing, otherwise for
	///                                  verifying a signature
	/// </param>
	/// <returns>The <c>java.security.Signature</c> instance</returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> if failed to initialize</remarks>
	protected internal virtual global::Sharpen.Signature DoInitSignature(SessionContext session, string algo, Key key, bool forSigning) {
		return SecurityUtils.GetSignature(algo);
	}

	/// <summary>The current <c>java.security.Signature</c> instance - <c>null</c> if not initialized</summary>
	/// <value>The current <c>java.security.Signature</c> instance - <c>null</c> if not initialized</value>
	/// <seealso cref="AbstractSignature.DoInitSignature"/>
	protected internal virtual global::Sharpen.Signature Signature => signatureInstance;

	public virtual byte[] Sign(SessionContext session) {
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(Signature, "Signature not initialized");
		return signature.Sign();
	}

	public virtual void InitVerifier(SessionContext session, PublicKey key) {
		string algo = Algorithm;
		signatureInstance = Objects.RequireNonNull<global::Sharpen.Signature>(DoInitSignature(session, algo, key, false), "No signature instance create");
		signatureInstance.InitVerify(Objects.RequireNonNull<PublicKey>(key, "No public key provided"));
	}

	public virtual void InitSigner(SessionContext session, PrivateKey key) {
		string algo = Algorithm;
		signatureInstance = Objects.RequireNonNull<global::Sharpen.Signature>(DoInitSignature(session, algo, key, true), "No signature instance create");
		signatureInstance.InitSign(Objects.RequireNonNull<PrivateKey>(key, "No private key provided"));
	}

	public virtual void Update(SessionContext session, byte[] hash, int off, int len) {
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(Signature, "Signature not initialized");
		signature.Update(hash, off, len);
	}

	/// <summary>Makes an attempt to detect if the signature is encoded or pure data</summary>
	/// <param name="sig">The original signature</param>
	/// <param name="expectedTypes">The expected encoded key types</param>
	/// <returns>
	/// A <c>SimpleImmutableEntry</c> where first value is the key type and second value is the
	///                       data - <c>null</c> if not encoded
	/// </returns>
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
		global::Sharpen.Signature signature = Objects.RequireNonNull<global::Sharpen.Signature>(Signature, "Signature not initialized");
		return signature.Verify(data);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Algorithm + "]";
	}

	public abstract bool Verify(SessionContext a0, byte[] a1);
}
