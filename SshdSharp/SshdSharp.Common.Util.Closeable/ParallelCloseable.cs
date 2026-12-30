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
namespace SshdSharp.Common.Util.Closeable;

using Sharpen;
using CloseFuture = SshdSharp.Common.Future.CloseFuture;
using Closeable = SshdSharp.Common.Closeable;

/*
 * Waits for a group of {@link Closeable}s to complete in any order, then signals the completion by setting the
 * &quot;parent&quot; future as closed
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class ParallelCloseable : SimpleCloseable {
	private readonly Iterable<Closeable> closeables;

	public ParallelCloseable(object id, object @lock, Iterable<Closeable> closeables) : base(id, @lock) {
		this.closeables = (closeables == null) ? Collections.EmptyList<Closeable>() : closeables;
	}

	protected internal override void DoClose(bool immediately) {
		AtomicInteger count = new AtomicInteger(1);
		bool traceEnabled = log.IsTraceEnabled();
		global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener = new global::SshdSharp.Common.Future.SshFutureListenerLambda<CloseFuture>((f) => {
			int pendingCount = count.DecrementAndGet();
			if (traceEnabled) {
				log.Trace("doClose({}) completed pending: {}", immediately, pendingCount);
			}
			if (pendingCount == 0) {
				future.SetClosed();
			}
		});
		foreach (Closeable c in closeables) {
			if (c == null) {
				continue;
			}
			int pendingCount = count.IncrementAndGet();
			if (traceEnabled) {
				log.Trace("doClose({}) pending closeables: {}", immediately, pendingCount);
			}
			c.Close(immediately).AddListener(listener);
		}
		/*
		 * Trigger the last "decrementAndGet" so that the future is marked as closed when last "operationComplete" is
		 * invoked (which could be this call...)
		 */
		listener.OperationComplete(null);
	}
}
