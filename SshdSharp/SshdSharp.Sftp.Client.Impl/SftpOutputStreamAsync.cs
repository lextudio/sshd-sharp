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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISession = SshdSharp.Common.Session.ISession;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientHolder = SshdSharp.Sftp.Client.ISftpClientHolder;
using OutputStreamWithChannel = SshdSharp.Common.Util.Io.Output.OutputStreamWithChannel;
using PacketBuffer = SshdSharp.Common.Session.Helpers.PacketBuffer;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SftpException = SshdSharp.Sftp.Common.SftpException;
using SftpMessage = SshdSharp.Sftp.Client.SftpMessage;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Implements an output stream for a given remote file</summary>
public class SftpOutputStreamAsync : OutputStreamWithChannel, ISftpClientHolder {
	protected internal readonly Logger log;

	protected internal readonly byte[] bb = new byte[1];

	protected internal readonly int bufferSize;

	protected internal Buffer buffer;

	protected internal ISftpClient.CloseableHandle handle;

	protected internal long offset;

	protected internal readonly Deque<SftpAckData> pendingAcks = new LinkedList<SftpAckData>();

	private readonly AbstractSftpClient clientInstance;

	private readonly string path;

	private readonly byte[] handleId;

	private readonly bool ownsHandle;

	private readonly Buffer[] bufferPool = new Buffer[2];

	private readonly int packetSize;

	private readonly int sftpPreamble;

	private readonly bool usePacket;

	private int nextBuffer;

	private SftpMessage lastMsg;

	/// <summary>Creates a new stream to write data to a remote file.</summary>
	/// <param name="client"><see cref="AbstractSftpClient"/> to use for writing data</param>
	/// <param name="bufferSize">
	/// SFTP packet length to use. Most servers have a limit of 256kB. If zero, the stream picks a
	///                     size such that each SFTP packet fits into a single SSH packet, i.e., roughly 32kB.
	/// </param>
	/// <param name="path">remote path to write to</param>
	/// <param name="mode"><see cref="ISftpClient.OpenMode"/>s for opening the file.</param>
	/// <exception cref="System.IO.IOException">if the remote file cannot be opened</exception>
	public SftpOutputStreamAsync(AbstractSftpClient client, int bufferSize, string path, Collection<ISftpClient.OpenMode> mode) : this(client, bufferSize, path, client.Open(path, mode), true) {
	}

	/// <summary>Creates a new stream to write data to a remote file.</summary>
	/// <param name="client"><see cref="AbstractSftpClient"/> to use for writing data</param>
	/// <param name="bufferSize">
	/// SFTP packet length to use. Most servers have a limit of 256kB. If zero, the stream picks a size
	///                   such that each SFTP packet fits into a single SSH packet, i.e., roughly 32kB.
	/// </param>
	/// <param name="handle">
	/// <see cref="ISftpClient.CloseableHandle"/> of the remote file to write to; will be closed when this output stream
	///                   is closed
	/// </param>
	public SftpOutputStreamAsync(AbstractSftpClient client, int bufferSize, string path, ISftpClient.CloseableHandle handle) : this(client, bufferSize, path, handle, true) {
	}

