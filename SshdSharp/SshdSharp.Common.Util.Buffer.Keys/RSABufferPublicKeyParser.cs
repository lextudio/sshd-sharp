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
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using KeyUtils = SshdSharp.Common.Config.Keys.KeyUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class RSABufferPublicKeyParser : AbstractBufferPublicKeyParser<RSAPublicKey> {
	public static readonly RSABufferPublicKeyParser INSTANCE = new RSABufferPublicKeyParser();

	public RSABufferPublicKeyParser() : base(typeof(RSAPublicKey), KeyPairProvider.SSH_RSA) {
	}

	public override RSAPublicKey GetRawPublicKey(string keyType, Buffer buffer) {
		ValidateUtils.CheckTrue(IsKeyTypeSupported(keyType), "Unsupported key type: %s", keyType);
		BigInteger e = buffer.GetMPInt();
		BigInteger n = buffer.GetMPInt();
		return GeneratePublicKey<RSAPublicKeySpec>(KeyUtils.RSA_ALGORITHM, new RSAPublicKeySpec(n, e));
	}
}
