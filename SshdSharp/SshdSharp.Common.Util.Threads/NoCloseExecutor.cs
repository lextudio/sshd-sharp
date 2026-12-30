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
namespace SshdSharp.Common.Util.Threads;

using Sharpen;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/*
 * Wraps an {@link ExecutorService} as a {@link CloseableExecutorService} and avoids calling its {@code shutdown}
 * methods when the wrapper is shut down
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class NoCloseExecutor : CloseableExecutorService {
	protected internal readonly ExecutorService executor;

	protected internal readonly CloseFuture closeFuture;

	public NoCloseExecutor(ExecutorService executor) {
		this.executor = executor;
		closeFuture = new DefaultCloseFuture(null, null);
	}

	public virtual Future<T> Submit<T>(Callable<T> task) {
		ValidateUtils.CheckState(!IsShutdown(), "Executor has been shut down");
		return executor.Submit<T>(task);
	}

	public virtual Future<T> Submit<T>(Runnable task, T result) {
		ValidateUtils.CheckState(!IsShutdown(), "Executor has been shut down");
		return executor.Submit<T>(task, result);
	}

	public virtual Future<object> Submit(Runnable task) {
		ValidateUtils.CheckState(!IsShutdown(), "Executor has been shut down");
		return executor.Submit(task);
	}

	public virtual List<Future<T>> InvokeAll<T, T0_>(Collection<T0_> tasks) where T0_ : class, Callable<T> {
		throw new System.NotSupportedException();
	}

	public virtual List<Future<T>> InvokeAll<T, T0_>(Collection<T0_> tasks, long timeout, TimeUnit unit) where T0_ : class, Callable<T> {
		throw new System.NotSupportedException();
	}

	public virtual T InvokeAny<T, T0_>(Collection<T0_> tasks) where T0_ : class, Callable<T> {
		throw new System.NotSupportedException();
	}

	public virtual T InvokeAny<T, T0_>(Collection<T0_> tasks, long timeout, TimeUnit unit) where T0_ : class, Callable<T> {
		throw new System.NotSupportedException();
	}

	public virtual void Execute(Runnable command) {
		ValidateUtils.CheckState(!IsShutdown(), "Executor has been shut down");
		executor.Execute(command);
	}

	public virtual void Shutdown() {
		Close(true);
	}

	public virtual List<Runnable> ShutdownNow() {
		Close(true);
		return Collections.EmptyList<Runnable>();
	}

	public virtual bool IsShutdown() {
		return IsClosed();
	}

	public virtual bool IsTerminated() {
		return IsClosed();
	}

	public virtual bool AwaitTermination(long timeout, TimeUnit unit) {
		try {
			return closeFuture.Await(timeout, unit);
		}
		catch (System.IO.IOException e) {
			throw (System.Threading.ThreadInterruptedException)(new System.Threading.ThreadInterruptedException()).InitCause(e);
		}
	}

	public virtual CloseFuture Close(bool immediately) {
		closeFuture.SetClosed();
		return closeFuture;
	}

	public virtual void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		closeFuture.AddListener(listener);
	}

	public virtual void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		closeFuture.RemoveListener(listener);
	}

	public virtual bool IsClosed() {
		return closeFuture.IsClosed();
	}

	public virtual bool IsClosing() {
		return IsClosed();
	}
}
