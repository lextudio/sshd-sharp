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
using AbstractClientChannel = SshdSharp.Client.Channel.AbstractClientChannel;
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using AbstractIoWriteFuture = SshdSharp.Common.Io.AbstractIoWriteFuture;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultAgentForwardSupport = SshdSharp.Agent.Common.DefaultAgentForwardSupport;
using DefaultX11ForwardSupport = SshdSharp.Server.X11.DefaultX11ForwardSupport;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IAgentForwardSupport = SshdSharp.Agent.Common.IAgentForwardSupport;
using IChannel = SshdSharp.Common.Channel.IChannel;
using IChannelFactory = SshdSharp.Common.Channel.IChannelFactory;
using IChannelListener = SshdSharp.Common.Channel.IChannelListener;
using ICloseable = SshdSharp.Common.ICloseable;
using IConnectionService = SshdSharp.Common.Session.IConnectionService;
using IFactoryManager = SshdSharp.Common.IFactoryManager;
using IForwarder = SshdSharp.Common.Forward.IForwarder;
using IForwarderFactory = SshdSharp.Common.Forward.IForwarderFactory;
using IHasException = SshdSharp.Common.Future.IHasException;
using IIoWriteFuture = SshdSharp.Common.Io.IIoWriteFuture;
using IOpenFuture = SshdSharp.Client.Future.IOpenFuture;
using IPortForwardingEventListener = SshdSharp.Common.Forward.IPortForwardingEventListener;
using IPortForwardingEventListenerManager = SshdSharp.Common.Forward.IPortForwardingEventListenerManager;
using IReservedSessionMessagesHandler = SshdSharp.Common.Session.IReservedSessionMessagesHandler;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionHeartbeatController = SshdSharp.Common.Session.ISessionHeartbeatController;
using IUnknownChannelReferenceHandler = SshdSharp.Common.Session.IUnknownChannelReferenceHandler;
using IX11ForwardSupport = SshdSharp.Server.X11.IX11ForwardSupport;
using Int2IntFunction = SshdSharp.Common.Util.Functors.Int2IntFunction;
using KexState = SshdSharp.Common.Kex.KexState;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using SshChannelNotFoundException = SshdSharp.Common.Channel.Exception.SshChannelNotFoundException;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using SshdSocketAddress = SshdSharp.Common.Util.Net.SshdSocketAddress;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>Base implementation of ConnectionService.</summary>
public abstract class AbstractConnectionService : AbstractInnerCloseable, IConnectionService {
	/// <summary>Default growth factor function used to resize response buffers</summary>
	[Sharpen.JavaName("RESPONSE_BUFFER_GROWTH_FACTOR")] public static readonly IntUnaryOperator ResponseBufferGrowthFactor = Int2IntFunction.Add(Byte.SIZE);

	/// <summary>Used in <c>SSH_MSH_IGNORE</c> messages for the keep-alive mechanism</summary>
	[Sharpen.JavaName("DEFAULT_SESSION_IGNORE_HEARTBEAT_STRING")] public const string DefaultSessionIgnoreHeartbeatString = "ignore@sshd.apache.org";

	/// <summary>Map of channels keyed by the identifier</summary>
	protected internal readonly Map<long?, IChannel> channels = new ConcurrentHashMap<long?, IChannel>();

	/// <summary>Next channel identifier - a UINT32 represented as a long</summary>
	protected internal readonly AtomicLong nextChannelId = new AtomicLong(0L);

	protected internal readonly AtomicLong heartbeatCount = new AtomicLong(0L);

	private ScheduledFuture<object> heartBeat;

	private readonly AtomicReference<IAgentForwardSupport> agentForwardHolder = new AtomicReference<IAgentForwardSupport>();

	private readonly AtomicReference<IX11ForwardSupport> x11ForwardHolder = new AtomicReference<IX11ForwardSupport>();

	private readonly AtomicReference<IForwarder> forwarderHolder = new AtomicReference<IForwarder>();

