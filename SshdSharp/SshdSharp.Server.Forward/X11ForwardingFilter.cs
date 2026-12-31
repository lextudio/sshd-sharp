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
namespace SshdSharp.Server.Forward;

using Sharpen;
using ISession = SshdSharp.Common.Session.ISession;

[Sharpen.JavaName("X11ForwardingFilter")]
public interface IX11ForwardingFilter {
	// According to https://www.freebsd.org/cgi/man.cgi?query=sshd_config&sektion=5
	[Sharpen.JavaName("DEFAULT")] public static readonly IX11ForwardingFilter Default = new X11ForwardingFilterLambda((session, request) => false);

	/// <summary>Determine if the session may arrange for X11 forwarding.</summary>
	/// <param name="session">The <see cref="ISession"/> requesting permission to forward X11 connections.</param>
	/// <param name="requestType">The request type string that triggered this call</param>
	/// <returns>true if the X11 forwarding is permitted, false if denied.</returns>
	/// <remarks>
	/// This server process will open a new listen socket locally and export the address in the environment so X11
	/// clients can be tunneled to the user's X11 display server.
	/// </remarks>
	bool CanForwardX11(ISession session, string requestType);

	public static IX11ForwardingFilter Of(bool enabled) {
		return new X11ForwardingFilterLambda((session, request) => enabled);
	}
}

public sealed class X11ForwardingFilterLambda(System.Func<ISession, string, bool> body) : IX11ForwardingFilter {
	public bool CanForwardX11(ISession a0, string a1) {
		return body(a0, a1);
	}
}
