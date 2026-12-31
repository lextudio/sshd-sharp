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
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientExtension = SshdSharp.Sftp.Client.Extensions.ISftpClientExtension;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpException = SshdSharp.Sftp.Common.SftpException;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SftpResponse = SshdSharp.Sftp.Client.Impl.SftpResponse;
using SftpStatus = SshdSharp.Sftp.Client.Impl.SftpStatus;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractSftpClientExtension : AbstractLoggingBean, ISftpClientExtension, IRawSftpClient {
	private readonly string name;

	private readonly ISftpClient client;

	private readonly IRawSftpClient raw;

	private readonly bool supported;

	protected internal AbstractSftpClientExtension(string name, ISftpClient client, IRawSftpClient raw, Collection<string> extras) : this(name, client, raw, GenericUtils.IsNotEmpty(extras) && extras.Contains(name)) {
	}

	protected internal AbstractSftpClientExtension(string name, ISftpClient client, IRawSftpClient raw, Map<string, byte[]> extensions) : this(name, client, raw, MapEntryUtils.IsNotEmpty(extensions) && extensions.ContainsKey(name)) {
	}

	protected internal AbstractSftpClientExtension(string name, ISftpClient client, IRawSftpClient raw, bool supported) {
		this.name = ValidateUtils.CheckNotNullAndNotEmpty(name, "No extension name");
		this.client = Objects.RequireNonNull<ISftpClient>(client, "No client instance");
		this.raw = Objects.RequireNonNull<IRawSftpClient>(raw, "No raw access");
		this.supported = supported;
	}

	public string Name => name;

	public ISftpClient Client => client;

	protected internal virtual void SendAndCheckExtendedCommandStatus(Buffer buffer) {
		int reqId = SendExtendedCommand(buffer);
		if (log.IsDebugEnabled()) {
			log.Debug("sendAndCheckExtendedCommandStatus({}) id={}", Name, reqId);
		}
		CheckStatus(Receive(reqId));
	}

	protected internal virtual int SendExtendedCommand(Buffer buffer) {
		return Send(SftpConstants.SshFxpExtended, buffer);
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

	public bool IsSupported => supported;

	protected internal virtual void CheckStatus(Buffer buffer) {
		if (CheckExtendedReplyBuffer(buffer) != null) {
			throw new StreamCorruptedException("Unexpected extended reply received");
		}
	}

	/// <param name="buffer">The <see cref="Buffer"/></param>
	/// <param name="target">
	/// A target path <c>String</c> or <see cref="ISftpClient.Handle"/> or <c>byte[]</c> to be
	///                                       encoded in the buffer
	/// </param>
	/// <returns>The updated buffer</returns>
	/// <exception cref="System.NotSupportedException">If target is not one of the above supported types</exception>
	public virtual Buffer PutTarget(Buffer buffer, object target) {
		if (target is CharSequence) {
			buffer.PutString(target.ToString());
		}
		else if (target is byte[]) {
			buffer.PutBytes((byte[])target);
		}
		else if (target is ISftpClient.Handle) {
			buffer.PutBytes(((ISftpClient.Handle)target).Identifier);
		}
		else {
			throw new System.NotSupportedException("Unknown target type: " + target);
		}
		return buffer;
	}

	/// <param name="target">
	/// A target path <c>String</c> or <see cref="ISftpClient.Handle"/> or <c>byte[]</c> to be encoded in the buffer
	/// </param>
	/// <returns>A <see cref="Buffer"/> with the extension name set</returns>
	/// <seealso cref="AbstractSftpClientExtension.GetCommandBuffer"/>
	protected internal virtual Buffer GetCommandBuffer(object target) {
		return GetCommandBuffer(target, 0);
	}

	/// <param name="target">
	/// A target path <c>String</c> or <see cref="ISftpClient.Handle"/> or <c>byte[]</c> to be encoded in the buffer
	/// </param>
	/// <param name="extraSize">Extra size - beyond the path/handle to be allocated</param>
	/// <returns>A <see cref="Buffer"/> with the extension name set</returns>
	/// <seealso cref="AbstractSftpClientExtension.GetCommandBuffer"/>
	protected internal virtual Buffer GetCommandBuffer(object target, int extraSize) {
		if (target is CharSequence) {
			return GetCommandBuffer(Integer.BYTES + ((CharSequence)target).Length() + extraSize);
		}
		else if (target is byte[]) {
			return GetCommandBuffer(Integer.BYTES + ((byte[])target).Length + extraSize);
		}
		else if (target is ISftpClient.Handle) {
			return GetCommandBuffer(Integer.BYTES + ((ISftpClient.Handle)target).Length() + extraSize);
		}
		else {
			return GetCommandBuffer(extraSize);
		}
	}

	/// <param name="extraSize">Extra size - besides the extension name</param>
	/// <returns>A <see cref="Buffer"/> with the extension name set</returns>
	protected internal virtual Buffer GetCommandBuffer(int extraSize) {
		string opcode = Name;
		Buffer buffer = new ByteArrayBuffer(Integer.BYTES + GenericUtils.Length(Strings.Chars(opcode)) + extraSize + Byte.SIZE, false);
		buffer.PutString(opcode);
		return buffer;
	}

	/// <param name="buffer">The <see cref="Buffer"/> to check</param>
	/// <returns>
	/// The <see cref="Buffer"/> if this is an <see cref="SftpConstants.SshFxpExtendedReply"/>, or
	///                     <c>null</c> if this is a <see cref="SftpConstants.SshFxpStatus"/> carrying an
	///                     <see cref="SftpConstants.SshFxOk"/> result
	/// </returns>
	/// <exception cref="System.IO.IOException">
	/// If a non-<see cref="SftpConstants.SshFxOk"/> result or not a
	///                     <see cref="SftpConstants.SshFxpExtendedReply"/> buffer
	/// </exception>
	protected internal virtual Buffer CheckExtendedReplyBuffer(Buffer buffer) {
		SftpResponse response = SftpResponse.Parse(SftpConstants.SshFxpExtended, buffer);
		switch (response.Type) {
		case SftpConstants.SshFxpExtendedReply:
			return response.Buffer;
		case SftpConstants.SshFxpStatus:
			SftpStatus status = SftpStatus.Parse(response);
			if (log.IsDebugEnabled()) {
				log.Debug("checkExtendedReplyBuffer({})[id={}] - status: {}", Name, response.Id, status);
			}
			if (!status.IsOk) {
				ThrowStatusException(response.Id, status);
			}
			return null;
		default:
			throw new SshException("Unexpected SFTP packet received: type=" + SftpConstants.GetCommandMessageName(response.Type) + ", id=" + response.Id + ", length=" + response.Length);
		}
	}

	protected internal virtual void ThrowStatusException(int id, SftpStatus status) {
		throw new SftpException(status.StatusCode, status.Message);
	}
}
