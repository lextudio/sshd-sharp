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
namespace SshdSharp.Client.Future;

using Sharpen;
using CancelOption = SshdSharp.Common.Future.CancelOption;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using IoSession = SshdSharp.Common.Io.IoSession;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;

/*
 * A default implementation of {@link ConnectFuture}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultConnectFuture : global::SshdSharp.Common.Future.DefaultCancellableSshFuture<ConnectFuture>, ConnectFuture {
	public DefaultConnectFuture(object id, object @lock) : base(id, @lock) {
	}

	/*
	 * {@inheritDoc}
	 * <p>
	 * If no {@link CancelOption}s are given, this behaves as if {@link CancelOption#CANCEL_ON_TIMEOUT} and
	 * {@link CancelOption#CANCEL_ON_INTERRUPT} were set.
	 * </p>
	 */
	public override ConnectFuture Verify(long timeout, params CancelOption[] options) {
		CancelOption[] cancellation = options;
		if (GenericUtils.IsEmpty<CancelOption>(cancellation)) {
			cancellation = new CancelOption[] { CancelOption.CANCEL_ON_TIMEOUT, CancelOption.CANCEL_ON_INTERRUPT };
		}
		long startTime = JavaSystem.NanoTime();
		global::SshdSharp.Client.Session.ClientSession session = VerifyResult<global::SshdSharp.Client.Session.ClientSession>(typeof(global::SshdSharp.Client.Session.ClientSession), timeout, cancellation);
		long endTime = JavaSystem.NanoTime();
		if (log.IsDebugEnabled()) {
			IoSession ioSession = session.IoSession;
			log.Debug("Connected to {} after {} nanos", ioSession.RemoteAddress, endTime - startTime);
		}
		return this;
	}

	public virtual global::SshdSharp.Client.Session.ClientSession Session {
		get {
			object v = Value;
			if (Sharpen.Throwables.IsRuntime(v)) {
				throw (System.Exception)v;
			}
			else if (Sharpen.Throwables.IsError(v)) {
				throw (System.Exception)v;
			}
			else if (v is System.Exception) {
				throw new RuntimeSshException("Failed to get the session.", (System.Exception)v);
			}
			else if (v is global::SshdSharp.Client.Session.ClientSession) {
				return (global::SshdSharp.Client.Session.ClientSession)v;
			}
			else {
				return null;
			}
		}
	}

	public virtual bool IsConnected => Value is global::SshdSharp.Client.Session.ClientSession;

	public virtual void SetSession(global::SshdSharp.Client.Session.ClientSession session) {
		Objects.RequireNonNull<global::SshdSharp.Client.Session.ClientSession>(session, "No client session provided");
		Value = session;
	}
}
