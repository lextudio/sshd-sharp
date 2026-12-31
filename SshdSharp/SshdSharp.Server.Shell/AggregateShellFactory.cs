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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using ICommand = SshdSharp.Server.Command.ICommand;

/// <summary>
/// Provides different shell(s) based on some criteria of the provided <see cref="ChannelSession"/>
/// </summary>
public class AggregateShellFactory : AbstractLoggingBean, IShellFactory, IShellFactorySelector {
	protected internal readonly IShellFactory defaultFactory;

	protected internal readonly Collection<IShellFactorySelector> selectors;

	/// <param name="selectors">
	/// Selector <see cref="IShellFactorySelector"/>-s being consulted whether they wish to provide a
	///                  <see cref="IShellFactory"/> for the provided <see cref="ChannelSession"/> argument. If a selector returns
	///                  <c>null</c> then the next in line is consulted. If no match found then the default
	///                  <see cref="InteractiveProcessShellFactory"/> is used
	/// </param>
	public AggregateShellFactory(Collection<IShellFactorySelector> selectors) : this(selectors, InteractiveProcessShellFactory.Instance) {
	}

	/// <param name="selectors">
	/// Selector <see cref="IShellFactorySelector"/>-s being consulted whether they wish to provide a
	///                       <see cref="IShellFactory"/> for the provided <see cref="ChannelSession"/> argument. If a selector
	///                       returns <c>null</c> then the next in line is consulted.
	/// </param>
	/// <param name="defaultFactory">The (mandatory) default <see cref="IShellFactory"/> to use if no selector matched</param>
	public AggregateShellFactory(Collection<IShellFactorySelector> selectors, IShellFactory defaultFactory) {
		this.selectors = (selectors == null) ? Collections.EmptyList<IShellFactorySelector>() : selectors;
		this.defaultFactory = Objects.RequireNonNull<IShellFactory>(defaultFactory, "No default factory provided");
	}

	public virtual ICommand CreateShell(ChannelSession channel) {
		IShellFactory factory = SelectShellFactory(channel);
		if (factory == null) {
			if (log.IsDebugEnabled()) {
				log.Debug("createShell({}) using default factory={}", channel, defaultFactory);
			}
			factory = defaultFactory;
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("createShell({}) using selected factory={}", channel, factory);
			}
		}
		return factory.CreateShell(channel);
	}

	public virtual IShellFactory SelectShellFactory(ChannelSession channel) {
		return IShellFactorySelector.SelectShellFactory(selectors, channel);
	}
}
