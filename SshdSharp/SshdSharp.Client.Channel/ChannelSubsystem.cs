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
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ISession = SshdSharp.Common.Session.ISession;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Client channel to run a subsystem</summary>
public class ChannelSubsystem : ChannelSession {
	private readonly string subsystem;

	/// <param name="subsystem">The subsystem name for the channel - never <c>null</c> or empty</param>
	public ChannelSubsystem(string subsystem) {
		this.subsystem = ValidateUtils.CheckNotNullAndNotEmpty(subsystem, "Subsystem may not be null/empty");
	}

	/// <summary>The subsystem name</summary>
	/// <value>The subsystem name for the channel - never <c>null</c> or empty</value>
	public string Subsystem => subsystem;

	protected internal override void DoOpen() {
		string systemName = Subsystem;
		if (log.IsDebugEnabled()) {
			log.Debug("doOpen({}) SSH_MSG_CHANNEL_REQUEST subsystem={}", this, systemName);
		}
		ISession session = Session;
		SendEnvVariables(session);
		bool wantReply = CoreModuleProperties.RequestSubsystemReply.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelRequest, IChannel.ChannelSubsystem.Length + systemName.Length + Integer.SIZE);
		buffer.PutUInt(Recipient);
		buffer.PutString(IChannel.ChannelSubsystem);
		buffer.PutBoolean(wantReply);
		buffer.PutString(systemName);
		AddPendingRequest(IChannel.ChannelSubsystem, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		string systemName = Subsystem;
		Date pending = RemovePendingRequest(IChannel.ChannelSubsystem);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) subsystem={}, pending since={}", this, systemName, pending);
		}
	}

	public override void HandleFailure() {
		string systemName = Subsystem;
		Date pending = RemovePendingRequest(IChannel.ChannelSubsystem);
		if (pending != null) {
			log.Warn("handleFailure({}) subsystem={}, pending since={}", this, systemName, pending);
			Close(true);
		}
	}

	public virtual void OnClose(Runnable run) {
		closeFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((future) => run.Run()));
	}

	public override string ToString() {
		return base.ToString() + "[" + Subsystem + "]";
	}
}
