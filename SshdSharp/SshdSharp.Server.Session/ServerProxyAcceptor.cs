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
namespace SshdSharp.Server.Session;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;

/// <summary>
/// Provides a way to implement proxied connections where some metadata about the client is sent before the actual
/// SSH protocol is executed - e.g., the PROXY
/// protocol.
/// </summary>
[Sharpen.JavaName("ServerProxyAcceptor")]
public interface IServerProxyAcceptor {
	/// <summary>
	/// Invoked before any attempt is made to retrieve the SSH client identification data of the standard SSH
	/// protocol. The implementor should extract whatever data it needs from the data buffer. Note: the method may
	/// be called several times for the same session even though the original proxy data was successfully
	/// extracted. This happens in case the client identification line following it is incomplete and thus requires
	/// waiting for more incoming packets.
	/// </summary>
	/// <param name="session">The <see cref="IServerSession"/> instance</param>
	/// <param name="buffer">
	/// The received data <see cref="Buffer"/> - if not the 1st time this method is called because data was
	///                   lacking on last invocation, then the buffer is guaranteed to contain the data from all the
	///                   previous incomplete invocations plus any new received data. If not enough information is
	///                   available, the buffer's read position should be restored to its original value when the method
	///                   was invoked.
	/// </param>
	/// <returns>
	/// <c>true</c> if successfully extracted the remote client peer meta-data, <c>false</c> if more
	///                   data is required. Upon successful return the buffer read position is assumed to indicate the
	///                   first character of the SSH identification line
	/// </returns>
	/// <exception cref="System.Exception">
	/// If failed to correctly extract and parse the meta-data, in which case the session will be
	///                   closed
	/// </exception>
	bool AcceptServerProxyMetadata(IServerSession session, Buffer buffer);
}

public sealed class ServerProxyAcceptorLambda(System.Func<IServerSession, Buffer, bool> body) : IServerProxyAcceptor {
	public bool AcceptServerProxyMetadata(IServerSession a0, Buffer a1) {
		return body(a0, a1);
	}
}
