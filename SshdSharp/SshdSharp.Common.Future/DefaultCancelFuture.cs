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
 * A default implementation of a {@link CancelFuture}.
 *
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public class DefaultCancelFuture : DefaultSshFuture<CancelFuture>, CancelFuture {
	private CancellationException backTrace;

	protected internal DefaultCancelFuture(object id) : base(id, null) {
	}

	/*
	 * {@inheritDoc}
	 *
	 * @return the value of {@link #isCanceled()}
	 */
	public virtual bool? Verify(long timeoutMillis, params CancelOption[] options) {
		return VerifyResult<bool?>(typeof(bool), timeoutMillis, options);
	}

	public virtual void SetCanceled() {
		SetCanceled(null);
	}

	public virtual void SetCanceled(System.Exception error) {
		lock (this) {
			// Normally we create a backtrace right when we create the CancelFuture. If the future doesn't have a
			// backtrace yet, at least record where the future was fulfilled.
			if (backTrace == null) {
				backTrace = new CancellationException("Canceled by framework");
			}
			if (error != null) {
				backTrace.AddSuppressed(error);
			}
		}
		SetValue(Boolean.TRUE);
	}

	public virtual void SetNotCanceled() {
		SetValue(Boolean.FALSE);
	}

	public virtual bool IsCanceled() {
		return Boolean.TRUE.Equals(GetValue());
	}

	public virtual void SetBackTrace(CancellationException backTrace) {
		lock (this) {
			if (this.backTrace == null) {
				this.backTrace = Objects.RequireNonNull<CancellationException>(backTrace, "Cancellation backtrace must not be null");
			}
		}
	}

	public virtual CancellationException GetBackTrace() {
		lock (this) {
			return backTrace;
		}
	}
}
