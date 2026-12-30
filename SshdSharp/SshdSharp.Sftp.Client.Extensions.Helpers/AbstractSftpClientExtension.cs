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
namespace SshdSharp.Sftp.Client.Extensions.Helpers;

using Sharpen;
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpClientExtension = SshdSharp.Sftp.Client.Extensions.SftpClientExtension;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpException = SshdSharp.Sftp.Common.SftpException;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SftpResponse = SshdSharp.Sftp.Client.Impl.SftpResponse;
using SftpStatus = SshdSharp.Sftp.Client.Impl.SftpStatus;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSftpClientExtension : AbstractLoggingBean, SftpClientExtension, RawSftpClient {
	private readonly string name;

	private readonly SftpClient client;

	private readonly RawSftpClient raw;

	private readonly bool supported;

	protected internal AbstractSftpClientExtension(string name, SftpClient client, RawSftpClient raw, Collection<string> extras) : this(name, client, raw, GenericUtils.IsNotEmpty(extras) && extras.Contains(name)) {
	}

	protected internal AbstractSftpClientExtension(string name, SftpClient client, RawSftpClient raw, Map<string, byte[]> extensions) : this(name, client, raw, MapEntryUtils.IsNotEmpty(extensions) && extensions.ContainsKey(name)) {
	}

	protected internal AbstractSftpClientExtension(string name, SftpClient client, RawSftpClient raw, bool supported) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name");
		this.client = Objects.RequireNonNull<SftpClient>(client, "No client instance");
		this.raw = Objects.RequireNonNull<RawSftpClient>(raw, "No raw access");
		this.supported = supported;
	}

	public string GetName() {
		return name;
	}

	public SftpClient GetClient() {
		return client;
	}

	protected internal virtual void SendAndCheckExtendedCommandStatus(Buffer buffer) {
		int reqId = SendExtendedCommand(buffer);
		if (log.IsDebugEnabled()) {
			log.Debug("sendAndCheckExtendedCommandStatus({}) id={}", GetName(), reqId);
		}
		CheckStatus(Receive(reqId));
	}

	protected internal virtual int SendExtendedCommand(Buffer buffer) {
		return Send(SftpConstants.SSH_FXP_EXTENDED, buffer);
	}

	public virtual int Send(int cmd, Buffer buffer) {
		return raw.Send(cmd, buffer);
	}

	public virtual SftpMessage Write(int cmd, Buffer buffer) {
		return raw.Write(cmd, buffer);
	}

	public virtual Buffer Receive(int id) {
		return raw.Receive(id);
	}

	public virtual Buffer Receive(int id, long timeout) {
		return raw.Receive(id, timeout);
	}

	public virtual Buffer Receive(int id, Duration timeout) {
		return raw.Receive(id, timeout);
	}

	public bool IsSupported() {
		return supported;
	}

	protected internal virtual void CheckStatus(Buffer buffer) {
		if (CheckExtendedReplyBuffer(buffer) != null) {
			throw new StreamCorruptedException("Unexpected extended reply received");
		}
	}

	/*
	 * @param  buffer                        The {@link Buffer}
	 * @param  target                        A target path {@link String} or {@link Handle} or {@code byte[]} to be
	 *                                       encoded in the buffer
	 * @return                               The updated buffer
	 * @throws UnsupportedOperationException If target is not one of the above supported types
	 */
	public virtual Buffer PutTarget(Buffer buffer, object target) {
		if (target is CharSequence) {
			buffer.PutString(target.ToString());
		}
		else if (target is byte[]) {
			buffer.PutBytes((byte[])target);
		}
		else if (target is SftpClient.Handle) {
			buffer.PutBytes(((SftpClient.Handle)target).GetIdentifier());
		}
		else {
			throw new System.NotSupportedException("Unknown target type: " + target);
		}
		return buffer;
	}

	/*
	 * @param  target A target path {@link String} or {@link Handle} or {@code byte[]} to be encoded in the buffer
	 * @return        A {@link Buffer} with the extension name set
	 * @see           #getCommandBuffer(Object, int)
	 */
	protected internal virtual Buffer GetCommandBuffer(object target) {
		return GetCommandBuffer(target, 0);
	}

	/*
	 * @param  target    A target path {@link String} or {@link Handle} or {@code byte[]} to be encoded in the buffer
	 * @param  extraSize Extra size - beyond the path/handle to be allocated
	 * @return           A {@link Buffer} with the extension name set
	 * @see              #getCommandBuffer(int)
	 */
	protected internal virtual Buffer GetCommandBuffer(object target, int extraSize) {
		if (target is CharSequence) {
			return GetCommandBuffer(Integer.BYTES + ((CharSequence)target).Length() + extraSize);
		}
		else if (target is byte[]) {
			return GetCommandBuffer(Integer.BYTES + ((byte[])target).Length + extraSize);
		}
		else if (target is SftpClient.Handle) {
			return GetCommandBuffer(Integer.BYTES + ((SftpClient.Handle)target).Length() + extraSize);
		}
		else {
			return GetCommandBuffer(extraSize);
		}
	}

	/*
	 * @param  extraSize Extra size - besides the extension name
	 * @return           A {@link Buffer} with the extension name set
	 */
	protected internal virtual Buffer GetCommandBuffer(int extraSize) {
		string opcode = GetName();
		Buffer buffer = new ByteArrayBuffer(Integer.BYTES + GenericUtils.Length(Strings.Chars(opcode)) + extraSize + Byte.SIZE, false);
		buffer.PutString(opcode);
		return buffer;
	}

	/*
	 * @param  buffer      The {@link Buffer} to check
	 * @return             The {@link Buffer} if this is an {@link SftpConstants#SSH_FXP_EXTENDED_REPLY}, or
	 *                     {@code null} if this is a {@link SftpConstants#SSH_FXP_STATUS} carrying an
	 *                     {@link SftpConstants#SSH_FX_OK} result
	 * @throws IOException If a non-{@link SftpConstants#SSH_FX_OK} result or not a
	 *                     {@link SftpConstants#SSH_FXP_EXTENDED_REPLY} buffer
	 */
	protected internal virtual Buffer CheckExtendedReplyBuffer(Buffer buffer) {
		SftpResponse response = SftpResponse.Parse(SftpConstants.SSH_FXP_EXTENDED, buffer);
		switch (response.GetType()) {
		case SftpConstants.SSH_FXP_EXTENDED_REPLY:
			return response.GetBuffer();
		case SftpConstants.SSH_FXP_STATUS:
			SftpStatus status = SftpStatus.Parse(response);
			if (log.IsDebugEnabled()) {
				log.Debug("checkExtendedReplyBuffer({})[id={}] - status: {}", GetName(), response.GetId(), status);
			}
			if (!status.IsOk()) {
				ThrowStatusException(response.GetId(), status);
			}
			return null;
		default:
			throw new SshException("Unexpected SFTP packet received: type=" + SftpConstants.GetCommandMessageName(response.GetType()) + ", id=" + response.GetId() + ", length=" + response.GetLength());
		}
	}

	protected internal virtual void ThrowStatusException(int id, SftpStatus status) {
		throw new SftpException(status.GetStatusCode(), status.GetMessage());
	}
}
