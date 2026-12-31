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
using ISession = SshdSharp.Common.Session.ISession;

/// <summary>
/// See RFC 4253 [SSH-TRANS] and the SSH_MSG_SERVICE_REQUEST packet. Examples include &quot;ssh-userauth&quot; and
/// &quot;ssh-connection&quot; but developers are also free to implement their own custom service.
/// </summary>
[Sharpen.JavaName("Service")]
public interface IService : global::SshdSharp.Common.Session.ISessionHolder<ISession>, IPropertyResolver, ICloseable {
	IPropertyResolver ParentPropertyResolver => Session;

	void Start();

	/// <summary>Service the request.</summary>
	/// <param name="cmd">The incoming command type</param>
	/// <param name="buffer">The <see cref="Buffer"/> containing optional command parameters</param>
	/// <exception cref="System.Exception">If failed to process the command</exception>
	void Process(int cmd, Buffer buffer);

	IPropertyResolver IPropertyResolver.ParentPropertyResolver => ParentPropertyResolver;
}
