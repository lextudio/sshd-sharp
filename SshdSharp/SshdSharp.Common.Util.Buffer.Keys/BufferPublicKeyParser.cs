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
namespace SshdSharp.Common.Util.Buffer.Keys;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

/*
 * Parses a raw {@link PublicKey} from a {@link Buffer}
 *
 * @param  <PUB> Type of {@link PublicKey} being extracted
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface BufferPublicKeyParser<out PUB> where PUB : PublicKey {
	/*
	 * @param  keyType The key type - e.g., "ssh-rsa", "ssh-dss", etc
	 * @return         {@code true} if this key type is supported by the parser
	 */
	bool IsKeyTypeSupported(string keyType);

	/*
	 * @param  keyType                  The key type - e.g., "ssh-rsa", "ssh-dss", etc
	 * @param  buffer                   The {@link Buffer} containing the encoded raw public key
	 * @return                          The decoded {@link PublicKey}
	 * @throws GeneralSecurityException If failed to generate the key
	 */
	PUB GetRawPublicKey(string keyType, Buffer buffer);
}

public static class BufferPublicKeyParser {
	internal sealed class BufferPublicKeyParser_1 : BufferPublicKeyParser<PublicKey> {
		internal BufferPublicKeyParser_1() {
		}

		public bool IsKeyTypeSupported(string keyType) {
			return false;
		}

		public PublicKey GetRawPublicKey(string keyType, Buffer buffer) {
			throw new NoSuchAlgorithmException(keyType);
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	public static readonly BufferPublicKeyParser<PublicKey> EMPTY = new BufferPublicKeyParser_1();

	public static readonly BufferPublicKeyParser<PublicKey> DEFAULT = BufferPublicKeyParser.Aggregate(Arrays.AsList<BufferPublicKeyParser<PublicKey>>(RSABufferPublicKeyParser.INSTANCE, DSSBufferPublicKeyParser.INSTANCE, ECBufferPublicKeyParser.INSTANCE, SkECBufferPublicKeyParser.INSTANCE, ED25519BufferPublicKeyParser.INSTANCE, OpenSSHCertPublicKeyParser.INSTANCE, SkED25519BufferPublicKeyParser.INSTANCE));

	internal sealed class BufferPublicKeyParser_2 : BufferPublicKeyParser<PublicKey> {
		internal BufferPublicKeyParser_2(Iterable<BufferPublicKeyParser<PublicKey>> val_parsers) {
			this.val_parsers = val_parsers;
		}

		public bool IsKeyTypeSupported(string keyType) {
			foreach (BufferPublicKeyParser<PublicKey> p in val_parsers) {
				if (p.IsKeyTypeSupported(keyType)) {
					return true;
				}
			}
			return false;
		}

		public PublicKey GetRawPublicKey(string keyType, Buffer buffer) {
			foreach (BufferPublicKeyParser<PublicKey> p in val_parsers) {
				if (p.IsKeyTypeSupported(keyType)) {
					return p.GetRawPublicKey(keyType, buffer);
				}
			}
			throw new NoSuchAlgorithmException("No aggregate matcher for " + keyType);
		}

		public override string ToString() {
			return Strings.ValueOf(val_parsers);
		}

		internal readonly Iterable<BufferPublicKeyParser<PublicKey>> val_parsers;
	}

	public static BufferPublicKeyParser<PublicKey> Aggregate(Iterable<BufferPublicKeyParser<PublicKey>> parsers) {
		if (GenericUtils.IsEmpty<BufferPublicKeyParser<PublicKey>>(parsers)) {
			return BufferPublicKeyParser.EMPTY;
		}
		return new BufferPublicKeyParser_2(parsers);
	}
}
