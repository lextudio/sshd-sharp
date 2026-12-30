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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using IoHandler = SshdSharp.Common.Io.IoHandler;
using IoSession = SshdSharp.Common.Io.IoSession;
using Readable = SshdSharp.Common.Util.Readable;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * TODO Add javadoc
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSessionIoHandler : AbstractLoggingBean, IoHandler {
	protected internal AbstractSessionIoHandler() {
	}

	public virtual void SessionCreated(IoSession ioSession) {
		AbstractSession sshSession = ValidateUtils.CheckNotNull<AbstractSession>(CreateSession(ioSession), "No session created for %s", ioSession);
		// Now that the session was created, emit the "created" event and start it.
		sshSession.SignalSessionCreated(ioSession);
		// TODO (3.0) Starting the session here is still a bit early.
		// The IoSession is registered with the IoConnector later, which may still fail and close the session
		// right away. We'd need am IoHandler.sessionOpened() event that would get emitted after "created"
		// and after the IoSession is really fully operational. Or call *this* sessionCreated() method here
		// only then. (Would break the current IoConnectionTest.)
		//
		// Note that there's also a "session established" event sent to the session listener before the session
		// is fully initialized. (From AbstractSession().)
		sshSession.Start();
	}

	public virtual void SessionClosed(IoSession ioSession) {
		AbstractSession session = AbstractSession.GetSession(ioSession);
		session.Close(true);
	}

	public virtual void ExceptionCaught(IoSession ioSession, System.Exception cause) {
		AbstractSession session = AbstractSession.GetSession(ioSession, true);
		if (session != null) {
			session.ExceptionCaught(cause);
		}
		else {
			throw new MissingAttachedSessionException("No session available to signal caught exception=" + cause.GetType().GetSimpleName(), cause);
		}
	}

	public virtual void MessageReceived(IoSession ioSession, Readable message) {
		AbstractSession session = AbstractSession.GetSession(ioSession);
		try {
			session.MessageReceived(message);
		}
		catch (System.Exception e) when (Sharpen.Throwables.IsError(e)) {
			if (log.IsDebugEnabled()) {
				log.Debug("messageReceived({}) failed {} to handle message: {}", ioSession, e.GetType().GetSimpleName(), e.Message, e);
			}
			throw new RuntimeSshException(e);
		}
	}

	protected internal abstract AbstractSession CreateSession(IoSession ioSession);
}
