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
using IChannel = SshdSharp.Common.Channel.IChannel;
using ISession = SshdSharp.Common.Session.ISession;
using ISftpClient = SshdSharp.Sftp.Client.ISftpClient;
using ISftpClientHolder = SshdSharp.Sftp.Client.ISftpClientHolder;
using ISubsystemClient = SshdSharp.Client.Subsystem.ISubsystemClient;
using InputStreamWithChannel = SshdSharp.Common.Util.Io.Input.InputStreamWithChannel;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using SftpConstants = SshdSharp.Sftp.Common.SftpConstants;
using SshConstants = SshdSharp.Common.SshConstants;

public class SftpInputStreamAsync : InputStreamWithChannel, ISftpClientHolder {
	[Sharpen.JavaName("MIN_BUFFER_SIZE")] private const int MinBufferSize = 8 * 1024;

	protected internal readonly Logger log;

	protected internal readonly byte[] bb = new byte[1];

	protected internal readonly long fileSize;

	protected internal Buffer buffer;

	protected internal ISftpClient.CloseableHandle handle;

	protected internal long requestOffset;

	protected internal long clientOffset;

	protected internal readonly Deque<SftpAckData> pendingReads = new LinkedList<SftpAckData>();

	protected internal bool eofIndicator;

	protected internal int bufferSize;

	protected internal int maxReceived;

	protected internal long shortReads;

	protected internal bool bufferAdjusted;

	private readonly AbstractSftpClient clientInstance;

	private readonly string path;

	private readonly bool ownsHandle;

	public SftpInputStreamAsync(AbstractSftpClient client, int bufferSize, string path, Collection<ISftpClient.OpenMode> mode) : this(client, bufferSize, 0, client.Stat(path).GetSize(), path, client.Open(path, mode)) {
	}

	public SftpInputStreamAsync(AbstractSftpClient client, int bufferSize, long clientOffset, long fileSize, string path, ISftpClient.CloseableHandle handle) : this(client, bufferSize, clientOffset, fileSize, path, handle, true) {
	}

	public SftpInputStreamAsync(AbstractSftpClient client, int bufferSize, long clientOffset, long fileSize, string path, ISftpClient.CloseableHandle handle, bool closeHandle) {
		this.log = LoggerFactory.GetLogger(this.GetType());
		this.clientInstance = Objects.RequireNonNull<AbstractSftpClient>(client, "No SFTP client instance");
		this.path = path;
		this.handle = handle;
		this.ownsHandle = closeHandle;
		this.bufferSize = bufferSize;
		this.requestOffset = clientOffset;
		this.clientOffset = clientOffset;
		this.fileSize = fileSize;
	}

	public AbstractSftpClient Client => clientInstance;

	/// <summary>The remotely accessed file path</summary>
	/// <value>Remote file path</value>
	public string Path => path;

	/// <summary>Check if the stream is at EOF</summary>
	/// <value><c>true</c> if all the data has been consumer</value>
	public virtual bool IsEof => eofIndicator && HasNoData();

	public override bool IsOpen() {
		return (handle != null) && handle.IsOpen();
	}

	public override int Read() {
		int read = Read(bb, 0, 1);
		if (read > 0) {
			return bb[0] & 0xFF;
		}
		return read;
	}

	public override int Read(byte[] b, int off, int len) {
		if (!IsOpen()) {
			throw new System.IO.IOException("read(" + Path + ") stream closed");
		}
		AtomicInteger offset = new AtomicInteger(off);
		int res = (int)DoRead(len, new SftpInputStreamAsync.BufferConsumerLambda((buf) => {
			int l = buf.Available();
			buf.GetRawBytes(b, offset.GetAndAdd(l), l);
		}));
		if (res == 0 && eofIndicator && HasNoData()) {
			res = -1;
		}
		return res;
	}

	public virtual long TransferTo(long len, WritableByteChannel @out) {
		if (!IsOpen()) {
			throw new System.IO.IOException("transferTo(" + Path + ") stream closed");
		}
		long numXfered = DoRead(len, new SftpInputStreamAsync.BufferConsumerLambda((buf) => {
			ByteBuffer bb = ByteBuffer.Wrap(buf.Array(), buf.Rpos(), buf.Available());
			while (bb.HasRemaining()) {
				@out.Write(bb);
			}
		}));
		if (log.IsDebugEnabled()) {
			log.Debug("transferTo({}) transferred {}/{} bytes", this, numXfered, len);
		}
		return numXfered;
	}

	public override long TransferTo(OutputStream @out) {
		if (!IsOpen()) {
			throw new System.IO.IOException("transferTo(" + Path + ") stream closed");
		}
		long numXfered = DoRead(Long.MAX_VALUE, new SftpInputStreamAsync.BufferConsumerLambda((buf) => @out.Write(buf.Array(), buf.Rpos(), buf.Available())));
		if (log.IsDebugEnabled()) {
			log.Debug("transferTo({}) transferred {} bytes", this, numXfered);
		}
		return numXfered;
	}

