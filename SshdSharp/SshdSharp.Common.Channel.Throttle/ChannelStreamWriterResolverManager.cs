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

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("ChannelStreamWriterResolverManager")]
public interface IChannelStreamWriterResolverManager : IChannelStreamWriterResolver {
	IChannelStreamWriterResolver ChannelStreamWriterResolver { get; set; }

	IChannelStreamWriterResolver ResolveChannelStreamWriterResolver() {
		return ChannelStreamWriterResolver;
	}

	IChannelStreamWriter ResolveChannelStreamWriter(IChannel channel, byte cmd) {
		IChannelStreamWriterResolver resolver = ResolveChannelStreamWriterResolver();
		IChannelStreamWriterResolver actual = (resolver == null) ? IChannelStreamWriterResolver.None : resolver;
		return actual.ResolveChannelStreamWriter(channel, cmd);
	}

	IChannelStreamWriter IChannelStreamWriterResolver.ResolveChannelStreamWriter(IChannel a0, byte a1) {
		return ResolveChannelStreamWriter(a0, a1);
	}
}
