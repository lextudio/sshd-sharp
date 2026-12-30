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
namespace SshdSharp.Common.Session.Helpers;

using Sharpen;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Closeable = SshdSharp.Common.Closeable;
using DefaultKeyExchangeFuture = SshdSharp.Common.Future.DefaultKeyExchangeFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexState = SshdSharp.Common.Kex.KexState;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using WaitableFuture = SshdSharp.Common.Future.WaitableFuture;

/*
 * Manages SSH message sending during a key exchange. RFC 4253 specifies that during a key exchange, no high-level
 * messages are to be sent, but a receiver must be able to deal with messages "in flight" until the peer's
 * {@link SshConstants#SSH_MSG_KEXINIT} message is received.
 * <p>
 * Apache MINA sshd queues up high-level messages that threads try to send while a key exchange is ongoing, and sends
 * them once the key exchange is done. Sending queued messages may make the peer re-trigger a new key exchange, in which
 * case sending queued messages stops and is resumed at the end of the new key exchange.
 * </p>
 *
 * @see <a href="https://tools.ietf.org/html/rfc4253#section-7">RFC 4253</a>
 */
public class KeyExchangeMessageHandler {
	// With asynchronous flushing we get a classic producer-consumer problem. The flushing thread is the single
	// consumer, and there is a risk that it might get overrun by the producers. The classical solution of using a
	// LinkedBlockingQueue with a fixed maximum capacity doesn't work: we cannot make the producers block when the queue
	// is full; we might deadlock or be unable to handle any incoming message.
	//
	// We need an unbounded queue that never blocks the producers, but that manages to throttle them such that the
	// flushing thread can actually finish, and we still can handle incoming messages (in particular also the peer's
	// SSH_MSG_NEW_KEYS, since we start flushing already after having sent our own SSH_MSG_NEW_KEYS).
	//
	// This is achieved by giving the flushing thread priority over the threads that might enqueue additional packets
	// and flushing at least two packets at a time. Additionally the flush loop releases and shortly afterwards
	// re-acquires the write lock, so normally not many readers (i.e., writePacket() calls) will get a chance to enqueue
	// new packets.
	/*
	 * An {@link ExecutorService} used to flush the queue asynchronously.
	 *
	 * @see #flushQueue(DefaultKeyExchangeFuture)
	 */
	protected internal static ExecutorService flushRunner = ThreadUtils.NewCachedThreadPool("kex-flusher");

	/*
	 * We need the flushing thread to have priority over writing threads. So we use a lock that favors writers over
	 * readers, and any state updates and the flushing thread are writers, while writePacket() is a reader.
	 */
	protected internal readonly ReentrantReadWriteLock @lock = new ReentrantReadWriteLock(false);

	/*
	 * The {@link AbstractSession} this {@link KeyExchangeMessageHandler} belongs to.
	 */
	protected internal readonly AbstractSession session;

	/*
	 * The {@link Logger} to use.
	 */
	protected internal readonly Logger log;

	/*
	 * Queues up high-level packets written during an ongoing key exchange.
	 */
	protected internal readonly Queue<PendingWriteFuture> pendingPackets = new ConcurrentLinkedQueue<PendingWriteFuture>();

	/*
	 * Indicates that all pending packets have been flushed. Set to {@code true} by the flushing thread, or at the end
	 * of KEX if there are no packets to be flushed. Set to {@code false} when a new KEX starts. Initially {@code true}.
	 */
	protected internal readonly AtomicBoolean kexFlushed = new AtomicBoolean(true);

	/*
	 * Indicates that the handler has been shut down.
	 */
	protected internal readonly AtomicBoolean shutDown = new AtomicBoolean();

	/*
	 * Never {@code null}. Used to block some threads when writing packets while pending packets are still being flushed
	 * at the end of a KEX to avoid overrunning the flushing thread. Always set, initially fulfilled. At the beginning
	 * of a KEX a new future is installed, which is fulfilled at the end of the KEX once there are no more pending
	 * packets to be flushed.
	 */
	protected internal readonly AtomicReference<DefaultKeyExchangeFuture> kexFlushedFuture = new AtomicReference<DefaultKeyExchangeFuture>();

