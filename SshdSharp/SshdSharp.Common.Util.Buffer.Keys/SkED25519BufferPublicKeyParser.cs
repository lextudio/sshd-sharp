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
using SkED25519PublicKey = SshdSharp.Common.Config.Keys.U2f.SkED25519PublicKey;
using SkED25519PublicKeyEntryDecoder = SshdSharp.Common.Config.Keys.Impl.SkED25519PublicKeyEntryDecoder;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SkED25519BufferPublicKeyParser : AbstractBufferPublicKeyParser<SkED25519PublicKey> {
	public static readonly SkED25519BufferPublicKeyParser INSTANCE = new SkED25519BufferPublicKeyParser();

	public SkED25519BufferPublicKeyParser() : base(typeof(SkED25519PublicKey), SkED25519PublicKeyEntryDecoder.KEY_TYPE) {
	}

	public override SkED25519PublicKey GetRawPublicKey(string keyType, Buffer buffer) {
		// The "sk-ssh-ed25519@openssh.com" keytype has the same format as the "ssh-ed25519" keytype with an appname on
		// the end
		PublicKey publicKey = ED25519BufferPublicKeyParser.INSTANCE.GetRawPublicKey(KeyPairProvider.SSH_ED25519, buffer);
		string appName = buffer.GetString();
		return new SkED25519PublicKey(appName, false, false, publicKey);
	}
}
