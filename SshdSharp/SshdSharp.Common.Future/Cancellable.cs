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

/// <summary>Some operation that can be cancelled.</summary>
/// <remarks>
/// Classes implementing this interface that support state listeners are expected to notify the listeners when
/// <see cref="ICancellable.Cancel"/> changes the state of the operation.
/// </remarks>
[Sharpen.JavaName("Cancellable")]
public interface ICancellable : IWithException {
	/// <summary>Attempts to cancel the operation.</summary>
	/// <returns>
	/// A <see cref="ICancelFuture"/> that can be used to wait for the cancellation to have been effected, or
	///         <c>null</c> if the future cannot be canceled or is already completed.
	/// </returns>
	ICancelFuture Cancel();

	/// <summary>Tells whether this operation was canceled.</summary>
	/// <value><c>true</c> if the operation was cancelled, <c>false</c> otherwise.</value>
	bool IsCanceled { get; }

	/// <summary>
	/// Retrieves the <see cref="ICancelFuture"/>, if <see cref="ICancellable.Cancel"/> had been called.
	/// </summary>
	/// <value>
	/// The <see cref="ICancelFuture"/> if the <see cref="ICancellable"/> has already been canceled, or <c>null</c> otherwise
	/// </value>
	ICancelFuture Cancellation { get; }
}
