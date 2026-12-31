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
namespace SshdSharp.Server.Auth;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ServerSessionHolder = SshdSharp.Server.Session.ServerSessionHolder;
using UsernameHolder = SshdSharp.Common.Auth.UsernameHolder;

/*
 * Server side authentication mechanism.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface UserAuth : ServerSessionHolder, global::SshdSharp.Common.Auth.UserAuthInstance<global::SshdSharp.Server.Session.ServerSession>, UsernameHolder {
	/*
	 * Try to authenticate the user. This methods should return a non {@code null} value indicating if the
	 * authentication succeeded. If the authentication is still ongoing, a {@code null} value should be returned.
	 *
	 * @param  session            the current {@link ServerSession} session
	 * @param  username           the user trying to log in
	 * @param  service            the requested service name
	 * @param  buffer             the request buffer containing parameters specific to this request
	 * @return                    <code>true</code> if the authentication succeeded, <code>false</code> if the
	 *                            authentication failed and {@code null} if not finished yet
	 * @throws AsyncAuthException if the service is willing to perform an asynchronous authentication
	 * @throws Exception          if the authentication fails
	 */
	bool? Auth(global::SshdSharp.Server.Session.ServerSession session, string username, string service, Buffer buffer);

	/*
	 * Handle another step in the authentication process.
	 *
	 * @param  buffer             the request buffer containing parameters specific to this request
	 * @return                    <code>true</code> if the authentication succeeded, <code>false</code> if the
	 *                            authentication failed and {@code null} if not finished yet
	 * @throws AsyncAuthException if the service is willing to perform an asynchronous authentication
	 * @throws Exception          if the authentication fails
	 */
	bool? Next(Buffer buffer);

	/*
	 * Free any system resources used by the module.
	 */
	void Destroy();
}
