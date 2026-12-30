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

/*
 * A {@link CommandFactory} wrapper that delegates calls to a proxy
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractDelegatingCommandFactory : AbstractLoggingBean, CommandFactory {
	private readonly string name;

	/*
	 * NOTE: we expose setters since there is no problem to change these settings between successive invocations of the
	 * 'createCommand' method
	 */
	private CommandFactory @delegate;

	protected internal AbstractDelegatingCommandFactory(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No delegating command factory name provided");
	}

	public override string ToString() {
		return name;
	}

	public virtual CommandFactory GetDelegateCommandFactory() {
		return @delegate;
	}

	public virtual void SetDelegateCommandFactory(CommandFactory factory) {
		@delegate = factory;
	}

	public virtual Command CreateCommand(ChannelSession channel, string command) {
		if (IsSupportedCommand(channel, command)) {
			return ExecuteSupportedCommand(channel, command);
		}
		CommandFactory factory = GetDelegateCommandFactory();
		if (factory != null) {
			return factory.CreateCommand(channel, command);
		}
		return CreateUnsupportedCommand(channel, command);
	}

	/*
	 * @param  channel The {@link ChannelSession} through which the command was received
	 * @param  command The command about to be executed
	 * @return         {@code true} if this command is supported by the command factory, {@code false} if it will be
	 *                 passed on to the {@link #getDelegateCommandFactory() delegate} factory
	 */
	public abstract bool IsSupportedCommand(ChannelSession channel, string command);

	protected internal abstract Command ExecuteSupportedCommand(ChannelSession channel, string command);

	protected internal virtual Command CreateUnsupportedCommand(ChannelSession channel, string command) {
		throw new System.ArgumentException("Unknown command to execute: " + command);
	}
}
