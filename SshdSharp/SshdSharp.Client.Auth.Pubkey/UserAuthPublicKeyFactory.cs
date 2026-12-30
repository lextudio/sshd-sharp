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
namespace SshdSharp.Client.Auth.Pubkey;

using Sharpen;
using AbstractUserAuthFactory = SshdSharp.Client.Auth.AbstractUserAuthFactory;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthPublicKeyFactory : AbstractUserAuthFactory, SignatureFactoriesManager {
	public const string NAME = "publickey";

	internal sealed class UserAuthPublicKeyFactory_1 : UserAuthPublicKeyFactory {
		internal UserAuthPublicKeyFactory_1() {
		}

		public override List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
			return null;
		}

		public override void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}
	}

	public static readonly UserAuthPublicKeyFactory INSTANCE = new UserAuthPublicKeyFactory_1();

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	public UserAuthPublicKeyFactory() : this(null) {
	}

	public UserAuthPublicKeyFactory(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) : base(NAME) {
		this.factories = factories;
		// OK if null/empty
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		return factories;
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public override UserAuthPublicKey CreateUserAuth(ClientSession session) {
		return new UserAuthPublicKey(GetSignatureFactories());
	}
}
