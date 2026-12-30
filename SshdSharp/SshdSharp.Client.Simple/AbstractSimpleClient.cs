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
namespace SshdSharp.Client.Simple;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ClientSession = SshdSharp.Client.Session.ClientSession;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSimpleClient : AbstractLoggingBean, SimpleClient {
	protected internal AbstractSimpleClient() {
	}

	public abstract ClientSession SessionLogin(SocketAddress a0, string a1, string a2);

	public abstract ClientSession SessionLogin(SocketAddress a0, string a1, KeyPair a2);

	public abstract ClientSession SessionLogin(string a0, string a1);

	public abstract ClientSession SessionLogin(string a0, KeyPair a1);

	public abstract long GetAuthenticationTimeout();

	public abstract long GetConnectTimeout();

	public abstract void SetAuthenticationTimeout(long a0);

	public abstract void SetConnectTimeout(long a0);

	public abstract void Close();

	public abstract bool IsOpen();
}
