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
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>
/// Wraps an <c>ExecutorService</c> as a <see cref="ICloseableExecutorService"/> and avoids calling its <c>shutdown</c>
/// methods when the wrapper is shut down
/// </summary>
public class NoCloseExecutor : ICloseableExecutorService {
	protected internal readonly ExecutorService executor;

	protected internal readonly ICloseFuture closeFuture;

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
		return IsClosed;
	}

	public virtual bool IsTerminated() {
		return IsClosed;
	}

	public virtual bool AwaitTermination(long timeout, TimeUnit unit) {
		try {
			return closeFuture.Await(timeout, unit);
		}
		catch (System.IO.IOException e) {
			throw (System.Threading.ThreadInterruptedException)(new System.Threading.ThreadInterruptedException()).InitCause(e);
		}
	}

	public virtual ICloseFuture Close(bool immediately) {
		closeFuture.SetClosed();
		return closeFuture;
	}

	public virtual void AddCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
		closeFuture.AddListener(listener);
	}

	public virtual void RemoveCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
		closeFuture.RemoveListener(listener);
	}

	public virtual bool IsClosed => closeFuture.IsClosed;

	public virtual bool IsClosing => IsClosed;
}
