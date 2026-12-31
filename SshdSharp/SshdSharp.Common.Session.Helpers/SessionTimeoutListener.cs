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
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ISession = SshdSharp.Common.Session.ISession;
using ISessionListener = SshdSharp.Common.Session.ISessionListener;

/// <summary>
/// Task that iterates over all currently open <see cref="ISession"/>s and checks each of them for timeouts. If the
/// <see cref="AbstractSession"/> has timed out (either authentication or idle timeout), the session will be disconnected.
/// </summary>
/// <seealso cref="SessionHelper.CheckForTimeouts"/>
public class SessionTimeoutListener : AbstractLoggingBean, ISessionListener, Runnable {
	protected internal readonly Set<SessionHelper> sessions = new CopyOnWriteArraySet<SessionHelper>();

	public SessionTimeoutListener() {
	}

	public virtual void SessionCreated(ISession session) {
		if ((session is SessionHelper) && (GenericUtils.IsPositive(session.AuthTimeout) || GenericUtils.IsPositive(session.IdleTimeout))) {
			sessions.Add((SessionHelper)session);
			if (log.IsDebugEnabled()) {
				log.Debug("sessionCreated({}) tracking", session);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("sessionCreated({}) not tracked", session);
			}
		}
	}

	public virtual void SessionException(ISession session, System.Exception t) {
		Debug("sessionException({}) {}: {}", session, t.GetType().GetSimpleName(), t.Message, t);
		SessionClosed(session);
	}

	public virtual void SessionClosed(ISession s) {
		if (sessions.Remove(s)) {
			if (log.IsDebugEnabled()) {
				log.Debug("sessionClosed({}) un-tracked", s);
			}
		}
		else {
			if (log.IsTraceEnabled()) {
				log.Trace("sessionClosed({}) not tracked", s);
			}
		}
	}

	public virtual void Run() {
		foreach (SessionHelper session in sessions) {
			try {
				session.CheckForTimeouts();
			}
			catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
				Warn("run({}) {} while checking timeouts: {}", session, e.GetType().GetSimpleName(), e.Message, e);
			}
		}
	}
}
