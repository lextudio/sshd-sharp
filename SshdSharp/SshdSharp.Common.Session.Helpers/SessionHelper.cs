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
using AbstractKexFactoryManager = SshdSharp.Common.Kex.AbstractKexFactoryManager;
using AttributeRepository = SshdSharp.Common.AttributeRepository;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using BufferUtils = SshdSharp.Common.Util.Buffer.BufferUtils;
using ByteArrayBuffer = SshdSharp.Common.Util.Buffer.ByteArrayBuffer;
using ChannelListener = SshdSharp.Common.Channel.ChannelListener;
using ChannelStreamWriterResolverManager = SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolverManager;
using Cipher = SshdSharp.Common.Cipher.Cipher;
using CipherInformation = SshdSharp.Common.Cipher.CipherInformation;
using Closeable = SshdSharp.Common.Closeable;
using Compression = SshdSharp.Common.Compression.Compression;
using CompressionInformation = SshdSharp.Common.Compression.CompressionInformation;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using Digest = SshdSharp.Common.Digest.Digest;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using GlobalRequestFuture = SshdSharp.Common.Future.GlobalRequestFuture;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexProposalOption = SshdSharp.Common.Kex.KexProposalOption;
using KeyExchange = SshdSharp.Common.Kex.KeyExchange;
using KeyExchangeFactory = SshdSharp.Common.Kex.KeyExchangeFactory;
using KeyExchangeFuture = SshdSharp.Common.Future.KeyExchangeFuture;
using Mac = SshdSharp.Common.Mac.Mac;
using MacInformation = SshdSharp.Common.Mac.MacInformation;
using MapEntryUtils = SshdSharp.Common.Util.MapEntryUtils;
using NamedResource = SshdSharp.Common.NamedResource;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using PropertyResolver = SshdSharp.Common.PropertyResolver;
using Random = SshdSharp.Common.Random.Random;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using Service = SshdSharp.Common.Service;
using Session = SshdSharp.Common.Session.Session;
using SessionContext = SshdSharp.Common.Session.SessionContext;
using SessionListener = SshdSharp.Common.Session.SessionListener;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Contains split code in order to make <see cref="AbstractSession"/> class smaller</summary>
public abstract class SessionHelper : AbstractKexFactoryManager, Session {
	// Session timeout measurements
	protected internal Instant authStart = Instant.Now();

	protected internal Instant idleStart = Instant.Now();

	/// <summary>
	/// Stores the initial KEX proposal after it has been run through the hooks allowing client code to modify it; see
	/// <see cref="SessionHelper.KexProposal"/>. The same proposal is then used for the initial KEX and for any re-KEX.
	/// </summary>
	protected internal Map<KexProposalOption, string> initialKexProposal;

	/// <summary>Client or server side</summary>
	private readonly bool serverSession;

	/// <summary>The underlying network session</summary>
	private readonly global::SshdSharp.Common.Io.IoSession ioSession;

	/// <summary>The session specific properties</summary>
	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	/// <summary>Session specific attributes</summary>
	private readonly Map<object, object> attributes = new ConcurrentHashMap<object, object>();

	// Session timeout measurements
	private readonly AtomicReference<TimeoutIndicator> timeoutStatus = new AtomicReference<TimeoutIndicator>(TimeoutIndicator.NONE);

	private global::SshdSharp.Common.Session.ReservedSessionMessagesHandler reservedSessionMessagesHandler;

	private global::SshdSharp.Common.Session.SessionDisconnectHandler sessionDisconnectHandler;

	private global::SshdSharp.Common.Session.UnknownChannelReferenceHandler unknownChannelReferenceHandler;

	private global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver channelStreamPacketWriterResolver;

	/// <summary>The name of the authenticated user</summary>
	private volatile string username;

	/// <summary>Boolean indicating if this session has been authenticated or not</summary>
	private volatile bool authed;

	/// <summary>Create a new session.</summary>
	/// <param name="serverSession"><c>true</c> if this is a server session, <c>false</c> if client one</param>
	/// <param name="factoryManager">the factory manager</param>
	/// <param name="ioSession">the underlying I/O session</param>
	protected internal SessionHelper(bool serverSession, global::SshdSharp.Common.FactoryManager factoryManager, global::SshdSharp.Common.Io.IoSession ioSession) : base(Objects.RequireNonNull<global::SshdSharp.Common.FactoryManager>(factoryManager, "No factory manager provided")) {
		this.serverSession = serverSession;
		this.ioSession = Objects.RequireNonNull<global::SshdSharp.Common.Io.IoSession>(ioSession, "No IoSession provided");
	}

	public virtual global::SshdSharp.Common.Io.IoSession IoSession => ioSession;

	public virtual bool IsServerSession => serverSession;

	public virtual global::SshdSharp.Common.FactoryManager FactoryManager => (global::SshdSharp.Common.FactoryManager)Delegate;

	public virtual PropertyResolver ParentPropertyResolver => FactoryManager;

	public virtual Map<string, object> Properties => properties;

	public virtual int AttributesCount => attributes.Size();

