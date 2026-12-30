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

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface ShellFactorySelector {
	/*
	 *
	 * @param  channelSession The {@link ChannelSession}
	 * @return                The {@link ShellFactory} to use for the channel - {@code null} if none
	 * @throws IOException    If failed the selection
	 */
	ShellFactory SelectShellFactory(ChannelSession channelSession);

	/*
	 * Consults each selector whether it wants to provide a factory for the {@link ChannelSession}
	 *
	 * @param  selectors   The {@link ShellFactorySelector}-s to consult - ignored if {@code null}/empty
	 * @param  channel     The {@link ChannelSession} instance
	 * @return             The selected {@link ShellFactory} - {@code null} if no selector matched (in which case the
	 *                     default factory is used)
	 * @throws IOException if any selector threw it
	 */
	public static ShellFactory SelectShellFactory<T0_>(Collection<T0_> selectors, ChannelSession channel) where T0_ : class, ShellFactorySelector {
		if (GenericUtils.IsEmpty(selectors)) {
			return null;
		}
		foreach (ShellFactorySelector sel in selectors) {
			ShellFactory factory = sel.SelectShellFactory(channel);
			if (factory != null) {
				return factory;
			}
		}
		return null;
	}
}

public sealed class ShellFactorySelectorLambda(System.Func<ChannelSession, ShellFactory> body) : ShellFactorySelector {
	public ShellFactory SelectShellFactory(ChannelSession a0) {
		return body(a0);
	}
}
