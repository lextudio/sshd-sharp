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

/// <summary>A default <see cref="ICancellable"/> future implementation.</summary>
/// <typeparam name="T">Type of future</typeparam>
public abstract class DefaultCancellableSshFuture<T> : DefaultVerifiableSshFuture<T>, ICancellable where T : ISshFuture<T> {
	protected internal DefaultCancellableSshFuture(object id, object @lock) : base(id, @lock) {
	}

	public virtual bool IsCanceled => Value is ICancelFuture;

	protected internal override ICancelFuture CreateCancellation() {
		return new DefaultCancelFuture(Id);
	}

	public virtual ICancelFuture Cancel() {
		ICancelFuture cancellation = CreateCancellation();
		if (cancellation == null) {
			return Cancellation;
		}
		cancellation.BackTrace = new CancellationException("Programmatically canceled");
		Value = cancellation;
		return Cancellation;
	}

	public virtual ICancelFuture Cancellation {
		get {
			object v = Value;
			return (v is ICancelFuture) ? (ICancelFuture)v : null;
		}
	}

	public virtual System.Exception Exception {
		get {
			object v = Value;
			return (v is System.Exception) ? (System.Exception)v : null;
		}
	}

	/// <summary>
	/// If the <c>exception</c> cannot be set but the future is already canceled, the exception will be reported through
	/// this future's <see cref="ICancelFuture"/>.
	/// </summary>
	public virtual void SetException(System.Exception exception) {
		Value = Objects.RequireNonNull<System.Exception>(exception, "No exception provided");
		if (Exception == null) {
			ICancelFuture cancellation = Cancellation;
			if (cancellation != null) {
				cancellation.SetCanceled(exception);
			}
		}
	}
}