	[Sharpen.JavaName("BufferConsumer")]
	internal interface IBufferConsumer {
		void Consume(Buffer buffer);
	}

	internal sealed class BufferConsumerLambda(System.Action<Buffer> body) : IBufferConsumer {
		public void Consume(Buffer a0) {
			body(a0);
		}
	}

	private long DoRead(long max, SftpInputStreamAsync.IBufferConsumer consumer) {
		long orgOffset = clientOffset;
		while (max > 0) {
			if (HasNoData()) {
				if (eofIndicator) {
					break;
				}
				bool backtracked = false;
				if (!pendingReads.IsEmpty()) {
					backtracked = FillData();
				}
				if (!eofIndicator && !backtracked) {
					// Do not send additional requests if we had missing data that we had to fetch synchronously, and we
					// do have more outstanding requests to avoid jumping back and forth in the file all the time.
					SendRequests();
				}
			}
			else {
				int nb = (int)JavaMath.Min(max, buffer.Available());
				consumer.Consume(new ByteArrayBuffer(buffer.Array(), buffer.Rpos(), nb));
				buffer.Rpos(buffer.Rpos() + nb);
				clientOffset += nb;
				max -= nb;
			}
		}
		return clientOffset - orgOffset;
	}

	public override long Skip(long n) {
		if (!IsOpen()) {
			throw new System.IO.IOException("skip(" + Path + ") stream closed");
		}
		if ((clientOffset == 0L) && pendingReads.IsEmpty()) {
			if (log.IsDebugEnabled()) {
				log.Debug("skip({}) virtual skip of {} bytes", this, n);
			}
			requestOffset = n;
			clientOffset = n;
			return n;
		}
		return base.Skip(n);
	}

	protected internal virtual bool HasNoData() {
		return (buffer == null) || (buffer.Available() == 0);
	}

	protected internal virtual void SendRequests() {
		AbstractSftpClient client = Client;
		IChannel channel = client.Channel;
		LocalWindow localWindow = channel.LocalWindow;
		long windowSize = localWindow.MaxSize;
		ISession session = ((ISubsystemClient)client).Session;
		byte[] id = handle.Identifier;
		bool debugEnabled = log.IsTraceEnabled();
		if (fileSize > 0 && requestOffset > fileSize) {
			// We'd be issuing requests for reading beyond the expected EOF. Do that only one by one.
			if (!pendingReads.IsEmpty()) {
				return;
			}
			// Beyond the expected file size we do single sequential requests; no ahead of time requests.
			// Hence the requestOffset is always just beyond the current buffer. If the initial position
			// is beyond the file size, buffer may still be null here.
			requestOffset = clientOffset + (buffer != null ? buffer.Available() : 0);
		}
		while (pendingReads.Size() < JavaMath.Max(1, windowSize / bufferSize)) {
			Buffer buf = session.CreateBuffer(SshConstants.SshMsgChannelData, 23 + 16 + id.Length);
			buf.Rpos(23);
			buf.Wpos(23);
			buf.PutBytes(id);
			buf.PutLong(requestOffset);
			buf.PutUInt(bufferSize);
			int reqId = client.Send(SftpConstants.SshFxpRead, buf);
			SftpAckData ack = new SftpAckData(reqId, requestOffset, bufferSize);
			if (debugEnabled) {
				log.Debug("sendRequests({}) enqueue pending ack: {}", this, ack);
			}
			pendingReads.Add(ack);
			requestOffset += bufferSize;
			if (fileSize > 0 && requestOffset > fileSize) {
				break;
			}
		}
	}

