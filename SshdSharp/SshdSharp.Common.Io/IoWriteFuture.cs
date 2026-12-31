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
using HasException = SshdSharp.Common.Future.HasException;

public interface IoWriteFuture : HasException, global::SshdSharp.Common.Future.SshFuture<IoWriteFuture>, global::SshdSharp.Common.Future.VerifiableFuture<IoWriteFuture> {
	/// <summary><c>true</c> if the write operation is finished successfully.</summary>
	/// <value><c>true</c> if the write operation is finished successfully.</value>
	bool IsWritten { get; }

/// <summary>Waits until the future is done, and throws if it has failed.</summary>
public new System.Runtime.CompilerServices.TaskAwaiter<IoWriteFuture> GetAwaiter() => Sharpen.Awaiting.Of<IoWriteFuture, IoWriteFuture>(done => AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<IoWriteFuture>(done)), future => future.Verify());
}
