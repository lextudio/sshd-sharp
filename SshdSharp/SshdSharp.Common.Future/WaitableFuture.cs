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
/// Represents an asynchronous operation which one can wait for its completion. Note: the only thing guaranteed is
/// that if <c>true</c> is returned from one of the <c>awaitXXX</c> methods then the operation has completed. However,
/// the caller has to determine whether it was a successful or failed completion.
/// </summary>
[Sharpen.JavaName("WaitableFuture")]
public interface IWaitableFuture {
	/// <summary>Some identifier useful as <c>toString()</c> value</summary>
	/// <value>Some identifier useful as <c>toString()</c> value</value>
	object Id { get; }

	/// <summary>
	/// Wait <c>Long.MAX_VALUE</c> msec. for the asynchronous operation to complete. The attached listeners will be
	/// notified when the operation is completed.
	/// </summary>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await() {
		return Await(new CancelOption[0]);
	}

	/// <summary>
	/// Wait <c>Long.MAX_VALUE</c> msec. for the asynchronous operation to complete. The attached listeners will be
	/// notified when the operation is completed.
	/// </summary>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await(params CancelOption[] options) {
		return Await(Long.MAX_VALUE, options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The <c>TimeUnit</c> for waiting</param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await(long timeout, TimeUnit unit) {
		return Await(timeout, unit, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The <c>TimeUnit</c> for waiting</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await(long timeout, TimeUnit unit, params CancelOption[] options) {
		return Await(unit.ToMillis(timeout), options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeout">The maximum duration to wait, <c>null</c> to wait forever</param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await(Duration timeout) {
		return Await(timeout, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeout">The maximum duration to wait, <c>null</c> to wait forever</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	/// <seealso cref="IWaitableFuture.Await"/>
	bool Await(Duration timeout, params CancelOption[] options) {
		return timeout != null ? Await(timeout.ToMillis(), options) : Await(options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeoutMillis">Wait time in milliseconds</param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	bool Await(long timeoutMillis) {
		return Await(timeoutMillis, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout.</summary>
	/// <param name="timeoutMillis">Wait time in milliseconds</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if
	///                       the future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <exception cref="System.IO.IOException">if failed - specifically <c>java.io.InterruptedIOException</c> if waiting was interrupted</exception>
	bool Await(long timeoutMillis, params CancelOption[] options);

	/// <summary>
	/// Wait <c>Long.MAX_VALUE</c> msec. for the asynchronous operation to complete uninterruptibly. The attached
	/// listeners will be notified when the operation is completed.
	/// </summary>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <seealso cref="IWaitableFuture.AwaitUninterruptibly"/>
	bool AwaitUninterruptibly() {
		return AwaitUninterruptibly(new CancelOption[0]);
	}

	/// <summary>
	/// Wait <c>Long.MAX_VALUE</c> msec. for the asynchronous operation to complete uninterruptibly. The attached
	/// listeners will be notified when the operation is completed.
	/// </summary>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out; ignored if the future is not
	///                 <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <seealso cref="IWaitableFuture.AwaitUninterruptibly"/>
	bool AwaitUninterruptibly(params CancelOption[] options) {
		return AwaitUninterruptibly(Long.MAX_VALUE, options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The <c>TimeUnit</c> for waiting</param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <seealso cref="IWaitableFuture.AwaitUninterruptibly"/>
	bool AwaitUninterruptibly(long timeout, TimeUnit unit) {
		return AwaitUninterruptibly(timeout, unit, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The <c>TimeUnit</c> for waiting</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out; ignored if the future is not
	///                 <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is completed.</returns>
	/// <seealso cref="IWaitableFuture.AwaitUninterruptibly"/>
	bool AwaitUninterruptibly(long timeout, TimeUnit unit, params CancelOption[] options) {
		return AwaitUninterruptibly(unit.ToMillis(timeout), options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeoutMillis">Wait time, <c>null</c> to wait forever</param>
	/// <returns><c>true</c> if the operation is finished.</returns>
	bool AwaitUninterruptibly(Duration timeoutMillis) {
		return AwaitUninterruptibly(timeoutMillis, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeoutMillis">Wait time, <c>null</c> to wait forever</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out; ignored if the future is
	///                       not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is finished.</returns>
	bool AwaitUninterruptibly(Duration timeoutMillis, params CancelOption[] options) {
		return timeoutMillis != null ? AwaitUninterruptibly(timeoutMillis.ToMillis(), options) : AwaitUninterruptibly(options);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeoutMillis">Wait time in milliseconds</param>
	/// <returns><c>true</c> if the operation is finished.</returns>
	bool AwaitUninterruptibly(long timeoutMillis) {
		return AwaitUninterruptibly(timeoutMillis, new CancelOption[0]);
	}

	/// <summary>Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.</summary>
	/// <param name="timeoutMillis">Wait time in milliseconds</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out; ignored if the future is
	///                       not <see cref="ICancellable"/>.
	/// </param>
	/// <returns><c>true</c> if the operation is finished.</returns>
	bool AwaitUninterruptibly(long timeoutMillis, params CancelOption[] options);

	/// <summary>
	/// <c>true</c> if the asynchronous operation is completed. Note: it is up to the caller to
	///         determine whether it was a successful or failed completion.
	/// </summary>
	/// <value>
	/// <c>true</c> if the asynchronous operation is completed. Note: it is up to the caller to
	///         determine whether it was a successful or failed completion.
	/// </value>
	bool IsDone { get; }
}
