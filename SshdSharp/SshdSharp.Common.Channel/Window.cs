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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * A {@link Channel} implements a sliding window flow control for data packets (SSH_MSG_CHANNEL_DATA and
 * SSH_MSG_CHANNEL_EXTENDED_DATA packets). Each channel has two windows, a local window describing how much data it is
 * prepared to receive (and the peer is allowed to send), and a remote window that reflects this side's view of the
 * peer's local window. When the local window size is zero, no data should be received; when the remote window size is
 * zero, no data should be sent. Peers update the other's remote window periodically, but at the latest when a window is
 * exhausted, by sending SSH_MSG_CHANNEL_WINDOW_ADJUST messages.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 * @see    LocalWindow
 * @see    RemoteWindow
 */
public abstract class Window : AbstractLoggingBean, ChannelHolder, Closeable {
	protected internal readonly object @lock = new object();

	private readonly AtomicBoolean closed = new AtomicBoolean(false);

	private readonly AtomicBoolean initialized = new AtomicBoolean(false);

	private readonly global::SshdSharp.Common.Channel.Channel channelInstance;

	private readonly string suffix;

	private long size;

	// the window size
	private long maxSize;

	// actually uint32
	private long packetSize;

	// actually uint32
	protected internal Window(global::SshdSharp.Common.Channel.Channel channel, bool isClient) {
		this.channelInstance = Objects.RequireNonNull<global::SshdSharp.Common.Channel.Channel>(channel, "No channel provided");
		this.suffix = isClient ? "client" : "server";
	}

	protected internal static Predicate<Window> LargerThan(long minSize) {
		return new PredicateLambda<Window>((window) => window.size > minSize);
	}

	public virtual global::SshdSharp.Common.Channel.Channel Channel => channelInstance;

	public virtual long Size {
		get {
			lock (@lock) {
				return size;
			}
		}
	}

	public virtual long MaxSize => maxSize;

	public virtual long PacketSize => packetSize;

	public virtual void Init(long size, long packetSize, PropertyResolver resolver) {
		BufferUtils.ValidateUint32Value(size, "Illegal initial size: %d");
		BufferUtils.ValidateUint32Value(packetSize, "Illegal packet size: %d");
		ValidateUtils.CheckTrue(packetSize > 0L, "Packet size must be positive: %d", packetSize);
		long limitPacketSize = CoreModuleProperties.LIMIT_PACKET_SIZE.GetRequired(resolver).Value;
		if (packetSize > limitPacketSize) {
			throw new System.ArgumentException("Requested packet size (" + packetSize + ") exceeds max. allowed: " + limitPacketSize);
		}
		lock (@lock) {
			this.maxSize = size;
			this.packetSize = packetSize;
			UpdateSize(size);
		}
		bool debugEnabled = log.IsDebugEnabled();
		if (initialized.GetAndSet(true)) {
			if (debugEnabled) {
				log.Debug("init({}) re-initializing", this);
			}
		}
		if (debugEnabled) {
			log.Debug("init({}) size={}, max={}, packet={}", this, Size, MaxSize, PacketSize);
		}
	}

	public abstract void Consume(long len);

	protected internal virtual void UpdateSize(long size) {
		BufferUtils.ValidateUint32Value(size, "Invalid updated size: %d", size);
		this.size = size;
		Sharpen.Monitors.NotifyAll(@lock);
	}

	protected internal virtual void CheckInitialized(string location) {
		if (!initialized.Get()) {
			throw new System.InvalidOperationException(location + " - window not initialized: " + this);
		}
	}

	public virtual bool IsOpen => !closed.Get();

	public virtual void Close() {
		if (!closed.GetAndSet(true)) {
			if (log.IsDebugEnabled()) {
				log.Debug("Closing {}", this);
			}
		}
		// just in case someone is still waiting
		lock (@lock) {
			Sharpen.Monitors.NotifyAll(@lock);
		}
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + suffix + "](" + Channel + ")";
	}
}
