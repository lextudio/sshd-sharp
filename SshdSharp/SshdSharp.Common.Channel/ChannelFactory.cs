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
using NamedResource = SshdSharp.Common.NamedResource;
using Session = SshdSharp.Common.Session.Session;

public interface ChannelFactory : NamedResource {
	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <returns>The relevant <see cref="Channel"/></returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested instance</exception>
	Channel CreateChannel(Session session);

	/// <param name="session">The <see cref="Session"/> through which the request is made</param>
	/// <param name="factories">The available factories</param>
	/// <param name="name">The required factory name to use</param>
	/// <returns>The created <see cref="Channel"/> - <c>null</c> if no match found</returns>
	/// <exception cref="System.IO.IOException">If failed to create the requested instance</exception>
	public static Channel CreateChannel<T0_>(Session session, Collection<T0_> factories, string name) where T0_ : class, ChannelFactory {
		ChannelFactory f = NamedResource.FindByName<ChannelFactory>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (f != null) {
			return f.CreateChannel(session);
		}
		else {
			return null;
		}
	}
}
