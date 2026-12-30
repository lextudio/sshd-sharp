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
namespace SshdSharp.Common;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/*
 * See RFC 4253 [SSH-TRANS] and the SSH_MSG_SERVICE_REQUEST packet. Examples include &quot;ssh-userauth&quot; and
 * &quot;ssh-connection&quot; but developers are also free to implement their own custom service.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface Service : global::SshdSharp.Common.Session.SessionHolder<global::SshdSharp.Common.Session.Session>, PropertyResolver, Closeable {
	PropertyResolver GetParentPropertyResolver() {
		return GetSession();
	}

	void Start();

	/*
	 * Service the request.
	 *
	 * @param  cmd       The incoming command type
	 * @param  buffer    The {@link Buffer} containing optional command parameters
	 * @throws Exception If failed to process the command
	 */
	void Process(int cmd, Buffer buffer);

	PropertyResolver PropertyResolver.GetParentPropertyResolver() {
		return GetParentPropertyResolver();
	}
}
