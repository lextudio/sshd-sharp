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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using ISession = SshdSharp.Common.Session.ISession;
using IUnknownChannelReferenceHandler = SshdSharp.Common.Session.IUnknownChannelReferenceHandler;
using SshConstants = SshdSharp.Common.SshConstants;

public class DefaultUnknownChannelReferenceHandler : AbstractLoggingBean, IUnknownChannelReferenceHandler {
	[Sharpen.JavaName("INSTANCE")] public static readonly DefaultUnknownChannelReferenceHandler Instance = new DefaultUnknownChannelReferenceHandler();

	public DefaultUnknownChannelReferenceHandler() {
	}

	public virtual IChannel HandleUnknownChannelCommand(IConnectionService service, byte cmd, long channelId, Buffer buffer) {
		ISession session = service.Session;
		// Use DEBUG level to avoid log overflow due to invalid messages flood
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleUnknownChannelCommand({}) received {} command for unknown channel: {}", session, SshConstants.GetCommandMessageName((sbyte)cmd), channelId);
		}
		bool wantReply = false;
		switch (cmd) {
		case SshConstants.SshMsgChannelRequest:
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
		case SshConstants.SshMsgChannelData:
		case SshConstants.SshMsgChannelExtendedData:
			wantReply = CoreModuleProperties.SendReplyForChannelData.GetRequired(session).Value;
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

	protected internal virtual IIoWriteFuture SendFailureResponse(IConnectionService service, byte cmd, long channelId) {
		ISession session = service.Session;
		// Use DEBUG level to avoid log overflow due to invalid messages flood
		if (log.IsDebugEnabled()) {
			log.Debug("sendFailureResponse({}) send SSH_MSG_CHANNEL_FAILURE for {} command on unknown channel: {}", session, SshConstants.GetCommandMessageName((sbyte)cmd), channelId);
		}
		Buffer rsp = session.CreateBuffer(SshConstants.SshMsgChannelFailure, Integer.BYTES);
		rsp.PutUInt(channelId);
		return session.WritePacket(rsp);
	}
}
