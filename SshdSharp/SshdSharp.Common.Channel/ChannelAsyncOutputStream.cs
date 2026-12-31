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
using ChannelStreamWriter = SshdSharp.Common.Channel.Throttle.ChannelStreamWriter;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using IoOutputStream = SshdSharp.Common.Io.IoOutputStream;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using PacketBuffer = SshdSharp.Common.Session.Helpers.PacketBuffer;
using Session = SshdSharp.Common.Session.Session;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SshConstants = SshdSharp.Common.SshConstants;
using WritePendingException = SshdSharp.Common.Io.WritePendingException;

public class ChannelAsyncOutputStream : AbstractCloseable, IoOutputStream, ChannelHolder {
	/// <summary>
	/// The future describing the last executed *buffer* write <see cref="ChannelAsyncOutputStream.WriteBuffer"/>. Used
	/// for graceful closing.
	/// </summary>
	protected internal readonly AtomicReference<IoWriteFuture> lastWrite = new AtomicReference<IoWriteFuture>();

	/// <summary>
	/// Encapsulates the state of the current write operation. Access is always under lock (on writeState's monitor), the
	/// lock is held only shortly and never while writing.
	/// </summary>
	protected internal readonly ChannelAsyncOutputStream.WriteState writeState = new ChannelAsyncOutputStream.WriteState();

	private readonly global::SshdSharp.Common.Channel.Channel channelInstance;

	private readonly ChannelStreamWriter packetWriter;

	private readonly byte cmd;

	private readonly object packetWriteId;

	/// <param name="channel">
	/// The <see cref="global::SshdSharp.Common.Channel.Channel"/> through which the stream is communicating
	/// </param>
	/// <param name="cmd">
	/// Either <see cref="SshConstants.SSH_MSG_CHANNEL_DATA">SSH_MSG_CHANNEL_DATA</see> or
	///                <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA">SSH_MSG_CHANNEL_EXTENDED_DATA</see> indicating the
	///                output stream type
	/// </param>
	public ChannelAsyncOutputStream(global::SshdSharp.Common.Channel.Channel channel, byte cmd) {
		this.channelInstance = Objects.RequireNonNull<global::SshdSharp.Common.Channel.Channel>(channel, "No channel");
		this.packetWriter = channelInstance.ResolveChannelStreamWriter(channel, cmd);
		this.cmd = cmd;
		this.packetWriteId = channel.ToString() + "[" + SshConstants.GetCommandMessageName((sbyte)cmd) + "]";
	}

	public virtual global::SshdSharp.Common.Channel.Channel Channel => channelInstance;

	/// <summary>
	/// Either <see cref="SshConstants.SSH_MSG_CHANNEL_DATA">SSH_MSG_CHANNEL_DATA</see> or
	///         <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA">SSH_MSG_CHANNEL_EXTENDED_DATA</see> indicating the output
	///         stream type
	/// </summary>
	/// <value>
	/// Either <see cref="SshConstants.SSH_MSG_CHANNEL_DATA">SSH_MSG_CHANNEL_DATA</see> or
	///         <see cref="SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA">SSH_MSG_CHANNEL_EXTENDED_DATA</see> indicating the output
	///         stream type
	/// </value>
	public virtual byte CommandType => cmd;

