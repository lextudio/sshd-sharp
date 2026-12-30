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
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * A {@link Window} that describes how much data this side is prepared to receive from the peer. Initialized when the
 * channel is created. This side reduces the window by the amount of data received on reception; if it receives more
 * data than allowed, it closes the channel. Once the data received has been processed, for instance, passed on, this
 * side checks the current window size and if it is low, increases it and sends an SSH_MSG_CHANNEL_WINDOW_ADJUST message
 * to the peer, who then is allowed to send more data again.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class LocalWindow : Window {
	private readonly AbstractChannel channel;

	private readonly AtomicLong adjustment = new AtomicLong();

	private long released;

	public LocalWindow(AbstractChannel channel, bool isClient) : base(channel, isClient) {
		this.channel = channel;
	}

	// Co-variant override
	public override AbstractChannel GetChannel() {
		return channel;
	}

	/*
	 * Initializes the {@link LocalWindow} with the packet and window sizes from the {@code resolver}.
	 *
	 * @param resolver {@PropertyResolver} to access properties
	 */
	public virtual void Init(PropertyResolver resolver) {
		Init(CoreModuleProperties.WINDOW_SIZE.GetRequired(resolver).Value, CoreModuleProperties.MAX_PACKET_SIZE.GetRequired(resolver).Value, resolver);
		released = 0;
	}

	public override void Consume(long len) {
		BufferUtils.ValidateUint32Value(len, "Invalid consumption length: %d");
		CheckInitialized("consume");
		long remainLen;
		lock (@lock) {
			remainLen = GetSize() - len;
			if (remainLen >= 0L) {
				UpdateSize(remainLen);
			}
		}
		if (remainLen < 0L) {
			throw new StreamCorruptedException("consume(" + this + ") required length (" + len + ") above available: " + (remainLen + len));
		}
		if (log.IsDebugEnabled()) {
			log.Debug("Consume {} by {} down to {}", this, len, remainLen);
		}
	}

	/*
	 * Updates the window once data that has arrived in a channel has been read, making available room for the sender
	 * too send more data, sending a window adjust message if necessary.
	 *
	 * @param  len         length of data read from the channel
	 * @throws IOException if sending a window adjust message fails
	 */
	public virtual void Release(long len) {
		CheckInitialized("check");
		if (len < 0) {
			throw new System.ArgumentException("LocalWindow: number of released bytes must be positive, was " + len);
		}
		long maxFree = GetMaxSize();
		long packetSize = GetPacketSize();
		bool trySend = false;
		lock (@lock) {
			released += len;
			// If the reader from the channel reads in small chunks (for instance, single bytes), we'll get called
			// frequently with very small "len". In such a case, the reader is likely to be (much) slower than the
			// sender, and we may end up sending a window adjustment for every single byte. Avoid that by requiring
			// at least some halfway reasonable amount having been released before sending a window adjustment.
			if (released > packetSize / 2 || released > maxFree / 10 || released > 16 * 1024) {
				// TODO make the adjust factor configurable via FactoryManager property
				long size = GetSize();
				// Same logic as in OpenSSH
				if (size < maxFree / 2 || maxFree - size > 3 * packetSize) {
					// Math.min() is just belt and suspenders; size + released <= maxFree should always be true
					long newSize = JavaMath.Min(size + released, maxFree);
					if (newSize > size) {
						// This, too, should always be true
						long adjustSize = adjustment.AddAndGet(newSize - size);
						if (log.IsDebugEnabled()) {
							log.Debug("Increase {}: released now {}, total {}, adjustment {}, new size {}", this, len, released, adjustSize, newSize);
						}
						released = 0;
						trySend = true;
						UpdateSize(newSize);
					}
				}
			}
		}
		// If a window adjust message is to be sent do it outside of the lock.
		if (trySend) {
			long adjustSize = adjustment.GetAndSet(0);
			if (adjustSize > 0) {
				GetChannel().SendWindowAdjust(adjustSize);
			}
		}
	}
}
