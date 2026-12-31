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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IReservedSessionMessagesHandler = SshdSharp.Common.Session.IReservedSessionMessagesHandler;
using ISession = SshdSharp.Common.Session.ISession;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>
/// Delegates the main interface methods to specific ones after having decoded each message buffer
/// </summary>
public class ReservedSessionMessagesHandlerAdapter : AbstractLoggingBean, IReservedSessionMessagesHandler {
	[Sharpen.JavaName("DEFAULT")] public static readonly ReservedSessionMessagesHandlerAdapter Default = new ReservedSessionMessagesHandlerAdapter();

	public ReservedSessionMessagesHandlerAdapter() {
	}

	public virtual IIoWriteFuture SendIdentification(ISession session, string version, List<string> extraLines) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendIdentification({}) version={} linesCount={}", session, version, GenericUtils.Size(extraLines));
		}
		if (log.IsTraceEnabled() && GenericUtils.IsNotEmpty(extraLines)) {
			foreach (string line in extraLines) {
				log.Trace("sendIdentification({}) {}", session, line);
			}
		}
		return null;
	}

	public virtual void HandleIgnoreMessage(ISession session, Buffer buffer) {
		HandleIgnoreMessage(session, buffer.GetBytes(), buffer);
	}

	public virtual void HandleIgnoreMessage(ISession session, byte[] data, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleIgnoreMessage({}) SSH_MSG_IGNORE", session);
		}
		if (log.IsTraceEnabled()) {
			log.Trace("handleIgnoreMessage({}) data: {}", session, BufferUtils.ToHex(data));
		}
	}

	public virtual void HandleDebugMessage(ISession session, Buffer buffer) {
		HandleDebugMessage(session, buffer.GetBoolean(), buffer.GetString(), buffer.GetString(), buffer);
	}

	public virtual void HandleDebugMessage(ISession session, bool display, string msg, string lang, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleDebugMessage({}) SSH_MSG_DEBUG (display={}) [lang={}] '{}'", session, display, lang, msg);
		}
	}

	public virtual bool HandleUnimplementedMessage(ISession session, int cmd, Buffer buffer) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			if (cmd == (sbyte)SshConstants.SshMsgUnimplemented) {
				long seqNo = buffer.GetUInt();
				log.Debug("handleUnimplementedMessage({}) SSH_MSG_UNIMPLEMENTED - seqNo={}", session, seqNo);
			}
			else {
				log.Debug("handleUnimplementedMessage({}): {}", session, SshConstants.GetCommandMessageName(cmd));
			}
		}
		return false;
	}
}
