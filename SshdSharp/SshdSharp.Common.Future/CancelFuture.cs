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
namespace SshdSharp.Common.Future;

using Sharpen;

/// <summary>
/// Cancellations may not always be effective immediately. While a cancelled <see cref="ICancellable"/> future is considered
/// canceled immediately, it may take some time until the underlying asynchronous operation is really canceled. A
/// cancellation through <see cref="ICancellable.Cancel"/> returns a <c>CancelFuture</c> that can be used to wait for the
/// cancellation to have been effected.
/// </summary>
/// <seealso cref="ICancellable"/>
/// <remarks>A <c>CancelFuture</c> is not cancellable itself.</remarks>
[Sharpen.JavaName("CancelFuture")]
public interface ICancelFuture : ISshFuture<ICancelFuture>, IVerifiableFuture<bool?> {
	/// <summary>Obtains an exception describing the stack trace of where the cancellation was initiated.</summary>
	/// <value>a <c>CancellationException</c></value>
	CancellationException BackTrace { get; set; }

	/// <summary>
	/// Tells whether the cancellation has been effected. (<see cref="IWaitableFuture.IsDone"/> <c>&amp;&amp; !isCanceled()</c>) means the
	/// cancellation was not effected. In that case check the original operation for a success or failure value.
	/// </summary>
	/// <value><c>true</c> if the cancellation was done; <c>false</c> otherwise</value>
	bool IsCanceled { get; }

	/// <summary>Marks this <see cref="ICancelFuture"/> as the cancellation having been effected.</summary>
	/// <remarks>This is a framework-internal method.</remarks>
	void SetCanceled();

	/// <summary>Marks this <see cref="ICancelFuture"/> as the cancellation having been effected.</summary>
	/// <param name="error">optional <c>Throwable</c>, if non-<c>null</c>, it'll be attached to the backtrace.</param>
	/// <remarks>This is a framework-internal method.</remarks>
	void SetCanceled(System.Exception error);

	/// <summary>Completes this future with a value indicating that the cancellation was not done.</summary>
	void SetNotCanceled();

	/// <summary>Waits until the future is done, and throws if it has failed.</summary>
	public new System.Runtime.CompilerServices.TaskAwaiter<bool?> GetAwaiter() => Sharpen.Awaiting.Of<ICancelFuture, bool?>(done => AddListener(new SshFutureListenerLambda<ICancelFuture>(done)), future => future.Verify());
}
