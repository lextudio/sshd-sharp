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
using ISshdEventListener = SshdSharp.Common.Util.ISshdEventListener;

/// <summary>
/// Provides a simple listener for client / server channels being established or torn down. Note: for server-side
/// listeners, some of the established channels may be client - especially where connection proxy or forwarding is
/// concerned
/// </summary>
[Sharpen.JavaName("ChannelListener")]
public interface IChannelListener : ISshdEventListener {
	internal sealed class ChannelListener_1 : IChannelListener {
		internal ChannelListener_1() {
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	[Sharpen.JavaName("EMPTY")] public static readonly IChannelListener Empty = new ChannelListener_1();

	/// <summary>
	/// Called to inform about initial setup of a channel via the
	/// <see cref="IChannel.Init"/>
	/// method. Note: this method is guaranteed to be called before either of the
	/// <see cref="IChannelListener.ChannelOpenSuccess"/> or <see cref="IChannelListener.ChannelOpenFailure"/> will be called
	/// </summary>
	/// <param name="channel">The initialized <see cref="IChannel"/></param>
	void ChannelInitialized(IChannel channel) {
		// ignored
	}

	/// <summary>
	/// Called to inform about a channel being successfully opened for a session. Note: when the call is made, the
	/// channel is known to be open but nothing beyond that.
	/// </summary>
	/// <param name="channel">The newly opened <see cref="IChannel"/></param>
	void ChannelOpenSuccess(IChannel channel) {
		// ignored
	}

	/// <summary>Called to inform about the failure to open a channel</summary>
	/// <param name="channel">The failed <see cref="IChannel"/></param>
	/// <param name="reason">
	/// The <c>Throwable</c> reason - Note: if the <see cref="IChannelListener.ChannelOpenSuccess"/>
	///                notification throws an exception it will cause this method to be invoked
	/// </param>
	void ChannelOpenFailure(IChannel channel, System.Exception reason) {
		// ignored
	}

	/// <summary>
	/// Called to inform that the channel state may have changed - e.g., received EOF, window adjustment, etc..
	/// </summary>
	/// <param name="channel">The <see cref="IChannel"/> whose state has changed</param>
	/// <param name="hint">
	/// A &quot;hint&quot; as to the nature of the state change. it can be a request name or a
	///                <c>SSH_MSG_CHANNEL_XXX</c> command or the name of an exception class
	/// </param>
	void ChannelStateChanged(IChannel channel, string hint) {
		// ignored
	}

	/// <summary>
	/// Called to inform about a channel being closed. Note: when the call is made there are no guarantees about
	/// the channel's actual state except that it either has been already closed or may be in the process of being
	/// closed. Note: this method is guaranteed to be called regardless of whether
	/// <see cref="IChannelListener.ChannelOpenSuccess"/> or <see cref="IChannelListener.ChannelOpenFailure"/> have been called
	/// </summary>
	/// <param name="channel">The referenced <see cref="IChannel"/></param>
	/// <param name="reason">The reason why the channel is being closed - if <c>null</c> then normal closure</param>
	void ChannelClosed(IChannel channel, System.Exception reason) {
		// ignored
	}

	public static L ValidateListener<L>(L listener) where L : IChannelListener {
		return ISshdEventListener.ValidateListener<L>(listener, (typeof(IChannelListener)).GetSimpleName());
	}

	/// <summary>A listener that calls what it is given.</summary>
	public sealed class Handlers : IChannelListener {
		public System.Action<IChannel, System.Exception> WhenChannelClosed { get; set; }
		public void ChannelClosed(IChannel a0, System.Exception a1) => WhenChannelClosed?.Invoke(a0, a1);
		public System.Action<IChannel> WhenChannelInitialized { get; set; }
		public void ChannelInitialized(IChannel a0) => WhenChannelInitialized?.Invoke(a0);
		public System.Action<IChannel, System.Exception> WhenChannelOpenFailure { get; set; }
		public void ChannelOpenFailure(IChannel a0, System.Exception a1) => WhenChannelOpenFailure?.Invoke(a0, a1);
		public System.Action<IChannel> WhenChannelOpenSuccess { get; set; }
		public void ChannelOpenSuccess(IChannel a0) => WhenChannelOpenSuccess?.Invoke(a0);
		public System.Action<IChannel, string> WhenChannelStateChanged { get; set; }
		public void ChannelStateChanged(IChannel a0, string a1) => WhenChannelStateChanged?.Invoke(a0, a1);
	}
}
