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
namespace SshdSharp.Server.Auth;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractUserAuth : AbstractLoggingBean, UserAuth {
	private readonly string name;

	private global::SshdSharp.Server.Session.ServerSession session;

	private string service;

	private string username;

	protected internal AbstractUserAuth(string name) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No name");
	}

	public string Name => name;

	public virtual string Username => username;

	public virtual string Service => service;

	public virtual global::SshdSharp.Server.Session.ServerSession ServerSession => session;

	public virtual global::SshdSharp.Server.Session.ServerSession Session => ServerSession;

	public virtual bool? Auth(global::SshdSharp.Server.Session.ServerSession session, string username, string service, Buffer buffer) {
		this.session = Objects.RequireNonNull<global::SshdSharp.Server.Session.ServerSession>(session, "No server session");
		this.username = username;
		this.service = service;
		return DoAuth(buffer, true);
	}

	public virtual bool? Next(Buffer buffer) {
		return DoAuth(buffer, false);
	}

	public virtual void Destroy() {
		// ignored
	}

	public abstract bool? DoAuth(Buffer buffer, bool init);

	public override string ToString() {
		return Name + ": " + Session + "[" + Service + "]";
	}
}
