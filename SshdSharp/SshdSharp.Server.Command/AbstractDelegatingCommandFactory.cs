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
namespace SshdSharp.Server.Command;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ChannelSession = SshdSharp.Server.Channel.ChannelSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A <see cref="ICommandFactory"/> wrapper that delegates calls to a proxy</summary>
public abstract class AbstractDelegatingCommandFactory : AbstractLoggingBean, ICommandFactory {
	private readonly string name;

	/*
	 * NOTE: we expose setters since there is no problem to change these settings between successive invocations of the
	 * 'createCommand' method
	 */
	private ICommandFactory @delegate;

	protected internal AbstractDelegatingCommandFactory(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No delegating command factory name provided");
	}

	public override string ToString() {
		return name;
	}

	public virtual ICommandFactory DelegateCommandFactory {
		get {
			return @delegate;
		}
		set {
			@delegate = value;
		}
	}

	public virtual ICommand CreateCommand(ChannelSession channel, string command) {
		if (IsSupportedCommand(channel, command)) {
			return ExecuteSupportedCommand(channel, command);
		}
		ICommandFactory factory = DelegateCommandFactory;
		if (factory != null) {
			return factory.CreateCommand(channel, command);
		}
		return CreateUnsupportedCommand(channel, command);
	}

	/// <param name="channel">The <see cref="ChannelSession"/> through which the command was received</param>
	/// <param name="command">The command about to be executed</param>
	/// <returns>
	/// <c>true</c> if this command is supported by the command factory, <c>false</c> if it will be
	///                 passed on to the <see cref="AbstractDelegatingCommandFactory.DelegateCommandFactory">delegate</see> factory
	/// </returns>
	public abstract bool IsSupportedCommand(ChannelSession channel, string command);

	protected internal abstract ICommand ExecuteSupportedCommand(ChannelSession channel, string command);

	protected internal virtual ICommand CreateUnsupportedCommand(ChannelSession channel, string command) {
		throw new System.ArgumentException("Unknown command to execute: " + command);
	}
}
