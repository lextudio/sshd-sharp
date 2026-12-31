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
namespace SshdSharp.Common.Channel;

using Sharpen;
using INamedResource = SshdSharp.Common.INamedResource;
using ISession = SshdSharp.Common.Session.ISession;

[Sharpen.JavaName("ChannelFactory")]
public interface IChannelFactory : INamedResource {
	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
	/// <returns>The relevant <see cref="IChannel"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested instance</exception>
	IChannel CreateChannel(ISession session);

	/// <param name="session">The <see cref="ISession"/> through which the request is made</param>
	/// <param name="factories">The available factories</param>
	/// <param name="name">The required factory name to use</param>
	/// <returns>The created <see cref="IChannel"/> - <c>null</c> if no match found</returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested instance</exception>
	public static IChannel CreateChannel<T0_>(ISession session, Collection<T0_> factories, string name) where T0_ : class, IChannelFactory {
		IChannelFactory f = INamedResource.FindByName<IChannelFactory>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.CreateChannel(session);
		}
		else {
			return null;
		}
	}
}
