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
namespace SshdSharp.Server.X11;

using Sharpen;
using ICloseable = SshdSharp.Common.ICloseable;
using IIoHandler = SshdSharp.Common.Io.IIoHandler;

[Sharpen.JavaName("X11ForwardSupport")]
public interface IX11ForwardSupport : ICloseable, IIoHandler {
	/// <summary>Key for the user DISPLAY variable</summary>
	[Sharpen.JavaName("ENV_DISPLAY")] public const string EnvDisplay = "DISPLAY";

	/// <summary>&quot;xauth&quot; command name</summary>
	[Sharpen.JavaName("XAUTH_COMMAND")] public static readonly string XauthCommand = JavaSystem.GetProperty("sshd.XAUTH_COMMAND", "xauth");

	string CreateDisplay(bool singleConnection, string authenticationProtocol, string authenticationCookie, int screen);
}
