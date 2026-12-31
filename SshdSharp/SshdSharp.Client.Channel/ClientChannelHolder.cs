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
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelHolder = SshdSharp.Common.Channel.IChannelHolder;

/// <summary>TODO Add javadoc</summary>
[Sharpen.JavaName("ClientChannelHolder")]
public interface IClientChannelHolder : IChannelHolder {
	IChannel Channel => ClientChannel;

	/// <summary>The underlying <see cref="IClientChannel"/> used</summary>
	/// <value>The underlying <see cref="IClientChannel"/> used</value>
	IClientChannel ClientChannel { get; }

	IChannel IChannelHolder.Channel => Channel;
}

public sealed class ClientChannelHolderLambda(System.Func<IClientChannel> body) : IClientChannelHolder {
	public IClientChannel ClientChannel => body();
}
