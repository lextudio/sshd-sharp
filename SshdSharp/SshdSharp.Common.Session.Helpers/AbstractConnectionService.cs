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
using AgentForwardSupport = SshdSharp.Agent.Common.AgentForwardSupport;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Channel = SshdSharp.Common.Channel.Channel;
using ChannelFactory = SshdSharp.Common.Channel.ChannelFactory;
using ChannelListener = SshdSharp.Common.Channel.ChannelListener;
using Closeable = SshdSharp.Common.Closeable;
using ConnectionService = SshdSharp.Common.Session.ConnectionService;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using DefaultAgentForwardSupport = SshdSharp.Agent.Common.DefaultAgentForwardSupport;
using DefaultX11ForwardSupport = SshdSharp.Server.X11.DefaultX11ForwardSupport;
using EventListenerUtils = SshdSharp.Common.Util.EventListenerUtils;
using FactoryManager = SshdSharp.Common.FactoryManager;
using Forwarder = SshdSharp.Common.Forward.Forwarder;
using ForwarderFactory = SshdSharp.Common.Forward.ForwarderFactory;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using HasException = SshdSharp.Common.Future.HasException;
using Int2IntFunction = SshdSharp.Common.Util.Functors.Int2IntFunction;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexState = SshdSharp.Common.Kex.KexState;
using LocalWindow = SshdSharp.Common.Channel.LocalWindow;
using OpenFuture = SshdSharp.Client.Future.OpenFuture;
using PortForwardingEventListener = SshdSharp.Common.Forward.PortForwardingEventListener;
using PortForwardingEventListenerManager = SshdSharp.Common.Forward.PortForwardingEventListenerManager;
using ReservedSessionMessagesHandler = SshdSharp.Common.Session.ReservedSessionMessagesHandler;
using Session = SshdSharp.Common.Session.Session;
using SessionHeartbeatController = SshdSharp.Common.Session.SessionHeartbeatController;
using SshChannelNotFoundException = SshdSharp.Common.Channel.Exception.SshChannelNotFoundException;
using SshChannelOpenException = SshdSharp.Common.Channel.Exception.SshChannelOpenException;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using UnknownChannelReferenceHandler = SshdSharp.Common.Session.UnknownChannelReferenceHandler;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;
using X11ForwardSupport = SshdSharp.Server.X11.X11ForwardSupport;