	protected internal virtual bool FillData() {
		SftpAckData ack = pendingReads.PollFirst();
		bool traceEnabled = log.IsTraceEnabled();
		bool debugEnabled = log.IsDebugEnabled();
		if (ack == null) {
			if (traceEnabled) {
				log.Trace("fillData({}) no pending ack", this);
			}
			return false;
		}
		if (traceEnabled) {
			log.Trace("fillData({}) process ack={}", this, ack);
		}
		bool alreadyEof = eofIndicator;
		PollBuffer(ack);
		if (!alreadyEof && clientOffset < ack.offset) {
			shortReads++;
			// We are missing some data: request it synchronously to fill the gap.
			int nb = (int)(ack.offset - clientOffset);
			byte[] data = new byte[nb + buffer.Available()];
			if (traceEnabled) {
				log.Trace("fillData({}) reading {} bytes", this, nb);
			}
			AtomicReference<bool?> eof = new AtomicReference<bool?>();
			ISftpClient client = Client;
			int cur = 0;
			while (cur < nb) {
				int dlen = client.Read(handle, clientOffset + cur, data, cur, nb - cur, eof);
				if (dlen > 0) {
					cur += dlen;
				}
				bool? eofSignal = eof.GetAndSet(null);
				if ((dlen < 0) || ((eofSignal != null) && eofSignal.BooleanValue())) {
					eofIndicator = true;
					break;
				}
			}
			if (debugEnabled) {
				log.Debug("fillData({}) read {} of {} bytes - EOF={}", this, cur, nb, eofIndicator);
			}
			if (cur == 0) {
				// Got no data but an EOF. File got shorter? Prepare an empty buffer.
				buffer.Rpos(buffer.Wpos());
			}
			else if (cur < nb) {
				// Could not fill the gap, got an EOF. Use just the data we got now.
				buffer = new ByteArrayBuffer(data, 0, cur);
			}
			else {
				// cur == nb: Gap filled.
				buffer.GetRawBytes(data, cur, buffer.Available());
				buffer = new ByteArrayBuffer(data);
			}
			if (!eofIndicator && !bufferAdjusted) {
				int newBufferSize = AdjustBufferIfNeeded(bufferSize, shortReads, maxReceived, ack.offset - clientOffset);
				if (newBufferSize > 0 && newBufferSize < bufferSize) {
					int originalSize = bufferSize;
					bufferSize = newBufferSize;
					bufferAdjusted = true;
					if (debugEnabled) {
						log.Debug("adjustBufferIfNeeded({}) changing SFTP buffer size: {} -> {}", this, originalSize, bufferSize);
					}
				}
				else if (newBufferSize > bufferSize) {
					throw new System.InvalidOperationException("New buffer size " + newBufferSize + " > existing size " + bufferSize);
				}
			}
			return !pendingReads.IsEmpty();
		}
		return false;
	}

	/// <summary>
	/// Dynamically adjust the SFTP buffer size, if it is too large. Although it is possible to reduce the buffer size to
	/// a single byte, in practice some sane lower limit (like, 8kB) should be maintained.
	/// </summary>
	/// <param name="currentBufferSize">the current SFTP buffer size</param>
	/// <param name="nOfShortReads">the number of short reads so far</param>
	/// <param name="maxBufferReceived">the maximum number of bytes the server returned in any previous read request</param>
	/// <param name="gap">the size of the gap just filled</param>
	/// <returns>a new buffer size in the range [1..currentBufferSize].</returns>
	protected internal virtual int AdjustBufferIfNeeded(int currentBufferSize, long nOfShortReads, int maxBufferReceived, long gap) {
		if (currentBufferSize > MinBufferSize && nOfShortReads > 4) {
			return JavaMath.Max(MinBufferSize, maxBufferReceived);
		}
		return currentBufferSize;
	}

	protected internal virtual void PollBuffer(SftpAckData ack) {
		if (log.IsTraceEnabled()) {
			log.Trace("pollBuffer({}) polling ack={}", this, ack);
		}
		AbstractSftpClient client = Client;
		SftpResponse response = client.Response(SftpConstants.SshFxpRead, ack.id);
		if (log.IsDebugEnabled()) {
			log.Debug("pollBuffer({}) response={} for ack={} - len={}", this, response.Type, ack, response.Length);
		}
		AtomicReference<bool?> eofSignalled = new AtomicReference<bool?>();
		Buffer buf = client.CheckDataResponse(ack, response, eofSignalled);
		if (buf == null) {
			eofIndicator = true;
		}
		else {
			maxReceived = JavaMath.Max(buf.Available(), maxReceived);
			bool? eof = eofSignalled.Get();
			if (eof != null && eof.BooleanValue()) {
				eofIndicator = true;
			}
			this.buffer = buf;
		}
	}

	public override void Close() {
		if (!IsOpen()) {
			return;
		}
		try {
			bool debugEnabled = log.IsDebugEnabled();
			try {
				for (int ackIndex = 1; !pendingReads.IsEmpty(); ackIndex++) {
					SftpAckData ack = pendingReads.RemoveFirst();
					if (debugEnabled) {
						log.Debug("close({}) process ack #{}: {}", this, ackIndex, ack);
					}
					PollBuffer(ack);
				}
			}
			finally {
				if (ownsHandle) {
					if (debugEnabled) {
						log.Debug("close({}) closing file handle; {} short reads", this, shortReads);
					}
					handle.Close();
				}
			}
		}
		finally {
			handle = null;
		}
	}

	public override string ToString() {
		ISftpClient client = Client;
		return this.GetType().GetSimpleName() + "[" + client.Session + "]" + "[" + Path + "]";
	}

	ISftpClient ISftpClientHolder.Client => Client;
}
