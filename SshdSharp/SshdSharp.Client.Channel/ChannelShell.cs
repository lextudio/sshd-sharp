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
using Channel = SshdSharp.Common.Channel.Channel;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using PtyChannelConfigurationHolder = SshdSharp.Common.Channel.PtyChannelConfigurationHolder;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * Client channel to open a remote shell
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelShell : PtyCapableChannelSession {
	public ChannelShell(PtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(true, configHolder, env) {
	}

	protected internal override void DoOpen() {
		DoOpenPty();
		if (log.IsDebugEnabled()) {
			log.Debug("doOpen({}) send SSH_MSG_CHANNEL_REQUEST shell", this);
		}
		Session session = GetSession();
		bool wantReply = CoreModuleProperties.REQUEST_SHELL_REPLY.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, Integer.SIZE);
		buffer.PutUInt(GetRecipient());
		buffer.PutString(Channel.CHANNEL_SHELL);
		buffer.PutBoolean(wantReply);
		AddPendingRequest(Channel.CHANNEL_SHELL, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		Date pending = RemovePendingRequest(Channel.CHANNEL_SHELL);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) pending={}", this, pending);
		}
	}

	public override void HandleFailure() {
		Date pending = RemovePendingRequest(Channel.CHANNEL_SHELL);
		if (pending != null) {
			log.Warn("handleFailure({}) pending={}", this, pending);
			Close(true);
		}
	}
}