	/*
	 * Creates a new {@link KeyExchangeMessageHandler} for the given {@code session}, using the given {@code Logger}.
	 *
	 * @param session {@link AbstractSession} the new instance belongs to
	 * @param log     {@link Logger} to use for writing log messages
	 */
	public KeyExchangeMessageHandler(AbstractSession session, Logger log) {
		this.session = Objects.RequireNonNull<AbstractSession>(session);
		this.log = Objects.RequireNonNull<Logger>(log);
		// Start with a fulfilled kexFlushed future.
		DefaultKeyExchangeFuture initialFuture = new DefaultKeyExchangeFuture(session.ToString(), session.GetFutureLock());
		initialFuture.SetValue(Boolean.TRUE);
		kexFlushedFuture.Set(initialFuture);
	}

	public virtual void UpdateState(Runnable update) {
		UpdateState<object>(new SupplierLambda<object>(() => {
			update.Run();
			return null;
		}));
	}

	public virtual V UpdateState<V>(Supplier<V> update) {
		bool locked = false;
		// If we already have 'lock' as a reader, don't try to get the write lock -- the flushing thread is blocked
		// currently anyway, and lock promotion from a readlock to a writelock is not possible. Contention between
		// multiple readers is the business of the caller!
		//
		// See also writeOrEnqueue() below.
		if (@lock.GetReadHoldCount() == 0) {
			@lock.WriteLock().Lock();
			locked = true;
		}
		try {
			return update.Get();
		}
		finally {
			if (locked) {
				@lock.WriteLock().Unlock();
			}
		}
	}

	/*
	 * Initializes the state for a new key exchange. {@code allPacketsFlushed} will be {@code false}, and a new future
	 * to be fulfilled when all queued packets will be flushed once the key exchange is done is set. The currently set
	 * future from an earlier key exchange is returned. The returned future may or may not be fulfilled; if it isn't,
	 * there are still left-over pending packets to write from the previous key exchange, which will be written once the
	 * new key exchange flushes pending packets.
	 *
	 * @return the previous {@link DefaultKeyExchangeFuture} indicating whether all pending packets were flushed.
	 */
	public virtual DefaultKeyExchangeFuture InitNewKeyExchange() {
		return UpdateState<DefaultKeyExchangeFuture>(new SupplierLambda<DefaultKeyExchangeFuture>(() => {
			kexFlushed.Set(false);
			return kexFlushedFuture.GetAndSet(new DefaultKeyExchangeFuture(session.ToString(), session.GetFutureLock()));
		}));
	}

	/*
	 * To be called when the key exchange is done. If there are any pending packets, returns a future that will be
	 * fulfilled when {@link #flushQueue(DefaultKeyExchangeFuture)} with that future as argument has flushed all pending
	 * packets, if there are any.
	 *
	 * @return the current {@link DefaultKeyExchangeFuture} and the number of currently pending packets
	 */
	public virtual AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture> TerminateKeyExchange() {
		return UpdateState<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(new SupplierLambda<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(() => {
			int numPending = pendingPackets.Size();
			if (numPending == 0) {
				kexFlushed.Set(true);
			}
			return new AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>(Integer.ValueOf(numPending), kexFlushedFuture.Get());
		}));
	}

	/*
	 * Pretends all pending packets had been written. To be called when the {@link AbstractSession} closes.
	 */
	public virtual void Shutdown() {
		shutDown.Set(true);
		AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture> items = UpdateState<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(new SupplierLambda<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(() => {
			kexFlushed.Set(true);
			return new AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>(Integer.ValueOf(pendingPackets.Size()), kexFlushedFuture.Get());
		}));
		items.GetValue().SetValue(Boolean.ValueOf(items.GetKey().IntValue() == 0));
	}

