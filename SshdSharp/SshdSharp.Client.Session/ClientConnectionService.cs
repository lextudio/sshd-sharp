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
namespace SshdSharp.Client.Session;

using Sharpen;
using AbstractConnectionService = SshdSharp.Common.Session.Helpers.AbstractConnectionService;
using AgentForwardSupport = SshdSharp.Agent.Common.AgentForwardSupport;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using CoreModuleProperties = SshdSharp.Core.CoreModuleProperties;
using FactoryManager = SshdSharp.Common.FactoryManager;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using GlobalRequestFuture = SshdSharp.Common.Future.GlobalRequestFuture;
using IoWriteFuture = SshdSharp.Common.Io.IoWriteFuture;
using KexState = SshdSharp.Common.Kex.KexState;
using Session = SshdSharp.Common.Session.Session;
using SshConstants = SshdSharp.Common.SshConstants;
using SshException = SshdSharp.Common.SshException;
using X11ForwardSupport = SshdSharp.Server.X11.X11ForwardSupport;

/*
 * Client side <code>ssh-connection</code> service.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ClientConnectionService : AbstractConnectionService, ClientSessionHolder {
	protected internal volatile string heartbeatRequest;

	protected internal volatile Duration heartbeatInterval;

	protected internal volatile int heartbeatMaxNoReply;

	protected internal readonly AtomicInteger outstandingHeartbeats = new AtomicInteger();

	/* Non-null only if using the &quot;keep-alive&quot; request mechanism */
	protected internal ScheduledFuture<object> clientHeartbeat;

	public ClientConnectionService(AbstractClientSession s) : base(s) {
		heartbeatRequest = CoreModuleProperties.HEARTBEAT_REQUEST.GetRequired(this);
		heartbeatInterval = CoreModuleProperties.HEARTBEAT_INTERVAL.GetRequired(this);
		heartbeatMaxNoReply = ConfigureMaxNoReply();
	}

	protected internal virtual int ConfigureMaxNoReply() {
		Duration timeout = CoreModuleProperties.HEARTBEAT_REPLY_WAIT.GetOrNull(this);
		if (timeout == null || GenericUtils.IsNegativeOrNull(heartbeatInterval) || GenericUtils.IsEmpty(Strings.Chars(heartbeatRequest))) {
			return CoreModuleProperties.HEARTBEAT_NO_REPLY_MAX.GetRequired(this).IntValue();
		}
		// The deprecated timeout is configured explicitly. If the new no-reply-max is _not_ explicitly configured,
		// set it from the timeout.
		int? noReplyValue = CoreModuleProperties.HEARTBEAT_NO_REPLY_MAX.GetOrNull(this);
		if (noReplyValue != null) {
			return noReplyValue.IntValue();
		}
		if (GenericUtils.IsNegativeOrNull(timeout)) {
			return 0;
		}
		if (timeout.CompareTo(heartbeatInterval) >= 0) {
			// Timeout is longer than the interval. With the previous system, that would have killed the session when
			// the timeout was reached. A slow server that managed to return the reply just before the timeout expired
			// would have delayed subsequent heartbeats. The new system will keep sending heartbeats with the given
			// interval. Thus we can have timeout / interval heartbeats without reply if we want to approximate the
			// timeout.
			double timeoutSec = timeout.GetSeconds() + (timeout.GetNano() / 1_000_000_000.0);
			double intervalSec = heartbeatInterval.GetSeconds() + (heartbeatInterval.GetNano() / 1_000_000_000.0);
			double multiple = timeoutSec / intervalSec;
			if (multiple >= Integer.MAX_VALUE - 1) {
				return Integer.MAX_VALUE;
			}
			else {
				return (int)multiple + 1;
			}
		}
		// Timeout is smaller than the interval. We want to have every heartbeat replied to.
		return 1;
		// This is an approximation. If no reply is forthcoming, the session will be killed after the interval. In the
		// previous system, it would have been killed after the timeout. We _could_ code something to schedule a task
		// that kills the session after the timeout and cancel that if we get a reply, but it seems a bit pointless.
	}

	public ClientSession GetClientSession() {
		return GetSession();
	}

	// co-variant return
	public override AbstractClientSession GetSession() {
		return (AbstractClientSession)base.GetSession();
	}

	public override void Start() {
		ClientSession session = GetClientSession();
		if (!session.IsAuthenticated()) {
			throw new System.InvalidOperationException("Session is not authenticated");
		}
		base.Start();
	}

	protected internal override ScheduledFuture<object> StartHeartBeat() {
		lock (this) {
			heartbeatRequest = CoreModuleProperties.HEARTBEAT_REQUEST.GetRequired(this);
			heartbeatInterval = CoreModuleProperties.HEARTBEAT_INTERVAL.GetRequired(this);
			heartbeatMaxNoReply = ConfigureMaxNoReply();
			if (!GenericUtils.IsNegativeOrNull(heartbeatInterval) && GenericUtils.IsNotEmpty(Strings.Chars(heartbeatRequest))) {
				StopHeartBeat();
				outstandingHeartbeats.Set(0);
				ClientSession session = GetClientSession();
				FactoryManager manager = session.GetFactoryManager();
				ScheduledExecutorService service = manager.GetScheduledExecutorService();
				clientHeartbeat = service.ScheduleAtFixedRate(new RunnableLambda(() => this.SendHeartBeat()), heartbeatInterval.ToMillis(), heartbeatInterval.ToMillis(), TimeUnit.MILLISECONDS);
				if (log.IsDebugEnabled()) {
					log.Debug("startHeartbeat({}) - started at interval={} with request={}", session, heartbeatInterval, heartbeatRequest);
				}
				return clientHeartbeat;
			}
			else {
				return base.StartHeartBeat();
			}
		}
	}

	protected internal override void StopHeartBeat() {
		lock (this) {
			try {
				base.StopHeartBeat();
			}
			finally {
				// No need to cancel since this is the same reference as the superclass heartbeat future
				if (clientHeartbeat != null) {
					clientHeartbeat = null;
				}
			}
		}
	}

	protected internal override bool SendHeartBeat() {
		if (clientHeartbeat == null) {
			return base.SendHeartBeat();
		}
		Session session = GetSession();
		if (session.GetKexState() != KexState.DONE) {
			// During KEX, global requests are delayed until after the key exchange is over. Don't count during KEX,
			// otherwise a slow KEX might cause us to kill the session prematurely.
			return false;
		}
		try {
			heartbeatCount.IncrementAndGet();
			bool withReply = heartbeatMaxNoReply > 0;
			int outstanding = outstandingHeartbeats.IncrementAndGet();
			if (withReply && heartbeatMaxNoReply < outstanding) {
				throw new SshException("Got " + (outstanding - 1) + " heartbeat requests without reply");
			}
			Buffer buf = session.CreateBuffer(SshConstants.SSH_MSG_GLOBAL_REQUEST, heartbeatRequest.Length + Byte.SIZE);
			buf.PutString(heartbeatRequest);
			buf.PutBoolean(withReply);
			// Even if we want a reply, we don't wait.
			if (withReply) {
				GlobalRequestFuture future = session.Request(buf, heartbeatRequest, new GlobalRequestFuture.ReplyHandlerLambda((cmd, buffer) => {
					// We got something back. Don't care about success or failure. (In particular we may get here in
					// case the server responds SSH_MSG_UNIMPLEMENTED.)
					outstandingHeartbeats.Set(0);
				}));
				future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<GlobalRequestFuture>((a0_) => this.FutureDone(a0_)));
			}
			else {
				IoWriteFuture future = session.WritePacket(buf);
				future.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>((a0_) => this.FutureDone(a0_)));
			}
			return true;
		}
		catch (System.IO.IOException e) {
			session.ExceptionCaught(e);
			Warn("sendHeartBeat({}) failed ({}) to send heartbeat #{} request={}: {}", session, e.GetType().GetSimpleName(), heartbeatCount, heartbeatRequest, e.Message, e);
			return false;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsRuntime(e)) {
			session.ExceptionCaught(e);
			Warn("sendHeartBeat({}) failed ({}) to send heartbeat #{} request={}: {}", session, e.GetType().GetSimpleName(), heartbeatCount, heartbeatRequest, e.Message, e);
			return false;
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			session.ExceptionCaught(e);
			Warn("sendHeartBeat({}) failed ({}) to send heartbeat #{} request={}: {}", session, e.GetType().GetSimpleName(), heartbeatCount, heartbeatRequest, e.Message, e);
			return false;
		}
	}

	public override AgentForwardSupport GetAgentForwardSupport() {
		throw new System.InvalidOperationException("Server side operation");
	}

	public override X11ForwardSupport GetX11ForwardSupport() {
		throw new System.InvalidOperationException("Server side operation");
	}
}
