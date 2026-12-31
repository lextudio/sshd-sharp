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
namespace SshdSharp.Common.Channel.Throttle;

using Sharpen;
using IChannel = SshdSharp.Common.Channel.IChannel;

/// <summary>
/// A special mechanism that enables users to intervene in the way packets are sent from <c>ChannelOutputStream</c>-s -
/// e.g., by introducing throttling
/// </summary>
[Sharpen.JavaName("ChannelStreamWriterResolver")]
public interface IChannelStreamWriterResolver {
	/// <summary>An identity resolver - i.e., no special intervention - simply use the channel itself</summary>
	[Sharpen.JavaName("NONE")] public static readonly IChannelStreamWriterResolver None = new ChannelStreamWriterResolverLambda((channel, cmd) => new DefaultChannelStreamWriter(channel));

	/// <param name="channel">The original <see cref="IChannel"/></param>
	/// <param name="cmd">
	/// The <c>SSH_MSG_CHANNEL_DATA</c> or <c>SSH_MSG_CHANNEL_EXTENDED_DATA</c> command that triggered
	///                 the resolution
	/// </param>
	/// <returns>
	/// The <see cref="IChannelStreamWriter"/> to use - Note: if the return value is not a
	///                 <see cref="IChannel"/> then it will be closed when the stream is closed
	/// </returns>
	IChannelStreamWriter ResolveChannelStreamWriter(IChannel channel, byte cmd);
}

public sealed class ChannelStreamWriterResolverLambda(System.Func<IChannel, byte, IChannelStreamWriter> body) : IChannelStreamWriterResolver {
	public IChannelStreamWriter ResolveChannelStreamWriter(IChannel a0, byte a1) {
		return body(a0, a1);
	}
}
