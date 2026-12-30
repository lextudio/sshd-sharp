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

/*
 * Various events used by {@link ClientChannel#waitFor(java.util.Collection, long)}
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClientChannelEvent : Sharpen.Enum {
	/*
	 * Timeout while waiting for other events - <B>Note:</B> meaningful only as a member of the <U>returned</U> events
	 **/
	public static readonly ClientChannelEvent TIMEOUT = (ClientChannelEvent)new ClientChannelEvent().Init("TIMEOUT", 0);

	/* Channel has been marked as closed **/
	public static readonly ClientChannelEvent CLOSED = (ClientChannelEvent)new ClientChannelEvent().Init("CLOSED", 1);

	/* Received STDOUT (a.k.a. channel) data **/
	public static readonly ClientChannelEvent STDOUT_DATA = (ClientChannelEvent)new ClientChannelEvent().Init("STDOUT_DATA", 2);

	/* Received STDERR (a.k.a. extended) data **/
	public static readonly ClientChannelEvent STDERR_DATA = (ClientChannelEvent)new ClientChannelEvent().Init("STDERR_DATA", 3);

	/* Received EOF signal from remote peer **/
	public static readonly ClientChannelEvent EOF = (ClientChannelEvent)new ClientChannelEvent().Init("EOF", 4);

	/*
	 * Received exit status from remote peer
	 *
	 * @see ClientChannel#getExitStatus()
	 **/
	public static readonly ClientChannelEvent EXIT_STATUS = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_STATUS", 5);

	/*
	 * Received exit signal from remote peer
	 *
	 * @see ClientChannel#getExitSignal()
	 */
	public static readonly ClientChannelEvent EXIT_SIGNAL = (ClientChannelEvent)new ClientChannelEvent().Init("EXIT_SIGNAL", 6);

	/* Channel has been successfully opened */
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
