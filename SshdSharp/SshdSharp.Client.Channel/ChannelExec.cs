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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Client channel to run a remote command</summary>
public class ChannelExec : PtyCapableChannelSession {
	private readonly string command;

	private readonly byte[] cmdBytes;

	public ChannelExec(string command, IPtyChannelConfigurationHolder configHolder, Map<string, object> env) : this(command, StandardCharsets.UTF_8, configHolder, env) {
	}

	public ChannelExec(string command, Charset charset, IPtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(false, configHolder, env) {
		this.command = ValidateUtils.CheckNotNullAndNotEmpty(command, "Command may not be null/empty");
		this.cmdBytes = this.command.GetBytes(charset);
	}

	public ChannelExec(byte[] command, IPtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(false, configHolder, env) {
		this.cmdBytes = ValidateUtils.CheckNotNullAndNotEmpty(command, "Command may not be null/empty");
		// UTF-8 is likely to be incorrect; if someone uses this constructor, it is likely that the command contains
		// some mixed encoding using different character sets. But the value is used only for logging.
		this.command = Strings.New(command, StandardCharsets.UTF_8);
	}

	protected internal override void DoOpen() {
		DoOpenPty();
		if (log.IsDebugEnabled()) {
			log.Debug("doOpen({}) send SSH_MSG_CHANNEL_REQUEST exec command={}", this, command);
		}
		ISession session = Session;
		bool wantReply = CoreModuleProperties.RequestExecReply.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SshMsgChannelRequest, cmdBytes.Length + Integer.SIZE);
		buffer.PutUInt(Recipient);
		buffer.PutString(IChannel.ChannelExec);
		buffer.PutBoolean(wantReply);
		buffer.PutBytes(cmdBytes);
		AddPendingRequest(IChannel.ChannelExec, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		Date pending = RemovePendingRequest(IChannel.ChannelExec);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) pending={}, command={}", this, pending, command);
		}
	}

	public override void HandleFailure() {
		Date pending = RemovePendingRequest(IChannel.ChannelExec);
		if (pending != null) {
			log.Warn("handleFailure({}) pending since={}, command={}", this, pending, command);
			Close(true);
		}
	}
}
