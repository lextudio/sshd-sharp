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
namespace SshdSharp.Client.Global;

using Sharpen;
using AbstractOpenSshHostKeysHandler = SshdSharp.Common.Global.AbstractOpenSshHostKeysHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using Session = SshdSharp.Common.Session.Session;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * A handler for the &quot;hostkeys-00@openssh.com&quot; request - for now, only reads the presented host key. One can
 * override the {@link #handleHostKeys(Session, Collection, boolean, Buffer)} methods in order to do something with the
 * keys
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    <a href="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL">OpenSSH protocol - section 2.5</a>
 */
public class OpenSshHostKeysHandler : AbstractOpenSshHostKeysHandler {
	public const string REQUEST = "hostkeys-00@openssh.com";

	public static readonly OpenSshHostKeysHandler INSTANCE = new OpenSshHostKeysHandler();

	public OpenSshHostKeysHandler() : base(REQUEST) {
		IsIgnoreInvalidKeys = true;
	}

	public OpenSshHostKeysHandler(global::SshdSharp.Common.Util.Buffer.Keys.BufferPublicKeyParser<PublicKey> parser) : base(REQUEST, parser) {
		IsIgnoreInvalidKeys = true;
	}

	protected internal override global::SshdSharp.Common.Channel.RequestHandler.Result HandleHostKeys<T0_>(Session session, Collection<T0_> keys, bool wantReply, Buffer buffer) {
		// according to the spec, no reply should be required
		ValidateUtils.CheckTrue(!wantReply, "Unexpected reply required for the host keys of %s", session);
		if (log.IsDebugEnabled()) {
			log.Debug("handleHostKeys({})[want-reply={}] received {} keys", session, wantReply, GenericUtils.Size(keys));
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Replied;
	}
}
