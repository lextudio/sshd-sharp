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
namespace SshdSharp.Client.Auth;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ClientSession = SshdSharp.Client.Session.ClientSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractUserAuth : AbstractLoggingBean, UserAuth {
	private readonly string name;

	private ClientSession clientSession;

	private string service;

	private bool cancellable;

	protected internal AbstractUserAuth(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name");
	}

	public virtual ClientSession GetClientSession() {
		return clientSession;
	}

	public virtual ClientSession GetSession() {
		return GetClientSession();
	}

	public string GetName() {
		return name;
	}

	public virtual string GetService() {
		return service;
	}

	public virtual bool IsCancellable() {
		return cancellable;
	}

	/*
	 * Sets whether the authentication protocol is currently cancellable.
	 *
	 * @param cancellable {@code true} if the protocol may be canceled in its current state; {@code false} if not
	 */
	protected internal virtual void SetCancellable(bool cancellable) {
		this.cancellable = cancellable;
	}

	public virtual void Init(ClientSession session, string service) {
		this.clientSession = Objects.RequireNonNull<ClientSession>(session, "No client session");
		this.service = ValidateUtils.CheckNotNullAndNotEmpty(service, "No service");
	}

	public virtual bool Process(Buffer buffer) {
		ClientSession session = GetClientSession();
		string service = GetService();
		if (buffer == null) {
			return SendAuthDataRequest(session, service);
		}
		else {
			return ProcessAuthDataRequest(session, service, buffer);
		}
	}

	protected internal abstract bool SendAuthDataRequest(ClientSession session, string service);

	protected internal abstract bool ProcessAuthDataRequest(ClientSession session, string service, Buffer buffer);

	public virtual void Destroy() {
		if (log.IsDebugEnabled()) {
			log.Debug("destroy({})[{}]", GetClientSession(), GetService());
		}
	}

	public override string ToString() {
		return GetName() + ": " + GetSession() + "[" + GetService() + "]";
	}
}