	/// <summary>
	/// This write operation is asynchronous: if there is not enough window space, it may keep the write pending
	/// or write only part of the buffer and keep the rest pending. Concurrent writes are not allowed and will throw a
	/// <see cref="WritePendingException"/>. Any subsequent write must occur only once the returned future is
	/// fulfilled; for instance triggered via a listener on the returned future. Try to avoid doing a subsequent write
	/// directly in a future listener, though; doing so may lead to deep chains of nested listener calls with deep stack
	/// traces, and may ultimately lead to a stack overflow.
	/// </summary>
	/// <exception cref="WritePendingException">if a concurrent write is attempted</exception>
	public virtual IoWriteFuture WriteBuffer(Buffer buffer) {
		if (IsClosing) {
			throw new System.IO.EndOfStreamException("Closing: " + this);
		}
		IoWriteFutureImpl future = new IoWriteFutureImpl(packetWriteId, buffer);
		lock (writeState) {
			if (!AbstractCloseable.State.Opened.Equals(writeState.openState)) {
				// Double check.
				throw new System.IO.EndOfStreamException("Closing: " + this);
			}
			if (writeState.writeInProgress) {
				throw new WritePendingException("A write operation is already pending; cannot write " + buffer.Available() + " bytes");
			}
			writeState.totalLength = buffer.Available();
			writeState.toSend = writeState.totalLength;
			writeState.pendingWrite = future;
			writeState.writeInProgress = true;
		}
		lastWrite.Set(future);
		future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((f) => lastWrite.CompareAndSet(f, null)));
		DoWriteIfPossible(false);
		return future;
	}

	protected internal override void PreClose() {
		lock (writeState) {
			writeState.openState = state.Get();
		}
		base.PreClose();
	}

	protected internal override void DoCloseImmediately() {
		lock (writeState) {
			writeState.openState = state.Get();
		}
		try {
			// Can't close this in preClose(); a graceful close waits for the currently pending write to finish and thus
			// still needs the packet writer.
			if (!(packetWriter is global::SshdSharp.Common.Channel.Channel)) {
				try {
					packetWriter.Close();
				}
				catch (System.IO.IOException e) {
					Error("doCloseImmediately({}) Failed ({}) to close packet writer: {}", this, e.GetType().GetSimpleName(), e.Message, e);
				}
			}
			base.DoCloseImmediately();
		}
		finally {
			Shutdown();
		}
	}

	protected internal virtual void Shutdown() {
		IoWriteFutureImpl current = null;
		int total;
		int notSent;
		lock (writeState) {
			writeState.openState = AbstractCloseable.State.Closed;
			current = writeState.pendingWrite;
			writeState.pendingWrite = null;
			writeState.writeInProgress = false;
			total = writeState.totalLength;
			notSent = writeState.toSend;
		}
		lastWrite.Set(null);
		if (current != null) {
			TerminateFuture(current);
		}
		if (notSent > 0) {
			log.Warn("doCloseImmediately({}): still have {} bytes of {} on closing channel", this, notSent, total);
		}
	}

	protected internal virtual void TerminateFuture(IoWriteFutureImpl future) {
		if (!future.IsDone) {
			if (future.Buffer.Available() > 0) {
				future.Value = new System.IO.EndOfStreamException("Channel closing");
			}
			else {
				future.Value = Boolean.TRUE;
			}
		}
	}

	protected internal override CloseFuture DoCloseGracefully() {
		IoWriteFuture last = lastWrite.Get();
		IoWriteFutureImpl current;
		lock (writeState) {
			current = writeState.pendingWrite;
		}
		if (last == null) {
			return Builder().Build().Close(false);
		}
		if (log.IsDebugEnabled() && (current is ChannelAsyncOutputStream.BufferedFuture) && ((ChannelAsyncOutputStream.BufferedFuture)current).waitOnWindow) {
			log.Debug("doCloseGracefully({}): writing last data (waiting on window expansion)", this);
		}
		return Builder().When<IoWriteFuture>(last).Build().Close(false);
	}

	public virtual void OnWindowExpanded() {
		DoWriteIfPossible(true);
	}

	protected internal virtual void DoWriteIfPossible(bool resume) {
		IoWriteFutureImpl currentWrite = null;
		AbstractCloseable.State openState;
		lock (writeState) {
			writeState.windowExpanded |= resume;
			if (writeState.pendingWrite == null) {
				// Just set the flag if there's nothing to write, or a writePacket() call is in progress.
				// In the latter case, we'll check again below.
				return;
			}
			else {
				openState = writeState.openState;
				currentWrite = writeState.pendingWrite;
				writeState.pendingWrite = null;
				writeState.windowExpanded = false;
			}
		}
		while (currentWrite != null) {
			if (AbortWrite(openState)) {
				TerminateFuture(currentWrite);
				break;
			}
			IoWriteFutureImpl nextWrite = WritePacket(currentWrite, resume);
			if (nextWrite == null) {
				// We're either done, or we hooked up a listener to write the next chunk.
				break;
			}
			// We're waiting on the window to be expanded. If it already was expanded, try again, otherwise just record
			// the future; it'll be run via onWindowExpanded().
			lock (writeState) {
				openState = writeState.openState;
				if (writeState.windowExpanded) {
					writeState.windowExpanded = false;
					resume = true;
					currentWrite = nextWrite;
					// Try again.
				}
				else {
					if (!AbortWrite(openState)) {
						writeState.pendingWrite = nextWrite;
					}
					else {
						writeState.writeInProgress = false;
					}
					currentWrite = null;
				}
			}
			if (currentWrite == null && AbortWrite(openState)) {
				TerminateFuture(nextWrite);
				break;
			}
		}
	}

	private bool AbortWrite(AbstractCloseable.State openState) {
		// Allow writing if the stream is open or being gracefully closed. Note: the Session will still exist,
		// and the window may still be expanded. If the packet writer is the channel itself, the channel must
		// allow writing even if closing (until it finally is closed).
		return AbstractCloseable.State.Immediate.Equals(openState) || AbstractCloseable.State.Closed.Equals(openState);
	}

	/// <summary>
	/// Try to write as much of the current buffer as possible. If the buffer is larger than the packet size split it in
	/// packets, writing one after the other by chaining futures. If there is not enough window space, stop writing.
	/// Writing will be resumed once the window has been enlarged again.
	/// </summary>
	/// <param name="future"><see cref="IoWriteFutureImpl"/> for the current write</param>
	/// <param name="resume">whether being called in response to a remote window adjustment</param>
	/// <returns>
	/// <c>null</c> if all written, or if the rest will be written via a future listener. Otherwise a
	///                future for the remaining writes.
	/// </returns>
	protected internal virtual IoWriteFutureImpl WritePacket(IoWriteFutureImpl future, bool resume) {
		Buffer buffer = future.Buffer;
		int stillToSend = buffer.Available();
		if (stillToSend <= 0) {
			if (log.IsTraceEnabled()) {
				log.Trace("writePacket({}) current buffer sent", this);
			}
			lock (writeState) {
				writeState.writeInProgress = false;
			}
			future.Value = Boolean.TRUE;
			return null;
		}
		global::SshdSharp.Common.Channel.Channel channel = Channel;
		RemoteWindow remoteWindow = channel.RemoteWindow;
		// An erratum on RFC 4254 at https://www.rfc-editor.org/errata/rfc4254 claims that the 4 bytes for the data
		// length had to be included in window computations. Which raises the question of what should happen if the
		// remaining window size is < 4. If the peer waits for the window size to drop to zero before sending its window
		// adjustment, the channel would block, since we cannot even send a zero-sized data chunk to consume the last
		// bytes. Probably that erratum is itself erroneous?
		//
		// At least OpenSSH does appear *not* to include the 4 bytes for the data length in the window computations. It
		// does do so _partially_ for "datagram" (TunnelForward) channels, but there it appears to do it (as of OpenSSH
		// 9.1) inconsistently: when writing to the channel, it decreases the remote window size by the data length; but
		// when reading from the channel, it decreases the local window size by the data length + 4. That appears to be
		// a bug?
		//
		// PuTTY also does not include these 4 bytes.
		long remoteWindowSize = remoteWindow.Size;
		long packetSize = remoteWindow.PacketSize;
		int chunkLength = (int)JavaMath.Min(stillToSend, JavaMath.Min(packetSize, remoteWindowSize));
		IoWriteFutureImpl f = future;
		if (chunkLength < stillToSend && !(f is ChannelAsyncOutputStream.BufferedFuture)) {
			// We can send only part of the data remaining: copy the buffer (if it hasn't been copied before) because
			// the original may be re-used, then send the bit we can send, and queue up a future for sending the rest.
			Buffer copied = new ByteArrayBuffer(stillToSend);
			copied.PutBuffer(buffer, false);
			f = new ChannelAsyncOutputStream.BufferedFuture(future.Id, copied);
			f.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((w) => future.Value = w.Exception != null ? w.Exception : w.IsWritten));
		}
		if (chunkLength <= 0) {
			// Cannot send anything now -- we have to wait for a window adjustment.
			if (log.IsTraceEnabled()) {
				log.Trace("writePacket({})[resume={}] waiting for window space {}", this, resume, remoteWindowSize);
			}
			((ChannelAsyncOutputStream.BufferedFuture)f).waitOnWindow = true;
			return f;
		}
		if (f is ChannelAsyncOutputStream.BufferedFuture) {
			((ChannelAsyncOutputStream.BufferedFuture)f).waitOnWindow = false;
		}
		buffer = f.Buffer;
		// Write the chunk
		if (log.IsTraceEnabled()) {
			log.Trace("writePacket({})[resume={}] attempting to write {} out of {}", this, resume, chunkLength, stillToSend);
		}
		if (chunkLength >= (Integer.MAX_VALUE - 12)) {
			// This check is a bit pointless. We allocate a buffer in createSendBuffer of chunkLength + 12 bytes, but:
			// 1. session.createBuffer() will add more for SSH protocol overheads like the header and padding.
			// 2. Some Java VMs may have a limit that is actually a few bytes short of Integer.MAX_VALUE.
			// 3. The channel's packet size should never be that large.
			System.ArgumentException error = new System.ArgumentException("Command " + SshConstants.GetCommandMessageName((sbyte)cmd) + " length (" + chunkLength + ") exceeds int boundaries");
			lock (writeState) {
				writeState.writeInProgress = false;
			}
			f.Value = error;
			throw error;
		}
		remoteWindow.Consume(chunkLength);
		IoWriteFuture writeFuture;
		try {
			writeFuture = packetWriter.WriteData(CreateSendBuffer(buffer, channel, chunkLength));
		}
		catch (System.Exception e) {
			lock (writeState) {
				writeState.writeInProgress = false;
			}
			f.Value = e;
			return null;
		}
		IoWriteFutureImpl thisFuture = f;
		writeFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((w) => OnWritten(thisFuture, stillToSend, chunkLength, w)));
		// If something remains it will be written via the listener we just added.
		return null;
	}

	protected internal virtual void OnWritten(IoWriteFutureImpl future, int total, int length, IoWriteFuture f) {
		if (f.IsWritten) {
			if (total > length) {
				if (log.IsTraceEnabled()) {
					log.Trace("onWritten({}) completed write of {} out of {}", this, length, total);
				}
				lock (writeState) {
					writeState.toSend -= length;
					writeState.pendingWrite = future;
				}
				DoWriteIfPossible(false);
			}
			else {
				lock (writeState) {
					writeState.toSend = 0;
					writeState.pendingWrite = null;
					writeState.writeInProgress = false;
				}
				if (log.IsTraceEnabled()) {
					log.Trace("onWritten({}) completed write len={}", this, total);
				}
				future.Value = Boolean.TRUE;
			}
		}
		else {
			System.Exception reason = f.Exception;
			Debug("onWritten({}) failed ({}) to complete write of {} out of {}: {}", this, reason.GetType().GetSimpleName(), length, total, reason.Message, reason);
			lock (writeState) {
				writeState.pendingWrite = null;
				writeState.writeInProgress = false;
			}
			future.Value = reason;
		}
	}

	protected internal virtual Buffer CreateSendBuffer(Buffer buffer, global::SshdSharp.Common.Channel.Channel channel, int length) {
		SessionContext.ValidateSessionPayloadSize(length, "Invalid send buffer length: %d");
		if (buffer is PacketBuffer && buffer.Available() == length && cmd == SshConstants.SSH_MSG_CHANNEL_DATA) {
			// Caller had prepared a packet buffer with SSH header and everything already,
			// and we're writing it completely.
			//
			// Fill in cmd and length, and off we go.
			int wpos = buffer.Wpos();
			buffer.Rpos(SshConstants.SSH_PACKET_HEADER_LEN);
			buffer.Wpos(SshConstants.SSH_PACKET_HEADER_LEN);
			buffer.PutByte(cmd);
			buffer.PutUInt(channel.Recipient);
			buffer.PutUInt(length);
			buffer.Wpos(wpos);
			return buffer;
		}
		Session s = channel.Session;
		Buffer buf = s.CreateBuffer(cmd, length + 12);
		buf.PutUInt(channel.Recipient);
		if (cmd == SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA) {
			buf.PutUInt(SshConstants.SSH_EXTENDED_DATA_STDERR);
		}
		buf.PutUInt(length);
		buf.PutRawBytes(buffer.Array(), buffer.Rpos(), length);
		buffer.Rpos(buffer.Rpos() + length);
		return buf;
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Channel + "] cmd=" + SshConstants.GetCommandMessageName(cmd & 0xFF);
	}

	/// <summary>
	/// Marker type to avoid repeated buffering in
	/// <see cref="ChannelAsyncOutputStream.WritePacket"/>.
	/// </summary>
	protected internal class BufferedFuture : IoWriteFutureImpl {
		protected internal bool waitOnWindow;

		internal BufferedFuture(object id, global::SshdSharp.Common.Util.Buffer.Buffer buffer) : base(id, buffer) {
		}
	}

	/// <summary>Collects state variables; access is always synchronized on the single instance per stream.</summary>
	protected internal class WriteState {
		/// <summary>
		/// The future describing the current packet write; if <c>null</c>, there is nothing to write or
		/// <see cref="ChannelAsyncOutputStream.WritePacket"/> is running.
		/// </summary>
		protected internal IoWriteFutureImpl pendingWrite;

		/// <summary>
		/// Flag to throw an exception if non-sequential <see cref="ChannelAsyncOutputStream.WriteBuffer"/> calls
		/// should occur.
		/// </summary>
		protected internal bool writeInProgress;

		/// <summary>
		/// Set to true when there was a remote window expansion while
		/// <see cref="ChannelAsyncOutputStream.WritePacket"/> was in progress. If set,
		/// <see cref="ChannelAsyncOutputStream.DoWriteIfPossible"/> will run a
		/// <see cref="ChannelAsyncOutputStream.WritePacket"/> again.
		/// </summary>
		protected internal bool windowExpanded;

		/// <summary>A copy of this stream's state as set by the superclass.</summary>
		protected internal AbstractCloseable.State openState = AbstractCloseable.State.Opened;

		/// <summary>Number of bytes to send in total.</summary>
		protected internal int totalLength;

		/// <summary>Number of bytes still to send.</summary>
		protected internal int toSend;

		protected internal WriteState() {
		}
	}
}
