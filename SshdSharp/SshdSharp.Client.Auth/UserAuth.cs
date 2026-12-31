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
using ClientSessionHolder = SshdSharp.Client.Session.ClientSessionHolder;

/*
 * Represents a user authentication mechanism
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface UserAuth : ClientSessionHolder, global::SshdSharp.Common.Auth.UserAuthInstance<global::SshdSharp.Client.Session.ClientSession> {
	/*
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @throws Exception If failed to initialize the mechanism
	 */
	void Init(global::SshdSharp.Client.Session.ClientSession session, string service);

	/*
	 * @param  buffer    The {@link Buffer} to process - {@code null} if not a response buffer, i.e., the underlying
	 *                   authentication mechanism should initiate whatever challenge/response mechanism is required
	 * @return           {@code true} if request handled - {@code false} if the next authentication mechanism should be
	 *                   used
	 * @throws Exception If failed to process the request
	 */
	bool Process(Buffer buffer);

	/*
	 * Signal reception of {@code SSH_MSG_USERAUTH_SUCCESS} message
	 *
	 * @param  session   The {@link ClientSession}
	 * @param  service   The requesting service name
	 * @param  buffer    The {@link Buffer} containing the success message (after having consumed the relevant data from
	 *                   it)
	 * @throws Exception If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthMethodSuccess(global::SshdSharp.Client.Session.ClientSession session, string service, Buffer buffer) {
		// ignored
	}

	/*
	 * Signals reception of {@code SSH_MSG_USERAUTH_FAILURE} message
	 *
	 * @param  session       The {@link ClientSession}
	 * @param  service       The requesting service name
	 * @param  partial       {@code true} if some partial authentication success so far
	 * @param  serverMethods The {@link List} of authentication methods that can continue
	 * @param  buffer        The {@link Buffer} containing the failure message (after having consumed the relevant data
	 *                       from it)
	 * @throws Exception     If failed to handle the callback - <B>Note:</B> may cause session close
	 */
	void SignalAuthMethodFailure(global::SshdSharp.Client.Session.ClientSession session, string service, bool partial, List<string> serverMethods, Buffer buffer) {
		// ignored
	}

	/*
	 * Tells whether the authentication protocol is cancellable currently.
	 *
	 * @return {@code true} if the protocol can be canceled at its current state; {@code false} if not.
	 */
	bool IsCancellable => false;

	/*
	 * Called to release any allocated resources
	 */
	void Destroy();
}
