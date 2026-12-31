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
using IServerSession = SshdSharp.Server.Session.IServerSession;

/// <summary>Invoked when &quot;hostbased&quot; authentication is used</summary>
[Sharpen.JavaName("HostBasedAuthenticator")]
public interface IHostBasedAuthenticator {
	/// <param name="session">The <see cref="IServerSession"/> through which the request was received</param>
	/// <param name="username">The username attempting to login</param>
	/// <param name="clientHostKey">The remote client's host <c>PublicKey</c></param>
	/// <param name="clientHostName">The reported remote client's host name</param>
	/// <param name="clientUsername">The remote client username</param>
	/// <param name="certificates">Associated <c>X509Certificate</c>s - may be <c>null</c>/empty</param>
	/// <returns><c>true</c> whether authentication is allowed to proceed</returns>
	bool Authenticate(IServerSession session, string username, PublicKey clientHostKey, string clientHostName, string clientUsername, List<X509Certificate> certificates);
}

public sealed class HostBasedAuthenticatorLambda(System.Func<IServerSession, string, PublicKey, string, string, List<X509Certificate>, bool> body) : IHostBasedAuthenticator {
	public bool Authenticate(IServerSession a0, string a1, PublicKey a2, string a3, string a4, List<X509Certificate> a5) {
		return body(a0, a1, a2, a3, a4, a5);
	}
}
