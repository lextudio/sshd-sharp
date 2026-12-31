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
namespace SshdSharp.Common.Auth;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using ISessionContext = SshdSharp.Common.Session.ISessionContext;

/// <summary>Represents an authentication-in-progress tracker for a specific session</summary>
/// <typeparam name="S">The type of session being tracked by the instance</typeparam>
[Sharpen.JavaName("UserAuthInstance")]
public interface IUserAuthInstance<out S> : INamedResource where S : ISessionContext {
	/// <summary>
	/// The current session for which the authentication is being tracked. Note: may be <c>null</c> if
	///         the instance has not been initialized yet
	/// </summary>
	/// <value>
	/// The current session for which the authentication is being tracked. Note: may be <c>null</c> if
	///         the instance has not been initialized yet
	/// </value>
	S Session { get; }
}
