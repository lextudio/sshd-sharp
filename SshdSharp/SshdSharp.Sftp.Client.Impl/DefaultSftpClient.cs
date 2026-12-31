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
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelAsyncOutputStream = SshdSharp.Common.Channel.ChannelAsyncOutputStream;
using ChannelSubsystem = SshdSharp.Client.Channel.ChannelSubsystem;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using ParserUtils = SshdSharp.Sftp.Common.Extensions.ParserUtils;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpErrorDataHandler = SshdSharp.Sftp.Client.SftpErrorDataHandler;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SftpModuleProperties = SshdSharp.Sftp.SftpModuleProperties;
using SftpSubsystemEnvironment = SshdSharp.Sftp.Server.SftpSubsystemEnvironment;
using SftpVersionSelector = SshdSharp.Sftp.Client.SftpVersionSelector;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using StreamingChannel = SshdSharp.Common.Channel.StreamingChannel;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using VersionsParser = SshdSharp.Sftp.Common.Extensions.VersionsParser;

public class DefaultSftpClient : AbstractSftpClient {
	private readonly global::SshdSharp.Client.Session.ClientSession clientSession;

	private readonly ChannelSubsystem channel;

	private readonly Map<int?, CompletableFuture<Buffer>> messages = new ConcurrentHashMap<int?, CompletableFuture<Buffer>>();

	private readonly AtomicInteger cmdId = new AtomicInteger(100);

	private readonly Buffer receiveBuffer = new ByteArrayBuffer();

	private readonly AtomicInteger versionHolder = new AtomicInteger(0);

	private readonly AtomicBoolean closing = new AtomicBoolean(false);

	private readonly NavigableMap<string, byte[]> extensions = new TreeMap<string, byte[]>(Strings.CASE_INSENSITIVE_ORDER);

	private NavigableMap<string, byte[]> exposedExtensions;

	private readonly ReentrantLock writeLock = new ReentrantLock();

	private readonly AtomicReference<SftpMessage> lastMessage = new AtomicReference<SftpMessage>();

	private volatile Charset nameDecodingCharset;

	/// <param name="clientSession">The <see cref="global::SshdSharp.Client.Session.ClientSession"/></param>
	/// <param name="initialVersionSelector">
	/// The initial <see cref="SftpVersionSelector"/> - if <c>null</c> then version 6 is
	///                                assumed.
	/// </param>
	/// <param name="errorDataHandler">
	/// The <see cref="SftpErrorDataHandler"/> to handle incoming data through the error stream
	///                                - if <c>null</c> the data is silently ignored
	/// </param>
	/// <exception cref="System.IO.IOException">If failed to initialize</exception>
	public DefaultSftpClient(global::SshdSharp.Client.Session.ClientSession clientSession, SftpVersionSelector initialVersionSelector, SftpErrorDataHandler errorDataHandler) : base(errorDataHandler) {
		Init_();
		this.nameDecodingCharset = SftpModuleProperties.NAME_DECODING_CHARSET.GetRequired(clientSession);
		this.clientSession = Objects.RequireNonNull<global::SshdSharp.Client.Session.ClientSession>(clientSession, "No client session");
		this.channel = CreateSftpChannelSubsystem(clientSession);
		clientSession.GetService<ConnectionService>(typeof(ConnectionService)).RegisterChannel(channel);
		Duration initializationTimeout = SftpModuleProperties.SFTP_CHANNEL_OPEN_TIMEOUT.GetRequired(clientSession);
		this.channel.Open().Verify(initializationTimeout);
		this.channel.OnClose(new RunnableLambda(() => {
			closing.Set(true);
			messages.ForEach(new BiConsumerLambda<int?, CompletableFuture<Buffer>>((i, future) => future.Cancel(true)));
			if (versionHolder.Get() <= 0) {
				log.Warn("onClose({}) closed before version negotiated", channel);
			}
		}));
		try {
			Init(clientSession, initialVersionSelector, initializationTimeout);
		}
		catch (System.IO.IOException e) {
			this.channel.Close(true);
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			this.channel.Close(true);
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			this.channel.Close(true);
			throw e;
		}
	}

	public override int Version => versionHolder.Get();

	public override global::SshdSharp.Client.Session.ClientSession ClientSession => clientSession;

