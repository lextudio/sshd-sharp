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
namespace SshdSharp.Common.Keyprovider;

using Sharpen;
using IOpenSshCertificate = SshdSharp.Common.Config.Keys.IOpenSshCertificate;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

[Sharpen.JavaName("HostKeyCertificateProvider")]
public interface IHostKeyCertificateProvider {
	Iterable<IOpenSshCertificate> LoadCertificates(ISessionContext session);

	IOpenSshCertificate LoadCertificate(ISessionContext session, string keyType) {
		Iterable<IOpenSshCertificate> certificates = LoadCertificates(session);
		return StreamSupport.Stream<IOpenSshCertificate>(certificates.Spliterator(), false).Filter(new PredicateLambda<IOpenSshCertificate>((pubKey) => Objects.Equals(pubKey.KeyType, keyType))).FindFirst().OrElse(null);
	}
}

public sealed class HostKeyCertificateProviderLambda(System.Func<ISessionContext, Iterable<IOpenSshCertificate>> body) : IHostKeyCertificateProvider {
	public Iterable<IOpenSshCertificate> LoadCertificates(ISessionContext a0) {
		return body(a0);
	}
}
