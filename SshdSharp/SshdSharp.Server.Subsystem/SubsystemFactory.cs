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
namespace SshdSharp.Server.Subsystem;

using Sharpen;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using ICommand = SshdSharp.Server.Command.ICommand;
using INamedResource = SshdSharp.Common.INamedResource;

[Sharpen.JavaName("SubsystemFactory")]
public interface ISubsystemFactory : INamedResource {
	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <returns>a non <c>null</c> <see cref="ICommand"/> instance representing the subsystem to be run</returns>
	/// <exception cref="System.IO.IOException">if failed to create the instance</exception>
	ICommand CreateSubsystem(ChannelSession channel);

	/// <param name="channel">The <see cref="ChannelSession"/> through which the command has been received</param>
	/// <param name="factories">The available <see cref="ISubsystemFactory"/>-ies - ignored if <c>null</c>/empty</param>
	/// <param name="name">Requested subsystem name</param>
	/// <returns>
	/// The created <see cref="ICommand"/> instance representing the subsystem to be run - <c>null</c> if
	///                     no match found
	/// </returns>
	/// <exception cref="System.IO.IOException">If found a matching factory but failed to create the command instance</exception>
	public static ICommand CreateSubsystem<T0_>(ChannelSession channel, Collection<T0_> factories, string name) where T0_ : class, ISubsystemFactory {
		ISubsystemFactory factory = INamedResource.FindByName<ISubsystemFactory>(name, Strings.CASE_INSENSITIVE_ORDER, factories);
		if (factory != null) {
			return factory.CreateSubsystem(channel);
		}
		else {
			return null;
		}
	}
}
