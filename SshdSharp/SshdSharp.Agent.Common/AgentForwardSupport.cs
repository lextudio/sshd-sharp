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
namespace SshdSharp.Agent.Common;

using Sharpen;
using ICloseable = SshdSharp.Common.ICloseable;

/// <summary>
/// The server side fake agent, acting as an agent, but actually forwarding the requests to the auth channel on the
/// client side.
/// </summary>
[Sharpen.JavaName("AgentForwardSupport")]
public interface IAgentForwardSupport : ICloseable {
	/// <summary>
	/// Initializes the agent forwarding if not already done so - i.e., can be called more than once - only first
	/// successful call counts, the rest will return the identifier of the previously initialized agent.
	/// </summary>
	/// <returns>The agent ID</returns>
	/// <exception cref="System.IO.IOException">If failed to initialize</exception>
	string Initialize();
}
