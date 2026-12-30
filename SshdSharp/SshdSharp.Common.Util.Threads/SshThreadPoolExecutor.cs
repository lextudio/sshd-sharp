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
using AbstractCloseable = SshdSharp.Common.Util.Closeable.AbstractCloseable;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SshThreadPoolExecutor : ThreadPoolExecutor, CloseableExecutorService {
	protected internal SshThreadPoolExecutor.DelegateCloseable closeable;

	protected internal class DelegateCloseable : AbstractCloseable {
		protected internal DelegateCloseable(SshThreadPoolExecutor outer_) {
			this.outer_ = outer_;
		}

		protected internal override CloseFuture DoCloseGracefully() {
			outer_.Shutdown();
			return closeFuture;
		}

		protected internal override void DoCloseImmediately() {
			outer_.ShutdownNow();
			base.DoCloseImmediately();
		}

		protected internal virtual void SetClosed() {
			closeFuture.SetClosed();
		}

		internal readonly SshThreadPoolExecutor outer_;
	}

	public SshThreadPoolExecutor(int corePoolSize, int maximumPoolSize, long keepAliveTime, TimeUnit unit, BlockingQueue<Runnable> workQueue) : base(corePoolSize, maximumPoolSize, keepAliveTime, unit, workQueue) {
		Init_();
	}

	public SshThreadPoolExecutor(int corePoolSize, int maximumPoolSize, long keepAliveTime, TimeUnit unit, BlockingQueue<Runnable> workQueue, ThreadFactory threadFactory) : base(corePoolSize, maximumPoolSize, keepAliveTime, unit, workQueue, threadFactory) {
		Init_();
	}

	public SshThreadPoolExecutor(int corePoolSize, int maximumPoolSize, long keepAliveTime, TimeUnit unit, BlockingQueue<Runnable> workQueue, RejectedExecutionHandler handler) : base(corePoolSize, maximumPoolSize, keepAliveTime, unit, workQueue, handler) {
		Init_();
	}

	public SshThreadPoolExecutor(int corePoolSize, int maximumPoolSize, long keepAliveTime, TimeUnit unit, BlockingQueue<Runnable> workQueue, ThreadFactory threadFactory, RejectedExecutionHandler handler) : base(corePoolSize, maximumPoolSize, keepAliveTime, unit, workQueue, threadFactory, handler) {
		Init_();
	}

	protected override void Terminated() {
		closeable.DoCloseImmediately();
	}

	public override void Shutdown() {
		base.Shutdown();
	}

	public override List<Runnable> ShutdownNow() {
		return base.ShutdownNow();
	}

	public override bool IsShutdown() {
		return base.IsShutdown();
	}

	public override bool IsTerminating() {
		return base.IsTerminating();
	}

	public override bool IsTerminated() {
		return base.IsTerminated();
	}

	public override bool AwaitTermination(long timeout, TimeUnit unit) {
		return base.AwaitTermination(timeout, unit);
	}

	public virtual CloseFuture Close(bool immediately) {
		return closeable.Close(immediately);
	}

	public virtual void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		closeable.AddCloseFutureListener(listener);
	}

	public virtual void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		closeable.RemoveCloseFutureListener(listener);
	}

	public virtual bool IsClosed() {
		return closeable.IsClosed();
	}

	public virtual bool IsClosing() {
		return closeable.IsClosing();
	}

	private void Init_() {
		closeable = new SshThreadPoolExecutor.DelegateCloseable(this);
	}
}
