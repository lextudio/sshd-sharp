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
using IClientSession = SshdSharp.Client.Session.IClientSession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractUserAuth : AbstractLoggingBean, IUserAuth {
	private readonly string name;

	private IClientSession clientSession;

	private string service;

	private bool cancellable;

	protected internal AbstractUserAuth(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name");
	}

	public virtual IClientSession ClientSession => clientSession;

	public virtual IClientSession Session => ClientSession;

	public string Name => name;

	public virtual string Service => service;

	public virtual bool IsCancellable => cancellable;

	/// <summary>Sets whether the authentication protocol is currently cancellable.</summary>
	/// <param name="cancellable"><c>true</c> if the protocol may be canceled in its current state; <c>false</c> if not</param>
	protected internal virtual void SetCancellable(bool cancellable) {
		this.cancellable = cancellable;
	}

	public virtual void Init(IClientSession session, string service) {
		this.clientSession = Objects.RequireNonNull<IClientSession>(session, "No client session");
		this.service = ValidateUtils.CheckNotNullAndNotEmpty(service, "No service");
	}

	public virtual bool Process(Buffer buffer) {
		IClientSession session = ClientSession;
		string service = Service;
		if (buffer == null) {
			return SendAuthDataRequest(session, service);
		}
		else {
			return ProcessAuthDataRequest(session, service, buffer);
		}
	}

	protected internal abstract bool SendAuthDataRequest(IClientSession session, string service);

	protected internal abstract bool ProcessAuthDataRequest(IClientSession session, string service, Buffer buffer);

	public virtual void Destroy() {
		if (log.IsDebugEnabled()) {
			log.Debug("destroy({})[{}]", ClientSession, Service);
		}
	}

	public override string ToString() {
		return Name + ": " + Session + "[" + Service + "]";
	}
}
