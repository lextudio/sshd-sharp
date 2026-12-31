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
using ICancellable = SshdSharp.Common.Future.ICancellable;

/// <summary>
/// An <see cref="global::SshdSharp.Common.Future.ISshFuture{T}"/> for asynchronous channel opening requests.
/// </summary>
[Sharpen.JavaName("OpenFuture")]
public interface IOpenFuture : global::SshdSharp.Common.Future.ISshFuture<IOpenFuture>, global::SshdSharp.Common.Future.IVerifiableFuture<IOpenFuture>, ICancellable {
	/// <summary><c>true</c> if the connect operation is finished successfully.</summary>
	/// <value><c>true</c> if the connect operation is finished successfully.</value>
	bool IsOpened { get; }

	/// <summary>
	/// Sets the newly connected session and notifies all threads waiting for this future. This method is invoked by SSHD
	/// internally. Please do not call this method directly.
	/// </summary>
	void SetOpened();

	/// <summary>Waits until the future is done, and throws if it has failed.</summary>
	public new System.Runtime.CompilerServices.TaskAwaiter<IOpenFuture> GetAwaiter() => Sharpen.Awaiting.Of<IOpenFuture, IOpenFuture>(done => AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IOpenFuture>(done)), future => future.Verify());
}
