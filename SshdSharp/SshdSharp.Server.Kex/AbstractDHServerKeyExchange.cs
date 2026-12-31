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
namespace SshdSharp.Server.Kex;

using Sharpen;
using AbstractDHKeyExchange = SshdSharp.Common.Kex.Dh.AbstractDHKeyExchange;
using ServerSessionHolder = SshdSharp.Server.Session.ServerSessionHolder;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractDHServerKeyExchange : AbstractDHKeyExchange, ServerSessionHolder {
	protected internal AbstractDHServerKeyExchange(global::SshdSharp.Common.Session.Session s) : base(ValidateUtils.CheckInstanceOf<global::SshdSharp.Server.Session.ServerSession>(s, typeof(global::SshdSharp.Server.Session.ServerSession), "Using a client side KeyExchange on a server: %s", s)) {
	}

	public global::SshdSharp.Server.Session.ServerSession ServerSession => (global::SshdSharp.Server.Session.ServerSession)Session;
}
