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
using CancelFuture = SshdSharp.Common.Future.CancelFuture;
using Cancellable = SshdSharp.Common.Future.Cancellable;
using WaitableFuture = SshdSharp.Common.Future.WaitableFuture;

/// <summary>
/// An <see cref="global::SshdSharp.Common.Future.SshFuture{T}"/> for asynchronous authentication requests.
/// </summary>
public interface AuthFuture : global::SshdSharp.Common.Future.SshFuture<AuthFuture>, global::SshdSharp.Common.Future.VerifiableFuture<AuthFuture>, Cancellable {
	/// <summary>
	/// <c>true</c> if the authentication operation is finished successfully. Note: calling this
	///         method while the operation is in progress returns <c>false</c>. Should check <see cref="WaitableFuture.IsDone"/> in order
	///         to ensure that the result is valid.
	/// </summary>
	/// <value>
	/// <c>true</c> if the authentication operation is finished successfully. Note: calling this
	///         method while the operation is in progress returns <c>false</c>. Should check <see cref="WaitableFuture.IsDone"/> in order
	///         to ensure that the result is valid.
	/// </value>
	bool IsSuccess { get; }

	/// <summary>
	/// <c>false</c> if the authentication operation failed. Note: the operation is considered
	///         failed if an exception is received instead of a success/fail response code or the operation is in
	///         progress. Should check <see cref="WaitableFuture.IsDone"/> in order to ensure that the result is valid.
	/// </summary>
	/// <value>
	/// <c>false</c> if the authentication operation failed. Note: the operation is considered
	///         failed if an exception is received instead of a success/fail response code or the operation is in
	///         progress. Should check <see cref="WaitableFuture.IsDone"/> in order to ensure that the result is valid.
	/// </value>
	bool IsFailure { get; }

	/// <summary>
	/// Notifies that the session has been authenticated. This method is invoked by SSHD internally. Please do not call
	/// this method directly.
	/// </summary>
	/// <param name="authed">Authentication success state</param>
	void SetAuthed(bool authed);

	/// <summary>Enables or disables cancellation of this <see cref="AuthFuture"/>.</summary>
	/// <param name="cancellable">whether this future is currently cancellable</param>
	/// <remarks>This is a framework method; do not call directly.</remarks>
	void SetCancellable(bool cancellable);

	/// <summary>Tells whether <see cref="Cancellable.Cancel"/> was called on this <see cref="AuthFuture"/>.</summary>
	/// <returns><c>true</c> if <see cref="Cancellable.Cancel"/> was called, <c>false</c> otherwise</returns>
	/// <remarks>
	/// This is different from <see cref="Cancellable.IsCanceled"/>. Canceling an on-going authentication may not be possible;
	/// <see cref="Cancellable.Cancel"/> is only a request to cancel the authentication. That request may not be honored and
	/// the <see cref="CancelFuture">CancelFuture</see> may actually be
	/// <see cref="CancelFuture.IsCanceled">isCanceled()</see> <c>== false</c>.
	/// <see cref="AuthFuture"/>.<see cref="Cancellable.IsCanceled"/> is then <c>false</c>, too.
	/// </remarks>
	bool WasCanceled();

/// <summary>Waits until the future is done, and throws if it has failed.</summary>
public new System.Runtime.CompilerServices.TaskAwaiter<AuthFuture> GetAwaiter() => Sharpen.Awaiting.Of<AuthFuture, AuthFuture>(done => AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<AuthFuture>(done)), future => future.Verify());
}
