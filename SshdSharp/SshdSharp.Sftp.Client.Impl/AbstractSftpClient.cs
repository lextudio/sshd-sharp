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
namespace SshdSharp.Sftp.Client.Impl;

using Sharpen;
using AbstractSubsystemClient = SshdSharp.Client.Subsystem.AbstractSubsystemClient;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BuiltinSftpClientExtensions = SshdSharp.Sftp.Client.Extensions.BuiltinSftpClientExtensions;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ClientChannelHolder = SshdSharp.Client.Channel.ClientChannelHolder;
using FactoryManager = SshdSharp.Common.FactoryManager;
using FullAccessSftpClient = SshdSharp.Sftp.Client.FullAccessSftpClient;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ParserUtils = SshdSharp.Sftp.Common.Extensions.ParserUtils;
using RawSftpClient = SshdSharp.Sftp.Client.RawSftpClient;
using SftpClient = SshdSharp.Sftp.Client.SftpClient;
using SftpClientExtension = SshdSharp.Sftp.Client.Extensions.SftpClientExtension;
using SftpClientExtensionFactory = SshdSharp.Sftp.Client.Extensions.SftpClientExtensionFactory;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpErrorDataHandler = SshdSharp.Sftp.Client.SftpErrorDataHandler;
using SftpException = SshdSharp.Sftp.Common.SftpException;
using SftpHelper = SshdSharp.Sftp.Common.SftpHelper;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractSftpClient : AbstractSubsystemClient, FullAccessSftpClient, SftpErrorDataHandler, ClientChannelHolder {
	public const int INIT_COMMAND_SIZE = Byte.BYTES + Integer.BYTES;

	/// <summary>
	/// Property that can be used on the <see cref="FactoryManager"/> to control the internal timeout
	/// used by the client to complete the buffer sending in <see cref="RawSftpClient.Send"/>.
	/// </summary>
	public static readonly global::SshdSharp.Common.Property<Duration> SFTP_CLIENT_CMD_TIMEOUT = global::SshdSharp.Common.Property.Duration("sftp-client-cmd-timeout", Duration.OfSeconds(30L));

	protected internal readonly SftpErrorDataHandler errorDataHandler;

	private readonly SftpClient.Attributes fileOpenAttributes = new SftpClient.Attributes();

	private readonly AtomicReference<Map<string, object>> parsedExtensionsHolder = new AtomicReference<Map<string, object>>(null);

	protected internal AbstractSftpClient(SftpErrorDataHandler delegateHandler) {
		errorDataHandler = (delegateHandler == null) ? SftpErrorDataHandler.EMPTY : delegateHandler;
		fileOpenAttributes.Type = SftpConstants.SSH_FILEXFER_TYPE_REGULAR;
	}

	public override string Name => SftpConstants.SFTP_SUBSYSTEM_NAME;

	public virtual global::SshdSharp.Common.Channel.Channel Channel => ClientChannel;

	public virtual E GetExtension<E>(System.Type extensionType) where E : SftpClientExtension {
		object instance = GetExtension(BuiltinSftpClientExtensions.FromType(extensionType));
		if (instance == null) {
			return default;
		}
		else {
			return ((E)extensionType.Cast(instance));
		}
	}

	public virtual SftpClientExtension GetExtension(SftpClientExtensionFactory factory) {
		if (factory == null) {
			return null;
		}
		Map<string, byte[]> extensions = ServerExtensions;
		Map<string, object> parsed = GetParsedServerExtensions(extensions);
		return factory.Create(this, this, extensions, parsed);
	}

	protected internal virtual Map<string, object> ParsedServerExtensions => GetParsedServerExtensions(ServerExtensions);

	protected internal virtual Map<string, object> GetParsedServerExtensions(Map<string, byte[]> extensions) {
		Map<string, object> parsed = parsedExtensionsHolder.Get();
		if (parsed == null) {
			parsed = ParserUtils.Parse(extensions);
			if (parsed == null) {
				parsed = Collections.EmptyMap<string, object>();
			}
			parsedExtensionsHolder.Set(parsed);
		}
		return parsed;
	}

	/// <param name="cmd">The command that was sent whose response contains the name to be decoded</param>
	/// <param name="buf">The <see cref="Buffer"/> containing the encoded name</param>
	/// <param name="nameIndex">
	/// The zero-based order of the requested names for the command - e.g.,
	///                   <list type="bullet">
	///                   <item><description>When listing a directory's contents each successive name will have an increasing index.
	///                   </description></item>
	///
	///                   <item><description>For SFTP version 3, when retrieving a single name, short name will have index=0 and the
	///                   long one index=1.</description></item>
	///                   </list>
	/// </param>
	/// <returns>The decoded referenced name</returns>
	protected internal virtual string GetReferencedName(int cmd, Buffer buf, int nameIndex) {
		Charset cs = NameDecodingCharset;
		return buf.GetString(cs);
	}

	/// <typeparam name="B">Type of <see cref="Buffer"/> being updated</typeparam>
	/// <param name="cmd">The command for which this name is being added</param>
	/// <param name="buf">The buffer instance to update</param>
	/// <param name="name">The name to place in the buffer</param>
	/// <param name="nameIndex">
	/// The zero-based order of the name for the specific command if more than one name required -
	///                   e.g., rename, link/symbolic link
	/// </param>
	/// <returns>The updated buffer</returns>
	protected internal virtual B PutReferencedName<B>(int cmd, B buf, string name, int nameIndex) where B : Buffer {
		Charset cs = NameDecodingCharset;
		buf.PutString(name, cs);
		return buf;
	}

	/// <summary>Perform an SFTP request and wait until the response has been received.</summary>
	/// <param name="cmd">the SFTP command code</param>
	/// <param name="request">a <see cref="Buffer"/> containing the request data</param>
	/// <returns>the <see cref="SftpResponse"/> for the request</returns>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	protected internal virtual SftpResponse Rpc(int cmd, Buffer request) {
		int reqId = Send(cmd, request);
		return Response(cmd, reqId);
	}

	/// <summary>Receives a response buffer, validates and returns it as a <see cref="SftpResponse"/>.</summary>
	/// <param name="cmd">the command of the request the response is for</param>
	/// <param name="requestId">the id of the request</param>
	/// <returns>the <see cref="SftpResponse"/></returns>
	/// <exception cref="System.IO.IOException">if the received buffer is malformed</exception>
	protected internal virtual SftpResponse Response(int cmd, int requestId) {
		SftpResponse result = SftpResponse.Parse(cmd, Receive(requestId));
		if (log.IsDebugEnabled()) {
			switch (result.Type) {
			case SftpConstants.SSH_FXP_STATUS:
				Buffer buffer = result.Buffer;
				if (buffer.Available() >= 4) {
					int rpos = buffer.Rpos();
					int status = buffer.GetInt();
					buffer.Rpos(rpos);
					if (status == SftpConstants.SSH_FX_OK && cmd == SftpConstants.SSH_FXP_WRITE) {
						// Only trace logging for data write if the status is OK
						if (log.IsTraceEnabled()) {
							log.Trace("response({}): received {}({}) for command {} (id={})", ClientChannel, SftpConstants.GetCommandMessageName(result.Type), SftpConstants.GetStatusName(status), SftpConstants.GetCommandMessageName(cmd), result.Id);
						}
					}
					else {
						log.Debug("response({}): received {}({}) for command {} (id={})", ClientChannel, SftpConstants.GetCommandMessageName(result.Type), SftpConstants.GetStatusName(status), SftpConstants.GetCommandMessageName(cmd), result.Id);
					}
				}
				break;
			case SftpConstants.SSH_FXP_DATA:
				if (log.IsTraceEnabled()) {
					log.Debug("response({}): received {} for command {} (id={})", ClientChannel, SftpConstants.GetCommandMessageName(result.Type), SftpConstants.GetCommandMessageName(cmd), result.Id);
				}
				break;
			default:
				log.Debug("response({}): received {} for command {} (id={})", ClientChannel, SftpConstants.GetCommandMessageName(result.Type), SftpConstants.GetCommandMessageName(cmd), result.Id);
				break;
			}
		}
		return result;
	}

	/// <summary>
	/// Sends the specified command, waits for the response and then invokes <see cref="AbstractSftpClient.CheckResponseStatus"/>
	/// </summary>
	/// <param name="cmd">The command to send</param>
	/// <param name="request">The request <see cref="Buffer"/></param>
	/// <exception cref="System.IO.IOException">If failed to send, receive or check the returned status</exception>
	/// <seealso cref="RawSftpClient.Send"/>
	/// <seealso cref="RawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckResponseStatus"/>
	protected internal virtual void CheckCommandStatus(int cmd, Buffer request) {
		CheckResponseStatus(Rpc(cmd, request));
	}

	/// <summary>
	/// Checks if the incoming response is an <c>SSH_FXP_STATUS</c> one, and if so whether the substatus is
	/// <c>SSH_FX_OK</c>.
	/// </summary>
	/// <param name="response">The received <see cref="SftpResponse"/></param>
	/// <exception cref="System.IO.IOException">If response does not carry a status or carries a bad status code</exception>
	/// <seealso cref="AbstractSftpClient.CheckResponseStatus"/>
	protected internal virtual void CheckResponseStatus(SftpResponse response) {
		if (response.Type == SftpConstants.SSH_FXP_STATUS) {
			CheckResponseStatus(response.Cmd, response.Id, SftpStatus.Parse(response));
		}
		else {
			System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_STATUS, response);
			if (err != null) {
				throw err;
			}
		}
	}

	/// <param name="cmd">The sent command opcode</param>
	/// <param name="id">The request id</param>
	/// <param name="status">The <see cref="SftpStatus"/></param>
	/// <exception cref="System.IO.IOException">if <c>!status.isOk()</c></exception>
	/// <seealso cref="AbstractSftpClient.ThrowStatusException"/>
	protected internal virtual void CheckResponseStatus(int cmd, int id, SftpStatus status) {
		if (!status.IsOk) {
			ThrowStatusException(cmd, id, status);
		}
	}

	protected internal virtual void ThrowStatusException(int cmd, int id, SftpStatus status) {
		if (log.IsDebugEnabled()) {
			log.Debug("throwStatusException({})[id={}] cmd={} status={}", ClientChannel, id, SftpConstants.GetCommandMessageName(cmd), status);
		}
		throw new SftpException(status.StatusCode, status.Message);
	}

	/// <param name="cmd">Command to be sent</param>
	/// <param name="request">The <see cref="Buffer"/> containing the request</param>
	/// <returns>The received handle identifier</returns>
	/// <exception cref="System.IO.IOException">If failed to send/receive or process the response</exception>
	/// <seealso cref="RawSftpClient.Send"/>
	/// <seealso cref="RawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckHandleResponse"/>
	protected internal virtual byte[] CheckHandle(int cmd, Buffer request) {
		return CheckHandleResponse(Rpc(cmd, request));
	}

	protected internal virtual byte[] CheckHandleResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SSH_FXP_HANDLE:
			return ValidateUtils.CheckNotNullAndNotEmpty(response.Buffer.GetBytes(), "Null/empty handle in buffer", GenericUtils.EMPTY_OBJECT_ARRAY);
		case SftpConstants.SSH_FXP_STATUS:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnexpectedHandlePacket(response);
		}
	}

	protected internal virtual byte[] HandleUnexpectedHandlePacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_HANDLE, response);
		if (err != null) {
			throw err;
		}
		throw new SshException("No handling for unexpected handle packet id=" + response.Id + ", type=" + SftpConstants.GetCommandMessageName(response.Type) + ", length=" + response.Length);
	}

	/// <param name="cmd">Command to be sent</param>
	/// <param name="request">Request <see cref="Buffer"/></param>
	/// <returns>The decoded response <c>Attributes</c></returns>
	/// <exception cref="System.IO.IOException">If failed to send/receive or process the response</exception>
	/// <seealso cref="RawSftpClient.Send"/>
	/// <seealso cref="RawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckAttributesResponse"/>
	protected internal virtual SftpClient.Attributes CheckAttributes(int cmd, Buffer request) {
		return CheckAttributesResponse(Rpc(cmd, request));
	}

	protected internal virtual SftpClient.Attributes CheckAttributesResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SSH_FXP_ATTRS:
			return ReadAttributes(response.Cmd, response.Buffer, new AtomicInteger(0));
		case SftpConstants.SSH_FXP_STATUS:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnexpectedAttributesPacket(response);
		}
	}

	protected internal virtual SftpClient.Attributes HandleUnexpectedAttributesPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_ATTRS, response);
		if (err != null) {
			throw err;
		}
		return null;
	}

	/// <param name="cmd">Command to be sent</param>
	/// <param name="request">The request <see cref="Buffer"/></param>
	/// <returns>The retrieved name</returns>
	/// <exception cref="System.IO.IOException">If failed to send/receive or process the response</exception>
	/// <seealso cref="RawSftpClient.Send"/>
	/// <seealso cref="RawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckOneNameResponse"/>
	protected internal virtual string CheckOneName(int cmd, Buffer request) {
		return CheckOneNameResponse(Rpc(cmd, request));
	}

	protected internal virtual string CheckOneNameResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SSH_FXP_NAME:
			Buffer buffer = response.Buffer;
			int cmd = response.Cmd;
			int len = buffer.GetInt();
			if (len != 1) {
				throw new SshException("SFTP error: received " + len + " names instead of 1");
			}
			AtomicInteger nameIndex = new AtomicInteger(0);
			string name = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
			string longName = null;
			int version = Version;
			if (version == SftpConstants.SFTP_V3) {
				longName = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
			}
			SftpClient.Attributes attrs = SftpHelper.Complete(ReadAttributes(cmd, buffer, nameIndex), longName);
			bool? indicator = SftpHelper.GetEndOfListIndicatorValue(buffer, version);
			// TODO decide what to do if not-null and not TRUE
			if (log.IsTraceEnabled()) {
				log.Trace("checkOneNameResponse({})[id={}] {} ({})[{}] eol={}: {}", ClientChannel, response.Id, SftpConstants.GetCommandMessageName(cmd), name, longName, indicator, attrs);
			}
			return name;
		case SftpConstants.SSH_FXP_STATUS:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnknownOneNamePacket(response);
		}
	}

	protected internal virtual string HandleUnknownOneNamePacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_NAME, response);
		if (err != null) {
			throw err;
		}
		return null;
	}

	protected internal virtual SftpClient.Attributes ReadAttributes(int cmd, Buffer buffer, AtomicInteger nameIndex) {
		SftpClient.Attributes attrs = new SftpClient.Attributes();
		int flags = buffer.GetInt();
		int version = Version;
		if (version == SftpConstants.SFTP_V3) {
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_SIZE) != 0) {
				attrs.SetSize(buffer.GetLong());
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_UIDGID) != 0) {
				attrs.Owner(buffer.GetInt(), buffer.GetInt());
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_PERMISSIONS) != 0) {
				int perms = buffer.GetInt();
				attrs.Permissions = perms;
				attrs.Type = SftpHelper.PermissionsToFileType(perms);
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_ACMODTIME) != 0) {
				attrs.SetAccessTime(SftpHelper.ReadTime(buffer, version, flags));
				attrs.SetModifyTime(SftpHelper.ReadTime(buffer, version, flags));
			}
		}
		else if (version >= SftpConstants.SFTP_V4) {
			ValidateUtils.CheckTrue((flags & SftpConstants.SSH_FILEXFER_ATTR_UIDGID) == 0, "SFTP v%d server sent invalid SSH_FXP_ATTRS flags 0x%X; flag 0x2 must not be set", version, flags);
			attrs.Type = buffer.GetUByte();
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_SIZE) != 0) {
				attrs.SetSize(buffer.GetLong());
			}
			if ((version >= SftpConstants.SFTP_V6) && ((flags & SftpConstants.SSH_FILEXFER_ATTR_ALLOCATION_SIZE) != 0)) {
				long allocSize = buffer.GetLong();
				// TODO handle allocation size
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_OWNERGROUP) != 0) {
				attrs.SetOwner(buffer.GetString());
				attrs.SetGroup(buffer.GetString());
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_PERMISSIONS) != 0) {
				attrs.Permissions = buffer.GetInt();
			}
			// update the permissions according to the type
			int perms = attrs.Permissions;
			perms |= SftpHelper.FileTypeToPermission(attrs.Type);
			attrs.Permissions = perms;
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_ACCESSTIME) != 0) {
				attrs.SetAccessTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_CREATETIME) != 0) {
				attrs.SetCreateTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_MODIFYTIME) != 0) {
				attrs.SetModifyTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((version >= SftpConstants.SFTP_V6) && (flags & SftpConstants.SSH_FILEXFER_ATTR_CTIME) != 0) {
				FileTime attrsChangedTime = SftpHelper.ReadTime(buffer, version, flags);
				// TODO the last time the file
				// attributes were changed
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_ACL) != 0) {
				attrs.SetAcl(SftpHelper.ReadACLs(buffer, version));
			}
			if ((flags & SftpConstants.SSH_FILEXFER_ATTR_BITS) != 0) {
				int bits = buffer.GetInt();
				int valid = unchecked((int)0xffffffff);
				if (version >= SftpConstants.SFTP_V6) {
					valid = buffer.GetInt();
				}
				// TODO: handle attrib bits
			}
			if (version >= SftpConstants.SFTP_V6) {
				if ((flags & SftpConstants.SSH_FILEXFER_ATTR_TEXT_HINT) != 0) {
					bool text = buffer.GetBoolean();
					// TODO: handle text
				}
				if ((flags & SftpConstants.SSH_FILEXFER_ATTR_MIME_TYPE) != 0) {
					string mimeType = buffer.GetString();
					// TODO: handle mime-type
				}
				if ((flags & SftpConstants.SSH_FILEXFER_ATTR_LINK_COUNT) != 0) {
					int nlink = buffer.GetInt();
					// TODO: handle link-count
				}
				if ((flags & SftpConstants.SSH_FILEXFER_ATTR_UNTRANSLATED_NAME) != 0) {
					string untranslated = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
					// TODO: handle untranslated name
				}
			}
		}
		else {
			throw new System.InvalidOperationException("readAttributes - unsupported version: " + version);
		}
		if ((flags & SftpConstants.SSH_FILEXFER_ATTR_EXTENDED) != 0) {
			attrs.SetExtensions(SftpHelper.ReadExtensions(buffer));
		}
		return attrs;
	}

	protected internal virtual B WriteAttributes<B>(int cmd, B buffer, SftpClient.Attributes attributes) where B : Buffer {
		return SftpHelper.WriteAttributes<B>(buffer, attributes, Version);
	}

	public virtual SftpClient.CloseableHandle Open(string path, Collection<SftpClient.OpenMode> options) {
		if (!IsOpen()) {
			throw new System.IO.IOException("open(" + path + ")[" + options + "] client is closed");
		}
		/*
		 * Be consistent with FileChannel#open - if no mode specified then READ is assumed
		 */
		if (GenericUtils.IsEmpty(options)) {
			options = EnumSet.Of<SftpClient.OpenMode>(SftpClient.OpenMode.Read);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_OPEN, buffer, path, 0);
		int version = Version;
		int mode = 0;
		if (version < SftpConstants.SFTP_V5) {
			foreach (SftpClient.OpenMode m in options) {
				switch (m.Ordinal()) {
				case 0 /* Read */:
					mode |= SftpConstants.SSH_FXF_READ;
					break;
				case 1 /* Write */:
					mode |= SftpConstants.SSH_FXF_WRITE;
					break;
				case 2 /* Append */:
					mode |= SftpConstants.SSH_FXF_APPEND;
					break;
				case 3 /* Create */:
					mode |= SftpConstants.SSH_FXF_CREAT;
					break;
				case 4 /* Truncate */:
					mode |= SftpConstants.SSH_FXF_TRUNC;
					break;
				case 5 /* Exclusive */:
					mode |= SftpConstants.SSH_FXF_EXCL;
					break;
				default:
					break;
					// do nothing
				}
			}
		}
		else {
			int access = 0;
			if (options.Contains(SftpClient.OpenMode.Read)) {
				access |= SftpConstants.ACE4_READ_DATA | SftpConstants.ACE4_READ_ATTRIBUTES;
			}
			if (options.Contains(SftpClient.OpenMode.Write)) {
				access |= SftpConstants.ACE4_WRITE_DATA | SftpConstants.ACE4_WRITE_ATTRIBUTES;
			}
			if (options.Contains(SftpClient.OpenMode.Append)) {
				access |= SftpConstants.ACE4_APPEND_DATA;
				mode |= SftpConstants.SSH_FXF_APPEND_DATA;
			}
			buffer.PutInt(access);
			if (options.Contains(SftpClient.OpenMode.Create) && options.Contains(SftpClient.OpenMode.Exclusive)) {
				mode |= SftpConstants.SSH_FXF_CREATE_NEW;
			}
			else if (options.Contains(SftpClient.OpenMode.Create) && options.Contains(SftpClient.OpenMode.Truncate)) {
				mode |= SftpConstants.SSH_FXF_CREATE_TRUNCATE;
			}
			else if (options.Contains(SftpClient.OpenMode.Create)) {
				mode |= SftpConstants.SSH_FXF_OPEN_OR_CREATE;
			}
			else if (options.Contains(SftpClient.OpenMode.Truncate)) {
				mode |= SftpConstants.SSH_FXF_TRUNCATE_EXISTING;
			}
			else {
				mode |= SftpConstants.SSH_FXF_OPEN_EXISTING;
			}
		}
		buffer.PutInt(mode);
		buffer = WriteAttributes<Buffer>(SftpConstants.SSH_FXP_OPEN, buffer, fileOpenAttributes);
		if (log.IsDebugEnabled()) {
			log.Debug("open({}): send SSH_FXP_OPEN {} mode={}", ClientChannel, path, Strings.Format("0x%04x", mode));
		}
		SftpClient.CloseableHandle handle = new DefaultCloseableHandle(this, path, CheckHandle(SftpConstants.SSH_FXP_OPEN, buffer));
		if (log.IsTraceEnabled()) {
			log.Trace("open({})[{}] options={}: {}", ClientChannel, path, options, handle);
		}
		return handle;
	}

	public virtual void Close(SftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("close(" + handle + ") client is closed");
		}
		if (log.IsTraceEnabled()) {
			log.Trace("close({}) {}", ClientChannel, handle);
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		if (log.IsDebugEnabled()) {
			log.Debug("open({})[{}]: send SSH_FXP_CLOSE", ClientChannel, handle);
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_CLOSE, buffer);
	}

	public virtual void Remove(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("remove(" + path + ") client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("remove({}) {}", ClientChannel, path);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_REMOVE, buffer, path, 0);
		CheckCommandStatus(SftpConstants.SSH_FXP_REMOVE, buffer);
	}

	public virtual void Rename(string oldPath, string newPath, Collection<SftpClient.CopyMode> options) {
		if (!IsOpen()) {
			throw new System.IO.IOException("rename(" + oldPath + " => " + newPath + ")[" + options + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("rename({}) {} => {}", ClientChannel, oldPath, newPath);
		}
		Buffer buffer = new ByteArrayBuffer(oldPath.Length + newPath.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_RENAME, buffer, oldPath, 0);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_RENAME, buffer, newPath, 1);
		int numOptions = GenericUtils.Size(options);
		int version = Version;
		if (version >= SftpConstants.SFTP_V5) {
			int opts = 0;
			if (numOptions > 0) {
				foreach (SftpClient.CopyMode opt in options) {
					switch (opt.Ordinal()) {
					case 0 /* Atomic */:
						opts |= SftpConstants.SSH_FXP_RENAME_ATOMIC;
						break;
					case 1 /* Overwrite */:
						opts |= SftpConstants.SSH_FXP_RENAME_OVERWRITE;
						break;
					default:
						break;
						// do nothing
					}
				}
			}
			buffer.PutInt(opts);
		}
		else if (numOptions > 0) {
			throw new System.NotSupportedException("rename(" + oldPath + " => " + newPath + ")" + " - copy options can not be used with this SFTP version: " + options);
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_RENAME, buffer);
	}

	public virtual int Read(SftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len, AtomicReference<bool?> eofSignalled) {
		if (!IsOpen()) {
			throw new System.IO.IOException("read(" + handle + "/" + fileOffset + ")[" + dstOffset + "/" + len + "] client is closed");
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(fileOffset);
		buffer.PutUInt(len);
		int reqId = Send(SftpConstants.SSH_FXP_READ, buffer);
		SftpAckData ack = new SftpAckData(reqId, fileOffset, len);
		SftpResponse response = Response(SftpConstants.SSH_FXP_READ, reqId);
		buffer = CheckDataResponse(ack, response, eofSignalled);
		if (buffer == null) {
			return -1;
			// EOF
		}
		if (buffer.Available() <= 0) {
			if (eofSignalled != null) {
				bool? eof = eofSignalled.Get();
				return (eof != null && eof.BooleanValue()) ? -1 : 0;
			}
			return 0;
		}
		int bytesRead = buffer.Available();
		buffer.GetRawBytes(dst, dstOffset, bytesRead);
		return bytesRead;
	}

	/// <summary>Processes a response to an SSH_FXP_READ request.</summary>
	/// <param name="ack">describing the SSH_FXP_READ request</param>
	/// <param name="response">SFTP response received</param>
	/// <param name="eofSignalled">if non-<c>null</c>, set to <c>true</c> if an EOF was received</param>
	/// <returns>
	/// a <see cref="Buffer"/> containing the data received (may be empty), or <c>null</c> if the
	///                      response was an SSH_FXP_EOF status
	/// </returns>
	/// <exception cref="System.IO.IOException">on errors</exception>
	protected internal virtual Buffer CheckDataResponse(SftpAckData ack, SftpResponse response, AtomicReference<bool?> eofSignalled) {
		if (eofSignalled != null) {
			eofSignalled.Set(null);
		}
		switch (response.Type) {
		case SftpConstants.SSH_FXP_DATA:
			Buffer buffer = response.Buffer;
			int dlen = buffer.GetInt();
			ValidateUtils.CheckTrue(dlen >= 0 && dlen <= buffer.Available(), "Invalid response data len: %d", dlen);
			if (dlen > ack.length) {
				// Server sent more data than we requested. According to the SFTP draft RFCs, a server must never do
				// this. The length we request is a maximum that the server must never exceed.
				buffer.Wpos(buffer.Rpos() + ack.length);
				bool dropExcessData = SftpModuleProperties.TOLERATE_EXCESS_DATA.GetRequired(ClientChannel).Value;
				if (dropExcessData) {
					log.Warn("checkDataResponse({}][id={}] {} offset={}, len={} SFTP protocol violation: server returned more data than requested, excess data dropped (requested len={})", ClientChannel, SftpConstants.GetCommandMessageName(response.Cmd), response.Id, ack.offset, dlen, ack.length);
				}
				else {
					throw new SshException("SFTP protocol violation: requested at most " + ack.length + " bytes but got " + dlen + " bytes");
				}
			}
			else {
				int rpos = buffer.Rpos();
				buffer.Rpos(rpos + dlen);
				bool? indicator = SftpHelper.GetEndOfFileIndicatorValue(buffer, Version);
				if (log.IsTraceEnabled()) {
					log.Trace("checkDataResponse({}][id={}] {} offset={}, len={}, EOF={}", ClientChannel, SftpConstants.GetCommandMessageName(response.Cmd), response.Id, ack.offset, dlen, indicator);
				}
				if (eofSignalled != null) {
					eofSignalled.Set(indicator);
				}
				buffer.Rpos(rpos);
				buffer.Wpos(buffer.Rpos() + dlen);
			}
			return buffer;
		case SftpConstants.SSH_FXP_STATUS:
			SftpStatus status = SftpStatus.Parse(response);
			if (status.StatusCode == SftpConstants.SSH_FX_EOF) {
				if (log.IsTraceEnabled()) {
					log.Trace("checkDataResponse({})[id={}] {} status: {}", ClientChannel, response.Id, SftpConstants.GetCommandMessageName(response.Cmd), status);
				}
				if (eofSignalled != null) {
					eofSignalled.Set(Boolean.TRUE);
				}
				return null;
			}
			CheckResponseStatus(SftpConstants.SSH_FXP_READ, response.Id, status);
			return new ByteArrayBuffer(new byte[0]);
		default:
			HandleUnknownDataPacket(response);
			return new ByteArrayBuffer(new byte[0]);
		}
	}

	protected internal virtual int HandleUnknownDataPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_DATA, response);
		if (err != null) {
			throw err;
		}
		return 0;
	}

	public virtual void ErrorData(byte[] buf, int start, int len) {
		/*
		 * The protocol does not specify how to handle such data but we are lenient and ignore it - similar to
		 * /dev/null
		 */
		if (errorDataHandler != null) {
			errorDataHandler.ErrorData(buf, start, len);
		}
	}

	public virtual void Write(SftpClient.Handle handle, long fileOffset, byte[] src, int srcOffset, int len) {
		// do some bounds checking first
		if ((fileOffset < 0L) || (srcOffset < 0) || (len < 0)) {
			throw new System.ArgumentException("write(" + handle + ") please ensure all parameters " + " are non-negative values: file-offset=" + fileOffset + ", src-offset=" + srcOffset + ", len=" + len);
		}
		if ((srcOffset + len) > src.Length) {
			throw new System.ArgumentException("write(" + handle + ")" + " cannot read bytes " + srcOffset + " to " + (srcOffset + len) + " when array is only of length " + src.Length);
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("write(" + handle + "/" + fileOffset + ")[" + srcOffset + "/" + len + "] client is closed");
		}
		bool traceEnabled = log.IsTraceEnabled();
		global::SshdSharp.Common.Channel.Channel clientChannel = ClientChannel;
		int chunkSize = SftpModuleProperties.WRITE_CHUNK_SIZE.GetRequired(clientChannel).Value;
		ValidateUtils.CheckState(chunkSize > ByteArrayBuffer.DEFAULT_SIZE, "Write chunk size too small: %d", chunkSize);
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		// NOTE: we don't want to filter out zero-length write requests
		int remLen = len;
		do {
			int writeSize = JavaMath.Min(remLen, chunkSize);
			Buffer buffer = new ByteArrayBuffer(id.Length + writeSize + Long.SIZE, false);
			buffer.PutBytes(id);
			buffer.PutLong(fileOffset);
			buffer.PutBytes(src, srcOffset, writeSize);
			if (traceEnabled) {
				log.Trace("write({}) handle={}, file-offset={}, buf-offset={}, writeSize={}, remLen={}", clientChannel, handle, fileOffset, srcOffset, writeSize, remLen - writeSize);
			}
			CheckCommandStatus(SftpConstants.SSH_FXP_WRITE, buffer);
			fileOffset += writeSize;
			srcOffset += writeSize;
			remLen -= writeSize;
		} while (remLen > 0);
	}

	public virtual void Mkdir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("mkdir(" + path + ") client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("mkdir({}): send SSH_FXP_MKDIR {}", ClientChannel, path);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_MKDIR, buffer, path, 0);
		buffer.PutUInt(0L);
		int version = Version;
		if (version != SftpConstants.SFTP_V3) {
			buffer.PutByte(unchecked((byte)(0)));
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_MKDIR, buffer);
	}

	public virtual void Rmdir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("rmdir(" + path + ") client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("rmdir({}): send SSH_FXP_RMDIR {}", ClientChannel, path);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_RMDIR, buffer, path, 0);
		CheckCommandStatus(SftpConstants.SSH_FXP_RMDIR, buffer);
	}

	public virtual SftpClient.CloseableHandle OpenDir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("openDir(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_OPENDIR, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("openDir({}): send SSH_FXP_OPENDIR {}", ClientChannel, path);
		}
		SftpClient.CloseableHandle handle = new DefaultCloseableHandle(this, path, CheckHandle(SftpConstants.SSH_FXP_OPENDIR, buffer));
		if (log.IsTraceEnabled()) {
			log.Trace("openDir({})[{}]: {}", ClientChannel, path, handle);
		}
		return handle;
	}

	public virtual List<SftpClient.DirEntry> ReadDir(SftpClient.Handle handle, AtomicReference<bool?> eolIndicator) {
		if (eolIndicator != null) {
			eolIndicator.Set(null);
			// assume unknown information
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("readDir(" + handle + ") client is closed");
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Byte.SIZE, false);
		buffer.PutBytes(id);
		if (log.IsDebugEnabled()) {
			log.Debug("readDir({})[{}]: send SSH_FXP_READDIR", ClientChannel, handle);
		}
		return CheckDirResponse(Rpc(SftpConstants.SSH_FXP_READDIR, buffer), eolIndicator);
	}

	protected internal virtual List<SftpClient.DirEntry> CheckDirResponse(SftpResponse response, AtomicReference<bool?> eolIndicator) {
		if (eolIndicator != null) {
			eolIndicator.Set(null);
			// assume unknown
		}
		bool traceEnabled = log.IsTraceEnabled();
		switch (response.Type) {
		case SftpConstants.SSH_FXP_NAME:
			global::SshdSharp.Client.Channel.ClientChannel channel = ClientChannel;
			Buffer buffer = response.Buffer;
			int cmd = response.Cmd;
			int count = buffer.GetInt();
			int version = Version;
			// Protect against malicious or corrupted packets
			if ((count < 0) || (count > SshConstants.SSH_REQUIRED_PAYLOAD_PACKET_LENGTH_SUPPORT)) {
				log.Error("checkDirResponse({})[id={}] illogical dir entries count: {}", channel, response.Id, count);
				throw new SshException("Illogical dir entries count: " + count);
			}
			bool debugEnabled = log.IsDebugEnabled();
			if (debugEnabled) {
				log.Debug("checkDirResponse({})[id={}] reading {} entries", channel, response.Id, count);
			}
			List<SftpClient.DirEntry> entries = new ArrayList<SftpClient.DirEntry>(count);
			AtomicInteger nameIndex = new AtomicInteger(0);
			for (int index = 1; index <= count; index++) {
				string name = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
				string longName = null;
				if (version == SftpConstants.SFTP_V3) {
					longName = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
				}
				SftpClient.Attributes attrs = SftpHelper.Complete(ReadAttributes(cmd, buffer, nameIndex), longName);
				if (traceEnabled) {
					log.Trace("checkDirResponse({})[id={}][{}/{}] ({})[{}]: {}", channel, response.Id, index, count, name, longName, attrs);
				}
				entries.Add(new SftpClient.DirEntry(name, longName, attrs));
			}
			bool? indicator = SftpHelper.GetEndOfListIndicatorValue(buffer, version);
			if (eolIndicator != null) {
				eolIndicator.Set(indicator);
			}
			if (debugEnabled) {
				log.Debug("checkDirResponse({})[id={}] read count={}, eol={}", channel, response.Id, entries.Size(), indicator);
			}
			return entries;
		case SftpConstants.SSH_FXP_STATUS:
			SftpStatus status = SftpStatus.Parse(response);
			if (status.StatusCode != SftpConstants.SSH_FX_EOF) {
				ThrowStatusException(response.Cmd, response.Id, status);
			}
			else if (traceEnabled) {
				log.Trace("checkDirResponse({})[id={}] - status: {}", ClientChannel, response.Id, status);
			}
			return null;
		default:
			return HandleUnknownDirListingPacket(response);
		}
	}

	protected internal virtual List<SftpClient.DirEntry> HandleUnknownDirListingPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_NAME, response);
		if (err != null) {
			throw err;
		}
		return Collections.EmptyList<SftpClient.DirEntry>();
	}

	/// <param name="expected">The expected packet type</param>
	/// <param name="response">The actual <see cref="SftpResponse"/> received</param>
	/// <returns>
	/// The exception to throw - if <c>null</c> then implementor assumed to handle the exception
	///                     internal. Otherwise, the exception is re-thrown
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to handle the exception internally</exception>
	protected internal virtual System.IO.IOException HandleUnexpectedPacket(int expected, SftpResponse response) {
		return new SshException("Unexpected SFTP packet received while awaiting " + SftpConstants.GetCommandMessageName(expected) + " response to " + SftpConstants.GetCommandMessageName(response.Cmd) + ": type=" + SftpConstants.GetCommandMessageName(response.Type) + ", id=" + response.Id + ", length=" + response.Length);
	}

	public virtual string CanonicalPath(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("canonicalPath(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_REALPATH, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("canonicalPath({}): send SSH_FXP_REALPATH {}", ClientChannel, path);
		}
		return CheckOneName(SftpConstants.SSH_FXP_REALPATH, buffer);
	}

	public virtual SftpClient.Attributes Stat(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("stat(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_STAT, buffer, path, 0);
		int version = Version;
		if (version >= SftpConstants.SFTP_V4) {
			buffer.PutInt(SftpConstants.SSH_FILEXFER_ATTR_ALL & ~SftpConstants.SSH_FILEXFER_ATTR_UIDGID);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_STAT {}", ClientChannel, path);
		}
		return CheckAttributes(SftpConstants.SSH_FXP_STAT, buffer);
	}

	public virtual SftpClient.Attributes Lstat(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("lstat(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_LSTAT, buffer, path, 0);
		int version = Version;
		if (version >= SftpConstants.SFTP_V4) {
			buffer.PutInt(SftpConstants.SSH_FILEXFER_ATTR_ALL & ~SftpConstants.SSH_FILEXFER_ATTR_UIDGID);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_LSTAT {}", ClientChannel, path);
		}
		return CheckAttributes(SftpConstants.SSH_FXP_LSTAT, buffer);
	}

	public virtual SftpClient.Attributes Stat(SftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("stat(" + handle + ") client is closed");
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Byte.SIZE, false);
		buffer.PutBytes(id);
		int version = Version;
		if (version >= SftpConstants.SFTP_V4) {
			buffer.PutInt(SftpConstants.SSH_FILEXFER_ATTR_ALL & ~SftpConstants.SSH_FILEXFER_ATTR_UIDGID);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_FSTAT {}", ClientChannel, handle);
		}
		return CheckAttributes(SftpConstants.SSH_FXP_FSTAT, buffer);
	}

	public virtual void SetStat(string path, SftpClient.Attributes attributes) {
		if (!IsOpen()) {
			throw new System.IO.IOException("setStat(" + path + ")[" + attributes + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({})[{}]: {}", ClientChannel, path, attributes);
		}
		Buffer buffer = new ByteArrayBuffer();
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_SETSTAT, buffer, path, 0);
		buffer = WriteAttributes<Buffer>(SftpConstants.SSH_FXP_SETSTAT, buffer, attributes);
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({}): send SSH_FXP_SETSTAT {}", ClientChannel, path);
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_SETSTAT, buffer);
	}

	public virtual void SetStat(SftpClient.Handle handle, SftpClient.Attributes attributes) {
		if (!IsOpen()) {
			throw new System.IO.IOException("setStat(" + handle + ")[" + attributes + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({})[{}]: {}", ClientChannel, handle, attributes);
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + (2 * Long.SIZE), false);
		buffer.PutBytes(id);
		buffer = WriteAttributes<Buffer>(SftpConstants.SSH_FXP_FSETSTAT, buffer, attributes);
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({}): send SSH_FXP_FSETSTAT {}", ClientChannel, handle);
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_FSETSTAT, buffer);
	}

	public virtual string ReadLink(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("readLink(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SSH_FXP_READLINK, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("readLink({}): send SSH_FXP_READLINK {}", ClientChannel, path);
		}
		return CheckOneName(SftpConstants.SSH_FXP_READLINK, buffer);
	}

	public virtual void Link(string linkPath, string targetPath, bool symbolic) {
		if (!IsOpen()) {
			throw new System.IO.IOException("link(" + linkPath + " => " + targetPath + ")[symbolic=" + Strings.Of(symbolic) + "] client is closed");
		}
		int version = Version;
		int cmd = version < SftpConstants.SFTP_V6 ? SftpConstants.SSH_FXP_SYMLINK : SftpConstants.SSH_FXP_LINK;
		if (log.IsDebugEnabled()) {
			log.Debug("link({})[symbolic={}] send {} {} => {}", ClientChannel, symbolic, SshConstants.GetCommandMessageName(cmd), linkPath, targetPath);
		}
		Buffer buffer = new ByteArrayBuffer(linkPath.Length + targetPath.Length + Long.SIZE, false);
		if (version < SftpConstants.SFTP_V6) {
			if (!symbolic) {
				throw new System.NotSupportedException("Hard links are not supported in sftp v" + version + ", need SFTPv6");
			}
			buffer = PutReferencedName<Buffer>(cmd, buffer, targetPath, 0);
			buffer = PutReferencedName<Buffer>(cmd, buffer, linkPath, 1);
		}
		else {
			buffer = PutReferencedName<Buffer>(cmd, buffer, targetPath, 0);
			buffer = PutReferencedName<Buffer>(cmd, buffer, linkPath, 1);
			buffer.PutBoolean(symbolic);
		}
		CheckCommandStatus(cmd, buffer);
	}

	public virtual void Lock(SftpClient.Handle handle, long offset, long length, int mask) {
		if (!IsOpen()) {
			throw new System.IO.IOException("lock(" + handle + ")[offset=" + offset + ", length=" + length + ", mask=0x" + Integer.ToHexString(mask) + "] client is closed");
		}
		int version = Version;
		if (version < SftpConstants.SFTP_V6) {
			throw new System.NotSupportedException("File locks are not supported in sftp v" + version + ", need SFTPv6");
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(offset);
		buffer.PutLong(length);
		buffer.PutInt(mask);
		if (log.IsDebugEnabled()) {
			log.Debug("lock({})[{}] send SSH_FXP_BLOCK offset={}, length={}, mask=0x{}", ClientChannel, handle, offset, length, Integer.ToHexString(mask));
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_BLOCK, buffer);
	}

	public virtual void Unlock(SftpClient.Handle handle, long offset, long length) {
		if (!IsOpen()) {
			throw new System.IO.IOException("unlock" + handle + ")[offset=" + offset + ", length=" + length + "] client is closed");
		}
		int version = Version;
		if (version < SftpConstants.SFTP_V6) {
			throw new System.NotSupportedException("File locks are not supported in sftp v" + version + ", need SFTPv6");
		}
		byte[] id = Objects.RequireNonNull<SftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(offset);
		buffer.PutLong(length);
		if (log.IsDebugEnabled()) {
			log.Debug("unlock({})[{}] send SSH_FXP_UNBLOCK offset={}, length={}", ClientChannel, handle, offset, length);
		}
		CheckCommandStatus(SftpConstants.SSH_FXP_UNBLOCK, buffer);
	}

	public virtual Iterable<SftpClient.DirEntry> ReadDir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("readDir(" + path + ") client is closed");
		}
		return new SftpIterableDirEntry(this, path);
	}

	public virtual Iterable<SftpClient.DirEntry> ListDir(SftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("listDir(" + handle + ") client is closed");
		}
		return new StfpIterableDirHandle(this, handle);
	}

	public virtual InputStream Read(string path, int bufferSize, Collection<SftpClient.OpenMode> mode) {
		if (bufferSize <= 0) {
			bufferSize = ReadBufferSize;
		}
		if (bufferSize < SftpClient.MIN_READ_BUFFER_SIZE) {
			throw new System.ArgumentException("Insufficient read buffer size: " + bufferSize + ", min.=" + SftpClient.MIN_READ_BUFFER_SIZE);
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("write(" + path + ")[" + mode + "] size=" + bufferSize + ": client is closed");
		}
		return new SftpInputStreamAsync(this, bufferSize, path, mode);
	}

	public virtual SftpOutputStreamAsync Write(string path, int bufferSize, Collection<SftpClient.OpenMode> mode) {
		if (bufferSize != 0 && bufferSize < SftpClient.MIN_WRITE_BUFFER_SIZE) {
			throw new System.ArgumentException("Insufficient write buffer size: " + bufferSize + ", min.=" + SftpClient.MIN_WRITE_BUFFER_SIZE);
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("write(" + path + ")[" + mode + "] size=" + bufferSize + ": client is closed");
		}
		if (Version <= SftpConstants.SFTP_V3 && mode.Contains(SftpClient.OpenMode.Append)) {
			// Some buggy SFTP v3 servers cannot properly handle append mode and always write at the offset
			// passed in SSH_FXF_WRITE commands. (In append mode, a correct server should ignore that offset.)
			//
			// As a work-around, get the file size and use it as a base offset for the stream.
			SftpClient.Attributes attrs = SafeStat(path);
			long fileSize = attrs == null ? 0 : attrs.GetSize();
			SftpOutputStreamAsync stream = new SftpOutputStreamAsync(this, bufferSize, path, mode);
			if (fileSize > 0) {
				stream.SetOffset(fileSize);
			}
			return stream;
		}
		return new SftpOutputStreamAsync(this, bufferSize, path, mode);
	}

	private SftpClient.Attributes SafeStat(string path) {
		try {
			return Stat(path);
		}
		catch (SftpException e) {
			if (e.Status == SftpConstants.SSH_FX_NO_SUCH_FILE) {
				return null;
			}
			throw e;
		}
	}

	public virtual void Put(InputStream stream, int bufferSize, string path, Collection<SftpClient.OpenMode> modes) {
		using (SftpOutputStreamAsync @out = Write(path, bufferSize, modes))
		{
			@out.TransferFrom(stream);
		}
	}

	protected internal virtual int ReadBufferSize => (int)ClientChannel.LocalWindow.PacketSize - 13;

	protected internal virtual int WriteBufferSize {
		get {
			// Do not use. -13 is wrong anyway.
			return (int)ClientChannel.RemoteWindow.PacketSize - 13;
		}
	}

	public abstract Charset NameDecodingCharset { get; set; }

	public abstract NavigableMap<string, byte[]> ServerExtensions { get; }

	public abstract int Version { get; }

	public abstract bool IsClosing { get; }

	public abstract Buffer Receive(int a0);

	public abstract Buffer Receive(int a0, long a1);

	public abstract Buffer Receive(int a0, Duration a1);

	public abstract int Send(int a0, Buffer a1);

	public abstract SftpMessage Write(int a0, Buffer a1);

	OutputStream SftpClient.Write(string a0, int a1, Collection<SftpClient.OpenMode> a2) {
		return Write(a0, a1, a2);
	}
}
