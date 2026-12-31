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
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using ISession = SshdSharp.Common.Session.ISession;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;

/// <summary>The default <see cref="IForwarderFactory"/> implementation.</summary>
public class DefaultForwarderFactory : IForwarderFactory, IPortForwardingEventListenerManager {
	internal sealed class DefaultForwarderFactory_1 : DefaultForwarderFactory {
		internal DefaultForwarderFactory_1() {
		}

		public override void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
			throw new System.NotSupportedException("addPortForwardingListener(" + listener + ") N/A on default instance");
		}

		public override void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
			throw new System.NotSupportedException("removePortForwardingEventListener(" + listener + ") N/A on default instance");
		}

		public override IPortForwardingEventListener PortForwardingEventListenerProxy => IPortForwardingEventListener.Empty;
	}

	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultForwarderFactory Instance = new DefaultForwarderFactory_1();

	private readonly Collection<IPortForwardingEventListener> listeners = new CopyOnWriteArraySet<IPortForwardingEventListener>();

	private readonly IPortForwardingEventListener listenerProxy;

	public DefaultForwarderFactory() {
		listenerProxy = EventListenerUtils.Tunnels(listeners);
	}

	public virtual IPortForwardingEventListener PortForwardingEventListenerProxy => listenerProxy;

	public virtual void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
		listeners.Add(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		listeners.Remove(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual IForwarder Create(IConnectionService service) {
		IForwarder forwarder = new DefaultForwarder(service);
		forwarder.AddPortForwardingEventListenerManager(this);
		return forwarder;
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> EstablishedDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishedDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> EstablishedExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishedExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> EstablishingDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishingDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> EstablishingExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishingExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> TearingDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TearingDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> TearingDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TearingDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, System.Exception> TornDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TornDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> TornDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TornDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownExplicitTunnel", value);
	}
}
