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
 * Represents an asynchronous operation which one can wait for its completion. <B>Note:</B> the only thing guaranteed is
 * that if {@code true} is returned from one of the {@code awaitXXX} methods then the operation has completed. However,
 * the <B>caller</B> has to determine whether it was a successful or failed completion.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface WaitableFuture {
	/*
	 * @return Some identifier useful as {@code toString()} value
	 */
	object Id { get; }

	/*
	 * Wait {@link Long#MAX_VALUE} msec. for the asynchronous operation to complete. The attached listeners will be
	 * notified when the operation is completed.
	 *
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await() {
		return Await(new CancelOption[0]);
	}

	/*
	 * Wait {@link Long#MAX_VALUE} msec. for the asynchronous operation to complete. The attached listeners will be
	 * notified when the operation is completed.
	 *
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await(params CancelOption[] options) {
		return Await(Long.MAX_VALUE, options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeout     The number of time units to wait
	 * @param  unit        The {@link TimeUnit} for waiting
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await(long timeout, TimeUnit unit) {
		return Await(timeout, unit, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeout     The number of time units to wait
	 * @param  unit        The {@link TimeUnit} for waiting
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await(long timeout, TimeUnit unit, params CancelOption[] options) {
		return Await(unit.ToMillis(timeout), options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeout     The maximum duration to wait, <code>null</code> to wait forever
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await(Duration timeout) {
		return Await(timeout, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeout     The maximum duration to wait, <code>null</code> to wait forever
	 * @param  options     Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if the
	 *                     future is not {@link Cancellable}.
	 * @return             {@code true} if the operation is completed.
	 * @throws IOException if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 * @see                #await(long, CancelOption[])
	 */
	bool Await(Duration timeout, params CancelOption[] options) {
		return timeout != null ? Await(timeout.ToMillis(), options) : Await(options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeoutMillis Wait time in milliseconds
	 * @return               {@code true} if the operation is completed.
	 * @throws IOException   if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 */
	bool Await(long timeoutMillis) {
		return Await(timeoutMillis, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout.
	 *
	 * @param  timeoutMillis Wait time in milliseconds
	 * @param  options       Optional {@link CancelOption}s defining the behavior on time-out or interrupt; ignored if
	 *                       the future is not {@link Cancellable}.
	 * @return               {@code true} if the operation is completed.
	 * @throws IOException   if failed - specifically {@link java.io.InterruptedIOException} if waiting was interrupted
	 */
	bool Await(long timeoutMillis, params CancelOption[] options);

	/*
	 * Wait {@link Long#MAX_VALUE} msec. for the asynchronous operation to complete uninterruptibly. The attached
	 * listeners will be notified when the operation is completed.
	 *
	 * @return {@code true} if the operation is completed.
	 * @see    #awaitUninterruptibly(long, CancelOption[])
	 */
	bool AwaitUninterruptibly() {
		return AwaitUninterruptibly(new CancelOption[0]);
	}

	/*
	 * Wait {@link Long#MAX_VALUE} msec. for the asynchronous operation to complete uninterruptibly. The attached
	 * listeners will be notified when the operation is completed.
	 *
	 * @param  options Optional {@link CancelOption}s defining the behavior on time-out; ignored if the future is not
	 *                 {@link Cancellable}.
	 * @return         {@code true} if the operation is completed.
	 * @see            #awaitUninterruptibly(long, CancelOption[])
	 */
	bool AwaitUninterruptibly(params CancelOption[] options) {
		return AwaitUninterruptibly(Long.MAX_VALUE, options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeout The number of time units to wait
	 * @param  unit    The {@link TimeUnit} for waiting
	 * @return         {@code true} if the operation is completed.
	 * @see            #awaitUninterruptibly(long, CancelOption[])
	 */
	bool AwaitUninterruptibly(long timeout, TimeUnit unit) {
		return AwaitUninterruptibly(timeout, unit, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeout The number of time units to wait
	 * @param  unit    The {@link TimeUnit} for waiting
	 * @param  options Optional {@link CancelOption}s defining the behavior on time-out; ignored if the future is not
	 *                 {@link Cancellable}.
	 * @return         {@code true} if the operation is completed.
	 * @see            #awaitUninterruptibly(long, CancelOption[])
	 */
	bool AwaitUninterruptibly(long timeout, TimeUnit unit, params CancelOption[] options) {
		return AwaitUninterruptibly(unit.ToMillis(timeout), options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeoutMillis Wait time, <code>null</code> to wait forever
	 * @return               {@code true} if the operation is finished.
	 */
	bool AwaitUninterruptibly(Duration timeoutMillis) {
		return AwaitUninterruptibly(timeoutMillis, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeoutMillis Wait time, <code>null</code> to wait forever
	 * @param  options       Optional {@link CancelOption}s defining the behavior on time-out; ignored if the future is
	 *                       not {@link Cancellable}.
	 * @return               {@code true} if the operation is finished.
	 */
	bool AwaitUninterruptibly(Duration timeoutMillis, params CancelOption[] options) {
		return timeoutMillis != null ? AwaitUninterruptibly(timeoutMillis.ToMillis(), options) : AwaitUninterruptibly(options);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeoutMillis Wait time in milliseconds
	 * @return               {@code true} if the operation is finished.
	 */
	bool AwaitUninterruptibly(long timeoutMillis) {
		return AwaitUninterruptibly(timeoutMillis, new CancelOption[0]);
	}

	/*
	 * Wait for the asynchronous operation to complete with the specified timeout uninterruptibly.
	 *
	 * @param  timeoutMillis Wait time in milliseconds
	 * @param  options       Optional {@link CancelOption}s defining the behavior on time-out; ignored if the future is
	 *                       not {@link Cancellable}.
	 * @return               {@code true} if the operation is finished.
	 */
	bool AwaitUninterruptibly(long timeoutMillis, params CancelOption[] options);

	/*
	 * @return {@code true} if the asynchronous operation is completed. <B>Note:</B> it is up to the <B>caller</B> to
	 *         determine whether it was a successful or failed completion.
	 */
	bool IsDone { get; }
}
