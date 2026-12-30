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
using Closeable = SshdSharp.Common.Closeable;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class Builder : global::SshdSharp.Common.Util.ObjectBuilder<Closeable> {
	private readonly object @lock;

	private readonly List<Closeable> closeables = new ArrayList<Closeable>();

	public Builder(object @lock) {
		this.@lock = Objects.RequireNonNull<object>(@lock, "No lock");
	}

	internal sealed class SimpleCloseable_1 : SimpleCloseable {
		internal SimpleCloseable_1(Builder outer_, Runnable val_r, object base0_, object base1_) : base(base0_, base1_) {
			this.outer_ = outer_;
			this.val_r = val_r;
		}

		protected internal override void DoClose(bool immediately) {
			try {
				val_r.Run();
			}
			finally {
				base.DoClose(immediately);
			}
		}

		internal readonly Runnable val_r;

		internal readonly Builder outer_;
	}

	public Builder Run(object id, Runnable r) {
		return Close(new SimpleCloseable_1(this, r, id, @lock));
	}

	public Builder When<T>(global::SshdSharp.Common.Future.SshFuture<T> future) where T : global::SshdSharp.Common.Future.SshFuture<T> {
		if (future != null) {
			When<T>(future.GetId(), Collections.Singleton<global::SshdSharp.Common.Future.SshFuture<T>>(future));
		}
		return this;
	}

	public Builder When<T>(params global::SshdSharp.Common.Future.SshFuture<T>[] futures) where T : global::SshdSharp.Common.Future.SshFuture<T> {
		return When<T>(this.GetType().GetSimpleName(), Arrays.AsList<global::SshdSharp.Common.Future.SshFuture<T>>(futures));
	}

	public Builder When<T>(object id, Iterable<global::SshdSharp.Common.Future.SshFuture<T>> futures) where T : global::SshdSharp.Common.Future.SshFuture<T> {
		return Close(new FuturesCloseable<T>(id, @lock, futures));
	}

	public Builder Sequential(params Closeable[] closeables) {
		foreach (Closeable closeable in closeables) {
			Close(closeable);
		}
		return this;
	}

	public Builder Sequential(object id, Iterable<Closeable> closeables) {
		return Close(new SequentialCloseable(id, @lock, closeables));
	}

	public Builder Parallel(params Closeable[] closeables) {
		if (closeables.Length == 1) {
			Close(closeables[0]);
		}
		else if (closeables.Length > 0) {
			Parallel(this.GetType().GetSimpleName(), Arrays.AsList<Closeable>(closeables));
		}
		return this;
	}

	public Builder Parallel(object id, Iterable<Closeable> closeables) {
		return Close(new ParallelCloseable(id, @lock, closeables));
	}

	public Builder Close(Closeable c) {
		if (c != null) {
			closeables.Add(c);
		}
		return this;
	}

	public Closeable Build() {
		if (closeables.IsEmpty()) {
			return new SimpleCloseable(this.GetType().GetSimpleName(), @lock);
		}
		else if (closeables.Size() == 1) {
			return closeables.Get(0);
		}
		else {
			return new SequentialCloseable(this.GetType().GetSimpleName(), @lock, closeables);
		}
	}
}
