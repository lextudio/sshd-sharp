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
using IClientSession = SshdSharp.Client.Session.IClientSession;
using IIoSession = SshdSharp.Common.Io.IIoSession;
using RuntimeSshException = SshdSharp.Common.RuntimeSshException;

/// <summary>A default implementation of <see cref="IConnectFuture"/>.</summary>
public class DefaultConnectFuture : global::SshdSharp.Common.Future.DefaultCancellableSshFuture<IConnectFuture>, IConnectFuture {
	public DefaultConnectFuture(object id, object @lock) : base(id, @lock) {
	}

	/// <summary>
	/// If no <see cref="CancelOption"/>s are given, this behaves as if <see cref="CancelOption.CancelOnTimeout"/> and
	/// <see cref="CancelOption.CancelOnInterrupt"/> were set.
	/// </summary>
	public override IConnectFuture Verify(long timeout, params CancelOption[] options) {
		CancelOption[] cancellation = options;
		if (GenericUtils.IsEmpty<CancelOption>(cancellation)) {
			cancellation = new CancelOption[] { CancelOption.CancelOnTimeout, CancelOption.CancelOnInterrupt };
		}
		long startTime = JavaSystem.NanoTime();
		IClientSession session = VerifyResult<IClientSession>(typeof(IClientSession), timeout, cancellation);
		long endTime = JavaSystem.NanoTime();
		if (log.IsDebugEnabled()) {
			IIoSession ioSession = session.IoSession;
			log.Debug("Connected to {} after {} nanos", ioSession.RemoteAddress, endTime - startTime);
		}
		return this;
	}

	public virtual IClientSession Session {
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
			else if (v is IClientSession) {
				return (IClientSession)v;
			}
			else {
				return null;
			}
		}
	}

	public virtual bool IsConnected => Value is IClientSession;

	public virtual void SetSession(IClientSession session) {
		Objects.RequireNonNull<IClientSession>(session, "No client session provided");
		Value = session;
	}
}
