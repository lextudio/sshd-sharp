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

/*
 * @param  <PUB> Type of {@link PublicKey}
 * @param  <PRV> Type of {@link PrivateKey}
 * @author       <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractKeyEntryResolver<PUB, PRV> : AbstractIdentityResourceLoader<PUB, PRV>, global::SshdSharp.Common.Config.Keys.KeyEntryResolver<PUB, PRV> where PUB : PublicKey where PRV : PrivateKey {
	protected internal AbstractKeyEntryResolver(System.Type pubType, System.Type prvType, Collection<string> names) : base(pubType, prvType, names) {
	}

	public virtual PUB GeneratePublicKey(KeySpec keySpec) {
		KeyFactory factory = GetKeyFactoryInstance();
		System.Type keyType = GetPublicKeyType();
		return ((PUB)keyType.Cast(factory.GeneratePublic(keySpec)));
	}

	public virtual PRV GeneratePrivateKey(KeySpec keySpec) {
		KeyFactory factory = GetKeyFactoryInstance();
		System.Type keyType = GetPrivateKeyType();
		return ((PRV)keyType.Cast(factory.GeneratePrivate(keySpec)));
	}

	public override string ToString() {
		return GetPublicKeyType().GetSimpleName() + ": " + GetSupportedKeyTypes();
	}

	public abstract PRV ClonePrivateKey(PrivateKey a0);

	public abstract PUB ClonePublicKey(PublicKey a0);

	public abstract KeyFactory GetKeyFactoryInstance();

	public abstract KeyPairGenerator GetKeyPairGenerator();
}
