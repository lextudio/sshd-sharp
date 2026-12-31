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
using ISession = SshdSharp.Common.Session.ISession;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// A handler for the &quot;hostkeys-00@openssh.com&quot; request - for now, only reads the presented host key. One can
/// override the <see cref="OpenSshHostKeysHandler.HandleHostKeys"/> methods in order to do something with the
/// keys
/// </summary>
/// <seealso href="https://github.com/openssh/openssh-portable/blob/master/PROTOCOL"/>
public class OpenSshHostKeysHandler : AbstractOpenSshHostKeysHandler {
	[Sharpen.JavaName("REQUEST")] public const string Request = "hostkeys-00@openssh.com";

	[Sharpen.JavaName("INSTANCE")] public static readonly OpenSshHostKeysHandler Instance = new OpenSshHostKeysHandler();

	public OpenSshHostKeysHandler() : base(Request) {
		IgnoreInvalidKeys = true;
	}

	public OpenSshHostKeysHandler(global::SshdSharp.Common.Util.Buffer.Keys.IBufferPublicKeyParser<PublicKey> parser) : base(Request, parser) {
		IgnoreInvalidKeys = true;
	}

	protected internal override global::SshdSharp.Common.Channel.IRequestHandler.Result HandleHostKeys<T0_>(ISession session, Collection<T0_> keys, bool wantReply, Buffer buffer) {
		// according to the spec, no reply should be required
		ValidateUtils.CheckTrue(!wantReply, "Unexpected reply required for the host keys of %s", session);
		if (log.IsDebugEnabled()) {
			log.Debug("handleHostKeys({})[want-reply={}] received {} keys", session, wantReply, GenericUtils.Size(keys));
		}
		return global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied;
	}
}
