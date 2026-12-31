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
namespace SshdSharp.Common.Digest;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Base class for Digest algorithms based on the JCE provider.</summary>
public class BaseDigest : IDigest {
	private readonly string algorithm;

	private readonly int bsize;

	private int h;

	private string s;

	private global::Sharpen.MessageDigest md;

	/// <summary>
	/// Create a new digest using the given algorithm and block size. The initialization and creation of the underlying
	/// <c>MessageDigest</c> object will be done in the <see cref="BaseDigest.Init"/> method.
	/// </summary>
	/// <param name="algorithm">the JCE algorithm to use for this digest</param>
	/// <param name="bsize">the block size of this digest</param>
	public BaseDigest(string algorithm, int bsize) {
		this.algorithm = ValidateUtils.CheckNotNullAndNotEmpty(algorithm, "No algorithm");
		ValidateUtils.CheckTrue(bsize > 0, "Invalid block size: %d", bsize);
		this.bsize = bsize;
	}

	public string Algorithm => algorithm;

	public virtual int BlockSize => bsize;

	public virtual void Init() {
		this.md = SecurityUtils.GetMessageDigest(Algorithm);
	}

	public virtual void Update(byte[] data) {
		Update(data, 0, NumberUtils.Length(data));
	}

	public virtual void Update(byte[] data, int start, int len) {
		Objects.RequireNonNull<global::Sharpen.MessageDigest>(md, "Digest not initialized").Update(data, start, len);
	}

	/// <summary>
	/// The current <c>MessageDigest</c> - may be <c>null</c> if <see cref="BaseDigest.Init"/> not called
	/// </summary>
	/// <value>
	/// The current <c>MessageDigest</c> - may be <c>null</c> if <see cref="BaseDigest.Init"/> not called
	/// </value>
	protected internal virtual global::Sharpen.MessageDigest MessageDigest => md;

	public virtual byte[] Digest() {
		return Objects.RequireNonNull<global::Sharpen.MessageDigest>(md, "Digest not initialized").Digest();
	}

	public override int GetHashCode() {
		lock (this) {
			if (h == 0) {
				h = Objects.HashCode(Algorithm) + BlockSize;
				if (h == 0) {
					h = 1;
				}
			}
		}
		return h;
	}

	public virtual int CompareTo(IDigest that) {
		if (that == null) {
			return -1;
			// push null(s) to end
		}
		else if ((object)this == (object)that) {
			return 0;
		}
		string thisAlg = Algorithm;
		string thatAlg = that.Algorithm;
		int nRes = GenericUtils.SafeCompare(thisAlg, thatAlg, false);
		if (nRes != 0) {
			return nRes;
			// debug breakpoint
		}
		nRes = Integer.Compare(this.BlockSize, that.BlockSize);
		if (nRes != 0) {
			return nRes;
			// debug breakpoint
		}
		return 0;
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)obj == (object)this) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		int nRes = CompareTo((IDigest)obj);
		return nRes == 0;
	}

	public override string ToString() {
		lock (this) {
			if (s == null) {
				s = this.GetType().GetSimpleName() + "[" + Algorithm + ":" + BlockSize + "]";
			}
		}
		return s;
	}
}
