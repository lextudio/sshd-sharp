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

[Sharpen.JavaName("KeyExchangeFuture")]
public interface IKeyExchangeFuture : ISshFuture<IKeyExchangeFuture>, IVerifiableFuture<IKeyExchangeFuture> {
	/// <summary>Returns the cause of the exchange failure.</summary>
	/// <value>
	/// <c>null</c> if the exchange operation is not finished yet, or if the connection attempt is successful
	///         (use <see cref="IWaitableFuture.IsDone"/> to distinguish between the two).
	/// </value>
	System.Exception Exception { get; }

	/// <summary>Waits until the future is done, and throws if it has failed.</summary>
	public new System.Runtime.CompilerServices.TaskAwaiter<IKeyExchangeFuture> GetAwaiter() => Sharpen.Awaiting.Of<IKeyExchangeFuture, IKeyExchangeFuture>(done => AddListener(new SshFutureListenerLambda<IKeyExchangeFuture>(done)), future => future.Verify());
}
