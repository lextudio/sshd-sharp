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
namespace SshdSharp.Common.Future;

using Sharpen;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using ValidateUtils = SshdSharp.Common.Util.ValidateUtils;

/// <summary>A default implementation of <see cref="ISshFuture{T}"/>.</summary>
/// <typeparam name="T">Type of future</typeparam>
public class DefaultSshFuture<T> : AbstractSshFuture<T> where T : ISshFuture<T> {
	/// <summary>A lock used by the wait() method</summary>
	internal readonly object @lock;

	internal object listeners;

	internal object result;

	/// <summary>Creates a new instance.</summary>
	/// <param name="id">Some identifier useful as <c>toString()</c> value</param>
	/// <param name="lock">
	/// A synchronization object for locking access - if <c>null</c> then synchronization occurs on
	///             <c>this</c> instance
	/// </param>
	public DefaultSshFuture(object id, object @lock) : base(id) {
		this.@lock = (@lock != null) ? @lock : this;
	}

	protected internal override object Await0(long timeoutMillis, bool interruptable, params CancelOption[] options) {
		ValidateUtils.CheckTrue(timeoutMillis >= 0L, "Negative timeout N/A: %d", timeoutMillis);
		long startTime = JavaSystem.CurrentTimeMillis();
		long curTime = startTime;
		long endTime = ((Long.MAX_VALUE - timeoutMillis) < curTime) ? Long.MAX_VALUE : (curTime + timeoutMillis);
		bool canceled = false;
		try {
			lock (@lock) {
				if (result != null) {
					return result;
				}
				if (timeoutMillis <= 0) {
					result = CancelOnTimeout(timeoutMillis, options);
					canceled = result != null;
					return null;
				}
				for (; ; ) {
					try {
						Sharpen.Monitors.Wait(@lock, endTime - curTime);
					}
					catch (System.Threading.ThreadInterruptedException e) {
						if (interruptable) {
							curTime = JavaSystem.CurrentTimeMillis();
							InterruptedIOException interrupted = FormatExceptionMessage<InterruptedIOException>(new FunctionLambda<string, InterruptedIOException>((msg) => {
								InterruptedIOException exc = new InterruptedIOException(msg);
								exc.InitCause(e);
								return exc;
							}), "Interrupted after %d msec.", curTime - startTime);
							if (result == null && Arrays.AsList<CancelOption>(options).Contains(CancelOption.CancelOnInterrupt)) {
								ICancelFuture future = CreateCancellation();
								if (future != null) {
									CancellationException cancellation = new CancellationException("Canceled on interrupt");
									cancellation.InitCause(interrupted);
									future.BackTrace = cancellation;
									result = future;
									canceled = true;
								}
							}
							throw interrupted;
						}
					}
					if (result != null) {
						return result;
					}
					curTime = JavaSystem.CurrentTimeMillis();
					if (curTime >= endTime) {
						result = CancelOnTimeout(timeoutMillis, options);
						canceled = result != null;
						return null;
					}
				}
			}
		}
		finally {
			// Notify listeners outside the monitor
			if (canceled) {
				NotifyListeners();
			}
		}
	}

	internal ICancelFuture CancelOnTimeout(long timeoutMillis, params CancelOption[] options) {
		if (Arrays.AsList<CancelOption>(options).Contains(CancelOption.CancelOnTimeout)) {
			ICancelFuture future = CreateCancellation();
			if (future != null) {
				TimeoutException cause = new TimeoutException("Timed out after " + timeoutMillis + "msec");
				CancellationException cancellation = new CancellationException(cause.Message);
				cancellation.InitCause(cause);
				future.BackTrace = cancellation;
				return future;
			}
		}
		return null;
	}

	public override bool IsDone {
		get {
			lock (@lock) {
				return result != null;
			}
		}
	}

	/// <summary>The result of the asynchronous operation - or <c>null</c> if none set.</summary>
	/// <value>The result of the asynchronous operation - or <c>null</c> if none set.</value>
	public virtual object Value {
		get {
			lock (@lock) {
				return (result == GenericUtils.Null) ? null : result;
			}
		}
		set {
			lock (@lock) {
				// Allow only once.
				if (result != null) {
					return;
				}
				result = (value != null) ? value : GenericUtils.Null;
				OnValueSet(value);
				Sharpen.Monitors.NotifyAll(@lock);
			}
			NotifyListeners();
		}
	}

