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
namespace SshdSharp.Common.Config.Keys.Impl;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @param  <PUB> Generic public key type
 * @param  <PRV> Generic private key type
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractIdentityResourceLoader<PUB, PRV> : AbstractLoggingBean, global::SshdSharp.Common.Config.Keys.IdentityResourceLoader<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	internal readonly System.Type pubType;

	internal readonly System.Type prvType;

	internal readonly NavigableSet<string> types;

	protected internal AbstractIdentityResourceLoader(System.Type pubType, System.Type prvType, Collection<string> keyTypes) {
		this.pubType = Objects.RequireNonNull<System.Type>(pubType, "No public key type specified");
		this.prvType = Objects.RequireNonNull<System.Type>(prvType, "No private key type specified");
		this.types = Collections.UnmodifiableNavigableSet<string>(GenericUtils.AsSortedSet<string>(Strings.CASE_INSENSITIVE_ORDER, ValidateUtils.CheckNotNullAndNotEmpty<string, Collection<string>>(keyTypes, "No key type names provided")));
	}

	public System.Type GetPublicKeyType() {
		return pubType;
	}

	public System.Type GetPrivateKeyType() {
		return prvType;
	}

	public virtual NavigableSet<string> GetSupportedKeyTypes() {
		return types;
	}
}
