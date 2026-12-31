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
namespace SshdSharp.Client.Session;

using Sharpen;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;

/// <summary>
/// Provides a way to implement proxied connections where some metadata about the client is sent before the actual
/// SSH protocol is executed - e.g., the PROXY
/// protocol. The implementor should use the <c>IoSession#write(Buffer)</c> method to send any packets with the
/// meta-data.
/// </summary>
[Sharpen.JavaName("ClientProxyConnector")]
public interface IClientProxyConnector {
	/// <summary>
	/// Invoked once initial connection has been established so that the proxy can open its channel and send the
	/// meta-data to its peer. Upon successful return the SSH identification line is eventually sent and the protocol
	/// proceeds as usual.
	/// </summary>
	/// <param name="session">
	/// The <see cref="IClientSession"/> instance - Note: at this stage the client's identification
	///                   line is not set yet.
	/// </param>
	/// <exception cref="System.Exception">If failed to initialize the proxy - which will also terminate the session</exception>
	/// <seealso cref="CoreModuleProperties.SendImmediateIdentification"/>
	void SendClientProxyMetadata(IClientSession session);
}

public sealed class ClientProxyConnectorLambda(System.Action<IClientSession> body) : IClientProxyConnector {
	public void SendClientProxyMetadata(IClientSession a0) {
		body(a0);
	}
}
