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
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Closeable = SshdSharp.Common.Closeable;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using SshChannelBufferedOutputException = SshdSharp.Common.Channel.Exception.SshChannelBufferedOutputException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * An {@link IoOutputStream} capable of queuing write requests.
 */
public class BufferedIoOutputStream : AbstractInnerCloseable, IoOutputStream, ChannelIdentifier {
	protected internal readonly object id;

	protected internal readonly long channelId;

	protected internal readonly int maxPendingBytesCount;

	protected internal readonly Duration maxWaitForPendingWrites;

	protected internal readonly IoOutputStream @out;

	protected internal readonly AtomicInteger pendingBytesCount = new AtomicInteger();

	protected internal readonly AtomicLong writtenBytesCount = new AtomicLong();

	protected internal readonly Queue<IoWriteFutureImpl> writes = new ConcurrentLinkedQueue<IoWriteFutureImpl>();

	protected internal readonly AtomicReference<IoWriteFutureImpl> currentWrite = new AtomicReference<IoWriteFutureImpl>();

	protected internal readonly AtomicReference<SshChannelBufferedOutputException> pendingException = new AtomicReference<SshChannelBufferedOutputException>();

	public BufferedIoOutputStream(object id, long channelId, IoOutputStream @out, PropertyResolver resolver) : this(id, channelId, @out, CoreModuleProperties.BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_SIZE.GetRequired(resolver).Value, CoreModuleProperties.BUFFERED_IO_OUTPUT_MAX_PENDING_WRITE_WAIT.GetRequired(resolver)) {
	}

	public BufferedIoOutputStream(object id, long channelId, IoOutputStream @out, int maxPendingBytesCount, Duration maxWaitForPendingWrites) {
		this.id = Objects.RequireNonNull<object>(id, "No stream identifier provided");
		this.channelId = channelId;
		this.@out = Objects.RequireNonNull<IoOutputStream>(@out, "No delegate output stream provided");
		this.maxPendingBytesCount = maxPendingBytesCount;
		ValidateUtils.CheckTrue(maxPendingBytesCount > 0, "Invalid max. pending bytes count: %d", maxPendingBytesCount);
		this.maxWaitForPendingWrites = Objects.RequireNonNull<Duration>(maxWaitForPendingWrites, "No max. pending time value provided");
	}

	public virtual long GetChannelId() {
		return channelId;
	}

	public virtual object GetId() {
		return id;
	}

	public virtual IoWriteFuture WriteBuffer(Buffer buffer) {
		if (IsClosing()) {
			throw new System.IO.EndOfStreamException("Closed/ing - state=" + state);
		}
		WaitForAvailableWriteSpace(buffer.Available());
		IoWriteFutureImpl future = new IoWriteFutureImpl(GetId(), buffer);
		writes.Add(future);
		StartWriting();
		return future;
	}

	protected internal virtual void WaitForAvailableWriteSpace(int requiredSize) {
		/*
		 * NOTE: this code allows a single pending write to give this mechanism "the slip" and
		 * exit the loop "unscathed" even though there is a pending exception. However, the goal
		 * here is to avoid an OOM by having an unlimited accumulation of pending write requests
		 * due to fact that the peer is not consuming the sent data. Please note that the pending
		 * exception is "sticky" - i.e., the next write attempt will fail. This also means that if
		 * the write request that "got away" was the last one by chance and it was consumed by the
		 * peer there will be no exception thrown - which is also fine since as mentioned the goal
		 * is not to enforce a strict limit on the pending bytes size but rather on the accumulation
		 * of the pending write requests.
		 *
		 * We could have counted pending requests rather than bytes. However, we also want to avoid
		 * having a large amount of data pending consumption by the peer as well. This code strikes
		 * such a balance by allowing a single pending request to exceed the limit, but at the same
		 * time prevents too many bytes from pending by having a bunch of pending requests that while
		 * below the imposed number limit may cumulatively represent a lot of pending bytes.
		 */
		long expireTime = JavaSystem.CurrentTimeMillis() + maxWaitForPendingWrites.ToMillis();
		lock (pendingBytesCount) {
			for (int count = pendingBytesCount.Get(); (count > 0) && ((count + requiredSize) > maxPendingBytesCount) && (pendingException.Get() == null); count = pendingBytesCount.Get()) {
				long remTime = expireTime - JavaSystem.CurrentTimeMillis();
				if (remTime <= 0L) {
					pendingException.CompareAndSet(null, new SshChannelBufferedOutputException(channelId, "Max. pending write timeout expired after " + writtenBytesCount + " bytes"));
					throw pendingException.Get();
				}
				try {
					Sharpen.Monitors.Wait(pendingBytesCount, remTime);
				}
				catch (System.Threading.ThreadInterruptedException e) {
					pendingException.CompareAndSet(null, new SshChannelBufferedOutputException(channelId, "Waiting for pending writes interrupted after " + writtenBytesCount + " bytes"));
					throw pendingException.Get();
				}
			}
			System.IO.IOException e_1 = pendingException.Get();
			if (e_1 != null) {
				throw e_1;
			}
			pendingBytesCount.AddAndGet(requiredSize);
		}
	}

