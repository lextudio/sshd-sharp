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
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAttributeRepository = SshdSharp.Common.IAttributeRepository;
using IChannelStreamWriterResolver = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolver;
using IChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.IChannelStreamWriterResolverManager;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;
using ICloseableExecutorService = SshdSharp.Common.Util.Threads.ICloseableExecutorService;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IExecutorServiceCarrier = SshdSharp.Common.Util.Threads.IExecutorServiceCarrier;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IPropertyResolver = SshdSharp.Common.IPropertyResolver;
using ISession = SshdSharp.Common.Session.ISession;
using Int2IntFunction = SshdSharp.Common.Util.Functors.Int2IntFunction;
using IoBaseCloseable = SshdSharp.Common.Util.Closeable.IoBaseCloseable;
using IoUtils = SshdSharp.Common.Util.Io.IoUtils;
using SimpleCloseable = SshdSharp.Common.Util.Closeable.SimpleCloseable;
using SshChannelInvalidPacketException = SshdSharp.Common.Channel.Exception.SshChannelInvalidPacketException;
using SshConstants = SshdSharp.Common.SshConstants;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Provides common client/server channel functionality</summary>
public abstract class AbstractChannel : AbstractInnerCloseable, IChannel, IExecutorServiceCarrier {
	/// <summary>Default growth factor function used to resize response buffers</summary>
	[Sharpen.JavaName("RESPONSE_BUFFER_GROWTH_FACTOR")] public static readonly IntUnaryOperator ResponseBufferGrowthFactor = Int2IntFunction.Add(Byte.SIZE);

	/// <summary>
	/// A default <see cref="AbstractChannel.IPacketValidator"/> that enforces that the packet size is not greater than the maximum packet size
	/// of the channel's local window.
	/// </summary>
	// Plus 4 because there seems to be some confusion about whether or not the maximum packet size for a channel
	// includes the packet length field itself.
	[Sharpen.JavaName("DEFAULT_PACKET_VALIDATOR")] public static readonly AbstractChannel.IPacketValidator DefaultPacketValidator = new AbstractChannel.PacketValidatorLambda((packetSize, maxPacketSize, extendedData) => packetSize <= maxPacketSize + 4);

	protected internal class GracefulState : Sharpen.Enum {
		public static readonly GracefulState Opened = (GracefulState)new GracefulState().Init("Opened", 0);

		public static readonly GracefulState CloseSent = (GracefulState)new GracefulState().Init("CloseSent", 1);

		public static readonly GracefulState CloseReceived = (GracefulState)new GracefulState().Init("CloseReceived", 2);

		public static readonly GracefulState Closed = (GracefulState)new GracefulState().Init("Closed", 3);

		private static readonly GracefulState[] values_ = { Opened, CloseSent, CloseReceived, Closed };

		public static GracefulState[] Values() {
			return (GracefulState[])values_.Clone();
		}

		public static GracefulState ValueOf(string name) {
			return (GracefulState)Sharpen.Enum.ValueOf(typeof(GracefulState), name);
		}
	}

	protected internal IConnectionService service;

	protected internal readonly AtomicBoolean initialized = new AtomicBoolean(false);

	protected internal readonly AtomicBoolean eofReceived = new AtomicBoolean(false);

	/// <summary>
	/// Obsolete and unused; present only for API backwards compatibility. Use <see cref="AbstractChannel.IsEofSent"/> to determine whether
	/// EOF is already sent on this channel, and <see cref="AbstractChannel.SendEof"/> to send EOF. The latter will return <c>null</c> if
	/// EOF already was sent.
	/// </summary>
	/// <remarks>Deprecated. since 2.10.1</remarks>
	protected internal readonly AtomicBoolean eofSent = new AtomicBoolean(false);

	protected internal readonly AtomicBoolean unregisterSignaled = new AtomicBoolean(false);

	protected internal readonly AtomicBoolean closeSignaled = new AtomicBoolean(false);

	protected internal AtomicReference<AbstractChannel.GracefulState> gracefulState = new AtomicReference<AbstractChannel.GracefulState>(AbstractChannel.GracefulState.Opened);

	protected internal readonly DefaultCloseFuture gracefulFuture;

	/// <summary>Channel events listener</summary>
	protected internal readonly Collection<IChannelListener> channelListeners = new CopyOnWriteArraySet<IChannelListener>();

	protected internal readonly IChannelListener channelListenerProxy;

	// Our id for this channel
	private long id = -1L;

	// The peer's id for the channel. For an AbstractClientChannel, set when the SSH_MSG_CHANNEL_OPEN_CONFIRMATION is
	// received.
	private long recipient = -1L;

	private ISession sessionInstance;

	private ICloseableExecutorService executor;

	private readonly List<IRequestHandler<IChannel>> requestHandlers = new CopyOnWriteArrayList<IRequestHandler<IChannel>>();

	private readonly global::SshdSharp.Common.Channel.LocalWindow localWindow;

	private readonly global::SshdSharp.Common.Channel.RemoteWindow remoteWindow;

