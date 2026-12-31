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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IClientChannel = SshdSharp.Client.Channel.IClientChannel;
using IClientChannelHolder = SshdSharp.Client.Channel.IClientChannelHolder;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IFullAccessSftpClient = SshdSharp.Sftp.Client.IFullAccessSftpClient;
using IRawSftpClient = SshdSharp.Sftp.Client.IRawSftpClient;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientExtension = SshdSharp.Sftp.Client.Extensions.ISftpClientExtension;
using ISftpClientExtensionFactory = SshdSharp.Sftp.Client.Extensions.ISftpClientExtensionFactory;
using ISftpErrorDataHandler = SshdSharp.Sftp.Client.ISftpErrorDataHandler;
using ParserUtils = SshdSharp.Sftp.Common.Extensions.ParserUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpException = SshdSharp.Sftp.Common.SftpException;
using SftpHelper = SshdSharp.Sftp.Common.SftpHelper;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public abstract class AbstractSftpClient : AbstractSubsystemClient, IFullAccessSftpClient, ISftpErrorDataHandler, IClientChannelHolder {
	[Sharpen.JavaName("INIT_COMMAND_SIZE")] public const int InitCommandSize = Byte.BYTES + Integer.BYTES;

	/// <summary>
	/// Property that can be used on the <see cref="IFactoryManager"/> to control the internal timeout
	/// used by the client to complete the buffer sending in <see cref="IRawSftpClient.Send"/>.
	/// </summary>
	[Sharpen.JavaName("SFTP_CLIENT_CMD_TIMEOUT")] public static readonly global::SshdSharp.Common.IProperty<Duration> SftpClientCmdTimeout = global::SshdSharp.Common.IProperty.Duration("sftp-client-cmd-timeout", Duration.OfSeconds(30L));

	protected internal readonly ISftpErrorDataHandler errorDataHandler;

	private readonly ISftpClient.Attributes fileOpenAttributes = new ISftpClient.Attributes();

	private readonly AtomicReference<Map<string, object>> parsedExtensionsHolder = new AtomicReference<Map<string, object>>(null);

	protected internal AbstractSftpClient(ISftpErrorDataHandler delegateHandler) {
		errorDataHandler = (delegateHandler == null) ? ISftpErrorDataHandler.Empty : delegateHandler;
		fileOpenAttributes.Type = SftpConstants.SshFilexferTypeRegular;
	}

	public override string Name => SftpConstants.SftpSubsystemName;

	public virtual IChannel Channel => ClientChannel;

	public virtual E GetExtension<E>(System.Type extensionType) where E : ISftpClientExtension {
		object instance = GetExtension(BuiltinSftpClientExtensions.FromType(extensionType));
		if (instance == null) {
			return default;
		}
		else {
			return ((E)extensionType.Cast(instance));
		}
	}

	public virtual ISftpClientExtension GetExtension(ISftpClientExtensionFactory factory) {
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
			case SftpConstants.SshFxpStatus:
				Buffer buffer = result.Buffer;
				if (buffer.Available() >= 4) {
					int rpos = buffer.Rpos();
					int status = buffer.GetInt();
					buffer.Rpos(rpos);
					if (status == SftpConstants.SshFxOk && cmd == SftpConstants.SshFxpWrite) {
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
			case SftpConstants.SshFxpData:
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
	/// <seealso cref="IRawSftpClient.Send"/>
	/// <seealso cref="IRawSftpClient.Receive"/>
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
		if (response.Type == SftpConstants.SshFxpStatus) {
			CheckResponseStatus(response.Cmd, response.Id, SftpStatus.Parse(response));
		}
		else {
			System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpStatus, response);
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
	/// <seealso cref="IRawSftpClient.Send"/>
	/// <seealso cref="IRawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckHandleResponse"/>
	protected internal virtual byte[] CheckHandle(int cmd, Buffer request) {
		return CheckHandleResponse(Rpc(cmd, request));
	}

	protected internal virtual byte[] CheckHandleResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SshFxpHandle:
			return ValidateUtils.CheckNotNullAndNotEmpty(response.Buffer.GetBytes(), "Null/empty handle in buffer", GenericUtils.EmptyObjectArray);
		case SftpConstants.SshFxpStatus:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnexpectedHandlePacket(response);
		}
	}

	protected internal virtual byte[] HandleUnexpectedHandlePacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpHandle, response);
		if (err != null) {
			throw err;
		}
		throw new SshException("No handling for unexpected handle packet id=" + response.Id + ", type=" + SftpConstants.GetCommandMessageName(response.Type) + ", length=" + response.Length);
	}

	/// <param name="cmd">Command to be sent</param>
	/// <param name="request">Request <see cref="Buffer"/></param>
	/// <returns>The decoded response <c>Attributes</c></returns>
	/// <exception cref="System.IO.IOException">If failed to send/receive or process the response</exception>
	/// <seealso cref="IRawSftpClient.Send"/>
	/// <seealso cref="IRawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckAttributesResponse"/>
	protected internal virtual ISftpClient.Attributes CheckAttributes(int cmd, Buffer request) {
		return CheckAttributesResponse(Rpc(cmd, request));
	}

	protected internal virtual ISftpClient.Attributes CheckAttributesResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SshFxpAttrs:
			return ReadAttributes(response.Cmd, response.Buffer, new AtomicInteger(0));
		case SftpConstants.SshFxpStatus:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnexpectedAttributesPacket(response);
		}
	}

	protected internal virtual ISftpClient.Attributes HandleUnexpectedAttributesPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpAttrs, response);
		if (err != null) {
			throw err;
		}
		return null;
	}

	/// <param name="cmd">Command to be sent</param>
	/// <param name="request">The request <see cref="Buffer"/></param>
	/// <returns>The retrieved name</returns>
	/// <exception cref="System.IO.IOException">If failed to send/receive or process the response</exception>
	/// <seealso cref="IRawSftpClient.Send"/>
	/// <seealso cref="IRawSftpClient.Receive"/>
	/// <seealso cref="AbstractSftpClient.CheckOneNameResponse"/>
	protected internal virtual string CheckOneName(int cmd, Buffer request) {
		return CheckOneNameResponse(Rpc(cmd, request));
	}

	protected internal virtual string CheckOneNameResponse(SftpResponse response) {
		switch (response.Type) {
		case SftpConstants.SshFxpName:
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
			if (version == SftpConstants.SftpV3) {
				longName = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
			}
			ISftpClient.Attributes attrs = SftpHelper.Complete(ReadAttributes(cmd, buffer, nameIndex), longName);
			bool? indicator = SftpHelper.GetEndOfListIndicatorValue(buffer, version);
			// TODO decide what to do if not-null and not TRUE
			if (log.IsTraceEnabled()) {
				log.Trace("checkOneNameResponse({})[id={}] {} ({})[{}] eol={}: {}", ClientChannel, response.Id, SftpConstants.GetCommandMessageName(cmd), name, longName, indicator, attrs);
			}
			return name;
		case SftpConstants.SshFxpStatus:
			ThrowStatusException(response.Cmd, response.Id, SftpStatus.Parse(response));
			return null;
		default:
			return HandleUnknownOneNamePacket(response);
		}
	}

	protected internal virtual string HandleUnknownOneNamePacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpName, response);
		if (err != null) {
			throw err;
		}
		return null;
	}

	protected internal virtual ISftpClient.Attributes ReadAttributes(int cmd, Buffer buffer, AtomicInteger nameIndex) {
		ISftpClient.Attributes attrs = new ISftpClient.Attributes();
		int flags = buffer.GetInt();
		int version = Version;
		if (version == SftpConstants.SftpV3) {
			if ((flags & SftpConstants.SshFilexferAttrSize) != 0) {
				attrs.SetSize(buffer.GetLong());
			}
			if ((flags & SftpConstants.SshFilexferAttrUidgid) != 0) {
				attrs.Owner(buffer.GetInt(), buffer.GetInt());
			}
			if ((flags & SftpConstants.SshFilexferAttrPermissions) != 0) {
				int perms = buffer.GetInt();
				attrs.Permissions = perms;
				attrs.Type = SftpHelper.PermissionsToFileType(perms);
			}
			if ((flags & SftpConstants.SshFilexferAttrAcmodtime) != 0) {
				attrs.SetAccessTime(SftpHelper.ReadTime(buffer, version, flags));
				attrs.SetModifyTime(SftpHelper.ReadTime(buffer, version, flags));
			}
		}
		else if (version >= SftpConstants.SftpV4) {
			ValidateUtils.CheckTrue((flags & SftpConstants.SshFilexferAttrUidgid) == 0, "SFTP v%d server sent invalid SSH_FXP_ATTRS flags 0x%X; flag 0x2 must not be set", version, flags);
			attrs.Type = buffer.GetUByte();
			if ((flags & SftpConstants.SshFilexferAttrSize) != 0) {
				attrs.SetSize(buffer.GetLong());
			}
			if ((version >= SftpConstants.SftpV6) && ((flags & SftpConstants.SshFilexferAttrAllocationSize) != 0)) {
				long allocSize = buffer.GetLong();
				// TODO handle allocation size
			}
			if ((flags & SftpConstants.SshFilexferAttrOwnergroup) != 0) {
				attrs.SetOwner(buffer.GetString());
				attrs.SetGroup(buffer.GetString());
			}
			if ((flags & SftpConstants.SshFilexferAttrPermissions) != 0) {
				attrs.Permissions = buffer.GetInt();
			}
			// update the permissions according to the type
			int perms = attrs.Permissions;
			perms |= SftpHelper.FileTypeToPermission(attrs.Type);
			attrs.Permissions = perms;
			if ((flags & SftpConstants.SshFilexferAttrAccesstime) != 0) {
				attrs.SetAccessTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SshFilexferAttrCreatetime) != 0) {
				attrs.SetCreateTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((flags & SftpConstants.SshFilexferAttrModifytime) != 0) {
				attrs.SetModifyTime(SftpHelper.ReadTime(buffer, version, flags));
			}
			if ((version >= SftpConstants.SftpV6) && (flags & SftpConstants.SshFilexferAttrCtime) != 0) {
				FileTime attrsChangedTime = SftpHelper.ReadTime(buffer, version, flags);
				// TODO the last time the file
				// attributes were changed
			}
			if ((flags & SftpConstants.SshFilexferAttrAcl) != 0) {
				attrs.SetAcl(SftpHelper.ReadACLs(buffer, version));
			}
			if ((flags & SftpConstants.SshFilexferAttrBits) != 0) {
				int bits = buffer.GetInt();
				int valid = unchecked((int)0xffffffff);
				if (version >= SftpConstants.SftpV6) {
					valid = buffer.GetInt();
				}
				// TODO: handle attrib bits
			}
			if (version >= SftpConstants.SftpV6) {
				if ((flags & SftpConstants.SshFilexferAttrTextHint) != 0) {
					bool text = buffer.GetBoolean();
					// TODO: handle text
				}
				if ((flags & SftpConstants.SshFilexferAttrMimeType) != 0) {
					string mimeType = buffer.GetString();
					// TODO: handle mime-type
				}
				if ((flags & SftpConstants.SshFilexferAttrLinkCount) != 0) {
					int nlink = buffer.GetInt();
					// TODO: handle link-count
				}
				if ((flags & SftpConstants.SshFilexferAttrUntranslatedName) != 0) {
					string untranslated = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
					// TODO: handle untranslated name
				}
			}
		}
		else {
			throw new System.InvalidOperationException("readAttributes - unsupported version: " + version);
		}
		if ((flags & SftpConstants.SshFilexferAttrExtended) != 0) {
			attrs.SetExtensions(SftpHelper.ReadExtensions(buffer));
		}
		return attrs;
	}

	protected internal virtual B WriteAttributes<B>(int cmd, B buffer, ISftpClient.Attributes attributes) where B : Buffer {
		return SftpHelper.WriteAttributes<B>(buffer, attributes, Version);
	}

	public virtual ISftpClient.CloseableHandle Open(string path, Collection<ISftpClient.OpenMode> options) {
		if (!IsOpen()) {
			throw new System.IO.IOException("open(" + path + ")[" + options + "] client is closed");
		}
		/*
		 * Be consistent with FileChannel#open - if no mode specified then READ is assumed
		 */
		if (GenericUtils.IsEmpty(options)) {
			options = EnumSet.Of<ISftpClient.OpenMode>(ISftpClient.OpenMode.Read);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpOpen, buffer, path, 0);
		int version = Version;
		int mode = 0;
		if (version < SftpConstants.SftpV5) {
			foreach (ISftpClient.OpenMode m in options) {
				switch (m.Ordinal()) {
				case 0 /* Read */:
					mode |= SftpConstants.SshFxfRead;
					break;
				case 1 /* Write */:
					mode |= SftpConstants.SshFxfWrite;
					break;
				case 2 /* Append */:
					mode |= SftpConstants.SshFxfAppend;
					break;
				case 3 /* Create */:
					mode |= SftpConstants.SshFxfCreat;
					break;
				case 4 /* Truncate */:
					mode |= SftpConstants.SshFxfTrunc;
					break;
				case 5 /* Exclusive */:
					mode |= SftpConstants.SshFxfExcl;
					break;
				default:
					break;
					// do nothing
				}
			}
		}
		else {
			int access = 0;
			if (options.Contains(ISftpClient.OpenMode.Read)) {
				access |= SftpConstants.Ace4ReadData | SftpConstants.Ace4ReadAttributes;
			}
			if (options.Contains(ISftpClient.OpenMode.Write)) {
				access |= SftpConstants.Ace4WriteData | SftpConstants.Ace4WriteAttributes;
			}
			if (options.Contains(ISftpClient.OpenMode.Append)) {
				access |= SftpConstants.Ace4AppendData;
				mode |= SftpConstants.SshFxfAppendData;
			}
			buffer.PutInt(access);
			if (options.Contains(ISftpClient.OpenMode.Create) && options.Contains(ISftpClient.OpenMode.Exclusive)) {
				mode |= SftpConstants.SshFxfCreateNew;
			}
			else if (options.Contains(ISftpClient.OpenMode.Create) && options.Contains(ISftpClient.OpenMode.Truncate)) {
				mode |= SftpConstants.SshFxfCreateTruncate;
			}
			else if (options.Contains(ISftpClient.OpenMode.Create)) {
				mode |= SftpConstants.SshFxfOpenOrCreate;
			}
			else if (options.Contains(ISftpClient.OpenMode.Truncate)) {
				mode |= SftpConstants.SshFxfTruncateExisting;
			}
			else {
				mode |= SftpConstants.SshFxfOpenExisting;
			}
		}
		buffer.PutInt(mode);
		buffer = WriteAttributes<Buffer>(SftpConstants.SshFxpOpen, buffer, fileOpenAttributes);
		if (log.IsDebugEnabled()) {
			log.Debug("open({}): send SSH_FXP_OPEN {} mode={}", ClientChannel, path, Strings.Format("0x%04x", mode));
		}
		ISftpClient.CloseableHandle handle = new DefaultCloseableHandle(this, path, CheckHandle(SftpConstants.SshFxpOpen, buffer));
		if (log.IsTraceEnabled()) {
			log.Trace("open({})[{}] options={}: {}", ClientChannel, path, options, handle);
		}
		return handle;
	}

	public virtual void Close(ISftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("close(" + handle + ") client is closed");
		}
		if (log.IsTraceEnabled()) {
			log.Trace("close({}) {}", ClientChannel, handle);
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		if (log.IsDebugEnabled()) {
			log.Debug("open({})[{}]: send SSH_FXP_CLOSE", ClientChannel, handle);
		}
		CheckCommandStatus(SftpConstants.SshFxpClose, buffer);
	}

	public virtual void Remove(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("remove(" + path + ") client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("remove({}) {}", ClientChannel, path);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpRemove, buffer, path, 0);
		CheckCommandStatus(SftpConstants.SshFxpRemove, buffer);
	}

	public virtual void Rename(string oldPath, string newPath, Collection<ISftpClient.CopyMode> options) {
		if (!IsOpen()) {
			throw new System.IO.IOException("rename(" + oldPath + " => " + newPath + ")[" + options + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("rename({}) {} => {}", ClientChannel, oldPath, newPath);
		}
		Buffer buffer = new ByteArrayBuffer(oldPath.Length + newPath.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpRename, buffer, oldPath, 0);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpRename, buffer, newPath, 1);
		int numOptions = GenericUtils.Size(options);
		int version = Version;
		if (version >= SftpConstants.SftpV5) {
			int opts = 0;
			if (numOptions > 0) {
				foreach (ISftpClient.CopyMode opt in options) {
					switch (opt.Ordinal()) {
					case 0 /* Atomic */:
						opts |= SftpConstants.SshFxpRenameAtomic;
						break;
					case 1 /* Overwrite */:
						opts |= SftpConstants.SshFxpRenameOverwrite;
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
		CheckCommandStatus(SftpConstants.SshFxpRename, buffer);
	}

	public virtual int Read(ISftpClient.Handle handle, long fileOffset, byte[] dst, int dstOffset, int len, AtomicReference<bool?> eofSignalled) {
		if (!IsOpen()) {
			throw new System.IO.IOException("read(" + handle + "/" + fileOffset + ")[" + dstOffset + "/" + len + "] client is closed");
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(fileOffset);
		buffer.PutUInt(len);
		int reqId = Send(SftpConstants.SshFxpRead, buffer);
		SftpAckData ack = new SftpAckData(reqId, fileOffset, len);
		SftpResponse response = Response(SftpConstants.SshFxpRead, reqId);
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
		case SftpConstants.SshFxpData:
			Buffer buffer = response.Buffer;
			int dlen = buffer.GetInt();
			ValidateUtils.CheckTrue(dlen >= 0 && dlen <= buffer.Available(), "Invalid response data len: %d", dlen);
			if (dlen > ack.length) {
				// Server sent more data than we requested. According to the SFTP draft RFCs, a server must never do
				// this. The length we request is a maximum that the server must never exceed.
				buffer.Wpos(buffer.Rpos() + ack.length);
				bool dropExcessData = SftpModuleProperties.TolerateExcessData.GetRequired(ClientChannel).Value;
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
		case SftpConstants.SshFxpStatus:
			SftpStatus status = SftpStatus.Parse(response);
			if (status.StatusCode == SftpConstants.SshFxEof) {
				if (log.IsTraceEnabled()) {
					log.Trace("checkDataResponse({})[id={}] {} status: {}", ClientChannel, response.Id, SftpConstants.GetCommandMessageName(response.Cmd), status);
				}
				if (eofSignalled != null) {
					eofSignalled.Set(Boolean.TRUE);
				}
				return null;
			}
			CheckResponseStatus(SftpConstants.SshFxpRead, response.Id, status);
			return new ByteArrayBuffer(new byte[0]);
		default:
			HandleUnknownDataPacket(response);
			return new ByteArrayBuffer(new byte[0]);
		}
	}

	protected internal virtual int HandleUnknownDataPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpData, response);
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

	public virtual void Write(ISftpClient.Handle handle, long fileOffset, byte[] src, int srcOffset, int len) {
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
		IChannel clientChannel = ClientChannel;
		int chunkSize = SftpModuleProperties.WriteChunkSize.GetRequired(clientChannel).Value;
		ValidateUtils.CheckState(chunkSize > ByteArrayBuffer.DefaultSize, "Write chunk size too small: %d", chunkSize);
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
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
			CheckCommandStatus(SftpConstants.SshFxpWrite, buffer);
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
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpMkdir, buffer, path, 0);
		buffer.PutUInt(0L);
		int version = Version;
		if (version != SftpConstants.SftpV3) {
			buffer.PutByte(unchecked((byte)(0)));
		}
		CheckCommandStatus(SftpConstants.SshFxpMkdir, buffer);
	}

	public virtual void Rmdir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("rmdir(" + path + ") client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("rmdir({}): send SSH_FXP_RMDIR {}", ClientChannel, path);
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpRmdir, buffer, path, 0);
		CheckCommandStatus(SftpConstants.SshFxpRmdir, buffer);
	}

	public virtual ISftpClient.CloseableHandle OpenDir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("openDir(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpOpendir, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("openDir({}): send SSH_FXP_OPENDIR {}", ClientChannel, path);
		}
		ISftpClient.CloseableHandle handle = new DefaultCloseableHandle(this, path, CheckHandle(SftpConstants.SshFxpOpendir, buffer));
		if (log.IsTraceEnabled()) {
			log.Trace("openDir({})[{}]: {}", ClientChannel, path, handle);
		}
		return handle;
	}

	public virtual List<ISftpClient.DirEntry> ReadDir(ISftpClient.Handle handle, AtomicReference<bool?> eolIndicator) {
		if (eolIndicator != null) {
			eolIndicator.Set(null);
			// assume unknown information
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("readDir(" + handle + ") client is closed");
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Byte.SIZE, false);
		buffer.PutBytes(id);
		if (log.IsDebugEnabled()) {
			log.Debug("readDir({})[{}]: send SSH_FXP_READDIR", ClientChannel, handle);
		}
		return CheckDirResponse(Rpc(SftpConstants.SshFxpReaddir, buffer), eolIndicator);
	}

	protected internal virtual List<ISftpClient.DirEntry> CheckDirResponse(SftpResponse response, AtomicReference<bool?> eolIndicator) {
		if (eolIndicator != null) {
			eolIndicator.Set(null);
			// assume unknown
		}
		bool traceEnabled = log.IsTraceEnabled();
		switch (response.Type) {
		case SftpConstants.SshFxpName:
			IClientChannel channel = ClientChannel;
			Buffer buffer = response.Buffer;
			int cmd = response.Cmd;
			int count = buffer.GetInt();
			int version = Version;
			// Protect against malicious or corrupted packets
			if ((count < 0) || (count > SshConstants.SshRequiredPayloadPacketLengthSupport)) {
				log.Error("checkDirResponse({})[id={}] illogical dir entries count: {}", channel, response.Id, count);
				throw new SshException("Illogical dir entries count: " + count);
			}
			bool debugEnabled = log.IsDebugEnabled();
			if (debugEnabled) {
				log.Debug("checkDirResponse({})[id={}] reading {} entries", channel, response.Id, count);
			}
			List<ISftpClient.DirEntry> entries = new ArrayList<ISftpClient.DirEntry>(count);
			AtomicInteger nameIndex = new AtomicInteger(0);
			for (int index = 1; index <= count; index++) {
				string name = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
				string longName = null;
				if (version == SftpConstants.SftpV3) {
					longName = GetReferencedName(cmd, buffer, nameIndex.GetAndIncrement());
				}
				ISftpClient.Attributes attrs = SftpHelper.Complete(ReadAttributes(cmd, buffer, nameIndex), longName);
				if (traceEnabled) {
					log.Trace("checkDirResponse({})[id={}][{}/{}] ({})[{}]: {}", channel, response.Id, index, count, name, longName, attrs);
				}
				entries.Add(new ISftpClient.DirEntry(name, longName, attrs));
			}
			bool? indicator = SftpHelper.GetEndOfListIndicatorValue(buffer, version);
			if (eolIndicator != null) {
				eolIndicator.Set(indicator);
			}
			if (debugEnabled) {
				log.Debug("checkDirResponse({})[id={}] read count={}, eol={}", channel, response.Id, entries.Size(), indicator);
			}
			return entries;
		case SftpConstants.SshFxpStatus:
			SftpStatus status = SftpStatus.Parse(response);
			if (status.StatusCode != SftpConstants.SshFxEof) {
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

	protected internal virtual List<ISftpClient.DirEntry> HandleUnknownDirListingPacket(SftpResponse response) {
		System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SshFxpName, response);
		if (err != null) {
			throw err;
		}
		return Collections.EmptyList<ISftpClient.DirEntry>();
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
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpRealpath, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("canonicalPath({}): send SSH_FXP_REALPATH {}", ClientChannel, path);
		}
		return CheckOneName(SftpConstants.SshFxpRealpath, buffer);
	}

	public virtual ISftpClient.Attributes Stat(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("stat(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpStat, buffer, path, 0);
		int version = Version;
		if (version >= SftpConstants.SftpV4) {
			buffer.PutInt(SftpConstants.SshFilexferAttrAll & ~SftpConstants.SshFilexferAttrUidgid);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_STAT {}", ClientChannel, path);
		}
		return CheckAttributes(SftpConstants.SshFxpStat, buffer);
	}

	public virtual ISftpClient.Attributes Lstat(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("lstat(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpLstat, buffer, path, 0);
		int version = Version;
		if (version >= SftpConstants.SftpV4) {
			buffer.PutInt(SftpConstants.SshFilexferAttrAll & ~SftpConstants.SshFilexferAttrUidgid);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_LSTAT {}", ClientChannel, path);
		}
		return CheckAttributes(SftpConstants.SshFxpLstat, buffer);
	}

	public virtual ISftpClient.Attributes Stat(ISftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("stat(" + handle + ") client is closed");
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Byte.SIZE, false);
		buffer.PutBytes(id);
		int version = Version;
		if (version >= SftpConstants.SftpV4) {
			buffer.PutInt(SftpConstants.SshFilexferAttrAll & ~SftpConstants.SshFilexferAttrUidgid);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("stat({}): send SSH_FXP_FSTAT {}", ClientChannel, handle);
		}
		return CheckAttributes(SftpConstants.SshFxpFstat, buffer);
	}

	public virtual void SetStat(string path, ISftpClient.Attributes attributes) {
		if (!IsOpen()) {
			throw new System.IO.IOException("setStat(" + path + ")[" + attributes + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({})[{}]: {}", ClientChannel, path, attributes);
		}
		Buffer buffer = new ByteArrayBuffer();
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpSetstat, buffer, path, 0);
		buffer = WriteAttributes<Buffer>(SftpConstants.SshFxpSetstat, buffer, attributes);
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({}): send SSH_FXP_SETSTAT {}", ClientChannel, path);
		}
		CheckCommandStatus(SftpConstants.SshFxpSetstat, buffer);
	}

	public virtual void SetStat(ISftpClient.Handle handle, ISftpClient.Attributes attributes) {
		if (!IsOpen()) {
			throw new System.IO.IOException("setStat(" + handle + ")[" + attributes + "] client is closed");
		}
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({})[{}]: {}", ClientChannel, handle, attributes);
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + (2 * Long.SIZE), false);
		buffer.PutBytes(id);
		buffer = WriteAttributes<Buffer>(SftpConstants.SshFxpFsetstat, buffer, attributes);
		if (log.IsDebugEnabled()) {
			log.Debug("setStat({}): send SSH_FXP_FSETSTAT {}", ClientChannel, handle);
		}
		CheckCommandStatus(SftpConstants.SshFxpFsetstat, buffer);
	}

	public virtual string ReadLink(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("readLink(" + path + ") client is closed");
		}
		Buffer buffer = new ByteArrayBuffer(path.Length + Long.SIZE, false);
		buffer = PutReferencedName<Buffer>(SftpConstants.SshFxpReadlink, buffer, path, 0);
		if (log.IsDebugEnabled()) {
			log.Debug("readLink({}): send SSH_FXP_READLINK {}", ClientChannel, path);
		}
		return CheckOneName(SftpConstants.SshFxpReadlink, buffer);
	}

	public virtual void Link(string linkPath, string targetPath, bool symbolic) {
		if (!IsOpen()) {
			throw new System.IO.IOException("link(" + linkPath + " => " + targetPath + ")[symbolic=" + Strings.Of(symbolic) + "] client is closed");
		}
		int version = Version;
		int cmd = version < SftpConstants.SftpV6 ? SftpConstants.SshFxpSymlink : SftpConstants.SshFxpLink;
		if (log.IsDebugEnabled()) {
			log.Debug("link({})[symbolic={}] send {} {} => {}", ClientChannel, symbolic, SshConstants.GetCommandMessageName(cmd), linkPath, targetPath);
		}
		Buffer buffer = new ByteArrayBuffer(linkPath.Length + targetPath.Length + Long.SIZE, false);
		if (version < SftpConstants.SftpV6) {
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

	public virtual void Lock(ISftpClient.Handle handle, long offset, long length, int mask) {
		if (!IsOpen()) {
			throw new System.IO.IOException("lock(" + handle + ")[offset=" + offset + ", length=" + length + ", mask=0x" + Integer.ToHexString(mask) + "] client is closed");
		}
		int version = Version;
		if (version < SftpConstants.SftpV6) {
			throw new System.NotSupportedException("File locks are not supported in sftp v" + version + ", need SFTPv6");
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(offset);
		buffer.PutLong(length);
		buffer.PutInt(mask);
		if (log.IsDebugEnabled()) {
			log.Debug("lock({})[{}] send SSH_FXP_BLOCK offset={}, length={}, mask=0x{}", ClientChannel, handle, offset, length, Integer.ToHexString(mask));
		}
		CheckCommandStatus(SftpConstants.SshFxpBlock, buffer);
	}

	public virtual void Unlock(ISftpClient.Handle handle, long offset, long length) {
		if (!IsOpen()) {
			throw new System.IO.IOException("unlock" + handle + ")[offset=" + offset + ", length=" + length + "] client is closed");
		}
		int version = Version;
		if (version < SftpConstants.SftpV6) {
			throw new System.NotSupportedException("File locks are not supported in sftp v" + version + ", need SFTPv6");
		}
		byte[] id = Objects.RequireNonNull<ISftpClient.Handle>(handle, "No handle").Identifier;
		Buffer buffer = new ByteArrayBuffer(id.Length + Long.SIZE, false);
		buffer.PutBytes(id);
		buffer.PutLong(offset);
		buffer.PutLong(length);
		if (log.IsDebugEnabled()) {
			log.Debug("unlock({})[{}] send SSH_FXP_UNBLOCK offset={}, length={}", ClientChannel, handle, offset, length);
		}
		CheckCommandStatus(SftpConstants.SshFxpUnblock, buffer);
	}

	public virtual Iterable<ISftpClient.DirEntry> ReadDir(string path) {
		if (!IsOpen()) {
			throw new System.IO.IOException("readDir(" + path + ") client is closed");
		}
		return new SftpIterableDirEntry(this, path);
	}

	public virtual Iterable<ISftpClient.DirEntry> ListDir(ISftpClient.Handle handle) {
		if (!IsOpen()) {
			throw new System.IO.IOException("listDir(" + handle + ") client is closed");
		}
		return new StfpIterableDirHandle(this, handle);
	}

	public virtual InputStream Read(string path, int bufferSize, Collection<ISftpClient.OpenMode> mode) {
		if (bufferSize <= 0) {
			bufferSize = ReadBufferSize;
		}
		if (bufferSize < ISftpClient.MinReadBufferSize) {
			throw new System.ArgumentException("Insufficient read buffer size: " + bufferSize + ", min.=" + ISftpClient.MinReadBufferSize);
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("write(" + path + ")[" + mode + "] size=" + bufferSize + ": client is closed");
		}
		return new SftpInputStreamAsync(this, bufferSize, path, mode);
	}

	public virtual SftpOutputStreamAsync Write(string path, int bufferSize, Collection<ISftpClient.OpenMode> mode) {
		if (bufferSize != 0 && bufferSize < ISftpClient.MinWriteBufferSize) {
			throw new System.ArgumentException("Insufficient write buffer size: " + bufferSize + ", min.=" + ISftpClient.MinWriteBufferSize);
		}
		if (!IsOpen()) {
			throw new System.IO.IOException("write(" + path + ")[" + mode + "] size=" + bufferSize + ": client is closed");
		}
		if (Version <= SftpConstants.SftpV3 && mode.Contains(ISftpClient.OpenMode.Append)) {
			// Some buggy SFTP v3 servers cannot properly handle append mode and always write at the offset
			// passed in SSH_FXF_WRITE commands. (In append mode, a correct server should ignore that offset.)
			//
			// As a work-around, get the file size and use it as a base offset for the stream.
			ISftpClient.Attributes attrs = SafeStat(path);
			long fileSize = attrs == null ? 0 : attrs.GetSize();
			SftpOutputStreamAsync stream = new SftpOutputStreamAsync(this, bufferSize, path, mode);
			if (fileSize > 0) {
				stream.SetOffset(fileSize);
			}
			return stream;
		}
		return new SftpOutputStreamAsync(this, bufferSize, path, mode);
	}

	private ISftpClient.Attributes SafeStat(string path) {
		try {
			return Stat(path);
		}
		catch (SftpException e) {
			if (e.Status == SftpConstants.SshFxNoSuchFile) {
				return null;
			}
			throw e;
		}
	}

	public virtual void Put(InputStream stream, int bufferSize, string path, Collection<ISftpClient.OpenMode> modes) {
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

	OutputStream ISftpClient.Write(string a0, int a1, Collection<ISftpClient.OpenMode> a2) {
		return Write(a0, a1, a2);
	}
}