	public override global::SshdSharp.Client.Channel.ClientChannel ClientChannel => channel;

	public override NavigableMap<string, byte[]> ServerExtensions => exposedExtensions;

	public override Charset NameDecodingCharset {
		get {
			return nameDecodingCharset;
		}
		set {
			this.nameDecodingCharset = Objects.RequireNonNull<Charset>(value, "No charset provided");
		}
	}

	public override bool IsClosing => closing.Get();

	public override bool IsOpen() {
		return ((Closeable)this.channel).IsOpen();
	}

	public override void Close() {
		if (IsOpen()) {
			this.channel.Close(false);
		}
		lastMessage.Set(null);
	}

	/// <summary>Receive binary data from server main stream</summary>
	/// <param name="buf">The buffer containing the incoming data</param>
	/// <param name="start">Offset in buffer to read the data</param>
	/// <param name="len">Available data in buffer</param>
	/// <returns>Actual size of received data</returns>
	/// <exception cref="System.IO.IOException">If failed to receive incoming data</exception>
	protected internal virtual int Data(byte[] buf, int start, int len) {
		Buffer incoming = new ByteArrayBuffer(buf, start, len);
		// If we already have partial data, we need to append it to the buffer and use it
		if (receiveBuffer.Available() > 0) {
			receiveBuffer.PutBuffer(incoming);
			incoming = receiveBuffer;
		}
		// Process commands
		int rpos = incoming.Rpos();
		bool traceEnabled = log.IsTraceEnabled();
		for (int count = 1; Receive(incoming); count++) {
			if (traceEnabled) {
				log.Trace("data({}) Processed {} data messages", ClientChannel, count);
			}
		}
		int read = incoming.Rpos() - rpos;
		// Compact and add remaining data
		receiveBuffer.Compact();
		if ((receiveBuffer != incoming) && (incoming.Available() > 0)) {
			receiveBuffer.PutBuffer(incoming);
		}
		return read;
	}

	/// <summary>Read SFTP packets from buffer</summary>
	/// <param name="incoming">The received <see cref="Buffer"/></param>
	/// <returns><c>true</c> if data from incoming buffer was processed</returns>
	/// <exception cref="System.IO.IOException">if failed to process the buffer</exception>
	/// <seealso cref="DefaultSftpClient.Process"/>
	protected internal virtual bool Receive(Buffer incoming) {
		int rpos = incoming.Rpos();
		int wpos = incoming.Wpos();
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		session.ResetIdleTimeout();
		if ((wpos - rpos) > 4) {
			int length = incoming.GetInt();
			if (length < 5) {
				throw new System.IO.IOException("Illegal sftp packet length: " + length);
			}
			if (length > SftpConstants.MAX_SFTP_MESSAGE_LENGTH) {
				throw new StreamCorruptedException("Illogical sftp packet length: " + length);
			}
			if ((wpos - rpos) >= (length + 4)) {
				incoming.Rpos(rpos);
				incoming.Wpos(rpos + 4 + length);
				Process(incoming);
				incoming.Rpos(rpos + 4 + length);
				incoming.Wpos(wpos);
				return true;
			}
		}
		incoming.Rpos(rpos);
		return false;
	}

	/// <summary>Process an SFTP packet</summary>
	/// <param name="incoming">The received <see cref="Buffer"/></param>
	/// <exception cref="System.IO.IOException">if failed to process the buffer</exception>
	protected internal virtual void Process(Buffer incoming) {
		// create a copy of the buffer in case it is being re-used
		Buffer buffer = new ByteArrayBuffer(incoming.Available() + Long.SIZE, false);
		buffer.PutBuffer(incoming);
		int rpos = buffer.Rpos();
		int length = buffer.GetInt();
		int type = buffer.GetUByte();
		int? id = buffer.GetInt();
		buffer.Rpos(rpos);
		if (log.IsTraceEnabled()) {
			log.Trace("process({}) id={}, type={}, len={}", ClientChannel, id, SftpConstants.GetCommandMessageName(type), length);
		}
		CompletableFuture<Buffer> request = messages.Get(id);
		if (request == null) {
			throw new System.IO.IOException("SFTP: received a reply " + SftpConstants.GetCommandMessageName(type) + " of length " + length + " for a request never sent; id = " + Strings.Of(id));
		}
		if (request.IsDone()) {
			throw new System.IO.IOException("SFTP: received a duplicate reply " + SftpConstants.GetCommandMessageName(type) + " of length " + length + " for request  id = " + Strings.Of(id));
		}
		request.Complete(buffer);
	}

