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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using NumberUtils = SshdSharp.Common.Util.NumberUtils;

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("PublicKeyEntryDataResolver")]
public interface IPublicKeyEntryDataResolver {
	internal sealed class PublicKeyEntryDataResolver_1 : IPublicKeyEntryDataResolver {
		internal PublicKeyEntryDataResolver_1() {
		}

		public override string ToString() {
			return "DEFAULT";
		}
	}

	[Sharpen.JavaName("DEFAULT")] public static readonly IPublicKeyEntryDataResolver Default = new PublicKeyEntryDataResolver_1();

	/// <summary>
	/// Decodes the public key entry data bytes from their string representation - by default it assume <c>Base64</c>
	/// encoding.
	/// </summary>
	/// <param name="encData">The encoded data - ignored if <c>null</c>/empty</param>
	/// <returns>The decoded data bytes</returns>
	byte[] DecodeEntryKeyData(string encData) {
		if (GenericUtils.IsEmpty(Strings.Chars(encData))) {
			return GenericUtils.EmptyByteArray;
		}
		Base64.Decoder decoder = Base64.GetDecoder();
		return decoder.Decode(encData);
	}

	/// <summary>
	/// Encodes the public key entry data bytes into their string representation - by default it assume <c>Base64</c>
	/// encoding.
	/// </summary>
	/// <param name="keyData">The key data bytes - ignored if <c>null</c>/empty</param>
	/// <returns>The encoded data bytes</returns>
	string EncodeEntryKeyData(byte[] keyData) {
		if (NumberUtils.IsEmpty(keyData)) {
			return "";
		}
		Base64.Encoder encoder = Base64.GetEncoder();
		return encoder.EncodeToString(keyData);
	}
}
