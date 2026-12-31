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
namespace SshdSharp.Common.Session;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using IChannel = SshdSharp.Common.Channel.IChannel;

[Sharpen.JavaName("UnknownChannelReferenceHandler")]
public interface IUnknownChannelReferenceHandler {
	/// <summary>
	/// Invoked when the connection service responsible for handling channel messages receives a message intended for an
	/// unknown channel.
	/// </summary>
	/// <param name="service">The <see cref="IConnectionService"/> instance through which the message was received</param>
	/// <param name="cmd">The requested command identifier</param>
	/// <param name="channelId">The (unknown) target channel identifier</param>
	/// <param name="buffer">The message <see cref="Buffer"/> containing the rest of the message</param>
	/// <returns>
	/// The resolved <see cref="IChannel"/> - if <c>null</c> then the message for the unknown channel is
	///                     ignored.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to handle the request</exception>
	IChannel HandleUnknownChannelCommand(IConnectionService service, byte cmd, long channelId, Buffer buffer);
}

public sealed class UnknownChannelReferenceHandlerLambda(System.Func<IConnectionService, byte, long, Buffer, IChannel> body) : IUnknownChannelReferenceHandler {
	public IChannel HandleUnknownChannelCommand(IConnectionService a0, byte a1, long a2, Buffer a3) {
		return body(a0, a1, a2, a3);
	}
}
