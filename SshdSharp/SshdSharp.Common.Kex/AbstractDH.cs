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
using IDigest = SshdSharp.Common.Digest.IDigest;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <summary>Base class for the Diffie-Hellman key agreement.</summary>
public abstract class AbstractDH {
	protected internal KeyAgreement myKeyAgree;

	private byte[] k_array;

	// shared secret key
	private byte[] e_array;

	// public key used in the exchange
	protected internal AbstractDH() {
	}

	public abstract void SetF(byte[] f);

	public virtual bool IsPublicDataAvailable => e_array != null;

	/// <summary>Lazy-called by <see cref="AbstractDH.E"/> if the public key data has not been generated yet.</summary>
	/// <returns>The calculated public key data</returns>
	/// <exception cref="System.Exception">If failed to generate the relevant data</exception>
	protected internal abstract byte[] CalculateE();

	/// <summary>The local public key data</summary>
	/// <value>The local public key data</value>
	/// <exception cref="System.Exception">If failed to calculate it</exception>
	public virtual byte[] E {
		get {
			if (e_array == null) {
				e_array = CalculateE();
				CheckKeyAgreementNecessity();
			}
			return e_array;
		}
	}

	public virtual void PutE(Buffer buffer, byte[] e) {
		// RFC 4253, section 8: e and f are encoded as mpints.
		buffer.PutMPInt(e);
	}

	public virtual void PutF(Buffer buffer, byte[] f) {
		// RFC 4253, section 8: e and f are encoded as mpints.
		buffer.PutMPInt(f);
	}

	public virtual bool IsSharedSecretAvailable => k_array != null;

	/// <summary>
	/// Lazy-called by <see cref="AbstractDH.K"/> if the shared secret data has not been calculated yet
	/// </summary>
	/// <returns>The shared secret data</returns>
	/// <exception cref="System.Exception">If failed to calculate it</exception>
	protected internal abstract byte[] CalculateK();

	/// <summary>The shared secret key</summary>
	/// <value>The shared secret key</value>
	/// <exception cref="System.Exception">If failed to calculate it</exception>
	public virtual byte[] K {
		get {
			if (k_array == null) {
				k_array = CalculateK();
				CheckKeyAgreementNecessity();
			}
			return k_array;
		}
	}

	/// <summary>
	/// Called after either public or private parts have been calculated in order to check if the key-agreement mediator
	/// is still required. By default, if both public and private parts have been calculated then key-agreement mediator
	/// is null-ified to enable GC for it.
	/// </summary>
	/// <seealso cref="AbstractDH.E"/>
	/// <seealso cref="AbstractDH.K"/>
	protected internal virtual void CheckKeyAgreementNecessity() {
		if ((e_array == null) || (k_array == null)) {
			return;
		}
		if (myKeyAgree != null) {
			myKeyAgree = null;
			// allow GC for key agreement object
		}
	}

	public abstract IDigest Hash { get; }

	public virtual IKeyEncapsulationMethod KeyEncapsulation => null;

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[publicDataAvailable=" + Strings.Of(IsPublicDataAvailable) + ", sharedSecretAvailable=" + Strings.Of(IsSharedSecretAvailable) + "]";
	}

	/// <summary>
	/// The shared secret returned by <c>javax.crypto.KeyAgreement.generateSecret()</c> is a byte array, which can (by
	/// chance, roughly 1 out of 256 times) begin with zero byte (some JCE providers might strip this, though). In SSH,
	/// the shared secret is an integer, so we need to strip the leading zero(es).
	/// </summary>
	/// <param name="x">The original array</param>
	/// <returns>An (possibly) sub-array guaranteed to start with a non-zero byte</returns>
	/// <exception cref="System.ArgumentException">If all zeroes array</exception>
	public static byte[] StripLeadingZeroes(byte[] x) {
		int length = NumberUtils.Length(x);
		for (int i = 0; i < x.Length; i++) {
			if (x[i] == 0) {
				continue;
			}
			if (i == 0) {
				// 1st byte is non-zero so nothing to do
				return x;
			}
			byte[] ret = new byte[length - i];
			JavaSystem.Arraycopy(x, i, ret, 0, ret.Length);
			return ret;
		}
		// all zeroes
		throw new System.ArgumentException("No non-zero values in generated secret");
	}
}
