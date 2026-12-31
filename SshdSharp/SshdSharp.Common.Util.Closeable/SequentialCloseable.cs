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
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;
using ICloseable = SshdSharp.Common.ICloseable;

/// <summary>
/// Waits for a group of <see cref="ICloseable"/>s to complete in the given order, then signals the completion by setting the
/// &quot;parent&quot; future as closed
/// </summary>
public class SequentialCloseable : SimpleCloseable {
	private readonly Iterable<ICloseable> closeables;

	public SequentialCloseable(object id, object @lock, Iterable<ICloseable> closeables) : base(id, @lock) {
		this.closeables = (closeables == null) ? Collections.EmptyList<ICloseable>() : closeables;
	}

	internal sealed class SshFutureListener_1 : global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> {
		internal SshFutureListener_1(SequentialCloseable outer_, Iterator<ICloseable> val_iterator, bool val_immediately) {
			this.outer_ = outer_;
			this.val_iterator = val_iterator;
			this.val_immediately = val_immediately;
		}

		public void OperationComplete(ICloseFuture previousFuture) {
			bool traceEnabled = outer_.log.IsTraceEnabled();
			while (val_iterator.HasNext()) {
				ICloseable c = val_iterator.Next();
				if (c != null) {
					if (traceEnabled) {
						outer_.log.Trace("doClose({}) closing {} immediately={}", this, c, val_immediately);
					}
					ICloseFuture nextFuture = c.Close(val_immediately);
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

		internal readonly Iterator<ICloseable> val_iterator;

		internal readonly bool val_immediately;

		internal readonly SequentialCloseable outer_;
	}

	protected internal override void DoClose(bool immediately) {
		Iterator<ICloseable> iterator = closeables.Iterator();
		global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener = new SshFutureListener_1(this, iterator, immediately);
		listener.OperationComplete(null);
	}
}
