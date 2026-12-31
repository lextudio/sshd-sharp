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
namespace SshdSharp.Server;

using Sharpen;
using IChannel = SshdSharp.Common.Channel.IChannel;
using ISshdEventListener = SshdSharp.Common.Util.ISshdEventListener;

/// <summary>Define a listener to receive signals</summary>
[Sharpen.JavaName("SignalListener")]
public interface ISignalListener : ISshdEventListener {
	/// <param name="channel">The <see cref="IChannel"/> through which the signal was received</param>
	/// <param name="signal">The received <see cref="global::SshdSharp.Server.Signal"/></param>
	void Signal(IChannel channel, global::SshdSharp.Server.Signal signal);

	public static L ValidateListener<L>(L listener) where L : ISignalListener {
		return ISshdEventListener.ValidateListener<L>(listener, (typeof(ISignalListener)).GetSimpleName());
	}

	/// <summary>A listener that calls what it is given.</summary>
	public sealed class Handlers : ISignalListener {
		public System.Action<IChannel, global::SshdSharp.Server.Signal> WhenSignal { get; set; }
		public void Signal(IChannel a0, global::SshdSharp.Server.Signal a1) => WhenSignal?.Invoke(a0, a1);
	}
}

public sealed class SignalListenerLambda(System.Action<IChannel, Signal> body) : ISignalListener {
	public void Signal(IChannel a0, Signal a1) {
		body(a0, a1);
	}
}
