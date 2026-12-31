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
namespace SshdSharp.Server.Shell;

using Sharpen;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;

[Sharpen.JavaName("ShellFactorySelector")]
public interface IShellFactorySelector {
	/// <param name="channelSession">The <see cref="ChannelSession"/></param>
	/// <returns>The <see cref="IShellFactory"/> to use for the channel - <c>null</c> if none</returns>
	/// <exception cref="System.IO.IOException">If failed the selection</exception>
	IShellFactory SelectShellFactory(ChannelSession channelSession);

	/// <summary>
	/// Consults each selector whether it wants to provide a factory for the <see cref="ChannelSession"/>
	/// </summary>
	/// <param name="selectors">The <see cref="IShellFactorySelector"/>-s to consult - ignored if <c>null</c>/empty</param>
	/// <param name="channel">The <see cref="ChannelSession"/> instance</param>
	/// <returns>
	/// The selected <see cref="IShellFactory"/> - <c>null</c> if no selector matched (in which case the
	///                     default factory is used)
	/// </returns>
	/// <exception cref="System.IO.IOException">if any selector threw it</exception>
	public static IShellFactory SelectShellFactory<T0_>(Collection<T0_> selectors, ChannelSession channel) where T0_ : class, IShellFactorySelector {
		if (GenericUtils.IsEmpty(selectors)) {
			return null;
		}
		foreach (IShellFactorySelector sel in selectors) {
			IShellFactory factory = sel.SelectShellFactory(channel);
			if (factory != null) {
				return factory;
			}
		}
		return null;
	}
}

public sealed class ShellFactorySelectorLambda(System.Func<ChannelSession, IShellFactory> body) : IShellFactorySelector {
	public IShellFactory SelectShellFactory(ChannelSession a0) {
		return body(a0);
	}
}
