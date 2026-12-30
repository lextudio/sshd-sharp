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
namespace SshdSharp.Common.Config.Keys;

using Sharpen;

/*
 * A representation of an unsupported SSH public key -- just a key type and the raw key data.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UnsupportedSshPublicKey : SshPublicKey {
	private readonly string keyType;

	private readonly byte[] keyData;

	public UnsupportedSshPublicKey(string keyType, byte[] keyData) {
		this.keyType = keyType;
		this.keyData = ((byte[])keyData.Clone());
	}

	public virtual string GetAlgorithm() {
		// Won't match any JCE algorithm.
		return GetKeyType();
	}

	public virtual string GetFormat() {
		// We cannot produce an encoding for an unsupported key.
		return null;
	}

	public virtual byte[] GetEncoded() {
		// We cannot produce an encoding for an unsupported key.
		return null;
	}

	public virtual string GetKeyType() {
		return keyType;
	}

	/*
	 * Retrieves the raw key bytes (serialized form).
	 *
	 * @return the key bytes
	 */
	public virtual byte[] GetKeyData() {
		return ((byte[])keyData.Clone());
	}

	public override int GetHashCode() {
		return Arrays.HashCode(keyData) * 31 + Objects.Hash(keyType);
	}

	public override bool Equals(object obj) {
		if ((object)this == (object)obj) {
			return true;
		}
		if (!(obj is UnsupportedSshPublicKey)) {
			return false;
		}
		UnsupportedSshPublicKey other = (UnsupportedSshPublicKey)obj;
		return Arrays.Equals(keyData, other.keyData) && Objects.Equals(keyType, other.keyType);
	}
}
