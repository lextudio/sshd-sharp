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
namespace SshdSharp.Common.Forward;

using Sharpen;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;

/// <summary>A factory for creating forwarder objects for client port forwarding</summary>
[Sharpen.JavaName("ForwarderFactory")]
public interface IForwarderFactory {
	/// <summary>Creates the forwarder to be used for TCP/IP port forwards for this session.</summary>
	/// <param name="service">the <see cref="IConnectionService"/> the connections are forwarded through</param>
	/// <returns>the <see cref="IForwarder"/> that will listen for connections and set up forwarding</returns>
	IForwarder Create(IConnectionService service);
}

public sealed class ForwarderFactoryLambda(System.Func<IConnectionService, IForwarder> body) : IForwarderFactory {
	public IForwarder Create(IConnectionService a0) {
		return body(a0);
	}
}
