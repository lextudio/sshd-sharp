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
namespace SshdSharp.Common.Forward;

using Sharpen;
using ISession = SshdSharp.Common.Session.ISession;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>
/// Marker interface for classes that allow to add/remove port forwarding listeners. Note: if adding/removing
/// listeners while tunnels are being established and/or torn down there are no guarantees as to the order of the calls
/// to the recently added/removed listener's methods in the interim. The correct order is guaranteed only as of the
/// next tunnel after the listener has been added/removed.
/// </summary>
[Sharpen.JavaName("PortForwardingEventListenerManager")]
public interface IPortForwardingEventListenerManager {
	/// <summary>Add a port forwarding listener</summary>
	/// <param name="listener">The <see cref="IPortForwardingEventListener"/> to add - never <c>null</c></param>
	void AddPortForwardingEventListener(IPortForwardingEventListener listener);

	/// <summary>Remove a port forwarding listener</summary>
	/// <param name="listener">The <see cref="IPortForwardingEventListener"/> to remove - ignored if <c>null</c></param>
	void RemovePortForwardingEventListener(IPortForwardingEventListener listener);

	/// <summary>A proxy listener representing all the currently registered listener through this manager</summary>
	/// <value>A proxy listener representing all the currently registered listener through this manager</value>
	IPortForwardingEventListener PortForwardingEventListenerProxy { get; }

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> EstablishedDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishedDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> EstablishedExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishedExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress> EstablishingDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishingDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> EstablishingExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishingExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress> TearingDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TearingDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> TearingDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TearingDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, System.Exception> TornDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TornDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> TornDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TornDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownExplicitTunnel", value);
	}
}
