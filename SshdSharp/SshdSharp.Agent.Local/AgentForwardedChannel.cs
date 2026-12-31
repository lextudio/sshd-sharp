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
namespace SshdSharp.Agent.Local;

using Sharpen;
using AbstractAgentProxy = SshdSharp.Agent.Common.AbstractAgentProxy;
using AbstractClientChannel = SshdSharp.Client.Channel.AbstractClientChannel;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelOutputStream = SshdSharp.Common.Channel.ChannelOutputStream;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using ISession = SshdSharp.Common.Session.ISession;
using ISshAgent = SshdSharp.Agent.ISshAgent;
using IStreamingChannel = SshdSharp.Common.Channel.IStreamingChannel;
using PropertyResolverUtils = SshdSharp.Common.PropertyResolverUtils;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

public class AgentForwardedChannel : AbstractClientChannel {
	/// <summary>Time to wait for new incoming messages before checking if the channel is still active</summary>
	[Sharpen.JavaName("MESSAGE_POLL_FREQUENCY")] public const string MessagePollFrequency = "agent-fwd-channel-message-poll-time";

	/// <summary>Default value for <c>#MESSAGE_POLL_FREQUENCY</c></summary>
	[Sharpen.JavaName("DEFAULT_MESSAGE_POLL_FREQUENCY")] public static readonly long DefaultMessagePollFrequency = TimeUnit.MINUTES.ToMillis(2L);

	private readonly Queue<Buffer> messages = new ArrayBlockingQueue<Buffer>(10);

	private readonly Buffer receiveBuffer = new ByteArrayBuffer();

	public AgentForwardedChannel(string channelType) : base(channelType) {
		// Wake up waitForMessageBuffer to sense the closure
		AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((f) => {
			lock (messages) {
				Sharpen.Monitors.NotifyAll(messages);
			}
		}));
	}

	internal sealed class AbstractAgentProxy_1 : AbstractAgentProxy {
		internal AbstractAgentProxy_1(AgentForwardedChannel outer_, ICloseableExecutorService base0_) : base(base0_) {
			this.outer_ = outer_;
		}

		internal readonly AtomicBoolean open = new AtomicBoolean(true);

		public override bool IsOpen() {
			return open.Get();
		}

		protected internal override Buffer Request(Buffer buffer) {
			return this.outer_.Request(buffer);
		}

		public override void Close() {
			if (open.GetAndSet(false)) {
				this.outer_.Close(false);
				base.Close();
			}
		}

		internal readonly AgentForwardedChannel outer_;
	}

	public virtual ISshAgent GetAgent() {
		AbstractAgentProxy rtn = new AbstractAgentProxy_1(this, null);
		string chType = PropertyResolverUtils.GetString(Session, CoreModuleProperties.AgentForwardingType);
		rtn.ChannelType = chType;
		return rtn;
	}

	protected internal virtual Buffer Request(Buffer buffer) {
		int reqLen = buffer.Available();
		lock (messages) {
			OutputStream outputStream = InvertedIn;
			outputStream.Write(buffer.Array(), buffer.Rpos(), reqLen);
			outputStream.Flush();
			global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
			wLocal.Release(reqLen);
			return WaitForMessageBuffer();
		}
	}

	// NOTE: assumes messages lock is obtained prior to calling this method
	protected internal virtual Buffer WaitForMessageBuffer() {
		ISession session = Session;
		long idleTimeout = PropertyResolverUtils.GetLongProperty(session, MessagePollFrequency, DefaultMessagePollFrequency);
		if (idleTimeout <= 0L) {
			idleTimeout = DefaultMessagePollFrequency;
		}
		bool traceEnabled = log.IsTraceEnabled();
		for (int count = 1; ; count++) {
			if (IsClosing || (!((ICloseable)this).IsOpen())) {
				throw new SshException("Channel is being closed");
			}
			if (!messages.IsEmpty()) {
				return messages.Poll();
			}
			if (traceEnabled) {
				log.Trace("waitForMessageBuffer({}) wait iteration #{}", this, count);
			}
			try {
				Sharpen.Monitors.Wait(messages, idleTimeout);
			}
			catch (System.Threading.ThreadInterruptedException e) {
				throw (System.IO.IOException)(new InterruptedIOException("Interrupted while waiting for messages at iteration #" + count)).InitCause(e);
			}
		}
	}

	protected internal override void DoOpen() {
		ValidateUtils.CheckTrue(!IStreamingChannel.Streaming.Async.Equals(streaming), "Asynchronous streaming isn't supported yet on this channel");
		invertedIn = new ChannelOutputStream(this, RemoteWindow, log, SshConstants.SshMsgChannelData, true);
	}

	protected internal override void DoWriteData(byte[] data, int off, long len) {
		ValidateUtils.CheckTrue(len <= Integer.MAX_VALUE, "Data length exceeds int boundaries: %d", len);
		Buffer message = null;
		lock (receiveBuffer) {
			receiveBuffer.PutBuffer(new ByteArrayBuffer(data, off, (int)len));
			if (receiveBuffer.Available() >= Integer.BYTES) {
				off = receiveBuffer.Rpos();
				len = receiveBuffer.GetInt();
				receiveBuffer.Rpos(off);
				if (receiveBuffer.Available() >= (Integer.BYTES + len)) {
					message = new ByteArrayBuffer(receiveBuffer.GetBytes());
					receiveBuffer.Compact();
				}
			}
		}
		if (message != null) {
			lock (messages) {
				messages.Offer(message);
				Sharpen.Monitors.NotifyAll(messages);
			}
		}
	}
}
