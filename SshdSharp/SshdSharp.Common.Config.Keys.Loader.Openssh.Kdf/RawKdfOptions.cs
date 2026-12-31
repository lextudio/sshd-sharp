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
namespace SshdSharp.Common.Config.Keys.Loader.Openssh.Kdf;

using Sharpen;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using CipherFactory = SshdSharp.Common.Cipher.CipherFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;
using OpenSSHKdfOptions = SshdSharp.Common.Config.Keys.Loader.Openssh.OpenSSHKdfOptions;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * Generic options
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class RawKdfOptions : OpenSSHKdfOptions {
	private string name;

	private byte[] options;

	public RawKdfOptions() {
	}

	public virtual void Initialize(string name, byte[] kdfOptions) {
		SetName(name);
		Options = options;
	}

	public virtual string Name => name;

	public virtual void SetName(string name) {
		this.name = name;
	}

	public virtual byte[] Options {
		get {
			return NumberUtils.EmptyIfNull(options);
		}
		set {
			this.options = NumberUtils.EmptyIfNull(value);
		}
	}

	public virtual bool IsEncrypted => !OpenSSHKdfOptions.IS_NONE_KDF.Test(Name);

	public virtual byte[] DecodePrivateKeyBytes(SessionContext session, NamedResource resourceKey, CipherFactory cipherSpec, byte[] privateDataBytes, string password) {
		throw new NoSuchAlgorithmException("Unsupported KDF algorithm (" + Name + ")");
	}

	public override int GetHashCode() {
		return GenericUtils.HashCode(Name, Boolean.FALSE) + Arrays.HashCode(Options);
	}

	public override bool Equals(object obj) {
		if (obj == null) {
			return false;
		}
		if ((object)this == (object)obj) {
			return true;
		}
		if (this.GetType() != obj.GetType()) {
			return false;
		}
		RawKdfOptions other = (RawKdfOptions)obj;
		return (GenericUtils.SafeCompare(Name, other.Name, false) == 0) && Arrays.Equals(Options, other.Options);
	}

	public override string ToString() {
		return Name + ": options=" + BufferUtils.ToHex(':', Options);
	}
}
