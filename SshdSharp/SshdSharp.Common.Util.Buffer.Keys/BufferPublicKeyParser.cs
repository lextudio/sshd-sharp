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

/// <summary>Parses a raw <c>PublicKey</c> from a <see cref="Buffer"/></summary>
/// <typeparam name="PUB">Type of <c>PublicKey</c> being extracted</typeparam>
[Sharpen.JavaName("BufferPublicKeyParser")]
public interface IBufferPublicKeyParser<out PUB> where PUB : PublicKey {
	/// <param name="keyType">The key type - e.g., "ssh-rsa", "ssh-dss", etc</param>
	/// <returns><c>true</c> if this key type is supported by the parser</returns>
	bool IsKeyTypeSupported(string keyType);

	/// <param name="keyType">The key type - e.g., "ssh-rsa", "ssh-dss", etc</param>
	/// <param name="buffer">The <see cref="Buffer"/> containing the encoded raw public key</param>
	/// <returns>The decoded <c>PublicKey</c></returns>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the key</remarks>
	PUB GetRawPublicKey(string keyType, Buffer buffer);
}

public static class IBufferPublicKeyParser {
	internal sealed class BufferPublicKeyParser_1 : IBufferPublicKeyParser<PublicKey> {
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

	[Sharpen.JavaName("EMPTY")] public static readonly IBufferPublicKeyParser<PublicKey> Empty = new BufferPublicKeyParser_1();

	[Sharpen.JavaName("DEFAULT")] public static readonly IBufferPublicKeyParser<PublicKey> Default = IBufferPublicKeyParser.Aggregate(Arrays.AsList<IBufferPublicKeyParser<PublicKey>>(RSABufferPublicKeyParser.Instance, DSSBufferPublicKeyParser.Instance, ECBufferPublicKeyParser.Instance, SkECBufferPublicKeyParser.Instance, ED25519BufferPublicKeyParser.Instance, OpenSSHCertPublicKeyParser.Instance, SkED25519BufferPublicKeyParser.Instance));

	internal sealed class BufferPublicKeyParser_2 : IBufferPublicKeyParser<PublicKey> {
		internal BufferPublicKeyParser_2(Iterable<IBufferPublicKeyParser<PublicKey>> val_parsers) {
			this.val_parsers = val_parsers;
		}

		public bool IsKeyTypeSupported(string keyType) {
			foreach (var p in val_parsers) {
				if (p.IsKeyTypeSupported(keyType)) {
					return true;
				}
			}
			return false;
		}

		public PublicKey GetRawPublicKey(string keyType, Buffer buffer) {
			foreach (var p in val_parsers) {
				if (p.IsKeyTypeSupported(keyType)) {
					return p.GetRawPublicKey(keyType, buffer);
				}
			}
			throw new NoSuchAlgorithmException("No aggregate matcher for " + keyType);
		}

		public override string ToString() {
			return Strings.ValueOf(val_parsers);
		}

		internal readonly Iterable<IBufferPublicKeyParser<PublicKey>> val_parsers;
	}

	public static IBufferPublicKeyParser<PublicKey> Aggregate(Iterable<IBufferPublicKeyParser<PublicKey>> parsers) {
		if (GenericUtils.IsEmpty<IBufferPublicKeyParser<PublicKey>>(parsers)) {
			return IBufferPublicKeyParser.Empty;
		}
		return new BufferPublicKeyParser_2(parsers);
	}
}
