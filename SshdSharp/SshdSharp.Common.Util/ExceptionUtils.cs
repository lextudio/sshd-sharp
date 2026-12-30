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
namespace SshdSharp.Common.Util;

using Sharpen;

/*
 * @author <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public sealed class ExceptionUtils {
	private ExceptionUtils() {
		throw new System.NotSupportedException("No instance");
	}

	public static void RethrowAsIoException(System.Exception e) {
		if (e is System.IO.IOException) {
			throw (System.IO.IOException)e;
		}
		else if (Sharpen.Throwables.IsRuntime(e)) {
			throw (System.Exception)e;
		}
		else if (Sharpen.Throwables.IsError(e)) {
			throw (System.Exception)e;
		}
		else {
			throw new System.IO.IOException(Throwables.TextOf(e), e);
		}
	}

	/*
	 * Used to &quot;accumulate&quot; exceptions of the <U>same type</U>. If the current exception is {@code null} then
	 * the new one becomes the current, otherwise the new one is added as a <U>suppressed</U> exception to the current
	 * one
	 *
	 * @param  <T>     The exception type
	 * @param  current The current exception
	 * @param  extra   The extra/new exception
	 * @return         The resolved exception
	 * @see            Throwable#addSuppressed(Throwable)
	 */
	public static T AccumulateException<T>(T current, T extra) where T : System.Exception {
		if (current == null) {
			return extra;
		}
		if ((extra == null) || ((object)extra == (object)current)) {
			return current;
		}
		current.AddSuppressed(extra);
		return current;
	}

	/*
	 * @param  t The original {@link Throwable} - ignored if {@code null}
	 * @return   If {@link Throwable#getCause()} is non-{@code null} then the cause, otherwise the original exception -
	 *           {@code null} if the original exception was {@code null}
	 */
	public static System.Exception ResolveExceptionCause(System.Exception t) {
		if (t == null) {
			return t;
		}
		System.Exception c = t.GetCause();
		if (c == null) {
			return t;
		}
		else {
			return c;
		}
	}

	/*
	 * Attempts to get to the &quot;effective&quot; exception being thrown, by taking care of some known exceptions that
	 * wrap the original thrown one.
	 *
	 * @param  t The original {@link Throwable} - ignored if {@code null}
	 * @return   The effective exception - same as input if not a wrapper
	 */
	public static System.Exception PeelException(System.Exception t) {
		// NOTE: check order is important - e.g., InvocationTargetException extends ReflectiveOperationException
		if (t == null) {
			return t;
		}
		else if (t is UndeclaredThrowableException) {
			System.Exception wrapped = ((UndeclaredThrowableException)t).GetUndeclaredThrowable();
			// according to the Javadoc it may be null, in which case 'getCause'
			// might contain the information we need
			if (wrapped != null) {
				return PeelException(wrapped);
			}
			wrapped = t.GetCause();
			if (wrapped != t) {
				// make sure it is a real cause
				return PeelException(wrapped);
			}
		}
		else if (t is InvocationTargetException) {
			System.Exception target = ((InvocationTargetException)t).GetTargetException();
			if (target != null) {
				return PeelException(target);
			}
		}
		else if (t is ExecutionException) {
			return PeelException(ResolveExceptionCause(t));
		}
		return t;
		// no special handling required or available
	}

	/*
	 * Converts a thrown generic exception to a {@link RuntimeException}
	 *
	 * @param  t             The original thrown exception
	 * @param  peelThrowable Whether to determine the root cause by &quot;peeling&quot; any enclosing exceptions
	 * @return               The thrown cause if already a runtime exception, otherwise a runtime exception of the
	 *                       resolved exception as its cause
	 * @see                  #peelException(Throwable)
	 */
	public static System.Exception ToRuntimeException(System.Exception t, bool peelThrowable) {
		System.Exception e = peelThrowable ? PeelException(t) : t;
		if (Sharpen.Throwables.IsRuntime(e)) {
			return (System.Exception)e;
		}
		return new Sharpen.RuntimeException(Throwables.TextOf(e), e);
	}

	public static System.Exception ToRuntimeException(System.Exception t) {
		return ToRuntimeException(t, true);
	}
}
