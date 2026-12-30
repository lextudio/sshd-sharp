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
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;

/*
 * The default {@link ForwarderFactory} implementation.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultForwarderFactory : ForwarderFactory, PortForwardingEventListenerManager {
	internal sealed class DefaultForwarderFactory_1 : DefaultForwarderFactory {
		internal DefaultForwarderFactory_1() {
		}

		public override void AddPortForwardingEventListener(PortForwardingEventListener listener) {
			throw new System.NotSupportedException("addPortForwardingListener(" + listener + ") N/A on default instance");
		}

		public override void RemovePortForwardingEventListener(PortForwardingEventListener listener) {
			throw new System.NotSupportedException("removePortForwardingEventListener(" + listener + ") N/A on default instance");
		}

		public override PortForwardingEventListener GetPortForwardingEventListenerProxy() {
			return PortForwardingEventListener.EMPTY;
		}
	}

	public static readonly DefaultForwarderFactory INSTANCE = new DefaultForwarderFactory_1();

	private readonly Collection<PortForwardingEventListener> listeners = new CopyOnWriteArraySet<PortForwardingEventListener>();

	private readonly PortForwardingEventListener listenerProxy;

	public DefaultForwarderFactory() {
		listenerProxy = EventListenerUtils.Tunnels(listeners);
	}

	public virtual PortForwardingEventListener GetPortForwardingEventListenerProxy() {
		return listenerProxy;
	}

	public virtual void AddPortForwardingEventListener(PortForwardingEventListener listener) {
		listeners.Add(PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener));
	}

	public virtual void RemovePortForwardingEventListener(PortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		listeners.Remove(PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener));
	}

	public virtual Forwarder Create(ConnectionService service) {
		Forwarder forwarder = new DefaultForwarder(service);
		forwarder.AddPortForwardingEventListenerManager(this);
		return forwarder;
	}
}
