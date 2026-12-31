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
namespace SshdSharp.Client.Channel;

using Sharpen;

/// <summary>Various events used by <see cref="ClientChannel.WaitFor"/></summary>
public class ClientChannelEvent : Sharpen.Enum {
	/// <summary>
	/// Timeout while waiting for other events - Note: meaningful only as a member of the returned events
	/// </summary>
	public static readonly ClientChannelEvent TIMEOUT = (ClientChannelEvent)new ClientChannelEvent().Init("TIMEOUT", 0);

	/// <summary>Channel has been marked as closed *</summary>
	public static readonly ClientChannelEvent CLOSED = (ClientChannelEvent)new ClientChannelEvent().Init("CLOSED", 1);

	/// <summary>Received STDOUT (a.k.a. channel) data *</summary>
	public static readonly ClientChannelEvent STDOUT_DATA = (ClientChannelEvent)new ClientChannelEvent().Init("STDOUT_DATA", 2);

	/// <summary>Received STDERR (a.k.a. extended) data *</summary>
	public static readonly ClientChannelEvent STDERR_DATA = (ClientChannelEvent)new ClientChannelEvent().Init("STDERR_DATA", 3);

	/// <summary>Received EOF signal from remote peer *</summary>
	public static readonly ClientChannelEvent EOF = (ClientChannelEvent)new ClientChannelEvent().Init("EOF", 4);

	/// <summary>Received exit status from remote peer</summary>
	/// <seealso cref="ClientChannel.ExitStatus"/>
	public static readonly ClientChannelEvent EXIT_STATUS = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_STATUS", 5);

	/// <summary>Received exit signal from remote peer</summary>
	/// <seealso cref="ClientChannel.ExitSignal"/>
	public static readonly ClientChannelEvent EXIT_SIGNAL = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_SIGNAL", 6);

	/// <summary>Channel has been successfully opened</summary>
	public static readonly ClientChannelEvent OPENED = (ClientChannelEvent)new ClientChannelEvent().Init("OPENED", 7);

	private static readonly ClientChannelEvent[] values_ = { TIMEOUT, CLOSED, STDOUT_DATA, STDERR_DATA, EOF, EXIT_STATUS, EXIT_SIGNAL, OPENED };

	public static ClientChannelEvent[] Values() {
		return (ClientChannelEvent[])values_.Clone();
	}

	public static ClientChannelEvent ValueOf(string name) {
		return (ClientChannelEvent)Sharpen.Enum.ValueOf(typeof(ClientChannelEvent), name);
	}

	public static readonly Set<ClientChannelEvent> VALUES = Collections.UnmodifiableSet<ClientChannelEvent>(EnumSet.AllOf<ClientChannelEvent>(typeof(ClientChannelEvent)));
}
