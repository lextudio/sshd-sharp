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
namespace SshdSharp.Client.Auth.Hostbased;

using Sharpen;
using AbstractUserAuthFactory = SshdSharp.Client.Auth.AbstractUserAuthFactory;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using Signature = SshdSharp.Common.Signature.Signature;
using SignatureFactoriesManager = SshdSharp.Common.Signature.SignatureFactoriesManager;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class UserAuthHostBasedFactory : AbstractUserAuthFactory, SignatureFactoriesManager {
	public const string NAME = "hostbased";

	internal sealed class UserAuthHostBasedFactory_1 : UserAuthHostBasedFactory {
		internal UserAuthHostBasedFactory_1() {
		}

		public override List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories => null;

		public override void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}

		public override HostKeyIdentityProvider ClientHostKeys {
			get {
				return null;
			}
			set {
				if (value != null) {
					throw new System.NotSupportedException("Not allowed to change default instance client host keys");
				}
			}
		}

		public override string ClientUsername {
			get {
				return null;
			}
			set {
				if (!GenericUtils.IsEmpty(Strings.Chars(value))) {
					throw new System.NotSupportedException("Not allowed to change default instance client username");
				}
			}
		}

		public override string ClientHostname {
			get {
				return null;
			}
			set {
				if (!GenericUtils.IsEmpty(Strings.Chars(value))) {
					throw new System.NotSupportedException("Not allowed to change default instance client hostname");
				}
			}
		}
	}

	public static readonly UserAuthHostBasedFactory INSTANCE = new UserAuthHostBasedFactory_1();

	private List<global::SshdSharp.Common.NamedFactory<Signature>> factories;

	private HostKeyIdentityProvider clientHostKeys;

	private string clientUsername;

	private string clientHostname;

	public UserAuthHostBasedFactory() : base(NAME) {
	}

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> SignatureFactories => factories;

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public virtual HostKeyIdentityProvider ClientHostKeys {
		get {
			return clientHostKeys;
		}
		set {
			this.clientHostKeys = value;
		}
	}

	public virtual string ClientUsername {
		get {
			return clientUsername;
		}
		set {
			this.clientUsername = value;
		}
	}

	public virtual string ClientHostname {
		get {
			return clientHostname;
		}
		set {
			this.clientHostname = value;
		}
	}

	public override UserAuthHostBased CreateUserAuth(ClientSession session) {
		UserAuthHostBased auth = new UserAuthHostBased(ClientHostKeys);
		auth.ClientHostname = ClientHostname;
		auth.ClientUsername = ClientUsername;
		auth.SetSignatureFactories(SignatureFactories);
		return auth;
	}
}