	private IChannelStreamWriterResolver channelStreamPacketWriterResolver;

	private AtomicReference<IIoWriteFuture> eofFuture = new AtomicReference<IIoWriteFuture>();

	private AbstractChannel.IPacketValidator packetValidator = DefaultPacketValidator;

	/// <summary>A <c>Map</c> of sent requests - key = request name, value = timestamp when request was sent.</summary>
	private readonly Map<string, Date> pendingRequests = new ConcurrentHashMap<string, Date>();

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly Map<object, object> attributes = new ConcurrentHashMap<object, object>();

	protected internal AbstractChannel(bool client) : this("", client) {
	}

	protected internal AbstractChannel(bool client, Collection<IRequestHandler<IChannel>> handlers) : this("", client, handlers, null) {
	}

	protected internal AbstractChannel(string discriminator, bool client) : this(discriminator, client, Collections.EmptyList<IRequestHandler<IChannel>>(), null) {
	}

	protected internal AbstractChannel(string discriminator, bool client, Collection<IRequestHandler<IChannel>> handlers, ICloseableExecutorService executorService) : base(discriminator) {
		gracefulFuture = new DefaultCloseFuture(discriminator, futureLock);
		localWindow = new global::SshdSharp.Common.Channel.LocalWindow(this, client);
		remoteWindow = new global::SshdSharp.Common.Channel.RemoteWindow(this, client);
		channelListenerProxy = EventListenerUtils.Channels(channelListeners);
		executor = executorService;
		((IChannel)this).AddRequestHandlers(handlers);
	}

	public virtual List<IRequestHandler<IChannel>> RequestHandlers => requestHandlers;

	public virtual void AddRequestHandler(IRequestHandler<IChannel> handler) {
		requestHandlers.Add(Objects.RequireNonNull<IRequestHandler<IChannel>>(handler, "No handler instance"));
	}

	public virtual void RemoveRequestHandler(IRequestHandler<IChannel> handler) {
		requestHandlers.Remove(Objects.RequireNonNull<IRequestHandler<IChannel>>(handler, "No handler instance"));
	}

	public virtual long ChannelId => id;

	public virtual long Recipient => recipient;

	protected internal virtual void SetRecipient(long recipient) {
		if (log.IsDebugEnabled()) {
			log.Debug("setRecipient({}) recipient={}", this, recipient);
		}
		this.recipient = recipient;
	}

	public virtual global::SshdSharp.Common.Channel.LocalWindow LocalWindow => localWindow;

	public virtual global::SshdSharp.Common.Channel.RemoteWindow RemoteWindow => remoteWindow;

	public virtual ISession Session => sessionInstance;

	public virtual IPropertyResolver ParentPropertyResolver => Session;

	public virtual ICloseableExecutorService ExecutorService => executor;

	public virtual IChannelStreamWriterResolver ChannelStreamWriterResolver {
		get {
			return channelStreamPacketWriterResolver;
		}
		set {
			channelStreamPacketWriterResolver = value;
		}
	}

	public virtual IChannelStreamWriterResolver ResolveChannelStreamWriterResolver() {
		IChannelStreamWriterResolver resolver = ChannelStreamWriterResolver;
		if (resolver != null) {
			return resolver;
		}
		IChannelStreamWriterResolverManager manager = Session;
		return manager.ResolveChannelStreamWriterResolver();
	}

	/// <summary>Add a channel request to the tracked pending ones if reply is expected</summary>
	/// <param name="request">The request type</param>
	/// <param name="wantReply"><c>true</c> if reply is expected</param>
	/// <returns>
	/// The allocated <c>Date</c> timestamp - <c>null</c> if no reply is expected (in
	///                                  which case the request is not tracked)
	/// </returns>
	/// <exception cref="System.ArgumentException">If the request is already being tracked</exception>
	/// <seealso cref="AbstractChannel.RemovePendingRequest"/>
	protected internal virtual Date AddPendingRequest(string request, bool wantReply) {
		if (!wantReply) {
			return null;
		}
		Date pending = new Date(JavaSystem.CurrentTimeMillis());
		Date prev = pendingRequests.Put(request, pending);
		ValidateUtils.CheckTrue(prev == null, "Multiple pending requests of type=%s", request);
		if (log.IsDebugEnabled()) {
			log.Debug("addPendingRequest({}) request={}, pending={}", this, request, pending);
		}
		return pending;
	}

	/// <summary>Removes a channel request from the tracked ones</summary>
	/// <param name="request">The request type</param>
	/// <returns>
	/// The allocated <c>Date</c> timestamp - <c>null</c> if the specified request type is not being
	///                 tracked or has not been added to the tracked ones to begin with
	/// </returns>
	/// <seealso cref="AbstractChannel.AddPendingRequest"/>
	protected internal virtual Date RemovePendingRequest(string request) {
		Date pending = pendingRequests.Remove(request);
		if (log.IsDebugEnabled()) {
			log.Debug("removePendingRequest({}) request={}, pending={}", this, request, pending);
		}
		return pending;
	}

