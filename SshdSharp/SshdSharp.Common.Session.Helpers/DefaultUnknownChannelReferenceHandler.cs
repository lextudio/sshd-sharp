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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Channel = SshdSharp.Common.Channel.Channel;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using UnknownChannelReferenceHandler = SshdSharp.Common.Session.UnknownChannelReferenceHandler;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultUnknownChannelReferenceHandler : AbstractLoggingBean, UnknownChannelReferenceHandler {
	public static readonly DefaultUnknownChannelReferenceHandler INSTANCE = new DefaultUnknownChannelReferenceHandler();

	public DefaultUnknownChannelReferenceHandler() {
	}

	public virtual Channel HandleUnknownChannelCommand(ConnectionService service, byte cmd, long channelId, Buffer buffer) {
		Session session = service.GetSession();
		// Use DEBUG level to avoid log overflow due to invalid messages flood
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleUnknownChannelCommand({}) received {} command for unknown channel: {}", session, SshConstants.GetCommandMessageName((sbyte)cmd), channelId);
		}
		bool wantReply = false;
		switch (cmd) {
		case SshConstants.SSH_MSG_CHANNEL_REQUEST:
			{
				/*
				 * From RFC 4252 - section 5.4:
				 *
				 * If the request is not recognized or is not supported for the channel, SSH_MSG_CHANNEL_FAILURE is
				 * returned
				 */
				string req = buffer.GetString();
				wantReply = buffer.GetBoolean();
				// Use DEBUG level to avoid log overflow due to invalid messages flood
				if (debugEnabled) {
					log.Debug("handleUnknownChannelCommand({}) Received SSH_MSG_CHANNEL_REQUEST={} (wantReply={}) for unknown channel: {}", session, req, wantReply, channelId);
				}
				break;
			}
		case SshConstants.SSH_MSG_CHANNEL_DATA:
		case SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA:
			wantReply = CoreModuleProperties.SEND_REPLY_FOR_CHANNEL_DATA.GetRequired(session).Value;
			// Use TRACE level to avoid log overflow due to invalid messages flood
			if (log.IsTraceEnabled()) {
				log.Trace("handleUnknownChannelCommand({}) received msg channel data (opcode={}) reply={}", session, cmd, wantReply);
			}
			break;
		default:
			break;
			// do nothing
		}
		if (wantReply) {
			SendFailureResponse(service, cmd, channelId);
		}
		return null;
	}

	protected internal virtual IoWriteFuture SendFailureResponse(ConnectionService service, byte cmd, long channelId) {
		Session session = service.GetSession();
		// Use DEBUG level to avoid log overflow due to invalid messages flood
		if (log.IsDebugEnabled()) {
			log.Debug("sendFailureResponse({}) send SSH_MSG_CHANNEL_FAILURE for {} command on unknown channel: {}", session, SshConstants.GetCommandMessageName((sbyte)cmd), channelId);
		}
		Buffer rsp = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_FAILURE, Integer.BYTES);
		rsp.PutUInt(channelId);
		return session.WritePacket(rsp);
	}
}