	/// <summary>Creates a new stream to write data to a remote file.</summary>
	/// <param name="client"><see cref="AbstractSftpClient"/> to use for writing data</param>
	/// <param name="bufferSize">
	/// SFTP packet length to use. Most servers have a limit of 256kB. If zero, the stream picks a
	///                    size such that each SFTP packet fits into a single SSH packet, i.e., roughly 32kB.
	/// </param>
	/// <param name="handle"><see cref="ISftpClient.CloseableHandle"/> of the remote file to write to</param>
	/// <param name="closeHandle">whether to close the <c>handle</c> when this output stream is closed</param>
	public SftpOutputStreamAsync(AbstractSftpClient client, int bufferSize, string path, ISftpClient.CloseableHandle handle, bool closeHandle) {
		this.log = LoggerFactory.GetLogger(this.GetType());
		this.clientInstance = Objects.RequireNonNull<AbstractSftpClient>(client, "No SFTP client instance");
		this.path = path;
		this.handle = handle;
		this.handleId = this.handle.Identifier;
		// SFTP WRITE packet header:
		// 9 = length + type + sftp request id
		// 4 = handle length
		// handle bytes
		// 8 = file offset
		// 4 = length of actual data
		this.sftpPreamble = 9 + 4 + handleId.Length + 8 + 4;
		this.ownsHandle = closeHandle;
		this.packetSize = (int)client.Channel.RemoteWindow.PacketSize;
		int bufSize = bufferSize;
		if (bufSize == 0) {
			bufSize = packetSize;
		}
		else {
			ValidateUtils.CheckTrue(bufferSize >= ISftpClient.MinWriteBufferSize, "SFTP write buffer too small: %d < %d", bufferSize, ISftpClient.MinWriteBufferSize);
			bufSize += sftpPreamble;
		}
		this.usePacket = bufSize <= packetSize;
		if (usePacket) {
			// 9 = SSH_MSG_CHANNEL_DATA + recipient channel + length (RFC 4254); length <= packet size
			bufSize += 9;
		}
		this.bufferSize = bufSize;
	}

	public AbstractSftpClient Client => clientInstance;

	public virtual void SetOffset(long offset) {
		this.offset = offset;
	}

	/// <summary>The remotely accessed file path</summary>
	/// <value>Remote file path</value>
	public string Path => path;

	public override bool IsOpen() {
		return (handle != null) && handle.IsOpen();
	}

	public override void Write(int b) {
		bb[0] = (byte)b;
		Write(bb, 0, 1);
	}

	public override void Write(byte[] b, int off, int len) {
		ByteArrayInputStream @in = new ByteArrayInputStream(b, off, len);
		InternalTransfer(new SftpOutputStreamAsync.ByteInputLambda((arg0, arg1, arg2) => @in.Read(arg0, arg1, arg2)), false);
	}

	public virtual long TransferFrom(InputStream stream) {
		return InternalTransfer(new SftpOutputStreamAsync.ByteInputLambda((arg0, arg1, arg2) => stream.Read(arg0, arg1, arg2)), true);
	}

	public virtual long TransferFrom(ReadableByteChannel stream, long count) {
		return InternalTransfer(new SftpOutputStreamAsync.ChannelReader(stream, count), false);
	}

	private Buffer GetBuffer(ISession session) {
		Buffer buf = bufferPool[nextBuffer];
		if (buf == null) {
			if (nextBuffer == 1 && lastMsg != null && lastMsg.Future.IsDone) {
				// No need to allocate a second buffer, we may re-use the 0 buffer
				nextBuffer = 0;
				buf = bufferPool[0];
			}
			else {
				if (usePacket) {
					buf = session.CreateBuffer(SshConstants.SshMsgChannelData, bufferSize);
				}
				else {
					buf = new ByteArrayBuffer(bufferSize, false);
				}
				bufferPool[nextBuffer] = buf;
			}
		}
		nextBuffer ^= 1;
		int hdr;
		if (buf is PacketBuffer) {
			// 9 = SshConstants.SSH_MSG_CHANNEL_DATA + recipient channel + length (RFC 4254)
			hdr = SshConstants.SshPacketHeaderLen + 9 + sftpPreamble;
		}
		else {
			// Only the SFTP header. The channel will split this large SFTP packet into smaller SSH packets anyway, and
			// allocate its own SSH_MSG_CHANNEL_DATA packets. (Larger SFTP packets may result in less ACKs, but involve
			// copying buffers around.)
			hdr = sftpPreamble;
		}
		buf.Rpos(hdr);
		buf.Wpos(hdr);
		return buf;
	}

	[Sharpen.JavaName("ByteInput")]
	internal interface IByteInput {
		int Read(byte[] buffer, int offset, int length);
	}

