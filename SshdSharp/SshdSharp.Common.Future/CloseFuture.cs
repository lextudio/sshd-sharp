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

/// <summary>An <see cref="ISshFuture{T}"/> for asynchronous close requests.</summary>
[Sharpen.JavaName("CloseFuture")]
public interface ICloseFuture : ISshFuture<ICloseFuture> {
	/// <summary><c>true</c> if the close request is finished and the target is closed.</summary>
	/// <value><c>true</c> if the close request is finished and the target is closed.</value>
	bool IsClosed { get; }

	/// <summary>
	/// Marks this future as closed and notifies all threads waiting for this future. This method is invoked by SSHD
	/// internally. Please do not call this method directly.
	/// </summary>
	void SetClosed();
}
