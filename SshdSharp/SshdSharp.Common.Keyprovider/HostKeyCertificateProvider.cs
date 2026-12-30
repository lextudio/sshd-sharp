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
using OpenSshCertificate = SshdSharp.Common.Config.Keys.OpenSshCertificate;
using SessionContext = SshdSharp.Common.Session.SessionContext;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface HostKeyCertificateProvider {
	Iterable<OpenSshCertificate> LoadCertificates(SessionContext session);

	OpenSshCertificate LoadCertificate(SessionContext session, string keyType) {
		Iterable<OpenSshCertificate> certificates = LoadCertificates(session);
		return StreamSupport.Stream<OpenSshCertificate>(certificates.Spliterator(), false).Filter(new PredicateLambda<OpenSshCertificate>((pubKey) => Objects.Equals(pubKey.GetKeyType(), keyType))).FindFirst().OrElse(null);
	}
}

public sealed class HostKeyCertificateProviderLambda(System.Func<SessionContext, Iterable<OpenSshCertificate>> body) : HostKeyCertificateProvider {
	public Iterable<OpenSshCertificate> LoadCertificates(SessionContext a0) {
		return body(a0);
	}
}
