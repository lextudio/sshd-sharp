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

/// <summary>
/// Interface that can be implemented by a command to be able to access the server session in which this command will be
/// used.
/// </summary>
[Sharpen.JavaName("ServerSessionAware")]
public interface IServerSessionAware {
	/// <param name="session">The <see cref="IServerSession"/> in which this shell will be executed.</param>
	void SetSession(IServerSession session);
}

public sealed class ServerSessionAwareLambda(System.Action<IServerSession> body) : IServerSessionAware {
	public void SetSession(IServerSession a0) {
		body(a0);
	}
}
