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
namespace SshdSharp.Common.Util.Security.Eddsa.Generic;

using Sharpen;
using AbstractSignature = SshdSharp.Common.Signature.AbstractSignature;
using KeyPairProvider = SshdSharp.Common.Keyprovider.KeyPairProvider;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class GenericSignatureEd25519 : AbstractSignature {
	public GenericSignatureEd25519(string algorithm) : base(algorithm, KeyPairProvider.SSH_ED25519) {
	}

	public override bool Verify(SessionContext session, byte[] sig) {
		byte[] data = sig;
		Map.Entry<string, byte[]> encoding = ExtractEncodedSignature(data, new PredicateLambda<string>((arg0) => KeyPairProvider.SSH_ED25519.EqualsIgnoreCase(arg0)));
		if (encoding != null) {
			string keyType = encoding.GetKey();
			ValidateUtils.CheckTrue(KeyPairProvider.SSH_ED25519.Equals(keyType), "Mismatched key type: %s", keyType);
			data = encoding.GetValue();
		}
		return DoVerify(data);
	}
}
