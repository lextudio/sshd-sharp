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
namespace SshdSharp.Common.Io;

using Sharpen;
using IWaitableFuture = SshdSharp.Common.Future.IWaitableFuture;

[Sharpen.JavaName("IoReadFuture")]
public interface IIoReadFuture : global::SshdSharp.Common.Future.ISshFuture<IIoReadFuture>, global::SshdSharp.Common.Future.IVerifiableFuture<IIoReadFuture> {
	/// <summary>Retrieves the buffer data was read into.</summary>
	/// <value>the buffer, <c>null</c> if <see cref="IWaitableFuture.IsDone"/> <c>== false</c></value>
	global::SshdSharp.Common.Util.Buffer.Buffer Buffer { get; }

	/// <summary>Retrieves the number of bytes read.</summary>
	/// <value>
	/// The number of bytes read, or -1 if the source of the read has been exhausted (is at EOF), or zero if the
	///         read is not done yet (<see cref="IWaitableFuture.IsDone"/> <c>== false</c>)
	/// </value>
	int Read { get; }

	/// <summary>
	/// Returns the cause of the read failure. An <see cref="System.IO.EndOfStreamException"/> indicates that nothing was read because
	/// the source of the read is exhausted.
	/// </summary>
	/// <value>
	/// <c>null</c> if the read operation is not finished yet, or if the read attempt is successful (use
	///         <see cref="IWaitableFuture.IsDone"/> to distinguish between the two).
	/// </value>
	System.Exception Exception { get; }

	/// <summary>Waits until the future is done, and throws if it has failed.</summary>
	public new System.Runtime.CompilerServices.TaskAwaiter<IIoReadFuture> GetAwaiter() => Sharpen.Awaiting.Of<IIoReadFuture, IIoReadFuture>(done => AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IIoReadFuture>(done)), future => future.Verify());
}