	private readonly AtomicBoolean allowMoreSessions = new AtomicBoolean(true);

	private readonly Collection<IPortForwardingEventListener> listeners = new CopyOnWriteArraySet<IPortForwardingEventListener>();

	private readonly Collection<IPortForwardingEventListenerManager> managersHolder = new CopyOnWriteArraySet<IPortForwardingEventListenerManager>();

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly IPortForwardingEventListener listenerProxy;

	private readonly AbstractSession sessionInstance;

	private IUnknownChannelReferenceHandler unknownChannelReferenceHandler;

	protected internal AbstractConnectionService(AbstractSession session) {
		sessionInstance = Objects.RequireNonNull<AbstractSession>(session, "No session");
		listenerProxy = EventListenerUtils.Tunnels(listeners);
	}

	public virtual Map<string, object> Properties => properties;

	public virtual IPortForwardingEventListener PortForwardingEventListenerProxy => listenerProxy;

	public virtual void AddPortForwardingEventListener(IPortForwardingEventListener listener) {
		listeners.Add(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual void RemovePortForwardingEventListener(IPortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		listeners.Remove(IPortForwardingEventListener.ValidateListener<IPortForwardingEventListener>(listener));
	}

	public virtual IUnknownChannelReferenceHandler UnknownChannelReferenceHandler {
		get {
			return unknownChannelReferenceHandler;
		}
		set {
			unknownChannelReferenceHandler = value;
		}
	}

	public virtual Collection<IPortForwardingEventListenerManager> RegisteredManagers => managersHolder.IsEmpty() ? Collections.EmptyList<IPortForwardingEventListenerManager>() : new ArrayList<IPortForwardingEventListenerManager>(managersHolder);

	public virtual bool AddPortForwardingEventListenerManager(IPortForwardingEventListenerManager manager) {
		return managersHolder.Add(Objects.RequireNonNull<IPortForwardingEventListenerManager>(manager, "No manager"));
	}

	public virtual bool RemovePortForwardingEventListenerManager(IPortForwardingEventListenerManager manager) {
		if (manager == null) {
			return false;
		}
		return managersHolder.Remove(manager);
	}

	public virtual Collection<IChannel> Channels => channels.Values();

	public virtual AbstractSession Session => sessionInstance;

	public virtual void Start() {
		heartBeat = StartHeartBeat();
	}

	protected internal virtual ScheduledFuture<object> StartHeartBeat() {
		lock (this) {
			StopHeartBeat();
			// make sure any existing heartbeat is stopped
			ISessionHeartbeatController.HeartbeatType heartbeatType = ((ISessionHeartbeatController)this).SessionHeartbeatType;
			Duration interval = ((ISessionHeartbeatController)this).SessionHeartbeatInterval;
			ISession session = Session;
			bool debugEnabled = log.IsDebugEnabled();
			if (debugEnabled) {
				log.Debug("startHeartbeat({}) heartbeat type={}, interval={}", session, heartbeatType, interval);
			}
			if ((heartbeatType == null) || (heartbeatType == ISessionHeartbeatController.HeartbeatType.None) || (GenericUtils.IsNegativeOrNull(interval))) {
				return null;
			}
			IFactoryManager manager = session.FactoryManager;
			ScheduledExecutorService service = manager.ScheduledExecutorService;
			return service.ScheduleAtFixedRate(new RunnableLambda(() => this.SendHeartBeat()), interval.ToMillis(), interval.ToMillis(), TimeUnit.MILLISECONDS);
		}
	}

	/// <summary>Sends a heartbeat message/packet</summary>
	/// <returns><c>true</c> if heartbeat successfully sent</returns>
	protected internal virtual bool SendHeartBeat() {
		ISessionHeartbeatController.HeartbeatType heartbeatType = ((ISessionHeartbeatController)this).SessionHeartbeatType;
		Duration interval = ((ISessionHeartbeatController)this).SessionHeartbeatInterval;
		ISession session = Session;
		bool traceEnabled = log.IsTraceEnabled();
		if (traceEnabled) {
			log.Trace("sendHeartbeat({}) heartbeat type={}, interval={}", session, heartbeatType, interval);
		}
		if ((heartbeatType == null) || (GenericUtils.IsNegativeOrNull(interval)) || (heartBeat == null)) {
			return false;
		}
		// SSHD-1059
		KexState kexState = session.KexState;
		if ((heartbeatType != ISessionHeartbeatController.HeartbeatType.None) && (kexState != KexState.Done)) {
			if (traceEnabled) {
				log.Trace("sendHeartbeat({}) heartbeat type={}, interval={} - skip due to KEX state={}", session, heartbeatType, interval, kexState);
			}
			return false;
		}
		try {
			switch (heartbeatType.Ordinal()) {
			case 0 /* NONE */:
				return false;
			case 1 /* IGNORE */:
				{
					Buffer buffer = session.CreateBuffer(SshConstants.SshMsgIgnore, DefaultSessionIgnoreHeartbeatString.Length + Byte.SIZE);
					buffer.PutString(DefaultSessionIgnoreHeartbeatString);
					IIoWriteFuture future = session.WritePacket(buffer);
					future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoWriteFuture>((a0_) => this.FutureDone(a0_)));
					return true;
				}
			case 2 /* RESERVED */:
				{
					IReservedSessionMessagesHandler handler = Objects.RequireNonNull<IReservedSessionMessagesHandler>(session.ReservedSessionMessagesHandler, "No customized heartbeat handler registered");
					return handler.SendReservedHeartbeat(this);
				}
			default:
				throw new System.NotSupportedException("Unsupported heartbeat type: " + heartbeatType);
			}
		}
		catch (System.Exception e) {
			session.ExceptionCaught(e);
			Warn("sendHeartBeat({}) failed ({}) to send heartbeat #{} request={}: {}", session, e.GetType().GetSimpleName(), heartbeatCount, heartbeatType, e.Message, e);
			return false;
		}
	}

	protected internal virtual void FutureDone(IHasException future) {
		System.Exception t = future.Exception;
		if (t != null) {
			ISession session = Session;
			session.ExceptionCaught(t);
		}
	}

	protected internal virtual void StopHeartBeat() {
		lock (this) {
			bool debugEnabled = log.IsDebugEnabled();
			ISession session = Session;
			if (heartBeat == null) {
				if (debugEnabled) {
					log.Debug("stopHeartBeat({}) no heartbeat to stop", session);
				}
				return;
			}
			if (debugEnabled) {
				log.Debug("stopHeartBeat({}) stopping", session);
			}
			try {
				heartBeat.Cancel(true);
			}
			finally {
				heartBeat = null;
			}
			if (debugEnabled) {
				log.Debug("stopHeartBeat({}) stopped", session);
			}
		}
	}

	public virtual IForwarder Forwarder {
		get {
			IForwarder forwarder;
			ISession session = Session;
			lock (forwarderHolder) {
				forwarder = forwarderHolder.Get();
				if (forwarder != null) {
					return forwarder;
				}
				forwarder = ValidateUtils.CheckNotNull<IForwarder>(CreateForwardingFilter(session), "No forwarder created for %s", session);
				forwarderHolder.Set(forwarder);
			}
			if (log.IsDebugEnabled()) {
				log.Debug("getForwardingFilter({}) created instance", session);
			}
			return forwarder;
		}
	}

	protected internal override void PreClose() {
		StopHeartBeat();
		this.listeners.Clear();
		this.managersHolder.Clear();
		base.PreClose();
	}

	protected internal virtual IForwarder CreateForwardingFilter(ISession session) {
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		IForwarderFactory factory = Objects.RequireNonNull<IForwarderFactory>(manager.ForwarderFactory, "No forwarder factory");
		IForwarder forwarder = factory.Create(this);
		forwarder.AddPortForwardingEventListenerManager(this);
		return forwarder;
	}

	public virtual IX11ForwardSupport X11ForwardSupport {
		get {
			IX11ForwardSupport x11Support;
			ISession session = Session;
			lock (x11ForwardHolder) {
				x11Support = x11ForwardHolder.Get();
				if (x11Support != null) {
					return x11Support;
				}
				x11Support = ValidateUtils.CheckNotNull<IX11ForwardSupport>(CreateX11ForwardSupport(session), "No X11 forwarder created for %s", session);
				x11ForwardHolder.Set(x11Support);
			}
			if (log.IsDebugEnabled()) {
				log.Debug("getX11ForwardSupport({}) created instance", session);
			}
			return x11Support;
		}
	}

	protected internal virtual IX11ForwardSupport CreateX11ForwardSupport(ISession session) {
		return new DefaultX11ForwardSupport(this);
	}

	public virtual IAgentForwardSupport AgentForwardSupport {
		get {
			IAgentForwardSupport agentForward;
			ISession session = Session;
			lock (agentForwardHolder) {
				agentForward = agentForwardHolder.Get();
				if (agentForward != null) {
					return agentForward;
				}
				agentForward = ValidateUtils.CheckNotNull<IAgentForwardSupport>(CreateAgentForwardSupport(session), "No agent forward created for %s", session);
				agentForwardHolder.Set(agentForward);
			}
			if (log.IsDebugEnabled()) {
				log.Debug("getAgentForwardSupport({}) created instance", session);
			}
			return agentForward;
		}
	}

	protected internal virtual IAgentForwardSupport CreateAgentForwardSupport(ISession session) {
		return new DefaultAgentForwardSupport(this);
	}

	protected internal override ICloseable GetInnerCloseable() {
		return Builder().Sequential(forwarderHolder.Get(), agentForwardHolder.Get(), x11ForwardHolder.Get()).Parallel(ToString(), Channels).Build();
	}

	protected internal virtual long GetNextChannelId() {
		return nextChannelId.GetAndIncrement();
	}

	public virtual long RegisterChannel(IChannel channel) {
		ISession session = Session;
		int maxChannels = CoreModuleProperties.MaxConcurrentChannels.GetRequired(this).Value;
		int curSize = channels.Size();
		if (curSize > maxChannels) {
			throw new System.InvalidOperationException("Currently active channels (" + curSize + ") at max.: " + maxChannels);
		}
		long channelId = GetNextChannelId();
		channel.Init(this, session, channelId);
		bool registered = false;
		lock (channels) {
			if (!IsClosing) {
				channels.Put(channelId, channel);
				registered = true;
			}
		}
		if (log.IsDebugEnabled()) {
			log.Debug("registerChannel({})[id={}, registered={}] {}", this, channelId, registered, channel);
		}
		channel.HandleChannelRegistrationResult(this, session, channelId, registered);
		return channelId;
	}

	/// <summary>Remove this channel from the list of managed channels</summary>
	/// <param name="channel">the channel</param>
	public virtual void UnregisterChannel(IChannel channel) {
		long channelId = channel.ChannelId;
		IChannel result;
		lock (channels) {
			result = channels.Remove(channelId);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("unregisterChannel({}) result={}", channel, result);
		}
		if (result != null) {
			result.HandleChannelUnregistration(this);
		}
	}

	public virtual void Process(int cmd, Buffer buffer) {
		if (cmd < (sbyte)SshConstants.SshMsgGlobalRequest) {
			// Oops. Something went wrong; we're not supposed to get such a message here at all. A user auth message
			// came in after the user was already authenticated?
			log.Error("process({}) received non-connection command {}", Session, SshConstants.GetCommandMessageName(cmd));
			throw new SshException(SshConstants.Ssh2DisconnectProtocolError, "Illegal command received in connection service");
		}
		switch (cmd) {
		case (sbyte)SshConstants.SshMsgChannelOpen:
			ChannelOpen(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelOpenConfirmation:
			ChannelOpenConfirmation(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelOpenFailure:
			ChannelOpenFailure(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelRequest:
			ChannelRequest(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelData:
			ChannelData(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelExtendedData:
			ChannelExtendedData(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelFailure:
			ChannelFailure(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelSuccess:
			ChannelSuccess(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelWindowAdjust:
			ChannelWindowAdjust(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelEof:
			ChannelEof(buffer);
			break;
		case (sbyte)SshConstants.SshMsgChannelClose:
			ChannelClose(buffer);
			break;
		case (sbyte)SshConstants.SshMsgGlobalRequest:
			GlobalRequest(buffer);
			break;
		case (sbyte)SshConstants.SshMsgRequestSuccess:
			RequestSuccess(buffer);
			break;
		case (sbyte)SshConstants.SshMsgRequestFailure:
			RequestFailure(buffer);
			break;
		default:
			{
				/*
				 * According to https://tools.ietf.org/html/rfc4253#section-11.4
				 *
				 * An implementation MUST respond to all unrecognized messages with an SSH_MSG_UNIMPLEMENTED message in
				 * the order in which the messages were received.
				 */
				AbstractSession session = Session;
				if (log.IsDebugEnabled()) {
					log.Debug("process({}) Unsupported command: {}", session, SshConstants.GetCommandMessageName(cmd));
				}
				session.NotImplemented(cmd, buffer);
			}
			break;
		}
	}

	public virtual bool AllowMoreSessions {
		get {
			return allowMoreSessions.Get();
		}
		set {
			if (log.IsDebugEnabled()) {
				log.Debug("setAllowMoreSessions({}): {}", this, value);
			}
			allowMoreSessions.Set(value);
		}
	}

	public virtual void ChannelOpenConfirmation(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelOpenConfirmation, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		long sender = buffer.GetUInt();
		long rwsize = buffer.GetUInt();
		long rmpsize = buffer.GetUInt();
		if (log.IsDebugEnabled()) {
			log.Debug("channelOpenConfirmation({}) SSH_MSG_CHANNEL_OPEN_CONFIRMATION sender={}, window-size={}, packet-size={}", channel, sender, rwsize, rmpsize);
		}
		/*
		 * NOTE: the 'sender' of the SSH_MSG_CHANNEL_OPEN_CONFIRMATION is the recipient on the client side - see rfc4254
		 * section 5.1:
		 *
		 * 'sender channel' is the channel number allocated by the other side
		 *
		 * in our case, the server
		 */
		channel.HandleOpenSuccess(sender, rwsize, rmpsize, buffer);
	}

	public virtual void ChannelOpenFailure(Buffer buffer) {
		AbstractClientChannel channel = (AbstractClientChannel)GetChannel(SshConstants.SshMsgChannelOpenFailure, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		long id = channel.ChannelId;
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("channelOpenFailure({}) Received SSH_MSG_CHANNEL_OPEN_FAILURE", channel);
		}
		IChannel removed;
		lock (channels) {
			removed = channels.Remove(id);
		}
		if (debugEnabled) {
			log.Debug("channelOpenFailure({}) unregistered {}", channel, removed);
		}
		channel.HandleOpenFailure(buffer);
	}

	/// <summary>Process incoming data on a channel</summary>
	/// <param name="buffer">the buffer containing the data</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelData(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelData, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleData(buffer);
	}

	/// <summary>Process incoming extended data on a channel</summary>
	/// <param name="buffer">the buffer containing the data</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelExtendedData(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelExtendedData, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleExtendedData(buffer);
	}

	/// <summary>Process a window adjust packet on a channel</summary>
	/// <param name="buffer">the buffer containing the window adjustment parameters</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelWindowAdjust(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelWindowAdjust, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleWindowAdjust(buffer);
	}

	/// <summary>Process end of file on a channel</summary>
	/// <param name="buffer">the buffer containing the packet</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelEof(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelEof, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleEof();
	}

	/// <summary>Close a channel due to a close packet received</summary>
	/// <param name="buffer">the buffer containing the packet</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelClose(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelClose, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleClose();
	}

	/// <summary>Service a request on a channel</summary>
	/// <param name="buffer">the buffer containing the request</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelRequest(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelRequest, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleRequest(buffer);
	}

	/// <summary>Process a failure on a channel</summary>
	/// <param name="buffer">the buffer containing the packet</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelFailure(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelFailure, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleFailure();
	}

	/// <summary>Process a success on a channel</summary>
	/// <param name="buffer">the buffer containing the packet</param>
	/// <exception cref="System.IO.IOException">if an error occurs</exception>
	public virtual void ChannelSuccess(Buffer buffer) {
		IChannel channel = GetChannel(SshConstants.SshMsgChannelSuccess, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleSuccess();
	}

	/// <summary>Retrieve the channel designated by the given packet</summary>
	/// <param name="cmd">The command being processed for the channel</param>
	/// <param name="buffer">the incoming packet</param>
	/// <returns>the target channel</returns>
	/// <exception cref="System.IO.IOException">if the channel does not exists</exception>
	protected internal virtual IChannel GetChannel(byte cmd, Buffer buffer) {
		return GetChannel(cmd, buffer.GetUInt(), buffer);
	}

	protected internal virtual IChannel GetChannel(byte cmd, long recipient, Buffer buffer) {
		IChannel channel = channels.Get(recipient);
		if (channel != null) {
			return channel;
		}
		IUnknownChannelReferenceHandler handler = ResolveUnknownChannelReferenceHandler();
		if (handler == null) {
			// Throw a special exception - SSHD-777
			throw new SshChannelNotFoundException(recipient, "Received " + SshConstants.GetCommandMessageName((sbyte)cmd) + " on unknown channel " + recipient);
		}
		channel = handler.HandleUnknownChannelCommand(this, cmd, recipient, buffer);
		return channel;
	}

	public virtual IUnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		IUnknownChannelReferenceHandler handler = UnknownChannelReferenceHandler;
		if (handler != null) {
			return handler;
		}
		ISession s = Session;
		return (s == null) ? null : s.ResolveUnknownChannelReferenceHandler();
	}

	internal sealed class ChannelListener_1 : IChannelListener {
		internal ChannelListener_1(AbstractConnectionService outer_, bool val_debugEnabled, long val_sender, long val_channelId, ISession val_session) {
			this.outer_ = outer_;
			this.val_debugEnabled = val_debugEnabled;
			this.val_sender = val_sender;
			this.val_channelId = val_channelId;
			this.val_session = val_session;
		}

		public void ChannelOpenSuccess(IChannel channel) {
			// Do not rely on the OpenFuture. We must be sure that we get the SSH_MSG_CHANNEL_OPEN_CONFIRMATION out
			// before anything else.
			try {
				LocalWindow window = channel.LocalWindow;
				if (val_debugEnabled) {
					outer_.log.Debug("channelOpenSuccess({}) send SSH_MSG_CHANNEL_OPEN_CONFIRMATION recipient={}, sender={}, window-size={}, packet-size={}", channel, val_sender, val_channelId, window.Size, window.PacketSize);
				}
				Buffer buf = val_session.CreateBuffer(SshConstants.SshMsgChannelOpenConfirmation, Integer.SIZE);
				buf.PutUInt(val_sender);
				// remote (server side) identifier
				buf.PutUInt(val_channelId);
				// local (client side) identifier
				buf.PutUInt(window.Size);
				buf.PutUInt(window.PacketSize);
				val_session.WritePacket(buf);
			}
			catch (System.IO.IOException e) {
				outer_.Warn("channelOpenSuccess({}) {}: {}", this.outer_, e.GetType().GetSimpleName(), e.Message, e);
				val_session.ExceptionCaught(e);
			}
		}

		internal readonly bool val_debugEnabled;

		internal readonly long val_sender;

		internal readonly long val_channelId;

		internal readonly ISession val_session;

		internal readonly AbstractConnectionService outer_;
	}

	protected internal virtual void ChannelOpen(Buffer buffer) {
		string type = buffer.GetString();
		long sender = buffer.GetUInt();
		long rwsize = buffer.GetUInt();
		long rmpsize = buffer.GetUInt();
		/*
		 * NOTE: the 'sender' is the identifier assigned by the remote side - the server in this case
		 */
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("channelOpen({}) SSH_MSG_CHANNEL_OPEN sender={}, type={}, window-size={}, packet-size={}", this, sender, type, rwsize, rmpsize);
		}
		if (IsClosing) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SshOpenConnectFailed, "Server is shutting down while attempting to open channel type=" + type, "");
			return;
		}
		if (!AllowMoreSessions) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SshOpenConnectFailed, "additional sessions disabled", "");
			return;
		}
		ISession session = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		IChannel channel = IChannelFactory.CreateChannel(session, manager.ChannelFactories, type);
		if (channel == null) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SshOpenUnknownChannelType, "Unsupported channel type: " + type, "");
			return;
		}
		long channelId = RegisterChannel(channel);
		channel.AddChannelListener(new ChannelListener_1(this, debugEnabled, sender, channelId, session));
		IOpenFuture openFuture = channel.Open(sender, rwsize, rmpsize, buffer);
		openFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IOpenFuture>((future) => {
			try {
				if (!future.IsOpened) {
					int reasonCode = 0;
					string message = "Generic error while opening channel: " + channelId;
					System.Exception exception = future.Exception;
					if (exception != null) {
						if (exception is SshChannelOpenException) {
							reasonCode = ((SshChannelOpenException)exception).ReasonCode;
						}
						else {
							message = exception.GetType().GetSimpleName() + " while opening channel: " + message;
						}
					}
					else {
						log.Warn("operationComplete({}) no exception on closed future={}", this, future);
					}
					Buffer buf = session.CreateBuffer(SshConstants.SshMsgChannelOpenFailure, message.Length + Long.SIZE);
					SendChannelOpenFailure(buf, sender, reasonCode, message, "");
				}
			}
			catch (System.IO.IOException e) {
				Warn("operationComplete({}) {}: {}", this, e.GetType().GetSimpleName(), e.Message, e);
				session.ExceptionCaught(e);
			}
		}));
	}

	protected internal virtual IIoWriteFuture SendChannelOpenFailure(Buffer buffer, long sender, int reasonCode, string message, string lang) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendChannelOpenFailure({}) sender={}, reason={}, lang={}, message='{}'", this, sender, SshConstants.GetOpenErrorCodeName(reasonCode), lang, message);
		}
		ISession session = Session;
		Buffer buf = session.CreateBuffer(SshConstants.SshMsgChannelOpenFailure, Long.SIZE + GenericUtils.Length(Strings.Chars(message)) + GenericUtils.Length(Strings.Chars(lang)));
		buf.PutUInt(sender);
		buf.PutUInt(reasonCode);
		buf.PutString(message);
		buf.PutString(lang);
		return session.WritePacket(buf);
	}

	/// <summary>Process global requests</summary>
	/// <param name="buffer">The request <see cref="Buffer"/></param>
	/// <returns>
	/// An <see cref="IIoWriteFuture"/> representing the sent packet - Note: if no reply sent then an
	///                   &quot;empty&quot; future is returned - i.e., any added listeners are triggered immediately with
	///                   a synthetic &quot;success&quot;
	/// </returns>
	/// <exception cref="System.Exception">If failed to process the request</exception>
	protected internal virtual IIoWriteFuture GlobalRequest(Buffer buffer) {
		string req = buffer.GetString();
		bool wantReply = buffer.GetBoolean();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("globalRequest({}) received SSH_MSG_GLOBAL_REQUEST {} want-reply={}", this, req, wantReply);
		}
		ISession session = Session;
		IFactoryManager manager = Objects.RequireNonNull<IFactoryManager>(session.FactoryManager, "No factory manager");
		Collection<global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService>> handlers = manager.GlobalRequestHandlers;
		if (GenericUtils.Size(handlers) > 0) {
			bool traceEnabled = log.IsTraceEnabled();
			foreach (global::SshdSharp.Common.Channel.IRequestHandler<IConnectionService> handler in handlers) {
				global::SshdSharp.Common.Channel.IRequestHandler.Result result;
				try {
					result = handler.Process(this, req, wantReply, buffer);
				}
				catch (System.Exception e) {
					Warn("globalRequest({})[{}, want-reply={}] failed ({}) to process: {}", this, req, wantReply, e.GetType().GetSimpleName(), e.Message, e);
					result = global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplyFailure;
				}
				// if Unsupported then check the next handler in line
				if (global::SshdSharp.Common.Channel.IRequestHandler.Result.Unsupported.Equals(result)) {
					if (traceEnabled) {
						log.Trace("globalRequest({}) {}#process({})[want-reply={}] : {}", this, handler.GetType().GetSimpleName(), req, wantReply, result);
					}
				}
				else {
					return SendGlobalResponse(buffer, req, result, wantReply);
				}
			}
		}
		return HandleUnknownRequest(buffer, req, wantReply);
	}

	protected internal virtual IIoWriteFuture HandleUnknownRequest(Buffer buffer, string req, bool wantReply) {
		log.Warn("handleUnknownRequest({}) unknown global request: {}", this, req);
		return SendGlobalResponse(buffer, req, global::SshdSharp.Common.Channel.IRequestHandler.Result.Unsupported, wantReply);
	}

	protected internal virtual IIoWriteFuture SendGlobalResponse(Buffer buffer, string req, global::SshdSharp.Common.Channel.IRequestHandler.Result result, bool wantReply) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendGlobalResponse({})[{}] result={}, want-reply={}", this, req, result, wantReply);
		}
		if (global::SshdSharp.Common.Channel.IRequestHandler.Result.Replied.Equals(result) || (!wantReply)) {
			return AbstractIoWriteFuture.Fulfilled(req, Boolean.TRUE);
		}
		byte cmd = global::SshdSharp.Common.Channel.IRequestHandler.Result.ReplySuccess.Equals(result) ? SshConstants.SshMsgRequestSuccess : SshConstants.SshMsgRequestFailure;
		ISession session = Session;
		Buffer rsp = session.CreateBuffer(cmd, 2);
		return session.WritePacket(rsp);
	}

	protected internal virtual void RequestSuccess(Buffer buffer) {
		AbstractSession s = Session;
		s.RequestSuccess(buffer);
	}

	protected internal virtual void RequestFailure(Buffer buffer) {
		AbstractSession s = Session;
		s.RequestFailure(buffer);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + Session + "]";
	}

	ISession global::SshdSharp.Common.Session.ISessionHolder<ISession>.Session => Session;

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, System.Exception> EstablishedDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishedDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> EstablishedExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishedExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishedExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishedExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> EstablishingDynamicTunnel {
		add => Sharpen.Events.Add(this, "EstablishingDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, SshdSocketAddress, bool> EstablishingExplicitTunnel {
		add => Sharpen.Events.Add(this, "EstablishingExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenEstablishingExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "EstablishingExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress> TearingDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TearingDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress> TearingDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TearingDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTearingDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TearingDownExplicitTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, System.Exception> TornDownDynamicTunnel {
		add => Sharpen.Events.Add(this, "TornDownDynamicTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownDynamicTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownDynamicTunnel", value);
	}

	/// <summary>Raised where <see cref="AddPortForwardingEventListener"/> would tell a listener.</summary>
	public event System.Action<ISession, SshdSocketAddress, bool, SshdSocketAddress, System.Exception> TornDownExplicitTunnel {
		add => Sharpen.Events.Add(this, "TornDownExplicitTunnel", value, () => {
			var listener = new IPortForwardingEventListener.Handlers { WhenTornDownExplicitTunnel = value };
			AddPortForwardingEventListener(listener);
			return () => RemovePortForwardingEventListener(listener);
		});
		remove => Sharpen.Events.Remove(this, "TornDownExplicitTunnel", value);
	}
}
