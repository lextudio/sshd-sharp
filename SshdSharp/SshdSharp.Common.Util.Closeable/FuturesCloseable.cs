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
using SshException = SshdSharp.Common.SshException;

/*
 * @param  <T> Type of future
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class FuturesCloseable<T> : SimpleCloseable where T : global::SshdSharp.Common.Future.SshFuture<T> {
	internal readonly Iterable<global::SshdSharp.Common.Future.SshFuture<T>> futures;

	public FuturesCloseable(object id, object @lock, Iterable<global::SshdSharp.Common.Future.SshFuture<T>> futures) : base(id, @lock) {
		this.futures = (futures == null) ? Collections.EmptyList<global::SshdSharp.Common.Future.SshFuture<T>>() : futures;
	}

	protected internal override void DoClose(bool immediately) {
		if (immediately) {
			foreach (global::SshdSharp.Common.Future.SshFuture<T> f in futures) {
				if (f is global::SshdSharp.Common.Future.DefaultSshFuture<T>) {
					((global::SshdSharp.Common.Future.DefaultSshFuture<T>)(object)f).SetValue(new SshException("Closed"));
				}
			}
			future.SetClosed();
		}
		else {
			AtomicInteger count = new AtomicInteger(1);
			bool traceEnabled = log.IsTraceEnabled();
			global::SshdSharp.Common.Future.SshFutureListener<T> listener = new global::SshdSharp.Common.Future.SshFutureListenerLambda<T>((f) => {
				int pendingCount = count.DecrementAndGet();
				if (traceEnabled) {
					log.Trace("doClose({}) complete pending: {}", immediately, pendingCount);
				}
				if (pendingCount == 0) {
					future.SetClosed();
				}
			});
			foreach (global::SshdSharp.Common.Future.SshFuture<T> f in futures) {
				if (f != null) {
					int pendingCount = count.IncrementAndGet();
					if (traceEnabled) {
						log.Trace("doClose({}) future pending: {}", immediately, pendingCount);
					}
					f.AddListener(listener);
				}
			}
			listener.OperationComplete(default);
		}
	}
}
