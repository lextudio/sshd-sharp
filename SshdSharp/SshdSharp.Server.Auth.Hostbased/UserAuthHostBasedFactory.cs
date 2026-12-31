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
namespace SshdSharp.Server.Auth.Hostbased;

using Sharpen;
using AbstractUserAuthFactory = SshdSharp.Server.Auth.AbstractUserAuthFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IServerSession = SshdSharp.Server.Session.IServerSession;
using ISignature = SshdSharp.Common.Signature.ISignature;
using ISignatureFactoriesManager = SshdSharp.Common.Signature.ISignatureFactoriesManager;

public class UserAuthHostBasedFactory : AbstractUserAuthFactory, ISignatureFactoriesManager {
	public const string NAME = "hostbased";

	internal sealed class UserAuthHostBasedFactory_1 : UserAuthHostBasedFactory {
		internal UserAuthHostBasedFactory_1() {
		}

		public override List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => null;

		public override void SetSignatureFactories(List<global::SshdSharp.Common.INamedFactory<ISignature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}
	}

	[Sharpen.JavaName("INSTANCE")] public static readonly UserAuthHostBasedFactory Instance = new UserAuthHostBasedFactory_1();

	private List<global::SshdSharp.Common.INamedFactory<ISignature>> factories;

	public UserAuthHostBasedFactory() : this(null) {
	}

	public UserAuthHostBasedFactory(List<global::SshdSharp.Common.INamedFactory<ISignature>> factories) : base(NAME) {
		this.factories = factories;
		// OK if null/empty
	}

	public virtual List<global::SshdSharp.Common.INamedFactory<ISignature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.INamedFactory<ISignature>> factories) {
		this.factories = factories;
	}

	public override UserAuthHostBased CreateUserAuth(IServerSession session) {
		return new UserAuthHostBased(SignatureFactories);
	}
}