	public virtual T GetAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Get(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual Collection<object> AttributeKeys() {
		return attributes.IsEmpty() ? Collections.EmptySet<object>() : new HashSet<object>(attributes.KeySet());
	}

	public virtual T ComputeAttributeIfAbsent<T>(AttributeRepository.AttributeKey<T> key, Function<AttributeRepository.AttributeKey<T>, T> resolver) {
		return (T)(object)attributes.ComputeIfAbsent(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"), new FunctionLambda<object, object>((k) => resolver.Apply(key)));
	}

	public virtual T SetAttribute<T>(AttributeRepository.AttributeKey<T> key, T value) {
		return (T)(object)attributes.Put(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"), Objects.RequireNonNull<T>(value, "No value"));
	}

	public virtual T RemoveAttribute<T>(AttributeRepository.AttributeKey<T> key) {
		return (T)(object)attributes.Remove(Objects.RequireNonNull<AttributeRepository.AttributeKey<T>>(key, "No key"));
	}

	public virtual void ClearAttributes() {
		attributes.Clear();
	}

	public virtual string Username => username;

	public virtual void SetUsername(string username) {
		this.username = username;
	}

	public virtual bool IsAuthenticated => authed;

	public virtual void SetAuthenticated() {
		this.authed = true;
		try {
			SignalSessionEvent(SessionListener.Event.Authenticated);
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			ExceptionUtils.RethrowAsIoException(e);
		}
	}

	/// <summary>
	/// Checks whether the session has timed out (both authentication and idle timeouts are checked). If the session has
	/// timed out, a DISCONNECT message will be sent.
	/// </summary>
	/// <returns>An indication whether timeout has been detected</returns>
	/// <exception cref="System.IO.IOException">If failed to check</exception>
	/// <seealso cref="SessionHelper.CheckAuthenticationTimeout"/>
	/// <seealso cref="SessionHelper.CheckIdleTimeout"/>
	protected internal virtual TimeoutIndicator CheckForTimeouts() {
		bool debugEnabled = log.IsDebugEnabled();
		if ((!((Closeable)this).IsOpen()) || IsClosing || IsClosed) {
			if (debugEnabled) {
				log.Debug("checkForTimeouts({}) session closing", this);
			}
			return TimeoutIndicator.NONE;
		}
		// If already detected a timeout don't check again
		TimeoutIndicator result = timeoutStatus.Get();
		TimeoutIndicator.TimeoutStatus status = (result == null) ? TimeoutIndicator.TimeoutStatus.NoTimeout : result.Status;
		if ((status != null) && (status != TimeoutIndicator.TimeoutStatus.NoTimeout)) {
			if (debugEnabled) {
				log.Debug("checkForTimeouts({}) already detected {}", this, result);
			}
			return result;
		}
		Instant now = Instant.Now();
		result = CheckAuthenticationTimeout(now, AuthTimeout);
		if (result == null) {
			result = CheckIdleTimeout(now, IdleTimeout);
		}
		status = (result == null) ? TimeoutIndicator.TimeoutStatus.NoTimeout : result.Status;
		if ((status == null) || TimeoutIndicator.TimeoutStatus.NoTimeout.Equals(status)) {
			return TimeoutIndicator.NONE;
		}
		bool resetTimeout = false;
		try {
			global::SshdSharp.Common.Session.SessionDisconnectHandler handler = SessionDisconnectHandler;
			resetTimeout = (handler != null) && handler.HandleTimeoutDisconnectReason(this, result);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			// If disconnect handler throws an exception continue with the disconnect
			Warn("checkForTimeouts({}) failed ({}) to invoke disconnect handler to handle {}: {}", this, e.GetType().GetSimpleName(), result, e.Message, e);
		}
		catch (System.IO.IOException e) {
			// If disconnect handler throws an exception continue with the disconnect
			Warn("checkForTimeouts({}) failed ({}) to invoke disconnect handler to handle {}: {}", this, e.GetType().GetSimpleName(), result, e.Message, e);
		}
		if (resetTimeout) {
			if (debugEnabled) {
				log.Debug("checkForTimeouts({}) cancel {} due to handler intervention", this, result);
			}
			switch (status.Ordinal()) {
			case 1 /* AuthTimeout */:
				ResetAuthTimeout();
				break;
			case 2 /* IdleTimeout */:
				ResetIdleTimeout();
				break;
			default:
				break;
				// ignored
			}
			return TimeoutIndicator.NONE;
		}
		if (debugEnabled) {
			log.Debug("checkForTimeouts({}) disconnect - reason={}", this, result);
		}
		timeoutStatus.Set(result);
		Disconnect(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Detected " + status + " after " + TimeoutIndicator.ToDisplayDurationValue(result.ExpiredValue) + "/" + TimeoutIndicator.ToDisplayDurationValue(result.ThresholdValue) + " ms.");
		return result;
	}

	public virtual Instant AuthTimeoutStart => authStart;

	public virtual Instant ResetAuthTimeout() {
		Instant value = AuthTimeoutStart;
		this.authStart = Instant.Now();
		return value;
	}

	/// <summary>Checks if authentication timeout expired</summary>
	/// <param name="now">The current time in millis</param>
	/// <param name="authTimeout">The configured timeout - if non-positive then no timeout</param>
	/// <returns>
	/// A <see cref="TimeoutIndicator"/> specifying the timeout status and disconnect reason message if
	///                     timeout expired, <c>null</c> or <c>NoTimeout</c> if no timeout occurred
	/// </returns>
	/// <seealso cref="SessionHelper.AuthTimeout"/>
	protected internal virtual TimeoutIndicator CheckAuthenticationTimeout(Instant now, Duration authTimeout) {
		Duration d = Duration.Between(authStart, now);
		if ((!IsAuthenticated) && GenericUtils.IsPositive(authTimeout) && (d.CompareTo(authTimeout) > 0)) {
			return new TimeoutIndicator(TimeoutIndicator.TimeoutStatus.AuthTimeout, authTimeout, d);
		}
		else {
			return null;
		}
	}

	public virtual Instant IdleTimeoutStart => idleStart;

	/// <summary>Checks if idle timeout expired</summary>
	/// <param name="now">The current time in millis</param>
	/// <param name="idleTimeout">The configured timeout - if non-positive then no timeout</param>
	/// <returns>
	/// A <see cref="TimeoutIndicator"/> specifying the timeout status and disconnect reason message if
	///                     timeout expired, <c>null</c> or <c>NoTimeout</c> if no timeout occurred
	/// </returns>
	/// <seealso cref="SessionHelper.IdleTimeout"/>
	protected internal virtual TimeoutIndicator CheckIdleTimeout(Instant now, Duration idleTimeout) {
		Duration d = Duration.Between(idleStart, now);
		if (IsAuthenticated && GenericUtils.IsPositive(idleTimeout) && (d.CompareTo(idleTimeout) > 0)) {
			return new TimeoutIndicator(TimeoutIndicator.TimeoutStatus.IdleTimeout, idleTimeout, d);
		}
		else {
			return null;
		}
	}

	public virtual Instant ResetIdleTimeout() {
		Instant value = IdleTimeoutStart;
		this.idleStart = Instant.Now();
		return value;
	}

	public virtual TimeoutIndicator TimeoutStatus => timeoutStatus.Get();

	public virtual global::SshdSharp.Common.Session.ReservedSessionMessagesHandler ReservedSessionMessagesHandler {
		get {
			return ResolveEffectiveProvider<global::SshdSharp.Common.Session.ReservedSessionMessagesHandler>(typeof(global::SshdSharp.Common.Session.ReservedSessionMessagesHandler), reservedSessionMessagesHandler, FactoryManager.ReservedSessionMessagesHandler);
		}
		set {
			reservedSessionMessagesHandler = value;
		}
	}

	public virtual global::SshdSharp.Common.Session.SessionDisconnectHandler SessionDisconnectHandler {
		get {
			return ResolveEffectiveProvider<global::SshdSharp.Common.Session.SessionDisconnectHandler>(typeof(global::SshdSharp.Common.Session.SessionDisconnectHandler), sessionDisconnectHandler, FactoryManager.SessionDisconnectHandler);
		}
		set {
			this.sessionDisconnectHandler = value;
		}
	}

	protected internal virtual void HandleIgnore(Buffer buffer) {
		// malformed ignore message - ignore (even though we don't have to, but we can be tolerant in this case)
		if (!buffer.IsValidMessageStructure(typeof(byte[]))) {
			if (log.IsTraceEnabled()) {
				log.Trace("handleIgnore({}) ignore malformed message", this);
			}
			return;
		}
		ResetIdleTimeout();
		DoInvokeIgnoreMessageHandler(buffer);
	}

	/// <summary>
	/// Invoked by <see cref="SessionHelper.HandleDebug"/> after validating that the buffer structure seems well-formed and also
	/// resetting the idle timeout. By default, retrieves the <see cref="SessionHelper.ResolveReservedSessionMessagesHandler">ReservedSessionMessagesHandler</see> and invokes its
	/// <see cref="global::SshdSharp.Common.Session.ReservedSessionMessagesHandler.HandleIgnoreMessage">handleIgnoreMessage</see> method.
	/// </summary>
	/// <param name="buffer">The input <see cref="Buffer"/></param>
	/// <exception cref="System.Exception">if failed to handle the message</exception>
	protected internal virtual void DoInvokeIgnoreMessageHandler(Buffer buffer) {
		global::SshdSharp.Common.Session.ReservedSessionMessagesHandler handler = ResolveReservedSessionMessagesHandler();
		handler.HandleIgnoreMessage(this, buffer);
	}

	/// <summary>Sends a <c>SSH_MSG_UNIMPLEMENTED</c> message</summary>
	/// <param name="seqNoValue">The referenced sequence number</param>
	/// <returns>An <see cref="IoWriteFuture"/> that can be used to wait for packet write completion</returns>
	/// <exception cref="System.IO.IOException">if an error occurred sending the packet</exception>
	protected internal virtual IoWriteFuture SendNotImplemented(long seqNoValue) {
		Buffer buffer = CreateBuffer(SshConstants.SSH_MSG_UNIMPLEMENTED, Byte.SIZE);
		buffer.PutUInt(seqNoValue);
		return WritePacket(buffer);
	}

	protected internal virtual void HandleUnimplemented(Buffer buffer) {
		if (!buffer.IsValidMessageStructure(typeof(int))) {
			if (log.IsTraceEnabled()) {
				log.Trace("handleUnimplemented({}) ignore malformed message", this);
			}
			return;
		}
		ResetIdleTimeout();
		DoInvokeUnimplementedMessageHandler((sbyte)SshConstants.SSH_MSG_UNIMPLEMENTED, buffer);
	}

	/// <param name="cmd">The unimplemented command</param>
	/// <param name="buffer">The input <see cref="Buffer"/></param>
	/// <returns>
	/// Result of invoking
	///                   <see cref="global::SshdSharp.Common.Session.ReservedSessionMessagesHandler.HandleUnimplementedMessage">handleUnimplementedMessage</see>
	/// </returns>
	/// <exception cref="System.Exception">if failed to handle the message</exception>
	protected internal virtual bool DoInvokeUnimplementedMessageHandler(int cmd, Buffer buffer) {
		global::SshdSharp.Common.Session.ReservedSessionMessagesHandler handler = ResolveReservedSessionMessagesHandler();
		return handler.HandleUnimplementedMessage(this, cmd, buffer);
	}

	public virtual IoWriteFuture SendDebugMessage(bool display, object msg, string lang) {
		string text = Objects.ToString(msg, "");
		lang = (lang == null) ? "" : lang;
		Buffer buffer = CreateBuffer(SshConstants.SSH_MSG_DEBUG, text.Length + lang.Length + Integer.SIZE);
		buffer.PutBoolean(display);
		buffer.PutString(text);
		buffer.PutString(lang);
		return WritePacket(buffer);
	}

	protected internal virtual void HandleDebug(Buffer buffer) {
		// malformed ignore message - ignore (even though we don't have to, but we can be tolerant in this case)
		if (!buffer.IsValidMessageStructure(typeof(bool), typeof(string), typeof(string))) {
			if (log.IsTraceEnabled()) {
				log.Trace("handleDebug({}) ignore malformed message", this);
			}
			return;
		}
		ResetIdleTimeout();
		DoInvokeDebugMessageHandler(buffer);
	}

	/// <summary>
	/// Invoked by <see cref="SessionHelper.HandleDebug"/> after validating that the buffer structure seems well-formed and also
	/// resetting the idle timeout. By default, retrieves the <see cref="SessionHelper.ResolveReservedSessionMessagesHandler">ReservedSessionMessagesHandler</see> and invokes its
	/// <see cref="global::SshdSharp.Common.Session.ReservedSessionMessagesHandler.HandleDebugMessage">handleDebugMessage</see> method.
	/// </summary>
	/// <param name="buffer">The input <see cref="Buffer"/></param>
	/// <exception cref="System.Exception">if failed to handle the message</exception>
	protected internal virtual void DoInvokeDebugMessageHandler(Buffer buffer) {
		global::SshdSharp.Common.Session.ReservedSessionMessagesHandler handler = ResolveReservedSessionMessagesHandler();
		handler.HandleDebugMessage(this, buffer);
	}

	protected internal virtual global::SshdSharp.Common.Session.ReservedSessionMessagesHandler ResolveReservedSessionMessagesHandler() {
		global::SshdSharp.Common.Session.ReservedSessionMessagesHandler handler = ReservedSessionMessagesHandler;
		return (handler == null) ? ReservedSessionMessagesHandlerAdapter.DEFAULT : handler;
	}

	public virtual global::SshdSharp.Common.Session.UnknownChannelReferenceHandler UnknownChannelReferenceHandler {
		get {
			return unknownChannelReferenceHandler;
		}
		set {
			this.unknownChannelReferenceHandler = value;
		}
	}

	public virtual global::SshdSharp.Common.Session.UnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		global::SshdSharp.Common.Session.UnknownChannelReferenceHandler handler = UnknownChannelReferenceHandler;
		if (handler != null) {
			return handler;
		}
		global::SshdSharp.Common.FactoryManager mgr = FactoryManager;
		return (mgr == null) ? null : mgr.ResolveUnknownChannelReferenceHandler();
	}

	public virtual global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver ChannelStreamWriterResolver {
		get {
			return channelStreamPacketWriterResolver;
		}
		set {
			channelStreamPacketWriterResolver = value;
		}
	}

	public virtual global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver ResolveChannelStreamWriterResolver() {
		global::SshdSharp.Common.Channel.Throttle.ChannelStreamWriterResolver resolver = ChannelStreamWriterResolver;
		if (resolver != null) {
			return resolver;
		}
		ChannelStreamWriterResolverManager manager = FactoryManager;
		return manager.ResolveChannelStreamWriterResolver();
	}

	public virtual IoWriteFuture SendIgnoreMessage(params byte[] data) {
		data = (data == null) ? GenericUtils.EMPTY_BYTE_ARRAY : data;
		Buffer buffer = CreateBuffer(SshConstants.SSH_MSG_IGNORE, data.Length + Byte.SIZE);
		buffer.PutBytes(data);
		return WritePacket(buffer);
	}

	protected internal virtual void SignalSessionEstablished(global::SshdSharp.Common.Io.IoSession ioSession) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalSessionEstablished(l);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("Failed ({}) to announce session={} established: {}", e.GetType().GetSimpleName(), ioSession, e.Message, e);
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void SignalSessionEstablished(SessionListener listener) {
		if (listener == null) {
			return;
		}
		listener.SessionEstablished(this);
	}

	protected internal virtual void SignalSessionCreated(global::SshdSharp.Common.Io.IoSession ioSession) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalSessionCreated(l);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("Failed ({}) to announce session={} created: {}", e.GetType().GetSimpleName(), ioSession, e.Message, e);
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void SignalSessionCreated(SessionListener listener) {
		if (listener == null) {
			return;
		}
		listener.SessionCreated(this);
	}

	protected internal virtual void SignalSendIdentification(string version, List<string> extraLines) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalSendIdentification(l, version, extraLines);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void SignalSendIdentification(SessionListener listener, string version, List<string> extraLines) {
		if (listener == null) {
			return;
		}
		listener.SessionPeerIdentificationSend(this, version, extraLines);
	}

	protected internal virtual void SignalReadPeerIdentificationLine(string line, List<string> extraLines) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalReadPeerIdentificationLine(l, line, extraLines);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalReadPeerIdentificationLine({}) Failed ({}) to announce peer={}: {}", this, e.GetType().GetSimpleName(), line, e.Message, e);
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void SignalReadPeerIdentificationLine(SessionListener listener, string version, List<string> extraLines) {
		if (listener == null) {
			return;
		}
		listener.SessionPeerIdentificationLine(this, version, extraLines);
	}

	protected internal virtual void SignalPeerIdentificationReceived(string version, List<string> extraLines) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalPeerIdentificationReceived(l, version, extraLines);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalPeerIdentificationReceived({}) Failed ({}) to announce peer={}: {}", this, e.GetType().GetSimpleName(), version, e.Message, e);
			if (e is System.Exception) {
				throw (System.Exception)e;
			}
			else {
				throw new RuntimeSshException(e);
			}
		}
	}

	protected internal virtual void SignalPeerIdentificationReceived(SessionListener listener, string version, List<string> extraLines) {
		if (listener == null) {
			return;
		}
		listener.SessionPeerIdentificationReceived(this, version, extraLines);
	}

	/// <summary>Sends a session event to all currently registered session listeners</summary>
	/// <param name="event">The event to send</param>
	/// <exception cref="System.Exception">If any of the registered listeners threw an exception.</exception>
	protected internal virtual void SignalSessionEvent(SessionListener.Event @event) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalSessionEvent(l, @event);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception t = ExceptionUtils.PeelException(err);
			Debug("sendSessionEvent({})[{}] failed ({}) to inform listeners: {}", this, @event, t.GetType().GetSimpleName(), t.Message, t);
			if (t is System.Exception) {
				throw (System.Exception)t;
			}
			else {
				throw new RuntimeSshException(t);
			}
		}
	}

	protected internal virtual void SignalSessionEvent(SessionListener listener, SessionListener.Event @event) {
		if (listener == null) {
			return;
		}
		listener.SessionEvent(this, @event);
	}

	protected internal virtual void InvokeSessionSignaller(global::SshdSharp.Common.Util.Io.Functors.Invoker<SessionListener, object> invoker) {
		global::SshdSharp.Common.FactoryManager manager = FactoryManager;
		SessionListener[] listeners = new SessionListener[] { (manager == null) ? null : manager.SessionListenerProxy, SessionListenerProxy };
		System.Exception err = null;
		foreach (SessionListener l in listeners) {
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

	/// <summary>
	/// Method used while putting new keys into use that will resize the key used to initialize the cipher to the needed
	/// length.
	/// </summary>
	/// <param name="e">the key to resize</param>
	/// <param name="kdfSize">the cipher key-derivation-factor (in bytes)</param>
	/// <param name="hash">the hash algorithm</param>
	/// <param name="k">the key exchange k parameter</param>
	/// <param name="h">the key exchange h parameter</param>
	/// <returns>the resized key</returns>
	/// <exception cref="System.Exception">if a problem occur while resizing the key</exception>
	protected internal virtual byte[] ResizeKey(byte[] e, int kdfSize, Digest hash, byte[] k, byte[] h) {
		for (Buffer buffer = null; kdfSize > e.Length; buffer = BufferUtils.Clear<Buffer>(buffer)) {
			if (buffer == null) {
				buffer = new ByteArrayBuffer();
			}
			buffer.PutBytes(k);
			buffer.PutRawBytes(h);
			buffer.PutRawBytes(e);
			hash.Update(buffer.Array(), 0, buffer.Available());
			byte[] foo = hash.DoDigest();
			byte[] bar = new byte[e.Length + foo.Length];
			JavaSystem.Arraycopy(e, 0, bar, 0, e.Length);
			JavaSystem.Arraycopy(foo, 0, bar, e.Length, foo.Length);
			e = bar;
		}
		return e;
	}

	/// <param name="knownAddress">Any externally set peer address - e.g., due to some proxy mechanism meta-data</param>
	/// <returns>The external address if not <c>null</c> otherwise, the <c>IoSession</c> peer address</returns>
	protected internal virtual SocketAddress ResolvePeerAddress(SocketAddress knownAddress) {
		if (knownAddress != null) {
			return knownAddress;
		}
		global::SshdSharp.Common.Io.IoSession s = IoSession;
		return (s == null) ? null : s.RemoteAddress;
	}

	protected internal virtual long CalculateNextIgnorePacketCount(Random r, long freq, int variance) {
		if ((freq <= 0L) || (variance < 0)) {
			return -1L;
		}
		if (variance == 0) {
			return freq;
		}
		int extra = r.DoRandom((variance < 0) ? (0 - variance) : variance);
		long count = (variance < 0) ? (freq - extra) : (freq + extra);
		if (log.IsTraceEnabled()) {
			log.Trace("calculateNextIgnorePacketCount({}) count={}", this, count);
		}
		return count;
	}

	/// <summary>
	/// Resolves the identification to send to the peer session by consulting the associated <see cref="global::SshdSharp.Common.FactoryManager"/>. If a
	/// value is set, then it is appended to the standard <see cref="SessionContext.DEFAULT_SSH_VERSION_PREFIX"/>.
	/// Otherwise a default value is returned consisting of the prefix and the core artifact name + version in
	/// uppercase - e.g.,' &quot;SSH-2.0-APACHE-SSHD-1.2.3.4&quot;
	/// </summary>
	/// <param name="configPropName">The property used to query the factory manager</param>
	/// <returns>The resolved identification value</returns>
	protected internal virtual string ResolveIdentificationString(string configPropName) {
		global::SshdSharp.Common.FactoryManager manager = FactoryManager;
		string ident = manager.GetString(configPropName);
		return SessionContext.DEFAULT_SSH_VERSION_PREFIX + (GenericUtils.IsEmpty(Strings.Chars(ident)) ? manager.Version : ident);
	}

	/// <summary>Send our identification.</summary>
	/// <param name="version">our identification to send</param>
	/// <param name="extraLines">Extra lines to send - used only by server sessions</param>
	/// <returns>
	/// <see cref="IoWriteFuture"/> that can be used to wait for notification that identification has been
	///                    send
	/// </returns>
	/// <exception cref="System.Exception">If failed to send the packet</exception>
	protected internal virtual IoWriteFuture SendIdentification(string version, List<string> extraLines) {
		global::SshdSharp.Common.Session.ReservedSessionMessagesHandler handler = ReservedSessionMessagesHandler;
		IoWriteFuture future = (handler == null) ? null : handler.SendIdentification(this, version, extraLines);
		bool debugEnabled = log.IsDebugEnabled();
		if (future != null) {
			if (debugEnabled) {
				log.Debug("sendIdentification({})[{}] sent {} lines via reserved handler", this, version, GenericUtils.Size(extraLines));
			}
			return future;
		}
		string ident = version;
		if (GenericUtils.Size(extraLines) > 0) {
			ident = GenericUtils.Join<string>(extraLines, Strings.Chars("\r\n")) + "\r\n" + version;
		}
		if (debugEnabled) {
			log.Debug("sendIdentification({}): {}", this, ident.Replace('\r', '|').Replace('\n', '|'));
		}
		global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
		byte[] data = (ident + "\r\n").GetBytes(StandardCharsets.UTF_8);
		return networkSession.WriteBuffer(new ByteArrayBuffer(data));
	}

	/// <summary>
	/// Read the remote identification from this buffer. If more data is needed, the buffer will be reset to its original
	/// state and a <c>null</c> value will be returned. Else the identification string will be returned and the data
	/// read will be consumed from the buffer.
	/// </summary>
	/// <param name="buffer">the buffer containing the identification string</param>
	/// <param name="server"><c>true</c> if it is called by the server session, <c>false</c> if by the client session</param>
	/// <returns>
	/// A <c>List</c> of all received remote identification lines until the version line was read or
	///                   <c>null</c> if more data is needed. The identification line is the last one in the list
	/// </returns>
	/// <exception cref="System.Exception">if malformed identification found</exception>
	protected internal virtual List<string> DoReadIdentification(Buffer buffer, bool server) {
		// See RFC 4253, section 4.2.
		//
		// On a server, no preamble is accepted. Clients must only send the identification. Fail fast if the data
		// does not start with "SSH-".
		//
		// The 255-character limit and "no NUL characters" applies only to the identification string, not to preamble
		// lines. Only a client accepts preamble lines.
		//
		// CR-LF handling is relaxed; we accept also plain LF only. Lone CRs (CR not followed by LF) are not accepted.
		int maxIdentSize = CoreModuleProperties.MAX_IDENTIFICATION_SIZE.GetRequired(this).Value;
		int current = buffer.Rpos();
		int end = current + buffer.Available();
		if (current >= end) {
			return null;
		}
		byte[] raw = buffer.Array();
		List<string> ident = new ArrayList<string>();
		int start = current;
		bool hasNul = false;
		bool isIdentLine = false;
		bool expectLf = false;
		int prefixLength = -1;
		for (int i = current; i < end; i++) {
			int uByte = raw[i] & 0xFF;
			if (expectLf && uByte != '\n') {
				throw new StreamCorruptedException("CR not followed by LF");
			}
			expectLf = false;
			switch (uByte) {
			case 0:
				if (server) {
					throw new StreamCorruptedException("Nul characters not allowed in identification");
				}
				hasNul = true;
				break;
			case ' ':
				if (isIdentLine && prefixLength < 0) {
					prefixLength = i - start + 1;
				}
				break;
			case '\r':
				expectLf = true;
				break;
			case '\n':
				int eol = 1;
				if (i > start && raw[i - 1] == '\r') {
					eol++;
				}
				string line = Strings.New(raw, start, i + 1 - eol - start, StandardCharsets.UTF_8);
				start = i + 1;
				if (log.IsDebugEnabled()) {
					log.Debug("doReadIdentification({}) line: {}", this, line);
				}
				SignalReadPeerIdentificationLine(line, ident);
				ident.Add(line);
				if (isIdentLine) {
					if (hasNul) {
						throw new StreamCorruptedException("Nul characters not allowed in identification");
					}
					if (line.Length + eol > 255) {
						throw new StreamCorruptedException("Identification too long");
					}
					buffer.Rpos(start);
					// Is after the terminating LF
					return ident;
				}
				if (server) {
					throw new StreamCorruptedException("Client must not send preamble; identification expected");
				}
				hasNul = false;
				break;
			default:
				break;
			}
			if (i - current + 1 >= maxIdentSize) {
				string msg = "No identification received in " + maxIdentSize + " bytes";
				if (log.IsDebugEnabled()) {
					log.Debug("doReadIdentification({}): {}", this, msg);
				}
				throw new StreamCorruptedException(msg);
			}
			if (!isIdentLine && i - start + 1 == 4) {
				string prefix = Strings.New(raw, start, i - start + 1, StandardCharsets.US_ASCII);
				isIdentLine = "SSH-".Equals(prefix);
				if (server && !isIdentLine) {
					// Clients are not supposed to send preambles
					throw new StreamCorruptedException("Invalid client identification, must start with \"SSH-\"");
				}
			}
			if (isIdentLine) {
				int maxLength = (prefixLength < 0) ? 255 : (prefixLength + 4 * (255 - prefixLength));
				// The comment may contain UTF-8 (only the "protoversion" and "softwareversion" are required to be
				// US_ASCII by RFC 4253). The maximum length of a single character encoded in UTF-8 is 4 bytes.
				if (i - start + 1 >= maxLength) {
					if (log.IsDebugEnabled()) {
						string soFar = Strings.New(raw, start, i - start + 1, StandardCharsets.UTF_8);
						log.Debug("doReadIdentification({}) identification too long, still no LF after: {}", this, soFar);
					}
					throw new StreamCorruptedException("Identification too long");
				}
			}
		}
		// Need more data
		return null;
	}

	protected internal virtual string ResolveSessionKexProposal(string hostKeyTypes) {
		return NamedResource.GetNames<KeyExchangeFactory>(ValidateUtils.CheckNotNullAndNotEmpty<KeyExchangeFactory, List<KeyExchangeFactory>>(KeyExchangeFactories, "No KEX factories"));
	}

	/// <summary>Computes the list of available host key signature algorithms supported.</summary>
	/// <returns>
	/// A comma-separated list of all the signature protocols to be included in the
	///                                  proposal - <c>null</c>/empty if no proposal
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to read/parse the keys data</exception>
	/// <seealso cref="SessionHelper.FactoryManager"/>
	/// <seealso cref="SessionHelper.ResolveAvailableSignaturesProposal"/>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	protected internal virtual string ResolveAvailableSignaturesProposal() {
		return ResolveAvailableSignaturesProposal(FactoryManager);
	}

	/// <summary>Computes the list of available host key signature algorithms supported.</summary>
	/// <param name="manager">The <see cref="global::SshdSharp.Common.FactoryManager"/></param>
	/// <returns>
	/// A comma-separated list of all the signature protocols to be included in the
	///                                  proposal - <c>null</c>/empty if no proposal
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to read/parse the keys data</exception>
	/// <remarks>Throws <c>GeneralSecurityException</c> If failed to generate the keys</remarks>
	protected internal abstract string ResolveAvailableSignaturesProposal(global::SshdSharp.Common.FactoryManager manager);

	/// <summary>
	/// Retrieves this side's initial proposal for KEX negotiation. If no proposal exists yet, one is created and passed
	/// though the <see cref="global::SshdSharp.Common.Kex.Extension.KexExtensionHandler"/> and the <see cref="SessionListener"/> for customization, otherwise the
	/// previously created proposal for the session is returned.
	/// </summary>
	/// <value>the proposal <c>Map</c></value>
	/// <exception cref="System.Exception">when no proposal can be created</exception>
	protected internal virtual Map<KexProposalOption, string> KexProposal {
		get {
			if (initialKexProposal == null) {
				string resolvedAlgorithms = ResolveAvailableSignaturesProposal();
				if (GenericUtils.IsEmpty(Strings.Chars(resolvedAlgorithms))) {
					throw new SshException(SshConstants.SSH2_DISCONNECT_HOST_KEY_NOT_VERIFIABLE, "getKexProposal() no resolved signatures available");
				}
				Map<KexProposalOption, string> proposal = CreateProposal(resolvedAlgorithms);
				global::SshdSharp.Common.Kex.Extension.KexExtensionHandler extHandler = KexExtensionHandler;
				bool traceEnabled = log.IsTraceEnabled();
				if (extHandler != null) {
					if (traceEnabled) {
						log.Trace("getKexProposal({}) options before handler: {}", this, proposal);
					}
					extHandler.HandleKexInitProposal(this, true, proposal);
					if (traceEnabled) {
						log.Trace("getKexProposal({}) options after handler: {}", this, proposal);
					}
				}
				SignalNegotiationOptionsCreated(proposal);
				initialKexProposal = new EnumMap<KexProposalOption, string>(proposal);
			}
			return initialKexProposal;
		}
	}

	/// <summary>Create our proposal for SSH negotiation</summary>
	/// <param name="hostKeyTypes">The comma-separated list of supported host key types</param>
	/// <returns>The proposal <c>Map</c></returns>
	/// <exception cref="System.IO.IOException">If internal problem - e.g., KEX extensions negotiation issue</exception>
	protected internal virtual Map<KexProposalOption, string> CreateProposal(string hostKeyTypes) {
		Map<KexProposalOption, string> proposal = new EnumMap<KexProposalOption, string>(typeof(KexProposalOption));
		string kexProposal = ResolveSessionKexProposal(hostKeyTypes);
		proposal.Put(KexProposalOption.ALGORITHMS, kexProposal);
		proposal.Put(KexProposalOption.SERVERKEYS, hostKeyTypes);
		string ciphers = NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Cipher>>(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Cipher>, List<global::SshdSharp.Common.NamedFactory<Cipher>>>(CipherFactories, "No cipher factories"));
		proposal.Put(KexProposalOption.S2CENC, ciphers);
		proposal.Put(KexProposalOption.C2SENC, ciphers);
		string macs = NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Mac>>(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Mac>, List<global::SshdSharp.Common.NamedFactory<Mac>>>(MacFactories, "No MAC factories"));
		proposal.Put(KexProposalOption.S2CMAC, macs);
		proposal.Put(KexProposalOption.C2SMAC, macs);
		string compressions = NamedResource.GetNames<global::SshdSharp.Common.NamedFactory<Compression>>(ValidateUtils.CheckNotNullAndNotEmpty<global::SshdSharp.Common.NamedFactory<Compression>, List<global::SshdSharp.Common.NamedFactory<Compression>>>(CompressionFactories, "No compression factories"));
		proposal.Put(KexProposalOption.S2CCOMP, compressions);
		proposal.Put(KexProposalOption.C2SCOMP, compressions);
		proposal.Put(KexProposalOption.S2CLANG, "");
		// TODO allow configuration
		proposal.Put(KexProposalOption.C2SLANG, "");
		// TODO allow configuration
		return proposal;
	}

	// returns the proposal argument
	protected internal virtual Map<KexProposalOption, string> MergeProposals(Map<KexProposalOption, string> current, Map<KexProposalOption, string> proposal) {
		// Checking references by design
		if (current == proposal) {
			return proposal;
			// nothing to merge
		}
		lock (current) {
			if (!current.IsEmpty()) {
				current.Clear();
				// debug breakpoint
			}
			if (MapEntryUtils.IsEmpty(proposal)) {
				return proposal;
				// debug breakpoint
			}
			current.PutAll(proposal);
		}
		return proposal;
	}

	protected internal virtual void SignalNegotiationOptionsCreated(Map<KexProposalOption, string> proposal) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalNegotiationOptionsCreated(l, proposal);
				return null;
			}));
		}
		catch (System.Exception t) {
			System.Exception err = ExceptionUtils.PeelException(t);
			if (Sharpen.Throwables.IsRuntime(err)) {
				throw (System.Exception)err;
			}
			else if (Sharpen.Throwables.IsError(err)) {
				throw (System.Exception)err;
			}
			else {
				throw new System.ArgumentException(Throwables.TextOf(err), err);
			}
		}
	}

	protected internal virtual void SignalNegotiationOptionsCreated(SessionListener listener, Map<KexProposalOption, string> proposal) {
		if (listener == null) {
			return;
		}
		listener.SessionNegotiationOptionsCreated(this, proposal);
	}

	protected internal virtual void SignalNegotiationStart(Map<KexProposalOption, string> c2sOptions, Map<KexProposalOption, string> s2cOptions) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalNegotiationStart(l, c2sOptions, s2cOptions);
				return null;
			}));
		}
		catch (System.Exception t) {
			System.Exception err = ExceptionUtils.PeelException(t);
			if (Sharpen.Throwables.IsRuntime(err)) {
				throw (System.Exception)err;
			}
			else if (Sharpen.Throwables.IsError(err)) {
				throw (System.Exception)err;
			}
			else {
				throw new System.ArgumentException(Throwables.TextOf(err), err);
			}
		}
	}

	protected internal virtual void SignalNegotiationStart(SessionListener listener, Map<KexProposalOption, string> c2sOptions, Map<KexProposalOption, string> s2cOptions) {
		if (listener == null) {
			return;
		}
		listener.SessionNegotiationStart(this, c2sOptions, s2cOptions);
	}

	protected internal virtual void SignalNegotiationEnd(Map<KexProposalOption, string> c2sOptions, Map<KexProposalOption, string> s2cOptions, Map<KexProposalOption, string> negotiatedGuess, System.Exception reason) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalNegotiationEnd(l, c2sOptions, s2cOptions, negotiatedGuess, reason);
				return null;
			}));
		}
		catch (System.Exception t) {
			System.Exception err = ExceptionUtils.PeelException(t);
			if (Sharpen.Throwables.IsRuntime(err)) {
				throw (System.Exception)err;
			}
			else if (Sharpen.Throwables.IsError(err)) {
				throw (System.Exception)err;
			}
			else {
				throw new System.ArgumentException(Throwables.TextOf(err), err);
			}
		}
	}

	protected internal virtual void SignalNegotiationEnd(SessionListener listener, Map<KexProposalOption, string> c2sOptions, Map<KexProposalOption, string> s2cOptions, Map<KexProposalOption, string> negotiatedGuess, System.Exception reason) {
		if (listener == null) {
			return;
		}
		listener.SessionNegotiationEnd(this, c2sOptions, s2cOptions, negotiatedGuess, reason);
	}

	/// <summary>
	/// Invoked by the session before encoding the buffer in order to make sure that it is at least of size
	/// <see cref="SshConstants.SSH_PACKET_HEADER_LEN">SSH_PACKET_HEADER_LEN</see>. This is required in order to efficiently handle
	/// the encoding. If necessary, it re-allocates a new buffer and returns it instead.
	/// </summary>
	/// <param name="cmd">The command stored in the buffer</param>
	/// <param name="buffer">
	/// The original <see cref="Buffer"/> - assumed to be properly formatted and be of at least the
	///                     required minimum length.
	/// </param>
	/// <returns>
	/// The adjusted <see cref="Buffer"/>. Note: users may use this method to totally alter the
	///                     contents of the buffer being sent but it is highly discouraged as it may have unexpected
	///                     results.
	/// </returns>
	/// <exception cref="System.IO.IOException">If failed to process the buffer</exception>
	protected internal virtual Buffer PreProcessEncodeBuffer(int cmd, Buffer buffer) {
		int curPos = buffer.Rpos();
		if (curPos >= SshConstants.SSH_PACKET_HEADER_LEN) {
			return buffer;
		}
		log.Warn("preProcessEncodeBuffer({}) command={}[{}] performance cost:" + " available buffer packet header length ({}) below min. required ({})", this, cmd, SshConstants.GetCommandMessageName(cmd), curPos, SshConstants.SSH_PACKET_HEADER_LEN);
		Buffer nb = new ByteArrayBuffer(buffer.Available() + Long.SIZE, false);
		nb.Wpos(SshConstants.SSH_PACKET_HEADER_LEN);
		nb.PutBuffer(buffer);
		return nb;
	}

	public virtual void Disconnect(int reason, string msg) {
		log.Info("Disconnecting({}): {} - {}", this, SshConstants.GetDisconnectReasonName(reason), msg);
		string languageTag = "";
		// TODO configure language...
		SignalDisconnect(reason, msg, languageTag, true);
		Buffer buffer = CreateBuffer(SshConstants.SSH_MSG_DISCONNECT, msg.Length + Short.SIZE);
		// Mitigation against CVE-2008-5161 AKA CPNI-957037: make any disconnections due to decoding errors
		// indistinguishable from failed MAC checks.
		switch (reason) {
		case SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR:
		case SshConstants.SSH2_DISCONNECT_MAC_ERROR:
			// OpenSSH *always* sends back DISCONNECT_PROTOCOL_ERROR.
			buffer.PutInt(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR);
			// Yes, we don't tell the peer what exactly was wrong.
			buffer.PutString("Protocol error or corrupt packet");
			break;
		default:
			buffer.PutInt(reason);
			buffer.PutString(msg);
			break;
		}
		buffer.PutString(languageTag);
		// Write the packet with a timeout to ensure a timely close of the session
		// in case the consumer does not read packets anymore.
		Duration disconnectTimeout = CoreModuleProperties.DISCONNECT_TIMEOUT.GetRequired(this);
		IoWriteFuture packetFuture = ((Session)this).WritePacket(buffer, disconnectTimeout);
		packetFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((future) => {
			System.Exception t = future.Exception;
			bool debugEnabled = log.IsDebugEnabled();
			if (t == null) {
				if (debugEnabled) {
					log.Debug("disconnect({}) operation successfully completed for reason={} [{}]", this, SshConstants.GetDisconnectReasonName(reason), msg);
				}
			}
			else {
				if (debugEnabled) {
					Debug("disconnect({}) operation failed ({}) for reason={} [{}]: {}", this, t.GetType().GetSimpleName(), SshConstants.GetDisconnectReasonName(reason), msg, t.Message, t);
				}
			}
			Close(true);
		}));
	}

	protected internal virtual void HandleDisconnect(Buffer buffer) {
		int code = buffer.GetInt();
		string message = buffer.GetString();
		string languageTag;
		// SSHD-738: avoid spamming the log with uninteresting
		// messages caused by buggy OpenSSH < 5.5
		if (buffer.Available() > 0) {
			languageTag = buffer.GetString();
		}
		else {
			languageTag = "";
		}
		HandleDisconnect(code, message, languageTag, buffer);
	}

	protected internal virtual void HandleDisconnect(int code, string msg, string lang, Buffer buffer) {
		if (log.IsDebugEnabled()) {
			log.Debug("handleDisconnect({}) SSH_MSG_DISCONNECT reason={}, [lang={}] msg={}", this, SshConstants.GetDisconnectReasonName(code), lang, msg);
		}
		SignalDisconnect(code, msg, lang, false);
		Close(true);
	}

	protected internal virtual void SignalDisconnect(int code, string msg, string lang, bool initiator) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalDisconnect(l, code, msg, lang, initiator);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalDisconnect({}) {}: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
	}

	protected internal virtual void SignalDisconnect(SessionListener listener, int code, string msg, string lang, bool initiator) {
		if (listener == null) {
			return;
		}
		listener.SessionDisconnect(this, code, msg, lang, initiator);
	}

	/// <summary>
	/// Handle any exceptions that occurred on this session. The session will be closed and a disconnect packet will be
	/// sent before if the given exception is an <see cref="SshException"/>.
	/// </summary>
	/// <param name="t">the exception to process</param>
	public virtual void ExceptionCaught(System.Exception t) {
		AbstractCloseable.State curState = state.Get();
		// Ignore exceptions that happen while closing immediately
		if ((!AbstractCloseable.State.Opened.Equals(curState)) && (!AbstractCloseable.State.Graceful.Equals(curState))) {
			Debug("exceptionCaught({}) ignore {} due to state={}, message='{}'", this, t.GetType().GetSimpleName(), curState, t.Message, t);
			return;
		}
		Warn("exceptionCaught({})[state={}] {}: {}", this, curState, t.GetType().GetSimpleName(), t.Message, t);
		SignalExceptionCaught(t);
		if (AbstractCloseable.State.Opened.Equals(curState) && (t is SshException)) {
			int code = ((SshException)t).DisconnectCode;
			if (code > 0) {
				try {
					Disconnect(code, t.Message);
				}
				catch (System.Exception t2) {
					Debug("exceptionCaught({}) {} while disconnect with code={}: {}", this, t2.GetType().GetSimpleName(), SshConstants.GetDisconnectReasonName(code), t2.Message, t2);
				}
				return;
			}
		}
		Close(true);
	}

	protected internal virtual void SignalExceptionCaught(System.Exception t) {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalExceptionCaught(l, t);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalExceptionCaught({}) {}: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
	}

	protected internal virtual void SignalExceptionCaught(SessionListener listener, System.Exception t) {
		if (listener == null) {
			return;
		}
		listener.SessionException(this, t);
	}

	protected internal virtual void SignalSessionClosed() {
		try {
			InvokeSessionSignaller(new global::SshdSharp.Common.Util.Io.Functors.InvokerLambda<SessionListener, object>((l) => {
				SignalSessionClosed(l);
				return null;
			}));
		}
		catch (System.Exception err) {
			System.Exception e = ExceptionUtils.PeelException(err);
			Debug("signalSessionClosed({}) {} while signal session closed: {}", this, e.GetType().GetSimpleName(), e.Message, e);
			// Do not re-throw since session closed anyway
		}
	}

	protected internal virtual void SignalSessionClosed(SessionListener listener) {
		if (listener == null) {
			return;
		}
		listener.SessionClosed(this);
	}

	protected internal abstract global::SshdSharp.Common.Session.ConnectionService ConnectionService { get; }

	protected internal virtual global::SshdSharp.Common.Forward.Forwarder Forwarder {
		get {
			global::SshdSharp.Common.Session.ConnectionService service = ConnectionService;
			return (service == null) ? null : service.Forwarder;
		}
	}

	public virtual List<Map.Entry<SshdSocketAddress, SshdSocketAddress>> LocalForwardsBindings {
		get {
			global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
			return (forwarder == null) ? Collections.EmptyList<Map.Entry<SshdSocketAddress, SshdSocketAddress>>() : forwarder.LocalForwardsBindings;
		}
	}

	public virtual bool IsLocalPortForwardingStartedForPort(int port) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return (forwarder != null) && forwarder.IsLocalPortForwardingStartedForPort(port);
	}

	public virtual List<SshdSocketAddress> StartedLocalPortForwards {
		get {
			global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
			return (forwarder == null) ? Collections.EmptyList<SshdSocketAddress>() : forwarder.StartedLocalPortForwards;
		}
	}

	public virtual List<SshdSocketAddress> GetBoundLocalPortForwards(int port) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return (forwarder == null) ? Collections.EmptyList<SshdSocketAddress>() : forwarder.GetBoundLocalPortForwards(port);
	}

	public virtual List<Map.Entry<int?, SshdSocketAddress>> RemoteForwardsBindings {
		get {
			global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
			return (forwarder == null) ? Collections.EmptyList<Map.Entry<int?, SshdSocketAddress>>() : forwarder.RemoteForwardsBindings;
		}
	}

	public virtual bool IsRemotePortForwardingStartedForPort(int port) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return (forwarder != null) && forwarder.IsRemotePortForwardingStartedForPort(port);
	}

	public virtual NavigableSet<int?> StartedRemotePortForwards {
		get {
			global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
			return (forwarder == null) ? Collections.EmptyNavigableSet<int?>() : forwarder.StartedRemotePortForwards;
		}
	}

	public virtual SshdSocketAddress GetBoundRemotePortForward(int port) {
		global::SshdSharp.Common.Forward.Forwarder forwarder = Forwarder;
		return (forwarder == null) ? null : forwarder.GetBoundRemotePortForward(port);
	}

	public virtual Duration AuthTimeout => CoreModuleProperties.AUTH_TIMEOUT.GetRequired(this);

	public virtual Duration IdleTimeout => CoreModuleProperties.IDLE_TIMEOUT.GetRequired(this);

	public override string ToString() {
		global::SshdSharp.Common.Io.IoSession networkSession = IoSession;
		SocketAddress peerAddress = (networkSession == null) ? null : networkSession.RemoteAddress;
		return this.GetType().GetSimpleName() + "[" + Username + "@" + peerAddress + "]";
	}

	public abstract Buffer CreateBuffer(byte a0, int a1);

	public abstract KeyExchange Kex { get; }

	public abstract T GetService<T>(System.Type a0) where T : Service;

	public abstract Buffer PrepareBuffer(byte a0, Buffer a1);

	public abstract KeyExchangeFuture ReExchangeKeys();

	public abstract Buffer Request(string a0, Buffer a1, long a2);

	public abstract GlobalRequestFuture Request(Buffer a0, string a1, GlobalRequestFuture.ReplyHandler a2);

	public abstract void StartService(string a0, Buffer a1);

	public abstract IoWriteFuture WritePacket(Buffer a0);

	public abstract IoWriteFuture WritePacket(Buffer a0, long a1, TimeUnit a2);

	public abstract CipherInformation GetCipherInformation(bool a0);

	public abstract Map<KexProposalOption, string> ClientKexProposals { get; }

	public abstract string ClientVersion { get; }

	public abstract CompressionInformation GetCompressionInformation(bool a0);

	public abstract Map<KexProposalOption, string> KexNegotiationResult { get; }

	public abstract global::SshdSharp.Common.Kex.KexState KexState { get; }

	public abstract MacInformation GetMacInformation(bool a0);

	public abstract string GetNegotiatedKexParameter(KexProposalOption a0);

	public abstract Map<KexProposalOption, string> ServerKexProposals { get; }

	public abstract string ServerVersion { get; }

	public abstract byte[] SessionId { get; }

	public abstract void AddSessionListener(SessionListener a0);

	public abstract SessionListener SessionListenerProxy { get; }

	public abstract void RemoveSessionListener(SessionListener a0);

	public abstract void AddChannelListener(ChannelListener a0);

	public abstract ChannelListener ChannelListenerProxy { get; }

	public abstract void RemoveChannelListener(ChannelListener a0);

	public abstract void AddPortForwardingEventListener(PortForwardingEventListener a0);

	public abstract PortForwardingEventListener PortForwardingEventListenerProxy { get; }

	public abstract void RemovePortForwardingEventListener(PortForwardingEventListener a0);
}