/*
 * Base implementation of ConnectionService.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractConnectionService : AbstractInnerCloseable, ConnectionService {
	/*
	 * Default growth factor function used to resize response buffers
	 */
	public static readonly IntUnaryOperator RESPONSE_BUFFER_GROWTH_FACTOR = Int2IntFunction.Add(Byte.SIZE);

	/* Used in {@code SSH_MSH_IGNORE} messages for the keep-alive mechanism */
	public const string DEFAULT_SESSION_IGNORE_HEARTBEAT_STRING = "ignore@sshd.apache.org";

	/*
	 * Map of channels keyed by the identifier
	 */
	protected internal readonly Map<long?, Channel> channels = new ConcurrentHashMap<long?, Channel>();

	/*
	 * Next channel identifier - a UINT32 represented as a long
	 */
	protected internal readonly AtomicLong nextChannelId = new AtomicLong(0L);

	protected internal readonly AtomicLong heartbeatCount = new AtomicLong(0L);

	private ScheduledFuture<object> heartBeat;

	private readonly AtomicReference<AgentForwardSupport> agentForwardHolder = new AtomicReference<AgentForwardSupport>();

	private readonly AtomicReference<X11ForwardSupport> x11ForwardHolder = new AtomicReference<X11ForwardSupport>();

	private readonly AtomicReference<Forwarder> forwarderHolder = new AtomicReference<Forwarder>();

	private readonly AtomicBoolean allowMoreSessions = new AtomicBoolean(true);

	private readonly Collection<PortForwardingEventListener> listeners = new CopyOnWriteArraySet<PortForwardingEventListener>();

	private readonly Collection<PortForwardingEventListenerManager> managersHolder = new CopyOnWriteArraySet<PortForwardingEventListenerManager>();

	private readonly Map<string, object> properties = new ConcurrentHashMap<string, object>();

	private readonly PortForwardingEventListener listenerProxy;

	private readonly AbstractSession sessionInstance;

	private UnknownChannelReferenceHandler unknownChannelReferenceHandler;

	protected internal AbstractConnectionService(AbstractSession session) {
		sessionInstance = Objects.RequireNonNull<AbstractSession>(session, "No session");
		listenerProxy = EventListenerUtils.Tunnels(listeners);
	}

	public virtual Map<string, object> GetProperties() {
		return properties;
	}

	public virtual PortForwardingEventListener GetPortForwardingEventListenerProxy() {
		return listenerProxy;
	}

	public virtual void AddPortForwardingEventListener(PortForwardingEventListener listener) {
		listeners.Add(PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener));
	}

	public virtual void RemovePortForwardingEventListener(PortForwardingEventListener listener) {
		if (listener == null) {
			return;
		}
		listeners.Remove(PortForwardingEventListener.ValidateListener<PortForwardingEventListener>(listener));
	}

	public virtual UnknownChannelReferenceHandler GetUnknownChannelReferenceHandler() {
		return unknownChannelReferenceHandler;
	}

	public virtual void SetUnknownChannelReferenceHandler(UnknownChannelReferenceHandler handler) {
		unknownChannelReferenceHandler = handler;
	}

	public virtual Collection<PortForwardingEventListenerManager> GetRegisteredManagers() {
		return managersHolder.IsEmpty() ? Collections.EmptyList<PortForwardingEventListenerManager>() : new ArrayList<PortForwardingEventListenerManager>(managersHolder);
	}

	public virtual bool AddPortForwardingEventListenerManager(PortForwardingEventListenerManager manager) {
		return managersHolder.Add(Objects.RequireNonNull<PortForwardingEventListenerManager>(manager, "No manager"));
	}

	public virtual bool RemovePortForwardingEventListenerManager(PortForwardingEventListenerManager manager) {
		if (manager == null) {
			return false;
		}
		return managersHolder.Remove(manager);
	}

	public virtual Collection<Channel> GetChannels() {
		return channels.Values();
	}

	public virtual AbstractSession GetSession() {
		return sessionInstance;
	}

	public virtual void Start() {
		heartBeat = StartHeartBeat();
	}

	protected internal virtual ScheduledFuture<object> StartHeartBeat() {
		lock (this) {
			StopHeartBeat();
			// make sure any existing heartbeat is stopped
			SessionHeartbeatController.HeartbeatType heartbeatType = ((SessionHeartbeatController)this).GetSessionHeartbeatType();
			Duration interval = ((SessionHeartbeatController)this).GetSessionHeartbeatInterval();
			Session session = GetSession();
			bool debugEnabled = log.IsDebugEnabled();
			if (debugEnabled) {
				log.Debug("startHeartbeat({}) heartbeat type={}, interval={}", session, heartbeatType, interval);
			}
			if ((heartbeatType == null) || (heartbeatType == SessionHeartbeatController.HeartbeatType.NONE) || (GenericUtils.IsNegativeOrNull(interval))) {
				return null;
			}
			FactoryManager manager = session.GetFactoryManager();
			ScheduledExecutorService service = manager.GetScheduledExecutorService();
			return service.ScheduleAtFixedRate(new RunnableLambda(() => this.SendHeartBeat()), interval.ToMillis(), interval.ToMillis(), TimeUnit.MILLISECONDS);
		}
	}

	/*
	 * Sends a heartbeat message/packet
	 *
	 * @return {@code true} if heartbeat successfully sent
	 */
	protected internal virtual bool SendHeartBeat() {
		SessionHeartbeatController.HeartbeatType heartbeatType = ((SessionHeartbeatController)this).GetSessionHeartbeatType();
		Duration interval = ((SessionHeartbeatController)this).GetSessionHeartbeatInterval();
		Session session = GetSession();
		bool traceEnabled = log.IsTraceEnabled();
		if (traceEnabled) {
			log.Trace("sendHeartbeat({}) heartbeat type={}, interval={}", session, heartbeatType, interval);
		}
		if ((heartbeatType == null) || (GenericUtils.IsNegativeOrNull(interval)) || (heartBeat == null)) {
			return false;
		}
		// SSHD-1059
		KexState kexState = session.GetKexState();
		if ((heartbeatType != SessionHeartbeatController.HeartbeatType.NONE) && (kexState != KexState.DONE)) {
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
					Buffer buffer = session.CreateBuffer(SshConstants.SSH_MSG_IGNORE, DEFAULT_SESSION_IGNORE_HEARTBEAT_STRING.Length + Byte.SIZE);
					buffer.PutString(DEFAULT_SESSION_IGNORE_HEARTBEAT_STRING);
					IoWriteFuture future = session.WritePacket(buffer);
					future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((a0_) => this.FutureDone(a0_)));
					return true;
				}
			case 2 /* RESERVED */:
				{
					ReservedSessionMessagesHandler handler = Objects.RequireNonNull<ReservedSessionMessagesHandler>(session.GetReservedSessionMessagesHandler(), "No customized heartbeat handler registered");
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

	protected internal virtual void FutureDone(HasException future) {
		System.Exception t = future.GetException();
		if (t != null) {
			Session session = GetSession();
			session.ExceptionCaught(t);
		}
	}

	protected internal virtual void StopHeartBeat() {
		lock (this) {
			bool debugEnabled = log.IsDebugEnabled();
			Session session = GetSession();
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

	public virtual Forwarder GetForwarder() {
		Forwarder forwarder;
		Session session = GetSession();
		lock (forwarderHolder) {
			forwarder = forwarderHolder.Get();
			if (forwarder != null) {
				return forwarder;
			}
			forwarder = ValidateUtils.CheckNotNull<Forwarder>(CreateForwardingFilter(session), "No forwarder created for %s", session);
			forwarderHolder.Set(forwarder);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("getForwardingFilter({}) created instance", session);
		}
		return forwarder;
	}

	protected internal override void PreClose() {
		StopHeartBeat();
		this.listeners.Clear();
		this.managersHolder.Clear();
		base.PreClose();
	}

	protected internal virtual Forwarder CreateForwardingFilter(Session session) {
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
		ForwarderFactory factory = Objects.RequireNonNull<ForwarderFactory>(manager.GetForwarderFactory(), "No forwarder factory");
		Forwarder forwarder = factory.Create(this);
		forwarder.AddPortForwardingEventListenerManager(this);
		return forwarder;
	}

	public virtual X11ForwardSupport GetX11ForwardSupport() {
		X11ForwardSupport x11Support;
		Session session = GetSession();
		lock (x11ForwardHolder) {
			x11Support = x11ForwardHolder.Get();
			if (x11Support != null) {
				return x11Support;
			}
			x11Support = ValidateUtils.CheckNotNull<X11ForwardSupport>(CreateX11ForwardSupport(session), "No X11 forwarder created for %s", session);
			x11ForwardHolder.Set(x11Support);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("getX11ForwardSupport({}) created instance", session);
		}
		return x11Support;
	}

	protected internal virtual X11ForwardSupport CreateX11ForwardSupport(Session session) {
		return new DefaultX11ForwardSupport(this);
	}

	public virtual AgentForwardSupport GetAgentForwardSupport() {
		AgentForwardSupport agentForward;
		Session session = GetSession();
		lock (agentForwardHolder) {
			agentForward = agentForwardHolder.Get();
			if (agentForward != null) {
				return agentForward;
			}
			agentForward = ValidateUtils.CheckNotNull<AgentForwardSupport>(CreateAgentForwardSupport(session), "No agent forward created for %s", session);
			agentForwardHolder.Set(agentForward);
		}
		if (log.IsDebugEnabled()) {
			log.Debug("getAgentForwardSupport({}) created instance", session);
		}
		return agentForward;
	}

	protected internal virtual AgentForwardSupport CreateAgentForwardSupport(Session session) {
		return new DefaultAgentForwardSupport(this);
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Sequential(forwarderHolder.Get(), agentForwardHolder.Get(), x11ForwardHolder.Get()).Parallel(ToString(), GetChannels()).Build();
	}

	protected internal virtual long GetNextChannelId() {
		return nextChannelId.GetAndIncrement();
	}

	public virtual long RegisterChannel(Channel channel) {
		Session session = GetSession();
		int maxChannels = CoreModuleProperties.MAX_CONCURRENT_CHANNELS.GetRequired(this).Value;
		int curSize = channels.Size();
		if (curSize > maxChannels) {
			throw new System.InvalidOperationException("Currently active channels (" + curSize + ") at max.: " + maxChannels);
		}
		long channelId = GetNextChannelId();
		channel.Init(this, session, channelId);
		bool registered = false;
		lock (channels) {
			if (!IsClosing()) {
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

	/*
	 * Remove this channel from the list of managed channels
	 *
	 * @param channel the channel
	 */
	public virtual void UnregisterChannel(Channel channel) {
		long channelId = channel.GetChannelId();
		Channel result;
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
		if (cmd < (sbyte)SshConstants.SSH_MSG_GLOBAL_REQUEST) {
			// Oops. Something went wrong; we're not supposed to get such a message here at all. A user auth message
			// came in after the user was already authenticated?
			log.Error("process({}) received non-connection command {}", GetSession(), SshConstants.GetCommandMessageName(cmd));
			throw new SshException(SshConstants.SSH2_DISCONNECT_PROTOCOL_ERROR, "Illegal command received in connection service");
		}
		switch (cmd) {
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_OPEN:
			ChannelOpen(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_OPEN_CONFIRMATION:
			ChannelOpenConfirmation(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_OPEN_FAILURE:
			ChannelOpenFailure(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_REQUEST:
			ChannelRequest(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_DATA:
			ChannelData(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA:
			ChannelExtendedData(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_FAILURE:
			ChannelFailure(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_SUCCESS:
			ChannelSuccess(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_WINDOW_ADJUST:
			ChannelWindowAdjust(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_EOF:
			ChannelEof(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_CHANNEL_CLOSE:
			ChannelClose(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_GLOBAL_REQUEST:
			GlobalRequest(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_REQUEST_SUCCESS:
			RequestSuccess(buffer);
			break;
		case (sbyte)SshConstants.SSH_MSG_REQUEST_FAILURE:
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
				AbstractSession session = GetSession();
				if (log.IsDebugEnabled()) {
					log.Debug("process({}) Unsupported command: {}", session, SshConstants.GetCommandMessageName(cmd));
				}
				session.NotImplemented(cmd, buffer);
			}
			break;
		}
	}

	public virtual bool IsAllowMoreSessions() {
		return allowMoreSessions.Get();
	}

	public virtual void SetAllowMoreSessions(bool allow) {
		if (log.IsDebugEnabled()) {
			log.Debug("setAllowMoreSessions({}): {}", this, allow);
		}
		allowMoreSessions.Set(allow);
	}

	public virtual void ChannelOpenConfirmation(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_OPEN_CONFIRMATION, buffer);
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
		AbstractClientChannel channel = (AbstractClientChannel)GetChannel(SshConstants.SSH_MSG_CHANNEL_OPEN_FAILURE, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		long id = channel.GetChannelId();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("channelOpenFailure({}) Received SSH_MSG_CHANNEL_OPEN_FAILURE", channel);
		}
		Channel removed;
		lock (channels) {
			removed = channels.Remove(id);
		}
		if (debugEnabled) {
			log.Debug("channelOpenFailure({}) unregistered {}", channel, removed);
		}
		channel.HandleOpenFailure(buffer);
	}

	/*
	 * Process incoming data on a channel
	 *
	 * @param  buffer      the buffer containing the data
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelData(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_DATA, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleData(buffer);
	}

	/*
	 * Process incoming extended data on a channel
	 *
	 * @param  buffer      the buffer containing the data
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelExtendedData(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_EXTENDED_DATA, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleExtendedData(buffer);
	}

	/*
	 * Process a window adjust packet on a channel
	 *
	 * @param  buffer      the buffer containing the window adjustment parameters
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelWindowAdjust(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_WINDOW_ADJUST, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleWindowAdjust(buffer);
	}

	/*
	 * Process end of file on a channel
	 *
	 * @param  buffer      the buffer containing the packet
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelEof(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_EOF, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleEof();
	}

	/*
	 * Close a channel due to a close packet received
	 *
	 * @param  buffer      the buffer containing the packet
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelClose(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_CLOSE, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleClose();
	}

	/*
	 * Service a request on a channel
	 *
	 * @param  buffer      the buffer containing the request
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelRequest(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_REQUEST, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleRequest(buffer);
	}

	/*
	 * Process a failure on a channel
	 *
	 * @param  buffer      the buffer containing the packet
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelFailure(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_FAILURE, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleFailure();
	}

	/*
	 * Process a success on a channel
	 *
	 * @param  buffer      the buffer containing the packet
	 * @throws IOException if an error occurs
	 */
	public virtual void ChannelSuccess(Buffer buffer) {
		Channel channel = GetChannel(SshConstants.SSH_MSG_CHANNEL_SUCCESS, buffer);
		if (channel == null) {
			return;
			// debug breakpoint
		}
		channel.HandleSuccess();
	}

	/*
	 * Retrieve the channel designated by the given packet
	 *
	 * @param  cmd         The command being processed for the channel
	 * @param  buffer      the incoming packet
	 * @return             the target channel
	 * @throws IOException if the channel does not exists
	 */
	protected internal virtual Channel GetChannel(byte cmd, Buffer buffer) {
		return GetChannel(cmd, buffer.GetUInt(), buffer);
	}

	protected internal virtual Channel GetChannel(byte cmd, long recipient, Buffer buffer) {
		Channel channel = channels.Get(recipient);
		if (channel != null) {
			return channel;
		}
		UnknownChannelReferenceHandler handler = ResolveUnknownChannelReferenceHandler();
		if (handler == null) {
			// Throw a special exception - SSHD-777
			throw new SshChannelNotFoundException(recipient, "Received " + SshConstants.GetCommandMessageName((sbyte)cmd) + " on unknown channel " + recipient);
		}
		channel = handler.HandleUnknownChannelCommand(this, cmd, recipient, buffer);
		return channel;
	}

	public virtual UnknownChannelReferenceHandler ResolveUnknownChannelReferenceHandler() {
		UnknownChannelReferenceHandler handler = GetUnknownChannelReferenceHandler();
		if (handler != null) {
			return handler;
		}
		Session s = GetSession();
		return (s == null) ? null : s.ResolveUnknownChannelReferenceHandler();
	}

	internal sealed class ChannelListener_1 : ChannelListener {
		internal ChannelListener_1(AbstractConnectionService outer_, bool val_debugEnabled, long val_sender, long val_channelId, Session val_session) {
			this.outer_ = outer_;
			this.val_debugEnabled = val_debugEnabled;
			this.val_sender = val_sender;
			this.val_channelId = val_channelId;
			this.val_session = val_session;
		}

		public void ChannelOpenSuccess(Channel channel) {
			// Do not rely on the OpenFuture. We must be sure that we get the SSH_MSG_CHANNEL_OPEN_CONFIRMATION out
			// before anything else.
			try {
				LocalWindow window = channel.GetLocalWindow();
				if (val_debugEnabled) {
					outer_.log.Debug("channelOpenSuccess({}) send SSH_MSG_CHANNEL_OPEN_CONFIRMATION recipient={}, sender={}, window-size={}, packet-size={}", channel, val_sender, val_channelId, window.GetSize(), window.GetPacketSize());
				}
				Buffer buf = val_session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN_CONFIRMATION, Integer.SIZE);
				buf.PutUInt(val_sender);
				// remote (server side) identifier
				buf.PutUInt(val_channelId);
				// local (client side) identifier
				buf.PutUInt(window.GetSize());
				buf.PutUInt(window.GetPacketSize());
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

		internal readonly Session val_session;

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
		if (IsClosing()) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SSH_OPEN_CONNECT_FAILED, "Server is shutting down while attempting to open channel type=" + type, "");
			return;
		}
		if (!IsAllowMoreSessions()) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SSH_OPEN_CONNECT_FAILED, "additional sessions disabled", "");
			return;
		}
		Session session = GetSession();
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
		Channel channel = ChannelFactory.CreateChannel(session, manager.GetChannelFactories(), type);
		if (channel == null) {
			// TODO add language tag configurable control
			SendChannelOpenFailure(buffer, sender, SshConstants.SSH_OPEN_UNKNOWN_CHANNEL_TYPE, "Unsupported channel type: " + type, "");
			return;
		}
		long channelId = RegisterChannel(channel);
		channel.AddChannelListener(new ChannelListener_1(this, debugEnabled, sender, channelId, session));
		OpenFuture openFuture = channel.Open(sender, rwsize, rmpsize, buffer);
		openFuture.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<OpenFuture>((future) => {
			try {
				if (!future.IsOpened()) {
					int reasonCode = 0;
					string message = "Generic error while opening channel: " + channelId;
					System.Exception exception = future.GetException();
					if (exception != null) {
						if (exception is SshChannelOpenException) {
							reasonCode = ((SshChannelOpenException)exception).GetReasonCode();
						}
						else {
							message = exception.GetType().GetSimpleName() + " while opening channel: " + message;
						}
					}
					else {
						log.Warn("operationComplete({}) no exception on closed future={}", this, future);
					}
					Buffer buf = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN_FAILURE, message.Length + Long.SIZE);
					SendChannelOpenFailure(buf, sender, reasonCode, message, "");
				}
			}
			catch (System.IO.IOException e) {
				Warn("operationComplete({}) {}: {}", this, e.GetType().GetSimpleName(), e.Message, e);
				session.ExceptionCaught(e);
			}
		}));
	}

	protected internal virtual IoWriteFuture SendChannelOpenFailure(Buffer buffer, long sender, int reasonCode, string message, string lang) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendChannelOpenFailure({}) sender={}, reason={}, lang={}, message='{}'", this, sender, SshConstants.GetOpenErrorCodeName(reasonCode), lang, message);
		}
		Session session = GetSession();
		Buffer buf = session.CreateBuffer(SshConstants.SSH_MSG_CHANNEL_OPEN_FAILURE, Long.SIZE + GenericUtils.Length(Strings.Chars(message)) + GenericUtils.Length(Strings.Chars(lang)));
		buf.PutUInt(sender);
		buf.PutUInt(reasonCode);
		buf.PutString(message);
		buf.PutString(lang);
		return session.WritePacket(buf);
	}

	/*
	 * Process global requests
	 *
	 * @param  buffer    The request {@link Buffer}
	 * @return           An {@link IoWriteFuture} representing the sent packet - <B>Note:</B> if no reply sent then an
	 *                   &quot;empty&quot; future is returned - i.e., any added listeners are triggered immediately with
	 *                   a synthetic &quot;success&quot;
	 * @throws Exception If failed to process the request
	 */
	protected internal virtual IoWriteFuture GlobalRequest(Buffer buffer) {
		string req = buffer.GetString();
		bool wantReply = buffer.GetBoolean();
		bool debugEnabled = log.IsDebugEnabled();
		if (debugEnabled) {
			log.Debug("globalRequest({}) received SSH_MSG_GLOBAL_REQUEST {} want-reply={}", this, req, wantReply);
		}
		Session session = GetSession();
		FactoryManager manager = Objects.RequireNonNull<FactoryManager>(session.GetFactoryManager(), "No factory manager");
		Collection<global::SshdSharp.Common.Channel.RequestHandler<ConnectionService>> handlers = manager.GetGlobalRequestHandlers();
		if (GenericUtils.Size(handlers) > 0) {
			bool traceEnabled = log.IsTraceEnabled();
			foreach (global::SshdSharp.Common.Channel.RequestHandler<ConnectionService> handler in handlers) {
				global::SshdSharp.Common.Channel.RequestHandler.Result result;
				try {
					result = handler.Process(this, req, wantReply, buffer);
				}
				catch (System.Exception e) {
					Warn("globalRequest({})[{}, want-reply={}] failed ({}) to process: {}", this, req, wantReply, e.GetType().GetSimpleName(), e.Message, e);
					result = global::SshdSharp.Common.Channel.RequestHandler.Result.ReplyFailure;
				}
				// if Unsupported then check the next handler in line
				if (global::SshdSharp.Common.Channel.RequestHandler.Result.Unsupported.Equals(result)) {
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

	protected internal virtual IoWriteFuture HandleUnknownRequest(Buffer buffer, string req, bool wantReply) {
		log.Warn("handleUnknownRequest({}) unknown global request: {}", this, req);
		return SendGlobalResponse(buffer, req, global::SshdSharp.Common.Channel.RequestHandler.Result.Unsupported, wantReply);
	}

	protected internal virtual IoWriteFuture SendGlobalResponse(Buffer buffer, string req, global::SshdSharp.Common.Channel.RequestHandler.Result result, bool wantReply) {
		if (log.IsDebugEnabled()) {
			log.Debug("sendGlobalResponse({})[{}] result={}, want-reply={}", this, req, result, wantReply);
		}
		if (global::SshdSharp.Common.Channel.RequestHandler.Result.Replied.Equals(result) || (!wantReply)) {
			return AbstractIoWriteFuture.Fulfilled(req, Boolean.TRUE);
		}
		byte cmd = global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess.Equals(result) ? SshConstants.SSH_MSG_REQUEST_SUCCESS : SshConstants.SSH_MSG_REQUEST_FAILURE;
		Session session = GetSession();
		Buffer rsp = session.CreateBuffer(cmd, 2);
		return session.WritePacket(rsp);
	}

	protected internal virtual void RequestSuccess(Buffer buffer) {
		AbstractSession s = GetSession();
		s.RequestSuccess(buffer);
	}

	protected internal virtual void RequestFailure(Buffer buffer) {
		AbstractSession s = GetSession();
		s.RequestFailure(buffer);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + GetSession() + "]";
	}

	Session global::SshdSharp.Common.Session.SessionHolder<Session>.GetSession() {
		return GetSession();
	}
}
