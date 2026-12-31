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
namespace SshdSharp.Common.Io;

using Sharpen;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;

[Sharpen.JavaName("IoConnector")]
public interface IIoConnector : IIoService {
	/// <param name="targetAddress">The target address to connect to</param>
	/// <param name="context">
	/// An optional &quot;context&quot; to be attached to the established session if successfully
	///                       connected
	/// </param>
	/// <param name="localAddress">
	/// The local address to use - if <c>null</c> an automatic ephemeral port and bind address is
	///                       used
	/// </param>
	/// <returns>The <see cref="IIoConnectFuture">future</see> representing the connection request</returns>
	IIoConnectFuture Connect(SocketAddress targetAddress, IAttributeRepository context, SocketAddress localAddress);
}
