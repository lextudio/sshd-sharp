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
 * Waits for a group of {@link Closeable}s to complete in the given order, then signals the completion by setting the
 * &quot;parent&quot; future as closed
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SequentialCloseable : SimpleCloseable {
	private readonly Iterable<Closeable> closeables;

	public SequentialCloseable(object id, object @lock, Iterable<Closeable> closeables) : base(id, @lock) {
		this.closeables = (closeables == null) ? Collections.EmptyList<Closeable>() : closeables;
	}

	internal sealed class SshFutureListener_1 : global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> {
		internal SshFutureListener_1(SequentialCloseable outer_, Iterator<Closeable> val_iterator, bool val_immediately) {
			this.outer_ = outer_;
			this.val_iterator = val_iterator;
			this.val_immediately = val_immediately;
		}

		public void OperationComplete(CloseFuture previousFuture) {
			bool traceEnabled = outer_.log.IsTraceEnabled();
			while (val_iterator.HasNext()) {
				Closeable c = val_iterator.Next();
				if (c != null) {
					if (traceEnabled) {
						outer_.log.Trace("doClose({}) closing {} immediately={}", this, c, val_immediately);
					}
					CloseFuture nextFuture = c.Close(val_immediately);
					nextFuture.AddListener(this);
					return;
				}
			}
			if (!val_iterator.HasNext()) {
				if (outer_.log.IsDebugEnabled()) {
					outer_.log.Debug("doClose({}) signal close complete immediately={}", this, val_immediately);
				}
				outer_.future.SetClosed();
			}
		}

		internal readonly Iterator<Closeable> val_iterator;

		internal readonly bool val_immediately;

		internal readonly SequentialCloseable outer_;
	}

	protected internal override void DoClose(bool immediately) {
		Iterator<Closeable> iterator = closeables.Iterator();
		global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener = new SshFutureListener_1(this, iterator, immediately);
		listener.OperationComplete(null);
	}
}
