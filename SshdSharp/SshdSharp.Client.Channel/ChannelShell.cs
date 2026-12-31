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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IPtyChannelConfigurationHolder = SshdSharp.Common.Channel.IPtyChannelConfigurationHolder;
using ISession = SshdSharp.Common.Session.ISession;
using SshConstants = SshdSharp.Common.SshConstants;

/// <summary>Client channel to open a remote shell</summary>
public class ChannelShell : PtyCapableChannelSession {
	public ChannelShell(IPtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(true, configHolder, env) {
	}

	protected internal override void DoOpen() {
		DoOpenPty();
		if (log.IsDebugEnabled()) {
			log.Debug("doOpen({}) send SSH_MSG_CHANNEL_REQUEST shell", this);
		}
		ISession session = Session;
		bool wantReply = CoreModuleProperties.RequestShellReply.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelRequest, Integer.SIZE);
		buffer.PutUInt(Recipient);
		buffer.PutString(IChannel.ChannelShell);
		buffer.PutBoolean(wantReply);
		AddPendingRequest(IChannel.ChannelShell, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		Date pending = RemovePendingRequest(IChannel.ChannelShell);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) pending={}", this, pending);
		}
	}

	public override void HandleFailure() {
		Date pending = RemovePendingRequest(IChannel.ChannelShell);
		if (pending != null) {
			log.Warn("handleFailure({}) pending={}", this, pending);
			Close(true);
		}
	}
}
