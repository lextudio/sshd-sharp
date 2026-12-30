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
namespace SshdSharp.Client.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CloseableExecutorService = SshdSharp.Common.Util.Threads.CloseableExecutorService;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Client side channel session
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelSession : AsyncCapableClientChannel {
	protected internal CloseableExecutorService pumperService;

	protected internal Future<object> pumper;

	private readonly Map<string, object> env = new LinkedHashMap<string, object>();

	public ChannelSession() : base("session", true) {
	}

	protected internal override global::SshdSharp.Common.Channel.RequestHandler.Result HandleInternalRequest(string req, bool wantReply, Buffer buffer) {
		switch (req) {
		case "xon-xoff":
			return HandleXonXoff(buffer, wantReply);
		default:
			return base.HandleInternalRequest(req, wantReply, buffer);
		}
	}

	// see RFC4254 section 6.8
	protected internal virtual global::SshdSharp.Common.Channel.RequestHandler.Result HandleXonXoff(Buffer buffer, bool wantReply) {
		bool clientCanDo = buffer.GetBoolean();
		if (log.IsDebugEnabled()) {
			log.Debug("handleXonXoff({})[want-reply={}] client-can-do={}", this, wantReply, clientCanDo);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
	}

	/*
	 * @param  key   The (never {@code null}) key (Note: may be empty...)
	 * @param  value The value to set - if {@code null} then the pre-existing value for the key (if any) is
	 *               <U>removed</U>.
	 * @return       The replaced/removed previous value - {@code null} if no previous value set for the key.
	 */
	public virtual object SetEnv(string key, object value) {
		ValidateUtils.CheckNotNull<string>(key, "No key provided");
		if (value == null) {
			return env.Remove(key);
		}
		else {
			return env.Put(key, value);
		}
	}

	protected internal virtual void SendEnvVariables(Session session) {
		if (MapEntryUtils.Size(env) > 0) {
			if (log.IsDebugEnabled()) {
				log.Debug("Sending env variables ({}) Send SSH_MSG_CHANNEL_REQUEST env: {}", this, env);
			}
			// Cannot use forEach because of the IOException being thrown by writePacket
			foreach (Map.Entry<string, object> entry in env.EntrySet()) {
				string key = entry.GetKey();
				object value = entry.GetValue();
				string str = Objects.ToString(value);
				Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, key.Length + GenericUtils.Length(Strings.Chars(str)) + Integer.SIZE);
				buffer.PutInt(GetRecipient());
				buffer.PutString("env");
				buffer.PutBoolean(false);
				// want-reply
				buffer.PutString(key);
				buffer.PutString(str);
				WritePacket(buffer);
			}
		}
	}
}
