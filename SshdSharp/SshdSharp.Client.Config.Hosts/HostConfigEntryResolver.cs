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
namespace SshdSharp.Client.Config.Hosts;

using Sharpen;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;

[Sharpen.JavaName("HostConfigEntryResolver")]
public interface IHostConfigEntryResolver {
	internal sealed class HostConfigEntryResolver_1 : IHostConfigEntryResolver {
		internal HostConfigEntryResolver_1() {
		}

		public HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, IAttributeRepository context) {
			return null;
		}

		public override string ToString() {
			return "EMPTY";
		}
	}

	/// <summary>
	/// An &quot;empty&quot; implementation that does not resolve any entry - i.e., uses the original entry as-is
	/// </summary>
	[Sharpen.JavaName("EMPTY")] public static readonly IHostConfigEntryResolver Empty = new HostConfigEntryResolver_1();

	/// <summary>
	/// Invoked when creating a new client session in order to allow for overriding of the original parameters
	/// </summary>
	/// <param name="host">The requested host - never <c>null</c>/empty</param>
	/// <param name="port">The requested port</param>
	/// <param name="localAddress">Optional binding endpoint for the local peer</param>
	/// <param name="username">The requested username</param>
	/// <param name="proxyJump">The requested proxyJump</param>
	/// <param name="context">
	/// An optional &quot;context&quot; provided during the connection request (to be attached to
	///                      the established session if successfully connected)
	/// </param>
	/// <returns>
	/// A <see cref="HostConfigEntry"/> for the actual target - <c>null</c> if use original parameters.
	///                      Note: if any identity files are attached to the configuration then they must point to
	///                      existing locations. This means that any macros such as <c>~, %d, %h</c>, etc.
	///                      must be resolved prior to returning the value
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to resolve the configuration</exception>
	HostConfigEntry ResolveEffectiveHost(string host, int port, SocketAddress localAddress, string username, string proxyJump, IAttributeRepository context);
}

public sealed class HostConfigEntryResolverLambda(System.Func<string, int, SocketAddress, string, string, IAttributeRepository, HostConfigEntry> body) : IHostConfigEntryResolver {
	public HostConfigEntry ResolveEffectiveHost(string a0, int a1, SocketAddress a2, string a3, string a4, IAttributeRepository a5) {
		return body(a0, a1, a2, a3, a4, a5);
	}
}
