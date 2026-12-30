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
namespace SshdSharp.Common.Channel;

using Sharpen;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelPipedInputStream : InputStream, ChannelPipedSink {
	private readonly LocalWindow localWindow;

	private readonly byte[] b = new byte[1];

	private readonly AtomicBoolean open = new AtomicBoolean(true);

	private readonly Lock @lock = new ReentrantLock();

	private Condition dataAvailable;

	/*
	 * {@link ChannelPipedOutputStream} is already closed and so we will not receive additional data. This is different
	 * from the {@link #isOpen()}, which indicates that the reader of this {@link InputStream} will not be reading data
	 * any more.
	 */
	private readonly AtomicBoolean writerClosed = new AtomicBoolean(false);

	private Buffer buffer = new ByteArrayBuffer();

	private long timeout;

	public ChannelPipedInputStream(PropertyResolver resolver, LocalWindow localWindow) : this(localWindow, CoreModuleProperties.WINDOW_TIMEOUT.GetRequired(resolver)) {
	}

	public ChannelPipedInputStream(LocalWindow localWindow, Duration windowTimeout) : this(localWindow, Objects.RequireNonNull<Duration>(windowTimeout, "No window timeout provided").ToMillis()) {
	}

	public ChannelPipedInputStream(LocalWindow localWindow, long windowTimeout) {
		Init_();
		this.localWindow = Objects.RequireNonNull<LocalWindow>(localWindow, "No local window provided");
		this.timeout = windowTimeout;
	}

	public virtual bool IsOpen() {
		return open.Get();
	}

	public virtual void SetTimeout(long timeout) {
		this.timeout = timeout;
	}

	public virtual long GetTimeout() {
		return timeout;
	}

	public override int Available() {
		@lock.Lock();
		try {
			if (!IsOpen()) {
				return 0;
			}
			int avail = buffer.Available();
			if (avail == 0 && writerClosed.Get()) {
				return -1;
			}
			return avail;
		}
		finally {
			@lock.Unlock();
		}
	}

	public override int Read() {
		lock (b) {
			int l = Read(b, 0, 1);
			if (l == -1) {
				return -1;
			}
			return b[0] & 0xff;
		}
	}

	public override int Read(byte[] b, int off, int len) {
		if (len == 0) {
			return 0;
		}
		long startTime = JavaSystem.CurrentTimeMillis();
		@lock.Lock();
		try {
			for (int index = 0; ; index++) {
				if (!IsOpen()) {
					throw new System.IO.IOException("Closed");
				}
				if (buffer.Available() > 0) {
					break;
				}
				if (writerClosed.Get()) {
					return -1;
					// no more data to read
				}
				try {
					if (timeout > 0L) {
						long remaining = timeout - (JavaSystem.CurrentTimeMillis() - startTime);
						if (remaining <= 0) {
							throw new SocketException("Timeout (" + timeout + ") exceeded after " + index + " cycles");
						}
						dataAvailable.Await(remaining, TimeUnit.MILLISECONDS);
					}
					else {
						dataAvailable.Await();
					}
				}
				catch (System.Threading.ThreadInterruptedException e) {
					throw (System.IO.IOException)(new InterruptedIOException("Interrupted at cycle #" + index + " while waiting for data to become available")).InitCause(e);
				}
			}
			if (len > buffer.Available()) {
				len = buffer.Available();
			}
			buffer.GetRawBytes(b, off, len);
			if (buffer.Available() == 0) {
				buffer = new ByteArrayBuffer();
			}
			else if (buffer.Rpos() > localWindow.GetPacketSize()) {
				buffer.Compact();
			}
		}
		finally {
			@lock.Unlock();
		}
		if (localWindow.IsOpen()) {
			localWindow.Release(len);
		}
		return len;
	}

	public virtual void Eof() {
		@lock.Lock();
		try {
			writerClosed.Set(true);
			if (buffer != null && buffer.Available() == 0) {
				buffer = new ByteArrayBuffer();
			}
			dataAvailable.SignalAll();
		}
		finally {
			@lock.Unlock();
		}
	}

	public override void Close() {
		@lock.Lock();
		try {
			open.Set(false);
			buffer = null;
			dataAvailable.SignalAll();
		}
		finally {
			@lock.Unlock();
		}
	}

	public virtual void Receive(byte[] bytes, int off, int len) {
		@lock.Lock();
		try {
			if (writerClosed.Get() || !IsOpen()) {
				throw new System.IO.IOException("Pipe closed");
			}
			buffer.PutRawBytes(bytes, off, len);
			dataAvailable.SignalAll();
		}
		finally {
			@lock.Unlock();
		}
	}

	private void Init_() {
		dataAvailable = @lock.NewCondition();
	}
}
