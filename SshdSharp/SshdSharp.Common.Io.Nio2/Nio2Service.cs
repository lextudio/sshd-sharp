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
using AbstractInnerCloseable = SshdSharp.Common.Util.Closeable.AbstractInnerCloseable;
using Closeable = SshdSharp.Common.Closeable;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using IoService = SshdSharp.Common.Io.IoService;
using IoServiceEventListener = SshdSharp.Common.Io.IoServiceEventListener;
using IoSession = SshdSharp.Common.Io.IoSession;
using PropertyResolver = SshdSharp.Common.PropertyResolver;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class Nio2Service : AbstractInnerCloseable, IoService {
	protected internal readonly Map<long?, IoSession> sessions;

	protected internal readonly AtomicBoolean disposing = new AtomicBoolean();

	protected internal readonly PropertyResolver propertyResolver;

	private readonly IoHandler handler;

	private readonly AsynchronousChannelGroup group;

	private readonly ExecutorService executor;

	private IoServiceEventListener eventListener;

	private bool noMoreSessions;

	protected internal Nio2Service(PropertyResolver propertyResolver, IoHandler handler, AsynchronousChannelGroup group, ExecutorService resumeTasks) {
		if (log.IsTraceEnabled()) {
			log.Trace("Creating {}", this.GetType().GetSimpleName());
		}
		this.propertyResolver = Objects.RequireNonNull<PropertyResolver>(propertyResolver, "No property resolver provided");
		this.handler = Objects.RequireNonNull<IoHandler>(handler, "No I/O handler provided");
		this.group = Objects.RequireNonNull<AsynchronousChannelGroup>(group, "No async. channel group provided");
		this.executor = Objects.RequireNonNull<ExecutorService>(resumeTasks, "No executor for resuming suspended sessions provided");
		this.sessions = new ConcurrentHashMap<long?, IoSession>();
	}

	public virtual IoServiceEventListener GetIoServiceEventListener() {
		return eventListener;
	}

	public virtual void SetIoServiceEventListener(IoServiceEventListener listener) {
		eventListener = listener;
	}

	protected internal virtual AsynchronousChannelGroup GetChannelGroup() {
		return group;
	}

	protected internal virtual ExecutorService GetExecutorService() {
		return executor;
	}

	public virtual IoHandler GetIoHandler() {
		return handler;
	}

	public virtual void DoDispose() {
		try {
			if (disposing.GetAndSet(true)) {
				log.Warn("dispose({}) already disposing", this);
			}
			Duration maxWait = Closeable.GetMaxCloseWaitTime(propertyResolver);
			bool successful = Close(true).Await(maxWait);
			if (!successful) {
				throw new SocketTimeoutException("Failed to receive closure confirmation within " + maxWait);
			}
		}
		catch (System.IO.IOException e) {
			Warn("dispose({}) {} while stopping service: {}", this, e.GetType().GetSimpleName(), e.Message, e);
		}
	}

	protected internal override Closeable GetInnerCloseable() {
		return Builder().Parallel(ToString(), Snapshot()).Build();
	}

	public virtual Map<long?, IoSession> GetManagedSessions() {
		return Collections.UnmodifiableMap<long?, IoSession>(sessions);
	}

	public virtual void SessionClosed(Nio2Session session) {
		UnmapSession(session.GetId());
	}

	private Collection<IoSession> Snapshot() {
		lock (this) {
			noMoreSessions = true;
		}
		return sessions.Values();
	}

	protected internal virtual IoSession MapSession(IoSession session) {
		lock (this) {
			if (noMoreSessions) {
				return null;
			}
			sessions.Put(session.GetId(), session);
			return session;
		}
	}

	protected internal virtual void UnmapSession(long? sessionId) {
		if (sessionId != null) {
			IoSession ioSession = sessions.Remove(sessionId);
			if (log.IsDebugEnabled()) {
				log.Debug("unmapSession(id={}): {}", sessionId, ioSession);
			}
		}
	}

	protected internal virtual S SetSocketOptions<S>(S socket) where S : NetworkChannel {
		SetOption(socket, CoreModuleProperties.SOCKET_KEEPALIVE, StandardSocketOptions.SO_KEEPALIVE, null);
		SetOption(socket, CoreModuleProperties.SOCKET_LINGER, StandardSocketOptions.SO_LINGER, null);
		SetOption(socket, CoreModuleProperties.SOCKET_RCVBUF, StandardSocketOptions.SO_RCVBUF, null);
		SetOption(socket, CoreModuleProperties.SOCKET_REUSEADDR, StandardSocketOptions.SO_REUSEADDR, IoService.DEFAULT_REUSE_ADDRESS);
		SetOption(socket, CoreModuleProperties.SOCKET_SNDBUF, StandardSocketOptions.SO_SNDBUF, null);
		SetOption(socket, CoreModuleProperties.TCP_NODELAY, StandardSocketOptions.TCP_NODELAY, null);
		return socket;
	}

	protected internal virtual bool SetOption<T, T0_>(NetworkChannel socket, global::SshdSharp.Common.Property<T0_> property, SocketOption<T> option, T defaultValue) {
		string valStr = propertyResolver.GetString(property.GetName());
		T val = defaultValue;
		if (!GenericUtils.IsEmpty(Strings.Chars(valStr))) {
			System.Type type = option.Type();
			if (type == typeof(int)) {
				val = ((T)type.Cast(Integer.ValueOf(valStr)));
			}
			else if (type == typeof(bool)) {
				val = ((T)type.Cast(Boolean.ValueOf(valStr)));
			}
			else {
				throw new System.InvalidOperationException("Unsupported socket option type (" + type + ") " + property + "=" + valStr);
			}
		}
		if (val == null) {
			return false;
		}
		if (!socket.SupportedOptions().Contains(option)) {
			if (log.IsDebugEnabled()) {
				log.Debug("Unsupported socket option ({}) to set using {}={}", option, property, val);
			}
			return false;
		}
		try {
			socket.SetOption<T>(option, val);
			if (log.IsDebugEnabled()) {
				log.Debug("setOption({})[{}] from property={}", option, val, property);
			}
			return true;
		}
		catch (System.IO.IOException e) {
			log.Warn("setOption({}): unable to set socket option {} via {}={}: {}", socket, option, property, val, Strings.Of(e));
			return false;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			log.Warn("setOption({}): unable to set socket option {} via {}={}: {}", socket, option, property, val, Strings.Of(e));
			return false;
		}
	}
}
