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
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * A {@link Window} reflecting this side's view of the peer's {@link LocalWindow}. A {@code RemoteWindow} is initialized
 * when the peer announces its packet and window sizes in the initial message exchange when opening a channel. Whenever
 * this side wants to send data, it checks whether the remote window has still enough space; if not, it sends only as
 * much data as possible. When data is sent, the remote window size is reduced by the number of data bytes sent. When
 * the window size drops to zero, no data is sent at all, and this side will have to wait for an
 * SSH_MSG_CHANNEL_WINDOW_ADJUST message from the peer, which will increase the available window size again.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class RemoteWindow : Window {
	/*
	 * Default {@link Predicate} used to test if space became available
	 */
	private static readonly Predicate<Window> SPACE_AVAILABLE_PREDICATE = Window.LargerThan(0);

	public RemoteWindow(global::SshdSharp.Common.Channel.Channel channel, bool isClient) : base(channel, isClient) {
	}

	/*
	 * Initializes the {@link RemoteWindow} with the packet and window sizes received from the peer.
	 *
	 * @param size       the initial window size
	 * @param packetSize the peer's advertised maximum packet size
	 * @param resolver   {@PropertyResolver} to access properties
	 */
	public override void Init(long size, long packetSize, PropertyResolver resolver) {
		base.Init(size, packetSize, resolver);
	}

	public override void Consume(long len) {
		BufferUtils.ValidateUint32Value(len, "Invalid consumption length: %d");
		CheckInitialized("consume");
		long remainLen;
		lock (@lock) {
			remainLen = Size - len;
			if (remainLen >= 0L) {
				UpdateSize(remainLen);
			}
		}
		if (remainLen < 0L) {
			throw new System.InvalidOperationException("consume(" + this + ") required length (" + len + ") above available: " + (remainLen + len));
		}
		if (log.IsDebugEnabled()) {
			log.Debug("Consume {} by {} down to {}", this, len, remainLen);
		}
	}

	public virtual void Expand(long increment) {
		BufferUtils.ValidateUint32Value(increment, "Invalid window expansion size: %d");
		CheckInitialized("expand");
		long initialSize;
		long expandedSize;
		lock (@lock) {
			/*
			 * See RFC-4254 section 5.2:
			 *
			 * "Implementations MUST correctly handle window sizes of up to 2^32 - 1 bytes. The window MUST NOT be
			 * increased above 2^32 - 1 bytes.
			 */
			initialSize = Size;
			expandedSize = JavaMath.Min(initialSize + increment, BufferUtils.MAX_UINT32_VALUE);
			UpdateSize(expandedSize);
		}
		if (expandedSize - initialSize != increment) {
			log.Warn("expand({}) window increase from {} by {} too large, set to {}", this, initialSize, increment, expandedSize);
		}
		else if (log.IsDebugEnabled()) {
			log.Debug("expand({}) increase window from {} by {} up to {}", this, initialSize, increment, expandedSize);
		}
	}

	/*
	 * Waits for enough data to become available to consume the specified size
	 *
	 * @param  len                    Size of data to consume
	 * @param  maxWaitTime            Max. time (millis) to wait for enough data to become available
	 * @throws InterruptedException   If interrupted while waiting
	 * @throws WindowClosedException  If window closed while waiting
	 * @throws SocketTimeoutException If timeout expired before enough data became available
	 * @see                           #waitForCondition(Predicate, Duration)
	 * @see                           #consume(long)
	 */
	public virtual void WaitAndConsume(long len, long maxWaitTime) {
		WaitAndConsume(len, Duration.OfMillis(maxWaitTime));
	}

	/*
	 * Waits for enough data to become available to consume the specified size
	 *
	 * @param  len                    Size of data to consume
	 * @param  maxWaitTime            Max. time to wait for enough data to become available
	 * @throws InterruptedException   If interrupted while waiting
	 * @throws WindowClosedException  If window closed while waiting
	 * @throws SocketTimeoutException If timeout expired before enough data became available
	 * @see                           #waitForCondition(Predicate, Duration)
	 * @see                           #consume(long)
	 */
	public virtual void WaitAndConsume(long len, Duration maxWaitTime) {
		BufferUtils.ValidateUint32Value(len, "Invalid wait consume length: %d", len);
		CheckInitialized("waitAndConsume");
		if (len == 0) {
			return;
		}
		bool debugEnabled = log.IsDebugEnabled();
		lock (@lock) {
			WaitForCondition(Window.LargerThan(len - 1), maxWaitTime);
			if (debugEnabled) {
				log.Debug("waitAndConsume({}) - requested={}, available={}", this, len, Size);
			}
			Consume(len);
		}
	}

	/*
	 * Waits until some data becomes available or timeout expires
	 *
	 * @param  maxWaitTime            Max. time (millis) to wait for space to become available
	 * @return                        Amount of available data - always positive
	 * @throws InterruptedException   If interrupted while waiting
	 * @throws WindowClosedException  If window closed while waiting
	 * @throws SocketTimeoutException If timeout expired before space became available
	 * @see                           #waitForCondition(Predicate, Duration)
	 */
	public virtual long WaitForSpace(long maxWaitTime) {
		return WaitForSpace(Duration.OfMillis(maxWaitTime));
	}

	/*
	 * Waits until some data becomes available or timeout expires
	 *
	 * @param  maxWaitTime            Max. time to wait for space to become available
	 * @return                        Amount of available data - always positive
	 * @throws InterruptedException   If interrupted while waiting
	 * @throws WindowClosedException  If window closed while waiting
	 * @throws SocketTimeoutException If timeout expired before space became available
	 * @see                           #waitForCondition(Predicate, Duration)
	 */
	public virtual long WaitForSpace(Duration maxWaitTime) {
		CheckInitialized("waitForSpace");
		long available;
		lock (@lock) {
			WaitForCondition(SPACE_AVAILABLE_PREDICATE, maxWaitTime);
			available = Size;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("waitForSpace({}) available: {}", this, available);
		}
		return available;
	}

	/*
	 * Waits up to a specified amount of time for a condition to be satisfied and signaled via the lock. <B>Note:</B>
	 * assumes that lock is acquired when this method is called.
	 *
	 * @param  predicate              The {@link Predicate} to check if the condition has been satisfied - the argument
	 *                                to the predicate is {@code this} reference
	 * @param  maxWaitTime            Max. time to wait for the condition to be satisfied
	 * @throws WindowClosedException  If window closed while waiting
	 * @throws InterruptedException   If interrupted while waiting
	 * @throws SocketTimeoutException If timeout expired before condition was satisfied
	 * @see                           #isOpen()
	 */
	protected internal virtual void WaitForCondition(Predicate<Window> predicate, Duration maxWaitTime) {
		Objects.RequireNonNull<Predicate<Window>>(predicate, "No condition");
		ValidateUtils.CheckTrue(GenericUtils.IsPositive(maxWaitTime), "Non-positive max. wait time: %s", maxWaitTime.ToString());
		Instant cur = Instant.Now();
		Instant waitEnd = cur.Plus(maxWaitTime);
		// The loop takes care of spurious wakeups
		while (IsOpen && (cur.CompareTo(waitEnd) < 0)) {
			if (predicate.Test(this)) {
				return;
			}
			Duration rem = Duration.Between(cur, waitEnd);
			Sharpen.Monitors.Wait(@lock, rem.ToMillis(), rem.GetNano() % 1_000_000);
			cur = Instant.Now();
		}
		if (!IsOpen) {
			throw new WindowClosedException(ToString());
		}
		throw new SocketTimeoutException("waitForCondition(" + this + ") timeout exceeded: " + maxWaitTime);
	}
}
