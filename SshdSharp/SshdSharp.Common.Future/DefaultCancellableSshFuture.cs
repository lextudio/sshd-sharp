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

/*
 * A default {@link Cancellable} future implementation.
 *
 * @param  <T> Type of future
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class DefaultCancellableSshFuture<T> : DefaultVerifiableSshFuture<T>, Cancellable where T : SshFuture<T> {
	protected internal DefaultCancellableSshFuture(object id, object @lock) : base(id, @lock) {
	}

	public virtual bool IsCanceled() {
		return GetValue() is CancelFuture;
	}

	protected internal override CancelFuture CreateCancellation() {
		return new DefaultCancelFuture(GetId());
	}

	public virtual CancelFuture Cancel() {
		CancelFuture cancellation = CreateCancellation();
		if (cancellation == null) {
			return GetCancellation();
		}
		cancellation.SetBackTrace(new CancellationException("Programmatically canceled"));
		SetValue(cancellation);
		return GetCancellation();
	}

	public virtual CancelFuture GetCancellation() {
		object v = GetValue();
		return (v is CancelFuture) ? (CancelFuture)v : null;
	}

	public virtual System.Exception GetException() {
		object v = GetValue();
		return (v is System.Exception) ? (System.Exception)v : null;
	}

	/*
	 * {@inheritDoc}
	 *
	 * If the {@code exception} cannot be set but the future is already canceled, the exception will be reported through
	 * this future's {@link CancelFuture}.
	 */
	public virtual void SetException(System.Exception exception) {
		SetValue(Objects.RequireNonNull<System.Exception>(exception, "No exception provided"));
		if (GetException() == null) {
			CancelFuture cancellation = GetCancellation();
			if (cancellation != null) {
				cancellation.SetCanceled(exception);
			}
		}
	}
}
