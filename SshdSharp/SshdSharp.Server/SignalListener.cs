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
using SshdEventListener = SshdSharp.Common.Util.SshdEventListener;

/// <summary>Define a listener to receive signals</summary>
public interface SignalListener : SshdEventListener {
	/// <param name="channel">
	/// The <see cref="global::SshdSharp.Common.Channel.Channel"/> through which the signal was received
	/// </param>
	/// <param name="signal">The received <see cref="global::SshdSharp.Server.Signal"/></param>
	void Signal(global::SshdSharp.Common.Channel.Channel channel, global::SshdSharp.Server.Signal signal);

	public static L ValidateListener<L>(L listener) where L : SignalListener {
		return SshdEventListener.ValidateListener<L>(listener, (typeof(SignalListener)).GetSimpleName());
	}
}

public sealed class SignalListenerLambda(System.Action<global::SshdSharp.Common.Channel.Channel, Signal> body) : SignalListener {
	public void Signal(global::SshdSharp.Common.Channel.Channel a0, Signal a1) {
		body(a0, a1);
	}
}