	internal sealed class ByteInputLambda(System.Func<byte[], int, int, int> body) : IByteInput {
		public int Read(byte[] a0, int a1, int a2) {
			return body(a0, a1, a2);
		}
	}

	internal class ChannelReader : SftpOutputStreamAsync.IByteInput {
		internal readonly ReadableByteChannel src;

		internal long stillToRead;

		internal ChannelReader(ReadableByteChannel src, long toRead) {
			this.src = src;
			this.stillToRead = toRead;
		}

		public virtual int Read(byte[] buffer, int offset, int length) {
			if (stillToRead <= 0) {
				return -1;
			}
			ByteBuffer wrap = ByteBuffer.Wrap(buffer, offset, (int)JavaMath.Min(length, stillToRead));
			int actuallyRead = src.Read(wrap);
			if (actuallyRead < 0) {
				// EOF.
				stillToRead = 0;
				return -1;
			}
			stillToRead -= actuallyRead;
			return actuallyRead;
		}
	}

	private long InternalTransfer(SftpOutputStreamAsync.IByteInput stream, bool forceFlush) {
		ISftpClient client = Client;
		ISession session = client.Session;
		bool traceEnabled = log.IsTraceEnabled();
		long writtenCount = 0;
		bool eof = false;
		do {
			if (buffer == null) {
				buffer = GetBuffer(session);
			}
			int pos = buffer.Wpos();
			int off = pos;
			int toRead = bufferSize - off;
			while (toRead > 0) {
				int n = stream.Read(buffer.Array(), off, toRead);
				if (n < 0) {
					eof = true;
					break;
				}
				off += n;
				toRead -= n;
			}
			writtenCount += off - pos;
			buffer.Wpos(off);
			if (off == bufferSize || eof && forceFlush && buffer.Available() > 0) {
				if (traceEnabled) {
					log.Trace("write({}) flush after {} bytes", this, writtenCount);
				}
				InternalFlush();
			}
		} while (!eof);
		return writtenCount;
	}

	public override void Flush() {
		if (!IsOpen()) {
			throw new System.IO.IOException("flush(" + Path + ") stream is closed");
		}
		if (buffer != null && buffer.Available() > 0) {
			InternalFlush();
		}
		if (lastMsg != null) {
			lastMsg.WaitUntilSent();
			lastMsg = null;
		}
	}

	private void InternalFlush() {
		if (!IsOpen()) {
			throw new System.IO.IOException("flush(" + Path + ") stream is closed");
		}
		bool debugEnabled = log.IsDebugEnabled();
		AbstractSftpClient client = Client;
		for (int ackIndex = 1; ; ackIndex++) {
			SftpAckData ack = pendingAcks.Peek();
			if (ack == null) {
				if (debugEnabled && ackIndex > 1) {
					log.Debug("flush({}) processed {} pending writes", this, ackIndex - 1);
				}
				break;
			}
			if (debugEnabled) {
				log.Debug("flush({}) waiting for ack #{}: {}", this, ackIndex, ack);
			}
			Buffer buf = client.Receive(ack.id, Duration.ZERO);
			if (buf == null) {
				if (debugEnabled) {
					log.Debug("flush({}) no response for ack #{}: {}", this, ackIndex, ack);
				}
				break;
			}
			if (debugEnabled) {
				log.Debug("flush({}) processing ack #{}: {}", this, ackIndex, ack);
			}
			pendingAcks.RemoveFirst();
			CheckStatus(client, buf);
		}
		Buffer currentData = buffer;
		buffer = null;
		if (currentData == null) {
			if (debugEnabled) {
				log.Debug("flush({}) no pending buffer to flush", this);
			}
			return;
		}
		int avail = currentData.Available();
		if (avail == 0) {
			if (debugEnabled) {
				log.Debug("flush({}) no pending data in buffer to flush", this);
			}
			return;
		}
		long currentOffset = offset;
		offset += avail;
		int wpos = currentData.Wpos();
		// 4 = handle length
		// handle bytes
		// 8 = file offset
		// 4 = length of actual data
		currentData.Rpos(currentData.Rpos() - 16 - handleId.Length);
		currentData.Wpos(currentData.Rpos());
		currentData.PutBytes(handleId);
		currentData.PutLong(currentOffset);
		currentData.PutUInt(avail);
		currentData.Wpos(wpos);
		if (lastMsg != null) {
			lastMsg.WaitUntilSent();
		}
		lastMsg = client.Write(SftpConstants.SshFxpWrite, currentData);
		SftpAckData ack_1 = new SftpAckData(lastMsg.Id, currentOffset, avail);
		if (debugEnabled) {
			log.Debug("flush({}) enqueue pending ack={}", this, ack_1);
		}
		pendingAcks.Add(ack_1);
	}

