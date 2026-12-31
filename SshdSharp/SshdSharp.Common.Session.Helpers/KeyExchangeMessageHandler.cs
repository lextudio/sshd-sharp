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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using DefaultKeyExchangeFuture = SshdSharp.Common.Future.DefaultKeyExchangeFuture;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using ICloseable = SshdSharp.Common.ICloseable;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IKeyExchangeFuture = SshdSharp.Common.Future.IKeyExchangeFuture;
using IWaitableFuture = SshdSharp.Common.Future.IWaitableFuture;
using KexState = SshdSharp.Common.Kex.KexState;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Manages SSH message sending during a key exchange. RFC 4253 specifies that during a key exchange, no high-level
/// messages are to be sent, but a receiver must be able to deal with messages "in flight" until the peer's
/// <see cref="SshConstants.SshMsgKexinit"/> message is received.
/// </summary>
/// <seealso href="https://tools.ietf.org/html/rfc4253#section-7"/>
/// <remarks>
/// Apache MINA sshd queues up high-level messages that threads try to send while a key exchange is ongoing, and sends
/// them once the key exchange is done. Sending queued messages may make the peer re-trigger a new key exchange, in which
/// case sending queued messages stops and is resumed at the end of the new key exchange.
/// </remarks>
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
	/// <summary>An <c>ExecutorService</c> used to flush the queue asynchronously.</summary>
	/// <seealso cref="KeyExchangeMessageHandler.FlushQueue"/>
	protected internal static ExecutorService flushRunner = ThreadUtils.NewCachedThreadPool("kex-flusher");

	/// <summary>
	/// We need the flushing thread to have priority over writing threads. So we use a lock that favors writers over
	/// readers, and any state updates and the flushing thread are writers, while writePacket() is a reader.
	/// </summary>
	protected internal readonly ReentrantReadWriteLock @lock = new ReentrantReadWriteLock(false);

	/// <summary>The <see cref="AbstractSession"/> this <see cref="KeyExchangeMessageHandler"/> belongs to.</summary>
	protected internal readonly AbstractSession session;

	/// <summary>The <c>Logger</c> to use.</summary>
	protected internal readonly Logger log;

	/// <summary>Queues up high-level packets written during an ongoing key exchange.</summary>
	protected internal readonly Queue<PendingWriteFuture> pendingPackets = new ConcurrentLinkedQueue<PendingWriteFuture>();

	/// <summary>
	/// Indicates that all pending packets have been flushed. Set to <c>true</c> by the flushing thread, or at the end
	/// of KEX if there are no packets to be flushed. Set to <c>false</c> when a new KEX starts. Initially <c>true</c>.
	/// </summary>
	protected internal readonly AtomicBoolean kexFlushed = new AtomicBoolean(true);

	/// <summary>Indicates that the handler has been shut down.</summary>
	protected internal readonly AtomicBoolean shutDown = new AtomicBoolean();

	/// <summary>
	/// Never <c>null</c>. Used to block some threads when writing packets while pending packets are still being flushed
	/// at the end of a KEX to avoid overrunning the flushing thread. Always set, initially fulfilled. At the beginning
	/// of a KEX a new future is installed, which is fulfilled at the end of the KEX once there are no more pending
	/// packets to be flushed.
	/// </summary>
	protected internal readonly AtomicReference<DefaultKeyExchangeFuture> kexFlushedFuture = new AtomicReference<DefaultKeyExchangeFuture>();

	/// <summary>
	/// Creates a new <see cref="KeyExchangeMessageHandler"/> for the given <c>session</c>, using the given <c>Logger</c>.
	/// </summary>
	/// <param name="session"><see cref="AbstractSession"/> the new instance belongs to</param>
	/// <param name="log"><c>Logger</c> to use for writing log messages</param>
	public KeyExchangeMessageHandler(AbstractSession session, Logger log) {
		this.session = Objects.RequireNonNull<AbstractSession>(session);
		this.log = Objects.RequireNonNull<Logger>(log);
		// Start with a fulfilled kexFlushed future.
		DefaultKeyExchangeFuture initialFuture = new DefaultKeyExchangeFuture(session.ToString(), session.FutureLock);
		initialFuture.Value = Boolean.TRUE;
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

	/// <summary>
	/// Initializes the state for a new key exchange. <c>allPacketsFlushed</c> will be <c>false</c>, and a new future
	/// to be fulfilled when all queued packets will be flushed once the key exchange is done is set. The currently set
	/// future from an earlier key exchange is returned. The returned future may or may not be fulfilled; if it isn't,
	/// there are still left-over pending packets to write from the previous key exchange, which will be written once the
	/// new key exchange flushes pending packets.
	/// </summary>
	/// <returns>
	/// the previous <see cref="DefaultKeyExchangeFuture"/> indicating whether all pending packets were flushed.
	/// </returns>
	public virtual DefaultKeyExchangeFuture InitNewKeyExchange() {
		return UpdateState<DefaultKeyExchangeFuture>(new SupplierLambda<DefaultKeyExchangeFuture>(() => {
			kexFlushed.Set(false);
			return kexFlushedFuture.GetAndSet(new DefaultKeyExchangeFuture(session.ToString(), session.FutureLock));
		}));
	}

	/// <summary>
	/// To be called when the key exchange is done. If there are any pending packets, returns a future that will be
	/// fulfilled when <see cref="KeyExchangeMessageHandler.FlushQueue"/> with that future as argument has flushed all pending
	/// packets, if there are any.
	/// </summary>
	/// <returns>
	/// the current <see cref="DefaultKeyExchangeFuture"/> and the number of currently pending packets
	/// </returns>
	public virtual AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture> TerminateKeyExchange() {
		return UpdateState<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(new SupplierLambda<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(() => {
			int numPending = pendingPackets.Size();
			if (numPending == 0) {
				kexFlushed.Set(true);
			}
			return new AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>(Integer.ValueOf(numPending), kexFlushedFuture.Get());
		}));
	}

	/// <summary>
	/// Pretends all pending packets had been written. To be called when the <see cref="AbstractSession"/> closes.
	/// </summary>
	public virtual void Shutdown() {
		shutDown.Set(true);
		AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture> items = UpdateState<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(new SupplierLambda<AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>>(() => {
			kexFlushed.Set(true);
			return new AbstractMap.SimpleImmutableEntry<int?, DefaultKeyExchangeFuture>(Integer.ValueOf(pendingPackets.Size()), kexFlushedFuture.Get());
		}));
		items.GetValue().Value = Boolean.ValueOf(items.GetKey().IntValue() == 0);
	}

	/// <summary>
	/// Writes a packet. If a key exchange is ongoing, only low-level messages are written directly; all other messages
	/// are queued and will be written once <see cref="KeyExchangeMessageHandler.FlushQueue"/> is called when the key exchange
	/// is done. Packets written while there are still pending packets to be flushed will either be queued, too, or the
	/// calling thread will be blocked with the given timeout until all packets have been flushed. Whether a write will
	/// be blocked is determined by <see cref="KeyExchangeMessageHandler.IsBlockAllowed"/>.
	/// </summary>
	/// <param name="buffer">packet to write</param>
	/// <param name="timeout">number of <c>TimeUnit</c>s to wait at most if the calling thread is blocked</param>
	/// <param name="unit"><c>TimeUnit</c> of <c>timeout</c></param>
	/// <returns>
	/// an <see cref="IIoWriteFuture"/> that will be fulfilled once the packet has indeed been written.
	/// </returns>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	/// <remarks>
	/// <para>
	/// If a packet was written, a key exchange may be triggered via <see cref="AbstractSession.CheckRekey"/>.
	/// </para>
	/// <para>
	/// If <c>timeout &lt;= 0</c> or <c>unit == null</c>, a time-out of "forever" is assumed. Note that a timeout applies
	/// only if the calling thread is blocked.
	/// </para>
	/// </remarks>
	public virtual IIoWriteFuture WritePacket(Buffer buffer, long timeout, TimeUnit unit) {
		// While exchanging key, queue high level packets.
		byte[] bufData = buffer.Array();
		int cmd = bufData[buffer.Rpos()] & 0xFF;
		bool enqueued = false;
		bool isLowLevelMessage = cmd <= (sbyte)SshConstants.SshMsgKexLast && cmd != (sbyte)SshConstants.SshMsgServiceRequest && cmd != (sbyte)SshConstants.SshMsgServiceAccept;
		IIoWriteFuture future = null;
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

	/// <summary>
	/// Writes an SSH packet. If no KEX is ongoing and there are no pending packets queued to be written after KEX, the
	/// buffer is written directly. Otherwise, the write is enqueued or the calling thread is blocked until all pending
	/// packets have been written, depending on the result of <see cref="KeyExchangeMessageHandler.IsBlockAllowed"/>. If the calling thread holds
	/// the monitor of the session's <see cref="AbstractCloseable.FutureLock"/>, it is never blocked and the write is
	/// queued.
	/// </summary>
	/// <param name="cmd">SSH command from the buffer</param>
	/// <param name="buffer"><see cref="Buffer"/> containing the packet to write</param>
	/// <param name="timeout">number of <c>TimeUnit</c>s to wait at most if the calling thread is blocked</param>
	/// <param name="unit"><c>TimeUnit</c> of <c>timeout</c></param>
	/// <returns>
	/// an <see cref="IIoWriteFuture"/> that will be fulfilled once the packet has indeed been written.
	/// </returns>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	/// <remarks>
	/// If <c>timeout &lt;= 0</c> or <c>unit == null</c>, a time-out of "forever" is assumed. Note that a timeout applies
	/// only if the calling thread is blocked.
	/// </remarks>
	protected internal virtual IIoWriteFuture WriteOrEnqueue(int cmd, Buffer buffer, long timeout, TimeUnit unit) {
		bool holdsFutureLock = Thread.HoldsLock(session.FutureLock);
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
				bool kexDone = KexState.Done.Equals(state) || KexState.Keys.Equals(state);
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
					((IWaitableFuture)block).Await();
				}
				else {
					if (log.IsDebugEnabled()) {
						log.Debug("writeOrEnqueue({})[{}]: Blocking thread {} until KEX is over or timeout {} {}", session, SshConstants.GetCommandMessageName(cmd), Thread.CurrentThread(), timeout, unit);
					}
					((IWaitableFuture)block).Await(timeout, unit);
				}
				if (log.IsDebugEnabled()) {
					log.Debug("writeOrEnqueue({})[{}]: Thread {} awakens after KEX done", session, SshConstants.GetCommandMessageName(cmd), Thread.CurrentThread());
				}
			}
		}
	}

	/// <summary>
	/// Tells whether the calling thread may be blocked in <see cref="KeyExchangeMessageHandler.WritePacket"/>. This
	/// implementation blocks writes of channel data packets unless written by an <see cref="ThreadUtils.IsInternalThread">internal thread</see>.
	/// </summary>
	/// <param name="cmd">SSH command of the buffer to be written</param>
	/// <returns>
	/// <c>true</c> if the thread may be blocked; <c>false</c> if the packet written must be
	///             queued without blocking the thread
	/// </returns>
	/// <remarks>
	/// Typically an internal thread is one of the reading threads of Apache MINA sshd handling an SSH protocol message:
	/// it's holding the <see cref="AbstractSession.decodeLock"/>; blocking it would mean we couldn't handle any other incoming
	/// message, not even disconnections or another key exchange triggered by having lots of data queued.
	/// </remarks>
	protected internal virtual bool IsBlockAllowed(int cmd) {
		bool isChannelData = cmd == (sbyte)SshConstants.SshMsgChannelData || cmd == (sbyte)SshConstants.SshMsgChannelExtendedData;
		return isChannelData && !ThreadUtils.IsInternalThread();
	}

	/// <summary>Enqueues a packet to be written once a running key exchange terminates.</summary>
	/// <param name="cmd">the SSH command from the buffer</param>
	/// <param name="buffer">the <see cref="Buffer"/> containing the packet to be sent</param>
	/// <returns>the enqueued <see cref="PendingWriteFuture"/></returns>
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

	/// <summary>
	/// Flushes all packets enqueued while a key exchange was ongoing. If writing the pending packets triggers a new key
	/// exchange, flushing is stopped and is to be resumed by another call to this method when the new key exchange is
	/// done.
	/// </summary>
	/// <param name="flushDone">
	/// the future obtained from <c>getFlushedFuture</c>; will be fulfilled once all pending packets
	///                  have been written
	/// </param>
	protected internal virtual void FlushQueue(DefaultKeyExchangeFuture flushDone) {
		// kexFlushed must be set to true in all cases when this thread exits, **except** if a new KEX has started while
		// flushing.
		flushRunner.Submit(new RunnableLambda(() => {
			List<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>> pendingFutures = new ArrayList<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>>();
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
						if (!((ICloseable)session).IsOpen()) {
							log.Info("flushQueue({}): Session closed while flushing pending packets at end of KEX", session);
							AbstractIoWriteFuture aborted = new AbstractIoWriteFuture_1(this, session, null);
							aborted.Value = new SshException("Session closed while flushing pending packets at end of KEX");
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
							IIoWriteFuture written;
							try {
								if (log.IsTraceEnabled()) {
									log.Trace("flushQueue({}): Flushing a packet at end of KEX for {}", session, pending.Id);
								}
								written = session.DoWritePacket(pending.Buffer);
							}
							catch (System.Exception e) {
								log.Error("flushQueue({}): Exception while flushing packet at end of KEX for {}", session, pending.Id, e);
								AbstractIoWriteFuture aborted = new AbstractIoWriteFuture_2(this, pending.Id, null);
								aborted.Value = e;
								pendingFutures.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>(pending, aborted));
								DrainQueueTo(pendingFutures, aborted);
								kexFlushed.Set(true);
								// Remember the error, but close the session outside of the lock critical region.
								error = e;
								return;
							}
							pendingFutures.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>(pending, written));
							if (log.IsTraceEnabled()) {
								log.Trace("flushQueue({}): Flushed a packet at end of KEX for {}", session, pending.Id);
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
					flushDone.Value = Boolean.TRUE;
				}
				else if (error != null) {
					// We'll close the session (or it is closing already). Pretend we had written everything.
					flushDone.Value = error;
					if (error is System.Exception) {
						session.ExceptionCaught((System.Exception)error);
					}
				}
				else if (newFuture != null) {
					newFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IKeyExchangeFuture>((f) => {
						System.Exception failed = f.Exception;
						flushDone.Value = failed != null ? failed : Boolean.TRUE;
					}));
				}
				// Connect all futures of packets that we wrote. We do this at the end instead of one-by-one inside the
				// loop to minimize the risk that woken up threads waiting on these futures queue up additional packets.
				pendingFutures.ForEach(new ConsumerLambda<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>>((e) => e.GetValue().AddListener(e.GetKey())));
			}
		}));
	}

	private void DrainQueueTo(List<AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>> pendingAborted, IIoWriteFuture aborted) {
		PendingWriteFuture pending = pendingPackets.Poll();
		while (pending != null) {
			pendingAborted.Add(new AbstractMap.SimpleImmutableEntry<PendingWriteFuture, IIoWriteFuture>(pending, aborted));
			pending = pendingPackets.Poll();
		}
	}
}
