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

/// <summary>Various events used by <see cref="IClientChannel.WaitFor"/></summary>
public class ClientChannelEvent : Sharpen.Enum {
	/// <summary>
	/// Timeout while waiting for other events - Note: meaningful only as a member of the returned events
	/// </summary>
	[Sharpen.JavaName("TIMEOUT")] public static readonly ClientChannelEvent Timeout = (ClientChannelEvent)new ClientChannelEvent().Init("TIMEOUT", 0);

	/// <summary>Channel has been marked as closed *</summary>
	[Sharpen.JavaName("CLOSED")] public static readonly ClientChannelEvent Closed = (ClientChannelEvent)new ClientChannelEvent().Init("CLOSED", 1);

	/// <summary>Received STDOUT (a.k.a. channel) data *</summary>
	[Sharpen.JavaName("STDOUT_DATA")] public static readonly ClientChannelEvent StdoutData = (ClientChannelEvent)new ClientChannelEvent().Init("STDOUT_DATA", 2);

	/// <summary>Received STDERR (a.k.a. extended) data *</summary>
	[Sharpen.JavaName("STDERR_DATA")] public static readonly ClientChannelEvent StderrData = (ClientChannelEvent)new ClientChannelEvent().Init("STDERR_DATA", 3);

	/// <summary>Received EOF signal from remote peer *</summary>
	[Sharpen.JavaName("EOF")] public static readonly ClientChannelEvent Eof = (ClientChannelEvent)new ClientChannelEvent().Init("EOF", 4);

	/// <summary>Received exit status from remote peer</summary>
	/// <seealso cref="IClientChannel.ExitStatus"/>
	[Sharpen.JavaName("EXIT_STATUS")] public static readonly ClientChannelEvent ExitStatus = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_STATUS", 5);

	/// <summary>Received exit signal from remote peer</summary>
	/// <seealso cref="IClientChannel.ExitSignal"/>
	[Sharpen.JavaName("EXIT_SIGNAL")] public static readonly ClientChannelEvent ExitSignal = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_SIGNAL", 6);

	/// <summary>Channel has been successfully opened</summary>
	[Sharpen.JavaName("OPENED")] public static readonly ClientChannelEvent Opened = (ClientChannelEvent)new ClientChannelEvent().Init("OPENED", 7);

	private static readonly ClientChannelEvent[] values_ = { Timeout, Closed, StdoutData, StderrData, Eof, ExitStatus, ExitSignal, Opened };

	public static ClientChannelEvent[] Values() {
		return (ClientChannelEvent[])values_.Clone();
	}

	public static ClientChannelEvent ValueOf(string name) {
		return (ClientChannelEvent)Sharpen.Enum.ValueOf(typeof(ClientChannelEvent), name);
	}

	public static readonly Set<ClientChannelEvent> VALUES = Collections.UnmodifiableSet<ClientChannelEvent>(EnumSet.AllOf<ClientChannelEvent>(typeof(ClientChannelEvent)));
}