	/*
	 * Writes a packet. If a key exchange is ongoing, only low-level messages are written directly; all other messages
	 * are queued and will be written once {@link #flushQueue(DefaultKeyExchangeFuture)} is called when the key exchange
	 * is done. Packets written while there are still pending packets to be flushed will either be queued, too, or the
	 * calling thread will be blocked with the given timeout until all packets have been flushed. Whether a write will
	 * be blocked is determined by {@link #isBlockAllowed(int)}.
	 * <p>
	 * If a packet was written, a key exchange may be triggered via {@link AbstractSession#checkRekey()}.
	 * </p>
	 * <p>
	 * If {@code timeout <= 0} or {@code unit == null}, a time-out of "forever" is assumed. Note that a timeout applies
	 * only if the calling thread is blocked.
	 * </p>
	 *
	 * @param  buffer      packet to write
	 * @param  timeout     number of {@link TimeUnit}s to wait at most if the calling thread is blocked
	 * @param  unit        {@link TimeUnit} of {@code timeout}
	 * @return             an {@link IoWriteFuture} that will be fulfilled once the packet has indeed been written.
	 * @throws IOException if an error occurs
	 */
	public virtual IoWriteFuture WritePacket(Buffer buffer, long timeout, TimeUnit unit) {
		// While exchanging key, queue high level packets.
		byte[] bufData = buffer.Array();
		int cmd = bufData[buffer.Rpos()] & 0xFF;
		bool enqueued = false;
		bool isLowLevelMessage = cmd <= (sbyte)SshConstants.SSH_MSG_KEX_LAST && cmd != (sbyte)SshConstants.SSH_MSG_SERVICE_REQUEST && cmd != (sbyte)SshConstants.SSH_MSG_SERVICE_ACCEPT;
		IoWriteFuture future = null;
		try {
			if (isLowLevelMessage) {
				// Low-level messages can always be sent.
				future = session.DoWritePacket(buffer);
			}
			else {
				future = WriteOrEnqueue(cmd, buffer, timeout, unit);
				enqueued = future is PendingWriteFuture;
			}
		}
		finally {
			session.ResetIdleTimeout();
		}
		if (!enqueued) {
			try {
				session.CheckRekey();
			}
			catch (GeneralSecurityException e) {
				if (log.IsDebugEnabled()) {
					log.Debug("writePacket({}) failed ({}) to check re-key: {}", session, e.GetType().GetSimpleName(), e.Message, e);
				}
				throw ValidateUtils.InitializeExceptionCause<ProtocolException>(new ProtocolException("Failed (" + e.GetType().GetSimpleName() + ")" + " to check re-key necessity: " + e.Message), e);
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				ExceptionUtils.RethrowAsIoException(e);
			}
		}
		return future;
	}

