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
namespace SshdSharp.Common.Channel;

using Sharpen;

public interface ChannelListenerManager {
	/// <summary>Add a channel listener</summary>
	/// <param name="listener">The <see cref="ChannelListener"/> to add - not <c>null</c></param>
	void AddChannelListener(ChannelListener listener);

	/// <summary>Remove a channel listener</summary>
	/// <param name="listener">The <see cref="ChannelListener"/> to remove</param>
	void RemoveChannelListener(ChannelListener listener);

	/// <summary>
	/// A (never <c>null</c> proxy <see cref="ChannelListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </summary>
	/// <value>
	/// A (never <c>null</c> proxy <see cref="ChannelListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </value>
	ChannelListener ChannelListenerProxy { get; }
}
