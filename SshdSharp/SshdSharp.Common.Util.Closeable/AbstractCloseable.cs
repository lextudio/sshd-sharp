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
using DefaultCloseFuture = SshdSharp.Common.Future.DefaultCloseFuture;
using ICloseFuture = SshdSharp.Common.Future.ICloseFuture;

/// <summary>Provides some default implementations for managing channel/connection open/close state</summary>
public abstract class AbstractCloseable : IoBaseCloseable {
	public class State : Sharpen.Enum {
		/// <summary>Connection is open</summary>
		public static readonly State Opened = (State)new State().Init("Opened", 0);

		/// <summary>Connection is being closed gracefully</summary>
		public static readonly State Graceful = (State)new State().Init("Graceful", 1);

		/// <summary>Connection is being terminated immediately</summary>
		public static readonly State Immediate = (State)new State().Init("Immediate", 2);

		/// <summary>Connection is closed</summary>
		public static readonly State Closed = (State)new State().Init("Closed", 3);

		private static readonly State[] values_ = { Opened, Graceful, Immediate, Closed };

		public static State[] Values() {
			return (State[])values_.Clone();
		}

		public static State ValueOf(string name) {
			return (State)Sharpen.Enum.ValueOf(typeof(State), name);
		}
	}

	/// <summary>Lock object for <c>Future</c>-s based on this closeable instance</summary>
	protected internal readonly object futureLock = new object();

	/// <summary>State of this object</summary>
	protected internal readonly AtomicReference<AbstractCloseable.State> state = new AtomicReference<AbstractCloseable.State>(AbstractCloseable.State.Opened);

	/// <summary>A future that will be set 'closed' when the object is actually closed</summary>
	protected internal readonly ICloseFuture closeFuture;

	protected internal AbstractCloseable() : this("") {
	}

	protected internal AbstractCloseable(string discriminator) : base(discriminator) {
		closeFuture = new DefaultCloseFuture(discriminator, futureLock);
	}

	public virtual object FutureLock => futureLock;

	public override void AddCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
		closeFuture.AddListener(listener);
	}

	public override void RemoveCloseFutureListener(global::SshdSharp.Common.Future.ISshFutureListener<ICloseFuture> listener) {
		closeFuture.RemoveListener(listener);
	}

	public sealed override ICloseFuture Close(bool immediately) {
		bool debugEnabled = log.IsDebugEnabled();
		if (immediately) {
			if (state.CompareAndSet(AbstractCloseable.State.Opened, AbstractCloseable.State.Immediate) || state.CompareAndSet(AbstractCloseable.State.Graceful, AbstractCloseable.State.Immediate)) {
				if (debugEnabled) {
					log.Debug("close({}) Closing immediately", this);
				}
				PreClose();
				DoCloseImmediately();
				if (debugEnabled) {
					log.Debug("close({})[Immediately] closed", this);
				}
			}
			else if (debugEnabled) {
				log.Debug("close({})[Immediately] state already {}", this, state);
			}
		}
		else if (state.CompareAndSet(AbstractCloseable.State.Opened, AbstractCloseable.State.Graceful)) {
			if (debugEnabled) {
				log.Debug("close({}) Closing gracefully", this);
			}
			PreClose();
			global::SshdSharp.Common.Future.ISshFuture<ICloseFuture> grace = DoCloseGracefully();
			if (grace != null) {
				grace.AddListener(new global::SshdSharp.Common.Future.SshFutureListenerLambda<ICloseFuture>((future) => {
					if (state.CompareAndSet(AbstractCloseable.State.Graceful, AbstractCloseable.State.Immediate)) {
						DoCloseImmediately();
						if (debugEnabled) {
							log.Debug("close({}][Graceful] - operationComplete() closed", this);
						}
					}
				}));
			}
			else if (state.CompareAndSet(AbstractCloseable.State.Graceful, AbstractCloseable.State.Immediate)) {
				DoCloseImmediately();
				if (debugEnabled) {
					log.Debug("close({})[Graceful] closed", this);
				}
			}
		}
		else if (debugEnabled) {
			log.Debug("close({})[Graceful] state already {}", this, state);
		}
		return closeFuture;
	}

	public sealed override bool IsClosed => state.Get() == AbstractCloseable.State.Closed;

	public sealed override bool IsClosing => state.Get() != AbstractCloseable.State.Opened;

	/// <summary>
	/// preClose is guaranteed to be called before doCloseGracefully or doCloseImmediately. When preClose() is called,
	/// isClosing() == true
	/// </summary>
	protected internal virtual void PreClose() {
		// nothing
	}

	protected internal virtual ICloseFuture DoCloseGracefully() {
		return null;
	}

	/// <summary>doCloseImmediately is called once and only once with state == Immediate</summary>
	/// <remarks>
	/// Overriding methods should always call the base implementation. It may be called concurrently while preClose() or
	/// doCloseGracefully is executing
	/// </remarks>
	protected internal virtual void DoCloseImmediately() {
		state.Set(AbstractCloseable.State.Closed);
		closeFuture.SetClosed();
	}

	protected internal virtual global::SshdSharp.Common.Util.Closeable.Builder Builder() {
		return new global::SshdSharp.Common.Util.Closeable.Builder(futureLock);
	}
}