	/*
	 * Writes an SSH packet. If no KEX is ongoing and there are no pending packets queued to be written after KEX, the
	 * buffer is written directly. Otherwise, the write is enqueued or the calling thread is blocked until all pending
	 * packets have been written, depending on the result of {@link #isBlockAllowed(int)}. If the calling thread holds
	 * the monitor of the session's {@link AbstractSession#getFutureLock()}, it is never blocked and the write is
	 * queued.
	 * <p>
	 * If {@code timeout <= 0} or {@code unit == null}, a time-out of "forever" is assumed. Note that a timeout applies
	 * only if the calling thread is blocked.
	 * </p>
	 *
	 * @param  cmd         SSH command from the buffer
	 * @param  buffer      {@link Buffer} containing the packet to write
	 * @param  timeout     number of {@link TimeUnit}s to wait at most if the calling thread is blocked
	 * @param  unit        {@link TimeUnit} of {@code timeout}
	 * @return             an {@link IoWriteFuture} that will be fulfilled once the packet has indeed been written.
	 * @throws IOException if an error occurs
	 */
	protected internal virtual IoWriteFuture WriteOrEnqueue(int cmd, Buffer buffer, long timeout, TimeUnit unit) {
		bool holdsFutureLock = Thread.HoldsLock(session.GetFutureLock());
		for (; ; ) {
			DefaultKeyExchangeFuture block = null;
			// We must decide _and_ write the packet while holding the lock. If we'd write the packet outside this
			// lock, there is no guarantee that a concurrently running KEX_INIT received from the peer doesn't change
			// the state to RUN and grabs the encodeLock before the thread executing this write operation. If this
			// happened, we might send a high-level messages after our KEX_INIT, which is not allowed by RFC 4253.
			//
			// Use the readLock here to give KEX state updates and the flushing thread priority.
			@lock.ReadLock().Lock();
			try {
				if (shutDown.Get()) {
					throw new SshException("Write attempt on closing session: " + SshConstants.GetCommandMessageName(cmd));
				}
				KexState state = session.kexState.Get();
				bool kexDone = KexState.DONE.Equals(state) || KexState.KEYS.Equals(state);
				if (kexDone && kexFlushed.Get()) {
					// Not in KEX, no pending packets: out it goes.
					return session.DoWritePacket(buffer);
				}
				else if (!holdsFutureLock && IsBlockAllowed(cmd)) {
					// Still in KEX or still flushing: block until flushing is done, if we may block.
					//
					// The future lock is a _very_ global lock used for synchronization in many futures, and in
					// particular in the key exchange related futures; and it is accessible by client code. If we
					// block a thread holding that monitor, none of the futures that use that lock can ever be
					// fulfilled, including the future this thread would wait upon.
					//
					// It would seem that calling writePacket() while holding *any* (session global) Apache MINA
					// sshd lock in client code would be extremely bad practice. But note that the deprecated
					// ClientUserAuthServiceOld does exactly that. While that deprecated service doesn't send
					// channel data, there might be client code that does similar things. But this is also the
					// reason why we must be careful to never synchronize on the futureLock while holding the
					// kexLock: if that happened while code concurrently running called writePacket() while holding
					// the futureLock, we might get a deadlock due to lock inversion.
					//
					// Blocking here will prevent data-pumping application threads from overrunning the flushing
					// thread and ensures that the flushing thread does indeed terminate.
					//
					// Note that we block only for channel data.
					block = kexFlushedFuture.Get();
				}
				else {
					// Still in KEX or still flushing and we cannot block the thread. Enqueue the packet; it will
					// get written by the flushing thread at the end of KEX. Note that theoretically threads may
					// queue arbitrarily many packets during KEX. However, such a scenario is mostly limited to
					// "data pumping" threads that typically will block during KEX waiting until window space is
					// available on the channel again, which can happen only at the end of KEX.
					// (SSH_CHANNEL_WINDOW_ADJUST is not a low-level message and will not be sent during KEX.)
					//
					// If so many packets are queued that flushing them triggers another KEX flushing stops
					// and will be resumed at the end of the new KEX.
					if (kexDone && log.IsDebugEnabled()) {
						log.Debug("writeOrEnqueue({})[{}]: Queuing packet while flushing", session, SshConstants.GetCommandMessageName(cmd));
					}
					return EnqueuePendingPacket(cmd, buffer);
				}
			}
			finally {
				@lock.ReadLock().Unlock();
			}
			if (block != null) {
				if (timeout <= 0 || unit == null) {
					if (log.IsDebugEnabled()) {
						log.Debug("writeOrEnqueue({})[{}]: Blocking thread {} until KEX is over", session, SshConstants.GetCommandMessageName(cmd), Thread.CurrentThread());
					}
					((WaitableFuture)block).Await();
				}
				else {
					if (log.IsDebugEnabled()) {
						log.Debug("writeOrEnqueue({})[{}]: Blocking thread {} until KEX is over or timeout {} {}", session, SshConstants.GetCommandMessageName(cmd), Thread.CurrentThread(), timeout, unit);
					}
					((WaitableFuture)block).Await(timeout, unit);
				}
				if (log.IsDebugEnabled()) {
					log.Debug("writeOrEnqueue({})[{}]: Thread {} awakens after KEX done", session, SshConstants.GetCommandMessageName(cmd), Thread.CurrentThread());
				}
			}
		}
	}