	public virtual int NumRegisteredListeners {
		get {
			lock (@lock) {
				if (listeners == null) {
					return 0;
				}
				else if (!(listeners is object[])) {
					return 1;
				}
				else {
					int l = ((object[])listeners).Length;
					int count = 0;
					for (int i = 0; i < l; i++) {
						if (((object[])listeners)[i] != null) {
							count++;
						}
					}
					return count;
				}
			}
		}
	}

	public override T AddListener(ISshFutureListener<T> listener) {
		Objects.RequireNonNull<ISshFutureListener<T>>(listener, "Missing listener argument");
		bool notifyNow = false;
		lock (@lock) {
			// if already have a result don't register the listener and invoke it directly
			if (result != null) {
				notifyNow = true;
			}
			else if (listeners == null) {
				listeners = listener;
				// 1st listener ?
			}
			else if (!(listeners is object[])) {
				listeners = new object[] { listeners, listener };
			}
			else {
				// increase array of registered listeners
				object[] ol = (object[])listeners;
				int l = ol.Length;
				object[] nl = new object[l + 1];
				JavaSystem.Arraycopy(ol, 0, nl, 0, l);
				nl[l] = listener;
				listeners = nl;
			}
		}
		if (notifyNow) {
			NotifyListener(listener);
		}
		return AsT();
	}

	public override T RemoveListener(ISshFutureListener<T> listener) {
		Objects.RequireNonNull<ISshFutureListener<T>>(listener, "No listener provided");
		lock (@lock) {
			if (result != null) {
				return AsT();
				// the train has already left the station...
			}
			if (listeners == null) {
				return AsT();
				// no registered instances anyway
			}
			if ((object)listeners == (object)listener) {
				listeners = null;
				// the one and only
			}
			else if (listeners is object[]) {
				int l = ((object[])listeners).Length;
				for (int i = 0; i < l; i++) {
					if ((object)((object[])listeners)[i] == (object)listener) {
						((object[])listeners)[i] = null;
						break;
					}
				}
			}
		}
		return AsT();
	}

	protected internal virtual void NotifyListeners() {
		/*
		 * There won't be any visibility problem or concurrent modification because result value is checked in both
		 * addListener and removeListener calls under lock. If the result is already set then both methods will not
		 * modify the internal listeners
		 */
		if (listeners != null) {
			if (!(listeners is object[])) {
				NotifyListener(AsListener(listeners));
			}
			else {
				int l = ((object[])listeners).Length;
				for (int i = 0; i < l; i++) {
					ISshFutureListener<T> listener = AsListener(((object[])listeners)[i]);
					if (listener != null) {
						NotifyListener(listener);
					}
				}
			}
		}
	}

	/// <summary>Creates a <see cref="ICancelFuture"/> if this future can be canceled.</summary>
	/// <returns>
	/// A <see cref="ICancelFuture"/> that can be used to wait for the cancellation to have been effected, or
	///         <c>null</c> if the future cannot be canceled.
	/// </returns>
	/// <remarks>This doesn't cancel this future yet.</remarks>
	protected internal virtual ICancelFuture CreateCancellation() {
		return null;
	}

	/// <summary>Callback that is invoked under lock when the future's value is set.</summary>
	/// <param name="value">that was just set</param>
	/// <remarks>
	/// <para>
	/// As this is called under lock, subclasses should not do any elaborate processing. It is intended to give
	/// subclasses a safe and convenient way to update local state before any listeners are invoked or callers waiting in
	/// <see cref="DefaultSshFuture{T}.Await0"/> are woken up.
	/// </para>
	/// <para>
	/// The default implementation does nothing.
	/// </para>
	/// </remarks>
	protected internal virtual void OnValueSet(object value) {
		// Do nothing
	}

	public override string ToString() {
		return base.ToString() + "[value=" + result + "]";
	}
}
