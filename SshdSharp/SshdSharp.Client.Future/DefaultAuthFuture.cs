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
using ICancelFuture = SshdSharp.Common.Future.ICancelFuture;
using SshException = SshdSharp.Common.SshException;

/// <summary>A default implementation of <see cref="IAuthFuture"/>.</summary>
public class DefaultAuthFuture : global::SshdSharp.Common.Future.DefaultCancellableSshFuture<IAuthFuture>, IAuthFuture {
	private readonly ICancelFuture cancellation;

	private AtomicBoolean cancellable = new AtomicBoolean(true);

	public DefaultAuthFuture(object id, object @lock) : base(id, @lock) {
		cancellation = CreateCancellation();
		AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IAuthFuture>((self) => {
			if (IsDone) {
				object value = Value;
				if (!(value is ICancelFuture)) {
					cancellation.SetNotCanceled();
				}
			}
		}));
	}

	public override IAuthFuture Verify(long timeoutMillis, params CancelOption[] options) {
		bool? result = VerifyResult<bool?>(typeof(bool), timeoutMillis, options);
		if (!result.Value) {
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((a0_) => new SshException(a0_)), "Authentication failed while waiting %d msec.", timeoutMillis);
		}
		return this;
	}

	public virtual bool IsSuccess {
		get {
			object v = Value;
			return (v is bool) && ((bool?)v).Value;
		}
	}

	public virtual bool IsFailure {
		get {
			object v = Value;
			if (v is bool) {
				return !((bool?)v).Value;
			}
			else {
				return true;
			}
		}
	}

	public virtual void SetAuthed(bool authed) {
		Value = authed;
	}

	// Authentication is not always cancellable. It's an exchange of multiple requests and replies. Per
	// RFC 4254 https://www.rfc-editor.org/rfc/rfc4252#section-5.1, "A client MUST NOT send a subsequent
	// request if it has not received a response from the server for a previous request." This implies
	// that an authentication is only cancellable if we're not potentially expecting an SSH_MSG_USERAUTH_SUCCESS,
	// and cancellation can take only effect once we have received an outstanding intermediate reply.
	/// <summary>
	/// Note that returned <see cref="ICancelFuture"/> may also be fulfilled unsuccessfully (i.e., (<see cref="global::SshdSharp.Common.Future.DefaultSshFuture{T}.IsDone"/>
	/// <c>&amp;&amp; !</c><see cref="global::SshdSharp.Common.Future.DefaultCancellableSshFuture{T}.IsCanceled"/><c>) == true</c>.
	/// </summary>
	/// <returns>
	/// A <see cref="ICancelFuture"/> that can be used to wait until the cancellation has been effected or the
	///         <see cref="IAuthFuture"/> has been fulfilled; never <c>null</c>.
	/// </returns>
	public override ICancelFuture Cancel() {
		cancellation.BackTrace = new CancellationException("Programmatically canceled");
		if (cancellable.Get()) {
			Value = cancellation;
		}
		return cancellation;
	}

	public override ICancelFuture Cancellation => WasCanceled() ? cancellation : null;

	public virtual bool WasCanceled() {
		return cancellation.BackTrace != null;
	}

	public virtual void SetCancellable(bool cancellable) {
		this.cancellable.Set(cancellable);
		if (WasCanceled() && this.cancellable.Get()) {
			Value = cancellation;
		}
	}
}