	/*
	 * Tells whether the calling thread may be blocked in {@link #writePacket(Buffer, long, TimeUnit)}. This
	 * implementation blocks writes of channel data packets unless written by an {@link ThreadUtils#isInternalThread()
	 * internal thread}.
	 * <p>
	 * Typically an internal thread is one of the reading threads of Apache MINA sshd handling an SSH protocol message:
	 * it's holding the {@link AbstractSession#decodeLock}; blocking it would mean we couldn't handle any other incoming
	 * message, not even disconnections or another key exchange triggered by having lots of data queued.
	 * </p>
	 *
	 * @param  cmd SSH command of the buffer to be written
	 * @return     {@code true} if the thread may be blocked; {@code false} if the packet written <em>must</em> be
	 *             queued without blocking the thread
	 */
	protected internal virtual bool IsBlockAllowed(int cmd) {
		bool isChannelData = cmd == (sbyte)SshConstants.SSH_MSG_CHANNEL_DATA || cmd == (sbyte)SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA;
		return isChannelData && !ThreadUtils.IsInternalThread();
	}

	/*
	 * Enqueues a packet to be written once a running key exchange terminates.
	 *
	 * @param  cmd    the SSH command from the buffer
	 * @param  buffer the {@link Buffer} containing the packet to be sent
	 * @return        the enqueued {@link PendingWriteFuture}
	 */
	protected internal virtual PendingWriteFuture EnqueuePendingPacket(int cmd, Buffer buffer) {
		string cmdName = SshConstants.GetCommandMessageName(cmd);
		PendingWriteFuture future;
		int numPending;
		future = new PendingWriteFuture(cmdName, buffer);
		pendingPackets.Add(future);
		numPending = pendingPackets.Size();
		if (log.IsDebugEnabled()) {
			if (numPending == 1) {
				log.Debug("enqueuePendingPacket({})[{}] Start flagging packets as pending until key exchange is done", session, cmdName);
			}
			else {
				log.Debug("enqueuePendingPacket({})[{}] enqueued until key exchange is done (pending={})", session, cmdName, numPending);
			}
		}
		return future;
	}

	internal sealed class AbstractIoWriteFuture_1 : AbstractIoWriteFuture {
		internal AbstractIoWriteFuture_1(KeyExchangeMessageHandler outer_, object base0_, object base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		internal readonly KeyExchangeMessageHandler outer_;
	}

	internal sealed class AbstractIoWriteFuture_2 : AbstractIoWriteFuture {
		internal AbstractIoWriteFuture_2(KeyExchangeMessageHandler outer_, object base0_, object base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		internal readonly KeyExchangeMessageHandler outer_;
	}

