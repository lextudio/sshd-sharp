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
namespace SshdSharp.Common.Kex;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using ISession = SshdSharp.Common.Session.ISession;

[Sharpen.JavaName("KeyExchangeFactory")]
public interface IKeyExchangeFactory : INamedResource {
	/// <param name="session">The <see cref="ISession"/> for which the factory is invoked</param>
	/// <returns>The <see cref="IKeyExchange"/> instance to be used</returns>
	/// <exception cref="System.Exception">If failed to create</exception>
	IKeyExchange CreateKeyExchange(ISession session);
}
