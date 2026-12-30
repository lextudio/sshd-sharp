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
namespace SshdSharp.Common.Mac;

using Sharpen;
using SecurityUtils = SshdSharp.Common.Util.Security.SecurityUtils;

/*
 * Base class for <code>Mac</code> implementations based on the JCE provider.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class BaseMac : Mac {
	private readonly string algorithm;

	private readonly int defbsize;

	private readonly int bsize;

	private readonly byte[] tmp;

	private readonly bool etmMode;

	private global::Sharpen.Mac mac;

	private string s;

	public BaseMac(string algorithm, int bsize, int defbsize, bool etmMode) {
		this.algorithm = algorithm;
		this.bsize = bsize;
		this.defbsize = defbsize;
		this.tmp = new byte[defbsize];
		this.etmMode = etmMode;
	}

	public virtual string GetAlgorithm() {
		return algorithm;
	}

	public virtual int GetBlockSize() {
		return bsize;
	}

	public virtual int GetDefaultBlockSize() {
		return defbsize;
	}

	public virtual bool IsEncryptThenMac() {
		return etmMode;
	}

	public virtual void Init(byte[] key) {
		if (key.Length > defbsize) {
			byte[] tmp = new byte[defbsize];
			JavaSystem.Arraycopy(key, 0, tmp, 0, defbsize);
			key = tmp;
		}
		SecretKeySpec skey = new SecretKeySpec(key, algorithm);
		mac = SecurityUtils.GetMac(algorithm);
		mac.Init(skey);
	}

	public virtual void UpdateUInt(long i) {
		tmp[0] = (byte)(i >>> 24);
		tmp[1] = (byte)(i >>> 16);
		tmp[2] = (byte)(i >>> 8);
		tmp[3] = (byte)i;
		Update(tmp, 0, 4);
	}

	public virtual void Update(byte[] buf, int offset, int len) {
		mac.Update(buf, offset, len);
	}

	public virtual void DoFinal(byte[] buf, int offset) {
		int blockSize = GetBlockSize();
		int defaultSize = GetDefaultBlockSize();
		if (blockSize != defaultSize) {
			mac.DoFinal(tmp, 0);
			JavaSystem.Arraycopy(tmp, 0, buf, offset, blockSize);
		}
		else {
			mac.DoFinal(buf, offset);
		}
	}

	public override string ToString() {
		lock (this) {
			if (s == null) {
				s = this.GetType().GetSimpleName() + "[" + GetAlgorithm() + "] - " + " block=" + GetBlockSize() + "/" + GetDefaultBlockSize() + " bytes" + ", encrypt-then-mac=" + Strings.Of(IsEncryptThenMac());
			}
		}
		return s;
	}
}
