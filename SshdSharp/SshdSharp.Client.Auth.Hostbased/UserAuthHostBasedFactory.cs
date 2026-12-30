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

		public override List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
			return null;
		}

		public override void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
			if (!GenericUtils.IsEmpty(factories)) {
				throw new System.NotSupportedException("Not allowed to change default instance signature factories");
			}
		}

		public override HostKeyIdentityProvider GetClientHostKeys() {
			return null;
		}

		public override void SetClientHostKeys(HostKeyIdentityProvider clientHostKeys) {
			if (clientHostKeys != null) {
				throw new System.NotSupportedException("Not allowed to change default instance client host keys");
			}
		}

		public override string GetClientUsername() {
			return null;
		}

		public override void SetClientUsername(string clientUsername) {
			if (!GenericUtils.IsEmpty(Strings.Chars(clientUsername))) {
				throw new System.NotSupportedException("Not allowed to change default instance client username");
			}
		}

		public override string GetClientHostname() {
			return null;
		}

		public override void SetClientHostname(string clientHostname) {
			if (!GenericUtils.IsEmpty(Strings.Chars(clientHostname))) {
				throw new System.NotSupportedException("Not allowed to change default instance client hostname");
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

	public virtual List<global::SshdSharp.Common.NamedFactory<Signature>> GetSignatureFactories() {
		return factories;
	}

	public virtual void SetSignatureFactories(List<global::SshdSharp.Common.NamedFactory<Signature>> factories) {
		this.factories = factories;
	}

	public virtual HostKeyIdentityProvider GetClientHostKeys() {
		return clientHostKeys;
	}

	public virtual void SetClientHostKeys(HostKeyIdentityProvider clientHostKeys) {
		this.clientHostKeys = clientHostKeys;
	}

	public virtual string GetClientUsername() {
		return clientUsername;
	}

	public virtual void SetClientUsername(string clientUsername) {
		this.clientUsername = clientUsername;
	}

	public virtual string GetClientHostname() {
		return clientHostname;
	}

	public virtual void SetClientHostname(string clientHostname) {
		this.clientHostname = clientHostname;
	}

	public override UserAuthHostBased CreateUserAuth(ClientSession session) {
		UserAuthHostBased auth = new UserAuthHostBased(GetClientHostKeys());
		auth.SetClientHostname(GetClientHostname());
		auth.SetClientUsername(GetClientUsername());
		auth.SetSignatureFactories(GetSignatureFactories());
		return auth;
	}
}