	private void CheckStatus(AbstractSftpClient client, Buffer buf) {
		if (buf.Available() >= 13) {
			int rpos = buf.Rpos();
			buf.Rpos(rpos + 4);
			// Skip length
			int cmd = buf.GetUByte();
			if (cmd != SftpConstants.SshFxpStatus) {
				throw new SftpException(SftpConstants.SshFxBadMessage, "Unexpected SFTP response; expected SSH_FXP_STATUS but got " + SftpConstants.GetCommandMessageName(cmd));
			}
			buf.Rpos(rpos + 9);
			// Skip ahead until after the id
			if (buf.GetInt() == SftpConstants.SshFxOk) {
				return;
			}
			// Reset and do the full parse
			buf.Rpos(rpos);
		}
		SftpResponse response = SftpResponse.Parse(SftpConstants.SshFxpWrite, buf);
		client.CheckResponseStatus(SftpConstants.SshFxpWrite, response.Id, SftpStatus.Parse(response));
	}

	public override void Close() {
		if (!IsOpen()) {
			return;
		}
		try {
			bool debugEnabled = log.IsDebugEnabled();
			try {
				int pendingSize = (buffer == null) ? 0 : buffer.Available();
				if (pendingSize > 0) {
					if (debugEnabled) {
						log.Debug("close({}) flushing {} pending bytes", this, pendingSize);
					}
					InternalFlush();
				}
				if (lastMsg != null) {
					lastMsg.WaitUntilSent();
					lastMsg = null;
				}
				Duration idleTimeout = CoreModuleProperties.IdleTimeout.GetRequired(Client.ClientSession);
				if (GenericUtils.IsNegativeOrNull(idleTimeout)) {
					idleTimeout = CoreModuleProperties.IdleTimeout.RequiredDefault;
				}
				AbstractSftpClient client = Client;
				for (int ackIndex = 1; !pendingAcks.IsEmpty(); ackIndex++) {
					SftpAckData ack = pendingAcks.RemoveFirst();
					if (debugEnabled) {
						log.Debug("close({}) processing ack #{}: {}", this, ackIndex, ack);
					}
					Buffer buf = client.Receive(ack.id, idleTimeout);
					if (buf == null) {
						log.Debug("close({}) no ack response for {}", this, ack);
						break;
					}
					if (debugEnabled) {
						log.Debug("close({}) processing ack #{} response for {}", this, ackIndex, ack);
					}
					CheckStatus(client, buf);
				}
			}
			finally {
				if (ownsHandle) {
					if (debugEnabled) {
						log.Debug("close({}) closing file handle", this);
					}
					handle.Close();
				}
			}
		}
		finally {
			handle = null;
			buffer = null;
			bufferPool[0] = null;
			bufferPool[1] = null;
			lastMsg = null;
		}
	}

	public override string ToString() {
		ISftpClient client = Client;
		return this.GetType().GetSimpleName() + "[" + client.Session + "]" + "[" + Path + "]";
	}

	ISftpClient ISftpClientHolder.Client => Client;
}