	private IoWriteFutureImpl GetWriteRequest() {
		IoWriteFutureImpl future = null;
		while (future == null) {
			future = writes.Peek();
			// No more pending requests
			if (future == null) {
				return null;
			}
			// Don't try to write any further if pending exception signaled
			System.Exception pendingError = pendingException.Get();
			if (pendingError != null) {
				log.Error("startWriting({})[{}] propagate to {} write requests pending error={}[{}]", GetId(), @out, writes.Size(), this.GetType().GetSimpleName(), pendingError.Message);
				IoWriteFutureImpl currentFuture = currentWrite.GetAndSet(null);
				foreach (IoWriteFutureImpl pendingWrite in writes) {
					// Checking reference by design
					if (global::SshdSharp.Common.Util.Functors.UnaryEquator.IsSameReference<IoWriteFutureImpl>(pendingWrite, currentFuture)) {
						continue;
						// will be taken care of when its listener is eventually called
					}
					future.SetValue(pendingError);
				}
				writes.Clear();
				return null;
			}
			// Cannot honor this request yet since other pending one incomplete
			if (!currentWrite.CompareAndSet(null, future)) {
				return null;
			}
			if (future.IsDone()) {
				// A write was on-going, and finishWrite hadn't removed the future yet when we got it
				// above. See https://github.com/apache/mina-sshd/issues/263 .
				// Re-try.
				currentWrite.Set(null);
				future = null;
			}
		}
		return future;
	}

	protected internal virtual void StartWriting() {
		IoWriteFutureImpl future = GetWriteRequest();
		if (future == null) {
			return;
		}
		Buffer buffer = future.GetBuffer();
		int bufferSize = buffer.Available();
		@out.WriteBuffer(buffer).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((f) => {
			if (f.IsWritten()) {
				future.SetValue(Boolean.TRUE);
			}
			else {
				future.SetValue(f.GetException());
			}
			FinishWrite(future, bufferSize);
		}));
	}

	protected internal virtual void FinishWrite(IoWriteFutureImpl future, int bufferSize) {
		/*
		 * Update the pending bytes count only if successfully written,
		 * otherwise signal an error
		 */
		if (future.IsWritten()) {
			long writtenSize = writtenBytesCount.AddAndGet(bufferSize);
			int stillPending;
			lock (pendingBytesCount) {
				stillPending = pendingBytesCount.AddAndGet(0 - bufferSize);
				Sharpen.Monitors.NotifyAll(pendingBytesCount);
			}
			/*
			 * NOTE: since the pending exception is updated outside the synchronized block
			 * a pending write could be successfully enqueued, however this is acceptable
			 * - see comment in waitForAvailableWriteSpace
			 */
			if (stillPending < 0) {
				log.Error("finishWrite({})[{}] - pending byte counts underflow ({}) after {} bytes", GetId(), @out, stillPending, writtenSize);
				pendingException.CompareAndSet(null, new SshChannelBufferedOutputException(channelId, "Pending byte counts underflow"));
			}
		}
		else {
			System.Exception t = future.GetException();
			if (t is SshChannelBufferedOutputException) {
				pendingException.CompareAndSet(null, (SshChannelBufferedOutputException)t);
			}
			else {
				pendingException.CompareAndSet(null, new SshChannelBufferedOutputException(channelId, t));
			}
			// In case someone waiting so that they can detect the exception
			lock (pendingBytesCount) {
				Sharpen.Monitors.NotifyAll(pendingBytesCount);
			}
		}
		writes.Remove(future);
		currentWrite.CompareAndSet(future, null);
		try {
			StartWriting();
		}
		catch (System.IO.IOException e) {
			if (e is SshChannelBufferedOutputException) {
				pendingException.CompareAndSet(null, (SshChannelBufferedOutputException)e);
			}
			else {
				pendingException.CompareAndSet(null, new SshChannelBufferedOutputException(channelId, e));
			}
			Error("finishWrite({})[{}] failed ({}) re-start writing: {}", GetId(), @out, e.GetType().GetSimpleName(), e.Message, e);
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().When<IoWriteFuture>(GetId(), writes).Close(@out).Build();
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "(" + GetId() + "@" + channelId + ")[" + @out + "]";
	}
}