	public virtual void HandleRequest(Buffer buffer) {
		HandleChannelRequest(buffer.GetString(), buffer.GetBoolean(), buffer);
	}

	protected internal virtual void HandleChannelRequest(string req, bool wantReply, Buffer buffer) {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleChannelRequest({}) SSH_MSG_CHANNEL_REQUEST {} wantReply={}", this, req, wantReply);
		}
		Collection<IRequestHandler<IChannel>> handlers = RequestHandlers;
		bool traceEnabled = log.IsTraceEnabled();
		foreach (IRequestHandler<IChannel> handler in handlers) {
			IRequestHandler.Result result;
			try {
				result = handler.Process(this, req, wantReply, buffer);
			}
			catch (System.Exception e) {
				Debug("handleRequest({}) {} while {}#process({})[want-reply={}]: {}", this, e.GetType().GetSimpleName(), handler.GetType().GetSimpleName(), req, wantReply, e.Message, e);
				result = IRequestHandler.Result.ReplyFailure;
			}
			// if Unsupported then check the next handler in line
			if (IRequestHandler.Result.Unsupported.Equals(result)) {
				if (traceEnabled) {
					log.Trace("handleRequest({})[{}#process({})[want-reply={}]]: {}", this, handler.GetType().GetSimpleName(), req, wantReply, result);
				}
			}
			else {
				SendResponse(buffer, req, result, wantReply);
				return;
			}
		}
		// none of the handlers processed the request
		HandleUnknownChannelRequest(req, wantReply, buffer);
	}

	/// <summary>Called when none of the register request handlers reported handling the request</summary>
	/// <param name="req">The request type</param>
	/// <param name="wantReply">Whether reply is requested</param>
	/// <param name="buffer">The <see cref="Buffer"/> containing extra request-specific data</param>
	/// <exception cref="System.IO.IOException">If failed to send the response (if needed)</exception>
	/// <seealso cref="AbstractChannel.HandleInternalRequest"/>
	protected internal virtual void HandleUnknownChannelRequest(string req, bool wantReply, Buffer buffer) {
		IRequestHandler.Result r = HandleInternalRequest(req, wantReply, buffer);
		if ((r == null) || IRequestHandler.Result.Unsupported.Equals(r)) {
			log.Warn("handleUnknownChannelRequest({}) Unknown channel request: {}[want-reply={}]", this, req, wantReply);
			SendResponse(buffer, req, IRequestHandler.Result.Unsupported, wantReply);
		}
		else {
			SendResponse(buffer, req, r, wantReply);
		}
	}

	/// <summary>
	/// Called by <see cref="AbstractChannel.HandleUnknownChannelRequest"/> in order to allow channel request
	/// handling if none of the registered handlers processed the request - last chance.
	/// </summary>
	/// <param name="req">The request type</param>
	/// <param name="wantReply">Whether reply is requested</param>
	/// <param name="buffer">The <see cref="Buffer"/> containing extra request-specific data</param>
	/// <returns>
	/// The handling result - if <c>null</c> or <c>Unsupported</c> and reply is required then a
	///                     failure message will be sent
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to process the request internally</exception>
	protected internal virtual IRequestHandler.Result HandleInternalRequest(string req, bool wantReply, Buffer buffer) {
		if (req.StartsWithOrdinal("keepalive@") || req.StartsWithOrdinal("keep-alive@")) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleInternalRequest({})[want-reply={}] received keep-alive: {}", this, wantReply, req);
			}
			if (req.Equals("keepalive@openssh.com")) {
				return IRequestHandler.Result.ReplyFailure;
			}
			return IRequestHandler.Result.ReplySuccess;
		}
		if (log.IsDebugEnabled()) {
			log.Debug("handleInternalRequest({})[want-reply={}] unknown type: {}", this, wantReply, req);
		}
		return IRequestHandler.Result.Unsupported;
	}

	protected internal virtual IIoWriteFuture SendResponse(Buffer buffer, string req, IRequestHandler.Result result, bool wantReply) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendResponse({}) request={} result={}, want-reply={}", this, req, result, wantReply);
		}
		if (IRequestHandler.Result.Replied.Equals(result) || (!wantReply)) {
			return AbstractIoWriteFuture.Fulfilled(req, Boolean.TRUE);
		}
		byte cmd = IRequestHandler.Result.ReplySuccess.Equals(result) ? SshConstants.SshMsgChannelSuccess : SshConstants.SshMsgChannelFailure;
		ISession session = Session;
		Buffer rsp = session.CreateBuffer(cmd, Integer.BYTES);
		rsp.PutUInt(recipient);
		return session.WritePacket(rsp);
	}

	public virtual void Init(IConnectionService service, ISession session, long id) {
		if (log.IsDebugEnabled()) {
			log.Debug("init() service={} session={} id={}", service, session, id);
		}
		this.service = service;
		this.sessionInstance = session;
		this.id = id;
		SignalChannelInitialized();
		ConfigureWindow();
		initialized.Set(true);
	}

	protected internal virtual void SignalChannelInitialized() {
		try {
			InvokeChannelSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IChannelListener, object>((l) => {
				SignalChannelInitialized(l);
				return null;
			}));
			NotifyStateChanged("init");
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			if (e is System.IO.IOException) {
				throw (System.IO.IOException)e;
			}
			else if (Sharpen.Throwables.IsRuntime(e)) {
				throw (System.Exception)e;
			}
			else {
				throw new System.IO.IOException("Failed (" + e.GetType().GetSimpleName() + ") to notify channel " + this + " initialization: " + e.Message, e);
			}
		}
	}

	protected internal virtual void SignalChannelInitialized(IChannelListener listener) {
		if (listener == null) {
			return;
		}
		listener.ChannelInitialized(this);
	}

	protected internal virtual void SignalChannelOpenSuccess() {
		try {
			InvokeChannelSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IChannelListener, object>((l) => {
				SignalChannelOpenSuccess(l);
				return null;
			}));
		}
		catch (System.Exception err) when (Sharpen.Throwables.IsError(err)) {
			throw err;
		}
		catch (System.Exception err) when (Sharpen.Throwables.IsRuntime(err)) {
			throw err;
		}
		catch (System.Exception err) {
			throw new System.InvalidOperationException(Throwables.TextOf(err), err);
		}
	}

	protected internal virtual void SignalChannelOpenSuccess(IChannelListener listener) {
		if (listener == null) {
			return;
		}
		listener.ChannelOpenSuccess(this);
	}

	public virtual bool IsInitialized => initialized.Get();

	public virtual void HandleChannelRegistrationResult(IConnectionService service, ISession session, long channelId, bool registered) {
		NotifyStateChanged("registered=" + Strings.Of(registered));
		if (registered) {
			return;
		}
		System.Exception reason = new System.InvalidOperationException("Channel id=" + channelId + " not registered because session is being closed: " + this);
		SignalChannelClosed(reason);
		throw reason;
	}

	protected internal virtual void SignalChannelOpenFailure(System.Exception reason) {
		try {
			InvokeChannelSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IChannelListener, object>((l) => {
				SignalChannelOpenFailure(l, reason);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception ignored = ExceptionUtils.PeelException(err);
			Debug("signalChannelOpenFailure({}) failed ({}) to inform listener of open failure={}: {}", this, ignored.GetType().GetSimpleName(), reason.GetType().GetSimpleName(), ignored.Message, ignored);
		}
	}

	protected internal virtual void SignalChannelOpenFailure(IChannelListener listener, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.ChannelOpenFailure(this, reason);
	}

	protected internal virtual void NotifyStateChanged(string hint) {
		try {
			InvokeChannelSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IChannelListener, object>((l) => {
				NotifyStateChanged(l, hint);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("notifyStateChanged({})[{}] {} while signal channel state change: {}", this, hint, e.GetType().GetSimpleName(), e.Message, e);
		}
		finally {
			lock (futureLock) {
				Sharpen.Monitors.NotifyAll(futureLock);
			}
		}
	}

	protected internal virtual void NotifyStateChanged(IChannelListener listener, string hint) {
		if (listener == null) {
			return;
		}
		listener.ChannelStateChanged(this, hint);
	}

	public virtual void AddChannelListener(IChannelListener listener) {
		IChannelListener.ValidateListener<IChannelListener>(listener);
		// avoid race conditions on notifications while channel is being closed
		if (!((ICloseable)this).IsOpen()) {
			log.Warn("addChannelListener({})[{}] ignore registration while channel is closing", this, listener);
			return;
		}
		if (this.channelListeners.Add(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] registered", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("addChannelListener({})[{}] ignored duplicate", this, listener);
			}
		}
	}

	public virtual void RemoveChannelListener(IChannelListener listener) {
		if (listener == null) {
			return;
		}
		IChannelListener.ValidateListener<IChannelListener>(listener);
		if (this.channelListeners.Remove(listener)) {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] removed", this, listener);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("removeChannelListener({})[{}] not registered", this, listener);
			}
		}
	}

	public virtual IChannelListener ChannelListenerProxy => channelListenerProxy;

	public virtual void HandleClose() {
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("handleClose({}) SSH_MSG_CHANNEL_CLOSE", this);
		}
		try {
			IIoWriteFuture eofPrevention = AbstractIoWriteFuture.Fulfilled(ChannelId, futureLock);
			if (eofFuture.CompareAndSet(null, eofPrevention)) {
				if (debugEnabled) {
					log.Debug("handleClose({}) prevent sending EOF", this);
				}
				eofSent.Set(true);
				// Just for API backwards compatibility
			}
			if (gracefulState.CompareAndSet(AbstractChannel.GracefulState.Opened, AbstractChannel.GracefulState.CloseReceived)) {
				Close(false);
			}
			else if (gracefulState.CompareAndSet(AbstractChannel.GracefulState.CloseSent, AbstractChannel.GracefulState.Closed)) {
				gracefulFuture.SetClosed();
			}
		}
		finally {
			NotifyStateChanged("SSH_MSG_CHANNEL_CLOSE");
		}
	}

	internal sealed class SimpleCloseable_1 : SimpleCloseable {
		internal SimpleCloseable_1(AbstractChannel outer_, object base0_, object base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		protected internal override void DoClose(bool immediately) {
			IIoWriteFuture eofWritten = outer_.eofFuture.Get();
			if (immediately || eofWritten == null) {
				base.DoClose(immediately);
			}
			else {
				eofWritten.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => base.DoClose(immediately)));
			}
		}

		internal readonly AbstractChannel outer_;
	}

	protected internal override ICloseable GetInnerCloseable() {
		ICloseable closer = Builder().Close(new SimpleCloseable_1(this, this, futureLock)).Sequential(new AbstractChannel.GracefulChannelCloseable(this), ExecutorService).Run(ToString(), new RunnableLambda(() => {
			if (service != null) {
				service.UnregisterChannel(this);
			}
		})).Build();
		closer.AddCloseFutureListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((future) => ClearAttributes()));
		return closer;
	}

	public class GracefulChannelCloseable : IoBaseCloseable {
		internal readonly AtomicBoolean closing = new AtomicBoolean(false);

		public GracefulChannelCloseable(AbstractChannel outer_) {
			this.outer_ = outer_;
		}

		public override void AddCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			outer_.gracefulFuture.AddListener(listener);
		}

		public override void RemoveCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
			outer_.gracefulFuture.RemoveListener(listener);
		}

		public override bool IsClosing => closing.Get();

		public virtual void SetClosing(bool on) {
			closing.Set(on);
		}

		public override bool IsClosed => outer_.gracefulFuture.IsClosed;

		public override ICloseFuture Close(bool immediately) {
			IChannel channel = this.outer_;
			bool debugEnabled = log.IsDebugEnabled();
			if (debugEnabled) {
				log.Debug("close({})[immediately={}] processing", channel, immediately);
			}
			SetClosing(true);
			long recipient = outer_.Recipient;
			if (immediately || recipient < 0) {
				// Recipient < 0: an AbstractClientChannel never got the SSH_MSG_OPEN_CONFIRMATION -- no point in
				// sending a SSH_MSG_CHANNEL_CLOSE
				outer_.gracefulFuture.SetClosed();
			}
			else if (!outer_.gracefulFuture.IsClosed) {
				if (debugEnabled) {
					log.Debug("close({})[immediately={}] send SSH_MSG_CHANNEL_CLOSE", channel, immediately);
				}
				ISession s = outer_.Session;
				Buffer buffer = s.CreateBuffer(SshConstants.SshMsgChannelClose, Short.SIZE);
				buffer.PutUInt(recipient);
				try {
					Duration timeout = CoreModuleProperties.ChannelCloseTimeout.GetRequired(channel);
					s.WritePacket(buffer, timeout).AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((future) => {
						if (future.IsWritten) {
							HandleClosePacketWritten(channel, immediately);
						}
						else {
							HandleClosePacketWriteFailure(channel, immediately, future.Exception);
						}
					}));
				}
				catch (System.IO.IOException e) {
					Debug("close({})[immediately={}] {} while writing SSH_MSG_CHANNEL_CLOSE packet on channel: {}", channel, immediately, e.GetType().GetSimpleName(), e.Message, e);
					channel.Close(true);
				}
			}
			ICloseableExecutorService service = outer_.ExecutorService;
			if ((service != null) && (!service.IsShutdown())) {
				Collection<object> running = Collections.ListOf<object>(service.ShutdownNow());
				if (debugEnabled) {
					log.Debug("close({})[immediately={}] shutdown executor service on close - running count={}", channel, immediately, GenericUtils.Size(running));
				}
			}
			return outer_.gracefulFuture;
		}

		protected internal virtual void HandleClosePacketWritten(IChannel channel, bool immediately) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleClosePacketWritten({})[immediately={}] SSH_MSG_CHANNEL_CLOSE written on channel", channel, immediately);
			}
			if (outer_.gracefulState.CompareAndSet(AbstractChannel.GracefulState.Opened, AbstractChannel.GracefulState.CloseSent)) {
				// Waiting for CLOSE message to come back from the remote side
				return;
			}
			else if (outer_.gracefulState.CompareAndSet(AbstractChannel.GracefulState.CloseReceived, AbstractChannel.GracefulState.Closed)) {
				outer_.gracefulFuture.SetClosed();
			}
		}

		protected internal virtual void HandleClosePacketWriteFailure(IChannel channel, bool immediately, System.Exception t) {
			Debug("handleClosePacketWriteFailure({})[immediately={}] failed ({}) to write SSH_MSG_CHANNEL_CLOSE on channel: {}", this, immediately, t.GetType().GetSimpleName(), t.Message, t);
			channel.Close(true);
		}

		public override string ToString() {
			return this.GetType().GetSimpleName() + "[" + this.outer_ + "]";
		}

		internal readonly AbstractChannel outer_;
	}

	protected internal override void PreClose() {
		if (!IsEofSent) {
			log.Debug("close({}) no EOF sent", this);
		}
		try {
			SignalChannelClosed(null);
		}
		finally {
			// clear the listeners since we are closing the channel (quicker GC)
			this.channelListeners.Clear();
		}
		System.IO.IOException err = IoUtils.CloseQuietly(LocalWindow, RemoteWindow);
		if (err != null) {
			Debug("Failed ({}) to pre-close window(s) of {}: {}", err.GetType().GetSimpleName(), this, err.Message, err);
		}
		base.PreClose();
	}

	public virtual void HandleChannelUnregistration(IConnectionService service) {
		if (!unregisterSignaled.GetAndSet(true)) {
			if (log.IsTraceEnabled()) {
				log.Trace("handleChannelUnregistration({}) via service={}", this, service);
			}
		}
		NotifyStateChanged("unregistered");
	}

	public virtual void SignalChannelClosed(System.Exception reason) {
		string @event = (reason == null) ? "signalChannelClosed" : reason.GetType().GetSimpleName();
		try {
			if (!closeSignaled.GetAndSet(true)) {
				if (log.IsTraceEnabled()) {
					log.Trace("signalChannelClosed({})[{}]", this, @event);
				}
			}
			InvokeChannelSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<IChannelListener, object>((l) => {
				SignalChannelClosed(l, reason);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalChannelClosed({}) {} while signal channel closed: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
		finally {
			NotifyStateChanged(@event);
		}
	}

	protected internal virtual void SignalChannelClosed(IChannelListener listener, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.ChannelClosed(this, reason);
	}

	protected internal virtual void InvokeChannelSignaller(global::SshdSharp.Common.Util.Io.Functors.IInvoker<IChannelListener, object> invoker) {
		ISession session = Session;
		IFactoryManager manager = (session == null) ? null : session.FactoryManager;
		IChannelListener[] listeners = new IChannelListener[] { (manager == null) ? null : manager.ChannelListenerProxy, (session == null) ? null : session.ChannelListenerProxy, ChannelListenerProxy };
		System.Exception err = null;
		foreach (IChannelListener l in listeners) {
			if (l == null) {
				continue;
			}
			try {
				invoker.Invoke(l);
			}
			catch (System.Exception t) {
				err = ExceptionUtils.AccumulateException<System.Exception>(err, t);
			}
		}
		if (err != null) {
			throw err;
		}
	}

	public virtual IIoWriteFuture WritePacket(Buffer buffer) {
		if (MayWrite()) {
			ISession s = Session;
			return s.WritePacket(buffer);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("writePacket({}) Discarding output packet because channel state={}", this, state);
		}
		return AbstractIoWriteFuture.Fulfilled(ToString(), new System.IO.EndOfStreamException("Channel is being closed"));
	}

	protected internal virtual bool MayWrite() {
		return !IsClosing;
	}

	public virtual void HandleData(Buffer buffer) {
		long len = ValidateIncomingDataSize((sbyte)SshConstants.SshMsgChannelData, buffer.GetUInt());
		if (log.IsDebugEnabled()) {
			log.Debug("handleData({}) SSH_MSG_CHANNEL_DATA len={}", this, len);
		}
		if (log.IsTraceEnabled()) {
			BufferUtils.DumpHex(SimplifiedLogger, BufferUtils.DefaultHexdumpLevel, "handleData(" + this + ")", this, BufferUtils.DefaultHexSeparator, buffer.Array(), buffer.Rpos(), (int)len);
		}
		if (IsEofSignalled) {
			// TODO consider throwing an exception
			log.Warn("handleData({}) extra {} bytes sent after EOF", this, len);
		}
		DoWriteData(buffer.Array(), buffer.Rpos(), len);
	}

	public virtual void HandleExtendedData(Buffer buffer) {
		int ex = buffer.GetInt();
		// Only accept extended data for stderr
		if (ex != SshConstants.SshExtendedDataStderr) {
			if (log.IsDebugEnabled()) {
				log.Debug("handleExtendedData({}) SSH_MSG_CHANNEL_FAILURE - non STDERR type: {}", this, ex);
			}
			ISession s = Session;
			Buffer rsp = s.CreateBuffer(SshConstants.SshMsgChannelFailure, Integer.BYTES);
			rsp.PutUInt(Recipient);
			WritePacket(rsp);
			return;
		}
		long len = ValidateIncomingDataSize((sbyte)SshConstants.SshMsgChannelExtendedData, buffer.GetUInt());
		if (log.IsDebugEnabled()) {
			log.Debug("handleExtendedData({}) SSH_MSG_CHANNEL_EXTENDED_DATA len={}", this, len);
		}
		if (log.IsTraceEnabled()) {
			BufferUtils.DumpHex(SimplifiedLogger, BufferUtils.DefaultHexdumpLevel, "handleExtendedData(" + this + ")", this, BufferUtils.DefaultHexSeparator, buffer.Array(), buffer.Rpos(), (int)len);
		}
		if (IsEofSignalled) {
			// TODO consider throwing an exception
			log.Warn("handleExtendedData({}) extra {} bytes sent after EOF", this, len);
		}
		DoWriteExtendedData(buffer.Array(), buffer.Rpos(), len);
	}

	protected internal virtual long ValidateIncomingDataSize(int cmd, long len) {
		if (!BufferUtils.IsValidUint32Value(len)) {
			throw new System.ArgumentException("Non UINT32 length (" + len + ") for command=" + SshConstants.GetCommandMessageName(cmd));
		}
		/*
		 * According to RFC 4254 section 5.1
		 *
		 * The 'maximum packet size' specifies the maximum size of an individual
		 * data packet that can be sent to the sender
		 *
		 * The local window reflects our preference - i.e., how much our peer
		 * should send at most
		 */
		global::SshdSharp.Common.Channel.LocalWindow wLocal = LocalWindow;
		long maxLocalSize = wLocal.PacketSize;
		AbstractChannel.IPacketValidator validator = GetPacketValidator();
		if (!validator.IsValid(len, maxLocalSize, cmd == (sbyte)SshConstants.SshMsgChannelExtendedData)) {
			throw new SshChannelInvalidPacketException(ChannelId, "Bad length (" + len + ") " + " for cmd=" + SshConstants.GetCommandMessageName(cmd) + " - max. allowed=" + maxLocalSize);
		}
		wLocal.Consume(len);
		return len;
	}

	/// <summary>Retrieves the currently set <see cref="AbstractChannel.IPacketValidator"/>.</summary>
	/// <returns>the validator, never <c>null</c></returns>
	public virtual AbstractChannel.IPacketValidator GetPacketValidator() {
		return packetValidator;
	}

	/// <summary>Sets a <see cref="AbstractChannel.IPacketValidator"/>.</summary>
	/// <param name="validator">
	/// the validator to set, if <c>null</c> the <see cref="AbstractChannel.DefaultPacketValidator"/> is set
	/// </param>
	public virtual void SetPacketValidator(AbstractChannel.IPacketValidator validator) {
		if (validator == null) {
			packetValidator = DefaultPacketValidator;
		}
		else {
			packetValidator = validator;
		}
	}

	public virtual void HandleEof() {
		if (eofReceived.GetAndSet(true)) {
			// TODO consider throwing an exception
			log.Warn("handleEof({}) already signalled", this);
		}
		else {
			if (log.IsDebugEnabled()) {
				log.Debug("handleEof({}) SSH_MSG_CHANNEL_EOF", this);
			}
		}
		NotifyStateChanged("SSH_MSG_CHANNEL_EOF");
	}

	public virtual bool IsEofSignalled => eofReceived.Get();

	public virtual void HandleWindowAdjust(Buffer buffer) {
		long window = buffer.GetUInt();
		if (log.IsDebugEnabled()) {
			log.Debug("handleWindowAdjust({}) SSH_MSG_CHANNEL_WINDOW_ADJUST window={}", this, window);
		}
		global::SshdSharp.Common.Channel.RemoteWindow wRemote = RemoteWindow;
		wRemote.Expand(window);
		NotifyStateChanged("SSH_MSG_CHANNEL_WINDOW_ADJUST");
	}

	public virtual void HandleSuccess() {
		if (log.IsDebugEnabled()) {
			log.Debug("handleFhandleSuccessailure({}) SSH_MSG_CHANNEL_SUCCESS", this);
		}
	}

	public virtual void HandleFailure() {
		if (log.IsDebugEnabled()) {
			log.Debug("handleFailure({}) SSH_MSG_CHANNEL_FAILURE", this);
		}
		// TODO: do something to report failed requests?
	}

	protected internal abstract void DoWriteData(byte[] data, int off, long len);

	protected internal abstract void DoWriteExtendedData(byte[] data, int off, long len);

	internal sealed class AbstractIoWriteFuture_2 : AbstractIoWriteFuture {
		internal AbstractIoWriteFuture_2(AbstractChannel outer_, object base0_, object base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
		}

		internal readonly AbstractChannel outer_;
	}

	/// <summary>
	/// Sends <c>SSH_MSG_CHANNEL_EOF</c> provided not already sent and current channel state allows it.
	/// </summary>
	/// <returns>
	/// The <see cref="IIoWriteFuture"/> of the sent packet - <c>null</c> if message not sent due to
	///                     channel state (or already sent)
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to send the packet</exception>
	protected internal virtual IIoWriteFuture SendEof() {
		AbstractCloseable.State channelState = state.Get();
		// OK to send EOF if channel is open or being closed gracefully
		if ((channelState != AbstractCloseable.State.Opened) && (channelState != AbstractCloseable.State.Graceful)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendEof({}) already closing or closed - state={}", this, state);
			}
			return null;
		}
		AbstractIoWriteFuture eofWritten = new AbstractIoWriteFuture_2(this, ChannelId, futureLock);
		if (!eofFuture.CompareAndSet(null, eofWritten)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sendEof({}) already sent (state={})", this, channelState);
			}
			return null;
		}
		eofSent.Set(true);
		// Just for API backwards compatibility
		if (log.IsDebugEnabled()) {
			log.Debug("sendEof({}) SSH_MSG_CHANNEL_EOF (state={})", this, channelState);
		}
		IIoWriteFuture inner = null;
		try {
			ISession s = Session;
			Buffer buffer = s.CreateBuffer(SshConstants.SshMsgChannelEof, Short.SIZE);
			buffer.PutUInt(Recipient);
			/*
			 * The default "writePacket" does not send packets if state is not open so we need to bypass it.
			 */
			inner = s.WritePacket(buffer);
		}
		catch (System.IO.IOException e) {
			// Marks the future as done, so that later channel closing will not be blocked.
			eofWritten.Value = e;
			throw e;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			eofWritten.Value = e;
			throw new System.IO.IOException(e.Message, e);
		}
		return inner.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((f) => {
			System.Exception error = f.Exception;
			eofWritten.Value = error != null ? error : Boolean.TRUE;
		}));
	}

	public virtual bool IsEofSent => eofFuture.Get() != null;

	public virtual Map<string, object> Properties => properties;

	public virtual int AttributesCount => attributes.Size();

	public virtual T GetAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Get(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual Collection<object> AttributeKeys() {
		return attributes.IsEmpty() ? Collections.EmptySet<object>() : new HashSet<object>(attributes.KeySet());
	}

	public virtual T ComputeAttributeIfAbsent<T>(IAttributeRepository.AttributeKey<T> key, Function<IAttributeRepository.AttributeKey<T>, T> resolver) {
		return (T)(object)attributes.ComputeIfAbsent(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"), new FunctionLambda<object, object>((k) => resolver.Apply(key)));
	}

	public virtual T SetAttribute<T>(IAttributeRepository.AttributeKey<T> key, T value) {
		return (T)(object)attributes.Put(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"), Objects.RequireNonNull<T>(value, "No value"));
	}

	public virtual T RemoveAttribute<T>(IAttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Remove(Objects.RequireNonNull<IAttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual void ClearAttributes() {
		attributes.Clear();
	}

	protected internal virtual void ConfigureWindow() {
		localWindow.Init(this);
	}

	protected internal virtual void SendWindowAdjust(long len) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendWindowAdjust({}) SSH_MSG_CHANNEL_WINDOW_ADJUST len={}", this, len);
		}
		ISession s = Session;
		Buffer buffer = s.CreateBuffer(SshConstants.SshMsgChannelWindowAdjust, Short.SIZE);
		buffer.PutUInt(Recipient);
		buffer.PutUInt(len);
		WritePacket(buffer);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[id=" + ChannelId + ", recipient=" + Recipient + "]" + "-" + Session;
	}

	/// <summary>
	/// A <see cref="AbstractChannel.IPacketValidator"/> can validate packet lengths. Used for <see cref="SshConstants.SshMsgChannelData"/> and
	/// <see cref="SshConstants.SshMsgChannelExtendedData"/> messages.
	/// </summary>
	[Sharpen.JavaName("PacketValidator")]
	public interface IPacketValidator {
		/// <summary>
		/// Tells whether a packet received of <c>len</c> bytes is valid given a channel's <c>maximumPacketSize</c>.
		/// </summary>
		/// <param name="packetSize">as read from the SSH packet</param>
		/// <param name="maximumPacketSize">from the channel's local window</param>
		/// <param name="extendedData">whether it's a <see cref="SshConstants.SshMsgChannelExtendedData"/> packet</param>
		/// <returns><c>true</c> if the packet is to be considered valid.</returns>
		bool IsValid(long packetSize, long maximumPacketSize, bool extendedData);
	}

	public sealed class PacketValidatorLambda(System.Func<long, long, bool, bool> body) : IPacketValidator {
		public bool IsValid(long a0, long a1, bool a2) {
			return body(a0, a1, a2);
		}
	}

	public abstract void HandleOpenFailure(Buffer a0);

	public abstract void HandleOpenSuccess(long a0, long a1, long a2, Buffer a3);

	public abstract IOpenFuture Open(long a0, long a1, long a2, Buffer a3);

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelClosed {
		add => Sharpen.Events.Add(this, "ChannelClosed", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelClosed = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelClosed", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelInitialized {
		add => Sharpen.Events.Add(this, "ChannelInitialized", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelInitialized = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelInitialized", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, System.Exception> ChannelOpenFailure {
		add => Sharpen.Events.Add(this, "ChannelOpenFailure", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenFailure = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenFailure", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel> ChannelOpenSuccess {
		add => Sharpen.Events.Add(this, "ChannelOpenSuccess", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelOpenSuccess = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelOpenSuccess", value);
	}

	/// <summary>Raised where <see cref="AddChannelListener"/> would tell a listener.</summary>
	public event System.Action<IChannel, string> ChannelStateChanged {
		add => Sharpen.Events.Add(this, "ChannelStateChanged", value, () => {
			var listener = new IChannelListener.Handlers { WhenChannelStateChanged = value };
			AddChannelListener(listener);
			return () => RemoveChannelListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "ChannelStateChanged", value);
	}
}
