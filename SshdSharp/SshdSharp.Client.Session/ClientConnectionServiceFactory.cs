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
namespace SshdSharp.Client.Session;

using Sharpen;
using AbstractConnectionServiceFactory = SshdSharp.Common.Session.AbstractConnectionServiceFactory;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using Service = SshdSharp.Common.Service;
using ServiceFactory = SshdSharp.Common.ServiceFactory;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClientConnectionServiceFactory : AbstractConnectionServiceFactory, ServiceFactory {
	internal sealed class ClientConnectionServiceFactory_1 : ClientConnectionServiceFactory {
		internal ClientConnectionServiceFactory_1() {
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

	public static readonly ClientConnectionServiceFactory INSTANCE = new ClientConnectionServiceFactory_1();

	public ClientConnectionServiceFactory() {
	}

	public virtual string GetName() {
		return "ssh-connection";
	}

	public virtual Service Create(Session session) {
		AbstractClientSession abstractSession = ValidateUtils.CheckInstanceOf<AbstractClientSession>(session, typeof(AbstractClientSession), "Not a client session: %s", session);
		ClientConnectionService service = new ClientConnectionService(abstractSession);
		service.AddPortForwardingEventListenerManager(this);
		return service;
	}
}
