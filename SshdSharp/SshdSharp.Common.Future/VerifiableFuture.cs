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
/// Represents an asynchronous operation whose successful result can be verified somehow. The contract guarantees that if
/// the <c>verifyXXX</c> method returns without an exception then the operation was completed successfully
/// </summary>
/// <typeparam name="T">Type of verification result</typeparam>
[Sharpen.JavaName("VerifiableFuture")]
public interface IVerifiableFuture<out T> {
	/// <summary>Wait <c>Long.MAX_VALUE</c> msec. and verify that the operation was successful</summary>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify() {
		return Verify(Long.MAX_VALUE, new CancelOption[0]);
	}

	/// <summary>Wait <c>Long.MAX_VALUE</c> msec. and verify that the operation was successful</summary>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify(params CancelOption[] options) {
		return Verify(Long.MAX_VALUE, options);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The wait <c>TimeUnit</c></param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify(long timeout, TimeUnit unit) {
		return Verify(timeout, unit, new CancelOption[0]);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeout">The number of time units to wait</param>
	/// <param name="unit">The wait <c>TimeUnit</c></param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify(long timeout, TimeUnit unit, params CancelOption[] options) {
		return Verify(unit.ToMillis(timeout), options);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeout">The maximum duration to wait, <c>null</c> to wait forever</param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify(Duration timeout) {
		return Verify(timeout, new CancelOption[0]);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeout">The maximum duration to wait, <c>null</c> to wait forever</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if the
	///                     future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	/// <seealso cref="IVerifiableFuture{T}.Verify"/>
	T Verify(Duration timeout, params CancelOption[] options) {
		return timeout != null ? Verify(timeout.ToMillis(), options) : Verify(options);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeoutMillis">Wait timeout in milliseconds</param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	T Verify(long timeoutMillis) {
		return Verify(timeoutMillis, new CancelOption[0]);
	}

	/// <summary>Wait and verify that the operation was successful</summary>
	/// <param name="timeoutMillis">Wait timeout in milliseconds</param>
	/// <param name="options">
	/// Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt; ignored if
	///                       the future is not <see cref="ICancellable"/>.
	/// </param>
	/// <returns>The (same) future instance</returns>
	/// <exception cref="System.IO.IOException">If failed to verify successfully on time</exception>
	T Verify(long timeoutMillis, params CancelOption[] options);
}

public sealed class VerifiableFutureLambda<T>(System.Func<long, CancelOption[], T> body) : IVerifiableFuture<T> {
	public T Verify(long a0, CancelOption[] a1) {
		return body(a0, a1);
	}
}
