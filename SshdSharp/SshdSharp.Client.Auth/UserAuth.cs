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
namespace SshdSharp.Client.Auth;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IClientSessionHolder = SshdSharp.Client.Session.IClientSessionHolder;

/// <summary>Represents a user authentication mechanism</summary>
[Sharpen.JavaName("UserAuth")]
public interface IUserAuth : IClientSessionHolder, global::SshdSharp.Common.Auth.IUserAuthInstance<IClientSession> {
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <exception cref="System.Exception">If failed to initialize the mechanism</exception>
	void Init(IClientSession session, string service);

	/// <param name="buffer">
	/// The <see cref="Buffer"/> to process - <c>null</c> if not a response buffer, i.e., the underlying
	///                   authentication mechanism should initiate whatever challenge/response mechanism is required
	/// </param>
	/// <returns>
	/// <c>true</c> if request handled - <c>false</c> if the next authentication mechanism should be
	///                   used
	/// </returns>
	/// <exception cref="System.Exception">If failed to process the request</exception>
	bool Process(Buffer buffer);

	/// <summary>Signal reception of <c>SSH_MSG_USERAUTH_SUCCESS</c> message</summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="buffer">
	/// The <see cref="Buffer"/> containing the success message (after having consumed the relevant data from
	///                   it)
	/// </param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthMethodSuccess(IClientSession session, string service, Buffer buffer) {
		// ignored
	}

	/// <summary>Signals reception of <c>SSH_MSG_USERAUTH_FAILURE</c> message</summary>
	/// <param name="session">The <see cref="IClientSession"/></param>
	/// <param name="service">The requesting service name</param>
	/// <param name="partial"><c>true</c> if some partial authentication success so far</param>
	/// <param name="serverMethods">The <c>List</c> of authentication methods that can continue</param>
	/// <param name="buffer">
	/// The <see cref="Buffer"/> containing the failure message (after having consumed the relevant data
	///                       from it)
	/// </param>
	/// <exception cref="System.Exception">If failed to handle the callback - Note: may cause session close</exception>
	void SignalAuthMethodFailure(IClientSession session, string service, bool partial, List<string> serverMethods, Buffer buffer) {
		// ignored
	}

	/// <summary>Tells whether the authentication protocol is cancellable currently.</summary>
	/// <value><c>true</c> if the protocol can be canceled at its current state; <c>false</c> if not.</value>
	bool IsCancellable => false;

	/// <summary>Called to release any allocated resources</summary>
	void Destroy();
}
