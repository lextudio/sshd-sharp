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

/// <typeparam name="T">Type of future</typeparam>
public abstract class AbstractSshFuture<T> : AbstractLoggingBean, ISshFuture<T> where T : ISshFuture<T> {
	internal readonly object id;

	/// <param name="id">Some identifier useful as <c>toString()</c> value</param>
	protected internal AbstractSshFuture(object id) {
		this.id = id;
	}

	public virtual object Id => id;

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

	/// <summary>Waits (interruptible) for the specified timeout (msec.) and then checks the result:</summary>
	/// <typeparam name="R">The generic result type</typeparam>
	/// <param name="expectedType">The expected result type</param>
	/// <param name="timeout">The timeout (millis) to wait for a result</param>
	/// <param name="options">Optional <see cref="CancelOption"/>s defining the behavior on time-out or interrupt.</param>
	/// <returns>The (never <c>null</c>) result</returns>
	/// <exception cref="System.IO.IOException">If failed to retrieve the expected result on time</exception>
	/// <remarks>
	/// <list type="bullet">
	/// <item><description>
	/// <para>
	/// If result is <c>null</c> then timeout is assumed to have expired - throw an appropriate <see cref="System.IO.IOException"/>
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// If the result is of the expected type, then cast and return it
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// If the result is a <c>Throwable</c> then throw an <see cref="System.IO.IOException"/> whose cause is the original exception
	/// </para>
	/// </description></item>
	///
	/// <item><description>
	/// <para>
	/// Otherwise (should never happen), throw a <c>StreamCorruptedException</c> with the name of the result type
	/// </para>
	/// </description></item>
	/// </list>
	/// </remarks>
	protected internal virtual R VerifyResult<R>(System.Type expectedType, long timeout, params CancelOption[] options) {
		object value = Await0(timeout, true, options);
		if (value == null) {
			TimeoutException cause = new TimeoutException("Timed out after " + timeout + " msec");
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((msg) => new SshException(msg, cause)), "Failed to get operation result within specified timeout: %s msec", timeout);
		}
		if (value == GenericUtils.Null) {
			return default;
		}
		System.Type actualType = value.GetType();
		if (expectedType.IsAssignableFrom(actualType)) {
			return ((R)expectedType.Cast(value));
		}
		if (value is ICancelFuture) {
			value = ((ICancelFuture)value).BackTrace;
			if (value == null) {
				// Should not really occur
				value = new CancellationException("Operation was cancelled before");
			}
			actualType = typeof(CancellationException);
		}
		if ((typeof(System.Exception)).IsAssignableFrom(actualType)) {
			System.Exception t = ExceptionUtils.PeelException((System.Exception)value);
			if (t is SshException) {
				throw new SshException(((SshException)t).DisconnectCode, t.Message, t);
			}
			System.Exception cause = t is ConnectException ? t : ExceptionUtils.ResolveExceptionCause(t);
			throw FormatExceptionMessage<SshException>(new FunctionLambda<string, SshException>((msg) => new SshException(msg, cause)), "Failed (%s) to execute: %s", t.GetType().GetSimpleName(), t.Message);
		}
		else {
			// what else can it be ????
			throw FormatExceptionMessage<StreamCorruptedException>(new FunctionLambda<string, StreamCorruptedException>((a0_) => new StreamCorruptedException(a0_)), "Unknown result type: %s", actualType.GetName());
		}
	}

	/// <summary>
	/// Wait for the Future to be ready. If the requested delay is 0 or negative, this method returns immediately.
	/// </summary>
	/// <param name="timeoutMillis">The delay we will wait for the Future to be ready</param>
	/// <param name="interruptable">
	/// Tells if the wait can be interrupted or not. If <c>true</c> and the thread is
	///                                interrupted then an <c>InterruptedIOException</c> is thrown.
	/// </param>
	/// <param name="options">Optional <see cref="CancelOption"/> defining the behavior on time-out or interrupt.</param>
	/// <returns>
	/// The non-<c>null</c> result object if the Future is ready, <c>null</c> if the
	///                                timeout expired and no result was received
	/// </returns>
	/// <remarks>
	/// Throws <c>InterruptedIOException</c> If the thread has been interrupted when it's not allowed.
	/// </remarks>
	protected internal abstract object Await0(long timeoutMillis, bool interruptable, params CancelOption[] options);

	protected internal virtual ISshFutureListener<T> AsListener(object o) {
		return (ISshFutureListener<T>)(object)o;
	}

	protected internal virtual void NotifyListener(ISshFutureListener<T> l) {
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

	/// <summary>
	/// Generates an exception whose message is prefixed by the future simple class name + <see cref="AbstractSshFuture{T}.Id">identifier</see> as
	/// a hint to the context of the failure.
	/// </summary>
	/// <typeparam name="E">Type of <c>Throwable</c> being generated</typeparam>
	/// <param name="exceptionCreator">The exception creator from the formatted message</param>
	/// <param name="format">The extra payload format as per <c>String.format(String, Object...)</c></param>
	/// <param name="args">The formatting arguments</param>
	/// <returns>The generated exception</returns>
	protected internal virtual E FormatExceptionMessage<E>(Function<string, E> exceptionCreator, string format, params object[] args) where E : System.Exception {
		string messagePayload = Strings.Format(format, args);
		string excMessage = this.GetType().GetSimpleName() + "[" + Id + "]: " + messagePayload;
		return exceptionCreator.Apply(excMessage);
	}

	public override string ToString() {
		return this.GetType().GetSimpleName() + "[id=" + Id + "]";
	}

	public abstract T AddListener(ISshFutureListener<T> a0);

	public abstract T RemoveListener(ISshFutureListener<T> a0);

	public abstract bool IsDone { get; }
}
