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
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using PtyChannelConfiguration = SshdSharp.Common.Channel.PtyChannelConfiguration;
using PtyChannelConfigurationHolder = SshdSharp.Common.Channel.PtyChannelConfigurationHolder;
using PtyChannelConfigurationMutator = SshdSharp.Common.Channel.PtyChannelConfigurationMutator;
using PtyMode = SshdSharp.Common.Channel.PtyMode;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;

/*
 * <P>
 * Serves as the base channel session for executing remote commands - including a full shell. <B>Note:</B> all the
 * configuration changes via the various {@code setXXX} methods must be made <U>before</U> the channel is actually open.
 * If they are invoked afterwards then they have no effect (silently ignored).
 * </P>
 * <P>
 * A typical code snippet would be:
 * </P>
 *
 * <pre>
 * <code>
 * try (client = SshClient.setUpDefaultClient()) {
 *      client.start();
 *
 *      try (ClientSession s = client.connect(getCurrentTestName(), "localhost", port).verify(CONNECT_TIMEOUT).getSession()) {
 *          s.addPasswordIdentity(getCurrentTestName());
 *          s.auth().verify(AUTH_TIMEOUT);
 *
 *          try (ChannelExec shell = s.createExecChannel("my super duper command")) {
 *              shell.setEnv("var1", "val1");
 *              shell.setEnv("var2", "val2");
 *              ...etc...
 *
 *              shell.setPtyType(...);
 *              shell.setPtyLines(...);
 *              ...etc...
 *
 *              shell.open().verify(OPEN_TIMEOUT);
 *              shell.waitFor(ClientChannel.CLOSED, TimeUnit.SECONDS.toMillis(17L));    // can use zero for infinite wait
 *
 *              Integer status = shell.getExitStatus();
 *              if (status.intValue() != 0) {
 *                  ...error...
 *              }
 *          }
 *      } finally {
 *          client.stop();
 *      }
 * }
 * </code>
 * </pre>
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class PtyCapableChannelSession : ChannelSession, PtyChannelConfigurationMutator {
	private bool agentForwarding;

	private bool usePty;

	private readonly PtyChannelConfiguration config;

	public PtyCapableChannelSession(bool usePty, PtyChannelConfigurationHolder configHolder, Map<string, object> env) {
		this.usePty = usePty;
		this.config = PtyChannelConfigurationMutator.CopyConfiguration<PtyChannelConfiguration>(configHolder, new PtyChannelConfiguration());
		this.config.SetPtyType(ResolvePtyType(this.config));
		if (MapEntryUtils.IsNotEmpty(env)) {
			foreach (Map.Entry<string, object> ee in env.EntrySet()) {
				SetEnv(ee.GetKey(), ee.GetValue());
			}
		}
	}

	protected internal virtual string ResolvePtyType(PtyChannelConfigurationHolder configHolder) {
		string ptyType = configHolder.GetPtyType();
		if (GenericUtils.IsNotEmpty(Strings.Chars(ptyType))) {
			return ptyType;
		}
		ptyType = JavaSystem.Getenv("TERM");
		if (GenericUtils.IsNotEmpty(Strings.Chars(ptyType))) {
			return ptyType;
		}
		return PtyChannelConfigurationHolder.DUMMY_PTY_TYPE;
	}

	public virtual void SetupSensibleDefaultPty() {
		try {
			PtyChannelConfigurationMutator.SetupSensitiveDefaultPtyConfiguration<PtyCapableChannelSession>(this);
		}
		catch (System.Exception t) {
			Debug("setupSensibleDefaultPty({}) Failed ({}) to setup: {}", this, t.GetType().GetSimpleName(), t.Message, t);
		}
	}

	public virtual bool IsAgentForwarding() {
		return agentForwarding;
	}

	public virtual void SetAgentForwarding(bool agentForwarding) {
		this.agentForwarding = agentForwarding;
	}

	public virtual bool IsUsePty() {
		return usePty;
	}

	public virtual void SetUsePty(bool usePty) {
		this.usePty = usePty;
	}

	public virtual string GetPtyType() {
		return config.GetPtyType();
	}

	public virtual void SetPtyType(string ptyType) {
		config.SetPtyType(ptyType);
	}

	public virtual int GetPtyColumns() {
		return config.GetPtyColumns();
	}

	public virtual void SetPtyColumns(int ptyColumns) {
		config.SetPtyColumns(ptyColumns);
	}

	public virtual int GetPtyLines() {
		return config.GetPtyLines();
	}

	public virtual void SetPtyLines(int ptyLines) {
		config.SetPtyLines(ptyLines);
	}

	public virtual int GetPtyWidth() {
		return config.GetPtyWidth();
	}

	public virtual void SetPtyWidth(int ptyWidth) {
		config.SetPtyWidth(ptyWidth);
	}

	public virtual int GetPtyHeight() {
		return config.GetPtyHeight();
	}

	public virtual void SetPtyHeight(int ptyHeight) {
		config.SetPtyHeight(ptyHeight);
	}

	public virtual Map<PtyMode, int?> GetPtyModes() {
		return config.GetPtyModes();
	}

	public virtual void SetPtyModes(Map<PtyMode, int?> ptyModes) {
		config.SetPtyModes((ptyModes == null) ? Collections.EmptyMap<PtyMode, int?>() : ptyModes);
	}

	public virtual void SendWindowChange(int columns, int lines) {
		SendWindowChange(columns, lines, GetPtyHeight(), GetPtyWidth());
	}

	public virtual void SendWindowChange(int columns, int lines, int height, int width) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendWindowChange({}) cols={}, lines={}, height={}, width={}", this, columns, lines, height, width);
		}
		SetPtyColumns(columns);
		SetPtyLines(lines);
		SetPtyHeight(height);
		SetPtyWidth(width);
		Session session = GetSession();
		Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, Long.SIZE);
		buffer.PutUInt(GetRecipient());
		buffer.PutString("window-change");
		buffer.PutBoolean(false);
		// want-reply
		buffer.PutInt(GetPtyColumns());
		buffer.PutInt(GetPtyLines());
		buffer.PutInt(GetPtyHeight());
		buffer.PutInt(GetPtyWidth());
		WritePacket(buffer);
	}

	protected internal virtual void DoOpenPty() {
		Session session = GetSession();
		bool debugEnabled = log.IsDebugEnabled();
		if (agentForwarding) {
			if (debugEnabled) {
				log.Debug("doOpenPty({}) Send agent forwarding request", this);
			}
			string channelType = CoreModuleProperties.PROXY_AUTH_CHANNEL_TYPE.GetRequired(session);
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, Long.SIZE);
			buffer.PutInt(GetRecipient());
			buffer.PutString(channelType);
			buffer.PutBoolean(false);
			// want-reply
			WritePacket(buffer);
		}
		if (usePty) {
			if (debugEnabled) {
				log.Debug("doOpenPty({}) Send SSH_MSG_CHANNEL_REQUEST pty-req: {}", this, config);
			}
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, (sbyte)Byte.MAX_VALUE);
			buffer.PutInt(GetRecipient());
			buffer.PutString("pty-req");
			buffer.PutBoolean(false);
			// want-reply
			buffer.PutString(GetPtyType());
			buffer.PutInt(GetPtyColumns());
			buffer.PutInt(GetPtyLines());
			buffer.PutInt(GetPtyHeight());
			buffer.PutInt(GetPtyWidth());
			Map<PtyMode, int?> ptyModes = GetPtyModes();
			int numModes = MapEntryUtils.Size(ptyModes);
			Buffer modes = new ByteArrayBuffer(numModes * (1 + Integer.BYTES) + Long.SIZE, false);
			if (numModes > 0) {
				ptyModes.ForEach(new BiConsumerLambda<PtyMode, int?>((mode, value) => {
					modes.PutByte((byte)mode.ToInt());
					modes.PutUInt(value.LongValue());
				}));
			}
			modes.PutByte(PtyMode.TTY_OP_END);
			buffer.PutBytes(modes.GetCompactData());
			WritePacket(buffer);
		}
		SendEnvVariables(session);
	}
}
