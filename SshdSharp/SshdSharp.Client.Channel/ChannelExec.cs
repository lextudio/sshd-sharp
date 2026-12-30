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
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Client channel to run a remote command
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelExec : PtyCapableChannelSession {
	private readonly string command;

	private readonly byte[] cmdBytes;

	public ChannelExec(string command, PtyChannelConfigurationHolder configHolder, Map<string, object> env) : this(command, StandardCharsets.UTF_8, configHolder, env) {
	}

	public ChannelExec(string command, Charset charset, PtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(false, configHolder, env) {
		this.command = ValidateUtils.CheckNotNullAndNotEmpty(command, "Command may not be null/empty");
		this.cmdBytes = this.command.GetBytes(charset);
	}

	public ChannelExec(byte[] command, PtyChannelConfigurationHolder configHolder, Map<string, object> env) : base(false, configHolder, env) {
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
		Session session = GetSession();
		bool wantReply = CoreModuleProperties.REQUEST_EXEC_REPLY.GetRequired(this).Value;
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, cmdBytes.Length + Integer.SIZE);
		buffer.PutUInt(GetRecipient());
		buffer.PutString(Channel.CHANNEL_EXEC);
		buffer.PutBoolean(wantReply);
		buffer.PutBytes(cmdBytes);
		AddPendingRequest(Channel.CHANNEL_EXEC, wantReply);
		WritePacket(buffer);
		base.DoOpen();
	}

	public override void HandleSuccess() {
		Date pending = RemovePendingRequest(Channel.CHANNEL_EXEC);
		if (log.IsDebugEnabled()) {
			log.Debug("handleSuccess({}) pending={}, command={}", this, pending, command);
		}
	}

	public override void HandleFailure() {
		Date pending = RemovePendingRequest(Channel.CHANNEL_EXEC);
		if (pending != null) {
			log.Warn("handleFailure({}) pending since={}, command={}", this, pending, command);
			Close(true);
		}
	}
}