	public override int Send(int cmd, Buffer buffer) {
		SftpMessage msg = Write(cmd, buffer);
		try {
			msg.WaitUntilSent();
			return msg.Id;
		}
		finally {
			lastMessage.CompareAndSet(msg, null);
		}
	}

	public override SftpMessage Write(int cmd, Buffer buffer) {
		int id = cmdId.IncrementAndGet();
		int len = buffer.Available();
		if (log.IsTraceEnabled()) {
			log.Trace("send({}) cmd={}, len={}, id={}", ClientChannel, SftpConstants.GetCommandMessageName(cmd), len, id);
		}
		Buffer buf;
		int hdr = Integer.BYTES + 1 + Integer.BYTES;
		if (buffer.Rpos() >= hdr) {
			int wpos = buffer.Wpos();
			int s = buffer.Rpos() - hdr;
			buffer.Rpos(s);
			buffer.Wpos(s);
			buffer.PutUInt(1 + Integer.BYTES + len);
			// length
			buffer.PutByte((byte)(cmd & 0xFF));
			// cmd
			buffer.PutInt(id);
			buffer.Wpos(wpos);
			buf = buffer;
		}
		else {
			buf = new ByteArrayBuffer(hdr + len);
			buf.PutUInt(1 + Integer.BYTES + len);
			buf.PutByte((byte)(cmd & 0xFF));
			buf.PutInt(id);
			buf.PutBuffer(buffer);
		}
		global::SshdSharp.Client.Channel.ClientChannel clientChannel = ClientChannel;
		IoOutputStream asyncIn = clientChannel.AsyncIn;
		writeLock.Lock();
		try {
			SftpMessage msg = lastMessage.GetAndSet(null);
			if (msg != null) {
				msg.WaitUntilSent();
			}
			messages.Put(id, new CompletableFuture<Buffer>());
			IoWriteFuture writeFuture = asyncIn.WriteBuffer(buf).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((future) => {
				if (!future.IsWritten) {
					CompletableFuture<Buffer> reply = messages.Remove(id);
					if (reply != null) {
						reply.Cancel(true);
					}
				}
			}));
			Duration sendTimeout = AbstractSftpClient.SFTP_CLIENT_CMD_TIMEOUT.GetRequired(clientChannel);
			msg = new SftpMessage(id, writeFuture, sendTimeout);
			lastMessage.Set(msg);
			return msg;
		}
		finally {
			writeLock.Unlock();
		}
	}

	public override Buffer Receive(int id) {
		Duration idleTimeout = CoreModuleProperties.IDLE_TIMEOUT.GetRequired(ClientSession);
		if (GenericUtils.IsNegativeOrNull(idleTimeout)) {
			idleTimeout = CoreModuleProperties.IDLE_TIMEOUT.RequiredDefault;
		}
		Buffer result = Receive(id, idleTimeout);
		if (result == null) {
			throw new SshException("Timeout expired while waiting for id=" + id);
		}
		return result;
	}

	public override Buffer Receive(int id, long idleTimeout) {
		return Receive(id, Duration.OfMillis(idleTimeout));
	}

	public override Buffer Receive(int id, Duration idleTimeout) {
		if (!GenericUtils.IsPositive(idleTimeout)) {
			// Immediate check
			CompletableFuture<Buffer> reply = messages.Get(id);
			if (reply != null && reply.IsDone()) {
				messages.Remove(id);
				try {
					return reply.GetNow(null);
				}
				catch (CancellationException e) {
					return null;
				}
				catch (CompletionException e) {
					// Future was completed exceptionally. Should not occur.
					System.Exception t = e.GetCause();
					throw new System.IO.IOException("Reply for request was terminated exceptionally", t);
				}
			}
			return null;
		}
		try {
			if (IsClosing || !IsOpen()) {
				throw new SshException("Channel is being closed");
			}
			CompletableFuture<Buffer> reply = messages.Get(id);
			if (reply == null) {
				return null;
			}
			try {
				return reply.Get(idleTimeout.ToNanos(), TimeUnit.NANOSECONDS);
			}
			finally {
				messages.Remove(id);
			}
		}
		catch (CancellationException e) {
			return null;
		}
		catch (TimeoutException e) {
			return null;
		}
		catch (ExecutionException e) {
			// Future was completed exceptionally. Should not occur.
			System.Exception t = e.GetCause();
			throw new System.IO.IOException("Reply for request was terminated exceptionally", t);
		}
		catch (System.Threading.ThreadInterruptedException e) {
			System.IO.IOException e0 = new InterruptedIOException("Interrupted while waiting for messages");
			e0.InitCause(e);
			throw e0;
		}
	}

	protected internal virtual void Init(global::SshdSharp.Client.Session.ClientSession session, SftpVersionSelector initialVersionSelector, Duration initializationTimeout) {
		int initialVersion = (initialVersionSelector == null) ? SftpConstants.SFTP_V6 : initialVersionSelector.SelectVersion(session, true, SftpConstants.SFTP_V6, SftpSubsystemEnvironment.SUPPORTED_SFTP_VERSIONS);
		ValidateUtils.CheckState(SftpSubsystemEnvironment.SUPPORTED_SFTP_VERSIONS.Contains(initialVersion), "Unsupported initial version selected: %d", initialVersion);
		// Send init packet
		Buffer buf = new ByteArrayBuffer(AbstractSftpClient.INIT_COMMAND_SIZE + SshConstants.SSH_PACKET_HEADER_LEN);
		buf.PutUInt(AbstractSftpClient.INIT_COMMAND_SIZE);
		buf.PutByte(unchecked((byte)SftpConstants.SSH_FXP_INIT));
		buf.PutUInt(initialVersion);
		bool traceEnabled = log.IsTraceEnabled();
		global::SshdSharp.Client.Channel.ClientChannel clientChannel = ClientChannel;
		IoOutputStream asyncIn = clientChannel.AsyncIn;
		if (traceEnabled) {
			log.Trace("init({}) send SSH_FXP_INIT - initial version={}", clientChannel, initialVersion);
		}
		// The initial message from the peer will have the SFTP version number in place of the requestId. So it may
		// appear in positions 3, 4, 5, or 6 in the map. Hence we have to set our future in all these places.
		CompletableFuture<Buffer> reply = new CompletableFuture<Buffer>();
		for (int i = 0; i <= SftpConstants.SFTP_V6; i++) {
			messages.Put(i, reply);
		}
		IoWriteFuture writeFuture = asyncIn.WriteBuffer(buf).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((future) => {
			if (!future.IsWritten) {
				messages.Clear();
				reply.Cancel(true);
			}
		}));
		Buffer buffer;
		try {
			writeFuture.Verify(initializationTimeout);
			if (traceEnabled) {
				log.Trace("init({}) wait for SSH_FXP_INIT respose (timeout={})", clientChannel, initializationTimeout);
			}
			buffer = WaitForInitResponse(reply, initializationTimeout);
		}
		finally {
			messages.Clear();
		}
		HandleInitResponse(buffer);
	}

	protected internal virtual void HandleInitResponse(Buffer buffer) {
		bool traceEnabled = log.IsTraceEnabled();
		SftpResponse response = SftpResponse.Parse(SftpConstants.SSH_FXP_INIT, buffer);
		global::SshdSharp.Client.Channel.ClientChannel clientChannel = ClientChannel;
		int length = response.Length;
		int type = response.Type;
		int id = response.Id;
		if (traceEnabled) {
			log.Trace("handleInitResponse({}) id={} type={} len={}", clientChannel, id, SftpConstants.GetCommandMessageName(type), length);
		}
		switch (type) {
		case SftpConstants.SSH_FXP_VERSION:
			if ((id < SftpConstants.SFTP_V3) || (id > SftpConstants.SFTP_V6)) {
				throw new SshException("Unsupported sftp version " + id);
			}
			versionHolder.Set(id);
			if (traceEnabled) {
				log.Trace("handleInitResponse({}) version={}", clientChannel, versionHolder);
			}
			while (buffer.Available() > 0) {
				string name = buffer.GetString();
				byte[] data = buffer.GetBytes();
				if (traceEnabled) {
					log.Trace("handleInitResponse({}) added extension={}", clientChannel, name);
				}
				extensions.Put(name, data);
			}
			break;
		case SftpConstants.SSH_FXP_STATUS:
			ThrowStatusException(SftpConstants.SSH_FXP_INIT, id, SftpStatus.Parse(response));
			break;
		default:
			System.IO.IOException err = HandleUnexpectedPacket(SftpConstants.SSH_FXP_VERSION, response);
			if (err != null) {
				throw err;
			}
			break;
		}
	}

	protected internal virtual Buffer WaitForInitResponse(CompletableFuture<Buffer> reply, Duration initializationTimeout) {
		ValidateUtils.CheckTrue(GenericUtils.IsPositive(initializationTimeout), "Invalid initialization timeout: %d", initializationTimeout.ToMillis());
		try {
			Buffer buffer = reply.Get(initializationTimeout.ToNanos(), TimeUnit.NANOSECONDS);
			if (IsClosing || !IsOpen()) {
				throw new System.IO.EndOfStreamException("Closing while await init message");
			}
			return buffer;
		}
		catch (CancellationException e) {
			throw new System.IO.EndOfStreamException("Closing while await init message");
		}
		catch (TimeoutException e) {
			throw new SocketTimeoutException("No incoming initialization response received within " + initializationTimeout.ToMillis() + " msec.");
		}
		catch (ExecutionException e) {
			// Future was completed exceptionally. Should not occur.
			System.Exception t = e.GetCause();
			throw new System.IO.IOException("Initialization request was terminated exceptionally", t);
		}
		catch (System.Threading.ThreadInterruptedException e) {
			System.IO.IOException e0 = new InterruptedIOException("Interrupted while waiting for initial reply");
			e0.InitCause(e);
			throw e0;
		}
	}

	/// <param name="selector">The <see cref="SftpVersionSelector"/> to use - ignored if <c>null</c></param>
	/// <returns>The selected version (may be same as current)</returns>
	/// <exception cref="System.IO.IOException">If failed to negotiate</exception>
	public virtual int NegotiateVersion(SftpVersionSelector selector) {
		bool debugEnabled = log.IsDebugEnabled();
		global::SshdSharp.Client.Channel.ClientChannel clientChannel = ClientChannel;
		int current = Version;
		if (selector == null) {
			if (debugEnabled) {
				log.Debug("negotiateVersion({}) no selector to override current={}", clientChannel, current);
			}
			return current;
		}
		Map<string, object> parsed = ParsedServerExtensions;
		Collection<string> extensions = ParserUtils.SupportedExtensions(parsed);
		List<int?> availableVersions;
		if ((GenericUtils.Size(extensions) > 0) && extensions.Contains(SftpConstants.EXT_VERSION_SELECT)) {
			VersionsParser.Versions vers = MapEntryUtils.IsEmpty(parsed) ? null : (VersionsParser.Versions)parsed.Get(SftpConstants.EXT_VERSIONS);
			availableVersions = (vers == null) ? Collections.SingletonList<int?>(current) : vers.ResolveAvailableVersions(current);
		}
		else {
			availableVersions = Collections.SingletonList<int?>(current);
		}
		global::SshdSharp.Client.Session.ClientSession session = ClientSession;
		int selected = selector.SelectVersion(session, false, current, availableVersions);
		if (debugEnabled) {
			log.Debug("negotiateVersion({}) current={} {} -> {}", clientChannel, current, availableVersions, selected);
		}
		if (selected == current) {
			return current;
		}
		if (!availableVersions.Contains(selected)) {
			throw new StreamCorruptedException("Selected version (" + selected + ") not part of available: " + availableVersions);
		}
		string verVal = Strings.ValueOf(selected);
		Buffer buffer = new ByteArrayBuffer(Integer.BYTES + SftpConstants.EXT_VERSION_SELECT.Length + Integer.BYTES + verVal.Length + Byte.SIZE, false);
		buffer.PutString(SftpConstants.EXT_VERSION_SELECT);
		buffer.PutString(verVal);
		CheckCommandStatus(SftpConstants.SSH_FXP_EXTENDED, buffer);
		versionHolder.Set(selected);
		return selected;
	}

	protected internal virtual ChannelSubsystem CreateSftpChannelSubsystem(global::SshdSharp.Client.Session.ClientSession clientSession) {
		return new DefaultSftpClient.SftpChannelSubsystem(this);
	}

	protected internal class SftpChannelSubsystem : ChannelSubsystem {
		protected internal SftpChannelSubsystem(DefaultSftpClient outer_) : base(SftpConstants.SFTP_SUBSYSTEM_NAME) {
			this.outer_ = outer_;
		}

		protected internal override void DoOpen() {
			string systemName = Subsystem;
			global::SshdSharp.Common.Session.Session session = Session;
			bool wantReply = CoreModuleProperties.REQUEST_SUBSYSTEM_REPLY.GetRequired(this).Value;
			Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_REQUEST, global::SshdSharp.Common.Channel.Channel.CHANNEL_SUBSYSTEM.Length + systemName.Length + Integer.SIZE);
			buffer.PutUInt(Recipient);
			buffer.PutString(global::SshdSharp.Common.Channel.Channel.CHANNEL_SUBSYSTEM);
			buffer.PutBoolean(wantReply);
			buffer.PutString(systemName);
			AddPendingRequest(global::SshdSharp.Common.Channel.Channel.CHANNEL_SUBSYSTEM, wantReply);
			WritePacket(buffer);
			SetStreaming(StreamingChannel.Streaming.Async);
			asyncIn = CreateAsyncInput(session);
			SetOut(CreateStdOutputStream(session));
			SetErr(CreateErrOutputStream(session));
		}

		internal sealed class ChannelAsyncOutputStream_1 : ChannelAsyncOutputStream {
			internal ChannelAsyncOutputStream_1(DefaultSftpClient.SftpChannelSubsystem outer_, global::SshdSharp.Common.Channel.Channel base0_, byte base1_) : base(base0_, base1_) {
				this.outer_ = outer_;
			}

			protected internal override CloseFuture DoCloseGracefully() {
				DefaultCloseFuture result = new DefaultCloseFuture(outer_.ChannelId, futureLock);
				CloseFuture packetsWritten = base.DoCloseGracefully();
				packetsWritten.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((p) => {
					try {
						// The channel writes EOF directly through the SSH session
						IoWriteFuture eofSent = outer_.SendEof();
						if (eofSent != null) {
							eofSent.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((f) => result.SetClosed()));
							return;
						}
					}
					catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
						outer_.Session.ExceptionCaught(e);
					}
					result.SetClosed();
				}));
				return result;
			}

			internal readonly DefaultSftpClient.SftpChannelSubsystem outer_;
		}

		protected internal virtual ChannelAsyncOutputStream CreateAsyncInput(global::SshdSharp.Common.Session.Session session) {
			return new ChannelAsyncOutputStream_1(this, this, SshConstants.SSH_MSG_CHANNEL_DATA);
		}

		internal sealed class OutputStream_2 : OutputStream {
			internal OutputStream_2(DefaultSftpClient.SftpChannelSubsystem outer_) {
				this.outer_ = outer_;
			}

			internal readonly byte[] singleByte = new byte[1];

			public override void Write(int b) {
				lock (singleByte) {
					singleByte[0] = (byte)b;
					Write(singleByte);
				}
			}

			public override void Write(byte[] b, int off, int len) {
				outer_.outer_.Data(b, off, len);
			}

			internal readonly DefaultSftpClient.SftpChannelSubsystem outer_;
		}

		protected internal virtual OutputStream CreateStdOutputStream(global::SshdSharp.Common.Session.Session session) {
			return new OutputStream_2(this);
		}

		internal sealed class OutputStream_3 : OutputStream {
			internal OutputStream_3(DefaultSftpClient.SftpChannelSubsystem outer_) {
				this.outer_ = outer_;
			}

			internal readonly byte[] singleByte = new byte[1];

			public override void Write(int b) {
				lock (singleByte) {
					singleByte[0] = (byte)b;
					Write(singleByte);
				}
			}

			public override void Write(byte[] b, int off, int len) {
				outer_.outer_.ErrorData(b, off, len);
			}

			internal readonly DefaultSftpClient.SftpChannelSubsystem outer_;
		}

		protected internal virtual OutputStream CreateErrOutputStream(global::SshdSharp.Common.Session.Session session) {
			return new OutputStream_3(this);
		}

		internal readonly DefaultSftpClient outer_;
	}

	private void Init_() {
		exposedExtensions = Collections.UnmodifiableNavigableMap<string, byte[]>(extensions);
	}
}
