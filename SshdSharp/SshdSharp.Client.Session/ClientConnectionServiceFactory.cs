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
using IPortForwardingEventListener = SshdSharp.Common.Forward.IPortForwardingEventListener;
using IService = SshdSharp.Common.IService;
using IServiceFactory = SshdSharp.Common.IServiceFactory;
using ISession = SshdSharp.Common.Session.ISession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class ClientConnectionServiceFactory : AbstractConnectionServiceFactory, IServiceFactory {
	internal sealed class ClientConnectionServiceFactory_1 : ClientConnectionServiceFactory {
		internal ClientConnectionServiceFactory_1() {
		}

		public override void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
			throw new System.NotSupportedException("addPortForwardingListener(" + listener + ") N/A on default instance");
		}

		public override void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
			throw new System.NotSupportedException("removePortForwardingEventListener(" + listener + ") N/A on default instance");
		}

		public override IPortForwardingEventListener PortForwardingEventListenerProxy => IPortForwardingEventListener.Empty;
	}

	[Sharpen.JavaName("INSTANCE")] public static readonly ClientConnectionServiceFactory Instance = new ClientConnectionServiceFactory_1();

	public ClientConnectionServiceFactory() {
	}

	public virtual string Name => "ssh-connection";

	public virtual IService Create(ISession session) {
		AbstractClientSession abstractSession = ValidateUtils.CheckInstanceOf<AbstractClientSession>(session, typeof(AbstractClientSession), "Not a client session: %s", session);
		ClientConnectionService service = new ClientConnectionService(abstractSession);
		service.AddPortForwardingEventListenerManager(this);
		return service;
	}
}
