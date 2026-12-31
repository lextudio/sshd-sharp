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
using ICloseable = SshdSharp.Common.ICloseable;

[Sharpen.JavaName("IoService")]
public interface IIoService : ICloseable, IIoServiceEventListenerManager {
	/// <summary>Socket reuse address. See <c>java.net.StandardSocketOptions.SO_REUSEADDR</c></summary>
	[Sharpen.JavaName("DEFAULT_REUSE_ADDRESS")] public const bool DefaultReuseAddress = true;

	/// <summary>
	/// Returns the map of all sessions which are currently managed by this service. The key of map is the
	/// <see cref="IIoSession.Id">ID</see> of the session.
	/// </summary>
	/// <value>the sessions. An empty collection if there's no session.</value>
	Map<long?, IIoSession> ManagedSessions { get; }
}
