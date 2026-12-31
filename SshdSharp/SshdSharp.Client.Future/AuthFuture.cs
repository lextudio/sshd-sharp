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
using Cancellable = SshdSharp.Common.Future.Cancellable;

/*
 * An {@link SshFuture} for asynchronous authentication requests.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public interface AuthFuture : global::SshdSharp.Common.Future.SshFuture<AuthFuture>, global::SshdSharp.Common.Future.VerifiableFuture<AuthFuture>, Cancellable {
	/*
	 * @return <code>true</code> if the authentication operation is finished successfully. <B>Note:</B> calling this
	 *         method while the operation is in progress returns {@code false}. Should check {@link #isDone()} in order
	 *         to ensure that the result is valid.
	 */
	bool IsSuccess { get; }

	/*
	 * @return <code>false</code> if the authentication operation failed. <B>Note:</B> the operation is considered
	 *         failed if an exception is received instead of a success/fail response code or the operation is in
	 *         progress. Should check {@link #isDone()} in order to ensure that the result is valid.
	 */
	bool IsFailure { get; }

	/*
	 * Notifies that the session has been authenticated. This method is invoked by SSHD internally. Please do not call
	 * this method directly.
	 *
	 * @param authed Authentication success state
	 */
	void SetAuthed(bool authed);

	/*
	 * Enables or disables cancellation of this {@link AuthFuture}.
	 * <p>
	 * This is a framework method; do not call directly.
	 * </p>
	 *
	 * @param cancellable whether this future is currently cancellable
	 */
	void SetCancellable(bool cancellable);

	/*
	 * Tells whether {@link #cancel()} was called on this {@link AuthFuture}.
	 * <p>
	 * This is different from {@link #isCanceled()}. Canceling an on-going authentication may not be possible;
	 * {@link #cancel()} is only a <em>request</em> to cancel the authentication. That request may not be honored and
	 * the {@link org.apache.sshd.common.future.CancelFuture CancelFuture} may actually be
	 * {@link org.apache.sshd.common.future.CancelFuture#isCanceled() isCanceled()} {@code == false}.
	 * {@link AuthFuture}.{@link #isCanceled()} is then {@code false}, too.
	 * </p>
	 *
	 * @return {@code true} if {@link #cancel()} was called, {@code false} otherwise
	 */
	bool WasCanceled();
}
