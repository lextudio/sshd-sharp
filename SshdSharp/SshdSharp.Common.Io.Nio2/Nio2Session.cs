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
namespace SshdSharp.Common.Io.Nio2;

using Sharpen;
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using IoService = SshdSharp.Common.Io.IoService;
using IoSession = SshdSharp.Common.Io.IoSession;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using Readable = SshdSharp.Common.Util.Readable;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class Nio2Session : AbstractCloseable, IoSession {
	public const int DEFAULT_READBUF_SIZE = 32 * 1024;

	private static readonly AtomicLong SESSION_ID_GENERATOR = new AtomicLong(100L);

	private readonly long id = SESSION_ID_GENERATOR.IncrementAndGet();

	private readonly Nio2Service service;

	private readonly IoHandler ioHandler;

	private readonly AsynchronousSocketChannel socketChannel;

	private readonly Map<object, object> attributes = new HashMap<object, object>();

	private readonly SocketAddress localAddress;

	private readonly SocketAddress remoteAddress;

	private readonly SocketAddress acceptanceAddress;

	private readonly PropertyResolver propertyResolver;

	private readonly Queue<Nio2DefaultIoWriteFuture> writes = new ConcurrentLinkedQueue<Nio2DefaultIoWriteFuture>();

	private readonly AtomicReference<Nio2DefaultIoWriteFuture> currentWrite = new AtomicReference<Nio2DefaultIoWriteFuture>();

	private readonly AtomicLong readCyclesCounter = new AtomicLong();

	private readonly AtomicLong lastReadCycleStart = new AtomicLong();

	private readonly AtomicLong writeCyclesCounter = new AtomicLong();

	private readonly AtomicLong lastWriteCycleStart = new AtomicLong();

	private readonly AtomicBoolean outputShutDown = new AtomicBoolean();

	private readonly object suspendLock = new object();

	private volatile bool suspend;

	private volatile Runnable readRunnable;

	private Thread readerThread;

	public Nio2Session(Nio2Service service, PropertyResolver propertyResolver, IoHandler handler, AsynchronousSocketChannel socket, SocketAddress acceptanceAddress) {
		this.service = Objects.RequireNonNull<Nio2Service>(service, "No service instance");
		this.propertyResolver = Objects.RequireNonNull<PropertyResolver>(propertyResolver, "No property resolver");
		this.ioHandler = Objects.RequireNonNull<IoHandler>(handler, "No IoHandler");
		this.socketChannel = Objects.RequireNonNull<AsynchronousSocketChannel>(socket, "No socket channel");
		this.localAddress = socket.GetLocalAddress();
		this.remoteAddress = socket.GetRemoteAddress();
		this.acceptanceAddress = acceptanceAddress;
		if (log.IsDebugEnabled()) {
			log.Debug("Creating IoSession on {} from {} via {}", localAddress, remoteAddress, acceptanceAddress);
		}
	}

	public virtual long GetId() {
		return id;
	}

	public virtual object GetAttribute(object key) {
		lock (attributes) {
			return attributes.Get(key);
		}
	}

	public virtual object SetAttribute(object key, object value) {
		lock (attributes) {
			return attributes.Put(key, value);
		}
	}

	public virtual object SetAttributeIfAbsent(object key, object value) {
		lock (attributes) {
			return attributes.PutIfAbsent(key, value);
		}
	}

	public virtual object RemoveAttribute(object key) {
		lock (attributes) {
			return attributes.Remove(key);
		}
	}

	public virtual SocketAddress GetRemoteAddress() {
		return remoteAddress;
	}

	public virtual SocketAddress GetLocalAddress() {
		return localAddress;
	}

	public virtual SocketAddress GetAcceptanceAddress() {
		return acceptanceAddress;
	}

	public virtual AsynchronousSocketChannel GetSocket() {
		return socketChannel;
	}

	public virtual IoHandler GetIoHandler() {
		return ioHandler;
	}

	/*
	 * Intended for tests simulating a sudden connection drop only! Do not call otherwise.
	 */
	public virtual void Suspend() {
		// Invoked reflectively in org.apache.sshd.client.ClientTest
		AsynchronousSocketChannel socket = GetSocket();
		try {
			socket.ShutdownInput();
		}
		catch (System.IO.IOException e) {
			Debug("suspend({}) failed ({}) to shutdown input: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
		try {
			socket.ShutdownOutput();
		}
		catch (System.IO.IOException e) {
			if (log.IsDebugEnabled()) {
				Debug("suspend({}) failed ({}) to shutdown output: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			}
		}
	}

	public virtual IoWriteFuture WriteBuffer(Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("writeBuffer({}) writing {} bytes", this, buffer.Available());
		}
		ByteBuffer buf = ByteBuffer.Wrap(buffer.Array(), buffer.Rpos(), buffer.Available());
		Nio2DefaultIoWriteFuture future = new Nio2DefaultIoWriteFuture(GetRemoteAddress(), null, buf);
		if (IsClosing()) {
			System.Exception exc = new ClosedChannelException();
			future.SetException(exc);
			ExceptionCaught(exc);
			return future;
		}
		writes.Add(future);
		StartWriting();
		return future;
	}

	protected internal virtual void ExceptionCaught(System.Exception exc) {
		if (closeFuture.IsClosed()) {
			return;
		}
		AsynchronousSocketChannel socket = GetSocket();
		if (((Closeable)this).IsOpen() && socket.IsOpen()) {
			IoHandler handler = GetIoHandler();
			try {
				if (log.IsDebugEnabled()) {
					log.Debug("exceptionCaught({}) caught {}[{}] - calling handler", this, exc.GetType().GetSimpleName(), exc.Message);
				}
				handler.ExceptionCaught(this, exc);
			}
			catch (System.Exception e) {
				System.Exception t = ExceptionUtils.PeelException(e);
				Debug("exceptionCaught({}) Exception handler threw {}, closing the session: {}", this, t.GetType().GetSimpleName(), t.Message, t);
			}
		}
		Close(true);
	}

	protected internal override CloseFuture DoCloseGracefully() {
		object closeId = ToString();
		return Builder().When<IoWriteFuture>(closeId, writes).Run(closeId, new RunnableLambda(() => {
			try {
				AsynchronousSocketChannel socket = GetSocket();
				if (socket.IsOpen()) {
					socket.ShutdownOutput();
				}
			}
			catch (System.IO.IOException e) {
				log.Trace("doCloseGracefully({}) {} while shutting down output: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			}
		})).Build().Close(false);
	}

	protected internal override void DoCloseImmediately() {
		bool debugEnabled = log.IsDebugEnabled();
		while (true) {
			// Cancel pending requests informing them of the cancellation
			Nio2DefaultIoWriteFuture future = writes.Poll();
			if (future != null) {
				if (future.IsWritten()) {
					if (debugEnabled) {
						log.Debug("doCloseImmediately({}) skip already written future={}", this, future);
					}
					continue;
				}
				System.Exception error = future.GetException();
				if (error == null) {
					if (debugEnabled) {
						log.Debug("doCloseImmediately({}) signal write abort for future={}", this, future);
					}
					future.SetException(new WriteAbortedException("Write request aborted due to immediate session close", null));
				}
			}
			else {
				break;
			}
		}
		AsynchronousSocketChannel socket = GetSocket();
		try {
			if (debugEnabled) {
				log.Debug("doCloseImmediately({}) closing socket={}", this, socket);
			}
			socket.Close();
			if (debugEnabled) {
				log.Debug("doCloseImmediately({}) socket={} closed", this, socket);
			}
		}
		catch (System.IO.IOException e) {
			Debug("doCloseImmediately({}) {} caught while closing socket={}: {}", this, e.GetType().GetSimpleName(), socket, e.Message, e);
		}
		service.SessionClosed(this);
		base.DoCloseImmediately();
		IoHandler handler = GetIoHandler();
		try {
			handler.SessionClosed(this);
		}
		catch (System.Exception e) {
			Debug("doCloseImmediately({}) {} while calling IoHandler#sessionClosed: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
		lock (attributes) {
			attributes.Clear();
		}
	}

	// co-variant return
	public virtual Nio2Service GetService() {
		return service;
	}

	public virtual void ShutdownOutputStream() {
		if (outputShutDown.CompareAndSet(false, true)) {
			// Schedule a "shut down the output stream" fake write packet with a null buffer. Let already pending writes
			// finish first.
			Nio2DefaultIoWriteFuture future = new Nio2DefaultIoWriteFuture("shutdown-" + GetRemoteAddress(), null, null);
			writes.Add(future);
			StartWriting();
		}
	}

	protected internal virtual void DoShutdownOutputStream(Nio2DefaultIoWriteFuture future, AsynchronousSocketChannel socket) {
		try {
			if (socket.IsOpen()) {
				if (log.IsDebugEnabled()) {
					log.Debug("doShutdownOutputStream({})", this);
				}
				try {
					socket.ShutdownOutput();
				}
				catch (ClosedChannelException e) {
					// This may get called on a Channel EOF in TCP/IP port forwarding. But reading and writing run
					// asynchronously, so it is possible that the socket channel is actually closed here and the
					// producer that wrote into this channel has already disconnected.
					//
					// As this is asynchronous, there is a race condition here. The isOpen() test above does not
					// guarantee that the socket channel is indeed open when we call shutdownOutput().
					//
					// In any case it's safe here to ignore this exception as we're trying to shut down an external end
					// of a TCP/IP port forwarding.
					if (log.IsTraceEnabled()) {
						log.Trace("doShutdownOutputStream({}): socket is already closed", this);
					}
				}
			}
			// Remove the future before fulfilling it to avoid spurious debug logging in doCloseImmediately().
			writes.Remove(future);
			future.SetWritten();
			// Remove the future. Also tries to start a new write cycle: this will fail if there are still write
			// requests, but there should never be any, and then startWriting() will just do nothing.
			FinishWrite(future);
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			HandleWriteCycleFailure(future, socket, null, 0, e, null);
		}
	}

	public virtual void StartReading() {
		StartReading(CoreModuleProperties.NIO2_READ_BUFFER_SIZE.GetRequired(propertyResolver).Value);
	}

	public virtual void StartReading(int bufSize) {
		StartReading(new byte[bufSize]);
	}

	public virtual void StartReading(byte[] buf) {
		StartReading(buf, 0, buf.Length);
	}

	public virtual void StartReading(byte[] buf, int offset, int len) {
		StartReading(ByteBuffer.Wrap(buf, offset, len));
	}

	public virtual void StartReading(ByteBuffer buffer) {
		DoReadCycle(buffer, Readable.DoReadable(buffer));
	}

	protected internal virtual void DoReadCycle(ByteBuffer buffer, Readable bufReader) {
		Nio2CompletionHandler<int?, object> completion = Objects.RequireNonNull<Nio2CompletionHandler<int?, object>>(CreateReadCycleCompletionHandler(buffer, bufReader), "No completion handler created");
		DoReadCycle(buffer, completion);
	}

	internal sealed class Nio2CompletionHandler_1 : Nio2CompletionHandler<int?, object> {
		internal Nio2CompletionHandler_1(Nio2Session outer_, ByteBuffer val_buffer, Readable val_bufReader) {
			this.outer_ = outer_;
			this.val_buffer = val_buffer;
			this.val_bufReader = val_bufReader;
		}

		protected internal override void OnCompleted(int? result, object attachment) {
			outer_.readerThread = Thread.CurrentThread();
			try {
				outer_.HandleReadCycleCompletion(val_buffer, val_bufReader, this, result, attachment);
			}
			finally {
				outer_.readerThread = null;
			}
		}

		protected internal override void OnFailed(System.Exception exc, object attachment) {
			outer_.readerThread = null;
			outer_.HandleReadCycleFailure(val_buffer, val_bufReader, exc, attachment);
		}

		internal readonly ByteBuffer val_buffer;

		internal readonly Readable val_bufReader;

		internal readonly Nio2Session outer_;
	}

	protected internal virtual Nio2CompletionHandler<int?, object> CreateReadCycleCompletionHandler(ByteBuffer buffer, Readable bufReader) {
		return new Nio2CompletionHandler_1(this, buffer, bufReader);
	}

	protected internal virtual void HandleReadCycleCompletion(ByteBuffer buffer, Readable bufReader, Nio2CompletionHandler<int?, object> completionHandler, int? result, object attachment) {
		try {
			bool debugEnabled = log.IsDebugEnabled();
			if (result.Value >= 0) {
				if (log.IsTraceEnabled()) {
					log.Trace("handleReadCycleCompletion({}) read {} bytes after {} nanos at cycle={}", this, result, JavaSystem.NanoTime() - lastReadCycleStart.Get(), readCyclesCounter);
				}
				buffer.Flip();
				IoHandler handler = GetIoHandler();
				handler.MessageReceived(this, bufReader);
				if (!closeFuture.IsClosed()) {
					DoReadCycle(buffer, completionHandler);
				}
				else {
					if (debugEnabled) {
						log.Debug("handleReadCycleCompletion({}) IoSession has been closed, stop reading", this);
					}
				}
			}
			else {
				if (debugEnabled) {
					log.Debug("handleReadCycleCompletion({}) Socket has been disconnected (result={}), closing IoSession now", this, result);
				}
				Close(true);
			}
		}
		catch (System.Exception exc) {
			completionHandler.Failed(exc, attachment);
		}
	}

	protected internal virtual void HandleReadCycleFailure(ByteBuffer buffer, Readable bufReader, System.Exception exc, object attachment) {
		Debug("handleReadCycleFailure({}) {} after {} nanos at read cycle={}: {}", this, exc.GetType().GetSimpleName(), JavaSystem.NanoTime() - lastReadCycleStart.Get(), readCyclesCounter, exc.Message, exc);
		ExceptionCaught(exc);
	}

	public virtual void SuspendRead() {
		log.Trace("suspendRead({})", this);
		bool prev = suspend;
		suspend = true;
		if (!prev) {
			log.Debug("suspendRead({}) requesting read suspension", this);
		}
	}

	public virtual void ResumeRead() {
		log.Trace("resumeRead({})", this);
		if (suspend) {
			Runnable runnable;
			lock (suspendLock) {
				suspend = false;
				runnable = readRunnable;
				readRunnable = null;
			}
			if (runnable != null && !Thread.CurrentThread().Equals(readerThread)) {
				log.Debug("resumeRead({}) resuming read", this);
				// Must run in a separate thread. We must not synchronously call doReadCycle() here: if
				// resumeRead() is called in a future listener, it may execute on an I/O thread handling some other
				// read of another session. If data is available, the NIO2 library may execute the read synchronously,
				// and will keep doing so up to a stack nesting level of completion handlers of 16 by default (system
				// property "sun.nio.ch.maxCompletionHandlersOnStack") before forcing a truly asynchronous read. This
				// means the original handler handling a completely different read will not return and will not try to
				// read from its session until these 16 other reads for the resumed session are all dealt with.
				// Completion handlers should run quickly and must not block. While it won't block, doing up to 16
				// nested synchronous reads is not exactly "quickly".
				service.GetExecutorService().Execute(runnable);
			}
			// If we resume in the reader thread, we're still in our own completion handler, which will execute the
			// read. So there is no need to run the runnable.
			//
			// If there is no runnable, we suspended and resumed without any intervening read attempt. In that case,
			// there _must_ be a completion handler running on _some_ thread, and it will execute the next read.
		}
	}

	protected internal virtual void DoReadCycle(ByteBuffer buffer, Nio2CompletionHandler<int?, object> completion) {
		if (suspend) {
			log.Debug("doReadCycle({}) suspending reading", this);
			lock (suspendLock) {
				if (suspend) {
					readRunnable = new RunnableLambda(() => DoReadCycle(buffer, completion));
					return;
				}
			}
		}
		AsynchronousSocketChannel socket = GetSocket();
		Duration readTimeout = CoreModuleProperties.NIO2_READ_TIMEOUT.GetRequired(propertyResolver);
		readCyclesCounter.IncrementAndGet();
		lastReadCycleStart.Set(JavaSystem.NanoTime());
		buffer.Clear();
		socket.Read<object>(buffer, readTimeout.ToMillis(), TimeUnit.MILLISECONDS, null, completion);
	}

	protected internal virtual void StartWriting() {
		Nio2DefaultIoWriteFuture future = writes.Peek();
		if (future == null) {
			return;
		}
		if (!currentWrite.CompareAndSet(null, future)) {
			return;
		}
		try {
			AsynchronousSocketChannel socket = GetSocket();
			ByteBuffer buffer = future.GetBuffer();
			if (buffer == null) {
				// Marker for shutting down the output stream
				DoShutdownOutputStream(future, socket);
			}
			else {
				Nio2CompletionHandler<int?, object> handler = Objects.RequireNonNull<Nio2CompletionHandler<int?, object>>(CreateWriteCycleCompletionHandler(future, socket, buffer), "No write cycle completion handler created");
				DoWriteCycle(buffer, handler);
			}
		}
		catch (System.Exception e) {
			future.SetException(e);
			FinishWrite(future);
			if (Sharpen.Throwables.IsRuntime(e)) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void DoWriteCycle(ByteBuffer buffer, Nio2CompletionHandler<int?, object> completion) {
		AsynchronousSocketChannel socket = GetSocket();
		Duration writeTimeout = CoreModuleProperties.NIO2_MIN_WRITE_TIMEOUT.GetRequired(propertyResolver);
		writeCyclesCounter.IncrementAndGet();
		lastWriteCycleStart.Set(JavaSystem.NanoTime());
		socket.Write<object>(buffer, writeTimeout.ToMillis(), TimeUnit.MILLISECONDS, null, completion);
	}

	internal sealed class Nio2CompletionHandler_2 : Nio2CompletionHandler<int?, object> {
		internal Nio2CompletionHandler_2(Nio2Session outer_, Nio2DefaultIoWriteFuture val_future, AsynchronousSocketChannel val_socket, ByteBuffer val_buffer, int val_writeLen) {
			this.outer_ = outer_;
			this.val_future = val_future;
			this.val_socket = val_socket;
			this.val_buffer = val_buffer;
			this.val_writeLen = val_writeLen;
		}

		protected internal override void OnCompleted(int? result, object attachment) {
			outer_.HandleCompletedWriteCycle(val_future, val_socket, val_buffer, val_writeLen, this, result, attachment);
		}

		protected internal override void OnFailed(System.Exception exc, object attachment) {
			outer_.HandleWriteCycleFailure(val_future, val_socket, val_buffer, val_writeLen, exc, attachment);
		}

		internal readonly Nio2DefaultIoWriteFuture val_future;

		internal readonly AsynchronousSocketChannel val_socket;

		internal readonly ByteBuffer val_buffer;

		internal readonly int val_writeLen;

		internal readonly Nio2Session outer_;
	}

	protected internal virtual Nio2CompletionHandler<int?, object> CreateWriteCycleCompletionHandler(Nio2DefaultIoWriteFuture future, AsynchronousSocketChannel socket, ByteBuffer buffer) {
		int writeLen = buffer.Remaining();
		return new Nio2CompletionHandler_2(this, future, socket, buffer, writeLen);
	}

	protected internal virtual void HandleCompletedWriteCycle(Nio2DefaultIoWriteFuture future, AsynchronousSocketChannel socket, ByteBuffer buffer, int writeLen, Nio2CompletionHandler<int?, object> completionHandler, int? result, object attachment) {
		if (buffer.HasRemaining()) {
			try {
				if (log.IsDebugEnabled()) {
					log.Debug("handleCompletedWriteCycle({}) incomplete write of writeLen={}. Written result={}, resume writing buffer.remaining()={} at cycle={} after {} nanos", this, writeLen, result, buffer.Remaining(), writeCyclesCounter.Get(), JavaSystem.NanoTime() - lastWriteCycleStart.Get());
				}
				DoWriteCycle(buffer, completionHandler);
			}
			catch (System.Exception t) {
				Warn("handleCompletedWriteCycle({}) {} while writing to socket len={}, result={}: {}", this, t.GetType().GetSimpleName(), writeLen, result, t.Message, t);
				future.SetException(t);
				FinishWrite(future);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("handleCompletedWriteCycle({}) finished writing len={} at cycle={} after {} nanos", this, writeLen, writeCyclesCounter.Get(), JavaSystem.NanoTime() - lastWriteCycleStart.Get());
			}
			// This should be called before future.setWritten() to avoid WriteAbortedException
			// to be thrown by doCloseImmediately when called in the listener of doCloseGracefully
			writes.Remove(future);
			future.SetWritten();
			FinishWrite(future);
		}
	}

	protected internal virtual void HandleWriteCycleFailure(Nio2DefaultIoWriteFuture future, AsynchronousSocketChannel socket, ByteBuffer buffer, int writeLen, System.Exception exc, object attachment) {
		if (log.IsDebugEnabled()) {
			Debug("handleWriteCycleFailure({}) failed ({}) to write {} bytes at write cycle={} after {} nanos: {}", this, exc.GetType().GetSimpleName(), writeLen, writeCyclesCounter, JavaSystem.NanoTime() - lastWriteCycleStart.Get(), exc.Message, exc);
		}
		future.SetException(exc);
		ExceptionCaught(exc);
		// see SSHD-743
		try {
			FinishWrite(future);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			if (log.IsTraceEnabled()) {
				log.Trace("handleWriteCycleFailure({}) failed ({}) to finish writing: {}", this, e.GetType().GetSimpleName(), e.Message);
			}
		}
	}

	protected internal virtual void FinishWrite(Nio2DefaultIoWriteFuture future) {
		writes.Remove(future);
		currentWrite.CompareAndSet(future, null);
		StartWriting();
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[local=" + GetLocalAddress() + ", remote=" + GetRemoteAddress() + "]";
	}

	IoService IoSession.GetService() {
		return GetService();
	}
}
