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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using CancelOption = SshdSharp.Common.Future.CancelOption;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using IoInputStream = SshdSharp.Common.Io.IoInputStream;
using IoReadFuture = SshdSharp.Common.Io.IoReadFuture;
using ReadPendingException = SshdSharp.Common.Io.ReadPendingException;
using Readable = SshdSharp.Common.Util.Readable;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Session = SshdSharp.Common.Session.Session;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ChannelAsyncInputStream : AbstractCloseable, IoInputStream, ChannelHolder {
	private readonly Channel channelInstance;

	private readonly Buffer buffer = new ByteArrayBuffer();

	private readonly object readFutureId;

	private ChannelAsyncInputStream.IoReadFutureImpl pending;

	public ChannelAsyncInputStream(Channel channel) {
		this.channelInstance = Objects.RequireNonNull<Channel>(channel, "No channel");
		this.readFutureId = ToString();
	}

	public virtual Channel GetChannel() {
		return channelInstance;
	}

	public virtual void Write(Readable src) {
		lock (buffer) {
			buffer.PutBuffer(src);
		}
		DoRead(true);
	}

	public virtual IoReadFuture Read(Buffer buf) {
		ChannelAsyncInputStream.IoReadFutureImpl future = new ChannelAsyncInputStream.IoReadFutureImpl(readFutureId, buf);
		if (IsClosing()) {
			lock (buffer) {
				if (pending != null) {
					throw new ReadPendingException("Previous pending read not handled");
				}
				if (buffer.Available() > 0) {
					Buffer fb = future.buffer;
					int nbRead = fb.PutBuffer(buffer, false);
					buffer.Compact();
					future.SetValue(nbRead);
				}
				else {
					future.SetValue(new System.IO.EndOfStreamException("Closed"));
				}
			}
		}
		else {
			lock (buffer) {
				if (pending != null) {
					throw new ReadPendingException("Previous pending read not handled");
				}
				pending = future;
			}
			DoRead(false);
		}
		return future;
	}

	protected internal override void PreClose() {
		lock (buffer) {
			if (buffer.Available() == 0) {
				if (pending != null) {
					pending.SetValue(new System.IO.EndOfStreamException("Closed"));
				}
			}
		}
		base.PreClose();
	}

	protected internal override CloseFuture DoCloseGracefully() {
		lock (buffer) {
			return Builder().When<IoReadFuture>(pending).Build().Close(false);
		}
	}

	private void DoRead(bool resume) {
		ChannelAsyncInputStream.IoReadFutureImpl future = null;
		int nbRead = 0;
		bool debugEnabled = log.IsDebugEnabled();
		lock (buffer) {
			if (buffer.Available() > 0) {
				if (resume) {
					if (debugEnabled) {
						log.Debug("Resuming read due to incoming data on {}", this);
					}
				}
				future = pending;
				pending = null;
				if (future != null) {
					nbRead = future.buffer.PutBuffer(buffer, false);
					buffer.Compact();
				}
			}
			else {
				if (!resume) {
					if (debugEnabled) {
						log.Debug("Delaying read until data is available on {}", this);
					}
				}
			}
		}
		if (nbRead > 0) {
			Channel channel = GetChannel();
			try {
				LocalWindow wLocal = channel.GetLocalWindow();
				wLocal.Release(nbRead);
			}
			catch (System.IO.IOException e) {
				Session session = channel.GetSession();
				session.ExceptionCaught(e);
			}
			future.SetValue(nbRead);
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetChannel() + "]";
	}

	public class IoReadFutureImpl : global::SshdSharp.Common.Future.DefaultVerifiableSshFuture<IoReadFuture>, IoReadFuture {
		internal readonly Buffer buffer;

		public IoReadFutureImpl(object id, Buffer buffer) : base(id, null) {
			this.buffer = buffer;
		}

		public virtual Buffer GetBuffer() {
			return IsDone() ? buffer : null;
		}

		public override IoReadFuture Verify(long timeoutMillis, params CancelOption[] options) {
			long startTime = JavaSystem.NanoTime();
			object result = VerifyResult<object>(typeof(object), timeoutMillis, options);
			long endTime = JavaSystem.NanoTime();
			if (log.IsDebugEnabled()) {
				log.Debug("Read {} bytes after {} nanos", result, endTime - startTime);
			}
			return this;
		}

		public virtual int GetRead() {
			object v = GetValue();
			if (v == null) {
				return 0;
			}
			else if (v is object) {
				return Number.IntValue(((object)v));
			}
			else if (v is System.IO.EndOfStreamException) {
				return -1;
			}
			else if (Sharpen.Throwables.IsRuntime(v)) {
				throw (System.Exception)v;
			}
			else if (Sharpen.Throwables.IsError(v)) {
				throw (System.Exception)v;
			}
			else if (v is System.Exception) {
				throw new RuntimeSshException("Error reading from channel.", (System.Exception)v);
			}
			else {
				throw FormatExceptionMessage<System.InvalidOperationException>(new FunctionLambda<string, System.InvalidOperationException>((a0_) => new System.InvalidOperationException(a0_)), "Unknown read value type: %s", v.GetType().GetName());
			}
		}

		public virtual System.Exception GetException() {
			object v = GetValue();
			if (v is System.Exception) {
				return (System.Exception)v;
			}
			else {
				return null;
			}
		}
	}
}
