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
using ISession = SshdSharp.Common.Session.ISession;

[Sharpen.JavaName("ServiceFactory")]
public interface IServiceFactory : INamedResource {
	IService Create(ISession session);

	/// <summary>
	/// Create an instance of the specified name by looking up the needed factory in the list (case insensitive.
	/// </summary>
	/// <param name="factories">list of available factories</param>
	/// <param name="name">the factory name to use</param>
	/// <param name="session">the referenced <see cref="ISession"/></param>
	/// <returns>a newly created object or <c>null</c> if the factory is not in the list</returns>
	/// <exception cref="System.IO.IOException">if session creation failed</exception>
	/// <seealso cref="IServiceFactory.Create"/>
	public static IService Create<T0_>(Collection<T0_> factories, string name, ISession session) where T0_ : class, IServiceFactory {
		IServiceFactory factory = INamedResource.FindByName<IServiceFactory>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (factory == null) {
			return null;
		}
		else {
			return factory.Create(session);
		}
	}
}
