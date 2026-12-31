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

[Sharpen.JavaName("ChannelListenerManager")]
public interface IChannelListenerManager {
	/// <summary>Add a channel listener</summary>
	/// <param name="listener">The <see cref="IChannelListener"/> to add - not <c>null</c></param>
	void AddChannelListener(IChannelListener listener);

	/// <summary>Remove a channel listener</summary>
	/// <param name="listener">The <see cref="IChannelListener"/> to remove</param>
	void RemoveChannelListener(IChannelListener listener);

	/// <summary>
	/// A (never <c>null</c> proxy <see cref="IChannelListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </summary>
	/// <value>
	/// A (never <c>null</c> proxy <see cref="IChannelListener"/> that represents all the currently registered
	///         listeners. Any method invocation on the proxy is replicated to the currently registered listeners
	/// </value>
	IChannelListener ChannelListenerProxy { get; }

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	event System.Action<IChannel, System.Exception> ChannelClosed {
		add => Sharpen.Events.Add(this, "ChannelClosed", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelClosed = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelClosed", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	event System.Action<IChannel> ChannelInitialized {
		add => Sharpen.Events.Add(this, "ChannelInitialized", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelInitialized = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelInitialized", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	event System.Action<IChannel, System.Exception> ChannelOpenFailure {
		add => Sharpen.Events.Add(this, "ChannelOpenFailure", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenFailure = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenFailure", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	event System.Action<IChannel> ChannelOpenSuccess {
		add => Sharpen.Events.Add(this, "ChannelOpenSuccess", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenSuccess = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenSuccess", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	event System.Action<IChannel, string> ChannelStateChanged {
		add => Sharpen.Events.Add(this, "ChannelStateChanged", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelStateChanged = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelStateChanged", value);
	}
}
