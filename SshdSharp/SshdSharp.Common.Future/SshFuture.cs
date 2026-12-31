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
/// Represents the completion of an asynchronous SSH operation on a given object (it may be an SSH session or an SSH
/// channel). Can be listened for completion using a <see cref="ISshFutureListener{T}"/>.
/// </summary>
/// <typeparam name="T">Type of future</typeparam>
[Sharpen.JavaName("SshFuture")]
public interface ISshFuture<T> : IWaitableFuture where T : ISshFuture<T> {
	/// <summary>
	/// Adds an event <c>listener</c> which is notified when this future is completed. If the listener is added after
	/// the completion, the listener is directly notified.
	/// </summary>
	/// <param name="listener">The <see cref="ISshFutureListener{T}"/> instance to add</param>
	/// <returns>The future instance</returns>
	T AddListener(ISshFutureListener<T> listener);

	/// <summary>
	/// Removes an existing event <c>listener</c> so it won't be notified when the future is completed.
	/// </summary>
	/// <param name="listener">The <see cref="ISshFutureListener{T}"/> instance to remove</param>
	/// <returns>The future instance</returns>
	T RemoveListener(ISshFutureListener<T> listener);

	/// <summary>Waits until the future is done.</summary>
	public System.Runtime.CompilerServices.TaskAwaiter<T> GetAwaiter() => Sharpen.Awaiting.Of<T, T>(done => AddListener(new SshFutureListenerLambda<T>(done)), future => future);
}
