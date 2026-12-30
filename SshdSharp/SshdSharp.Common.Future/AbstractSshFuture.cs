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
using AbstractLoggingBean = SshdSharp.Common.Util.Logging.AbstractLoggingBean;
using ExceptionUtils = SshdSharp.Common.Util.ExceptionUtils;
using GenericUtils = SshdSharp.Common.Util.GenericUtils;
using SshException = SshdSharp.Common.SshException;
using ThreadUtils = SshdSharp.Common.Util.Threads.ThreadUtils;

/*
 * @param  <T> Type of future
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractSshFuture<T> : AbstractLoggingBean, SshFuture<T> where T : SshFuture<T> {
	internal readonly object id;

	/*
	 * @param id Some identifier useful as {@code toString()} value
	 */
	protected internal AbstractSshFuture(object id) {
		this.id = id;
	}

	public virtual object GetId() {
		return id;
	}

	public virtual bool Await(long timeoutMillis, params CancelOption[] options) {
		return Await0(timeoutMillis, true, options) != null;
	}

	public virtual bool AwaitUninterruptibly(long timeoutMillis, params CancelOption[] options) {
		try {
			return Await0(timeoutMillis, false, options) != null;
		}
		catch (InterruptedIOException e) {
			throw FormatExceptionMessage<System.InvalidOperationException>(new FunctionLambda<string, System.InvalidOperationException>((msg) => new System.InvalidOperationException(msg, e)), "Unexpected interrupted exception wile awaitUninterruptibly %d msec: %s", timeoutMillis, e.Message);
		}
	}

	/*
	 * <P>
	 * Waits (interruptible) for the specified timeout (msec.) and then checks the result:
	 * </P>
	 * <UL>
	 * <LI>
	 * <P>
	 * If result is {@code null} then timeout is assumed to have expired - throw an appropriate {@link IOException}
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * If the result is of the expected type, then cast and return it
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * If the result is a {@link Throwable} then throw an {@link IOException} whose cause is the original exception
	 * </P>
	 * </LI>
	 *
	 * <LI>
	 * <P>
	 * Otherwise (should never happen), throw a {@link StreamCorruptedException} with the name of the result type
	 * </P>
	 * </LI>
	 * </UL>
	 *
	 * @param  <R>          The generic result type
	 * @param  expectedType The expected result type
	 * @param  timeout      The timeout (millis) to wait for a result
	 * @param  options      Optional {@link CancelOption}s defining the behavior on time-out or interrupt.
	 * @return              The (never {@code null}) result
	 * @throws IOException  If failed to retrieve the expected result on time
	 */
	protected internal virtual R VerifyResult<R>(System.Type expectedType, long timeout, params CancelOption[] options) {
		object value = Await0(timeout, true, options);
		if (value == null) {
			TimeoutException cause = new TimeoutException("Timed out after " + timeout + " msec");
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((msg) => new SshException(msg, cause)), "Failed to get operation result within specified timeout: %s msec", timeout);
		}
		if (value == GenericUtils.NULL) {
			return default;
		}
		System.Type actualType = value.GetType();
		if (expectedType.IsAssignableFrom(actualType)) {
			return ((R)expectedType.Cast(value));
		}
		if (value is CancelFuture) {
			value = ((CancelFuture)value).GetBackTrace();
			if (value == null) {
				// Should not really occur
				value = new CancellationException("Operation was cancelled before");
			}
			actualType = typeof(CancellationException);
		}
		if ((typeof(System.Exception)).IsAssignableFrom(actualType)) {
			System.Exception t = ExceptionUtils.PeelException((System.Exception)value);
			if (t is SshException) {
				throw new SshException(((SshException)t).GetDisconnectCode(), t.Message, t);
			}
			System.Exception cause = t is ConnectException ? t : ExceptionUtils.ResolveExceptionCause(t);
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((msg) => new SshException(msg, cause)), "Failed (%s) to execute: %s", t.GetType().GetSimpleName(), t.Message);
		}
		else {
			// what else can it be ????
			throw FormatExceptionMessage<StreamCorruptedException>(new FunctionLambda<string, StreamCorruptedException>((a0_) => new StreamCorruptedException(a0_)), "Unknown result type: %s", actualType.GetName());
		}
	}

	/*
	 * Wait for the Future to be ready. If the requested delay is 0 or negative, this method returns immediately.
	 *
	 * @param  timeoutMillis          The delay we will wait for the Future to be ready
	 * @param  interruptable          Tells if the wait can be interrupted or not. If {@code true} and the thread is
	 *                                interrupted then an {@link InterruptedIOException} is thrown.
	 * @param  options                Optional {@link CancelOption} defining the behavior on time-out or interrupt.
	 * @return                        The non-{@code null} result object if the Future is ready, {@code null} if the
	 *                                timeout expired and no result was received
	 * @throws InterruptedIOException If the thread has been interrupted when it's not allowed.
	 */
	protected internal abstract object Await0(long timeoutMillis, bool interruptable, params CancelOption[] options);

	protected internal virtual SshFutureListener<T> AsListener(object o) {
		return (SshFutureListener<T>)(object)o;
	}

	protected internal virtual void NotifyListener(SshFutureListener<T> l) {
		try {
			T arg = AsT();
			ThreadUtils.RunAsInternal<object>(new CallableLambda<object>(() => {
				l.OperationComplete(arg);
				return null;
			}));
		}
		catch (System.Exception t) {
			Warn("notifyListener({}) failed ({}) to invoke {}: {}", this, t.GetType().GetSimpleName(), l, t.Message, t);
		}
	}

	protected internal virtual T AsT() {
		return (T)(object)this;
	}

	/*
	 * Generates an exception whose message is prefixed by the future simple class name + {@link #getId() identifier} as
	 * a hint to the context of the failure.
	 *
	 * @param  <E>              Type of {@link Throwable} being generated
	 * @param  exceptionCreator The exception creator from the formatted message
	 * @param  format           The extra payload format as per {@link String#format(String, Object...)}
	 * @param  args             The formatting arguments
	 * @return                  The generated exception
	 */
	protected internal virtual E FormatExceptionMessage<E>(Function<string, E> exceptionCreator, string format, params object[] args) where E : System.Exception {
		string messagePayload = Strings.Format(format, args);
		string excMessage = this.GetType().GetSimpleName() + "[" + GetId() + "]: " + messagePayload;
		return exceptionCreator.Apply(excMessage);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[id=" + GetId() + "]";
	}

	public abstract T AddListener(SshFutureListener<T> a0);

	public abstract T RemoveListener(SshFutureListener<T> a0);

	public abstract bool IsDone();
}
