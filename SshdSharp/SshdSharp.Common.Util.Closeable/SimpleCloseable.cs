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
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class SimpleCloseable : IoBaseCloseable {
	protected internal readonly DefaultCloseFuture future;

	protected internal readonly AtomicBoolean closing;

	public SimpleCloseable(object id, object @lock) {
		future = new DefaultCloseFuture(id, @lock);
		closing = new AtomicBoolean(false);
	}

	public override bool IsClosed() {
		return future.IsClosed();
	}

	public override bool IsClosing() {
		return closing.Get();
	}

	public override void AddCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		future.AddListener(listener);
	}

	public override void RemoveCloseFutureListener(global::SshdSharp.Common.Future.SshFutureListener<CloseFuture> listener) {
		future.RemoveListener(listener);
	}

	public override CloseFuture Close(bool immediately) {
		if (closing.CompareAndSet(false, true)) {
			DoClose(immediately);
		}
		return future;
	}

	protected internal virtual void DoClose(bool immediately) {
		future.SetClosed();
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[" + future + "]";
	}
}
