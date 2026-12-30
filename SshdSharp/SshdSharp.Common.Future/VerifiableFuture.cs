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

/*
 * Represents an asynchronous operation whose successful result can be verified somehow. The contract guarantees that if
 * the {@code verifyXXX} method returns without an exception then the operation was completed <U>successfully</U>
 *
 * @param  <T> Type of verification result
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface VerifiableFuture<out T> {
	/*
	 * Wait {@link Long#MAX_VALUE} msec. and verify that the operation was successful
	 *
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify() {
		return Verify(Long.MAX_VALUE, new CancelOption[0]);
	}

	/*
	 * Wait {@link Long#MAX_VALUE} msec. and verify that the operation was successful
	 *
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify(params CancelOption[] options) {
		return Verify(Long.MAX_VALUE, options);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeout     The number of time units to wait
	 * @param  unit        The wait {@link TimeUnit}
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify(long timeout, TimeUnit unit) {
		return Verify(timeout, unit, new CancelOption[0]);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeout     The number of time units to wait
	 * @param  unit        The wait {@link TimeUnit}
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify(long timeout, TimeUnit unit, params CancelOption[] options) {
		return Verify(unit.ToMillis(timeout), options);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeout     The maximum duration to wait, <code>null</code> to wait forever
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify(Duration timeout) {
		return Verify(timeout, new CancelOption[0]);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeout     The maximum duration to wait, <code>null</code> to wait forever
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             The (same) future instance
	 * @throws IOException If failed to verify successfully on time
	 * @see                #verify(long, CancelOption[])
	 */
	T Verify(Duration timeout, params CancelOption[] options) {
		return timeout != null ? Verify(timeout.ToMillis(), options) : Verify(options);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeoutMillis Wait timeout in milliseconds
	 * @return               The (same) future instance
	 * @throws IOException   If failed to verify successfully on time
	 */
	T Verify(long timeoutMillis) {
		return Verify(timeoutMillis, new CancelOption[0]);
	}

	/*
	 * Wait and verify that the operation was successful
	 *
	 * @param  timeoutMillis Wait timeout in milliseconds
	 * @param  options       Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if
	 *                       the future is not {@link Cancellable}.
	 * @return               The (same) future instance
	 * @throws IOException   If failed to verify successfully on time
	 */
	T Verify(long timeoutMillis, params CancelOption[] options);
}

public sealed class VerifiableFutureLambda<T>(System.Func<long, CancelOption[], T> body) : VerifiableFuture<T> {
	public T Verify(long a0, CancelOption[] a1) {
		return body(a0, a1);
	}
}