	/*
	 * Flushes all packets enqueued while a key exchange was ongoing. If writing the pending packets triggers a new key
	 * exchange, flushing is stopped and is to be resumed by another call to this method when the new key exchange is
	 * done.
	 *
	 * @param flushDone the future obtained from {@code getFlushedFuture}; will be fulfilled once all pending packets
	 *                  have been written
	 */
	protected internal virtual void FlushQueue(DefaultKeyExchangeFuture flushDone) {
		// kexFlushed must be set to true in all cases when this thread exits, **except** if a new KEX has started while
		// flushing.
		flushRunner.Submit(new RunnableLambda(() => {
			List<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>> pendingFutures = new ArrayList<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>>();
			bool allFlushed = false;
			DefaultKeyExchangeFuture newFuture = null;
			// A Throwable when doWritePacket fails, or Boolean.FALSE if the session closes while flushing.
			object error = null;
			try {
				bool warnedAboutChunkLimit = false;
				int lastSize = -1;
				int take = 2;
				while (!allFlushed) {
					// Using the writeLock this thread gets priority over the readLock used by writePacket(). Note that
					// the outer loop essentially is just a loop around the critical region, so typically only one
					// reader (i.e., writePacket() call) gets the lock before we get it again, and thus the flush really
					// should rarely need to increase the chunk size. Data pumping threads in the application remain
					// blocked until flushing is done.
					@lock.WriteLock().Lock();
					try {
						if (pendingPackets.IsEmpty()) {
							if (log.IsDebugEnabled()) {
								log.Debug("flushQueue({}): All packets at end of KEX flushed", session);
							}
							kexFlushed.Set(true);
							allFlushed = true;
							break;
						}
						if (!((Closeable)session).IsOpen()) {
							log.Info("flushQueue({}): Session closed while flushing pending packets at end of KEX", session);
							AbstractIoWriteFuture aborted = new AbstractIoWriteFuture_1(this, session, null);
							aborted.SetValue(new SshException("Session closed while flushing pending packets at end of KEX"));
							DrainQueueTo(pendingFutures, aborted);
							kexFlushed.Set(true);
							error = Boolean.FALSE;
							break;
						}
						DefaultKeyExchangeFuture currentFuture = kexFlushedFuture.Get();
						if (currentFuture != flushDone) {
							if (log.IsDebugEnabled()) {
								log.Debug("flushQueue({}): Stopping flushing pending packets", session);
							}
							// Another KEX was started. Exit and hook up the flushDone future with the new future.
							newFuture = currentFuture;
							break;
						}
						int newSize = pendingPackets.Size();
						if (lastSize < 0) {
							log.Info("flushQueue({}): {} pending packets to flush", session, newSize);
						}
						else if (newSize >= lastSize) {
							log.Info("flushQueue({}): queue size before={} now={}", session, lastSize, newSize);
							// More new enqueues while we had written. Try writing more in one go to make progress.
							if (take < 64) {
								take *= 2;
							}
							else if (!warnedAboutChunkLimit) {
								warnedAboutChunkLimit = true;
								log.Warn("flushQueue({}): maximum queue flush chunk of 64 reached", session);
							}
						}
						lastSize = newSize;
						if (log.IsDebugEnabled()) {
							log.Debug("flushQueue({}): flushing {} packets", session, JavaMath.Min(lastSize, take));
						}
						for (int i = 0; i < take; i++) {
							PendingWriteFuture pending = pendingPackets.Poll();
							if (pending == null) {
								break;
							}
							IoWriteFuture written;
							try {
								if (log.IsTraceEnabled()) {
									log.Trace("flushQueue({}): Flushing a packet at end of KEX for {}", session, pending.GetId());
								}
								written = session.DoWritePacket(pending.GetBuffer());
							}
							catch (System.Exception e) {
								log.Error("flushQueue({}): Exception while flushing packet at end of KEX for {}", session, pending.GetId(), e);
								AbstractIoWriteFuture aborted = new AbstractIoWriteFuture_2(this, pending.GetId(), null);
								aborted.SetValue(e);
								pendingFutures.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>(pending, aborted));
								DrainQueueTo(pendingFutures, aborted);
								kexFlushed.Set(true);
								// Remember the error, but close the session outside of the lock critical region.
								error = e;
								return;
							}
							pendingFutures.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>(pending, written));
							if (log.IsTraceEnabled()) {
								log.Trace("flushQueue({}): Flushed a packet at end of KEX for {}", session, pending.GetId());
							}
							session.ResetIdleTimeout();
						}
						if (pendingPackets.IsEmpty()) {
							if (log.IsDebugEnabled()) {
								log.Debug("flushQueue({}): All packets at end of KEX flushed", session);
							}
							kexFlushed.Set(true);
							allFlushed = true;
							break;
						}
					}
					finally {
						@lock.WriteLock().Unlock();
					}
				}
			}
			finally {
				if (allFlushed) {
					flushDone.SetValue(Boolean.TRUE);
				}
				else if (error != null) {
					// We'll close the session (or it is closing already). Pretend we had written everything.
					flushDone.SetValue(error);
					if (error is System.Exception) {
						session.ExceptionCaught((System.Exception)error);
					}
				}
				else if (newFuture != null) {
					newFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<KeyExchangeFuture>((f) => {
						System.Exception failed = f.GetException();
						flushDone.SetValue(failed != null ? failed : Boolean.TRUE);
					}));
				}
				// Connect all futures of packets that we wrote. We do this at the end instead of one-by-one inside the
				// loop to minimize the risk that woken up threads waiting on these futures queue up additional packets.
				pendingFutures.ForEach(new ConsumerLambda<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>>((e) => e.GetValue().AddListener(e.GetKey())));
			}
		}));
	}

	private void DrainQueueTo(List<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>> pendingAborted, IoWriteFuture aborted) {
		PendingWriteFuture pending = pendingPackets.Poll();
		while (pending != null) {
			pendingAborted.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IoWriteFuture>(pending, aborted));
			pending = pendingPackets.Poll();
		}
	}
}
