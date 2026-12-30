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
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Client channel to run a subsystem
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelSubsystem : ChannelSession {
	private readonly string subsystem;

	/*
	 * @param subsystem The subsystem name for the channel - never {@code null} or empty
	 */
	public ChannelSubsystem(string subsystem) {
		this.subsystem = ValidateUtils.CheckNotNullAndNotEmpty(subsystem, "Subsystem may not be null/empty");
	}

	/*
	 * The subsystem name
	 *
	 * @return The subsystem name for the channel - never {@code null} or empty
	 */
	public string GetSubsystem() {
		return subsystem;
	}

	protected internal override void DoOpen() {
		string systemName = GetSubsystem();
		if (log.IsDebugEnabled()) {
			log.Debug("doOpen({}) SSH_MSG_CHANNEL_REQUEST subsystem={}", this, systemName);
		}
		Session session = GetSession();
		SendEnvVariables(session);
		bool wantReply = CoreModuleProperties.REQUEST_SUBSYSTEM_REPLY.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, Channel.CHANNEL_SUBSYSTEM.Length + systemName.Length + Integer.SIZE);
		buffer.PutUInt(GetRecipient());
		buffer.PutString(Channel.CHANNEL_SUBSYSTEM);
		buffer.PutBoolean(wantReply);
		buffer.PutString(systemName);
		AddPendingRequest(Channel.CHANNEL_SUBSYSTEM, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		string systemName = GetSubsystem();
		Date pending = RemovePendingRequest(Channel.CHANNEL_SUBSYSTEM);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) subsystem={}, pending since={}", this, systemName, pending);
		}
	}

	public override void HandleFailure() {
		string systemName = GetSubsystem();
		Date pending = RemovePendingRequest(Channel.CHANNEL_SUBSYSTEM);
		if (pending != null) {
			log.Warn("handleFailure({}) subsystem={}, pending since={}", this, systemName, pending);
			Close(true);
		}
	}

	public virtual void OnClose(Runnable run) {
		closeFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((future) => run.Run()));
	}

	public override string ToString() {
		return base.ToString() + "[" + GetSubsystem() + "]";
	}
}
