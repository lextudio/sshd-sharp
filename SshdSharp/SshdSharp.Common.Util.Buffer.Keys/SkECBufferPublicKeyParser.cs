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
using ECCurves = SshdSharp.Common.Cipher.ECCurves;
using SkECDSAPublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkECDSAPublicKeyEntryDecoder;
using SkEcdsaPublicKey = SshdSharp.Common.Config.Keys.U2f.SkEcdsaPublicKey;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SkECBufferPublicKeyParser : AbstractBufferPublicKeyParser<SkEcdsaPublicKey> {
	public static readonly SkECBufferPublicKeyParser INSTANCE = new SkECBufferPublicKeyParser();

	public SkECBufferPublicKeyParser() : base(typeof(SkEcdsaPublicKey), SkECDSAPublicKeyEntryDecoder.KEY_TYPE) {
	}

	public override SkEcdsaPublicKey GetRawPublicKey(string keyType, Buffer buffer) {
		// The "sk-ecdsa-sha2-nistp256@openssh.com" keytype has the same format as the "ecdsa-sha2-nistp256" keytype
		// with an appname on the end
		ECPublicKey ecPublicKey = ECBufferPublicKeyParser.INSTANCE.GetRawPublicKey(ECCurves.nistp256.GetKeyType(), buffer);
		string appName = buffer.GetString();
		return new SkEcdsaPublicKey(appName, false, false, ecPublicKey);
	}
}
