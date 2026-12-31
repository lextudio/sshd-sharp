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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IChannel = SshdSharp.Common.Channel.IChannel;
using PtyMode = SshdSharp.Common.Channel.PtyMode;

/// <summary>
/// Interface providing access to the environment map and allowing the registration of listeners for certain signals.
/// </summary>
/// <seealso cref="Signal"/>
[Sharpen.JavaName("Environment")]
public interface IEnvironment {
	/// <summary>Key for the user environment variable</summary>
	[Sharpen.JavaName("ENV_USER")] public const string EnvUser = "USER";

	/// <summary>
	/// Key for the lines environment variable. Specifies the number of lines visible on the client side.
	/// <see cref="IEnvironment.EnvLines"/> and <see cref="IEnvironment.EnvColumns"/> make up the console screen size.
	/// </summary>
	[Sharpen.JavaName("ENV_LINES")] public const string EnvLines = "LINES";

	/// <summary>
	/// Key for the columns environment variable. Specifies the number of columns visible on the client side.
	/// <see cref="IEnvironment.EnvLines"/> and <see cref="IEnvironment.EnvColumns"/> make up the console screen size.
	/// </summary>
	[Sharpen.JavaName("ENV_COLUMNS")] public const string EnvColumns = "COLUMNS";

	/// <summary>
	/// Key for the term environment variable. Describes the terminal or terminal emulation which is in use.
	/// </summary>
	[Sharpen.JavaName("ENV_TERM")] public const string EnvTerm = "TERM";

	/// <summary>Retrieve the environment map</summary>
	/// <value>the environment <c>Map</c> - never <c>null</c></value>
	Map<string, string> Env { get; }

	/// <summary>Retrieve the PTY modes settings</summary>
	/// <value>the <c>Map</c> of <see cref="PtyMode"/>s - never <c>null</c></value>
	Map<PtyMode, int?> PtyModes { get; }

	/// <summary>Add a qualified listener for the specific signals</summary>
	/// <param name="listener">the <see cref="ISignalListener"/> to register</param>
	/// <param name="signals">
	/// The (never <c>null</c>/empty) <see cref="global::SshdSharp.Server.Signal"/>s the listener is interested in
	/// </param>
	void AddSignalListener(ISignalListener listener, params global::SshdSharp.Server.Signal[] signals) {
		AddSignalListener(listener, GenericUtils.Of<global::SshdSharp.Server.Signal>(signals));
	}

	/// <summary>Add a global listener for all signals</summary>
	/// <param name="listener">the <see cref="ISignalListener"/> to register</param>
	void AddSignalListener(ISignalListener listener) {
		AddSignalListener(listener, global::SshdSharp.Server.Signal.Signals);
	}

	/// <summary>Add a qualified listener for the specific signals</summary>
	/// <param name="listener">the <see cref="ISignalListener"/> to register</param>
	/// <param name="signals">the <see cref="global::SshdSharp.Server.Signal"/>s the listener is interested in</param>
	void AddSignalListener(ISignalListener listener, Collection<global::SshdSharp.Server.Signal> signals);

	/// <summary>Remove a previously registered listener for all the signals it was registered</summary>
	/// <param name="listener">the <see cref="ISignalListener"/> to remove</param>
	void RemoveSignalListener(ISignalListener listener);

	/// <summary>Raised where <see cref="AddSignalListener"/> would tell a listener.</summary>
	event System.Action<IChannel, global::SshdSharp.Server.Signal> Signal {
		add => Sharpen.Events.Add(this, "Signal", value, () => {
			var listener = new ISignalListener.Handlers { WhenSignal = value };
			AddSignalListener(listener);
			return () => RemoveSignalListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "Signal", value);
	}
}
